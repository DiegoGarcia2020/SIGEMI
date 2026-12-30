-- =====================================================================
-- SIGEMI - Sistema de Gestion de Ventas e Inventario para Minimarket
-- Artefacto 9: Modelo fisico - Script DDL para SQL Server 2022 (version 2.0)
-- Origen: Modelo logico A8 v1.2 (12 tablas, 18 relaciones, 7 claves alternas)
-- v2.0: pasa de PostgreSQL 18 a SQL Server 2022 (A5 v3.0). Las tablas,
-- columnas, claves y reglas son las mismas de la version 1.6.
-- Ejecutar en la base SIGEMI_DB, antes de 02_SIGEMI_Programacion.sql:
--   sqlcmd -S .\SQLEXPRESS -d SIGEMI_DB -E -C -b -I -f 65001 -i 01_SIGEMI_DDL.sql
--
-- Tipos: los textos que escriben las personas son NVARCHAR; los codigos y
-- los valores fijos son VARCHAR. Los estados y tipos usan la intercalacion
-- Latin1_General_BIN2 para que 'abierta' no se acepte como 'ABIERTA'. El
-- resto usa la de la base (Modern_Spanish_CI_AI): no distingue mayusculas
-- ni tildes, y la n con virgulilla sigue siendo otra letra.
-- =====================================================================
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;
SET NOCOUNT ON;
GO
BEGIN TRANSACTION;

-- ---------------------------------------------------------------------
-- Bloque: Usuarios y roles (D1)
-- ---------------------------------------------------------------------
CREATE TABLE dbo.rol (
    id_rol      INT IDENTITY(1,1) NOT NULL,
    nombre_rol  VARCHAR(20) COLLATE Latin1_General_BIN2 NOT NULL,
    CONSTRAINT pk_rol PRIMARY KEY (id_rol),
    CONSTRAINT ak_nombre_rol UNIQUE (nombre_rol),
    CONSTRAINT ck_rol_nombre CHECK (nombre_rol IN ('ADMINISTRADOR', 'CAJERO'))
);

CREATE TABLE dbo.usuario (
    id_usuario       INT IDENTITY(1,1) NOT NULL,
    id_rol           INT           NOT NULL,
    nombre_usuario   VARCHAR(30)   NOT NULL,
    nombre_completo  NVARCHAR(100) NOT NULL,
    contrasena_hash  VARCHAR(60)   NOT NULL,
    activo           BIT           NOT NULL CONSTRAINT df_usuario_activo DEFAULT 1,
    fecha_creacion   DATETIME2(3)  NOT NULL CONSTRAINT df_usuario_fecha_creacion DEFAULT SYSDATETIME(),
    ultimo_acceso    DATETIME2(3)  NULL,
    CONSTRAINT pk_usuario PRIMARY KEY (id_usuario),
    CONSTRAINT ak_nombre_usuario UNIQUE (nombre_usuario),
    CONSTRAINT fk_usuario_rol FOREIGN KEY (id_rol) REFERENCES dbo.rol (id_rol)
);

-- ---------------------------------------------------------------------
-- Bloque: Productos e inventario (D2, D3, D4, D5, D8)
-- ---------------------------------------------------------------------
CREATE TABLE dbo.categoria (
    id_categoria      INT IDENTITY(1,1) NOT NULL,
    nombre_categoria  NVARCHAR(50) NOT NULL,
    activo            BIT          NOT NULL CONSTRAINT df_categoria_activo DEFAULT 1,
    CONSTRAINT pk_categoria PRIMARY KEY (id_categoria),
    CONSTRAINT ak_nombre_categoria UNIQUE (nombre_categoria)
);

CREATE TABLE dbo.producto (
    id_producto           INT IDENTITY(1,1) NOT NULL,
    id_categoria          INT           NOT NULL,
    id_producto_paquete   INT           NULL,
    codigo_barras         VARCHAR(30)   NOT NULL,
    nombre_producto       NVARCHAR(100) NOT NULL,
    costo                 DECIMAL(10,2) NOT NULL,
    precio_venta          DECIMAL(10,2) NOT NULL,
    stock                 INT           NOT NULL CONSTRAINT df_producto_stock DEFAULT 0,
    stock_minimo          INT           NOT NULL CONSTRAINT df_producto_stock_minimo DEFAULT 5,
    unidades_por_paquete  INT           NULL,
    activo                BIT           NOT NULL CONSTRAINT df_producto_activo DEFAULT 1,
    CONSTRAINT pk_producto PRIMARY KEY (id_producto),
    CONSTRAINT ak_codigo_barras UNIQUE (codigo_barras),
    CONSTRAINT fk_producto_categoria FOREIGN KEY (id_categoria) REFERENCES dbo.categoria (id_categoria),
    CONSTRAINT fk_producto_paquete FOREIGN KEY (id_producto_paquete) REFERENCES dbo.producto (id_producto),
    CONSTRAINT ck_producto_costo CHECK (costo >= 0),
    CONSTRAINT ck_producto_precio CHECK (precio_venta > 0),
    CONSTRAINT ck_producto_stock CHECK (stock >= 0),
    CONSTRAINT ck_producto_stock_minimo CHECK (stock_minimo >= 0),
    CONSTRAINT ck_producto_no_es_su_paquete CHECK (id_producto_paquete <> id_producto),
    CONSTRAINT ck_producto_unidades CHECK (
        (id_producto_paquete IS NULL AND unidades_por_paquete IS NULL)
        OR (id_producto_paquete IS NOT NULL AND unidades_por_paquete IS NOT NULL
            AND unidades_por_paquete > 1))
);

CREATE TABLE dbo.proveedor (
    id_proveedor      INT IDENTITY(1,1) NOT NULL,
    nombre_proveedor  NVARCHAR(100) NOT NULL,
    telefono          VARCHAR(15)   NULL,
    ruc               VARCHAR(13)   NULL,
    activo            BIT           NOT NULL CONSTRAINT df_proveedor_activo DEFAULT 1,
    CONSTRAINT pk_proveedor PRIMARY KEY (id_proveedor),
    CONSTRAINT ck_proveedor_telefono CHECK (
        telefono COLLATE Latin1_General_BIN2 NOT LIKE '%[^0-9]%' AND LEN(telefono) BETWEEN 7 AND 15),
    CONSTRAINT ck_proveedor_ruc CHECK (
        ruc COLLATE Latin1_General_BIN2 NOT LIKE '%[^0-9]%' AND LEN(ruc) = 13)
);

-- Un motivo obligatorio debe tener algun caracter que no sea espacio (32),
-- tabulacion (9) ni salto de linea (10 a 13).
CREATE TABLE dbo.ingreso (
    id_ingreso           INT IDENTITY(1,1) NOT NULL,
    id_proveedor         INT           NOT NULL,
    id_usuario_registro  INT           NOT NULL,
    numero_factura       VARCHAR(20)   NOT NULL,
    fecha_factura        DATE          NOT NULL,
    fecha_registro       DATETIME2(3)  NOT NULL CONSTRAINT df_ingreso_fecha_registro DEFAULT SYSDATETIME(),
    total_ingreso        DECIMAL(10,2) NOT NULL,
    estado_ingreso       VARCHAR(10) COLLATE Latin1_General_BIN2 NOT NULL
        CONSTRAINT df_ingreso_estado DEFAULT 'REGISTRADO',
    motivo_anulacion     NVARCHAR(200) NULL,
    fecha_anulacion      DATETIME2(3)  NULL,
    CONSTRAINT pk_ingreso PRIMARY KEY (id_ingreso),
    CONSTRAINT ak_factura_proveedor UNIQUE (id_proveedor, numero_factura),
    CONSTRAINT fk_ingreso_proveedor FOREIGN KEY (id_proveedor) REFERENCES dbo.proveedor (id_proveedor),
    CONSTRAINT fk_ingreso_usuario_registro FOREIGN KEY (id_usuario_registro) REFERENCES dbo.usuario (id_usuario),
    CONSTRAINT ck_ingreso_total CHECK (total_ingreso >= 0),
    CONSTRAINT ck_ingreso_estado CHECK (estado_ingreso IN ('REGISTRADO', 'ANULADO')),
    CONSTRAINT ck_ingreso_anulacion CHECK (
        (estado_ingreso = 'REGISTRADO' AND motivo_anulacion IS NULL AND fecha_anulacion IS NULL)
        OR (estado_ingreso = 'ANULADO' AND motivo_anulacion IS NOT NULL
            AND motivo_anulacion LIKE N'%[^ ' + NCHAR(9) + NCHAR(10) + NCHAR(11) + NCHAR(12) + NCHAR(13) + N']%'
            AND fecha_anulacion IS NOT NULL)),
    CONSTRAINT ck_ingreso_fecha_factura CHECK (fecha_factura <= CAST(fecha_registro AS DATE)),
    CONSTRAINT ck_ingreso_fecha_anulacion CHECK (fecha_anulacion >= fecha_registro)
);

CREATE TABLE dbo.detalle_ingreso (
    id_detalle_ingreso  INT IDENTITY(1,1) NOT NULL,
    id_ingreso          INT           NOT NULL,
    id_producto         INT           NOT NULL,
    cantidad            INT           NOT NULL,
    costo_unitario      DECIMAL(10,2) NOT NULL,
    costo_anterior      DECIMAL(10,2) NOT NULL,
    CONSTRAINT pk_detalle_ingreso PRIMARY KEY (id_detalle_ingreso),
    CONSTRAINT ak_detalle_ingreso_producto UNIQUE (id_ingreso, id_producto),
    CONSTRAINT fk_detalle_ingreso_ingreso FOREIGN KEY (id_ingreso) REFERENCES dbo.ingreso (id_ingreso),
    CONSTRAINT fk_detalle_ingreso_producto FOREIGN KEY (id_producto) REFERENCES dbo.producto (id_producto),
    CONSTRAINT ck_detalle_ingreso_cantidad CHECK (cantidad > 0),
    CONSTRAINT ck_detalle_ingreso_costo CHECK (costo_unitario >= 0),
    CONSTRAINT ck_detalle_ingreso_costo_anterior CHECK (costo_anterior >= 0)
);

CREATE TABLE dbo.movimiento_inventario (
    id_movimiento     INT IDENTITY(1,1) NOT NULL,
    id_producto       INT           NOT NULL,
    id_usuario        INT           NOT NULL,
    tipo_movimiento   VARCHAR(20) COLLATE Latin1_General_BIN2 NOT NULL,
    cantidad          INT           NOT NULL,
    stock_resultante  INT           NOT NULL,
    motivo            NVARCHAR(200) NULL,
    fecha_movimiento  DATETIME2(3)  NOT NULL CONSTRAINT df_movimiento_fecha DEFAULT SYSDATETIME(),
    CONSTRAINT pk_movimiento_inventario PRIMARY KEY (id_movimiento),
    CONSTRAINT fk_movimiento_producto FOREIGN KEY (id_producto) REFERENCES dbo.producto (id_producto),
    CONSTRAINT fk_movimiento_usuario FOREIGN KEY (id_usuario) REFERENCES dbo.usuario (id_usuario),
    CONSTRAINT ck_movimiento_tipo CHECK (tipo_movimiento IN
        ('INVENTARIO_INICIAL', 'CONTEO_FISICO', 'BAJA', 'APERTURA_SALIDA', 'APERTURA_ENTRADA')),
    CONSTRAINT ck_movimiento_cantidad CHECK (
        (tipo_movimiento IN ('BAJA', 'APERTURA_SALIDA') AND cantidad < 0)
        OR (tipo_movimiento IN ('INVENTARIO_INICIAL', 'APERTURA_ENTRADA') AND cantidad > 0)
        OR (tipo_movimiento = 'CONTEO_FISICO' AND cantidad <> 0)),
    CONSTRAINT ck_movimiento_stock CHECK (stock_resultante >= 0),
    CONSTRAINT ck_movimiento_motivo CHECK (tipo_movimiento <> 'BAJA' OR (motivo IS NOT NULL
        AND motivo LIKE N'%[^ ' + NCHAR(9) + NCHAR(10) + NCHAR(11) + NCHAR(12) + NCHAR(13) + N']%'))
);

CREATE TABLE dbo.producto_solicitado (
    id_solicitud             INT IDENTITY(1,1) NOT NULL,
    id_producto              INT           NULL,
    id_usuario               INT           NOT NULL,
    descripcion_producto     NVARCHAR(100) NOT NULL,
    numero_solicitudes       INT           NOT NULL CONSTRAINT df_solicitud_numero DEFAULT 1,
    estado_solicitud         VARCHAR(10) COLLATE Latin1_General_BIN2 NOT NULL
        CONSTRAINT df_solicitud_estado DEFAULT 'PENDIENTE',
    fecha_primera_solicitud  DATETIME2(3)  NOT NULL CONSTRAINT df_solicitud_primera DEFAULT SYSDATETIME(),
    fecha_ultima_solicitud   DATETIME2(3)  NOT NULL CONSTRAINT df_solicitud_ultima DEFAULT SYSDATETIME(),
    CONSTRAINT pk_producto_solicitado PRIMARY KEY (id_solicitud),
    CONSTRAINT fk_solicitud_producto FOREIGN KEY (id_producto) REFERENCES dbo.producto (id_producto),
    CONSTRAINT fk_solicitud_usuario FOREIGN KEY (id_usuario) REFERENCES dbo.usuario (id_usuario),
    CONSTRAINT ck_solicitud_numero CHECK (numero_solicitudes >= 1),
    CONSTRAINT ck_solicitud_estado CHECK (estado_solicitud IN ('PENDIENTE', 'ATENDIDA')),
    CONSTRAINT ck_solicitud_fechas CHECK (fecha_ultima_solicitud >= fecha_primera_solicitud)
);

-- ---------------------------------------------------------------------
-- Bloque: Ventas y caja (D6, D7)
-- ---------------------------------------------------------------------
CREATE TABLE dbo.caja (
    id_caja              INT IDENTITY(1,1) NOT NULL,
    id_usuario_apertura  INT           NOT NULL,
    id_usuario_cierre    INT           NULL,
    fecha_apertura       DATETIME2(3)  NOT NULL CONSTRAINT df_caja_fecha_apertura DEFAULT SYSDATETIME(),
    monto_inicial        DECIMAL(10,2) NOT NULL,
    estado_caja          VARCHAR(10) COLLATE Latin1_General_BIN2 NOT NULL
        CONSTRAINT df_caja_estado DEFAULT 'ABIERTA',
    fecha_cierre         DATETIME2(3)  NULL,
    efectivo_esperado    DECIMAL(10,2) NULL,
    efectivo_contado     DECIMAL(10,2) NULL,
    CONSTRAINT pk_caja PRIMARY KEY (id_caja),
    CONSTRAINT fk_caja_usuario_apertura FOREIGN KEY (id_usuario_apertura) REFERENCES dbo.usuario (id_usuario),
    CONSTRAINT fk_caja_usuario_cierre FOREIGN KEY (id_usuario_cierre) REFERENCES dbo.usuario (id_usuario),
    CONSTRAINT ck_caja_monto_inicial CHECK (monto_inicial >= 0),
    CONSTRAINT ck_caja_estado CHECK (estado_caja IN ('ABIERTA', 'CERRADA')),
    CONSTRAINT ck_caja_cierre CHECK (
        (estado_caja = 'ABIERTA' AND id_usuario_cierre IS NULL AND fecha_cierre IS NULL
            AND efectivo_esperado IS NULL AND efectivo_contado IS NULL)
        OR (estado_caja = 'CERRADA' AND id_usuario_cierre IS NOT NULL AND fecha_cierre IS NOT NULL
            AND efectivo_esperado IS NOT NULL AND efectivo_contado IS NOT NULL)),
    CONSTRAINT ck_caja_efectivo_contado CHECK (efectivo_contado >= 0),
    CONSTRAINT ck_caja_fechas CHECK (fecha_cierre >= fecha_apertura)
);

-- RN-08: solo puede haber una caja ABIERTA (indice unico filtrado)
CREATE UNIQUE INDEX ux_caja_una_abierta ON dbo.caja (estado_caja) WHERE estado_caja = 'ABIERTA';

CREATE TABLE dbo.venta (
    id_venta                  INT IDENTITY(1,1) NOT NULL,
    id_caja                   INT           NOT NULL,
    id_usuario_venta          INT           NOT NULL,
    id_usuario_anulacion      INT           NULL,
    fecha_venta               DATETIME2(3)  NOT NULL CONSTRAINT df_venta_fecha DEFAULT SYSDATETIME(),
    total_venta               DECIMAL(10,2) NOT NULL,
    forma_pago                VARCHAR(15) COLLATE Latin1_General_BIN2 NOT NULL,
    monto_recibido            DECIMAL(10,2) NULL,
    referencia_transferencia  VARCHAR(30)   NULL,
    transferencia_confirmada  BIT           NOT NULL CONSTRAINT df_venta_transferencia DEFAULT 0,
    estado_venta              VARCHAR(10) COLLATE Latin1_General_BIN2 NOT NULL
        CONSTRAINT df_venta_estado DEFAULT 'CONFIRMADA',
    motivo_anulacion          NVARCHAR(200) NULL,
    fecha_anulacion           DATETIME2(3)  NULL,
    CONSTRAINT pk_venta PRIMARY KEY (id_venta),
    CONSTRAINT fk_venta_caja FOREIGN KEY (id_caja) REFERENCES dbo.caja (id_caja),
    CONSTRAINT fk_venta_usuario_venta FOREIGN KEY (id_usuario_venta) REFERENCES dbo.usuario (id_usuario),
    CONSTRAINT fk_venta_usuario_anulacion FOREIGN KEY (id_usuario_anulacion) REFERENCES dbo.usuario (id_usuario),
    CONSTRAINT ck_venta_total CHECK (total_venta > 0),
    CONSTRAINT ck_venta_forma_pago CHECK (forma_pago IN ('EFECTIVO', 'TRANSFERENCIA')),
    CONSTRAINT ck_venta_efectivo CHECK (
        forma_pago <> 'EFECTIVO' OR (monto_recibido IS NOT NULL AND monto_recibido >= total_venta
            AND transferencia_confirmada = 0 AND referencia_transferencia IS NULL)),
    CONSTRAINT ck_venta_transferencia CHECK (
        forma_pago <> 'TRANSFERENCIA' OR (transferencia_confirmada = 1 AND monto_recibido IS NULL)),
    CONSTRAINT ck_venta_referencia CHECK (
        referencia_transferencia LIKE '%[^ ' + CHAR(9) + CHAR(10) + CHAR(11) + CHAR(12) + CHAR(13) + ']%'),
    CONSTRAINT ck_venta_estado CHECK (estado_venta IN ('CONFIRMADA', 'ANULADA')),
    CONSTRAINT ck_venta_anulacion CHECK (
        (estado_venta = 'CONFIRMADA' AND id_usuario_anulacion IS NULL
            AND motivo_anulacion IS NULL AND fecha_anulacion IS NULL)
        OR (estado_venta = 'ANULADA' AND id_usuario_anulacion IS NOT NULL AND motivo_anulacion IS NOT NULL
            AND motivo_anulacion LIKE N'%[^ ' + NCHAR(9) + NCHAR(10) + NCHAR(11) + NCHAR(12) + NCHAR(13) + N']%'
            AND fecha_anulacion IS NOT NULL)),
    CONSTRAINT ck_venta_fecha_anulacion CHECK (fecha_anulacion >= fecha_venta)
);

CREATE TABLE dbo.detalle_venta (
    id_detalle_venta  INT IDENTITY(1,1) NOT NULL,
    id_venta          INT           NOT NULL,
    id_producto       INT           NOT NULL,
    cantidad          INT           NOT NULL,
    precio_unitario   DECIMAL(10,2) NOT NULL,
    costo_unitario    DECIMAL(10,2) NOT NULL,
    CONSTRAINT pk_detalle_venta PRIMARY KEY (id_detalle_venta),
    CONSTRAINT ak_detalle_venta_producto UNIQUE (id_venta, id_producto),
    CONSTRAINT fk_detalle_venta_venta FOREIGN KEY (id_venta) REFERENCES dbo.venta (id_venta),
    CONSTRAINT fk_detalle_venta_producto FOREIGN KEY (id_producto) REFERENCES dbo.producto (id_producto),
    CONSTRAINT ck_detalle_venta_cantidad CHECK (cantidad > 0),
    CONSTRAINT ck_detalle_venta_precio CHECK (precio_unitario > 0),
    CONSTRAINT ck_detalle_venta_costo CHECK (costo_unitario >= 0)
);

-- ---------------------------------------------------------------------
-- Indices de rendimiento (RNF-01, RNF-02)
-- SQL Server crea indices para las claves primarias y alternas, pero no
-- para las foraneas. Solo se indexan las tablas que crecen con el uso
-- diario. En los catalogos (unos 500 productos) recorrer la tabla es tan
-- rapido como usar un indice, y cada indice agrega trabajo al escribir.
-- La busqueda por cualquier parte del nombre (RF-07) usa LIKE '%texto%',
-- que no aprovecha un indice.
-- ---------------------------------------------------------------------
CREATE INDEX ix_ingreso_fecha            ON dbo.ingreso (fecha_registro);
CREATE INDEX ix_detalle_ingreso_producto ON dbo.detalle_ingreso (id_producto);
CREATE INDEX ix_movimiento_fecha         ON dbo.movimiento_inventario (fecha_movimiento);
CREATE INDEX ix_venta_caja               ON dbo.venta (id_caja);
CREATE INDEX ix_venta_fecha              ON dbo.venta (fecha_venta);
CREATE INDEX ix_detalle_venta_producto   ON dbo.detalle_venta (id_producto);

-- ---------------------------------------------------------------------
-- Descripciones (diccionario de datos dentro de la base; se ven en SSMS)
-- ---------------------------------------------------------------------
DECLARE @tabla SYSNAME, @texto NVARCHAR(200);
DECLARE descripciones CURSOR LOCAL FAST_FORWARD FOR
    SELECT tabla, texto FROM (VALUES
        (N'rol', N'D1 Usuarios: perfil de acceso ADMINISTRADOR o CAJERO (RN-07).'),
        (N'usuario', N'D1 Usuarios: persona que inicia sesión; se desactiva, no se elimina (RN-11).'),
        (N'categoria', N'D2 Productos: agrupación de productos.'),
        (N'producto', N'D2 Productos: artículo a la venta; stock en unidades, nunca negativo (RN-03).'),
        (N'proveedor', N'D3 Proveedores: quien entrega la mercadería.'),
        (N'ingreso', N'D4 Ingresos de mercadería: factura de compra; solo se anula (RN-10).'),
        (N'detalle_ingreso', N'D4 Ingresos de mercadería: productos de un ingreso.'),
        (N'movimiento_inventario', N'D5 Movimientos de inventario: ajustes, bajas y apertura de paquetes.'),
        (N'producto_solicitado', N'D8 Productos solicitados: lo que pidió un cliente y no había.'),
        (N'caja', N'D7 Caja: apertura y cierre de caja; una sola ABIERTA (RN-08).'),
        (N'venta', N'D6 Ventas: venta confirmada en caja; solo se anula (RN-10).'),
        (N'detalle_venta', N'D6 Ventas: productos de una venta con precio y costo del momento (RN-05).')
    ) AS d (tabla, texto);
OPEN descripciones;
FETCH NEXT FROM descripciones INTO @tabla, @texto;
WHILE @@FETCH_STATUS = 0
BEGIN
    EXEC sys.sp_addextendedproperty N'MS_Description', @texto, N'SCHEMA', N'dbo', N'TABLE', @tabla;
    FETCH NEXT FROM descripciones INTO @tabla, @texto;
END;

-- ---------------------------------------------------------------------
-- Datos iniciales
-- ---------------------------------------------------------------------
INSERT INTO dbo.rol (nombre_rol) VALUES ('ADMINISTRADOR'), ('CAJERO');

COMMIT;
GO
