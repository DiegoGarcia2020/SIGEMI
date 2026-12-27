-- =====================================================================
-- SIGEMI - Sistema de Gestion de Ventas e Inventario para Minimarket
-- Artefacto 9: Modelo fisico - Funciones y disparadores (PL/pgSQL), version 1.5 (sin cambios desde la 1.4)
-- Ejecutar despues de 01_SIGEMI_DDL.sql:
--   psql -U postgres -d sigemi -f 02_SIGEMI_PLpgSQL.sql
--
-- Decision de diseno: el stock y el costo de los productos los cambian
-- los servicios de Spring Boot dentro de una transaccion (DA-04, A6).
-- Ninguna funcion de este archivo modifica producto.stock. Los
-- disparadores solo protegen reglas de negocio que no se pueden
-- expresar con CHECK, y las funciones de consulta arman los reportes.
--
-- Concurrencia (v1.2): la base trabaja en READ COMMITTED, el nivel por
-- defecto de PostgreSQL. Las funciones de disparador que validan contra
-- otra fila que otra transaccion puede estar cambiando bloquean esa fila
-- (FOR SHARE o FOR NO KEY UPDATE). Son VOLATILE, asi que cada sentencia
-- usa una instantanea nueva despues de esperar el bloqueo.
--
-- v1.3: en REPEATABLE READ y SERIALIZABLE la transaccion conserva su
-- instantanea aunque espere un bloqueo, y una fila que la otra transaccion
-- solo bloqueo (sin modificarla) no produce error de serializacion; la
-- garantia de SERIALIZABLE tampoco vale si la otra transaccion esta en
-- READ COMMITTED. Por eso F07, F10 y F15, que dependen de ver lo confirmado
-- mientras esperaban, solo aceptan READ COMMITTED (READ UNCOMMITTED se
-- comporta igual en PostgreSQL). Spring Boot usa el nivel por defecto.
-- Ademas, ventas, ingresos y cajas solo nacen en su estado inicial
-- (CONFIRMADA, REGISTRADO, ABIERTA): anular o cerrar es siempre un UPDATE
-- que pasa por F04, F05 y F07.
--
-- v1.4: F04 tambien impide cambiar referencia_transferencia al anular.
-- =====================================================================

BEGIN;

-- =====================================================================
-- 1. Funciones de apoyo
-- =====================================================================

-- F01: efectivo que deberia haber en la caja al cerrar (RF-23)
--      monto inicial + ventas en EFECTIVO no anuladas de esa caja
CREATE OR REPLACE FUNCTION fn_efectivo_esperado(p_id_caja INTEGER)
RETURNS NUMERIC(10,2)
LANGUAGE plpgsql STABLE AS $$
DECLARE
    v_monto_inicial NUMERIC(10,2);
    v_ventas        NUMERIC(10,2);
BEGIN
    SELECT monto_inicial INTO v_monto_inicial
      FROM caja WHERE id_caja = p_id_caja;
    IF NOT FOUND THEN
        RAISE EXCEPTION 'La caja % no existe', p_id_caja;
    END IF;

    SELECT COALESCE(SUM(total_venta), 0) INTO v_ventas
      FROM venta
     WHERE id_caja = p_id_caja
       AND forma_pago = 'EFECTIVO'
       AND estado_venta = 'CONFIRMADA';

    RETURN v_monto_inicial + v_ventas;
END;
$$;

-- F02: indica si un usuario activo tiene un rol dado (RN-07)
CREATE OR REPLACE FUNCTION fn_usuario_tiene_rol(p_id_usuario INTEGER, p_rol VARCHAR)
RETURNS BOOLEAN
LANGUAGE sql STABLE AS $$
    SELECT EXISTS (
        SELECT 1
          FROM usuario u
          JOIN rol r ON r.id_rol = u.id_rol
         WHERE u.id_usuario = p_id_usuario
           AND u.activo
           AND r.nombre_rol = p_rol);
$$;

-- =====================================================================
-- 2. Funciones de disparador
-- =====================================================================

-- F03: impide eliminar o modificar registros que solo se desactivan o
--      se anulan (RN-10, RN-11)
CREATE OR REPLACE FUNCTION fn_bloquear_modificacion()
RETURNS TRIGGER
LANGUAGE plpgsql AS $$
BEGIN
    RAISE EXCEPTION 'La tabla % no permite la operacion %: el registro se desactiva o se anula (RN-10, RN-11)',
        TG_TABLE_NAME, TG_OP
        USING ERRCODE = 'restrict_violation';
END;
$$;

-- F04: solo permite anular una venta confirmada de la caja abierta, y
--      solo un administrador (RN-10, RF-21; regla acordada en la RTF-09, H01).
--      v1.2: bloquea la caja con FOR SHARE hasta el fin de la transaccion;
--      un cierre de caja simultaneo espera a que la anulacion termine.
CREATE OR REPLACE FUNCTION fn_venta_validar_cambio()
RETURNS TRIGGER
LANGUAGE plpgsql AS $$
DECLARE
    v_estado_caja VARCHAR(10);
BEGIN
    IF OLD.estado_venta = 'ANULADA' THEN
        RAISE EXCEPTION 'La venta % ya esta anulada y no se puede modificar', OLD.id_venta;
    END IF;

    IF NEW.estado_venta <> 'ANULADA' THEN
        RAISE EXCEPTION 'Una venta confirmada no se modifica; solo se anula (RN-10)';
    END IF;

    IF (NEW.id_caja, NEW.id_usuario_venta, NEW.fecha_venta, NEW.total_venta, NEW.forma_pago,
        NEW.monto_recibido, NEW.referencia_transferencia, NEW.transferencia_confirmada)
       IS DISTINCT FROM
       (OLD.id_caja, OLD.id_usuario_venta, OLD.fecha_venta, OLD.total_venta, OLD.forma_pago,
        OLD.monto_recibido, OLD.referencia_transferencia, OLD.transferencia_confirmada) THEN
        RAISE EXCEPTION 'Al anular la venta % solo cambian el estado, el usuario, el motivo y la fecha de anulacion',
            OLD.id_venta;
    END IF;

    SELECT estado_caja INTO v_estado_caja
      FROM caja WHERE id_caja = OLD.id_caja
       FOR SHARE;
    IF v_estado_caja <> 'ABIERTA' THEN
        RAISE EXCEPTION 'La venta % es de una caja cerrada; solo se anulan ventas de la caja abierta (RTF-09, H01)',
            OLD.id_venta;
    END IF;

    IF NOT fn_usuario_tiene_rol(NEW.id_usuario_anulacion, 'ADMINISTRADOR') THEN
        RAISE EXCEPTION 'Solo un administrador activo puede anular ventas (RF-21)';
    END IF;

    NEW.fecha_anulacion := COALESCE(NEW.fecha_anulacion, CURRENT_TIMESTAMP);
    RETURN NEW;
END;
$$;

-- F05: solo permite anular un ingreso registrado (RN-10, RF-11).
--      v1.3: un ingreso se inserta siempre REGISTRADO.
CREATE OR REPLACE FUNCTION fn_ingreso_validar_cambio()
RETURNS TRIGGER
LANGUAGE plpgsql AS $$
BEGIN
    IF TG_OP = 'INSERT' THEN
        IF NEW.estado_ingreso <> 'REGISTRADO' THEN
            RAISE EXCEPTION 'Un ingreso se registra en estado REGISTRADO; la anulacion es posterior (RN-10)';
        END IF;
        RETURN NEW;
    END IF;

    IF OLD.estado_ingreso = 'ANULADO' THEN
        RAISE EXCEPTION 'El ingreso % ya esta anulado y no se puede modificar', OLD.id_ingreso;
    END IF;

    IF NEW.estado_ingreso <> 'ANULADO' THEN
        RAISE EXCEPTION 'Un ingreso registrado no se modifica; solo se anula (RN-10)';
    END IF;

    IF (NEW.id_proveedor, NEW.id_usuario_registro, NEW.numero_factura, NEW.fecha_factura,
        NEW.fecha_registro, NEW.total_ingreso)
       IS DISTINCT FROM
       (OLD.id_proveedor, OLD.id_usuario_registro, OLD.numero_factura, OLD.fecha_factura,
        OLD.fecha_registro, OLD.total_ingreso) THEN
        RAISE EXCEPTION 'Al anular el ingreso % solo cambian el estado, el motivo y la fecha de anulacion',
            OLD.id_ingreso;
    END IF;

    NEW.fecha_anulacion := COALESCE(NEW.fecha_anulacion, CURRENT_TIMESTAMP);
    RETURN NEW;
END;
$$;

-- F06: una venta solo se registra en una caja ABIERTA (RN-08, RF-22).
--      v1.2: bloquea la caja con FOR SHARE. FOR SHARE no choca con otras
--      ventas (varias transacciones pueden tenerlo a la vez), pero si con
--      el UPDATE del cierre: el cierre espera a que la venta confirme, y
--      una venta que llega durante un cierre espera y luego ve la caja
--      CERRADA.
--      v1.3: la venta se inserta siempre CONFIRMADA (anularla pasa por F04,
--      que exige un administrador) y no puede ser anterior a la apertura
--      de su caja.
CREATE OR REPLACE FUNCTION fn_venta_validar_caja()
RETURNS TRIGGER
LANGUAGE plpgsql AS $$
DECLARE
    v_estado         VARCHAR(10);
    v_fecha_apertura TIMESTAMP;
BEGIN
    IF NEW.estado_venta <> 'CONFIRMADA' THEN
        RAISE EXCEPTION 'Una venta se registra en estado CONFIRMADA; la anulacion es posterior (RN-10, RF-21)';
    END IF;

    SELECT estado_caja, fecha_apertura INTO v_estado, v_fecha_apertura
      FROM caja WHERE id_caja = NEW.id_caja
       FOR SHARE;

    IF v_estado IS DISTINCT FROM 'ABIERTA' THEN
        RAISE EXCEPTION 'No se puede vender: la caja % no esta abierta (RN-08)', NEW.id_caja;
    END IF;

    IF NEW.fecha_venta < v_fecha_apertura THEN
        RAISE EXCEPTION 'La fecha de la venta (%) es anterior a la apertura de la caja % (%)',
            NEW.fecha_venta, NEW.id_caja, v_fecha_apertura;
    END IF;
    RETURN NEW;
END;
$$;

-- F07: cierre de caja. Una caja cerrada no cambia y los datos de
--      apertura no se editan. Al cerrar, la base calcula el efectivo
--      esperado (RF-23). El disparador se ejecuta despues de obtener el
--      bloqueo de la fila. Como F07 no es STABLE, cada sentencia suya
--      toma una instantanea nueva, y F01 incluye las ventas y anulaciones
--      que confirmaron mientras el cierre esperaba (probado en C1 y C3).
--      v1.3: una caja se inserta siempre ABIERTA (el efectivo esperado solo
--      lo calcula este disparador al cerrar) y el cierre exige READ COMMITTED.
CREATE OR REPLACE FUNCTION fn_caja_validar_cambio()
RETURNS TRIGGER
LANGUAGE plpgsql AS $$
BEGIN
    IF TG_OP = 'INSERT' THEN
        IF NEW.estado_caja <> 'ABIERTA' THEN
            RAISE EXCEPTION 'Una caja se registra en estado ABIERTA; el cierre es posterior (RF-23)';
        END IF;
        RETURN NEW;
    END IF;

    IF OLD.estado_caja = 'CERRADA' THEN
        RAISE EXCEPTION 'La caja % ya esta cerrada y no se puede modificar', OLD.id_caja;
    END IF;

    IF (NEW.id_usuario_apertura, NEW.fecha_apertura, NEW.monto_inicial)
       IS DISTINCT FROM
       (OLD.id_usuario_apertura, OLD.fecha_apertura, OLD.monto_inicial) THEN
        RAISE EXCEPTION 'Los datos de apertura de la caja % no se modifican', OLD.id_caja;
    END IF;

    IF NEW.estado_caja = 'CERRADA' THEN
        -- v1.3: esta validacion depende de READ COMMITTED (ver encabezado)
        IF current_setting('transaction_isolation') NOT IN ('read committed', 'read uncommitted') THEN
            RAISE EXCEPTION '%: requiere READ COMMITTED; con una instantanea de transaccion (REPEATABLE READ o SERIALIZABLE) el bloqueo no garantiza ver el dato nuevo (A9 v1.3)', TG_NAME;
        END IF;
        NEW.fecha_cierre      := COALESCE(NEW.fecha_cierre, CURRENT_TIMESTAMP);
        NEW.efectivo_esperado := fn_efectivo_esperado(OLD.id_caja);
    END IF;
    RETURN NEW;
END;
$$;

-- F08: una venta tiene al menos un detalle, su total es la suma de sus
--      lineas (R17 1,n; RF-19) y sus lineas se registraron en la misma
--      transaccion que la cabecera. Se revisa al confirmar la transaccion.
--      v1.2: la columna de sistema xmin guarda la transaccion que inserto
--      cada fila; si una linea tiene un xmin distinto al de la cabecera,
--      se agrego despues a una venta ya registrada (RN-10).
CREATE OR REPLACE FUNCTION fn_venta_validar_total()
RETURNS TRIGGER
LANGUAGE plpgsql AS $$
DECLARE
    v_id_venta    INTEGER := NEW.id_venta;
    v_xmin        XID;
    v_total       NUMERIC(10,2);
    v_lineas      NUMERIC(10,2);
    v_cantidad    INTEGER;
    v_posteriores INTEGER;
BEGIN
    SELECT total_venta, xmin INTO v_total, v_xmin
      FROM venta WHERE id_venta = v_id_venta;

    SELECT COUNT(*),
           COALESCE(SUM(cantidad * precio_unitario), 0),
           COUNT(*) FILTER (WHERE xmin <> v_xmin)
      INTO v_cantidad, v_lineas, v_posteriores
      FROM detalle_venta WHERE id_venta = v_id_venta;

    IF v_posteriores > 0 THEN
        RAISE EXCEPTION 'No se pueden agregar productos a la venta %: ya estaba registrada (RN-10)', v_id_venta;
    END IF;

    IF v_cantidad = 0 THEN
        RAISE EXCEPTION 'La venta % no tiene productos (R17: 1,n)', v_id_venta;
    END IF;

    IF v_total <> v_lineas THEN
        RAISE EXCEPTION 'El total de la venta % (%) no coincide con la suma de sus lineas (%)',
            v_id_venta, v_total, v_lineas;
    END IF;
    RETURN NULL;
END;
$$;

-- F09: un ingreso tiene al menos un detalle (R06 1,n) y sus lineas se
--      registraron en la misma transaccion que la cabecera (v1.2, igual
--      que F08). El total es el de la factura, por eso no se compara con
--      las lineas; queda fijo al registrar (A8, seccion 2.5).
CREATE OR REPLACE FUNCTION fn_ingreso_validar_detalle()
RETURNS TRIGGER
LANGUAGE plpgsql AS $$
DECLARE
    v_xmin        XID;
    v_cantidad    INTEGER;
    v_posteriores INTEGER;
BEGIN
    SELECT xmin INTO v_xmin FROM ingreso WHERE id_ingreso = NEW.id_ingreso;

    SELECT COUNT(*), COUNT(*) FILTER (WHERE xmin <> v_xmin)
      INTO v_cantidad, v_posteriores
      FROM detalle_ingreso WHERE id_ingreso = NEW.id_ingreso;

    IF v_posteriores > 0 THEN
        RAISE EXCEPTION 'No se pueden agregar productos al ingreso %: ya estaba registrado (RN-10)', NEW.id_ingreso;
    END IF;

    IF v_cantidad = 0 THEN
        RAISE EXCEPTION 'El ingreso % no tiene productos (R06: 1,n)', NEW.id_ingreso;
    END IF;
    RETURN NULL;
END;
$$;

-- F10: paquete y suelto (RN-04, RF-13). El paquete de un producto
--      suelto no puede ser a su vez un producto suelto, y un producto
--      que ya es paquete de otros no puede volverse suelto. Con la
--      restriccion ck_producto_no_es_su_paquete no hay ciclos: la cadena
--      tiene como maximo un nivel.
--      v1.2: bloquea el producto paquete con FOR SHARE, para que dos
--      cambios simultaneos no formen una cadena de dos niveles.
--      v1.3: exige READ COMMITTED.
CREATE OR REPLACE FUNCTION fn_producto_validar_paquete()
RETURNS TRIGGER
LANGUAGE plpgsql AS $$
DECLARE
    v_paquete_del_paquete INTEGER;
BEGIN
    IF NEW.id_producto_paquete IS NOT NULL THEN
        -- v1.3: esta validacion depende de READ COMMITTED (ver encabezado)
        IF current_setting('transaction_isolation') NOT IN ('read committed', 'read uncommitted') THEN
            RAISE EXCEPTION '%: requiere READ COMMITTED; con una instantanea de transaccion (REPEATABLE READ o SERIALIZABLE) el bloqueo no garantiza ver el dato nuevo (A9 v1.3)', TG_NAME;
        END IF;
        SELECT id_producto_paquete INTO v_paquete_del_paquete
          FROM producto
         WHERE id_producto = NEW.id_producto_paquete
           FOR SHARE;
        IF v_paquete_del_paquete IS NOT NULL THEN
            RAISE EXCEPTION 'El producto % es suelto; no puede ser el paquete de otro producto (RN-04)',
                NEW.id_producto_paquete;
        END IF;

        IF EXISTS (SELECT 1 FROM producto
                    WHERE id_producto_paquete = NEW.id_producto) THEN
            RAISE EXCEPTION 'El producto % ya es paquete de otros productos; no puede ser suelto (RN-04)',
                NEW.id_producto;
        END IF;
    END IF;
    RETURN NEW;
END;
$$;

-- F15: el sistema no puede quedar sin un administrador activo (RTF-09,
--      H02; v1.2). Bloquea la fila del rol ADMINISTRADOR con
--      FOR NO KEY UPDATE para que dos desactivaciones simultaneas se
--      ejecuten una despues de otra; la segunda ya ve la primera.
--      v1.3: exige READ COMMITTED (en REPEATABLE READ se comprobo que dos
--      desactivaciones simultaneas dejaban 0 administradores activos, y en
--      SERIALIZABLE que un cierre omitia una venta confirmada en paralelo).
CREATE OR REPLACE FUNCTION fn_usuario_validar_ultimo_admin()
RETURNS TRIGGER
LANGUAGE plpgsql AS $$
DECLARE
    v_id_rol_admin INTEGER;
BEGIN
    -- v1.3: esta validacion depende de READ COMMITTED (ver encabezado)
    IF current_setting('transaction_isolation') NOT IN ('read committed', 'read uncommitted') THEN
        RAISE EXCEPTION '%: requiere READ COMMITTED; con una instantanea de transaccion (REPEATABLE READ o SERIALIZABLE) el bloqueo no garantiza ver el dato nuevo (A9 v1.3)', TG_NAME;
    END IF;
    SELECT id_rol INTO v_id_rol_admin
      FROM rol WHERE nombre_rol = 'ADMINISTRADOR'
       FOR NO KEY UPDATE;

    IF OLD.activo AND OLD.id_rol = v_id_rol_admin
       AND NOT (NEW.activo AND NEW.id_rol = v_id_rol_admin)
       AND NOT EXISTS (SELECT 1 FROM usuario
                        WHERE id_rol = v_id_rol_admin
                          AND activo
                          AND id_usuario <> OLD.id_usuario) THEN
        RAISE EXCEPTION 'El usuario % es el ultimo administrador activo: no se puede desactivar ni cambiar de rol (RTF-09, H02)',
            OLD.nombre_usuario;
    END IF;
    RETURN NEW;
END;
$$;

-- F16: apertura de paquete (RF-13; v1.2). La salida es de un producto
--      que es paquete de algun suelto, y la entrada es de un producto
--      suelto en multiplos de sus unidades por paquete.
CREATE OR REPLACE FUNCTION fn_movimiento_validar_apertura()
RETURNS TRIGGER
LANGUAGE plpgsql AS $$
DECLARE
    v_paquete  INTEGER;
    v_unidades INTEGER;
BEGIN
    IF NEW.tipo_movimiento = 'APERTURA_ENTRADA' THEN
        SELECT id_producto_paquete, unidades_por_paquete INTO v_paquete, v_unidades
          FROM producto WHERE id_producto = NEW.id_producto;
        IF v_paquete IS NULL THEN
            RAISE EXCEPTION 'APERTURA_ENTRADA: el producto % no es un producto suelto (RF-13)', NEW.id_producto;
        END IF;
        IF NEW.cantidad % v_unidades <> 0 THEN
            RAISE EXCEPTION 'APERTURA_ENTRADA: la cantidad % no es multiplo de % unidades por paquete (RF-13)',
                NEW.cantidad, v_unidades;
        END IF;
    ELSIF NEW.tipo_movimiento = 'APERTURA_SALIDA' THEN
        IF NOT EXISTS (SELECT 1 FROM producto WHERE id_producto_paquete = NEW.id_producto) THEN
            RAISE EXCEPTION 'APERTURA_SALIDA: el producto % no es paquete de ningun producto suelto (RF-13)', NEW.id_producto;
        END IF;
    END IF;
    RETURN NEW;
END;
$$;

-- =====================================================================
-- 3. Disparadores
-- =====================================================================

-- T01-T04: catalogos que se desactivan, no se eliminan (RN-11)
CREATE TRIGGER trg_usuario_no_eliminar   BEFORE DELETE ON usuario
    FOR EACH ROW EXECUTE FUNCTION fn_bloquear_modificacion();
CREATE TRIGGER trg_categoria_no_eliminar BEFORE DELETE ON categoria
    FOR EACH ROW EXECUTE FUNCTION fn_bloquear_modificacion();
CREATE TRIGGER trg_producto_no_eliminar  BEFORE DELETE ON producto
    FOR EACH ROW EXECUTE FUNCTION fn_bloquear_modificacion();
CREATE TRIGGER trg_proveedor_no_eliminar BEFORE DELETE ON proveedor
    FOR EACH ROW EXECUTE FUNCTION fn_bloquear_modificacion();

-- T05-T07: operaciones que se anulan, no se eliminan (RN-10)
CREATE TRIGGER trg_venta_no_eliminar   BEFORE DELETE ON venta
    FOR EACH ROW EXECUTE FUNCTION fn_bloquear_modificacion();
CREATE TRIGGER trg_ingreso_no_eliminar BEFORE DELETE ON ingreso
    FOR EACH ROW EXECUTE FUNCTION fn_bloquear_modificacion();
CREATE TRIGGER trg_caja_no_eliminar    BEFORE DELETE ON caja
    FOR EACH ROW EXECUTE FUNCTION fn_bloquear_modificacion();

-- T08-T10: detalles y movimientos son historicos: no se editan ni eliminan
CREATE TRIGGER trg_detalle_venta_inmutable   BEFORE UPDATE OR DELETE ON detalle_venta
    FOR EACH ROW EXECUTE FUNCTION fn_bloquear_modificacion();
CREATE TRIGGER trg_detalle_ingreso_inmutable BEFORE UPDATE OR DELETE ON detalle_ingreso
    FOR EACH ROW EXECUTE FUNCTION fn_bloquear_modificacion();
CREATE TRIGGER trg_movimiento_inmutable      BEFORE UPDATE OR DELETE ON movimiento_inventario
    FOR EACH ROW EXECUTE FUNCTION fn_bloquear_modificacion();

-- T11-T12: anulaciones (v1.3: T12 tambien revisa el INSERT del ingreso)
CREATE TRIGGER trg_venta_validar_cambio   BEFORE UPDATE ON venta
    FOR EACH ROW EXECUTE FUNCTION fn_venta_validar_cambio();
CREATE TRIGGER trg_ingreso_validar_cambio BEFORE INSERT OR UPDATE ON ingreso
    FOR EACH ROW EXECUTE FUNCTION fn_ingreso_validar_cambio();

-- T13-T14: caja (v1.3: T14 tambien revisa el INSERT de la caja)
CREATE TRIGGER trg_venta_validar_caja  BEFORE INSERT ON venta
    FOR EACH ROW EXECUTE FUNCTION fn_venta_validar_caja();
CREATE TRIGGER trg_caja_validar_cambio BEFORE INSERT OR UPDATE ON caja
    FOR EACH ROW EXECUTE FUNCTION fn_caja_validar_cambio();

-- T15-T17 y T19: cabecera y detalle, revisados al confirmar la transaccion
CREATE CONSTRAINT TRIGGER trg_venta_validar_total
    AFTER INSERT ON venta
    DEFERRABLE INITIALLY DEFERRED
    FOR EACH ROW EXECUTE FUNCTION fn_venta_validar_total();
CREATE CONSTRAINT TRIGGER trg_detalle_venta_validar_total
    AFTER INSERT ON detalle_venta
    DEFERRABLE INITIALLY DEFERRED
    FOR EACH ROW EXECUTE FUNCTION fn_venta_validar_total();
CREATE CONSTRAINT TRIGGER trg_ingreso_validar_detalle
    AFTER INSERT ON ingreso
    DEFERRABLE INITIALLY DEFERRED
    FOR EACH ROW EXECUTE FUNCTION fn_ingreso_validar_detalle();
-- T19 (v1.2): un detalle agregado a un ingreso ya registrado
CREATE CONSTRAINT TRIGGER trg_detalle_ingreso_validar
    AFTER INSERT ON detalle_ingreso
    DEFERRABLE INITIALLY DEFERRED
    FOR EACH ROW EXECUTE FUNCTION fn_ingreso_validar_detalle();

-- T18: paquete y suelto
CREATE TRIGGER trg_producto_validar_paquete BEFORE INSERT OR UPDATE OF id_producto_paquete ON producto
    FOR EACH ROW EXECUTE FUNCTION fn_producto_validar_paquete();

-- T20 (v1.2): ultimo administrador activo. Solo se ejecuta cuando cambia
-- el estado o el rol, no cuando se actualiza ultimo_acceso al iniciar sesion.
CREATE TRIGGER trg_usuario_validar_ultimo_admin BEFORE UPDATE OF activo, id_rol ON usuario
    FOR EACH ROW
    WHEN (OLD.activo IS DISTINCT FROM NEW.activo OR OLD.id_rol IS DISTINCT FROM NEW.id_rol)
    EXECUTE FUNCTION fn_usuario_validar_ultimo_admin();

-- T21 (v1.2): apertura de paquete
CREATE TRIGGER trg_movimiento_validar_apertura BEFORE INSERT ON movimiento_inventario
    FOR EACH ROW
    WHEN (NEW.tipo_movimiento IN ('APERTURA_ENTRADA', 'APERTURA_SALIDA'))
    EXECUTE FUNCTION fn_movimiento_validar_apertura();

-- =====================================================================
-- 4. Vista y funciones de consulta para el panel y los reportes
--    (las llama ReporteService; no modifican datos)
-- =====================================================================

-- V02 (v1.2): inventario valorizado de los productos activos, base del
--      reporte general de inventario (RF-27, AR-5). El valor usa el costo
--      vigente del producto (el del ultimo ingreso, RF-10).
CREATE OR REPLACE VIEW vw_inventario AS
SELECT p.id_producto,
       p.codigo_barras,
       p.nombre_producto,
       c.nombre_categoria,
       p.stock,
       p.stock_minimo,
       p.costo,
       p.stock * p.costo                 AS valor_inventario,  -- v1.3: sin NUMERIC(12,2), que se desbordaba
       (p.stock <= p.stock_minimo)       AS stock_bajo
  FROM producto p
  JOIN categoria c ON c.id_categoria = p.id_categoria
 WHERE p.activo;

-- V01: productos activos con stock igual o menor al minimo (RF-14, IN-7).
--      v1.2: se arma sobre V02 para no repetir la condicion.
CREATE OR REPLACE VIEW vw_productos_stock_bajo AS
SELECT id_producto,
       codigo_barras,
       nombre_producto,
       nombre_categoria,
       stock,
       stock_minimo
  FROM vw_inventario
 WHERE stock_bajo;

-- F11: panel del dia (RF-24, AR-4)
CREATE OR REPLACE FUNCTION fn_panel_del_dia(p_fecha DATE DEFAULT CURRENT_DATE)
RETURNS TABLE (
    numero_ventas          INTEGER,
    total_vendido          NUMERIC(10,2),
    total_efectivo         NUMERIC(10,2),
    total_transferencia    NUMERIC(10,2),
    ganancia               NUMERIC(10,2),
    productos_stock_bajo   INTEGER,
    solicitudes_pendientes INTEGER)
LANGUAGE sql STABLE AS $$
    WITH v AS (
        SELECT id_venta, total_venta, forma_pago
          FROM venta
         WHERE estado_venta = 'CONFIRMADA'
           AND fecha_venta >= p_fecha
           AND fecha_venta <  p_fecha + 1)
    SELECT
        (SELECT COUNT(*) FROM v)::INTEGER,
        (SELECT COALESCE(SUM(total_venta), 0) FROM v)::NUMERIC(10,2),
        (SELECT COALESCE(SUM(total_venta), 0) FROM v WHERE forma_pago = 'EFECTIVO')::NUMERIC(10,2),
        (SELECT COALESCE(SUM(total_venta), 0) FROM v WHERE forma_pago = 'TRANSFERENCIA')::NUMERIC(10,2),
        (SELECT COALESCE(SUM(d.cantidad * (d.precio_unitario - d.costo_unitario)), 0)
           FROM detalle_venta d JOIN v ON v.id_venta = d.id_venta)::NUMERIC(10,2),
        (SELECT COUNT(*) FROM vw_productos_stock_bajo)::INTEGER,
        (SELECT COUNT(*) FROM producto_solicitado WHERE estado_solicitud = 'PENDIENTE')::INTEGER;
$$;

-- F12: reporte de ventas por dia en un periodo (RF-25, AR-5)
CREATE OR REPLACE FUNCTION fn_reporte_ventas(p_desde DATE, p_hasta DATE)
RETURNS TABLE (
    fecha               DATE,
    numero_ventas       INTEGER,
    total_efectivo      NUMERIC(10,2),
    total_transferencia NUMERIC(10,2),
    total_vendido       NUMERIC(10,2),
    ganancia            NUMERIC(10,2))
LANGUAGE sql STABLE AS $$
    WITH v AS (
        SELECT v.id_venta, v.fecha_venta::DATE AS fecha, v.total_venta, v.forma_pago,
               (SELECT SUM(d.cantidad * (d.precio_unitario - d.costo_unitario))
                  FROM detalle_venta d WHERE d.id_venta = v.id_venta) AS ganancia
          FROM venta v
         WHERE v.estado_venta = 'CONFIRMADA'
           AND v.fecha_venta >= p_desde
           AND v.fecha_venta <  p_hasta + 1)
    SELECT fecha,
           COUNT(*)::INTEGER,
           COALESCE(SUM(total_venta) FILTER (WHERE forma_pago = 'EFECTIVO'), 0)::NUMERIC(10,2),
           COALESCE(SUM(total_venta) FILTER (WHERE forma_pago = 'TRANSFERENCIA'), 0)::NUMERIC(10,2),
           SUM(total_venta)::NUMERIC(10,2),
           SUM(ganancia)::NUMERIC(10,2)
      FROM v
     GROUP BY fecha
     ORDER BY fecha;
$$;

-- F13: productos mas vendidos en un periodo (RF-26, AR-5)
CREATE OR REPLACE FUNCTION fn_productos_mas_vendidos(p_desde DATE, p_hasta DATE, p_limite INTEGER DEFAULT 10)
RETURNS TABLE (
    id_producto        INTEGER,
    codigo_barras      VARCHAR(30),
    nombre_producto    VARCHAR(100),
    unidades_vendidas  INTEGER,
    total_vendido      NUMERIC(10,2),
    ganancia           NUMERIC(10,2))
LANGUAGE sql STABLE AS $$
    SELECT p.id_producto,
           p.codigo_barras,
           p.nombre_producto,
           SUM(d.cantidad)::INTEGER,
           SUM(d.cantidad * d.precio_unitario)::NUMERIC(10,2),
           SUM(d.cantidad * (d.precio_unitario - d.costo_unitario))::NUMERIC(10,2)
      FROM detalle_venta d
      JOIN venta v    ON v.id_venta = d.id_venta
      JOIN producto p ON p.id_producto = d.id_producto
     WHERE v.estado_venta = 'CONFIRMADA'
       AND v.fecha_venta >= p_desde
       AND v.fecha_venta <  p_hasta + 1
     GROUP BY p.id_producto, p.codigo_barras, p.nombre_producto
     ORDER BY 4 DESC, 5 DESC
     LIMIT p_limite;
$$;

-- F14: bajas de inventario en un periodo (RF-12; RF-27: bajas del mes)
CREATE OR REPLACE FUNCTION fn_reporte_bajas(p_desde DATE, p_hasta DATE)
RETURNS TABLE (
    fecha_movimiento TIMESTAMP,
    codigo_barras    VARCHAR(30),
    nombre_producto  VARCHAR(100),
    cantidad         INTEGER,
    motivo           VARCHAR(200),
    usuario          VARCHAR(30))
LANGUAGE sql STABLE AS $$
    SELECT m.fecha_movimiento, p.codigo_barras, p.nombre_producto,
           -m.cantidad, m.motivo, u.nombre_usuario
      FROM movimiento_inventario m
      JOIN producto p ON p.id_producto = m.id_producto
      JOIN usuario u  ON u.id_usuario = m.id_usuario
     WHERE m.tipo_movimiento = 'BAJA'
       AND m.fecha_movimiento >= p_desde
       AND m.fecha_movimiento <  p_hasta + 1
     ORDER BY m.fecha_movimiento;
$$;

COMMIT;
