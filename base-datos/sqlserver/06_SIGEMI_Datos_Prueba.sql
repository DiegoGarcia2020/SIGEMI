-- =====================================================================
-- SIGEMI - Artefacto 12: datos de prueba (v2.0)
-- Ejecutar como sigemi_admin en una base de DESARROLLO, despues de 05.
-- Los productos, precios, proveedores y personas son ficticios. Los
-- codigos de barras empiezan con 29 (uso interno) para no coincidir con
-- productos reales. Clave de los tres usuarios: Prueba2026
-- Las fechas se calculan desde hoy, para que el panel y los reportes
-- siempre tengan datos recientes.
-- =====================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF DB_NAME() = 'SIGEMI_DB'
    THROW 51021, 'Esta es la base definitiva: los datos de prueba solo se cargan en una base de desarrollo', 1;
IF EXISTS (SELECT 1 FROM dbo.producto) OR EXISTS (SELECT 1 FROM dbo.usuario)
    THROW 51021, 'La base ya tiene datos: los datos de prueba se cargan en una base recien creada', 1;
GO

-- Cambia el stock y guarda el movimiento, como InventarioService (IN-4, IN-5)
CREATE PROCEDURE #mover @codigo INT, @tipo VARCHAR(20), @cantidad INT, @fecha DATETIME2(3),
    @motivo NVARCHAR(200) = NULL
AS
BEGIN
    DECLARE @id_producto INT, @stock INT, @id_usuario INT;
    SELECT @id_producto = id_producto FROM dbo.producto WHERE codigo_barras = CONCAT('29', FORMAT(@codigo, 'D11'));
    SELECT @id_usuario = id_usuario FROM dbo.usuario WHERE nombre_usuario = 'admin.prueba';
    UPDATE dbo.producto SET stock = stock + @cantidad, @stock = stock + @cantidad WHERE id_producto = @id_producto;
    INSERT INTO dbo.movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante,
        motivo, fecha_movimiento)
    VALUES (@id_producto, @id_usuario, @tipo, @cantidad, @stock, @motivo, @fecha);
END;
GO
-- Registra una venta y descuenta el stock, como VentaService. Lineas en JSON:
-- [[codigo, cantidad], ...]. Sin @recibido es una transferencia.
CREATE PROCEDURE #vender @id_caja INT, @fecha DATETIME2(3), @lineas VARCHAR(200), @recibido DECIMAL(10,2),
    @referencia VARCHAR(30) = NULL, @id_venta INT = NULL OUTPUT
AS
BEGIN
    DECLARE @cajero INT = (SELECT id_usuario FROM dbo.usuario WHERE nombre_usuario = 'cajero.prueba');
    EXEC sys.sp_executesql N'
        DECLARE @l dbo.tipo_linea_venta, @total DECIMAL(10,2), @forma VARCHAR(15), @confirmada BIT;
        INSERT INTO @l
        SELECT p.id_producto, CAST(JSON_VALUE(j.value, ''$[1]'') AS INT), p.precio_venta, p.costo
          FROM OPENJSON(@lineas) j
          JOIN dbo.producto p
            ON p.codigo_barras = CONCAT(''29'', FORMAT(CAST(JSON_VALUE(j.value, ''$[0]'') AS INT), ''D11''));
        SELECT @total = SUM(cantidad * precio_unitario) FROM @l;
        SELECT @forma = CASE WHEN @recibido IS NULL THEN ''TRANSFERENCIA'' ELSE ''EFECTIVO'' END,
               @confirmada = CASE WHEN @recibido IS NULL THEN 1 ELSE 0 END;
        EXEC dbo.usp_venta_registrar @id_caja = @id_caja, @id_usuario = @cajero, @total_venta = @total,
            @forma_pago = @forma, @monto_recibido = @recibido, @referencia_transferencia = @referencia,
            @transferencia_confirmada = @confirmada, @lineas = @l, @fecha_venta = @fecha,
            @id_venta = @id_venta OUTPUT;
        UPDATE p SET stock = p.stock - l.cantidad
          FROM dbo.producto p JOIN @l l ON l.id_producto = p.id_producto;',
        N'@id_caja INT, @cajero INT, @fecha DATETIME2(3), @lineas VARCHAR(200), @recibido DECIMAL(10,2),
          @referencia VARCHAR(30), @id_venta INT OUTPUT',
        @id_caja, @cajero, @fecha, @lineas, @recibido, @referencia, @id_venta OUTPUT;
END;
GO

BEGIN TRANSACTION;

-- Las claves se guardan con BCrypt (RNF-09); SQL Server no lo calcula, por
-- eso los valores vienen ya calculados con BCrypt.Net-Next.
INSERT INTO dbo.usuario (id_rol, nombre_usuario, nombre_completo, contrasena_hash, activo, fecha_creacion)
SELECT r.id_rol, d.usuario, d.nombre, d.clave, d.activo, DATEADD(DAY, -31, CAST(SYSDATETIME() AS DATE))
  FROM (VALUES
        ('ADMINISTRADOR', 'admin.prueba',   N'Administradora de Prueba', '$2a$10$8ybDGsqh4aWUIexnP9SdTeKVXl/VZy6k9.nrjK.WlHoRRgbGFqikG', 1),
        ('CAJERO',        'cajero.prueba',  N'Cajero de Prueba',         '$2a$10$HyEeWkJrxh1WhASv9UpxEe8fmW94bs.cFPoUqOgzHSuRvQ2BnqM72', 1),
        ('CAJERO',        'cajero.antiguo', N'Cajero Desactivado',       '$2a$10$rum08XIcyQ31tSja7x.bguhkkqOzLc129GyHblCJaYKRsqzVlvJlW', 0)
       ) AS d (rol, usuario, nombre, clave, activo)
  JOIN dbo.rol r ON r.nombre_rol = d.rol;

INSERT INTO dbo.proveedor (nombre_proveedor, telefono, ruc) VALUES
    (N'Distribuidora de Bebidas Prueba', '0990000001', '1290000001001'),
    (N'Confites y Snacks Prueba',        '0990000002', NULL),
    (N'Papelería Mayorista Prueba',      NULL,         NULL),
    (N'Aseo y Desechables Prueba',       '052000000',  '1290000004001');

-- Catalogo: codigo, nombre, categoria, costo, precio, stock inicial, minimo
DECLARE @carga TABLE (codigo INT PRIMARY KEY, nombre NVARCHAR(100), categoria NVARCHAR(50), costo DECIMAL(10,2),
    precio DECIMAL(10,2), inicial INT, minimo INT);
INSERT INTO @carga VALUES
    ( 1, N'Agua sin gas 500 ml', N'Bebidas', 0.25, 0.50, 60, 12),
    ( 2, N'Agua sin gas 1 litro', N'Bebidas', 0.45, 0.80, 30, 6),
    ( 3, N'Gaseosa cola 400 ml', N'Bebidas', 0.40, 0.60, 48, 12),
    ( 4, N'Gaseosa cola 1,35 litros', N'Bebidas', 0.95, 1.25, 24, 6),
    ( 5, N'Gaseosa naranja 400 ml', N'Bebidas', 0.40, 0.60, 36, 12),
    ( 6, N'Jugo de durazno 300 ml', N'Bebidas', 0.45, 0.75, 24, 6),
    ( 7, N'Bebida hidratante 500 ml', N'Bebidas', 0.70, 1.00, 20, 6),
    ( 8, N'Té helado de limón 500 ml', N'Bebidas', 0.55, 0.85, 20, 6),
    (11, N'Papas fritas 45 g', N'Snacks', 0.35, 0.50, 40, 10),
    (12, N'Chifles de sal 50 g', N'Snacks', 0.30, 0.50, 30, 10),
    (13, N'Galletas de vainilla', N'Snacks', 0.28, 0.45, 30, 10),
    (14, N'Maní salado 40 g', N'Snacks', 0.30, 0.50, 25, 5),
    (21, N'Caramelos surtidos, paquete de 50', N'Golosinas y confitería', 1.50, 2.25, 10, 2),
    (22, N'Chupetes, paquete de 24', N'Golosinas y confitería', 1.80, 2.60, 6, 2),
    (23, N'Chocolate en barra 25 g', N'Golosinas y confitería', 0.40, 0.60, 30, 10),
    (24, N'Goma de mascar', N'Golosinas y confitería', 0.06, 0.10, 100, 20),
    (31, N'Vasos desechables, paquete de 25', N'Artículos desechables', 0.60, 1.00, 15, 5),
    (32, N'Platos desechables, paquete de 20', N'Artículos desechables', 0.90, 1.40, 12, 5),
    (33, N'Servilletas, paquete de 100', N'Artículos desechables', 0.45, 0.75, 20, 5),
    (41, N'Cuaderno universitario 100 hojas', N'Papelería y útiles escolares', 1.10, 1.75, 20, 5),
    (42, N'Esferográfico azul', N'Papelería y útiles escolares', 0.22, 0.40, 50, 10),
    (43, N'Lápiz HB', N'Papelería y útiles escolares', 0.15, 0.30, 40, 10),
    (44, N'Borrador blanco', N'Papelería y útiles escolares', 0.12, 0.25, 4, 5),
    (51, N'Jabón de tocador 110 g', N'Higiene personal', 0.65, 1.00, 18, 5),
    (52, N'Pasta dental 75 ml', N'Higiene personal', 1.20, 1.80, 12, 4),
    (53, N'Papel higiénico, 4 rollos', N'Higiene personal', 1.30, 1.90, 16, 5),
    (54, N'Champú en sobre 18 ml', N'Higiene personal', 0.18, 0.30, 40, 10);

INSERT INTO dbo.producto (id_categoria, codigo_barras, nombre_producto, costo, precio_venta, stock_minimo)
SELECT c.id_categoria, CONCAT('29', FORMAT(g.codigo, 'D11')), g.nombre, g.costo, g.precio, g.minimo
  FROM @carga g JOIN dbo.categoria c ON c.nombre_categoria = g.categoria
 ORDER BY g.codigo;

-- Productos sueltos que salen de un paquete (RN-04, RF-13)
INSERT INTO dbo.producto (id_categoria, id_producto_paquete, codigo_barras, nombre_producto, costo, precio_venta,
    stock_minimo, unidades_por_paquete)
SELECT p.id_categoria, p.id_producto, d.codigo, d.nombre, d.costo, d.precio, d.minimo, d.unidades
  FROM (VALUES ('2900000000021', '2900000000025', N'Caramelo surtido (unidad)', 0.03, 0.05, 30, 50),
               ('2900000000022', '2900000000026', N'Chupete (unidad)',          0.08, 0.15, 12, 24))
       AS d (paquete, codigo, nombre, costo, precio, minimo, unidades)
  JOIN dbo.producto p ON p.codigo_barras = d.paquete;

-- Un producto desactivado, que no debe aparecer en caja
INSERT INTO dbo.producto (id_categoria, codigo_barras, nombre_producto, costo, precio_venta, activo)
SELECT id_categoria, '2900000000009', N'Gaseosa descontinuada 400 ml', 0.40, 0.60, 0
  FROM dbo.categoria WHERE nombre_categoria = N'Bebidas';

-- ---------------------------------------------------------------------
-- Operaciones, con los mismos pasos que hacen los servicios
-- ---------------------------------------------------------------------
DECLARE @hoy DATETIME2(3) = CAST(SYSDATETIME() AS DATE), @dia DATETIME2(3), @f DATETIME2(3), @fecha DATE;
DECLARE @admin INT = (SELECT id_usuario FROM dbo.usuario WHERE nombre_usuario = 'admin.prueba');
DECLARE @cajero INT = (SELECT id_usuario FROM dbo.usuario WHERE nombre_usuario = 'cajero.prueba');
DECLARE @codigo INT, @cantidad INT, @i INT, @caja INT, @venta INT, @ingreso INT, @proveedor INT,
        @contado DECIMAL(10,2), @referencia VARCHAR(30), @l dbo.tipo_linea_ingreso;

-- Inventario inicial, hace 30 dias
SET @f = DATEADD(HOUR, 8, DATEADD(DAY, -30, @hoy));
DECLARE iniciales CURSOR LOCAL STATIC FOR SELECT codigo, inicial FROM @carga ORDER BY codigo;
OPEN iniciales;
FETCH NEXT FROM iniciales INTO @codigo, @cantidad;
WHILE @@FETCH_STATUS = 0
BEGIN
    EXEC #mover @codigo, 'INVENTARIO_INICIAL', @cantidad, @f;
    FETCH NEXT FROM iniciales INTO @codigo, @cantidad;
END;

-- Ingreso vigente: sube el stock y el costo del agua de 0,25 a 0,27 (RF-10)
SELECT @proveedor = id_proveedor FROM dbo.proveedor WHERE nombre_proveedor LIKE N'Distribuidora%';
SELECT @fecha = DATEADD(DAY, -5, @hoy), @f = DATEADD(HOUR, 10, DATEADD(DAY, -5, @hoy));
INSERT INTO @l SELECT p.id_producto, 24, d.costo, p.costo
  FROM (VALUES ('2900000000001', 0.27), ('2900000000003', 0.40)) AS d (codigo, costo)
  JOIN dbo.producto p ON p.codigo_barras = d.codigo;
EXEC dbo.usp_ingreso_registrar @proveedor, @admin, '001-001-000000101', @fecha, 16.08, @l, @f, @ingreso OUTPUT;
UPDATE p SET stock = p.stock + l.cantidad, costo = l.costo_unitario
  FROM dbo.producto p JOIN @l l ON l.id_producto = p.id_producto;

-- Ingreso anulado: el stock y el costo quedan como estaban (RF-11)
SELECT @proveedor = id_proveedor FROM dbo.proveedor WHERE nombre_proveedor LIKE N'Papelería%';
SELECT @fecha = DATEADD(DAY, -4, @hoy), @f = DATEADD(HOUR, 11, DATEADD(DAY, -4, @hoy));
DELETE FROM @l;
INSERT INTO @l SELECT id_producto, 20, 0.22, costo FROM dbo.producto WHERE codigo_barras = '2900000000042';
EXEC dbo.usp_ingreso_registrar @proveedor, @admin, '002-001-000000055', @fecha, 4.40, @l, @f, @ingreso OUTPUT;
SET @f = DATEADD(MINUTE, 20, @f);
EXEC dbo.usp_ingreso_anular @ingreso, N'Factura registrada por error', @f;

-- Tres dias con la caja cerrada. El segundo tiene un faltante de 1,00
SET @i = 3;
WHILE @i >= 1
BEGIN
    SET @dia = DATEADD(DAY, -@i, @hoy);
    INSERT INTO dbo.caja (id_usuario_apertura, fecha_apertura, monto_inicial)
    VALUES (@cajero, DATEADD(MINUTE, 450, @dia), 20.00);
    SET @caja = SCOPE_IDENTITY();
    SET @referencia = CONCAT('PRUEBA-', @i);
    SET @f = DATEADD(MINUTE,  490, @dia); EXEC #vender @caja, @f, '[[1,2],[11,1]]', 2.00;
    SET @f = DATEADD(MINUTE,  625, @dia); EXEC #vender @caja, @f, '[[41,1],[42,2],[43,2]]', 5.00;
    SET @f = DATEADD(MINUTE,  785, @dia); EXEC #vender @caja, @f, '[[4,1],[31,1],[33,1]]', NULL, @referencia;
    SET @f = DATEADD(MINUTE, 1060, @dia); EXEC #vender @caja, @f, '[[3,3],[12,2],[23,2]]', 10.00;
    SET @f = DATEADD(MINUTE, 1205, @dia);
    SET @contado = dbo.fn_efectivo_esperado(@caja) - CASE WHEN @i = 2 THEN 1 ELSE 0 END;
    EXEC dbo.usp_caja_cerrar @caja, @admin, @contado, @f;
    SET @i -= 1;
END;

-- Apertura de un paquete de 50 caramelos y una baja (RF-13, RF-12)
SET @f = DATEADD(HOUR, 9, DATEADD(DAY, -1, @hoy));
EXEC #mover 21, 'APERTURA_SALIDA', -1, @f;
EXEC #mover 25, 'APERTURA_ENTRADA', 50, @f;
SET @f = DATEADD(MINUTE, 30, @f);
EXEC #mover 6, 'BAJA', -2, @f, N'Envase roto';

-- Caja abierta de hoy, con una venta anulada (RF-21)
INSERT INTO dbo.caja (id_usuario_apertura, fecha_apertura, monto_inicial) VALUES (@cajero, @hoy, 20.00);
SET @caja = SCOPE_IDENTITY();
EXEC #vender @caja, @hoy, '[[25,10],[24,5]]', 1.00;
EXEC #vender @caja, @hoy, '[[52,1],[51,2]]', NULL;
EXEC #vender @caja, @hoy, '[[7,2]]', 5.00, NULL, @venta OUTPUT;
EXEC dbo.usp_venta_anular @venta, @admin, N'El cliente cambió de producto';
UPDATE p SET stock = p.stock + d.cantidad
  FROM dbo.producto p JOIN dbo.detalle_venta d ON d.id_producto = p.id_producto WHERE d.id_venta = @venta;

-- Productos solicitados (RF-15)
INSERT INTO dbo.producto_solicitado (id_producto, id_usuario, descripcion_producto, numero_solicitudes,
    estado_solicitud, fecha_primera_solicitud, fecha_ultima_solicitud)
VALUES (NULL, @cajero, N'Leche sin lactosa', 3, 'PENDIENTE', DATEADD(DAY, -3, @hoy), DATEADD(DAY, -1, @hoy)),
       ((SELECT id_producto FROM dbo.producto WHERE codigo_barras = '2900000000044'), @cajero, N'Borrador blanco', 1,
           'PENDIENTE', DATEADD(DAY, -1, @hoy), DATEADD(DAY, -1, @hoy)),
       (NULL, @cajero, N'Pilas AA', 2, 'ATENDIDA', DATEADD(DAY, -20, @hoy), DATEADD(DAY, -15, @hoy));

COMMIT;
GO
DROP PROCEDURE #mover;
DROP PROCEDURE #vender;
GO
