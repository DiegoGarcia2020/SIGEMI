using System.Data;
using Microsoft.Data.SqlClient;
using SIGEMI.Entidades;
using SIGEMI.Entidades.DTO;

namespace SIGEMI.Datos;

/// <summary>Productos, precios y stock (D2).</summary>
public class ProductoDAO(ConexionBD conexion)
{
    private const string ConsultaCompleta = """
        SELECT p.id_producto, p.codigo_barras, p.nombre_producto, p.costo, p.precio_venta, p.stock, p.stock_minimo,
               p.unidades_por_paquete, p.activo, p.id_producto_paquete, q.nombre_producto AS nombre_paquete,
               c.id_categoria, c.nombre_categoria
          FROM dbo.producto p
          JOIN dbo.categoria c ON c.id_categoria = p.id_categoria
          LEFT JOIN dbo.producto q ON q.id_producto = p.id_producto_paquete
        """;

    // Sin el costo, que el Cajero no debe ver (RTF-10, H02)
    private const string ConsultaCaja = """
        SELECT TOP (20) p.id_producto, p.codigo_barras, p.nombre_producto, p.precio_venta, p.stock, p.stock_minimo,
               p.id_producto_paquete, p.unidades_por_paquete, q.stock AS stock_paquete
          FROM dbo.producto p
          LEFT JOIN dbo.producto q ON q.id_producto = p.id_producto_paquete
         WHERE p.activo = 1
        """;

    private readonly ConexionBD _conexion = conexion;

    public ProductoCajaDTO? BuscarPorCodigo(string codigo)
    {
        const string Sql = ConsultaCaja + " AND p.codigo_barras = @codigo;";
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        comando.Agregar("@codigo", SqlDbType.VarChar, codigo);
        using SqlDataReader lector = comando.ExecuteReader();
        return lector.Read() ? LeerParaCaja(lector) : null;
    }

    public List<ProductoCajaDTO> Buscar(string texto, bool soloSueltos)
    {
        const string Sql = ConsultaCaja + """
             AND (p.codigo_barras = @texto OR p.nombre_producto LIKE N'%' + @patron + N'%')
             AND (@solo_sueltos = 0 OR p.id_producto_paquete IS NOT NULL)
             ORDER BY CASE WHEN p.codigo_barras = @texto THEN 0 ELSE 1 END, p.nombre_producto;
            """;
        // %, _ y [ son comodines de LIKE: entre corchetes se buscan como texto
        string patron = texto.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
        var productos = new List<ProductoCajaDTO>();
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        comando.Agregar("@texto", SqlDbType.NVarChar, texto);
        comando.Agregar("@patron", SqlDbType.NVarChar, patron);
        comando.Agregar("@solo_sueltos", SqlDbType.Bit, soloSueltos);
        using SqlDataReader lector = comando.ExecuteReader();
        while (lector.Read())
        {
            productos.Add(LeerParaCaja(lector));
        }
        return productos;
    }

    public List<Producto> Listar()
    {
        const string Sql = ConsultaCompleta + " ORDER BY p.activo DESC, p.nombre_producto;";
        var productos = new List<Producto>();
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        using SqlDataReader lector = comando.ExecuteReader();
        while (lector.Read())
        {
            productos.Add(Leer(lector));
        }
        return productos;
    }

    public Producto? Obtener(int idProducto)
    {
        const string Sql = ConsultaCompleta + " WHERE p.id_producto = @id_producto;";
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        comando.Agregar("@id_producto", SqlDbType.Int, idProducto);
        using SqlDataReader lector = comando.ExecuteReader();
        return lector.Read() ? Leer(lector) : null;
    }

    public int Insertar(Producto producto)
    {
        const string Sql = """
            INSERT INTO dbo.producto (id_categoria, id_producto_paquete, codigo_barras, nombre_producto, costo,
                                      precio_venta, stock_minimo, unidades_por_paquete)
            VALUES (@id_categoria, @id_producto_paquete, @codigo_barras, @nombre_producto, @costo,
                    @precio_venta, @stock_minimo, @unidades_por_paquete);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        AgregarDatos(comando, producto);
        return (int)comando.ExecuteScalar();
    }

    /// <summary>Guarda los datos del catálogo. El stock solo cambia con una operación de inventario.</summary>
    public void Actualizar(Producto producto)
    {
        const string Sql = """
            UPDATE dbo.producto
               SET id_categoria = @id_categoria,
                   id_producto_paquete = @id_producto_paquete,
                   codigo_barras = @codigo_barras,
                   nombre_producto = @nombre_producto,
                   costo = @costo,
                   precio_venta = @precio_venta,
                   stock_minimo = @stock_minimo,
                   unidades_por_paquete = @unidades_por_paquete,
                   activo = @activo
             WHERE id_producto = @id_producto;
            """;
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        AgregarDatos(comando, producto);
        comando.Agregar("@activo", SqlDbType.Bit, producto.Activo);
        comando.Agregar("@id_producto", SqlDbType.Int, producto.IdProducto);
        comando.ExecuteNonQuery();
    }

    public int? ObtenerIdPaquete(int idSuelto)
    {
        const string Sql = "SELECT id_producto_paquete FROM dbo.producto WHERE id_producto = @id_producto;";
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        comando.Agregar("@id_producto", SqlDbType.Int, idSuelto);
        return comando.ExecuteScalar() as int?;
    }

    public List<StockBajoDTO> ListarStockBajo()
    {
        const string Sql = """
            SELECT id_producto, nombre_producto, stock, stock_minimo
              FROM dbo.vw_productos_stock_bajo
             ORDER BY stock, nombre_producto;
            """;
        var productos = new List<StockBajoDTO>();
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        using SqlDataReader lector = comando.ExecuteReader();
        while (lector.Read())
        {
            productos.Add(new StockBajoDTO
            {
                IdProducto = lector.GetInt32("id_producto"),
                NombreProducto = lector.GetString("nombre_producto"),
                Stock = lector.GetInt32("stock"),
                StockMinimo = lector.GetInt32("stock_minimo")
            });
        }
        return productos;
    }

    /// <summary>Bloquea los productos hasta el final de la transacción, siempre en orden de id (A9).</summary>
    public List<Producto> BloquearParaActualizar(List<int> ids, SqlTransaction tx)
    {
        const string Sql = """
            SELECT id_producto, codigo_barras, nombre_producto, costo, precio_venta, stock, stock_minimo, activo
              FROM dbo.producto WITH (UPDLOCK)
             WHERE id_producto = @id_producto;
            """;
        var productos = new List<Producto>();
        foreach (int id in ids.Distinct().Order())
        {
            using var comando = new SqlCommand(Sql, tx.Connection, tx);
            comando.Agregar("@id_producto", SqlDbType.Int, id);
            using SqlDataReader lector = comando.ExecuteReader();
            if (!lector.Read())
            {
                throw new ReglaNegocioException("Uno de los productos no existe.");
            }
            productos.Add(LeerBasico(lector));
        }
        return productos;
    }

    /// <summary>Suma o resta unidades y devuelve el stock nuevo.</summary>
    public int CambiarStock(int idProducto, int cantidad, SqlTransaction tx)
    {
        // OUTPUT no se puede usar porque la tabla tiene disparadores (A13, E35)
        const string Sql = """
            UPDATE dbo.producto SET stock = stock + @cantidad WHERE id_producto = @id_producto;
            SELECT stock FROM dbo.producto WHERE id_producto = @id_producto;
            """;
        using var comando = new SqlCommand(Sql, tx.Connection, tx);
        comando.Agregar("@cantidad", SqlDbType.Int, cantidad);
        comando.Agregar("@id_producto", SqlDbType.Int, idProducto);
        return (int)comando.ExecuteScalar();
    }

    public void CambiarCosto(int idProducto, decimal costo, SqlTransaction tx)
    {
        const string Sql = "UPDATE dbo.producto SET costo = @costo WHERE id_producto = @id_producto;";
        using var comando = new SqlCommand(Sql, tx.Connection, tx);
        comando.AgregarMonto("@costo", costo);
        comando.Agregar("@id_producto", SqlDbType.Int, idProducto);
        comando.ExecuteNonQuery();
    }

    private static void AgregarDatos(SqlCommand comando, Producto producto)
    {
        comando.Agregar("@id_categoria", SqlDbType.Int, producto.Categoria.IdCategoria);
        comando.Agregar("@id_producto_paquete", SqlDbType.Int, producto.ProductoPaquete?.IdProducto);
        comando.Agregar("@codigo_barras", SqlDbType.VarChar, producto.CodigoBarras);
        comando.Agregar("@nombre_producto", SqlDbType.NVarChar, producto.NombreProducto);
        comando.AgregarMonto("@costo", producto.Costo);
        comando.AgregarMonto("@precio_venta", producto.PrecioVenta);
        comando.Agregar("@stock_minimo", SqlDbType.Int, producto.StockMinimo);
        comando.Agregar("@unidades_por_paquete", SqlDbType.Int, producto.UnidadesPorPaquete);
    }

    private static Producto LeerBasico(SqlDataReader lector) => new()
    {
        IdProducto = lector.GetInt32("id_producto"),
        CodigoBarras = lector.GetString("codigo_barras"),
        NombreProducto = lector.GetString("nombre_producto"),
        Costo = lector.GetDecimal("costo"),
        PrecioVenta = lector.GetDecimal("precio_venta"),
        Stock = lector.GetInt32("stock"),
        StockMinimo = lector.GetInt32("stock_minimo"),
        Activo = lector.GetBoolean("activo")
    };

    private static Producto Leer(SqlDataReader lector)
    {
        Producto producto = LeerBasico(lector);
        producto.UnidadesPorPaquete = lector.EnteroONulo("unidades_por_paquete");
        producto.Categoria.IdCategoria = lector.GetInt32("id_categoria");
        producto.Categoria.NombreCategoria = lector.GetString("nombre_categoria");
        if (lector.EnteroONulo("id_producto_paquete") is int idPaquete)
        {
            producto.ProductoPaquete = new Producto
            {
                IdProducto = idPaquete,
                NombreProducto = lector.GetString("nombre_paquete")
            };
        }
        return producto;
    }

    private static ProductoCajaDTO LeerParaCaja(SqlDataReader lector) => new()
    {
        IdProducto = lector.GetInt32("id_producto"),
        CodigoBarras = lector.GetString("codigo_barras"),
        NombreProducto = lector.GetString("nombre_producto"),
        PrecioVenta = lector.GetDecimal("precio_venta"),
        Stock = lector.GetInt32("stock"),
        StockBajo = lector.GetInt32("stock") <= lector.GetInt32("stock_minimo"),
        IdProductoPaquete = lector.EnteroONulo("id_producto_paquete"),
        UnidadesPorPaquete = lector.EnteroONulo("unidades_por_paquete"),
        StockPaquete = lector.EnteroONulo("stock_paquete")
    };
}
