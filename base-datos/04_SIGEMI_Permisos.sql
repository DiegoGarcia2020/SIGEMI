-- =====================================================================
-- SIGEMI - Artefacto 12: permisos del rol de la aplicacion (v1.0)
-- Ejecutar como sigemi_admin, despues de 01 y 02.
-- sigemi_app puede leer, insertar y modificar lo que usan los servicios.
-- No puede borrar filas ni cambiar tablas, funciones o disparadores.
-- Se puede repetir. Hay que ejecutarlo tambien despues de restaurar un
-- respaldo en una base nueva: pg_dump no guarda los permisos ni los
-- ajustes de la propia base (CONNECT y timezone).
-- =====================================================================
\set ON_ERROR_STOP on
BEGIN;

-- Solo los roles de SIGEMI se conectan a esta base
SELECT format('REVOKE ALL ON DATABASE %I FROM PUBLIC', current_database()) \gexec
SELECT format('GRANT CONNECT ON DATABASE %I TO sigemi_app', current_database()) \gexec
SELECT format('ALTER DATABASE %I SET timezone TO ''America/Guayaquil''', current_database()) \gexec

REVOKE ALL ON SCHEMA public FROM PUBLIC;
GRANT USAGE ON SCHEMA public TO sigemi_app;

-- Lectura de tablas y vistas
GRANT SELECT ON ALL TABLES IN SCHEMA public TO sigemi_app;

-- Tablas que la aplicacion inserta y modifica (se desactivan o anulan, no se borran)
GRANT INSERT, UPDATE ON usuario, categoria, producto, proveedor,
                        ingreso, caja, venta, producto_solicitado TO sigemi_app;

-- Historicos: solo se agregan filas (RN-10)
GRANT INSERT ON detalle_ingreso, detalle_venta, movimiento_inventario TO sigemi_app;

-- F15 bloquea la fila del rol ADMINISTRADOR (FOR NO KEY UPDATE), y
-- PostgreSQL pide para eso permiso de UPDATE en al menos una columna.
-- ck_rol_nombre y ak_nombre_rol impiden que el nombre cambie de verdad.
GRANT UPDATE (nombre_rol) ON rol TO sigemi_app;

-- Funciones: solo las usan los roles de SIGEMI
REVOKE EXECUTE ON ALL FUNCTIONS IN SCHEMA public FROM PUBLIC;
GRANT EXECUTE ON ALL FUNCTIONS IN SCHEMA public TO sigemi_app;

COMMIT;
