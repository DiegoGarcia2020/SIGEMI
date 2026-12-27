-- =====================================================================
-- SIGEMI - Artefacto 12: datos de prueba (v1.1)
-- Ejecutar como sigemi_admin en una base de DESARROLLO, despues de 05.
-- Los productos, precios, proveedores y personas son ficticios. Los
-- codigos de barras empiezan con 29 (uso interno) para no coincidir con
-- productos reales. Clave de los tres usuarios: Prueba2026
-- Las fechas se calculan desde hoy, para que el panel y los reportes
-- siempre tengan datos recientes.
-- =====================================================================
\set ON_ERROR_STOP on
SET client_min_messages = warning;

DO $$
BEGIN
    IF current_database() = 'sigemi' THEN
        RAISE EXCEPTION 'Esta es la base definitiva: los datos de prueba solo se cargan en una base de desarrollo';
    END IF;
    IF EXISTS (SELECT 1 FROM producto) OR EXISTS (SELECT 1 FROM usuario) THEN
        RAISE EXCEPTION 'La base ya tiene datos: los datos de prueba se cargan en una base recien creada';
    END IF;
END;
$$;

-- pgcrypto solo se usa aqui, para generar las claves con BCrypt
CREATE EXTENSION pgcrypto;

BEGIN;

INSERT INTO usuario (id_rol, nombre_usuario, nombre_completo, contrasena_hash, activo, fecha_creacion)
SELECT r.id_rol, d.usuario, d.nombre, crypt('Prueba2026', gen_salt('bf', 10)), d.activo, CURRENT_DATE - 31
  FROM (VALUES ('ADMINISTRADOR', 'admin.prueba',   'Administradora de Prueba', TRUE),
               ('CAJERO',        'cajero.prueba',  'Cajero de Prueba',         TRUE),
               ('CAJERO',        'cajero.antiguo', 'Cajero Desactivado',       FALSE)) AS d (rol, usuario, nombre,
                   activo)
  JOIN rol r ON r.nombre_rol = d.rol;

INSERT INTO proveedor (nombre_proveedor, telefono, ruc) VALUES
    ('Distribuidora de Bebidas Prueba', '0990000001', '1290000001001'),
    ('Confites y Snacks Prueba',        '0990000002', NULL),
    ('Papelería Mayorista Prueba',      NULL,         NULL),
    ('Aseo y Desechables Prueba',       '052000000',  '1290000004001');

-- Catalogo: codigo, nombre, categoria, costo, precio, stock inicial, minimo
CREATE TEMP TABLE carga (codigo TEXT, nombre TEXT, categoria TEXT, costo NUMERIC, precio NUMERIC, inicial INTEGER,
    minimo INTEGER);
INSERT INTO carga VALUES
    ('2900000000001', 'Agua sin gas 500 ml',            'Bebidas',                       0.25, 0.50,  60, 12),
    ('2900000000002', 'Agua sin gas 1 litro',           'Bebidas',                       0.45, 0.80,  30,  6),
    ('2900000000003', 'Gaseosa cola 400 ml',            'Bebidas',                       0.40, 0.60,  48, 12),
    ('2900000000004', 'Gaseosa cola 1,35 litros',       'Bebidas',                       0.95, 1.25,  24,  6),
    ('2900000000005', 'Gaseosa naranja 400 ml',         'Bebidas',                       0.40, 0.60,  36, 12),
    ('2900000000006', 'Jugo de durazno 300 ml',         'Bebidas',                       0.45, 0.75,  24,  6),
    ('2900000000007', 'Bebida hidratante 500 ml',       'Bebidas',                       0.70, 1.00,  20,  6),
    ('2900000000008', 'Té helado de limón 500 ml',      'Bebidas',                       0.55, 0.85,  20,  6),
    ('2900000000011', 'Papas fritas 45 g',              'Snacks',                        0.35, 0.50,  40, 10),
    ('2900000000012', 'Chifles de sal 50 g',            'Snacks',                        0.30, 0.50,  30, 10),
    ('2900000000013', 'Galletas de vainilla',           'Snacks',                        0.28, 0.45,  30, 10),
    ('2900000000014', 'Maní salado 40 g',               'Snacks',                        0.30, 0.50,  25,  5),
    ('2900000000021', 'Caramelos surtidos, paquete de 50', 'Golosinas y confitería',     1.50, 2.25,  10,  2),
    ('2900000000022', 'Chupetes, paquete de 24',        'Golosinas y confitería',        1.80, 2.60,   6,  2),
    ('2900000000023', 'Chocolate en barra 25 g',        'Golosinas y confitería',        0.40, 0.60,  30, 10),
    ('2900000000024', 'Goma de mascar',                 'Golosinas y confitería',        0.06, 0.10, 100, 20),
    ('2900000000031', 'Vasos desechables, paquete de 25', 'Artículos desechables',       0.60, 1.00,  15,  5),
    ('2900000000032', 'Platos desechables, paquete de 20', 'Artículos desechables',      0.90, 1.40,  12,  5),
    ('2900000000033', 'Servilletas, paquete de 100',    'Artículos desechables',         0.45, 0.75,  20,  5),
    ('2900000000041', 'Cuaderno universitario 100 hojas', 'Papelería y útiles escolares', 1.10, 1.75, 20,  5),
    ('2900000000042', 'Esferográfico azul',             'Papelería y útiles escolares',  0.22, 0.40,  50, 10),
    ('2900000000043', 'Lápiz HB',                       'Papelería y útiles escolares',  0.15, 0.30,  40, 10),
    ('2900000000044', 'Borrador blanco',                'Papelería y útiles escolares',  0.12, 0.25,   4,  5),
    ('2900000000051', 'Jabón de tocador 110 g',         'Higiene personal',              0.65, 1.00,  18,  5),
    ('2900000000052', 'Pasta dental 75 ml',             'Higiene personal',              1.20, 1.80,  12,  4),
    ('2900000000053', 'Papel higiénico, 4 rollos',      'Higiene personal',              1.30, 1.90,  16,  5),
    ('2900000000054', 'Champú en sobre 18 ml',          'Higiene personal',              0.18, 0.30,  40, 10);

INSERT INTO producto (id_categoria, codigo_barras, nombre_producto, costo, precio_venta, stock_minimo)
SELECT c.id_categoria, g.codigo, g.nombre, g.costo, g.precio, g.minimo
  FROM carga g JOIN categoria c ON c.nombre_categoria = g.categoria
 ORDER BY g.codigo;

-- Productos sueltos que salen de un paquete (RN-04, RF-13)
INSERT INTO producto (id_categoria, id_producto_paquete, codigo_barras, nombre_producto, costo, precio_venta,
    stock_minimo, unidades_por_paquete)
SELECT p.id_categoria, p.id_producto, d.codigo, d.nombre, d.costo, d.precio, d.minimo, d.unidades
  FROM (VALUES ('2900000000021', '2900000000025', 'Caramelo surtido (unidad)', 0.03, 0.05, 30, 50),
               ('2900000000022', '2900000000026', 'Chupete (unidad)',          0.08, 0.15, 12, 24))
       AS d (paquete, codigo, nombre, costo, precio, minimo, unidades)
  JOIN producto p ON p.codigo_barras = d.paquete;

-- Un producto desactivado, que no debe aparecer en caja
INSERT INTO producto (id_categoria, codigo_barras, nombre_producto, costo, precio_venta, activo)
SELECT id_categoria, '2900000000009', 'Gaseosa descontinuada 400 ml', 0.40, 0.60, FALSE
  FROM categoria WHERE nombre_categoria = 'Bebidas';

-- ---------------------------------------------------------------------
-- Operaciones, con los mismos pasos que hacen los servicios del A10
-- ---------------------------------------------------------------------
CREATE FUNCTION pg_temp.usuario_de(p_nombre TEXT) RETURNS INTEGER LANGUAGE sql AS
$$ SELECT id_usuario FROM usuario WHERE nombre_usuario = p_nombre $$;
CREATE FUNCTION pg_temp.producto_de(p_codigo INTEGER) RETURNS INTEGER LANGUAGE sql AS
$$ SELECT id_producto FROM producto WHERE codigo_barras = '29' || lpad(p_codigo::TEXT, 11, '0') $$;

-- Cambia el stock y guarda el movimiento (IN-4, IN-5)
CREATE FUNCTION pg_temp.mover(p_producto INTEGER, p_tipo TEXT, p_cantidad INTEGER, p_fecha TIMESTAMP,
    p_motivo TEXT DEFAULT NULL)
RETURNS VOID LANGUAGE sql AS $$
    WITH p AS (UPDATE producto SET stock = stock + p_cantidad WHERE id_producto = p_producto RETURNING id_producto,
        stock)
    INSERT INTO movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad, stock_resultante, motivo,
        fecha_movimiento)
    SELECT id_producto, pg_temp.usuario_de('admin.prueba'), p_tipo, p_cantidad, stock, p_motivo, p_fecha FROM p
$$;

-- Registra una venta. Lineas: {{codigo, cantidad}, ...}. Sin recibido es transferencia
CREATE FUNCTION pg_temp.vender(p_caja INTEGER, p_fecha TIMESTAMP, p_lineas INTEGER[], p_recibido NUMERIC,
    p_referencia TEXT DEFAULT NULL)
RETURNS INTEGER LANGUAGE plpgsql AS $$
DECLARE
    v_venta INTEGER;
    v_total NUMERIC(10,2);
BEGIN
    SELECT SUM(p.precio_venta * p_lineas[i][2]) INTO v_total
      FROM generate_subscripts(p_lineas, 1) i JOIN producto p ON p.id_producto = pg_temp.producto_de(p_lineas[i][1]);
    INSERT INTO venta (id_caja, id_usuario_venta, fecha_venta, total_venta, forma_pago, monto_recibido,
        referencia_transferencia, transferencia_confirmada)
    VALUES (p_caja, pg_temp.usuario_de('cajero.prueba'), p_fecha, v_total,
            CASE WHEN p_recibido IS NULL THEN 'TRANSFERENCIA' ELSE 'EFECTIVO' END, p_recibido, p_referencia,
                p_recibido IS NULL)
    RETURNING id_venta INTO v_venta;
    INSERT INTO detalle_venta (id_venta, id_producto, cantidad, precio_unitario, costo_unitario)
    SELECT v_venta, p.id_producto, p_lineas[i][2], p.precio_venta, p.costo
      FROM generate_subscripts(p_lineas, 1) i JOIN producto p ON p.id_producto = pg_temp.producto_de(p_lineas[i][1]);
    UPDATE producto p SET stock = p.stock - d.cantidad FROM detalle_venta d WHERE d.id_venta = v_venta
        AND p.id_producto = d.id_producto;
    RETURN v_venta;
END;
$$;

DO $$
DECLARE
    v_admin   INTEGER := pg_temp.usuario_de('admin.prueba');
    v_cajero  INTEGER := pg_temp.usuario_de('cajero.prueba');
    v_dia     DATE;
    v_caja    INTEGER;
    v_venta   INTEGER;
    v_ingreso INTEGER;
    v_fila    RECORD;
BEGIN
    -- Inventario inicial, hace 30 dias
    FOR v_fila IN SELECT p.id_producto, g.inicial FROM carga g JOIN producto p ON p.codigo_barras = g.codigo
        ORDER BY p.id_producto LOOP
        PERFORM pg_temp.mover(v_fila.id_producto, 'INVENTARIO_INICIAL', v_fila.inicial,
            CURRENT_DATE - 30 + TIME '08:00');
    END LOOP;

    -- Ingreso vigente: sube el stock y el costo del agua de 0,25 a 0,27 (RF-10)
    INSERT INTO ingreso (id_proveedor, id_usuario_registro, numero_factura, fecha_factura, fecha_registro,
        total_ingreso)
    SELECT id_proveedor, v_admin, '001-001-000000101', CURRENT_DATE - 5, CURRENT_DATE - 5 + TIME '10:00', 16.08
      FROM proveedor WHERE nombre_proveedor LIKE 'Distribuidora%' RETURNING id_ingreso INTO v_ingreso;
    INSERT INTO detalle_ingreso (id_ingreso, id_producto, cantidad, costo_unitario, costo_anterior)
    SELECT v_ingreso, p.id_producto, 24, d.costo, p.costo
      FROM (VALUES (1, 0.27), (3, 0.40)) AS d (codigo, costo)
          JOIN producto p ON p.id_producto = pg_temp.producto_de(d.codigo);
    UPDATE producto p SET stock = p.stock + d.cantidad, costo = d.costo_unitario
      FROM detalle_ingreso d WHERE d.id_ingreso = v_ingreso AND p.id_producto = d.id_producto;

    -- Ingreso anulado: el stock y el costo vuelven a como estaban (RF-11)
    INSERT INTO ingreso (id_proveedor, id_usuario_registro, numero_factura, fecha_factura, fecha_registro,
        total_ingreso)
    SELECT id_proveedor, v_admin, '002-001-000000055', CURRENT_DATE - 4, CURRENT_DATE - 4 + TIME '11:00', 4.40
      FROM proveedor WHERE nombre_proveedor LIKE 'Papelería%' RETURNING id_ingreso INTO v_ingreso;
    INSERT INTO detalle_ingreso (id_ingreso, id_producto, cantidad, costo_unitario, costo_anterior)
    SELECT v_ingreso, id_producto, 20, 0.22, costo FROM producto WHERE id_producto = pg_temp.producto_de(42);
    UPDATE ingreso SET estado_ingreso = 'ANULADO', motivo_anulacion = 'Factura registrada por error',
        fecha_anulacion = CURRENT_DATE - 4 + TIME '11:20'
     WHERE id_ingreso = v_ingreso;

    -- Tres dias con la caja cerrada. El segundo tiene un faltante de 1,00
    FOR i IN REVERSE 3..1 LOOP
        v_dia := CURRENT_DATE - i;
        INSERT INTO caja (id_usuario_apertura, fecha_apertura, monto_inicial)
        VALUES (v_cajero, v_dia + TIME '07:30', 20.00) RETURNING id_caja INTO v_caja;
        PERFORM pg_temp.vender(v_caja, v_dia + TIME '08:10', ARRAY[[1, 2], [11, 1]], 2.00);
        PERFORM pg_temp.vender(v_caja, v_dia + TIME '10:25', ARRAY[[41, 1], [42, 2], [43, 2]], 5.00);
        PERFORM pg_temp.vender(v_caja, v_dia + TIME '13:05', ARRAY[[4, 1], [31, 1], [33, 1]], NULL, 'PRUEBA-' || i);
        PERFORM pg_temp.vender(v_caja, v_dia + TIME '17:40', ARRAY[[3, 3], [12, 2], [23, 2]], 10.00);
        UPDATE caja SET estado_caja = 'CERRADA', id_usuario_cierre = v_admin, fecha_cierre = v_dia + TIME '20:05',
               efectivo_contado = fn_efectivo_esperado(v_caja) - CASE WHEN i = 2 THEN 1 ELSE 0 END
         WHERE id_caja = v_caja;
    END LOOP;

    -- Apertura de un paquete de 50 caramelos y una baja (RF-13, RF-12)
    PERFORM pg_temp.mover(pg_temp.producto_de(21), 'APERTURA_SALIDA', -1, CURRENT_DATE - 1 + TIME '09:00');
    PERFORM pg_temp.mover(pg_temp.producto_de(25), 'APERTURA_ENTRADA', 50, CURRENT_DATE - 1 + TIME '09:00');
    PERFORM pg_temp.mover(pg_temp.producto_de(6), 'BAJA', -2, CURRENT_DATE - 1 + TIME '09:30', 'Envase roto');

    -- Caja abierta de hoy, con una venta anulada (RF-21)
    INSERT INTO caja (id_usuario_apertura, fecha_apertura, monto_inicial) VALUES (v_cajero, CURRENT_DATE,
        20.00) RETURNING id_caja INTO v_caja;
    PERFORM pg_temp.vender(v_caja, CURRENT_DATE::TIMESTAMP, ARRAY[[25, 10], [24, 5]], 1.00);
    PERFORM pg_temp.vender(v_caja, CURRENT_DATE::TIMESTAMP, ARRAY[[52, 1], [51, 2]], NULL);
    v_venta := pg_temp.vender(v_caja, CURRENT_DATE::TIMESTAMP, ARRAY[[7, 2]], 5.00);
    UPDATE producto p SET stock = p.stock + d.cantidad FROM detalle_venta d WHERE d.id_venta = v_venta
        AND p.id_producto = d.id_producto;
    UPDATE venta SET estado_venta = 'ANULADA', id_usuario_anulacion = v_admin,
        motivo_anulacion = 'El cliente cambió de producto' WHERE id_venta = v_venta;

    -- Productos solicitados (RF-15)
    INSERT INTO producto_solicitado (id_producto, id_usuario, descripcion_producto, numero_solicitudes,
        estado_solicitud, fecha_primera_solicitud, fecha_ultima_solicitud)
    VALUES (NULL, v_cajero, 'Leche sin lactosa', 3, 'PENDIENTE', CURRENT_DATE - 3, CURRENT_DATE - 1),
           (pg_temp.producto_de(44), v_cajero, 'Borrador blanco', 1, 'PENDIENTE', CURRENT_DATE - 1, CURRENT_DATE - 1),
           (NULL, v_cajero, 'Pilas AA', 2, 'ATENDIDA', CURRENT_DATE - 20, CURRENT_DATE - 15);
END;
$$;

COMMIT;
DROP EXTENSION pgcrypto;
DROP TABLE carga;
