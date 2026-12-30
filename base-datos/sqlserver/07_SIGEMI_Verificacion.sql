-- =====================================================================
-- SIGEMI - Artefacto 12: verificacion de la base instalada (v2.0)
-- Solo lee. Se puede ejecutar cuando se quiera, como sigemi_admin.
-- Si algo no coincide, lanza un error con FALLA y sqlcmd termina con error.
-- =====================================================================
SET NOCOUNT ON;
DECLARE @r TABLE (n INT IDENTITY(1,1) PRIMARY KEY, que NVARCHAR(100), hay BIGINT, esperado BIGINT);
INSERT INTO @r (que, hay, esperado)
SELECT N'V01 tablas', COUNT(*), 12 FROM sys.tables WHERE is_ms_shipped = 0;
INSERT INTO @r (que, hay, esperado) SELECT N'V02 vistas', COUNT(*), 2 FROM sys.views WHERE is_ms_shipped = 0;
INSERT INTO @r (que, hay, esperado)
SELECT N'V03 funciones', COUNT(*), 6 FROM sys.objects WHERE type IN ('FN', 'IF', 'TF') AND is_ms_shipped = 0;
INSERT INTO @r (que, hay, esperado)
SELECT N'V04 disparadores activos', COUNT(*), 19 FROM sys.triggers WHERE parent_class = 1 AND is_disabled = 0;
INSERT INTO @r (que, hay, esperado)
SELECT N'V05 claves primarias', COUNT(*), 12 FROM sys.key_constraints k JOIN sys.tables t ON t.object_id = k.parent_object_id
 WHERE k.type = 'PK';
INSERT INTO @r (que, hay, esperado)
SELECT N'V06 claves foraneas activas', COUNT(*), 18 FROM sys.foreign_keys WHERE is_disabled = 0 AND is_not_trusted = 0;
INSERT INTO @r (que, hay, esperado)
SELECT N'V07 claves alternas', COUNT(*), 7 FROM sys.key_constraints k JOIN sys.tables t ON t.object_id = k.parent_object_id
 WHERE k.type = 'UQ';
INSERT INTO @r (que, hay, esperado)
SELECT N'V08 restricciones CHECK activas', COUNT(*), 40 FROM sys.check_constraints WHERE is_disabled = 0 AND is_not_trusted = 0;
INSERT INTO @r (que, hay, esperado)
SELECT N'V09 indices', COUNT(*), 26 FROM sys.indexes i JOIN sys.tables t ON t.object_id = i.object_id WHERE i.index_id > 0;
INSERT INTO @r (que, hay, esperado) SELECT N'V10 roles de acceso', COUNT(*), 2 FROM dbo.rol;
INSERT INTO @r (que, hay, esperado)
SELECT N'V11 categorias del local', COUNT(*), 6 FROM dbo.categoria WHERE nombre_categoria IN (N'Bebidas', N'Snacks',
    N'Golosinas y confitería', N'Artículos desechables', N'Papelería y útiles escolares', N'Higiene personal');
INSERT INTO @r (que, hay, esperado)
SELECT N'V12 configuracion: nivel 160, espanol, bloqueos y sin cierre automatico', COUNT(*), 1 FROM sys.databases
 WHERE database_id = DB_ID() AND compatibility_level = 160 AND collation_name = 'Modern_Spanish_CI_AI'
   AND is_read_committed_snapshot_on = 0 AND snapshot_isolation_state = 0 AND is_auto_close_on = 0
   AND page_verify_option_desc = 'CHECKSUM';
INSERT INTO @r (que, hay, esperado)
SELECT N'V13 sigemi_admin es el duenio de la base', COUNT(*), 1 FROM sys.databases
 WHERE database_id = DB_ID() AND SUSER_SNAME(owner_sid) = 'sigemi_admin';
INSERT INTO @r (que, hay, esperado) SELECT N'V14 procedimientos almacenados', COUNT(*), 5 FROM sys.procedures WHERE is_ms_shipped = 0;
INSERT INTO @r (que, hay, esperado) SELECT N'V15 tipos de tabla', COUNT(*), 2 FROM sys.table_types;
INSERT INTO @r (que, hay, esperado)
SELECT N'V16 usuarios de la base, sin contar los del sistema', COUNT(*), 1 FROM sys.database_principals
 WHERE type IN ('S', 'U', 'G') AND principal_id > 4;
INSERT INTO @r (que, hay, esperado)
SELECT N'V17 invitados que pueden conectarse', COUNT(*), 0 FROM sys.database_permissions
 WHERE grantee_principal_id = USER_ID('guest') AND permission_name = 'CONNECT' AND state IN ('G', 'W');
INSERT INTO @r (que, hay, esperado)
SELECT N'V18 usuario sigemi_app unido a su cuenta', COUNT(*), 1 FROM sys.database_principals
 WHERE name = 'sigemi_app' AND sid = SUSER_SID('sigemi_app');

-- Permisos efectivos de la aplicacion
DECLARE @permisos TABLE (tabla SYSNAME, leer INT, borrar INT, modificar INT);
EXECUTE AS USER = 'sigemi_app';
INSERT INTO @permisos
SELECT name, HAS_PERMS_BY_NAME('dbo.' + name, 'OBJECT', 'SELECT'), HAS_PERMS_BY_NAME('dbo.' + name, 'OBJECT', 'DELETE'),
       HAS_PERMS_BY_NAME('dbo.' + name, 'OBJECT', 'UPDATE')
  FROM sys.tables WHERE is_ms_shipped = 0;
REVERT;
INSERT INTO @r (que, hay, esperado) SELECT N'V19 tablas que sigemi_app puede leer', SUM(leer), 12 FROM @permisos;
INSERT INTO @r (que, hay, esperado) SELECT N'V20 tablas donde sigemi_app puede borrar', SUM(borrar), 0 FROM @permisos;
INSERT INTO @r (que, hay, esperado) SELECT N'V21 tablas que sigemi_app puede modificar directamente', SUM(modificar), 5 FROM @permisos;

-- El stock debe salir de los movimientos, los ingresos y las ventas
INSERT INTO @r (que, hay, esperado)
SELECT N'V22 productos cuyo stock no cuadra con sus operaciones', COUNT(*), 0
  FROM dbo.producto p
 WHERE p.stock <>
       COALESCE((SELECT SUM(m.cantidad) FROM dbo.movimiento_inventario m WHERE m.id_producto = p.id_producto), 0)
     + COALESCE((SELECT SUM(d.cantidad) FROM dbo.detalle_ingreso d JOIN dbo.ingreso i ON i.id_ingreso = d.id_ingreso
                  WHERE d.id_producto = p.id_producto AND i.estado_ingreso = 'REGISTRADO'), 0)
     - COALESCE((SELECT SUM(d.cantidad) FROM dbo.detalle_venta d JOIN dbo.venta v ON v.id_venta = d.id_venta
                  WHERE d.id_producto = p.id_producto AND v.estado_venta = 'CONFIRMADA'), 0);

SELECT CONCAT(CASE WHEN hay = esperado THEN 'OK     ' ELSE 'FALLA  ' END, que, ': ', hay,
              CASE WHEN hay = esperado THEN '' ELSE CONCAT(' y se esperaban ', esperado) END) AS verificacion
  FROM @r ORDER BY n;
IF EXISTS (SELECT 1 FROM @r WHERE hay IS NULL OR hay <> esperado)
    THROW 51022, 'FALLA: la base no coincide con el diseno; revise la lista anterior', 1;
GO
