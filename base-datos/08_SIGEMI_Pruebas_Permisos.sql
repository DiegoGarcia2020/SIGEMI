-- =====================================================================
-- SIGEMI - Artefacto 12: pruebas del rol de la aplicacion (v1.1)
-- Ejecutar como sigemi_app en una base con 06_SIGEMI_Datos_Prueba.sql.
-- Comprueba que con permisos minimos funcionan las operaciones de los
-- servicios y que lo demas se rechaza. Al final deshace todo (ROLLBACK).
-- =====================================================================
\set ON_ERROR_STOP on
\set VERBOSITY terse
SET client_min_messages = notice;
BEGIN;
DO $prueba$
DECLARE
    v_caso RECORD;
BEGIN
    FOR v_caso IN
        SELECT * FROM (VALUES
            (TRUE, 'A01 bloquear la caja abierta (vender, anular)', $q$SELECT 1 FROM caja
                WHERE estado_caja = 'ABIERTA' FOR SHARE$q$),
            (TRUE, 'A02 bloquear productos en orden de id', $q$SELECT 1 FROM producto WHERE id_producto IN (1, 2)
                ORDER BY id_producto FOR UPDATE$q$),
            (TRUE, 'A03 registrar una venta y descontar el stock', $q$
    WITH v AS (INSERT INTO venta (id_caja, id_usuario_venta, total_venta, forma_pago, monto_recibido)
               SELECT id_caja, 2, 1.00, 'EFECTIVO', 1.00 FROM caja WHERE estado_caja = 'ABIERTA' RETURNING id_venta),
         d AS (INSERT INTO detalle_venta (id_venta, id_producto, cantidad, precio_unitario, costo_unitario)
               SELECT id_venta, 1, 2, 0.50, 0.27 FROM v)
    UPDATE producto SET stock = stock - 2 WHERE id_producto = 1$q$),
            (TRUE, 'A04 anular una venta (F04)', $q$
    UPDATE venta SET estado_venta = 'ANULADA', id_usuario_anulacion = 1, motivo_anulacion = 'Prueba'
        WHERE id_venta = (SELECT MAX(id_venta) FROM venta)$q$),
            (TRUE, 'A05 registrar un ingreso', $q$
    WITH i AS (INSERT INTO ingreso (id_proveedor, id_usuario_registro, numero_factura, fecha_factura, total_ingreso)
               VALUES (1, 1, 'PRUEBA-A05', CURRENT_DATE, 1) RETURNING id_ingreso)
    INSERT INTO detalle_ingreso (id_ingreso, id_producto, cantidad, costo_unitario, costo_anterior) SELECT id_ingreso,
        1, 1, 0.27, 0.27 FROM i$q$),
            (TRUE, 'A06 registrar una baja', $q$
    INSERT INTO movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante,
        motivo) VALUES (1, 1, 'BAJA', -1, 1, 'Prueba')$q$),
            (TRUE, 'A07 cerrar la caja (F07 calcula el esperado)', $q$
    UPDATE caja SET estado_caja = 'CERRADA', id_usuario_cierre = 1, efectivo_contado = 20
        WHERE estado_caja = 'ABIERTA'$q$),
            (TRUE, 'A08 desactivar un usuario', $q$UPDATE usuario SET activo = FALSE
                WHERE nombre_usuario = 'cajero.prueba'$q$),
            (TRUE, 'A09 cambiar el rol de un usuario (F15 bloquea la fila del rol)', $q$
    UPDATE usuario SET activo = TRUE, id_rol = (SELECT id_rol FROM rol WHERE nombre_rol = 'ADMINISTRADOR')
        WHERE nombre_usuario = 'cajero.prueba'$q$),
            (TRUE, 'A10 panel y reportes', $q$
    SELECT 1 FROM fn_panel_del_dia(), fn_reporte_ventas(CURRENT_DATE - 30, CURRENT_DATE),
        fn_productos_mas_vendidos(CURRENT_DATE - 30, CURRENT_DATE),
           fn_reporte_bajas(CURRENT_DATE - 30, CURRENT_DATE), vw_inventario, vw_productos_stock_bajo LIMIT 1$q$),
            (FALSE, 'N01 borrar una venta', $q$DELETE FROM venta$q$),
            (FALSE, 'N02 vaciar una tabla', $q$TRUNCATE movimiento_inventario$q$),
            (FALSE, 'N03 modificar el detalle de una venta', $q$UPDATE detalle_venta SET cantidad = 1$q$),
            (FALSE, 'N04 modificar un movimiento', $q$UPDATE movimiento_inventario SET cantidad = 1$q$),
            (FALSE, 'N05 crear un rol de acceso', $q$INSERT INTO rol (nombre_rol) VALUES ('OTRO')$q$),
            (FALSE, 'N06 desactivar un disparador', $q$ALTER TABLE venta DISABLE TRIGGER trg_venta_validar_cambio$q$),
            (FALSE, 'N07 crear una tabla', $q$CREATE TABLE public.intrusa (a INTEGER)$q$),
            (FALSE, 'N08 eliminar una tabla', $q$DROP TABLE producto_solicitado$q$),
            (FALSE, 'N09 cambiar una funcion', $q$ALTER FUNCTION fn_efectivo_esperado(INTEGER) RENAME TO otra$q$),
            (FALSE, 'N10 actuar como sigemi_admin', $q$SET LOCAL ROLE sigemi_admin$q$)
        ) AS c (permitido, caso, sentencia)
    LOOP
        BEGIN
            EXECUTE v_caso.sentencia;
            SET CONSTRAINTS ALL IMMEDIATE;  -- revisa ahora F08 y F09
            SET CONSTRAINTS ALL DEFERRED;
        EXCEPTION
            WHEN insufficient_privilege THEN
                IF v_caso.permitido THEN
                    RAISE EXCEPTION 'FALLA  %: %', v_caso.caso, SQLERRM;
                END IF;
                RAISE NOTICE 'OK     % -> %', v_caso.caso, SQLERRM;
                CONTINUE;
        END;
        IF NOT v_caso.permitido THEN
            RAISE EXCEPTION 'FALLA  %: se permitio', v_caso.caso;
        END IF;
        RAISE NOTICE 'OK     %', v_caso.caso;
    END LOOP;
END;
$prueba$;
ROLLBACK;
