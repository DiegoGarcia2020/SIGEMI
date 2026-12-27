-- =====================================================================
-- SIGEMI - Artefacto 12: verificacion de la base instalada (v1.1)
-- Solo lee. Se puede ejecutar cuando se quiera, como sigemi_admin.
-- Si algo no coincide, se detiene con FALLA y psql termina con error.
-- =====================================================================
\set ON_ERROR_STOP on
\pset footer off
CREATE FUNCTION pg_temp.comparar(p_que TEXT, p_real BIGINT, p_esperado BIGINT) RETURNS TEXT LANGUAGE plpgsql AS $$
BEGIN
    IF p_real IS DISTINCT FROM p_esperado THEN
        RAISE EXCEPTION 'FALLA  %: hay % y se esperaban %', p_que, p_real, p_esperado;
    END IF;
    RETURN 'OK     ' || p_que || ': ' || p_real;
END;
$$;

SELECT v.resultado AS verificacion
  FROM (SELECT 1 AS n, pg_temp.comparar('V01 tablas', (SELECT COUNT(*) FROM pg_tables
      WHERE schemaname = 'public'), 12) AS resultado
  UNION ALL SELECT 2, pg_temp.comparar('V02 vistas', (SELECT COUNT(*) FROM pg_views WHERE schemaname = 'public'), 2)
  UNION ALL SELECT 3, pg_temp.comparar('V03 funciones', (SELECT COUNT(*) FROM pg_proc
      WHERE pronamespace = 'public'::regnamespace), 16)
  UNION ALL SELECT 4, pg_temp.comparar('V04 disparadores', (SELECT COUNT(*) FROM pg_trigger t
      JOIN pg_class c ON c.oid = t.tgrelid
      WHERE c.relnamespace = 'public'::regnamespace AND NOT t.tgisinternal), 21)
  UNION ALL SELECT 5, pg_temp.comparar('V05 claves primarias', (SELECT COUNT(*) FROM pg_constraint
      WHERE connamespace = 'public'::regnamespace AND contype = 'p'), 12)
  UNION ALL SELECT 6, pg_temp.comparar('V06 claves foraneas', (SELECT COUNT(*) FROM pg_constraint
      WHERE connamespace = 'public'::regnamespace AND contype = 'f'), 18)
  UNION ALL SELECT 7, pg_temp.comparar('V07 claves alternas', (SELECT COUNT(*) FROM pg_constraint
      WHERE connamespace = 'public'::regnamespace AND contype = 'u'), 7)
  UNION ALL SELECT 8, pg_temp.comparar('V08 restricciones CHECK', (SELECT COUNT(*) FROM pg_constraint
      WHERE connamespace = 'public'::regnamespace AND contype = 'c'), 40)
  UNION ALL SELECT 9, pg_temp.comparar('V09 indices', (SELECT COUNT(*) FROM pg_indexes WHERE schemaname = 'public'), 26)
  UNION ALL SELECT 10, pg_temp.comparar('V10 roles de acceso', (SELECT COUNT(*) FROM rol), 2)
  UNION ALL SELECT 11, pg_temp.comparar('V11 categorias del local', (SELECT COUNT(*) FROM categoria
      WHERE nombre_categoria IN
        ('Bebidas', 'Snacks', 'Golosinas y confitería', 'Artículos desechables', 'Papelería y útiles escolares',
            'Higiene personal')), 6)
  UNION ALL SELECT 12, pg_temp.comparar('V12 codificacion UTF8 e idioma es-EC', (SELECT COUNT(*) FROM pg_database
      WHERE datname = current_database()
        AND pg_encoding_to_char(encoding) = 'UTF8' AND datlocprovider = 'i' AND datlocale = 'es-EC'), 1)
  UNION ALL SELECT 13, pg_temp.comparar('V13 tablas que no son de sigemi_admin', (SELECT COUNT(*) FROM pg_tables
      WHERE schemaname = 'public' AND tableowner <> 'sigemi_admin'), 0)
  UNION ALL SELECT 14, pg_temp.comparar('V14 tablas que sigemi_app puede leer', (SELECT COUNT(*) FROM pg_class
      WHERE relnamespace = 'public'::regnamespace
        AND relkind = 'r' AND has_table_privilege('sigemi_app', oid, 'SELECT')), 12)
  UNION ALL SELECT 15, pg_temp.comparar('V15 tablas donde sigemi_app puede borrar o vaciar', (SELECT COUNT(*)
      FROM pg_class WHERE relnamespace = 'public'::regnamespace
        AND relkind = 'r' AND has_table_privilege('sigemi_app', oid, 'DELETE, TRUNCATE')), 0)
  UNION ALL SELECT 16, pg_temp.comparar('V16 historicos que sigemi_app puede modificar', (SELECT COUNT(*)
      FROM (VALUES ('detalle_venta'), ('detalle_ingreso'), ('movimiento_inventario')) t (n)
        WHERE has_any_column_privilege('sigemi_app', 'public.' || n, 'UPDATE')), 0)
  UNION ALL SELECT 17, pg_temp.comparar('V17 sigemi_app puede crear objetos', has_schema_privilege('sigemi_app',
      'public', 'CREATE')::INTEGER, 0)
  UNION ALL SELECT 18, pg_temp.comparar('V18 roles de SIGEMI con permisos de superusuario', (SELECT COUNT(*)
      FROM pg_roles WHERE rolname IN ('sigemi_admin', 'sigemi_app')
        AND (rolsuper OR rolcreaterole OR rolreplication OR rolbypassrls)), 0)
  UNION ALL SELECT 19, pg_temp.comparar('V19 cualquier otro rol puede conectarse', (SELECT COUNT(*) FROM pg_database d,
      aclexplode(COALESCE(d.datacl, acldefault('d', d.datdba))) a
        WHERE d.datname = current_database() AND a.grantee = 0), 0)
  UNION ALL SELECT 21, pg_temp.comparar('V21 zona horaria America/Guayaquil en la base', (SELECT COUNT(*)
      FROM pg_db_role_setting s JOIN pg_database d ON d.oid = s.setdatabase
        WHERE d.datname = current_database() AND s.setrole = 0 AND 'TimeZone=America/Guayaquil' = ANY (s.setconfig)), 1)
  -- El stock debe salir de los movimientos, los ingresos y las ventas
  UNION ALL SELECT 20, pg_temp.comparar('V20 productos cuyo stock no cuadra con sus operaciones', (SELECT COUNT(*)
      FROM producto p WHERE p.stock <>
          COALESCE((SELECT SUM(m.cantidad) FROM movimiento_inventario m WHERE m.id_producto = p.id_producto), 0)
        + COALESCE((SELECT SUM(d.cantidad) FROM detalle_ingreso d JOIN ingreso i USING (id_ingreso)
            WHERE d.id_producto = p.id_producto AND i.estado_ingreso = 'REGISTRADO'), 0)
        - COALESCE((SELECT SUM(d.cantidad) FROM detalle_venta d JOIN venta v USING (id_venta)
            WHERE d.id_producto = p.id_producto AND v.estado_venta = 'CONFIRMADA'), 0)), 0)
       ) v
 ORDER BY v.n;
