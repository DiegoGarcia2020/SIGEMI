-- =====================================================================
-- SIGEMI - Artefacto 12: pruebas de la cuenta de la aplicacion (v2.0)
-- Ejecutar como sigemi_app en una base con 06_SIGEMI_Datos_Prueba.sql.
-- Comprueba que con permisos minimos funcionan las operaciones de los
-- servicios (A) y que lo demas se rechaza por permisos (N). Cada caso se
-- deshace al terminar.
-- =====================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF ORIGINAL_LOGIN() <> 'sigemi_app' THROW 51023, 'Este script se ejecuta con la cuenta sigemi_app', 1;

DECLARE @casos TABLE (n INT IDENTITY(1,1) PRIMARY KEY, permitido BIT, caso NVARCHAR(100), sentencia NVARCHAR(MAX));
INSERT INTO @casos (permitido, caso, sentencia) VALUES
(1, N'A01 leer la caja abierta', N'SELECT @n = COUNT(*) FROM dbo.caja WHERE estado_caja = ''ABIERTA'''),
(1, N'A02 bloquear productos en orden de id', N'SELECT @n = COUNT(*) FROM dbo.producto WITH (UPDLOCK, REPEATABLEREAD) WHERE id_producto IN (1, 2)'),
(1, N'A03 registrar una venta y descontar el stock', N'DECLARE @l dbo.tipo_linea_venta, @c INT = (SELECT id_caja FROM dbo.caja WHERE estado_caja = ''ABIERTA'');
    INSERT INTO @l VALUES (1, 2, 0.50, 0.27);
    EXEC dbo.usp_venta_registrar @id_caja = @c, @id_usuario = 2, @total_venta = 1.00, @forma_pago = ''EFECTIVO'', @monto_recibido = 1.00, @lineas = @l;
    UPDATE dbo.producto SET stock = stock - 2 WHERE id_producto = 1'),
(1, N'A04 anular una venta', N'DECLARE @v INT = (SELECT MAX(id_venta) FROM dbo.venta WHERE estado_venta = ''CONFIRMADA''); EXEC dbo.usp_venta_anular @v, 1, N''Prueba'''),
(1, N'A05 registrar y anular un ingreso', N'DECLARE @l dbo.tipo_linea_ingreso, @i INT; INSERT INTO @l VALUES (1, 1, 0.27, 0.27);
    EXEC dbo.usp_ingreso_registrar 1, 1, ''PRUEBA-A05'', ''2026-01-01'', 1, @l, @id_ingreso = @i OUTPUT; EXEC dbo.usp_ingreso_anular @i, N''Prueba'''),
(1, N'A06 registrar una baja', N'INSERT INTO dbo.movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante, motivo) VALUES (1, 1, ''BAJA'', -1, 1, N''Prueba'')'),
(1, N'A07 cerrar la caja y abrir otra', N'DECLARE @c INT = (SELECT id_caja FROM dbo.caja WHERE estado_caja = ''ABIERTA''); EXEC dbo.usp_caja_cerrar @c, 1, 20;
    INSERT INTO dbo.caja (id_usuario_apertura, monto_inicial) VALUES (2, 20)'),
(1, N'A08 desactivar un usuario', N'UPDATE dbo.usuario SET activo = 0 WHERE nombre_usuario = ''cajero.prueba'''),
(1, N'A09 cambiar el rol de un usuario', N'UPDATE dbo.usuario SET id_rol = (SELECT id_rol FROM dbo.rol WHERE nombre_rol = ''ADMINISTRADOR'') WHERE nombre_usuario = ''cajero.prueba'''),
(1, N'A10 panel, reportes y funciones de apoyo', N'DECLARE @h DATE = SYSDATETIME(), @d DATE = DATEADD(DAY, -30, SYSDATETIME());
    SELECT @n = (SELECT COUNT(*) FROM dbo.fn_panel_del_dia(@h)) + (SELECT COUNT(*) FROM dbo.fn_reporte_ventas(@d, @h)) + (SELECT COUNT(*) FROM dbo.fn_productos_mas_vendidos(@d, @h, 10))
         + (SELECT COUNT(*) FROM dbo.fn_reporte_bajas(@d, @h)) + (SELECT COUNT(*) FROM dbo.vw_inventario) + (SELECT COUNT(*) FROM dbo.vw_productos_stock_bajo)
         + dbo.fn_usuario_tiene_rol(1, ''ADMINISTRADOR'') + CAST(dbo.fn_efectivo_esperado(1) AS INT)'),
(0, N'N01 borrar una venta', N'DELETE FROM dbo.venta'),
(0, N'N02 vaciar una tabla', N'TRUNCATE TABLE dbo.movimiento_inventario'),
(0, N'N03 modificar el detalle de una venta', N'UPDATE dbo.detalle_venta SET cantidad = 1'),
(0, N'N04 modificar un movimiento', N'UPDATE dbo.movimiento_inventario SET cantidad = 1'),
(0, N'N05 crear un rol de acceso', N'INSERT INTO dbo.rol (nombre_rol) VALUES (''OTRO'')'),
(0, N'N06 desactivar un disparador', N'DISABLE TRIGGER dbo.trg_venta_validar_cambio ON dbo.venta'),
(0, N'N07 crear una tabla', N'CREATE TABLE dbo.intrusa (a INT)'),
(0, N'N08 eliminar una tabla', N'DROP TABLE dbo.producto_solicitado'),
(0, N'N09 cambiar una funcion', N'DROP FUNCTION dbo.fn_efectivo_esperado'),
(0, N'N10 actuar como el duenio de la base', N'EXECUTE AS USER = ''dbo'''),
(0, N'N11 insertar una venta sin el procedimiento', N'INSERT INTO dbo.venta (id_caja, id_usuario_venta, total_venta, forma_pago, monto_recibido) VALUES (4, 2, 1, ''EFECTIVO'', 1)'),
(0, N'N12 anular una venta sin el procedimiento', N'UPDATE dbo.venta SET estado_venta = ''ANULADA'''),
(0, N'N13 cerrar la caja sin el procedimiento', N'UPDATE dbo.caja SET estado_caja = ''CERRADA'''),
(0, N'N14 respaldar la base', N'BACKUP DATABASE $(BASE) TO DISK = ''NUL''');

DECLARE @n INT = 1, @permitido BIT, @caso NVARCHAR(100), @sentencia NVARCHAR(MAX), @error INT, @texto NVARCHAR(2048);
WHILE @n <= (SELECT COUNT(*) FROM @casos)
BEGIN
    SELECT @permitido = permitido, @caso = caso, @sentencia = sentencia, @error = NULL, @texto = NULL FROM @casos WHERE n = @n;
    BEGIN TRY
        IF @caso NOT LIKE N'N14%' BEGIN TRANSACTION;   -- BACKUP no se admite dentro de una transaccion
        EXEC sys.sp_executesql @sentencia, N'@n INT', 0;
        IF @@TRANCOUNT > 0 ROLLBACK;
    END TRY
    BEGIN CATCH
        SELECT @error = ERROR_NUMBER(), @texto = ERROR_MESSAGE();
        IF XACT_STATE() <> 0 ROLLBACK;
    END CATCH;
    -- 229 y 262: permiso denegado (BACKUP termina con 3013). 1088, 3701 y 15517: no existe o no tiene permiso
    IF (@permitido = 1 AND @error IS NOT NULL) OR (@permitido = 0 AND COALESCE(@error, 0) NOT IN (229, 262, 1088, 3013, 3701, 15517))
    BEGIN
        SET @texto = CONCAT(N'FALLA  ', @caso, N': ', COALESCE(CONCAT(@error, N' ', @texto), N'se permitio'));
        THROW 60000, @texto, 1;
    END;
    PRINT CONCAT(N'OK     ', @caso, N' -> ' + @texto);
    SET @n += 1;
END;
GO
