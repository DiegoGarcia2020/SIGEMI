-- =====================================================================
-- SIGEMI - Sistema de Gestion de Ventas e Inventario para Minimarket
-- Artefacto 9: Modelo fisico - Funciones, disparadores y procedimientos
-- almacenados en Transact-SQL (version 2.0). Ejecutar despues de 01.
--
-- Reparto de responsabilidades (A5 v3.0, DA-04): los servicios de C# abren
-- la transaccion y cambian el stock y el costo de los productos. Ningun
-- objeto de este archivo modifica producto. La base protege la integridad:
--   * los procedimientos guardan juntas las filas que forman una operacion;
--   * los disparadores rechazan cambios que rompen una regla de negocio.
--
-- SQL Server no tiene disparadores que esperen al final de la transaccion.
-- Por eso la venta y el ingreso se registran con un procedimiento que recibe
-- la cabecera y todas sus lineas, y las guarda con dos INSERT seguidos.
--
-- Concurrencia: la base trabaja con bloqueos (READ_COMMITTED_SNAPSHOT y
-- ALLOW_SNAPSHOT_ISOLATION en OFF, script 00). Toda operacion que depende de
-- la caja la bloquea primero: compartido (REPEATABLEREAD) para vender o
-- anular, exclusivo (XLOCK) para cerrar. El orden siempre es caja y luego
-- venta, para que dos operaciones no se bloqueen entre si.
--
-- Errores: las reglas usan THROW con numeros propios, de 51001 a 51015 (A9,
-- tabla de errores). Un error dentro de un disparador deshace toda la
-- transaccion.
-- =====================================================================
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- =====================================================================
-- 1. Tipos de tabla y funciones de apoyo
-- =====================================================================

-- TT1 y TT2: lineas de una venta y de un ingreso (parametros de PA1 y PA3)
CREATE TYPE dbo.tipo_linea_venta AS TABLE (
    id_producto      INT           NOT NULL PRIMARY KEY,
    cantidad         INT           NOT NULL,
    precio_unitario  DECIMAL(10,2) NOT NULL,
    costo_unitario   DECIMAL(10,2) NOT NULL
);
GO
CREATE TYPE dbo.tipo_linea_ingreso AS TABLE (
    id_producto     INT           NOT NULL PRIMARY KEY,
    cantidad        INT           NOT NULL,
    costo_unitario  DECIMAL(10,2) NOT NULL,
    costo_anterior  DECIMAL(10,2) NOT NULL
);
GO

-- F01: efectivo que deberia haber en la caja al cerrar (RF-23):
--      monto inicial + ventas en EFECTIVO no anuladas. NULL si no existe.
CREATE FUNCTION dbo.fn_efectivo_esperado (@id_caja INT)
RETURNS DECIMAL(10,2)
AS
BEGIN
    RETURN (SELECT c.monto_inicial + COALESCE((SELECT SUM(v.total_venta)
                                                 FROM dbo.venta v
                                                WHERE v.id_caja = c.id_caja
                                                  AND v.forma_pago = 'EFECTIVO'
                                                  AND v.estado_venta = 'CONFIRMADA'), 0)
              FROM dbo.caja c
             WHERE c.id_caja = @id_caja);
END;
GO

-- F02: indica si un usuario activo tiene un rol dado (RN-07)
CREATE FUNCTION dbo.fn_usuario_tiene_rol (@id_usuario INT, @rol VARCHAR(20))
RETURNS BIT
AS
BEGIN
    RETURN CASE WHEN EXISTS (SELECT 1
                               FROM dbo.usuario u
                               JOIN dbo.rol r ON r.id_rol = u.id_rol
                              WHERE u.id_usuario = @id_usuario
                                AND u.activo = 1
                                AND r.nombre_rol = @rol) THEN 1 ELSE 0 END;
END;
GO

-- =====================================================================
-- 2. Disparadores
-- =====================================================================

-- T01-T07: registros que se desactivan o se anulan, no se eliminan
--          (RN-10, RN-11). INSTEAD OF actua antes de revisar las claves
--          foraneas, asi que el mensaje explica la regla.
CREATE TRIGGER dbo.trg_usuario_no_eliminar ON dbo.usuario INSTEAD OF DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM deleted)
        THROW 51001, 'La tabla usuario no permite DELETE: el usuario se desactiva (RN-11)', 1;
END;
GO
CREATE TRIGGER dbo.trg_categoria_no_eliminar ON dbo.categoria INSTEAD OF DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM deleted)
        THROW 51001, 'La tabla categoria no permite DELETE: la categoria se desactiva (RN-11)', 1;
END;
GO
CREATE TRIGGER dbo.trg_producto_no_eliminar ON dbo.producto INSTEAD OF DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM deleted)
        THROW 51001, 'La tabla producto no permite DELETE: el producto se desactiva (RN-11)', 1;
END;
GO
CREATE TRIGGER dbo.trg_proveedor_no_eliminar ON dbo.proveedor INSTEAD OF DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM deleted)
        THROW 51001, 'La tabla proveedor no permite DELETE: el proveedor se desactiva (RN-11)', 1;
END;
GO
CREATE TRIGGER dbo.trg_venta_no_eliminar ON dbo.venta INSTEAD OF DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM deleted)
        THROW 51001, 'La tabla venta no permite DELETE: la venta se anula (RN-10)', 1;
END;
GO
CREATE TRIGGER dbo.trg_ingreso_no_eliminar ON dbo.ingreso INSTEAD OF DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM deleted)
        THROW 51001, 'La tabla ingreso no permite DELETE: el ingreso se anula (RN-10)', 1;
END;
GO
CREATE TRIGGER dbo.trg_caja_no_eliminar ON dbo.caja INSTEAD OF DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM deleted)
        THROW 51001, 'La tabla caja no permite DELETE: la caja se cierra (RN-10)', 1;
END;
GO

-- T08-T10: detalles y movimientos son historicos: no se editan ni eliminan
CREATE TRIGGER dbo.trg_detalle_venta_inmutable ON dbo.detalle_venta INSTEAD OF UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM deleted)
        THROW 51001, 'La tabla detalle_venta no permite UPDATE ni DELETE: la venta se anula (RN-10)', 1;
END;
GO
CREATE TRIGGER dbo.trg_detalle_ingreso_inmutable ON dbo.detalle_ingreso INSTEAD OF UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM deleted)
        THROW 51001, 'La tabla detalle_ingreso no permite UPDATE ni DELETE: el ingreso se anula (RN-10)', 1;
END;
GO
CREATE TRIGGER dbo.trg_movimiento_inmutable ON dbo.movimiento_inventario INSTEAD OF UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM deleted)
        THROW 51001, 'La tabla movimiento_inventario no permite UPDATE ni DELETE: es un historico (RN-10)', 1;
END;
GO

-- T11: una venta confirmada solo se puede anular, mientras su caja siga
--      abierta y por un administrador activo (RN-10, RF-21; RTF-09, H01)
CREATE TRIGGER dbo.trg_venta_validar_cambio ON dbo.venta AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM inserted) RETURN;

    IF EXISTS (SELECT 1 FROM deleted WHERE estado_venta = 'ANULADA')
        THROW 51002, 'La venta ya esta anulada y no se puede modificar (RN-10)', 1;

    IF EXISTS (SELECT 1 FROM inserted WHERE estado_venta <> 'ANULADA')
        THROW 51002, 'Una venta confirmada no se modifica; solo se anula (RN-10)', 1;

    IF EXISTS (SELECT 1 FROM inserted i JOIN deleted d ON d.id_venta = i.id_venta
                WHERE EXISTS (SELECT i.id_caja, i.id_usuario_venta, i.fecha_venta, i.total_venta, i.forma_pago,
                                     i.monto_recibido, i.referencia_transferencia, i.transferencia_confirmada
                              EXCEPT
                              SELECT d.id_caja, d.id_usuario_venta, d.fecha_venta, d.total_venta, d.forma_pago,
                                     d.monto_recibido, d.referencia_transferencia, d.transferencia_confirmada))
        THROW 51003, 'Al anular una venta solo cambian el estado, el usuario, el motivo y la fecha de anulacion', 1;

    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.caja c WITH (REPEATABLEREAD) ON c.id_caja = i.id_caja
                WHERE c.estado_caja <> 'ABIERTA')
        THROW 51004, 'La venta es de una caja cerrada; solo se anulan ventas de la caja abierta (RF-21)', 1;

    IF EXISTS (SELECT 1 FROM inserted
                WHERE dbo.fn_usuario_tiene_rol(id_usuario_anulacion, 'ADMINISTRADOR') = 0)
        THROW 51005, 'Solo un administrador activo puede anular ventas (RF-21)', 1;
END;
GO

-- T12: un ingreso nace REGISTRADO y despues solo se puede anular (RN-10, RF-11)
CREATE TRIGGER dbo.trg_ingreso_validar_cambio ON dbo.ingreso AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM inserted) RETURN;

    IF NOT EXISTS (SELECT 1 FROM deleted)
    BEGIN
        IF EXISTS (SELECT 1 FROM inserted WHERE estado_ingreso <> 'REGISTRADO')
            THROW 51006, 'Un ingreso se registra en estado REGISTRADO; la anulacion es posterior (RN-10)', 1;
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE estado_ingreso = 'ANULADO')
        THROW 51002, 'El ingreso ya esta anulado y no se puede modificar (RN-10)', 1;

    IF EXISTS (SELECT 1 FROM inserted WHERE estado_ingreso <> 'ANULADO')
        THROW 51002, 'Un ingreso registrado no se modifica; solo se anula (RN-10)', 1;

    IF EXISTS (SELECT 1 FROM inserted i JOIN deleted d ON d.id_ingreso = i.id_ingreso
                WHERE EXISTS (SELECT i.id_proveedor, i.id_usuario_registro, i.numero_factura, i.fecha_factura,
                                     i.fecha_registro, i.total_ingreso
                              EXCEPT
                              SELECT d.id_proveedor, d.id_usuario_registro, d.numero_factura, d.fecha_factura,
                                     d.fecha_registro, d.total_ingreso))
        THROW 51003, 'Al anular un ingreso solo cambian el estado, el motivo y la fecha de anulacion', 1;
END;
GO

-- T13: una venta nace CONFIRMADA, en una caja ABIERTA y despues de su
--      apertura (RN-08, RF-22)
CREATE TRIGGER dbo.trg_venta_validar_caja ON dbo.venta AFTER INSERT AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted WHERE estado_venta <> 'CONFIRMADA')
        THROW 51006, 'Una venta se registra en estado CONFIRMADA; la anulacion es posterior (RN-10, RF-21)', 1;

    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.caja c WITH (REPEATABLEREAD) ON c.id_caja = i.id_caja
                WHERE c.estado_caja <> 'ABIERTA')
        THROW 51004, 'No se puede vender: la caja no esta abierta (RN-08)', 1;

    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.caja c ON c.id_caja = i.id_caja
                WHERE i.fecha_venta < c.fecha_apertura)
        THROW 51004, 'La fecha de la venta es anterior a la apertura de la caja', 1;
END;
GO

-- T14: una caja nace ABIERTA, sus datos de apertura no cambian y al cerrar
--      guarda el efectivo esperado que calcula F01 (RF-23)
CREATE TRIGGER dbo.trg_caja_validar_cambio ON dbo.caja AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM inserted) RETURN;

    IF NOT EXISTS (SELECT 1 FROM deleted)
    BEGIN
        IF EXISTS (SELECT 1 FROM inserted WHERE estado_caja <> 'ABIERTA')
            THROW 51006, 'Una caja se registra en estado ABIERTA; el cierre es posterior (RF-23)', 1;
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM deleted WHERE estado_caja = 'CERRADA')
        THROW 51007, 'La caja ya esta cerrada y no se puede modificar', 1;

    IF EXISTS (SELECT 1 FROM inserted i JOIN deleted d ON d.id_caja = i.id_caja
                WHERE i.id_usuario_apertura <> d.id_usuario_apertura
                   OR i.fecha_apertura <> d.fecha_apertura
                   OR i.monto_inicial <> d.monto_inicial)
        THROW 51007, 'Los datos de apertura de la caja no se modifican', 1;

    IF EXISTS (SELECT 1 FROM inserted
                WHERE estado_caja = 'CERRADA' AND efectivo_esperado <> dbo.fn_efectivo_esperado(id_caja))
        THROW 51008, 'El efectivo esperado no coincide con el monto inicial mas las ventas en efectivo (RF-23)', 1;
END;
GO

-- T15: las lineas de una venta se guardan todas juntas y suman el total de
--      la cabecera (RF-19, RN-10)
CREATE TRIGGER dbo.trg_detalle_venta_validar_total ON dbo.detalle_venta AFTER INSERT AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.detalle_venta d
                WHERE d.id_venta IN (SELECT id_venta FROM inserted)
                  AND d.id_detalle_venta NOT IN (SELECT id_detalle_venta FROM inserted))
        THROW 51011, 'No se pueden agregar productos: la venta ya estaba registrada (RN-10)', 1;

    IF EXISTS (SELECT 1 FROM dbo.venta v
                 JOIN (SELECT id_venta, SUM(cantidad * precio_unitario) AS lineas
                         FROM inserted GROUP BY id_venta) s ON s.id_venta = v.id_venta
                WHERE v.total_venta <> s.lineas)
        THROW 51010, 'El total de la venta no coincide con la suma de sus lineas (RF-19)', 1;
END;
GO

-- T16: las lineas de un ingreso se guardan todas juntas. El total es el de
--      la factura, por eso no se compara con las lineas (A8, seccion 2.5)
CREATE TRIGGER dbo.trg_detalle_ingreso_validar ON dbo.detalle_ingreso AFTER INSERT AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.detalle_ingreso d
                WHERE d.id_ingreso IN (SELECT id_ingreso FROM inserted)
                  AND d.id_detalle_ingreso NOT IN (SELECT id_detalle_ingreso FROM inserted))
        THROW 51011, 'No se pueden agregar productos: el ingreso ya estaba registrado (RN-10)', 1;
END;
GO

-- T17: paquete y suelto (RN-04, RF-13). El paquete de un suelto no puede ser
--      suelto, y un producto que es paquete de otros no puede volverse
--      suelto: la cadena tiene un solo nivel. UPDATE() evita esta revision
--      cuando solo cambian el stock, el costo o el precio.
CREATE TRIGGER dbo.trg_producto_validar_paquete ON dbo.producto AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(id_producto_paquete) RETURN;
    IF NOT EXISTS (SELECT 1 FROM inserted WHERE id_producto_paquete IS NOT NULL) RETURN;

    IF EXISTS (SELECT 1 FROM inserted i
                 JOIN dbo.producto p WITH (REPEATABLEREAD) ON p.id_producto = i.id_producto_paquete
                WHERE p.id_producto_paquete IS NOT NULL)
        THROW 51012, 'El producto elegido como paquete es suelto; no puede ser paquete de otro (RN-04)', 1;

    IF EXISTS (SELECT 1 FROM inserted i
                 JOIN dbo.producto p ON p.id_producto_paquete = i.id_producto
                WHERE i.id_producto_paquete IS NOT NULL)
        THROW 51012, 'El producto ya es paquete de otros productos; no puede ser suelto (RN-04)', 1;
END;
GO

-- T18: el sistema no puede quedar sin un administrador activo (RTF-09, H02).
--      UPDLOCK sobre la fila del rol hace que dos desactivaciones
--      simultaneas se revisen una despues de otra.
CREATE TRIGGER dbo.trg_usuario_validar_ultimo_admin ON dbo.usuario AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT (UPDATE(activo) OR UPDATE(id_rol)) RETURN;

    DECLARE @id_rol_admin INT;
    SELECT @id_rol_admin = id_rol
      FROM dbo.rol WITH (UPDLOCK, REPEATABLEREAD)
     WHERE nombre_rol = 'ADMINISTRADOR';

    IF EXISTS (SELECT 1 FROM deleted WHERE id_rol = @id_rol_admin AND activo = 1)
       AND NOT EXISTS (SELECT 1 FROM dbo.usuario WHERE id_rol = @id_rol_admin AND activo = 1)
        THROW 51013, 'Es el ultimo administrador activo: no se puede desactivar ni cambiar de rol (RTF-09, H02)', 1;
END;
GO

-- T19: apertura de paquete (RF-13). Sale de un producto que es paquete y
--      entra a un producto suelto, en multiplos de sus unidades por paquete.
CREATE TRIGGER dbo.trg_movimiento_validar_apertura ON dbo.movimiento_inventario AFTER INSERT AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.producto p ON p.id_producto = i.id_producto
                WHERE i.tipo_movimiento = 'APERTURA_ENTRADA' AND p.id_producto_paquete IS NULL)
        THROW 51014, 'APERTURA_ENTRADA: el producto no es un producto suelto (RF-13)', 1;

    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.producto p ON p.id_producto = i.id_producto
                WHERE i.tipo_movimiento = 'APERTURA_ENTRADA' AND i.cantidad % p.unidades_por_paquete <> 0)
        THROW 51014, 'APERTURA_ENTRADA: la cantidad no es multiplo de las unidades por paquete (RF-13)', 1;

    IF EXISTS (SELECT 1 FROM inserted i
                WHERE i.tipo_movimiento = 'APERTURA_SALIDA'
                  AND NOT EXISTS (SELECT 1 FROM dbo.producto p WHERE p.id_producto_paquete = i.id_producto))
        THROW 51014, 'APERTURA_SALIDA: el producto no es paquete de ningun producto suelto (RF-13)', 1;
END;
GO

-- =====================================================================
-- 3. Procedimientos almacenados
--    Los llaman los DAO dentro de la transaccion que abre el servicio
--    (DA-04). Si no hay una transaccion abierta se rechazan, porque la
--    operacion quedaria guardada sin el cambio de stock. La fecha es
--    opcional: si no se envia, se usa la hora del servidor.
-- =====================================================================

-- PA1: registra una venta con todas sus lineas (RF-16 a RF-19)
CREATE PROCEDURE dbo.usp_venta_registrar
    @id_caja                   INT,
    @id_usuario                INT,
    @total_venta               DECIMAL(10,2),
    @forma_pago                VARCHAR(15),
    @monto_recibido            DECIMAL(10,2) = NULL,
    @referencia_transferencia  VARCHAR(30)   = NULL,
    @transferencia_confirmada  BIT           = 0,
    @lineas                    dbo.tipo_linea_venta READONLY,
    @fecha_venta               DATETIME2(3)  = NULL,
    @id_venta                  INT           = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF @@TRANCOUNT = 0
        THROW 51015, 'usp_venta_registrar se ejecuta dentro de la transaccion del servicio (DA-04)', 1;
    IF NOT EXISTS (SELECT 1 FROM @lineas)
        THROW 51009, 'La venta no tiene productos (R17: 1,n)', 1;

    -- La caja se bloquea antes de insertar: un cierre simultaneo espera
    DECLARE @estado_caja VARCHAR(10);
    SELECT @estado_caja = estado_caja FROM dbo.caja WITH (REPEATABLEREAD) WHERE id_caja = @id_caja;
    IF @estado_caja IS NULL OR @estado_caja <> 'ABIERTA'
        THROW 51004, 'No se puede vender: la caja no esta abierta (RN-08)', 1;

    INSERT INTO dbo.venta (id_caja, id_usuario_venta, fecha_venta, total_venta, forma_pago, monto_recibido,
                           referencia_transferencia, transferencia_confirmada)
    VALUES (@id_caja, @id_usuario, COALESCE(@fecha_venta, SYSDATETIME()), @total_venta, @forma_pago,
            @monto_recibido, @referencia_transferencia, @transferencia_confirmada);
    SET @id_venta = SCOPE_IDENTITY();

    INSERT INTO dbo.detalle_venta (id_venta, id_producto, cantidad, precio_unitario, costo_unitario)
    SELECT @id_venta, id_producto, cantidad, precio_unitario, costo_unitario FROM @lineas;
END;
GO

-- PA2: anula una venta de la caja abierta (RF-21). El stock lo repone el servicio
CREATE PROCEDURE dbo.usp_venta_anular
    @id_venta    INT,
    @id_usuario  INT,
    @motivo      NVARCHAR(200),
    @fecha       DATETIME2(3) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF @@TRANCOUNT = 0
        THROW 51015, 'usp_venta_anular se ejecuta dentro de la transaccion del servicio (DA-04)', 1;

    -- Primero la caja y luego la venta, en el mismo orden que el cierre.
    -- id_caja no cambia nunca (T11), por eso se puede leer antes del bloqueo.
    DECLARE @id_caja INT, @estado_caja VARCHAR(10);
    SELECT @id_caja = id_caja FROM dbo.venta WHERE id_venta = @id_venta;
    IF @id_caja IS NULL
        THROW 51002, 'La venta no existe', 1;
    SELECT @estado_caja = estado_caja FROM dbo.caja WITH (REPEATABLEREAD) WHERE id_caja = @id_caja;

    UPDATE dbo.venta
       SET estado_venta = 'ANULADA', id_usuario_anulacion = @id_usuario, motivo_anulacion = @motivo,
           fecha_anulacion = COALESCE(@fecha, SYSDATETIME())
     WHERE id_venta = @id_venta;
END;
GO

-- PA3: registra un ingreso con todas sus lineas (RF-10). El servicio bloquea
--      antes los productos, para leer el costo anterior correcto (A9, C8)
CREATE PROCEDURE dbo.usp_ingreso_registrar
    @id_proveedor    INT,
    @id_usuario      INT,
    @numero_factura  VARCHAR(20),
    @fecha_factura   DATE,
    @total_ingreso   DECIMAL(10,2),
    @lineas          dbo.tipo_linea_ingreso READONLY,
    @fecha_registro  DATETIME2(3) = NULL,
    @id_ingreso      INT          = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF @@TRANCOUNT = 0
        THROW 51015, 'usp_ingreso_registrar se ejecuta dentro de la transaccion del servicio (DA-04)', 1;
    IF NOT EXISTS (SELECT 1 FROM @lineas)
        THROW 51009, 'El ingreso no tiene productos (R06: 1,n)', 1;

    INSERT INTO dbo.ingreso (id_proveedor, id_usuario_registro, numero_factura, fecha_factura, fecha_registro,
                             total_ingreso)
    VALUES (@id_proveedor, @id_usuario, @numero_factura, @fecha_factura,
            COALESCE(@fecha_registro, SYSDATETIME()), @total_ingreso);
    SET @id_ingreso = SCOPE_IDENTITY();

    INSERT INTO dbo.detalle_ingreso (id_ingreso, id_producto, cantidad, costo_unitario, costo_anterior)
    SELECT @id_ingreso, id_producto, cantidad, costo_unitario, costo_anterior FROM @lineas;
END;
GO

-- PA4: anula un ingreso (RF-11). El stock y el costo los revierte el servicio
CREATE PROCEDURE dbo.usp_ingreso_anular
    @id_ingreso  INT,
    @motivo      NVARCHAR(200),
    @fecha       DATETIME2(3) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF @@TRANCOUNT = 0
        THROW 51015, 'usp_ingreso_anular se ejecuta dentro de la transaccion del servicio (DA-04)', 1;

    UPDATE dbo.ingreso
       SET estado_ingreso = 'ANULADO', motivo_anulacion = @motivo,
           fecha_anulacion = COALESCE(@fecha, SYSDATETIME())
     WHERE id_ingreso = @id_ingreso;
    IF @@ROWCOUNT = 0
        THROW 51002, 'El ingreso no existe', 1;
END;
GO

-- PA5: cierra la caja y devuelve el efectivo esperado (RF-23). XLOCK espera
--      las ventas y anulaciones en curso, y F01 ya las incluye
CREATE PROCEDURE dbo.usp_caja_cerrar
    @id_caja            INT,
    @id_usuario         INT,
    @efectivo_contado   DECIMAL(10,2),
    @fecha              DATETIME2(3)  = NULL,
    @efectivo_esperado  DECIMAL(10,2) = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF @@TRANCOUNT = 0
        THROW 51015, 'usp_caja_cerrar se ejecuta dentro de la transaccion del servicio (DA-04)', 1;

    DECLARE @estado_caja VARCHAR(10);
    SELECT @estado_caja = estado_caja FROM dbo.caja WITH (XLOCK, REPEATABLEREAD) WHERE id_caja = @id_caja;
    IF @estado_caja IS NULL
        THROW 51007, 'La caja no existe', 1;

    SET @efectivo_esperado = dbo.fn_efectivo_esperado(@id_caja);
    UPDATE dbo.caja
       SET estado_caja = 'CERRADA', id_usuario_cierre = @id_usuario, efectivo_contado = @efectivo_contado,
           efectivo_esperado = @efectivo_esperado, fecha_cierre = COALESCE(@fecha, SYSDATETIME())
     WHERE id_caja = @id_caja;
END;
GO

-- =====================================================================
-- 4. Vistas y funciones de consulta para el panel y los reportes
--    (las usa ReporteDAO; no modifican datos). Una funcion de tabla no
--    garantiza el orden: ReporteDAO agrega ORDER BY.
-- =====================================================================

-- V02: inventario valorizado (RF-27). Incluye los productos desactivados que
--      todavia tienen stock, porque la mercaderia sigue en el local. La alerta
--      de stock bajo es solo para los activos
CREATE VIEW dbo.vw_inventario AS
SELECT p.id_producto,
       p.codigo_barras,
       p.nombre_producto,
       c.nombre_categoria,
       p.stock,
       p.stock_minimo,
       p.costo,
       p.stock * p.costo AS valor_inventario,
       CAST(CASE WHEN p.activo = 1 AND p.stock <= p.stock_minimo THEN 1 ELSE 0 END AS BIT) AS stock_bajo
  FROM dbo.producto p
  JOIN dbo.categoria c ON c.id_categoria = p.id_categoria
 WHERE p.activo = 1 OR p.stock > 0;
GO

-- V01: productos activos con stock igual o menor al minimo (RF-14)
CREATE VIEW dbo.vw_productos_stock_bajo AS
SELECT id_producto, codigo_barras, nombre_producto, nombre_categoria, stock, stock_minimo
  FROM dbo.vw_inventario
 WHERE stock_bajo = 1;
GO

-- F11: panel del dia (RF-24). v2.0 agrega productos_vendidos, que RF-24 pide
CREATE FUNCTION dbo.fn_panel_del_dia (@fecha DATE)
RETURNS TABLE
AS RETURN
    WITH v AS (
        SELECT id_venta, total_venta, forma_pago
          FROM dbo.venta
         WHERE estado_venta = 'CONFIRMADA'
           AND fecha_venta >= @fecha
           AND fecha_venta <  DATEADD(DAY, 1, @fecha)),
    d AS (
        SELECT SUM(l.cantidad) AS unidades,
               SUM(l.cantidad * (l.precio_unitario - l.costo_unitario)) AS ganancia
          FROM dbo.detalle_venta l JOIN v ON v.id_venta = l.id_venta)
    SELECT (SELECT COUNT(*) FROM v) AS numero_ventas,
           (SELECT COALESCE(SUM(total_venta), 0) FROM v) AS total_vendido,
           (SELECT COALESCE(SUM(total_venta), 0) FROM v WHERE forma_pago = 'EFECTIVO') AS total_efectivo,
           (SELECT COALESCE(SUM(total_venta), 0) FROM v WHERE forma_pago = 'TRANSFERENCIA') AS total_transferencia,
           (SELECT COALESCE(ganancia, 0) FROM d) AS ganancia,
           (SELECT COALESCE(unidades, 0) FROM d) AS productos_vendidos,
           (SELECT COUNT(*) FROM dbo.vw_productos_stock_bajo) AS productos_stock_bajo,
           (SELECT COUNT(*) FROM dbo.producto_solicitado
             WHERE estado_solicitud = 'PENDIENTE') AS solicitudes_pendientes;
GO

-- F12: ventas por dia de un periodo (RF-25)
CREATE FUNCTION dbo.fn_reporte_ventas (@desde DATE, @hasta DATE)
RETURNS TABLE
AS RETURN
    SELECT CAST(v.fecha_venta AS DATE) AS fecha,
           COUNT(*) AS numero_ventas,
           SUM(CASE WHEN v.forma_pago = 'EFECTIVO' THEN v.total_venta ELSE 0 END) AS total_efectivo,
           SUM(CASE WHEN v.forma_pago = 'TRANSFERENCIA' THEN v.total_venta ELSE 0 END) AS total_transferencia,
           SUM(v.total_venta) AS total_vendido,
           SUM(g.ganancia) AS ganancia
      FROM dbo.venta v
      JOIN (SELECT id_venta, SUM(cantidad * (precio_unitario - costo_unitario)) AS ganancia
              FROM dbo.detalle_venta GROUP BY id_venta) g ON g.id_venta = v.id_venta
     WHERE v.estado_venta = 'CONFIRMADA'
       AND v.fecha_venta >= @desde
       AND v.fecha_venta <  DATEADD(DAY, 1, @hasta)
     GROUP BY CAST(v.fecha_venta AS DATE);
GO

-- F13: productos mas vendidos de un periodo (RF-26)
CREATE FUNCTION dbo.fn_productos_mas_vendidos (@desde DATE, @hasta DATE, @limite INT)
RETURNS TABLE
AS RETURN
    SELECT TOP (@limite)
           p.id_producto,
           p.codigo_barras,
           p.nombre_producto,
           SUM(d.cantidad) AS unidades_vendidas,
           SUM(d.cantidad * d.precio_unitario) AS total_vendido,
           SUM(d.cantidad * (d.precio_unitario - d.costo_unitario)) AS ganancia
      FROM dbo.detalle_venta d
      JOIN dbo.venta v    ON v.id_venta = d.id_venta
      JOIN dbo.producto p ON p.id_producto = d.id_producto
     WHERE v.estado_venta = 'CONFIRMADA'
       AND v.fecha_venta >= @desde
       AND v.fecha_venta <  DATEADD(DAY, 1, @hasta)
     GROUP BY p.id_producto, p.codigo_barras, p.nombre_producto
     ORDER BY unidades_vendidas DESC, total_vendido DESC, p.id_producto;
GO

-- F14: bajas de inventario de un periodo (RF-12, RF-27)
CREATE FUNCTION dbo.fn_reporte_bajas (@desde DATE, @hasta DATE)
RETURNS TABLE
AS RETURN
    SELECT m.fecha_movimiento,
           p.codigo_barras,
           p.nombre_producto,
           -m.cantidad AS cantidad,
           m.motivo,
           u.nombre_usuario AS usuario
      FROM dbo.movimiento_inventario m
      JOIN dbo.producto p ON p.id_producto = m.id_producto
      JOIN dbo.usuario u  ON u.id_usuario = m.id_usuario
     WHERE m.tipo_movimiento = 'BAJA'
       AND m.fecha_movimiento >= @desde
       AND m.fecha_movimiento <  DATEADD(DAY, 1, @hasta);
GO
