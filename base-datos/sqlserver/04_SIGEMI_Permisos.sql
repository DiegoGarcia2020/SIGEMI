-- =====================================================================
-- SIGEMI - Artefacto 12: permisos de la cuenta de la aplicacion (v2.0)
-- Ejecutar como sigemi_admin, despues de 01 y 02.
-- sigemi_app lee todo y modifica solo lo que usan los servicios. Las
-- ventas, los ingresos y el cierre de caja se guardan unicamente con los
-- procedimientos almacenados. No puede borrar filas ni cambiar objetos.
-- Se puede repetir. Despues de restaurar un respaldo en otro servidor hay
-- que ejecutarlo de nuevo: vuelve a unir el usuario con su cuenta.
-- =====================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF USER_ID('sigemi_app') IS NULL
    CREATE USER sigemi_app FOR LOGIN sigemi_app;
ELSE
    ALTER USER sigemi_app WITH LOGIN = sigemi_app;

-- Lectura de tablas, vistas y funciones de tabla
GRANT SELECT ON SCHEMA::dbo TO sigemi_app;

-- Tablas que la aplicacion inserta y modifica (se desactivan, no se borran)
GRANT INSERT, UPDATE ON dbo.usuario             TO sigemi_app;
GRANT INSERT, UPDATE ON dbo.categoria           TO sigemi_app;
GRANT INSERT, UPDATE ON dbo.producto            TO sigemi_app;
GRANT INSERT, UPDATE ON dbo.proveedor           TO sigemi_app;
GRANT INSERT, UPDATE ON dbo.producto_solicitado TO sigemi_app;

-- Solo se agregan filas: apertura de caja y movimientos
GRANT INSERT ON dbo.caja                  TO sigemi_app;
GRANT INSERT ON dbo.movimiento_inventario TO sigemi_app;

-- Ventas, ingresos y cierre de caja: solo con procedimientos
GRANT EXECUTE ON dbo.usp_venta_registrar   TO sigemi_app;
GRANT EXECUTE ON dbo.usp_venta_anular      TO sigemi_app;
GRANT EXECUTE ON dbo.usp_ingreso_registrar TO sigemi_app;
GRANT EXECUTE ON dbo.usp_ingreso_anular    TO sigemi_app;
GRANT EXECUTE ON dbo.usp_caja_cerrar       TO sigemi_app;
GRANT EXECUTE ON TYPE::dbo.tipo_linea_venta   TO sigemi_app;
GRANT EXECUTE ON TYPE::dbo.tipo_linea_ingreso TO sigemi_app;
GRANT EXECUTE ON dbo.fn_efectivo_esperado  TO sigemi_app;
GRANT EXECUTE ON dbo.fn_usuario_tiene_rol  TO sigemi_app;

COMMIT;
GO
