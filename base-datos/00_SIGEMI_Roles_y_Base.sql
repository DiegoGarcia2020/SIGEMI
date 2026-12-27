-- =====================================================================
-- SIGEMI - Artefacto 12: roles de la base y creacion de la base (v1.0)
-- Lo ejecuta instalar_base.ps1 conectado a la base postgres con un
-- superusuario. Recibe:
--   -v base=sigemi      nombre de la base
--   SIGEMI_ADMIN_CLAVE  variable de entorno: clave de sigemi_admin
--   SIGEMI_APP_CLAVE    variable de entorno: clave de sigemi_app
-- No borra nada. Si un rol ya existe, lo deja como esta. Si la base ya
-- existe, CREATE DATABASE falla y el proceso se detiene.
-- =====================================================================
\set ON_ERROR_STOP on
\getenv clave_admin SIGEMI_ADMIN_CLAVE
\getenv clave_app SIGEMI_APP_CLAVE

-- sigemi_admin: duenio de la base. Instala, respalda y restaura (DA-05).
-- Necesita CREATEDB para la base temporal de la restauracion.
SELECT format('CREATE ROLE sigemi_admin LOGIN NOSUPERUSER CREATEDB NOCREATEROLE PASSWORD %L', :'clave_admin')
 WHERE NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'sigemi_admin')
\gexec

-- sigemi_app: la usa la API para el trabajo diario, con permisos minimos.
SELECT format('CREATE ROLE sigemi_app LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE PASSWORD %L', :'clave_app')
 WHERE NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'sigemi_app')
\gexec

-- ICU es-EC: el orden alfabetico y las mayusculas no dependen del idioma
-- con que se instalo Windows.
CREATE DATABASE :"base"
    OWNER sigemi_admin
    TEMPLATE template0
    ENCODING 'UTF8'
    LOCALE_PROVIDER icu
    ICU_LOCALE 'es-EC';
