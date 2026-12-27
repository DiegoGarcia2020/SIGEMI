-- =====================================================================
-- SIGEMI - Artefacto 9: pruebas del modelo fisico (version 1.6)
-- Ejecutar en una base de pruebas vacia, despues de 01 y 02:
--   psql -U postgres -d sigemi_pruebas -f 03_SIGEMI_Pruebas.sql
-- Para incluir las pruebas de concurrencia (seccion 6), pasar una
-- cadena de conexion para la segunda sesion:
--   psql -U postgres -d sigemi_pruebas -v conexion="dbname=sigemi_pruebas user=postgres password=CLAVE" -f 03_SIGEMI_Pruebas.sql
-- Cada prueba muestra OK. Los casos que deben fallar se ejecutan dentro
-- de un bloque que captura el error y comprueba que el mensaje sea el
-- esperado. v1.3: toda prueba que no se cumple lanza un error con FALLA,
-- asi que el script se detiene (ON_ERROR_STOP) y psql termina con error.
-- =====================================================================
\set ON_ERROR_STOP on
SET client_min_messages = warning;

CREATE OR REPLACE FUNCTION pg_temp.debe_fallar(p_caso TEXT, p_sql TEXT, p_mensaje TEXT DEFAULT NULL)
RETURNS TEXT LANGUAGE plpgsql AS $$
BEGIN
    BEGIN
        EXECUTE p_sql;
        SET CONSTRAINTS ALL IMMEDIATE;
    EXCEPTION WHEN OTHERS THEN
        SET CONSTRAINTS ALL DEFERRED;
        IF p_mensaje IS NOT NULL AND position(p_mensaje IN SQLERRM) = 0 THEN
            RAISE EXCEPTION 'FALLA  % : fallo por otra causa -> %', p_caso, SQLERRM;
        END IF;
        RETURN 'OK     ' || p_caso || ' -> ' || SQLERRM;
    END;
    SET CONSTRAINTS ALL DEFERRED;
    RAISE EXCEPTION 'FALLA  % : se esperaba un error', p_caso;
END;
$$;

CREATE OR REPLACE FUNCTION pg_temp.verificar(p_caso TEXT, p_condicion BOOLEAN, p_detalle TEXT DEFAULT '')
RETURNS TEXT LANGUAGE plpgsql AS $$
BEGIN
    IF p_condicion IS NOT TRUE THEN
        RAISE EXCEPTION 'FALLA  %', p_caso
            || CASE WHEN coalesce(p_detalle, '') <> '' THEN ' -> ' || p_detalle ELSE '' END;
    END IF;
    RETURN 'OK     ' || p_caso || CASE WHEN p_detalle <> '' THEN ' -> ' || p_detalle ELSE '' END;
END;
$$;

-- ---------------------------------------------------------------------
-- 1. Datos de prueba validos
-- ---------------------------------------------------------------------
INSERT INTO usuario (id_rol, nombre_usuario, nombre_completo, contrasena_hash)
SELECT id_rol, 'admin', 'Administrador de prueba', repeat('x', 60) FROM rol WHERE nombre_rol = 'ADMINISTRADOR';
INSERT INTO usuario (id_rol, nombre_usuario, nombre_completo, contrasena_hash)
SELECT id_rol, 'cajero', 'Cajero de prueba', repeat('x', 60) FROM rol WHERE nombre_rol = 'CAJERO';

INSERT INTO categoria (nombre_categoria) VALUES ('Bebidas'), ('Snacks');
INSERT INTO producto (id_categoria, codigo_barras, nombre_producto, costo, precio_venta, stock, stock_minimo)
VALUES (1, '7861001', 'Agua 500 ml', 0.30, 0.50, 40, 5),
       (2, '7861002', 'Galletas paquete x12', 2.40, 3.00, 3, 5);
INSERT INTO producto (id_categoria, id_producto_paquete, codigo_barras, nombre_producto, costo, precio_venta, stock, stock_minimo, unidades_por_paquete)
VALUES (2, 2, '7861003', 'Galleta suelta', 0.20, 0.30, 0, 10, 12);
INSERT INTO proveedor (nombre_proveedor, telefono, ruc) VALUES ('Distribuidora Quevedo', '0991234567', '1201234567001');

-- Ingreso con su detalle en la misma transaccion
BEGIN;
INSERT INTO ingreso (id_proveedor, id_usuario_registro, numero_factura, fecha_factura, total_ingreso)
VALUES (1, 1, '001-001-000123', CURRENT_DATE, 12.00);
INSERT INTO detalle_ingreso (id_ingreso, id_producto, cantidad, costo_unitario, costo_anterior)
VALUES (1, 1, 40, 0.30, 0.30);
COMMIT;

-- Caja y ventas
INSERT INTO caja (id_usuario_apertura, monto_inicial) VALUES (2, 20.00);
BEGIN;
INSERT INTO venta (id_caja, id_usuario_venta, total_venta, forma_pago, monto_recibido)
VALUES (1, 2, 4.00, 'EFECTIVO', 5.00);
INSERT INTO detalle_venta (id_venta, id_producto, cantidad, precio_unitario, costo_unitario)
VALUES (1, 1, 2, 0.50, 0.30), (1, 2, 1, 3.00, 2.40);
COMMIT;
BEGIN;
INSERT INTO venta (id_caja, id_usuario_venta, total_venta, forma_pago, referencia_transferencia, transferencia_confirmada)
VALUES (1, 2, 1.50, 'TRANSFERENCIA', '000458213', TRUE);
INSERT INTO detalle_venta (id_venta, id_producto, cantidad, precio_unitario, costo_unitario)
VALUES (2, 1, 3, 0.50, 0.30);
COMMIT;

-- Apertura de un paquete de galletas (RF-13): sale 1 paquete y entran 12 sueltas
BEGIN;
UPDATE producto SET stock = stock - 1 WHERE id_producto = 2;
INSERT INTO movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante)
VALUES (2, 1, 'APERTURA_SALIDA', -1, 2);
UPDATE producto SET stock = stock + 12 WHERE id_producto = 3;
INSERT INTO movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante)
VALUES (3, 1, 'APERTURA_ENTRADA', 12, 12);
COMMIT;

-- Baja del mes (RF-12)
BEGIN;
UPDATE producto SET stock = stock - 1 WHERE id_producto = 1;
INSERT INTO movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante, motivo)
VALUES (1, 1, 'BAJA', -1, 39, 'Botella rota');
COMMIT;

SELECT 'OK     datos validos registrados (ingreso, ventas, apertura de paquete y baja)' AS resultado;

-- ---------------------------------------------------------------------
-- 2. Casos que deben fallar (caja 1 abierta)
-- ---------------------------------------------------------------------
BEGIN;
SET CONSTRAINTS ALL DEFERRED;
SELECT pg_temp.debe_fallar('P01 rol fuera de dominio', $q$INSERT INTO rol (nombre_rol) VALUES ('BODEGUERO')$q$, 'ck_rol_nombre');
SELECT pg_temp.debe_fallar('P02 nombre de usuario repetido', $q$INSERT INTO usuario (id_rol, nombre_usuario, nombre_completo, contrasena_hash) VALUES (2, 'cajero', 'Otro', 'x')$q$, 'ak_nombre_usuario');
SELECT pg_temp.debe_fallar('P03 codigo de barras repetido', $q$INSERT INTO producto (id_categoria, codigo_barras, nombre_producto, costo, precio_venta) VALUES (1, '7861001', 'Otra agua', 0.3, 0.5)$q$, 'ak_codigo_barras');
SELECT pg_temp.debe_fallar('P04 precio de venta en cero', $q$INSERT INTO producto (id_categoria, codigo_barras, nombre_producto, costo, precio_venta) VALUES (1, '999', 'X', 0.3, 0)$q$, 'ck_producto_precio');
SELECT pg_temp.debe_fallar('P05 stock negativo', $q$UPDATE producto SET stock = -1 WHERE id_producto = 1$q$, 'ck_producto_stock');
SELECT pg_temp.debe_fallar('P06 suelto sin unidades por paquete', $q$INSERT INTO producto (id_categoria, id_producto_paquete, codigo_barras, nombre_producto, costo, precio_venta) VALUES (2, 2, '998', 'X', 0.2, 0.3)$q$, 'ck_producto_unidades');
SELECT pg_temp.debe_fallar('P07 paquete que es suelto', $q$INSERT INTO producto (id_categoria, id_producto_paquete, codigo_barras, nombre_producto, costo, precio_venta, unidades_por_paquete) VALUES (2, 3, '997', 'X', 0.2, 0.3, 2)$q$, 'es suelto');
SELECT pg_temp.debe_fallar('P08 eliminar un producto', $q$DELETE FROM producto WHERE id_producto = 3$q$, 'no permite la operacion DELETE');
SELECT pg_temp.debe_fallar('P09 factura repetida del proveedor', $q$INSERT INTO ingreso (id_proveedor, id_usuario_registro, numero_factura, fecha_factura, total_ingreso) VALUES (1, 1, '001-001-000123', CURRENT_DATE, 1)$q$, 'ak_factura_proveedor');
SELECT pg_temp.debe_fallar('P10 ingreso sin detalle', $q$INSERT INTO ingreso (id_proveedor, id_usuario_registro, numero_factura, fecha_factura, total_ingreso) VALUES (1, 1, '001-001-000999', CURRENT_DATE, 1)$q$, 'no tiene productos');
SELECT pg_temp.debe_fallar('P11 baja sin motivo', $q$INSERT INTO movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante) VALUES (1, 1, 'BAJA', -1, 38)$q$, 'ck_movimiento_motivo');
SELECT pg_temp.debe_fallar('P12 baja con cantidad positiva', $q$INSERT INTO movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante, motivo) VALUES (1, 1, 'BAJA', 1, 38, 'Vencido')$q$, 'ck_movimiento_cantidad');
SELECT pg_temp.debe_fallar('P13 segunda caja abierta', $q$INSERT INTO caja (id_usuario_apertura, monto_inicial) VALUES (2, 10)$q$, 'ux_caja_una_abierta');
SELECT pg_temp.debe_fallar('P14 venta sin detalle', $q$INSERT INTO venta (id_caja, id_usuario_venta, total_venta, forma_pago, monto_recibido) VALUES (1, 2, 1, 'EFECTIVO', 1)$q$, 'no tiene productos');
SELECT pg_temp.debe_fallar('P15 total distinto de las lineas', $q$WITH v AS (INSERT INTO venta (id_caja, id_usuario_venta, total_venta, forma_pago, monto_recibido) VALUES (1, 2, 9.99, 'EFECTIVO', 10) RETURNING id_venta) INSERT INTO detalle_venta (id_venta, id_producto, cantidad, precio_unitario, costo_unitario) SELECT id_venta, 1, 1, 0.50, 0.30 FROM v$q$, 'no coincide');
SELECT pg_temp.debe_fallar('P16 efectivo recibido menor al total', $q$INSERT INTO venta (id_caja, id_usuario_venta, total_venta, forma_pago, monto_recibido) VALUES (1, 2, 5, 'EFECTIVO', 4)$q$, 'ck_venta_efectivo');
SELECT pg_temp.debe_fallar('P17 transferencia sin confirmar', $q$INSERT INTO venta (id_caja, id_usuario_venta, total_venta, forma_pago) VALUES (1, 2, 5, 'TRANSFERENCIA')$q$, 'ck_venta_transferencia');
SELECT pg_temp.debe_fallar('P18 producto repetido en una venta', $q$INSERT INTO detalle_venta (id_venta, id_producto, cantidad, precio_unitario, costo_unitario) VALUES (1, 1, 1, 0.50, 0.30)$q$, 'ak_detalle_venta_producto');
SELECT pg_temp.debe_fallar('P19 modificar el total de una venta', $q$UPDATE venta SET total_venta = 1 WHERE id_venta = 1$q$, 'solo se anula');
SELECT pg_temp.debe_fallar('P20 anular sin motivo', $q$UPDATE venta SET estado_venta = 'ANULADA', id_usuario_anulacion = 1 WHERE id_venta = 2$q$, 'ck_venta_anulacion');
SELECT pg_temp.debe_fallar('P21 cajero anula una venta', $q$UPDATE venta SET estado_venta = 'ANULADA', id_usuario_anulacion = 2, motivo_anulacion = 'Error' WHERE id_venta = 2$q$, 'Solo un administrador');
SELECT pg_temp.debe_fallar('P22 eliminar una venta', $q$DELETE FROM venta WHERE id_venta = 1$q$, 'no permite la operacion DELETE');
SELECT pg_temp.debe_fallar('P23 modificar un detalle de venta', $q$UPDATE detalle_venta SET cantidad = 5 WHERE id_venta = 1 AND id_producto = 1$q$, 'no permite la operacion UPDATE');
SELECT pg_temp.debe_fallar('P24 cerrar caja sin efectivo contado', $q$UPDATE caja SET estado_caja = 'CERRADA', id_usuario_cierre = 1 WHERE id_caja = 1$q$, 'ck_caja_cierre');
SELECT pg_temp.debe_fallar('P25 cambiar monto inicial de la caja', $q$UPDATE caja SET monto_inicial = 0 WHERE id_caja = 1$q$, 'apertura');
-- Nuevos en la version 1.2
SELECT pg_temp.debe_fallar('P29 agregar un producto a una venta ya registrada', $q$INSERT INTO detalle_venta (id_venta, id_producto, cantidad, precio_unitario, costo_unitario) VALUES (1, 3, 1, 0.30, 0.20)$q$, 'ya estaba registrada');
SELECT pg_temp.debe_fallar('P30 agregar un producto a un ingreso ya registrado', $q$INSERT INTO detalle_ingreso (id_ingreso, id_producto, cantidad, costo_unitario, costo_anterior) VALUES (1, 2, 1, 2.40, 2.40)$q$, 'ya estaba registrado');
SELECT pg_temp.debe_fallar('P31 producto que es su propio paquete', $q$UPDATE producto SET id_producto_paquete = 1, unidades_por_paquete = 2 WHERE id_producto = 1$q$, 'ck_producto_no_es_su_paquete');
SELECT pg_temp.debe_fallar('P32 un paquete se vuelve suelto', $q$UPDATE producto SET id_producto_paquete = 1, unidades_por_paquete = 6 WHERE id_producto = 2$q$, 'ya es paquete');
SELECT pg_temp.debe_fallar('P33 apertura de entrada en un producto que no es suelto', $q$INSERT INTO movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante) VALUES (1, 1, 'APERTURA_ENTRADA', 12, 51)$q$, 'no es un producto suelto');
SELECT pg_temp.debe_fallar('P34 apertura de entrada que no es multiplo del paquete', $q$INSERT INTO movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante) VALUES (3, 1, 'APERTURA_ENTRADA', 5, 17)$q$, 'no es multiplo');
SELECT pg_temp.debe_fallar('P35 apertura de salida en un producto que no es paquete', $q$INSERT INTO movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante) VALUES (1, 1, 'APERTURA_SALIDA', -1, 38)$q$, 'no es paquete');
SELECT pg_temp.debe_fallar('P36 venta en efectivo marcada como transferencia', $q$INSERT INTO venta (id_caja, id_usuario_venta, total_venta, forma_pago, monto_recibido, transferencia_confirmada) VALUES (1, 2, 1, 'EFECTIVO', 1, TRUE)$q$, 'ck_venta_efectivo');
SELECT pg_temp.debe_fallar('P37 factura con fecha posterior al registro', $q$INSERT INTO ingreso (id_proveedor, id_usuario_registro, numero_factura, fecha_factura, total_ingreso) VALUES (1, 1, '001-001-000777', CURRENT_DATE + 1, 1)$q$, 'ck_ingreso_fecha_factura');
SELECT pg_temp.debe_fallar('P38 anulacion con fecha anterior a la venta', $q$UPDATE venta SET estado_venta = 'ANULADA', id_usuario_anulacion = 1, motivo_anulacion = 'Error', fecha_anulacion = fecha_venta - INTERVAL '1 day' WHERE id_venta = 2$q$, 'ck_venta_fecha_anulacion');
SELECT pg_temp.debe_fallar('P39 desactivar al ultimo administrador', $q$UPDATE usuario SET activo = FALSE WHERE nombre_usuario = 'admin'$q$, 'ultimo administrador activo');
SELECT pg_temp.debe_fallar('P40 cambiar de rol al ultimo administrador', $q$UPDATE usuario SET id_rol = (SELECT id_rol FROM rol WHERE nombre_rol = 'CAJERO') WHERE nombre_usuario = 'admin'$q$, 'ultimo administrador activo');
COMMIT;

-- El inicio de sesion actualiza ultimo_acceso y no debe activar T20
-- (v1.3: se comprueba que la fila se actualizo y que el valor quedo guardado)
WITH u AS (UPDATE usuario SET ultimo_acceso = TIMESTAMP '2026-12-18 08:00'
            WHERE nombre_usuario = 'admin' RETURNING 1)
SELECT pg_temp.verificar('P41 actualizar el ultimo acceso del administrador',
       (SELECT COUNT(*) FROM u) = 1);
SELECT pg_temp.verificar('P41 el ultimo acceso quedo guardado',
       (SELECT ultimo_acceso FROM usuario WHERE nombre_usuario = 'admin') = TIMESTAMP '2026-12-18 08:00');

-- ---------------------------------------------------------------------
-- 2b. Nuevos en la version 1.3 (hallazgos de la revision del A9 v1.2)
-- ---------------------------------------------------------------------
BEGIN;
SET CONSTRAINTS ALL DEFERRED;
SELECT pg_temp.debe_fallar('P52 registrar una venta ya anulada (un cajero como anulador)',
       $q$INSERT INTO venta (id_caja, id_usuario_venta, total_venta, forma_pago, monto_recibido, estado_venta, id_usuario_anulacion, motivo_anulacion, fecha_anulacion) VALUES (1, 2, 0.50, 'EFECTIVO', 0.50, 'ANULADA', 2, 'x', CURRENT_TIMESTAMP + INTERVAL '1 second')$q$,
       'se registra en estado CONFIRMADA');
SELECT pg_temp.debe_fallar('P53 registrar un ingreso ya anulado',
       $q$INSERT INTO ingreso (id_proveedor, id_usuario_registro, numero_factura, fecha_factura, total_ingreso, estado_ingreso, motivo_anulacion, fecha_anulacion) VALUES (1, 1, 'X-0053', CURRENT_DATE, 1, 'ANULADO', 'x', CURRENT_TIMESTAMP + INTERVAL '1 second')$q$,
       'se registra en estado REGISTRADO');
SELECT pg_temp.debe_fallar('P54 registrar una caja ya cerrada con efectivo esperado inventado',
       $q$INSERT INTO caja (id_usuario_apertura, monto_inicial, estado_caja, id_usuario_cierre, fecha_cierre, efectivo_esperado, efectivo_contado) VALUES (1, 20, 'CERRADA', 1, CURRENT_TIMESTAMP + INTERVAL '1 second', -100, 20)$q$,
       'se registra en estado ABIERTA');
SELECT pg_temp.debe_fallar('P55 costo NaN', $q$UPDATE producto SET costo = 'NaN' WHERE id_producto = 1$q$, 'ck_producto_costo');
SELECT pg_temp.debe_fallar('P56 precio de venta NaN', $q$UPDATE producto SET precio_venta = 'NaN' WHERE id_producto = 1$q$, 'ck_producto_precio');
SELECT pg_temp.debe_fallar('P57 efectivo recibido NaN', $q$INSERT INTO venta (id_caja, id_usuario_venta, total_venta, forma_pago, monto_recibido) VALUES (1, 2, 1, 'EFECTIVO', 'NaN')$q$, 'ck_venta_efectivo');
SELECT pg_temp.debe_fallar('P58 baja con motivo en blanco (espacios, tabulacion y salto de linea)', $q$INSERT INTO movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante, motivo) VALUES (1, 1, 'BAJA', -1, 38, E'  \t\n')$q$, 'ck_movimiento_motivo');
SELECT pg_temp.debe_fallar('P59 anular una venta con motivo en blanco (tabulacion)', $q$UPDATE venta SET estado_venta = 'ANULADA', id_usuario_anulacion = 1, motivo_anulacion = E'\t' WHERE id_venta = 2$q$, 'ck_venta_anulacion');
SELECT pg_temp.debe_fallar('P60 venta con fecha anterior a la apertura de la caja', $q$INSERT INTO venta (id_caja, id_usuario_venta, total_venta, forma_pago, monto_recibido, fecha_venta) VALUES (1, 2, 1, 'EFECTIVO', 1, CURRENT_TIMESTAMP - INTERVAL '1 day')$q$, 'anterior a la apertura');
COMMIT;

-- Las validaciones con bloqueo (F07, F10, F15) exigen READ COMMITTED
BEGIN ISOLATION LEVEL REPEATABLE READ;
SELECT pg_temp.debe_fallar('P61 desactivar un administrador en REPEATABLE READ', $q$UPDATE usuario SET activo = FALSE WHERE nombre_usuario = 'admin'$q$, 'requiere READ COMMITTED');
SELECT pg_temp.debe_fallar('P62 cerrar la caja en REPEATABLE READ', $q$UPDATE caja SET estado_caja = 'CERRADA', id_usuario_cierre = 1, efectivo_contado = 24 WHERE id_caja = 1$q$, 'requiere READ COMMITTED');
SELECT pg_temp.debe_fallar('P63 asignar un paquete en REPEATABLE READ', $q$UPDATE producto SET id_producto_paquete = 2, unidades_por_paquete = 6 WHERE id_producto = 1$q$, 'requiere READ COMMITTED');
COMMIT;
BEGIN ISOLATION LEVEL SERIALIZABLE;
SELECT pg_temp.debe_fallar('P66 cerrar la caja en SERIALIZABLE', $q$UPDATE caja SET estado_caja = 'CERRADA', id_usuario_cierre = 1, efectivo_contado = 24 WHERE id_caja = 1$q$, 'requiere READ COMMITTED');
COMMIT;

-- ---------------------------------------------------------------------
-- 2c. Nuevos en la version 1.4: comprobante de transferencia (RF-18;
--     RTF-07 H01, RTF-08 H02)
-- ---------------------------------------------------------------------
SELECT pg_temp.verificar('P67 la venta por transferencia guarda el numero de comprobante',
       (SELECT referencia_transferencia FROM venta WHERE id_venta = 2) = '000458213');

-- El comprobante es opcional: una transferencia sin numero se registra
BEGIN;
INSERT INTO venta (id_caja, id_usuario_venta, total_venta, forma_pago, transferencia_confirmada)
VALUES (1, 2, 0.50, 'TRANSFERENCIA', TRUE) RETURNING id_venta AS venta_p68 \gset
INSERT INTO detalle_venta (id_venta, id_producto, cantidad, precio_unitario, costo_unitario)
VALUES (:venta_p68, 1, 1, 0.50, 0.30);
SET CONSTRAINTS ALL IMMEDIATE;
SELECT pg_temp.verificar('P68 transferencia sin numero de comprobante (es opcional)',
       (SELECT referencia_transferencia IS NULL AND forma_pago = 'TRANSFERENCIA'
          FROM venta WHERE id_venta = :venta_p68));
ROLLBACK;

BEGIN;
SET CONSTRAINTS ALL DEFERRED;
SELECT pg_temp.debe_fallar('P69 venta en efectivo con numero de comprobante', $q$INSERT INTO venta (id_caja, id_usuario_venta, total_venta, forma_pago, monto_recibido, referencia_transferencia) VALUES (1, 2, 1, 'EFECTIVO', 1, '000458214')$q$, 'ck_venta_efectivo');
SELECT pg_temp.debe_fallar('P70 numero de comprobante en blanco (espacios y tabulacion)', $q$INSERT INTO venta (id_caja, id_usuario_venta, total_venta, forma_pago, referencia_transferencia, transferencia_confirmada) VALUES (1, 2, 1, 'TRANSFERENCIA', E' \t ', TRUE)$q$, 'ck_venta_referencia');
SELECT pg_temp.debe_fallar('P71 cambiar el numero de comprobante al anular la venta', $q$UPDATE venta SET estado_venta = 'ANULADA', id_usuario_anulacion = 1, motivo_anulacion = 'Error', referencia_transferencia = '999' WHERE id_venta = 2$q$, 'solo cambian');
COMMIT;

-- ---------------------------------------------------------------------
-- 2d. Nuevo en la version 1.5: indices de rendimiento (RTF-10 H04 del A10)
-- ---------------------------------------------------------------------
-- Se compara la definicion completa de cada indice (tabla y columnas),
-- no solo su nombre.
SELECT pg_temp.verificar('P72 los indices de rendimiento son los 6 del diseno (sin ix_movimiento_producto)',
       (SELECT array_agg(indexdef ORDER BY indexname) FROM pg_indexes
         WHERE schemaname = 'public' AND indexname LIKE 'ix\_%')
       = ARRAY['CREATE INDEX ix_detalle_ingreso_producto ON public.detalle_ingreso USING btree (id_producto)',
               'CREATE INDEX ix_detalle_venta_producto ON public.detalle_venta USING btree (id_producto)',
               'CREATE INDEX ix_ingreso_fecha ON public.ingreso USING btree (fecha_registro)',
               'CREATE INDEX ix_movimiento_fecha ON public.movimiento_inventario USING btree (fecha_movimiento)',
               'CREATE INDEX ix_venta_caja ON public.venta USING btree (id_caja)',
               'CREATE INDEX ix_venta_fecha ON public.venta USING btree (fecha_venta)']);
SELECT pg_temp.verificar('P72 la base tiene 26 indices: 12 de claves primarias, 7 de claves alternas, ux_caja_una_abierta y 6 de rendimiento',
       (SELECT COUNT(*) FROM pg_indexes WHERE schemaname = 'public') = 26);

-- Condicion documentada para la aplicacion: cabecera y lineas sin SAVEPOINT
-- entre ellas. Con un SAVEPOINT la linea tiene otro xmin y F08 la rechaza.
BEGIN;
INSERT INTO venta (id_caja, id_usuario_venta, total_venta, forma_pago, monto_recibido)
VALUES (1, 2, 0.50, 'EFECTIVO', 0.50) RETURNING id_venta AS venta_sp \gset
SAVEPOINT sp_linea;
INSERT INTO detalle_venta (id_venta, id_producto, cantidad, precio_unitario, costo_unitario)
VALUES (:venta_sp, 1, 1, 0.50, 0.30);
RELEASE SAVEPOINT sp_linea;
SELECT pg_temp.debe_fallar('P64 linea de venta insertada despues de un SAVEPOINT (condicion documentada)',
       'SET CONSTRAINTS ALL IMMEDIATE', 'ya estaba registrada');
ROLLBACK;

-- El valor del inventario no se desborda con existencias o costos grandes
BEGIN;
UPDATE producto SET stock = 100000, costo = 100000 WHERE id_producto = 1;
SELECT pg_temp.verificar('P65 valor del inventario sin desborde',
       (SELECT valor_inventario FROM vw_inventario WHERE id_producto = 1) = 10000000000);
ROLLBACK;

-- ---------------------------------------------------------------------
-- 3. Busqueda de productos por cualquier parte del nombre (RF-07)
--    Es la consulta de ProductoRepository.buscar (A10). El servicio
--    escapa los caracteres % y _ del texto antes de enviarlo.
-- ---------------------------------------------------------------------
PREPARE buscar_producto(TEXT) AS
SELECT id_producto, codigo_barras, nombre_producto, precio_venta, stock
  FROM producto
 WHERE activo
   AND (codigo_barras = $1 OR nombre_producto ILIKE '%' || $1 || '%')
 ORDER BY nombre_producto
 LIMIT 20;

CREATE TEMP TABLE r_busqueda AS EXECUTE buscar_producto('paquete');
SELECT pg_temp.verificar('P42 "paquete" encuentra un producto por una palabra del medio del nombre',
       (SELECT array_agg(id_producto) FROM r_busqueda) = ARRAY[2]);
DROP TABLE r_busqueda;
CREATE TEMP TABLE r_busqueda AS EXECUTE buscar_producto('SUELTA');
SELECT pg_temp.verificar('P43 "SUELTA" encuentra "Galleta suelta" sin distinguir mayusculas',
       (SELECT array_agg(id_producto) FROM r_busqueda) = ARRAY[3]);
DROP TABLE r_busqueda;
CREATE TEMP TABLE r_busqueda AS EXECUTE buscar_producto('7861001');
SELECT pg_temp.verificar('P44 el codigo de barras exacto encuentra su producto',
       (SELECT array_agg(id_producto) FROM r_busqueda) = ARRAY[1]);
DROP TABLE r_busqueda;
DEALLOCATE buscar_producto;

-- ---------------------------------------------------------------------
-- 4. Anulacion de ingresos con ingresos posteriores (RF-11, IN-3)
--    Simula InventarioService.anularIngreso con la consulta
--    IngresoRepository.costoARestaurar (A10). Devuelve el costo que se
--    debe dejar en el producto, o ninguna fila si el costo no cambia.
-- ---------------------------------------------------------------------
PREPARE costo_a_restaurar(INTEGER, INTEGER) AS   -- (id_producto, id_ingreso anulado)
SELECT d.costo_anterior
  FROM detalle_ingreso d
  JOIN ingreso i ON i.id_ingreso = d.id_ingreso
 WHERE d.id_producto = $1
   AND NOT EXISTS (                 -- no hay un ingreso vigente en ese punto o despues
       SELECT 1
         FROM detalle_ingreso d2
         JOIN ingreso i2 ON i2.id_ingreso = d2.id_ingreso
        WHERE d2.id_producto = $1
          AND i2.estado_ingreso = 'REGISTRADO'
          AND (i2.fecha_registro, i2.id_ingreso) >= (i.fecha_registro, i.id_ingreso))
   AND NOT EXISTS (                 -- ni un ingreso vigente posterior al anulado
       SELECT 1
         FROM detalle_ingreso d3
         JOIN ingreso i3 ON i3.id_ingreso = d3.id_ingreso
         JOIN ingreso a  ON a.id_ingreso = $2
        WHERE d3.id_producto = $1
          AND i3.estado_ingreso = 'REGISTRADO'
          AND (i3.fecha_registro, i3.id_ingreso) > (a.fecha_registro, a.id_ingreso))
 ORDER BY i.fecha_registro, i.id_ingreso
 LIMIT 1;

INSERT INTO producto (id_categoria, codigo_barras, nombre_producto, costo, precio_venta, stock, stock_minimo)
VALUES (1, '7861004', 'Aceite 1 L', 1.00, 1.80, 0, 2) RETURNING id_producto AS aceite \gset

-- Ingreso A: 10 unidades a $1,10 (costo anterior $1,00)
BEGIN;
INSERT INTO ingreso (id_proveedor, id_usuario_registro, numero_factura, fecha_factura, total_ingreso)
VALUES (1, 1, 'A-0001', CURRENT_DATE, 11.00) RETURNING id_ingreso AS ingreso_a \gset
INSERT INTO detalle_ingreso (id_ingreso, id_producto, cantidad, costo_unitario, costo_anterior)
VALUES (:ingreso_a, :aceite, 10, 1.10, 1.00);
UPDATE producto SET stock = stock + 10, costo = 1.10 WHERE id_producto = :aceite;
COMMIT;
-- Ingreso B: 10 unidades a $1,20 (costo anterior $1,10)
BEGIN;
INSERT INTO ingreso (id_proveedor, id_usuario_registro, numero_factura, fecha_factura, total_ingreso)
VALUES (1, 1, 'B-0001', CURRENT_DATE, 12.00) RETURNING id_ingreso AS ingreso_b \gset
INSERT INTO detalle_ingreso (id_ingreso, id_producto, cantidad, costo_unitario, costo_anterior)
VALUES (:ingreso_b, :aceite, 10, 1.20, 1.10);
UPDATE producto SET stock = stock + 10, costo = 1.20 WHERE id_producto = :aceite;
COMMIT;

-- Se anula A, que tiene un ingreso posterior vigente (B)
BEGIN;
SELECT id_producto FROM producto WHERE id_producto = :aceite FOR UPDATE;
UPDATE ingreso SET estado_ingreso = 'ANULADO', motivo_anulacion = 'Factura duplicada' WHERE id_ingreso = :ingreso_a;
UPDATE producto SET stock = stock - 10 WHERE id_producto = :aceite;
CREATE TEMP TABLE r_costo AS EXECUTE costo_a_restaurar(:aceite, :ingreso_a);
SELECT pg_temp.verificar('P45 anular un ingreso con otro posterior vigente no cambia el costo',
       NOT EXISTS (SELECT 1 FROM r_costo),
       'la regla de la v1.1 habria restaurado $1,00; el costo vigente sigue en $1,20');
UPDATE producto SET costo = COALESCE((SELECT costo_anterior FROM r_costo), costo) WHERE id_producto = :aceite;
SELECT pg_temp.verificar('P45 el costo guardado sigue en $1,20 y el stock baja a 10',
       (SELECT costo = 1.20 AND stock = 10 FROM producto WHERE id_producto = :aceite));
DROP TABLE r_costo;
COMMIT;

-- Se anula B, que ahora es el ultimo; su costo anterior ($1,10) venia de A, que esta anulado
BEGIN;
SELECT id_producto FROM producto WHERE id_producto = :aceite FOR UPDATE;
UPDATE ingreso SET estado_ingreso = 'ANULADO', motivo_anulacion = 'Mercaderia devuelta' WHERE id_ingreso = :ingreso_b;
UPDATE producto SET stock = stock - 10 WHERE id_producto = :aceite;
CREATE TEMP TABLE r_costo AS EXECUTE costo_a_restaurar(:aceite, :ingreso_b);
UPDATE producto SET costo = COALESCE((SELECT costo_anterior FROM r_costo), costo) WHERE id_producto = :aceite;
DROP TABLE r_costo;
COMMIT;
SELECT pg_temp.verificar('P46 anular el ultimo ingreso vuelve al costo previo al primer ingreso vigente',
       (SELECT costo = 1.00 AND stock = 0 FROM producto WHERE id_producto = :aceite),
       'la regla de la v1.1 habria dejado $1,10');

-- Un ingreso cuyo stock ya se vendio no se puede anular (RN-03)
BEGIN;
INSERT INTO ingreso (id_proveedor, id_usuario_registro, numero_factura, fecha_factura, total_ingreso)
VALUES (1, 1, 'C-0001', CURRENT_DATE, 6.00) RETURNING id_ingreso AS ingreso_c \gset
INSERT INTO detalle_ingreso (id_ingreso, id_producto, cantidad, costo_unitario, costo_anterior)
VALUES (:ingreso_c, :aceite, 5, 1.20, 1.00);
UPDATE producto SET stock = stock + 5, costo = 1.20 WHERE id_producto = :aceite;
COMMIT;
UPDATE producto SET stock = stock - 3 WHERE id_producto = :aceite;   -- se vendieron 3
BEGIN;
SET CONSTRAINTS ALL DEFERRED;
SELECT pg_temp.debe_fallar('P47 anular un ingreso cuyo stock ya se vendio',
       format($q$WITH a AS (UPDATE ingreso SET estado_ingreso = 'ANULADO', motivo_anulacion = 'X'
                             WHERE id_ingreso = %s RETURNING id_ingreso)
                 UPDATE producto SET stock = stock - 5 WHERE id_producto = %s AND EXISTS (SELECT 1 FROM a)$q$,
              :ingreso_c, :aceite), 'ck_producto_stock');
COMMIT;

-- ---------------------------------------------------------------------
-- 5. Anulacion valida, cierre de caja y reportes
-- ---------------------------------------------------------------------
UPDATE venta SET estado_venta = 'ANULADA', id_usuario_anulacion = 1, motivo_anulacion = 'Cliente devolvio el producto'
 WHERE id_venta = 2;
UPDATE caja SET estado_caja = 'CERRADA', id_usuario_cierre = 1, efectivo_contado = 24.00 WHERE id_caja = 1;

SELECT pg_temp.verificar('efectivo esperado calculado al cerrar = $24,00',
       (SELECT efectivo_esperado FROM caja WHERE id_caja = 1) = 24.00);

BEGIN;
SET CONSTRAINTS ALL DEFERRED;
SELECT pg_temp.debe_fallar('P26 modificar una caja cerrada', $q$UPDATE caja SET efectivo_contado = 30 WHERE id_caja = 1$q$, 'ya esta cerrada');
SELECT pg_temp.debe_fallar('P27 vender en una caja cerrada', $q$INSERT INTO venta (id_caja, id_usuario_venta, total_venta, forma_pago, monto_recibido) VALUES (1, 2, 1, 'EFECTIVO', 1)$q$, 'no esta abierta');
SELECT pg_temp.debe_fallar('P28 anular una venta de una caja cerrada', $q$UPDATE venta SET estado_venta = 'ANULADA', id_usuario_anulacion = 1, motivo_anulacion = 'Error' WHERE id_venta = 1$q$, 'caja cerrada');
SELECT pg_temp.debe_fallar('P48 agregar un producto a una venta anulada', $q$INSERT INTO detalle_venta (id_venta, id_producto, cantidad, precio_unitario, costo_unitario) VALUES (2, 3, 1, 0.30, 0.20)$q$, 'ya estaba registrada');
COMMIT;

-- Reporte general de inventario (RF-27): stock, costo, valor, stock bajo y bajas del mes
SELECT pg_temp.verificar('P49 valor del inventario = stock x costo en cada producto',
       bool_and(valor_inventario = stock * costo), 'valor total = ' || SUM(valor_inventario))
  FROM vw_inventario;
SELECT pg_temp.verificar('P50 stock bajo coincide en la vista de inventario y en V01',
       (SELECT array_agg(id_producto ORDER BY id_producto) FROM vw_inventario WHERE stock_bajo)
       = (SELECT array_agg(id_producto ORDER BY id_producto) FROM vw_productos_stock_bajo));
SELECT pg_temp.verificar('P51 bajas del mes',
       (SELECT COUNT(*) FROM fn_reporte_bajas(date_trunc('month', CURRENT_DATE)::DATE, CURRENT_DATE)) = 1);

SELECT * FROM vw_inventario ORDER BY nombre_producto;
SELECT * FROM fn_reporte_bajas(date_trunc('month', CURRENT_DATE)::DATE, CURRENT_DATE);
SELECT * FROM fn_panel_del_dia();
SELECT * FROM fn_reporte_ventas(CURRENT_DATE - 7, CURRENT_DATE);
SELECT * FROM fn_productos_mas_vendidos(CURRENT_DATE - 30, CURRENT_DATE, 5);

-- ---------------------------------------------------------------------
-- 6. Concurrencia (requiere -v conexion=...). Dos sesiones reales: esta
--    sesion (S1) toma un bloqueo sin confirmar y la sesion S2 (dblink)
--    intenta la operacion que compite. Se comprueba que S2 espera el
--    bloqueo y el resultado final despues de que S1 confirma.
-- ---------------------------------------------------------------------
\if :{?conexion}
CREATE EXTENSION IF NOT EXISTS dblink;
SELECT dblink_connect('s2', :'conexion');
SELECT pid AS s2_pid FROM dblink('s2', 'SELECT pg_backend_pid()') AS t(pid INTEGER) \gset

-- Espera hasta 5 s a que S2 quede bloqueada por esta sesion (S1).
-- v1.3: se comprueba con pg_blocking_pids que quien bloquea a S2 es S1,
-- y si no ocurre se lanza un error.
CREATE OR REPLACE FUNCTION pg_temp.s2_espera_bloqueo(p_caso TEXT, p_pid INTEGER)
RETURNS TEXT LANGUAGE plpgsql AS $$
BEGIN
    FOR i IN 1..50 LOOP
        IF pg_backend_pid() = ANY (pg_blocking_pids(p_pid)) THEN
            RETURN 'OK     ' || p_caso || ': S2 espera el bloqueo de S1';
        END IF;
        PERFORM pg_sleep(0.1);
    END LOOP;
    RAISE EXCEPTION 'FALLA  %: S2 no espero a S1', p_caso;
END;
$$;

-- Resultado de la operacion de S2: 'OK' o el mensaje de error
CREATE OR REPLACE FUNCTION pg_temp.s2_resultado()
RETURNS TEXT LANGUAGE plpgsql AS $$
DECLARE
    v_mensaje TEXT;
BEGIN
    PERFORM * FROM dblink_get_result('s2', FALSE) AS t(r TEXT);
    v_mensaje := dblink_error_message('s2');
    PERFORM * FROM dblink_get_result('s2', FALSE) AS t(r TEXT);
    RETURN v_mensaje;
END;
$$;

-- C1: se confirma una venta mientras se cierra la caja (venta primero)
INSERT INTO caja (id_usuario_apertura, monto_inicial) VALUES (2, 10.00) RETURNING id_caja AS caja_c1 \gset
BEGIN;
INSERT INTO venta (id_caja, id_usuario_venta, total_venta, forma_pago, monto_recibido)
VALUES (:caja_c1, 2, 1.00, 'EFECTIVO', 1.00) RETURNING id_venta AS venta_c1 \gset
INSERT INTO detalle_venta (id_venta, id_producto, cantidad, precio_unitario, costo_unitario)
VALUES (:venta_c1, 1, 2, 0.50, 0.30);
SELECT dblink_send_query('s2', format('UPDATE caja SET estado_caja = %L, id_usuario_cierre = 1, efectivo_contado = 11 WHERE id_caja = %s', 'CERRADA', :caja_c1));
SELECT pg_temp.s2_espera_bloqueo('C1 venta en curso, cierre de caja', :s2_pid);
COMMIT;
SELECT pg_temp.s2_resultado() AS s2_c1;
SELECT pg_temp.verificar('C1 el efectivo esperado incluye la venta confirmada durante el cierre',
       (SELECT efectivo_esperado FROM caja WHERE id_caja = :caja_c1) = 11.00);

-- C2: se cierra la caja mientras llega una venta (cierre primero)
INSERT INTO caja (id_usuario_apertura, monto_inicial) VALUES (2, 10.00) RETURNING id_caja AS caja_c2 \gset
BEGIN;
UPDATE caja SET estado_caja = 'CERRADA', id_usuario_cierre = 1, efectivo_contado = 10 WHERE id_caja = :caja_c2;
SELECT dblink_send_query('s2', format(
   'WITH v AS (INSERT INTO venta (id_caja, id_usuario_venta, total_venta, forma_pago, monto_recibido)
               VALUES (%s, 2, 1.00, %L, 1.00) RETURNING id_venta)
    INSERT INTO detalle_venta (id_venta, id_producto, cantidad, precio_unitario, costo_unitario)
    SELECT id_venta, 1, 2, 0.50, 0.30 FROM v', :caja_c2, 'EFECTIVO'));
SELECT pg_temp.s2_espera_bloqueo('C2 cierre en curso, venta', :s2_pid);
COMMIT;
SELECT pg_temp.verificar('C2 la venta que llega durante el cierre se rechaza',
       position('no esta abierta' IN pg_temp.s2_resultado()) > 0
       AND NOT EXISTS (SELECT 1 FROM venta WHERE id_caja = :caja_c2));

-- C3: se anula una venta mientras se cierra la caja (anulacion primero)
INSERT INTO caja (id_usuario_apertura, monto_inicial) VALUES (2, 10.00) RETURNING id_caja AS caja_c3 \gset
BEGIN;
INSERT INTO venta (id_caja, id_usuario_venta, total_venta, forma_pago, monto_recibido)
VALUES (:caja_c3, 2, 1.00, 'EFECTIVO', 1.00) RETURNING id_venta AS venta_c3 \gset
INSERT INTO detalle_venta (id_venta, id_producto, cantidad, precio_unitario, costo_unitario)
VALUES (:venta_c3, 1, 2, 0.50, 0.30);
COMMIT;
BEGIN;
UPDATE venta SET estado_venta = 'ANULADA', id_usuario_anulacion = 1, motivo_anulacion = 'Error de cobro' WHERE id_venta = :venta_c3;
SELECT dblink_send_query('s2', format('UPDATE caja SET estado_caja = %L, id_usuario_cierre = 1, efectivo_contado = 10 WHERE id_caja = %s', 'CERRADA', :caja_c3));
SELECT pg_temp.s2_espera_bloqueo('C3 anulacion en curso, cierre de caja', :s2_pid);
COMMIT;
SELECT pg_temp.s2_resultado() AS s2_c3;
SELECT pg_temp.verificar('C3 el efectivo esperado no incluye la venta anulada durante el cierre',
       (SELECT efectivo_esperado FROM caja WHERE id_caja = :caja_c3) = 10.00);

-- C4: se cierra la caja mientras se anula una venta (cierre primero)
INSERT INTO caja (id_usuario_apertura, monto_inicial) VALUES (2, 10.00) RETURNING id_caja AS caja_c4 \gset
BEGIN;
INSERT INTO venta (id_caja, id_usuario_venta, total_venta, forma_pago, monto_recibido)
VALUES (:caja_c4, 2, 1.00, 'EFECTIVO', 1.00) RETURNING id_venta AS venta_c4 \gset
INSERT INTO detalle_venta (id_venta, id_producto, cantidad, precio_unitario, costo_unitario)
VALUES (:venta_c4, 1, 2, 0.50, 0.30);
COMMIT;
BEGIN;
UPDATE caja SET estado_caja = 'CERRADA', id_usuario_cierre = 1, efectivo_contado = 11 WHERE id_caja = :caja_c4;
SELECT dblink_send_query('s2', format('UPDATE venta SET estado_venta = %L, id_usuario_anulacion = 1, motivo_anulacion = %L WHERE id_venta = %s', 'ANULADA', 'Error', :venta_c4));
SELECT pg_temp.s2_espera_bloqueo('C4 cierre en curso, anulacion', :s2_pid);
COMMIT;
SELECT pg_temp.verificar('C4 la anulacion que llega durante el cierre se rechaza',
       position('caja cerrada' IN pg_temp.s2_resultado()) > 0
       AND (SELECT estado_venta FROM venta WHERE id_venta = :venta_c4) = 'CONFIRMADA'
       AND (SELECT efectivo_esperado FROM caja WHERE id_caja = :caja_c4) = 11.00);

-- C5: dos administradores se desactivan entre si al mismo tiempo
INSERT INTO usuario (id_rol, nombre_usuario, nombre_completo, contrasena_hash)
SELECT id_rol, 'admin2', 'Segundo administrador', repeat('x', 60) FROM rol WHERE nombre_rol = 'ADMINISTRADOR';
BEGIN;
UPDATE usuario SET activo = FALSE WHERE nombre_usuario = 'admin2';
SELECT dblink_send_query('s2', 'UPDATE usuario SET activo = FALSE WHERE nombre_usuario = ''admin''');
SELECT pg_temp.s2_espera_bloqueo('C5 desactivacion simultanea de administradores', :s2_pid);
COMMIT;
SELECT pg_temp.verificar('C5 queda al menos un administrador activo',
       position('ultimo administrador' IN pg_temp.s2_resultado()) > 0
       AND (SELECT COUNT(*) FROM usuario u JOIN rol r ON r.id_rol = u.id_rol
             WHERE r.nombre_rol = 'ADMINISTRADOR' AND u.activo) = 1);

-- C6: dos cambios simultaneos de paquete que formarian una cadena de dos niveles
INSERT INTO producto (id_categoria, codigo_barras, nombre_producto, costo, precio_venta)
VALUES (2, '7869001', 'Chicle suelto', 0.05, 0.10),
       (2, '7869002', 'Chicle caja x20', 0.90, 1.50),
       (2, '7869003', 'Chicle display x10', 8.50, 12.00);
BEGIN;
UPDATE producto SET id_producto_paquete = (SELECT id_producto FROM producto WHERE codigo_barras = '7869002'),
                    unidades_por_paquete = 20
 WHERE codigo_barras = '7869001';
SELECT dblink_send_query('s2', 'UPDATE producto SET id_producto_paquete = (SELECT id_producto FROM producto WHERE codigo_barras = ''7869003''), unidades_por_paquete = 10 WHERE codigo_barras = ''7869002''');
SELECT pg_temp.s2_espera_bloqueo('C6 cambios simultaneos de paquete', :s2_pid);
COMMIT;
SELECT pg_temp.verificar('C6 no se forma la cadena suelto -> paquete -> paquete',
       position('ya es paquete' IN pg_temp.s2_resultado()) > 0
       AND (SELECT id_producto_paquete FROM producto WHERE codigo_barras = '7869002') IS NULL);

-- C7: dos ventas simultaneas de la ultima unidad (UPDATE stock = stock - n)
INSERT INTO producto (id_categoria, codigo_barras, nombre_producto, costo, precio_venta, stock)
VALUES (1, '7869004', 'Jugo 1 L', 1.00, 1.50, 1);
BEGIN;
UPDATE producto SET stock = stock - 1 WHERE codigo_barras = '7869004';
SELECT dblink_send_query('s2', 'UPDATE producto SET stock = stock - 1 WHERE codigo_barras = ''7869004''');
SELECT pg_temp.s2_espera_bloqueo('C7 venta simultanea de la ultima unidad', :s2_pid);
COMMIT;
SELECT pg_temp.verificar('C7 la segunda venta no deja el stock negativo',
       position('ck_producto_stock' IN pg_temp.s2_resultado()) > 0
       AND (SELECT stock FROM producto WHERE codigo_barras = '7869004') = 0);

-- C8: dos ingresos simultaneos del mismo producto (v1.6, RF-11).
-- La transaccion de S2 empieza primero, pero registra su ingreso al final,
-- porque espera el producto que bloqueo S1. La hora se toma despues de
-- bloquear el producto (InventarioService.registrarIngreso, A10); con el
-- valor por defecto (CURRENT_TIMESTAMP, inicio de la transaccion) el ingreso
-- de S2 quedaria antes que el de S1 y al anularlo no volveria el costo.
INSERT INTO producto (id_categoria, codigo_barras, nombre_producto, costo, precio_venta, stock)
VALUES (1, '7869005', 'Arroz 1 kg', 1.00, 1.80, 0) RETURNING id_producto AS arroz \gset
SELECT dblink_exec('s2', 'BEGIN');
SELECT inicio AS inicio_s2 FROM dblink('s2', 'SELECT CURRENT_TIMESTAMP::TIMESTAMP') AS t(inicio TIMESTAMP) \gset
BEGIN;
SELECT id_producto FROM producto WHERE id_producto = :arroz FOR UPDATE;
INSERT INTO ingreso (id_proveedor, id_usuario_registro, numero_factura, fecha_factura, fecha_registro, total_ingreso)
VALUES (1, 1, 'C8-S1', CURRENT_DATE, clock_timestamp(), 12.00) RETURNING id_ingreso AS ingreso_s1 \gset
INSERT INTO detalle_ingreso (id_ingreso, id_producto, cantidad, costo_unitario, costo_anterior)
VALUES (:ingreso_s1, :arroz, 10, 1.20, 1.00);
UPDATE producto SET stock = stock + 10, costo = 1.20 WHERE id_producto = :arroz;
SELECT dblink_send_query('s2', format('SELECT costo::TEXT FROM producto WHERE id_producto = %s FOR UPDATE', :arroz));
SELECT pg_temp.s2_espera_bloqueo('C8 ingresos simultaneos del mismo producto', :s2_pid);
COMMIT;
SELECT r AS costo_s2 FROM dblink_get_result('s2') AS t(r TEXT) \gset
SELECT * FROM dblink_get_result('s2') AS t(r TEXT);
SELECT id AS ingreso_s2 FROM dblink('s2',
   'INSERT INTO ingreso (id_proveedor, id_usuario_registro, numero_factura, fecha_factura,
                         fecha_registro, total_ingreso)
    VALUES (1, 1, ''C8-S2'', CURRENT_DATE, clock_timestamp(), 13.00) RETURNING id_ingreso') AS t(id INTEGER) \gset
SELECT dblink_exec('s2', format(
   'INSERT INTO detalle_ingreso (id_ingreso, id_producto, cantidad, costo_unitario, costo_anterior)
    VALUES (%s, %s, 10, 1.30, %s)', :ingreso_s2, :arroz, :costo_s2));
SELECT dblink_exec('s2', format('UPDATE producto SET stock = stock + 10, costo = 1.30 WHERE id_producto = %s', :arroz));
SELECT dblink_exec('s2', 'COMMIT');
SELECT pg_temp.verificar('C8 S2 empezo antes que el ingreso de S1 y leyo el costo que dejo S1 ($1,20)',
       (SELECT fecha_registro > :'inicio_s2'::TIMESTAMP FROM ingreso WHERE id_ingreso = :ingreso_s1)
       AND :costo_s2 = 1.20);
BEGIN;
SELECT id_producto FROM producto WHERE id_producto = :arroz FOR UPDATE;
UPDATE ingreso SET estado_ingreso = 'ANULADO', motivo_anulacion = 'Factura duplicada' WHERE id_ingreso = :ingreso_s2;
UPDATE producto SET stock = stock - 10 WHERE id_producto = :arroz;
CREATE TEMP TABLE r_costo AS EXECUTE costo_a_restaurar(:arroz, :ingreso_s2);
UPDATE producto SET costo = COALESCE((SELECT costo_anterior FROM r_costo), costo) WHERE id_producto = :arroz;
DROP TABLE r_costo;
COMMIT;
SELECT pg_temp.verificar('C8 al anular el ingreso de S2 el costo vuelve a $1,20 y el stock a 10',
       (SELECT costo = 1.20 AND stock = 10 FROM producto WHERE id_producto = :arroz),
       (SELECT 'costo = ' || costo || ', stock = ' || stock FROM producto WHERE id_producto = :arroz));

SELECT dblink_disconnect('s2');
\else
SELECT 'AVISO  pruebas de concurrencia omitidas: falta -v conexion=...' AS resultado;
\endif
DEALLOCATE costo_a_restaurar;
