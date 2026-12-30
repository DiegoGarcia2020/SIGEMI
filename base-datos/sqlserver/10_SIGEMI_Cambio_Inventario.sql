-- =====================================================================
-- SIGEMI - Cambio para bases ya instaladas (RTF-14, H04)
-- El inventario valorizado incluye los productos desactivados que todavia
-- tienen stock. Las bases nuevas no lo necesitan: 02 ya trae el cambio.
-- No modifica datos y se puede ejecutar mas de una vez.
-- =====================================================================
CREATE OR ALTER VIEW dbo.vw_inventario AS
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
