-- =====================================================================
-- SIGEMI - Artefacto 12: datos de volumen (v1.1)
-- Ejecutar como sigemi_admin en una base de desarrollo, despues de 06.
-- Completa 500 productos y agrega 12 meses de ventas (60 por dia, de 1 a
-- 3 productos) para medir RNF-01 y RNF-03. El numero de ventas por dia
-- es un supuesto: la ERS no lo indica. No usa numeros al azar, asi que
-- siempre genera los mismos datos.
-- =====================================================================
\set ON_ERROR_STOP on
SET client_min_messages = warning;
DO $$
BEGIN
    IF current_database() = 'sigemi' THEN
        RAISE EXCEPTION 'Esta es la base definitiva: los datos de volumen solo se cargan en una base de desarrollo';
    END IF;
    IF EXISTS (SELECT 1 FROM producto WHERE codigo_barras LIKE '28%') THEN
        RAISE EXCEPTION 'Los datos de volumen ya estan cargados';
    END IF;
END;
$$;

BEGIN;
INSERT INTO producto (id_categoria, codigo_barras, nombre_producto, costo, precio_venta, stock)
SELECT (SELECT id_categoria FROM categoria ORDER BY id_categoria OFFSET n % 6 LIMIT 1), '28' || lpad(n::TEXT, 11, '0'),
       'Producto de volumen ' || lpad(n::TEXT, 3, '0'), 0.20 + (n % 40) * 0.05, 0.35 + (n % 40) * 0.07, 1000
  FROM generate_series(1, 500 - (SELECT COUNT(*)::INTEGER FROM producto)) n;
INSERT INTO movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante,
    fecha_movimiento)
SELECT id_producto, (SELECT MIN(id_usuario) FROM usuario), 'INVENTARIO_INICIAL', 1000, 1000, CURRENT_DATE - 370
  FROM producto WHERE codigo_barras LIKE '28%';

CREATE TEMP TABLE lista AS
SELECT row_number() OVER (ORDER BY id_producto) - 1 AS pos, id_producto, precio_venta, costo FROM producto
    WHERE codigo_barras LIKE '28%';
CREATE UNIQUE INDEX ON lista (pos);
ANALYZE lista;

DO $$
DECLARE
    v_total  INTEGER := (SELECT COUNT(*) FROM lista);
    v_cajero INTEGER := (SELECT id_usuario FROM usuario WHERE nombre_usuario = 'cajero.prueba');
    v_admin  INTEGER := (SELECT id_usuario FROM usuario WHERE nombre_usuario = 'admin.prueba');
    v_dia    DATE;
    v_caja   INTEGER;
    v_abierta INTEGER;
BEGIN
    -- La caja abierta de hoy impide abrir otra: el historico usa cajas ya cerradas dia por dia
    SELECT id_caja INTO v_abierta FROM caja WHERE estado_caja = 'ABIERTA';
    IF v_abierta IS NOT NULL THEN
        UPDATE caja SET estado_caja = 'CERRADA', id_usuario_cierre = v_admin,
            efectivo_contado = fn_efectivo_esperado(v_abierta) WHERE id_caja = v_abierta;
    END IF;
    FOR v_dia IN SELECT d::DATE FROM generate_series(CURRENT_DATE - 365, CURRENT_DATE - 4, INTERVAL '1 day') d LOOP
        INSERT INTO caja (id_usuario_apertura, fecha_apertura, monto_inicial) VALUES (v_cajero, v_dia + TIME '07:30',
            20) RETURNING id_caja INTO v_caja;
        WITH linea AS (
            SELECT n, k, l.id_producto, 1 + (n + k) % 3 AS cantidad, l.precio_venta, l.costo
              FROM generate_series(1, 60) n CROSS JOIN LATERAL generate_series(0, n % 3) k
              JOIN lista l ON l.pos = ((v_dia - DATE '2020-01-01') * 7 + n * 13 + k * 101) % v_total),
        cabecera AS (
            SELECT n, nextval(pg_get_serial_sequence('venta', 'id_venta'))::INTEGER AS id_venta, total
              FROM (SELECT n, SUM(cantidad * precio_venta) AS total FROM linea GROUP BY n) t),
        v AS (
            INSERT INTO venta (id_venta, id_caja, id_usuario_venta, fecha_venta, total_venta, forma_pago,
                monto_recibido, transferencia_confirmada)
            SELECT id_venta, v_caja, v_cajero, v_dia + TIME '07:40' + n * INTERVAL '12 minutes', total,
                   CASE WHEN n % 5 = 0 THEN 'TRANSFERENCIA' ELSE 'EFECTIVO' END, CASE
                       WHEN n % 5 <> 0 THEN ceil(total) END, n % 5 = 0
              FROM cabecera RETURNING id_venta)
        INSERT INTO detalle_venta (id_venta, id_producto, cantidad, precio_unitario, costo_unitario)
        SELECT c.id_venta, l.id_producto, l.cantidad, l.precio_venta, l.costo
          FROM linea l JOIN cabecera c USING (n) JOIN v ON v.id_venta = c.id_venta;
        UPDATE caja SET estado_caja = 'CERRADA', id_usuario_cierre = v_admin, fecha_cierre = v_dia + TIME '20:10',
               efectivo_contado = fn_efectivo_esperado(v_caja) WHERE id_caja = v_caja;
    END LOOP;
END;
$$;

UPDATE producto p SET stock = p.stock - s.vendido
  FROM (SELECT d.id_producto, SUM(d.cantidad) AS vendido FROM detalle_venta d JOIN lista USING (id_producto)
      GROUP BY d.id_producto) s
 WHERE p.id_producto = s.id_producto;
COMMIT;
ANALYZE producto, movimiento_inventario, caja, venta, detalle_venta;
