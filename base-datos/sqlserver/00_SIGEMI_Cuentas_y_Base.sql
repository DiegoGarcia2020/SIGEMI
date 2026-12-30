-- =====================================================================
-- SIGEMI - Artefacto 12: cuentas del servidor y creacion de la base (v2.0)
-- Lo ejecuta instalar_base.ps1 en master con una cuenta administradora de
-- SQL Server. Recibe:
--   -v BASE=SIGEMI_DB   nombre de la base
--   SIGEMI_ADMIN_CLAVE  variable de entorno: clave de sigemi_admin
--   SIGEMI_APP_CLAVE    variable de entorno: clave de sigemi_app
-- No borra nada. Si una cuenta ya existe, la deja como esta. Si la base ya
-- existe, CREATE DATABASE falla y el proceso se detiene.
-- =====================================================================
SET NOCOUNT ON;
IF SERVERPROPERTY('IsIntegratedSecurityOnly') = 1
    THROW 51020, 'SQL Server solo acepta cuentas de Windows. Active el modo mixto y reinicie el servicio (A12, 2.4)', 1;
GO
-- sigemi_admin: duenio de la base. Instala, respalda y restaura (DA-05).
-- dbcreator le permite crear la base temporal de la restauracion.
IF SUSER_ID('sigemi_admin') IS NULL
    CREATE LOGIN sigemi_admin WITH PASSWORD = N'$(SIGEMI_ADMIN_CLAVE)', CHECK_POLICY = ON, CHECK_EXPIRATION = OFF;
IF IS_SRVROLEMEMBER('dbcreator', 'sigemi_admin') = 0
    ALTER SERVER ROLE dbcreator ADD MEMBER sigemi_admin;

-- sigemi_app: la usa la aplicacion en el trabajo diario, con permisos minimos
IF SUSER_ID('sigemi_app') IS NULL
    CREATE LOGIN sigemi_app WITH PASSWORD = N'$(SIGEMI_APP_CLAVE)', CHECK_POLICY = ON, CHECK_EXPIRATION = OFF;
GO
CREATE DATABASE [$(BASE)] COLLATE Modern_Spanish_CI_AI;
GO
-- Nivel 160: el de SQL Server 2022, aunque el servidor sea mas nuevo.
-- Sin versiones de filas: las reglas de concurrencia usan bloqueos (A9).
-- AUTO_CLOSE viene activado en la edicion Express y vuelve lenta la primera
-- consulta. SIMPLE: se hacen respaldos completos, no del registro.
ALTER DATABASE [$(BASE)] SET COMPATIBILITY_LEVEL = 160;
ALTER DATABASE [$(BASE)] SET READ_COMMITTED_SNAPSHOT OFF;
ALTER DATABASE [$(BASE)] SET ALLOW_SNAPSHOT_ISOLATION OFF;
ALTER DATABASE [$(BASE)] SET AUTO_CLOSE OFF;
ALTER DATABASE [$(BASE)] SET RECOVERY SIMPLE;
ALTER DATABASE [$(BASE)] SET PAGE_VERIFY CHECKSUM;
ALTER AUTHORIZATION ON DATABASE::[$(BASE)] TO sigemi_admin;
GO
