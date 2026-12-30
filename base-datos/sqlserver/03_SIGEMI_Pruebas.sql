-- =====================================================================
-- SIGEMI - Artefacto 9: pruebas del modelo fisico (version 2.0)
-- Ejecutar en una base de pruebas vacia, despues de 01 y 02:
--   sqlcmd -S .\SQLEXPRESS -d SIGEMI_PRUEBAS -E -C -b -I -f 65001 -i 03_SIGEMI_Pruebas.sql
-- Las pruebas de concurrencia (C1 a C8) estan en 03_SIGEMI_Concurrencia.ps1.
-- Los casos que deben fallar se ejecutan en una transaccion propia que se
-- deshace, y se comprueba que el error sea el esperado. Una prueba que no se
-- cumple lanza un error con FALLA y, con -b, sqlcmd se detiene.
-- Los numeros P01 a P72 son los de la version 1.6; las que cambian de
-- sentido lo indican. P73 a P80 son nuevas.
-- =====================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO
CREATE PROCEDURE #debe_fallar @caso NVARCHAR(200), @sql NVARCHAR(MAX), @mensaje NVARCHAR(200) = NULL,
    @numero INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @texto NVARCHAR(2048), @error INT;
    BEGIN TRY
        BEGIN TRANSACTION;
        EXEC sys.sp_executesql @sql;
        ROLLBACK;
    END TRY
    BEGIN CATCH
        SELECT @texto = ERROR_MESSAGE(), @error = ERROR_NUMBER();
        IF XACT_STATE() <> 0 ROLLBACK;
    END CATCH;
    IF @texto IS NULL
        SET @texto = N'FALLA  ' + @caso + N': se esperaba un error';
    ELSE IF CHARINDEX(@mensaje, @texto) = 0 OR @numero <> @error
        SET @texto = N'FALLA  ' + @caso + N': fallo por otra causa -> ' + CAST(@error AS NVARCHAR(10)) + N' ' + @texto;
    ELSE
    BEGIN
        PRINT N'OK     ' + @caso + N' -> ' + @texto;
        RETURN;
    END;
    THROW 60000, @texto, 1;
END;
GO
CREATE PROCEDURE #verificar @caso NVARCHAR(200), @condicion BIT, @detalle NVARCHAR(200) = NULL
AS
BEGIN
    DECLARE @texto NVARCHAR(500) = @caso;
    IF @detalle IS NOT NULL SET @texto = CONCAT(@caso, N' -> ', @detalle);
    IF @condicion = 1
    BEGIN
        PRINT N'OK     ' + @texto;
        RETURN;
    END;
    SET @texto = N'FALLA  ' + @texto;
    THROW 60000, @texto, 1;
END;
GO

-- ---------------------------------------------------------------------
-- 1. Datos de prueba validos
-- ---------------------------------------------------------------------
INSERT INTO dbo.usuario (id_rol, nombre_usuario, nombre_completo, contrasena_hash)
SELECT id_rol, 'admin', N'Administrador de prueba', REPLICATE('x', 60) FROM dbo.rol WHERE nombre_rol = 'ADMINISTRADOR';
INSERT INTO dbo.usuario (id_rol, nombre_usuario, nombre_completo, contrasena_hash)
SELECT id_rol, 'cajero', N'Cajero de prueba', REPLICATE('x', 60) FROM dbo.rol WHERE nombre_rol = 'CAJERO';

INSERT INTO dbo.categoria (nombre_categoria) VALUES (N'Bebidas'), (N'Snacks');
INSERT INTO dbo.producto (id_categoria, codigo_barras, nombre_producto, costo, precio_venta, stock, stock_minimo)
VALUES (1, '7861001', N'Agua 500 ml', 0.30, 0.50, 40, 5),
       (2, '7861002', N'Galletas paquete x12', 2.40, 3.00, 3, 5);
INSERT INTO dbo.producto (id_categoria, id_producto_paquete, codigo_barras, nombre_producto, costo, precio_venta,
    stock, stock_minimo, unidades_por_paquete)
VALUES (2, 2, '7861003', N'Galleta suelta', 0.20, 0.30, 0, 10, 12);
INSERT INTO dbo.proveedor (nombre_proveedor, telefono, ruc) VALUES (N'Distribuidora Quevedo', '0991234567', '1201234567001');

-- Ingreso y ventas con sus procedimientos
DECLARE @li dbo.tipo_linea_ingreso, @hoy DATE = SYSDATETIME();
INSERT INTO @li VALUES (1, 40, 0.30, 0.30);
BEGIN TRANSACTION;
EXEC dbo.usp_ingreso_registrar @id_proveedor = 1, @id_usuario = 1, @numero_factura = '001-001-000123',
    @fecha_factura = @hoy, @total_ingreso = 12.00, @lineas = @li;
COMMIT;

INSERT INTO dbo.caja (id_usuario_apertura, monto_inicial) VALUES (2, 20.00);
DECLARE @lv dbo.tipo_linea_venta;
INSERT INTO @lv VALUES (1, 2, 0.50, 0.30), (2, 1, 3.00, 2.40);
BEGIN TRANSACTION;
EXEC dbo.usp_venta_registrar @id_caja = 1, @id_usuario = 2, @total_venta = 4.00, @forma_pago = 'EFECTIVO',
    @monto_recibido = 5.00, @lineas = @lv;
COMMIT;
DELETE FROM @lv;
INSERT INTO @lv VALUES (1, 3, 0.50, 0.30);
BEGIN TRANSACTION;
EXEC dbo.usp_venta_registrar @id_caja = 1, @id_usuario = 2, @total_venta = 1.50, @forma_pago = 'TRANSFERENCIA',
    @referencia_transferencia = '000458213', @transferencia_confirmada = 1, @lineas = @lv;
COMMIT;

-- Apertura de un paquete de galletas (RF-13): sale 1 paquete y entran 12 sueltas
BEGIN TRANSACTION;
UPDATE dbo.producto SET stock = stock - 1 WHERE id_producto = 2;
INSERT INTO dbo.movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante)
VALUES (2, 1, 'APERTURA_SALIDA', -1, 2);
UPDATE dbo.producto SET stock = stock + 12 WHERE id_producto = 3;
INSERT INTO dbo.movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante)
VALUES (3, 1, 'APERTURA_ENTRADA', 12, 12);
COMMIT;

-- Baja del mes (RF-12)
BEGIN TRANSACTION;
UPDATE dbo.producto SET stock = stock - 1 WHERE id_producto = 1;
INSERT INTO dbo.movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante, motivo)
VALUES (1, 1, 'BAJA', -1, 39, N'Botella rota');
COMMIT;
PRINT N'OK     datos validos registrados (ingreso, ventas, apertura de paquete y baja)';
GO

-- ---------------------------------------------------------------------
-- 2. Casos que deben fallar (caja 1 abierta)
-- ---------------------------------------------------------------------
EXEC #debe_fallar N'P01 rol fuera de dominio', N'INSERT INTO dbo.rol (nombre_rol) VALUES (''BODEGUERO'')', N'ck_rol_nombre';
EXEC #debe_fallar N'P02 nombre de usuario repetido', N'INSERT INTO dbo.usuario (id_rol, nombre_usuario, nombre_completo, contrasena_hash) VALUES (2, ''cajero'', N''Otro'', ''x'')', N'ak_nombre_usuario';
EXEC #debe_fallar N'P03 codigo de barras repetido', N'INSERT INTO dbo.producto (id_categoria, codigo_barras, nombre_producto, costo, precio_venta) VALUES (1, ''7861001'', N''Otra agua'', 0.3, 0.5)', N'ak_codigo_barras';
EXEC #debe_fallar N'P04 precio de venta en cero', N'INSERT INTO dbo.producto (id_categoria, codigo_barras, nombre_producto, costo, precio_venta) VALUES (1, ''999'', N''X'', 0.3, 0)', N'ck_producto_precio';
EXEC #debe_fallar N'P05 stock negativo', N'UPDATE dbo.producto SET stock = -1 WHERE id_producto = 1', N'ck_producto_stock';
EXEC #debe_fallar N'P06 suelto sin unidades por paquete', N'INSERT INTO dbo.producto (id_categoria, id_producto_paquete, codigo_barras, nombre_producto, costo, precio_venta) VALUES (2, 2, ''998'', N''X'', 0.2, 0.3)', N'ck_producto_unidades';
EXEC #debe_fallar N'P07 paquete que es suelto', N'INSERT INTO dbo.producto (id_categoria, id_producto_paquete, codigo_barras, nombre_producto, costo, precio_venta, unidades_por_paquete) VALUES (2, 3, ''997'', N''X'', 0.2, 0.3, 2)', N'es suelto', 51012;
EXEC #debe_fallar N'P08 eliminar un producto', N'DELETE FROM dbo.producto WHERE id_producto = 3', N'no permite DELETE', 51001;
EXEC #debe_fallar N'P09 factura repetida del proveedor', N'DECLARE @l dbo.tipo_linea_ingreso; INSERT INTO @l VALUES (1, 1, 0.3, 0.3); EXEC dbo.usp_ingreso_registrar 1, 1, ''001-001-000123'', ''2026-01-01'', 1, @l', N'ak_factura_proveedor';
EXEC #debe_fallar N'P10 ingreso sin detalle', N'DECLARE @l dbo.tipo_linea_ingreso; EXEC dbo.usp_ingreso_registrar 1, 1, ''001-001-000999'', ''2026-01-01'', 1, @l', N'no tiene productos', 51009;
EXEC #debe_fallar N'P11 baja sin motivo', N'INSERT INTO dbo.movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante) VALUES (1, 1, ''BAJA'', -1, 38)', N'ck_movimiento_motivo';
EXEC #debe_fallar N'P12 baja con cantidad positiva', N'INSERT INTO dbo.movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante, motivo) VALUES (1, 1, ''BAJA'', 1, 38, N''Vencido'')', N'ck_movimiento_cantidad';
EXEC #debe_fallar N'P13 segunda caja abierta', N'INSERT INTO dbo.caja (id_usuario_apertura, monto_inicial) VALUES (2, 10)', N'ux_caja_una_abierta';
EXEC #debe_fallar N'P14 venta sin detalle', N'DECLARE @l dbo.tipo_linea_venta; EXEC dbo.usp_venta_registrar @id_caja = 1, @id_usuario = 2, @total_venta = 1, @forma_pago = ''EFECTIVO'', @monto_recibido = 1, @lineas = @l', N'no tiene productos', 51009;
EXEC #debe_fallar N'P15 total distinto de las lineas', N'DECLARE @l dbo.tipo_linea_venta; INSERT INTO @l VALUES (1, 1, 0.50, 0.30); EXEC dbo.usp_venta_registrar @id_caja = 1, @id_usuario = 2, @total_venta = 9.99, @forma_pago = ''EFECTIVO'', @monto_recibido = 10, @lineas = @l', N'no coincide', 51010;
EXEC #debe_fallar N'P16 efectivo recibido menor al total', N'DECLARE @l dbo.tipo_linea_venta; INSERT INTO @l VALUES (1, 10, 0.50, 0.30); EXEC dbo.usp_venta_registrar @id_caja = 1, @id_usuario = 2, @total_venta = 5, @forma_pago = ''EFECTIVO'', @monto_recibido = 4, @lineas = @l', N'ck_venta_efectivo';
EXEC #debe_fallar N'P17 transferencia sin confirmar', N'DECLARE @l dbo.tipo_linea_venta; INSERT INTO @l VALUES (1, 10, 0.50, 0.30); EXEC dbo.usp_venta_registrar @id_caja = 1, @id_usuario = 2, @total_venta = 5, @forma_pago = ''TRANSFERENCIA'', @lineas = @l', N'ck_venta_transferencia';
EXEC #debe_fallar N'P18 producto repetido en una venta', N'INSERT INTO dbo.detalle_venta (id_venta, id_producto, cantidad, precio_unitario, costo_unitario) VALUES (1, 1, 1, 0.50, 0.30)', N'ak_detalle_venta_producto';
EXEC #debe_fallar N'P19 modificar el total de una venta', N'UPDATE dbo.venta SET total_venta = 1 WHERE id_venta = 1', N'solo se anula', 51002;
EXEC #debe_fallar N'P20 anular sin motivo', N'EXEC dbo.usp_venta_anular 2, 1, NULL', N'ck_venta_anulacion';
EXEC #debe_fallar N'P21 cajero anula una venta', N'EXEC dbo.usp_venta_anular 2, 2, N''Error''', N'Solo un administrador', 51005;
EXEC #debe_fallar N'P22 eliminar una venta', N'DELETE FROM dbo.venta WHERE id_venta = 1', N'no permite DELETE', 51001;
EXEC #debe_fallar N'P23 modificar un detalle de venta', N'UPDATE dbo.detalle_venta SET cantidad = 5 WHERE id_venta = 1 AND id_producto = 1', N'no permite UPDATE', 51001;
EXEC #debe_fallar N'P24 cerrar caja sin efectivo contado', N'EXEC dbo.usp_caja_cerrar 1, 1, NULL', N'ck_caja_cierre';
EXEC #debe_fallar N'P25 cambiar monto inicial de la caja', N'UPDATE dbo.caja SET monto_inicial = 0 WHERE id_caja = 1', N'apertura', 51007;
EXEC #debe_fallar N'P29 agregar un producto a una venta ya registrada', N'INSERT INTO dbo.detalle_venta (id_venta, id_producto, cantidad, precio_unitario, costo_unitario) VALUES (1, 3, 1, 0.30, 0.20)', N'ya estaba registrada', 51011;
EXEC #debe_fallar N'P30 agregar un producto a un ingreso ya registrado', N'INSERT INTO dbo.detalle_ingreso (id_ingreso, id_producto, cantidad, costo_unitario, costo_anterior) VALUES (1, 2, 1, 2.40, 2.40)', N'ya estaba registrado', 51011;
EXEC #debe_fallar N'P31 producto que es su propio paquete', N'UPDATE dbo.producto SET id_producto_paquete = 1, unidades_por_paquete = 2 WHERE id_producto = 1', N'ck_producto_no_es_su_paquete';
EXEC #debe_fallar N'P32 un paquete se vuelve suelto', N'UPDATE dbo.producto SET id_producto_paquete = 1, unidades_por_paquete = 6 WHERE id_producto = 2', N'ya es paquete', 51012;
EXEC #debe_fallar N'P33 apertura de entrada en un producto que no es suelto', N'INSERT INTO dbo.movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante) VALUES (1, 1, ''APERTURA_ENTRADA'', 12, 51)', N'no es un producto suelto', 51014;
EXEC #debe_fallar N'P34 apertura de entrada que no es multiplo del paquete', N'INSERT INTO dbo.movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante) VALUES (3, 1, ''APERTURA_ENTRADA'', 5, 17)', N'no es multiplo', 51014;
EXEC #debe_fallar N'P35 apertura de salida en un producto que no es paquete', N'INSERT INTO dbo.movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante) VALUES (1, 1, ''APERTURA_SALIDA'', -1, 38)', N'no es paquete', 51014;
EXEC #debe_fallar N'P36 venta en efectivo marcada como transferencia', N'DECLARE @l dbo.tipo_linea_venta; INSERT INTO @l VALUES (1, 2, 0.50, 0.30); EXEC dbo.usp_venta_registrar @id_caja = 1, @id_usuario = 2, @total_venta = 1, @forma_pago = ''EFECTIVO'', @monto_recibido = 1, @transferencia_confirmada = 1, @lineas = @l', N'ck_venta_efectivo';
EXEC #debe_fallar N'P37 factura con fecha posterior al registro', N'DECLARE @l dbo.tipo_linea_ingreso, @f DATE = DATEADD(DAY, 1, SYSDATETIME()); INSERT INTO @l VALUES (1, 1, 0.3, 0.3); EXEC dbo.usp_ingreso_registrar 1, 1, ''001-001-000777'', @f, 1, @l', N'ck_ingreso_fecha_factura';
EXEC #debe_fallar N'P38 anulacion con fecha anterior a la venta', N'EXEC dbo.usp_venta_anular 2, 1, N''Error'', ''2020-01-01''', N'ck_venta_fecha_anulacion';
EXEC #debe_fallar N'P39 desactivar al ultimo administrador', N'UPDATE dbo.usuario SET activo = 0 WHERE nombre_usuario = ''admin''', N'ultimo administrador activo', 51013;
EXEC #debe_fallar N'P40 cambiar de rol al ultimo administrador', N'UPDATE dbo.usuario SET id_rol = (SELECT id_rol FROM dbo.rol WHERE nombre_rol = ''CAJERO'') WHERE nombre_usuario = ''admin''', N'ultimo administrador activo', 51013;

-- El inicio de sesion actualiza ultimo_acceso y no debe activar T18
UPDATE dbo.usuario SET ultimo_acceso = '2026-12-18T08:00:00' WHERE nombre_usuario = 'admin';
DECLARE @b BIT = CASE WHEN @@ROWCOUNT = 1 AND (SELECT ultimo_acceso FROM dbo.usuario WHERE nombre_usuario = 'admin')
    = '2026-12-18T08:00:00' THEN 1 END;
EXEC #verificar N'P41 actualizar el ultimo acceso del administrador', @b;
GO

-- ---------------------------------------------------------------------
-- 2b. Estados iniciales, valores no numericos, motivos y fechas (v1.3)
-- ---------------------------------------------------------------------
EXEC #debe_fallar N'P52 registrar una venta ya anulada (un cajero como anulador)', N'INSERT INTO dbo.venta (id_caja, id_usuario_venta, total_venta, forma_pago, monto_recibido, estado_venta, id_usuario_anulacion, motivo_anulacion, fecha_anulacion) VALUES (1, 2, 0.50, ''EFECTIVO'', 0.50, ''ANULADA'', 2, N''x'', DATEADD(SECOND, 1, SYSDATETIME()))', N'se registra en estado CONFIRMADA', 51006;
EXEC #debe_fallar N'P53 registrar un ingreso ya anulado', N'INSERT INTO dbo.ingreso (id_proveedor, id_usuario_registro, numero_factura, fecha_factura, total_ingreso, estado_ingreso, motivo_anulacion, fecha_anulacion) VALUES (1, 1, ''X-0053'', ''2026-01-01'', 1, ''ANULADO'', N''x'', DATEADD(SECOND, 1, SYSDATETIME()))', N'se registra en estado REGISTRADO', 51006;
EXEC #debe_fallar N'P54 registrar una caja ya cerrada con efectivo esperado inventado', N'INSERT INTO dbo.caja (id_usuario_apertura, monto_inicial, estado_caja, id_usuario_cierre, fecha_cierre, efectivo_esperado, efectivo_contado) VALUES (1, 20, ''CERRADA'', 1, DATEADD(SECOND, 1, SYSDATETIME()), -100, 20)', N'se registra en estado ABIERTA', 51006;
-- DECIMAL no tiene el valor especial NaN de PostgreSQL: el texto se rechaza al convertirlo
EXEC #debe_fallar N'P55 costo NaN', N'UPDATE dbo.producto SET costo = ''NaN'' WHERE id_producto = 1', NULL, 8114;
EXEC #debe_fallar N'P56 precio de venta NaN', N'UPDATE dbo.producto SET precio_venta = ''NaN'' WHERE id_producto = 1', NULL, 8114;
EXEC #debe_fallar N'P57 efectivo recibido NaN', N'DECLARE @l dbo.tipo_linea_venta; INSERT INTO @l VALUES (1, 2, 0.50, 0.30); EXEC dbo.usp_venta_registrar @id_caja = 1, @id_usuario = 2, @total_venta = 1, @forma_pago = ''EFECTIVO'', @monto_recibido = ''NaN'', @lineas = @l', NULL, 8114;
EXEC #debe_fallar N'P58 baja con motivo en blanco (espacios, tabulacion y salto de linea)', N'INSERT INTO dbo.movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante, motivo) VALUES (1, 1, ''BAJA'', -1, 38, N''  '' + NCHAR(9) + NCHAR(10))', N'ck_movimiento_motivo';
EXEC #debe_fallar N'P59 anular una venta con motivo en blanco (tabulacion)', N'DECLARE @m NVARCHAR(200) = NCHAR(9); EXEC dbo.usp_venta_anular 2, 1, @m', N'ck_venta_anulacion';
EXEC #debe_fallar N'P60 venta con fecha anterior a la apertura de la caja', N'DECLARE @l dbo.tipo_linea_venta, @f DATETIME2(3) = DATEADD(DAY, -1, SYSDATETIME()); INSERT INTO @l VALUES (1, 2, 0.50, 0.30); EXEC dbo.usp_venta_registrar @id_caja = 1, @id_usuario = 2, @total_venta = 1, @forma_pago = ''EFECTIVO'', @monto_recibido = 1, @lineas = @l, @fecha_venta = @f', N'anterior a la apertura', 51004;
GO
-- P61 a P63 y P66 (cambian en la v2.0): con bloqueos, las reglas valen en
-- cualquier nivel de aislamiento, y SNAPSHOT, donde no valdrian, esta cerrado.
SET TRANSACTION ISOLATION LEVEL SNAPSHOT;
EXEC #debe_fallar N'P61 la base no admite transacciones SNAPSHOT', N'UPDATE dbo.usuario SET activo = 0 WHERE nombre_usuario = ''admin''', NULL, 3952;
SET TRANSACTION ISOLATION LEVEL REPEATABLE READ;
DECLARE @esperado DECIMAL(10,2), @b BIT;
BEGIN TRANSACTION;
EXEC dbo.usp_caja_cerrar 1, 1, 24, @efectivo_esperado = @esperado OUTPUT;
ROLLBACK;
SET @b = CASE WHEN @esperado = 24.00 THEN 1 END;
EXEC #verificar N'P62 cerrar la caja en REPEATABLE READ calcula bien el efectivo', @b;
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
SET @esperado = NULL;
BEGIN TRANSACTION;
EXEC dbo.usp_caja_cerrar 1, 1, 24, @efectivo_esperado = @esperado OUTPUT;
ROLLBACK;
SET @b = CASE WHEN @esperado = 24.00 THEN 1 END;
EXEC #verificar N'P66 cerrar la caja en SERIALIZABLE calcula bien el efectivo', @b;
SET TRANSACTION ISOLATION LEVEL READ COMMITTED;
SET @b = (SELECT CASE WHEN is_read_committed_snapshot_on = 0 AND snapshot_isolation_state = 0 THEN 1 END
            FROM sys.databases WHERE database_id = DB_ID());
EXEC #verificar N'P63 la base trabaja con bloqueos (sin versiones de filas)', @b;
GO
-- P64 (cambia en la v2.0): antes comprobaba la regla del SAVEPOINT de PostgreSQL
DECLARE @l dbo.tipo_linea_venta, @error INT, @b BIT;
INSERT INTO @l VALUES (1, 1, 0.50, 0.30);
BEGIN TRY
    EXEC dbo.usp_venta_registrar @id_caja = 1, @id_usuario = 2, @total_venta = 0.50, @forma_pago = 'EFECTIVO',
        @monto_recibido = 1, @lineas = @l;
END TRY
BEGIN CATCH
    SET @error = ERROR_NUMBER();
END CATCH;
SET @b = CASE WHEN @error = 51015 AND (SELECT COUNT(*) FROM dbo.venta) = 2 THEN 1 END;
EXEC #verificar N'P64 registrar una venta fuera de la transaccion del servicio se rechaza', @b;
GO

-- ---------------------------------------------------------------------
-- 2c. Comprobante de transferencia (RF-18)
-- ---------------------------------------------------------------------
DECLARE @b BIT = (SELECT CASE WHEN referencia_transferencia = '000458213' THEN 1 END FROM dbo.venta WHERE id_venta = 2);
EXEC #verificar N'P67 la venta por transferencia guarda el numero de comprobante', @b;
DECLARE @l dbo.tipo_linea_venta, @id INT;
INSERT INTO @l VALUES (1, 1, 0.50, 0.30);
BEGIN TRANSACTION;
EXEC dbo.usp_venta_registrar @id_caja = 1, @id_usuario = 2, @total_venta = 0.50, @forma_pago = 'TRANSFERENCIA',
    @transferencia_confirmada = 1, @lineas = @l, @id_venta = @id OUTPUT;
SET @b = (SELECT CASE WHEN referencia_transferencia IS NULL AND forma_pago = 'TRANSFERENCIA' THEN 1 END
            FROM dbo.venta WHERE id_venta = @id);
ROLLBACK;
EXEC #verificar N'P68 transferencia sin numero de comprobante (es opcional)', @b;
EXEC #debe_fallar N'P69 venta en efectivo con numero de comprobante', N'DECLARE @l dbo.tipo_linea_venta; INSERT INTO @l VALUES (1, 2, 0.50, 0.30); EXEC dbo.usp_venta_registrar @id_caja = 1, @id_usuario = 2, @total_venta = 1, @forma_pago = ''EFECTIVO'', @monto_recibido = 1, @referencia_transferencia = ''000458214'', @lineas = @l', N'ck_venta_efectivo';
EXEC #debe_fallar N'P70 numero de comprobante en blanco (espacios y tabulacion)', N'DECLARE @l dbo.tipo_linea_venta, @r VARCHAR(30) = '' '' + CHAR(9) + '' ''; INSERT INTO @l VALUES (1, 2, 0.50, 0.30); EXEC dbo.usp_venta_registrar @id_caja = 1, @id_usuario = 2, @total_venta = 1, @forma_pago = ''TRANSFERENCIA'', @referencia_transferencia = @r, @transferencia_confirmada = 1, @lineas = @l', N'ck_venta_referencia';
EXEC #debe_fallar N'P71 cambiar el numero de comprobante al anular la venta', N'UPDATE dbo.venta SET estado_venta = ''ANULADA'', id_usuario_anulacion = 1, motivo_anulacion = N''Error'', fecha_anulacion = SYSDATETIME(), referencia_transferencia = ''999'' WHERE id_venta = 2', N'solo cambian', 51003;
GO

-- ---------------------------------------------------------------------
-- 2d. Indices
-- ---------------------------------------------------------------------
DECLARE @indices VARCHAR(MAX), @b BIT;
SELECT @indices = STRING_AGG(CAST(definicion AS VARCHAR(MAX)), '; ') WITHIN GROUP (ORDER BY definicion)
  FROM (SELECT i.name + ' ' + OBJECT_NAME(i.object_id) + '(' + c.name + ')' COLLATE DATABASE_DEFAULT AS definicion
          FROM sys.indexes i
          JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
          JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
          JOIN sys.tables t ON t.object_id = i.object_id
         WHERE i.name LIKE 'ix[_]%') d;
SET @b = CASE WHEN @indices = 'ix_detalle_ingreso_producto detalle_ingreso(id_producto); ix_detalle_venta_producto detalle_venta(id_producto); ix_ingreso_fecha ingreso(fecha_registro); ix_movimiento_fecha movimiento_inventario(fecha_movimiento); ix_venta_caja venta(id_caja); ix_venta_fecha venta(fecha_venta)' THEN 1 END;
EXEC #verificar N'P72 los indices de rendimiento son los 6 del diseno', @b;
SET @b = CASE WHEN (SELECT COUNT(*) FROM sys.indexes i JOIN sys.tables t ON t.object_id = i.object_id WHERE i.index_id > 0) = 26 THEN 1 END;
EXEC #verificar N'P72 la base tiene 26 indices: 12 de claves primarias, 7 de alternas, ux_caja_una_abierta y 6 de rendimiento', @b;
GO

-- ---------------------------------------------------------------------
-- 2e. Nuevas en la version 2.0
-- ---------------------------------------------------------------------
EXEC #debe_fallar N'P73 cerrar la caja con un efectivo esperado inventado', N'UPDATE dbo.caja SET estado_caja = ''CERRADA'', id_usuario_cierre = 1, fecha_cierre = SYSDATETIME(), efectivo_contado = 24, efectivo_esperado = 1 WHERE id_caja = 1', N'efectivo esperado', 51008;
EXEC #debe_fallar N'P74 estado escrito en minusculas', N'INSERT INTO dbo.producto_solicitado (id_usuario, descripcion_producto, estado_solicitud) VALUES (2, N''Pilas'', ''pendiente'')', N'ck_solicitud_estado';
EXEC #debe_fallar N'P75 categoria repetida con otras mayusculas y tilde', N'INSERT INTO dbo.categoria (nombre_categoria) VALUES (N''BEBÍDAS'')', N'ak_nombre_categoria';
EXEC #debe_fallar N'P76 RUC con letras', N'INSERT INTO dbo.proveedor (nombre_proveedor, ruc) VALUES (N''X'', ''12012345670AB'')', N'ck_proveedor_ruc';
EXEC #debe_fallar N'P77 telefono de menos de 7 digitos', N'INSERT INTO dbo.proveedor (nombre_proveedor, telefono) VALUES (N''X'', ''099123'')', N'ck_proveedor_telefono';
EXEC #debe_fallar N'P78 anular dos ventas a la vez, una de ellas por un cajero', N'UPDATE dbo.venta SET estado_venta = ''ANULADA'', id_usuario_anulacion = id_venta, motivo_anulacion = N''Error'', fecha_anulacion = SYSDATETIME() WHERE id_venta IN (1, 2)', N'Solo un administrador', 51005;
DECLARE @b BIT = CASE WHEN N'Piña' <> N'Pina' COLLATE DATABASE_DEFAULT AND N'café' = N'CAFE' COLLATE DATABASE_DEFAULT THEN 1 END;
EXEC #verificar N'P79 la busqueda ignora tildes y mayusculas, pero distingue la eñe', @b;
SET @b = (SELECT CASE WHEN numero_ventas = 2 AND productos_vendidos = 6 AND total_vendido = 5.50 AND ganancia = 1.60 THEN 1 END
            FROM dbo.fn_panel_del_dia(SYSDATETIME()));
EXEC #verificar N'P80 el panel del dia cuenta 2 ventas, 6 unidades, $5,50 vendidos y $1,60 de ganancia', @b;
BEGIN TRANSACTION;
UPDATE dbo.producto SET stock = 100000, costo = 100000 WHERE id_producto = 1;
SET @b = (SELECT CASE WHEN valor_inventario = 10000000000 THEN 1 END FROM dbo.vw_inventario WHERE id_producto = 1);
ROLLBACK;
EXEC #verificar N'P65 valor del inventario sin desborde', @b;
GO

-- ---------------------------------------------------------------------
-- 3. Busqueda de productos por cualquier parte del nombre (RF-07)
--    Es la consulta de ProductoDAO.Buscar. El DAO escapa %, _ y [ antes
--    de enviar el texto.
-- ---------------------------------------------------------------------
CREATE PROCEDURE #buscar @texto NVARCHAR(100), @ids VARCHAR(100) OUTPUT AS
EXEC sys.sp_executesql N'
SELECT @ids = STRING_AGG(CAST(id_producto AS VARCHAR(10)), '','')
  FROM (SELECT TOP (20) id_producto
          FROM dbo.producto
         WHERE activo = 1
           AND (codigo_barras = @codigo OR nombre_producto LIKE N''%'' + @texto + N''%'' ESCAPE N''\'')
         ORDER BY nombre_producto) p',
    N'@texto NVARCHAR(100), @codigo VARCHAR(100), @ids VARCHAR(100) OUTPUT', @texto, @texto, @ids OUTPUT;
GO
DECLARE @ids VARCHAR(100), @b BIT;
EXEC #buscar N'paquete', @ids OUTPUT; SET @b = CASE WHEN @ids = '2' THEN 1 END;
EXEC #verificar N'P42 "paquete" encuentra un producto por una palabra del medio del nombre', @b;
EXEC #buscar N'SUELTA', @ids OUTPUT; SET @b = CASE WHEN @ids = '3' THEN 1 END;
EXEC #verificar N'P43 "SUELTA" encuentra "Galleta suelta" sin distinguir mayusculas', @b;
EXEC #buscar N'7861001', @ids OUTPUT; SET @b = CASE WHEN @ids = '1' THEN 1 END;
EXEC #verificar N'P44 el codigo de barras exacto encuentra su producto', @b;
GO

-- ---------------------------------------------------------------------
-- 4. Anulacion de ingresos con ingresos posteriores (RF-11, IN-3)
--    Simula InventarioService.AnularIngreso con la consulta
--    IngresoDAO.CostoARestaurar. Devuelve el costo que se debe dejar en el
--    producto, o NULL si el costo no cambia.
-- ---------------------------------------------------------------------
CREATE PROCEDURE #costo_a_restaurar @id_producto INT, @id_ingreso INT, @costo DECIMAL(10,2) OUTPUT AS
BEGIN
    SET @costo = NULL;
    SELECT TOP (1) @costo = d.costo_anterior
      FROM dbo.detalle_ingreso d
      JOIN dbo.ingreso i ON i.id_ingreso = d.id_ingreso
     WHERE d.id_producto = @id_producto
       AND NOT EXISTS (                 -- no hay un ingreso vigente en ese punto o despues
           SELECT 1
             FROM dbo.detalle_ingreso d2
             JOIN dbo.ingreso i2 ON i2.id_ingreso = d2.id_ingreso
            WHERE d2.id_producto = @id_producto
              AND i2.estado_ingreso = 'REGISTRADO'
              AND (i2.fecha_registro > i.fecha_registro
                   OR (i2.fecha_registro = i.fecha_registro AND i2.id_ingreso >= i.id_ingreso)))
       AND NOT EXISTS (                 -- ni un ingreso vigente posterior al anulado
           SELECT 1
             FROM dbo.detalle_ingreso d3
             JOIN dbo.ingreso i3 ON i3.id_ingreso = d3.id_ingreso
             JOIN dbo.ingreso a  ON a.id_ingreso = @id_ingreso
            WHERE d3.id_producto = @id_producto
              AND i3.estado_ingreso = 'REGISTRADO'
              AND (i3.fecha_registro > a.fecha_registro
                   OR (i3.fecha_registro = a.fecha_registro AND i3.id_ingreso > a.id_ingreso)))
     ORDER BY i.fecha_registro, i.id_ingreso;
END;
GO
DECLARE @aceite INT, @a INT, @b INT, @c INT, @costo DECIMAL(10,2), @ok BIT, @hoy DATE = SYSDATETIME(),
        @l dbo.tipo_linea_ingreso, @sql NVARCHAR(MAX);
INSERT INTO dbo.producto (id_categoria, codigo_barras, nombre_producto, costo, precio_venta, stock, stock_minimo)
VALUES (1, '7861004', N'Aceite 1 L', 1.00, 1.80, 0, 2);
SET @aceite = SCOPE_IDENTITY();

-- Ingreso A: 10 unidades a $1,10 (costo anterior $1,00)
INSERT INTO @l VALUES (@aceite, 10, 1.10, 1.00);
BEGIN TRANSACTION;
EXEC dbo.usp_ingreso_registrar 1, 1, 'A-0001', @hoy, 11.00, @l, @id_ingreso = @a OUTPUT;
UPDATE dbo.producto SET stock = stock + 10, costo = 1.10 WHERE id_producto = @aceite;
COMMIT;
-- Ingreso B: 10 unidades a $1,20 (costo anterior $1,10)
DELETE FROM @l; INSERT INTO @l VALUES (@aceite, 10, 1.20, 1.10);
BEGIN TRANSACTION;
EXEC dbo.usp_ingreso_registrar 1, 1, 'B-0001', @hoy, 12.00, @l, @id_ingreso = @b OUTPUT;
UPDATE dbo.producto SET stock = stock + 10, costo = 1.20 WHERE id_producto = @aceite;
COMMIT;

-- Se anula A, que tiene un ingreso posterior vigente (B)
BEGIN TRANSACTION;
EXEC dbo.usp_ingreso_anular @a, N'Factura duplicada';
EXEC #costo_a_restaurar @aceite, @a, @costo OUTPUT;
UPDATE dbo.producto SET stock = stock - 10, costo = COALESCE(@costo, costo) WHERE id_producto = @aceite;
COMMIT;
SET @ok = (SELECT CASE WHEN @costo IS NULL AND costo = 1.20 AND stock = 10 THEN 1 END FROM dbo.producto WHERE id_producto = @aceite);
EXEC #verificar N'P45 anular un ingreso con otro posterior vigente no cambia el costo', @ok, N'costo $1,20 y stock 10';

-- Se anula B; su costo anterior ($1,10) venia de A, que esta anulado
BEGIN TRANSACTION;
EXEC dbo.usp_ingreso_anular @b, N'Mercaderia devuelta';
EXEC #costo_a_restaurar @aceite, @b, @costo OUTPUT;
UPDATE dbo.producto SET stock = stock - 10, costo = COALESCE(@costo, costo) WHERE id_producto = @aceite;
COMMIT;
SET @ok = (SELECT CASE WHEN costo = 1.00 AND stock = 0 THEN 1 END FROM dbo.producto WHERE id_producto = @aceite);
EXEC #verificar N'P46 anular el ultimo ingreso vuelve al costo previo al primer ingreso', @ok, N'costo $1,00 y stock 0';

-- Un ingreso cuyo stock ya se vendio no se puede anular (RN-03)
DELETE FROM @l; INSERT INTO @l VALUES (@aceite, 5, 1.20, 1.00);
BEGIN TRANSACTION;
EXEC dbo.usp_ingreso_registrar 1, 1, 'C-0001', @hoy, 6.00, @l, @id_ingreso = @c OUTPUT;
UPDATE dbo.producto SET stock = stock + 5, costo = 1.20 WHERE id_producto = @aceite;
COMMIT;
UPDATE dbo.producto SET stock = stock - 3 WHERE id_producto = @aceite;   -- se vendieron 3
SET @sql = CONCAT(N'EXEC dbo.usp_ingreso_anular ', @c, N', N''X''; UPDATE dbo.producto SET stock = stock - 5 WHERE id_producto = ', @aceite);
EXEC #debe_fallar N'P47 anular un ingreso cuyo stock ya se vendio', @sql, N'ck_producto_stock';
SET @ok = (SELECT CASE WHEN estado_ingreso = 'REGISTRADO' THEN 1 END FROM dbo.ingreso WHERE id_ingreso = @c);
EXEC #verificar N'P47 el ingreso sigue registrado', @ok;
GO

-- ---------------------------------------------------------------------
-- 5. Anulacion valida, cierre de caja y reportes
-- ---------------------------------------------------------------------
DECLARE @esperado DECIMAL(10,2), @b BIT, @hoy DATE = SYSDATETIME(), @mes DATE, @detalle NVARCHAR(200);
SET @mes = DATEFROMPARTS(YEAR(@hoy), MONTH(@hoy), 1);
BEGIN TRANSACTION;
EXEC dbo.usp_venta_anular 2, 1, N'Cliente devolvió el producto';
COMMIT;
BEGIN TRANSACTION;
EXEC dbo.usp_caja_cerrar 1, 1, 24.00, @efectivo_esperado = @esperado OUTPUT;
COMMIT;
SET @b = (SELECT CASE WHEN @esperado = 24.00 AND efectivo_esperado = 24.00 THEN 1 END FROM dbo.caja WHERE id_caja = 1);
EXEC #verificar N'efectivo esperado calculado al cerrar = $24,00', @b;

EXEC #debe_fallar N'P26 modificar una caja cerrada', N'UPDATE dbo.caja SET efectivo_contado = 30 WHERE id_caja = 1', N'ya esta cerrada', 51007;
EXEC #debe_fallar N'P27 vender en una caja cerrada', N'DECLARE @l dbo.tipo_linea_venta; INSERT INTO @l VALUES (1, 2, 0.50, 0.30); EXEC dbo.usp_venta_registrar @id_caja = 1, @id_usuario = 2, @total_venta = 1, @forma_pago = ''EFECTIVO'', @monto_recibido = 1, @lineas = @l', N'no esta abierta', 51004;
EXEC #debe_fallar N'P28 anular una venta de una caja cerrada', N'EXEC dbo.usp_venta_anular 1, 1, N''Error''', N'caja cerrada', 51004;
EXEC #debe_fallar N'P48 agregar un producto a una venta anulada', N'INSERT INTO dbo.detalle_venta (id_venta, id_producto, cantidad, precio_unitario, costo_unitario) VALUES (2, 3, 1, 0.30, 0.20)', N'ya estaba registrada', 51011;

SELECT @b = CASE WHEN SUM(CASE WHEN valor_inventario = stock * costo THEN 0 ELSE 1 END) = 0 THEN 1 END,
       @detalle = N'valor total = ' + CAST(SUM(valor_inventario) AS NVARCHAR(30)) FROM dbo.vw_inventario;
EXEC #verificar N'P49 valor del inventario = stock x costo en cada producto', @b, @detalle;
SET @b = CASE WHEN (SELECT COUNT(*) FROM dbo.vw_productos_stock_bajo) > 0
    AND NOT EXISTS (SELECT id_producto FROM dbo.vw_inventario WHERE stock_bajo = 1 EXCEPT SELECT id_producto FROM dbo.vw_productos_stock_bajo)
    AND NOT EXISTS (SELECT id_producto FROM dbo.vw_productos_stock_bajo EXCEPT SELECT id_producto FROM dbo.vw_inventario WHERE stock_bajo = 1) THEN 1 END;
EXEC #verificar N'P50 stock bajo coincide en la vista de inventario y en V01', @b;
SET @b = CASE WHEN (SELECT COUNT(*) FROM dbo.fn_reporte_bajas(@mes, @hoy)) = 1 THEN 1 END;
EXEC #verificar N'P51 bajas del mes', @b;
SET @b = CASE WHEN (SELECT total_vendido FROM dbo.fn_reporte_ventas(@hoy, @hoy)) = 4.00
               AND (SELECT SUM(ganancia) FROM dbo.fn_productos_mas_vendidos(@hoy, @hoy, 10)) = 1.00 THEN 1 END;
EXEC #verificar N'P51 los reportes de ventas y de mas vendidos no cuentan la venta anulada', @b;

INSERT INTO dbo.producto (id_categoria, codigo_barras, nombre_producto, costo, precio_venta, stock, activo)
SELECT TOP (1) id_categoria, 'P81-CON', N'Desactivado con stock', 0.70, 1.00, 4, 0 FROM dbo.categoria ORDER BY id_categoria;
INSERT INTO dbo.producto (id_categoria, codigo_barras, nombre_producto, costo, precio_venta, stock, activo)
SELECT TOP (1) id_categoria, 'P81-SIN', N'Desactivado sin stock', 0.70, 1.00, 0, 0 FROM dbo.categoria ORDER BY id_categoria;
SET @b = (SELECT CASE WHEN COUNT(*) = 1 AND SUM(valor_inventario) = 2.80 AND SUM(CAST(stock_bajo AS INT)) = 0 THEN 1 END
            FROM dbo.vw_inventario WHERE codigo_barras LIKE 'P81-%');
EXEC #verificar N'P81 el inventario cuenta un producto desactivado con stock, sin alerta de stock bajo', @b;
PRINT N'FIN    todas las pruebas se cumplieron';
GO
