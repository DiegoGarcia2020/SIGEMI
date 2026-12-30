-- =====================================================================
-- SIGEMI - Artefacto 12: datos iniciales reales (v2.0)
-- Ejecutar como sigemi_admin, despues de 04. Los dos roles de acceso
-- (ADMINISTRADOR y CAJERO) ya los crea 01_SIGEMI_DDL.sql.
-- El primer administrador no se crea aqui: la aplicacion pide su clave la
-- primera vez que se abre (A5, E-3), para no dejar una clave en un script.
-- =====================================================================
SET NOCOUNT ON;
-- Las seis categorias del local (ERS, entrevista A-N3 y A-N4; RF-05)
INSERT INTO dbo.categoria (nombre_categoria) VALUES
    (N'Bebidas'),
    (N'Snacks'),
    (N'Golosinas y confitería'),
    (N'Artículos desechables'),
    (N'Papelería y útiles escolares'),
    (N'Higiene personal');
GO
