-- =====================================================================
-- SIGEMI - Artefacto 12: datos iniciales reales (v1.0)
-- Ejecutar como sigemi_admin, despues de 04. Los dos roles de acceso
-- (ADMINISTRADOR y CAJERO) ya los crea 01_SIGEMI_DDL.sql.
-- El primer administrador no se crea aqui: lo crea la API al arrancar
-- (InicializadorAdministrador, A10), para no dejar una clave en un script.
-- =====================================================================
\set ON_ERROR_STOP on
BEGIN;
-- Las seis categorias del local (ERS, entrevista A-N3 y A-N4; RF-05)
INSERT INTO categoria (nombre_categoria) VALUES
    ('Bebidas'),
    ('Snacks'),
    ('Golosinas y confitería'),
    ('Artículos desechables'),
    ('Papelería y útiles escolares'),
    ('Higiene personal');
COMMIT;
