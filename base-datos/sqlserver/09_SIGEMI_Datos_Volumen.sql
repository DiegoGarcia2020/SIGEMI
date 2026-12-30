-- =====================================================================
-- SIGEMI - Artefacto 12: datos de volumen (v2.0)
-- Ejecutar como sigemi_admin en una base de desarrollo, despues de 06.
-- Completa 500 productos y agrega 12 meses de ventas (60 por dia, de 1 a
-- 3 productos) para medir RNF-01 y RNF-03. El numero de ventas por dia
-- es un supuesto: la ERS no lo indica. No usa numeros al azar, asi que
-- siempre genera los mismos datos.
-- =====================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF DB_NAME() = 'SIGEMI_DB'
    THROW 51021, 'Esta es la base definitiva: los datos de volumen solo se cargan en una base de desarrollo', 1;
IF EXISTS (SELECT 1 FROM dbo.producto WHERE codigo_barras LIKE '28%')
    THROW 51021, 'Los datos de volumen ya estan cargados', 1;
GO
BEGIN TRANSACTION;
DECLARE @hoy DATE = SYSDATETIME(), @faltan INT = 500 - (SELECT COUNT(*) FROM dbo.producto);
DECLARE @cajero INT = (SELECT id_usuario FROM dbo.usuario WHERE nombre_usuario = 'cajero.prueba');
DECLARE @admin INT = (SELECT id_usuario FROM dbo.usuario WHERE nombre_usuario = 'admin.prueba');

INSERT INTO dbo.producto (id_categoria, codigo_barras, nombre_producto, costo, precio_venta, stock)
SELECT c.id_categoria, CONCAT('28', FORMAT(s.value, 'D11')), CONCAT(N'Producto de volumen ', FORMAT(s.value, 'D3')),
       0.20 + (s.value % 40) * 0.05, 0.35 + (s.value % 40) * 0.07, 1000
  FROM GENERATE_SERIES(1, @faltan) s
  JOIN (SELECT id_categoria, ROW_NUMBER() OVER (ORDER BY id_categoria) - 1 AS pos FROM dbo.categoria) c ON c.pos = s.value % 6
 ORDER BY s.value;
INSERT INTO dbo.movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante,
    fecha_movimiento)
SELECT id_producto, @admin, 'INVENTARIO_INICIAL', 1000, 1000, DATEADD(DAY, -370, @hoy)
  FROM dbo.producto WHERE codigo_barras LIKE '28%';

CREATE TABLE #lista (pos INT PRIMARY KEY, id_producto INT, precio DECIMAL(10,2), costo DECIMAL(10,2));
INSERT INTO #lista SELECT ROW_NUMBER() OVER (ORDER BY id_producto) - 1, id_producto, precio_venta, costo
  FROM dbo.producto WHERE codigo_barras LIKE '28%';
CREATE TABLE #linea (n INT, id_producto INT, cantidad INT, precio DECIMAL(10,2), costo DECIMAL(10,2));

-- La caja abierta de hoy impide abrir otra: el historico usa cajas ya cerradas dia por dia
DECLARE @caja INT = (SELECT id_caja FROM dbo.caja WHERE estado_caja = 'ABIERTA'), @contado DECIMAL(10,2),
        @i INT = 365, @dia DATETIME2(3), @base INT, @f DATETIME2(3);
IF @caja IS NOT NULL
BEGIN
    SET @contado = dbo.fn_efectivo_esperado(@caja);
    EXEC dbo.usp_caja_cerrar @caja, @admin, @contado;
END;
WHILE @i >= 4
BEGIN
    SET @dia = DATEADD(DAY, -@i, @hoy);
    INSERT INTO dbo.caja (id_usuario_apertura, fecha_apertura, monto_inicial) VALUES (@cajero, DATEADD(MINUTE, 450, @dia), 20);
    SET @caja = SCOPE_IDENTITY();
    TRUNCATE TABLE #linea;
    INSERT INTO #linea
    SELECT n.value, l.id_producto, 1 + (n.value + k.value) % 3, l.precio, l.costo
      FROM GENERATE_SERIES(1, 60) n CROSS JOIN GENERATE_SERIES(0, 2) k
      JOIN #lista l ON l.pos = (DATEDIFF(DAY, '2020-01-01', @dia) * 7 + n.value * 13 + k.value * 101) % @faltan
     WHERE k.value <= n.value % 3;
    -- Carga masiva del administrador: las ventas del dia se numeran de antemano
    SET @base = COALESCE((SELECT MAX(id_venta) FROM dbo.venta), 0);
    SET IDENTITY_INSERT dbo.venta ON;
    INSERT INTO dbo.venta (id_venta, id_caja, id_usuario_venta, fecha_venta, total_venta, forma_pago, monto_recibido,
        transferencia_confirmada)
    SELECT @base + n, @caja, @cajero, DATEADD(MINUTE, 460 + n * 12, @dia), SUM(cantidad * precio),
           CASE WHEN n % 5 = 0 THEN 'TRANSFERENCIA' ELSE 'EFECTIVO' END,
           CASE WHEN n % 5 <> 0 THEN CEILING(SUM(cantidad * precio)) END, CASE WHEN n % 5 = 0 THEN 1 ELSE 0 END
      FROM #linea GROUP BY n;
    SET IDENTITY_INSERT dbo.venta OFF;
    INSERT INTO dbo.detalle_venta (id_venta, id_producto, cantidad, precio_unitario, costo_unitario)
    SELECT @base + n, id_producto, cantidad, precio, costo FROM #linea;
    SET @contado = dbo.fn_efectivo_esperado(@caja);
    SET @f = DATEADD(MINUTE, 1210, @dia);
    EXEC dbo.usp_caja_cerrar @caja, @admin, @contado, @f;
    SET @i -= 1;
END;

UPDATE p SET stock = p.stock - s.vendido
  FROM dbo.producto p
  JOIN (SELECT d.id_producto, SUM(d.cantidad) AS vendido
          FROM dbo.detalle_venta d JOIN #lista l ON l.id_producto = d.id_producto
         GROUP BY d.id_producto) s ON s.id_producto = p.id_producto;
COMMIT;
GO
UPDATE STATISTICS dbo.producto;
UPDATE STATISTICS dbo.venta;
UPDATE STATISTICS dbo.detalle_venta;
GO
