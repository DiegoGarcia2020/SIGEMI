using Microsoft.Data.SqlClient;
using SIGEMI.Datos;
using SIGEMI.Entidades;
using SIGEMI.Entidades.DTO;

namespace SIGEMI.Negocio;

/// <summary>Categorías, productos, precios y búsqueda (RF-05 a RF-08).</summary>
public class CatalogoService(SesionActual sesion, ConexionBD conexion)
{
    private readonly SesionActual _sesion = sesion;
    private readonly CategoriaDAO _categoriaDAO = new(conexion);
    private readonly ProductoDAO _productoDAO = new(conexion);

    public CatalogoService(SesionActual sesion) : this(sesion, new ConexionBD(Configuracion.Cargar()))
    {
    }

    /// <summary>Busca un producto activo por su código exacto, sin mostrar el costo (RF-07).</summary>
    public ProductoCajaDTO? BuscarPorCodigo(string codigo)
    {
        _sesion.ExigirSesion();
        return _productoDAO.BuscarPorCodigo(codigo.Trim());
    }

    /// <summary>Busca hasta 20 productos activos por código o parte del nombre, sin el costo (RF-07).</summary>
    /// <param name="texto">Código exacto o parte del nombre.</param>
    /// <param name="soloSueltos">Deja solo los que se venden por unidad a partir de un paquete (RF-13).</param>
    public List<ProductoCajaDTO> BuscarPorNombre(string texto, bool soloSueltos = false)
    {
        _sesion.ExigirSesion();
        return _productoDAO.Buscar(texto.Trim(), soloSueltos);
    }

    /// <summary>Lista las categorías (RF-05).</summary>
    public List<Categoria> ListarCategorias(bool incluirDesactivadas)
    {
        _sesion.ExigirAdministrador();
        return _categoriaDAO.Listar(incluirDesactivadas);
    }

    /// <summary>Crea la categoría si su id es 0; si no, la actualiza. También la reactiva (RF-05).</summary>
    public void GuardarCategoria(Categoria categoria)
    {
        _sesion.ExigirAdministrador();
        categoria.NombreCategoria = Validacion.Texto(categoria.NombreCategoria, "el nombre de la categoría", 50);
        try
        {
            if (categoria.IdCategoria == 0)
            {
                _categoriaDAO.Insertar(categoria);
            }
            else
            {
                _categoriaDAO.Actualizar(categoria);
            }
        }
        catch (SqlException error)
        {
            throw ConexionBD.Traducir(error);
        }
    }

    /// <summary>Desactiva la categoría; no la borra (RF-05, RN-11).</summary>
    public void DesactivarCategoria(Categoria categoria)
    {
        categoria.Activo = false;
        GuardarCategoria(categoria);
    }

    /// <summary>Lista el catálogo completo, con el costo (RF-06).</summary>
    public List<Producto> ListarProductos()
    {
        _sesion.ExigirAdministrador();
        return _productoDAO.Listar();
    }

    /// <summary>Crea el producto si su id es 0; si no, lo actualiza. También lo reactiva (RF-06, RN-04).</summary>
    public void GuardarProducto(Producto producto)
    {
        _sesion.ExigirAdministrador();
        ValidarProducto(producto);
        try
        {
            if (producto.IdProducto == 0)
            {
                _productoDAO.Insertar(producto);
            }
            else
            {
                _productoDAO.Actualizar(producto);
            }
        }
        catch (SqlException error)
        {
            throw ConexionBD.Traducir(error);
        }
    }

    /// <summary>Cambia el precio de venta. Las ventas anteriores conservan el suyo (RF-08, RN-02).</summary>
    public void CambiarPrecio(int idProducto, decimal precio)
    {
        _sesion.ExigirAdministrador();
        Producto producto = Obtener(idProducto);
        producto.PrecioVenta = precio;
        GuardarProducto(producto);
    }

    /// <summary>Desactiva el producto; no lo borra (RF-06, RN-11).</summary>
    public void DesactivarProducto(int idProducto)
    {
        _sesion.ExigirAdministrador();
        Producto producto = Obtener(idProducto);
        producto.Activo = false;
        GuardarProducto(producto);
    }

    private Producto Obtener(int idProducto) =>
        _productoDAO.Obtener(idProducto) ?? throw new ReglaNegocioException("El producto no existe.");

    private static void ValidarProducto(Producto producto)
    {
        producto.CodigoBarras = Validacion.Texto(producto.CodigoBarras, "el código del producto", 30);
        producto.NombreProducto = Validacion.Texto(producto.NombreProducto, "el nombre del producto", 100);
        Validacion.Monto(producto.Costo, "el costo");
        if (producto.Categoria.IdCategoria == 0)
        {
            throw new ReglaNegocioException("Elija la categoría del producto.");
        }
        if (producto.PrecioVenta <= 0m)
        {
            throw new ReglaNegocioException("El precio de venta debe ser mayor que 0.");
        }
        if (producto.StockMinimo < 0)
        {
            throw new ReglaNegocioException("El stock mínimo no puede ser negativo.");
        }
        if (producto.EsSuelto() ? producto.UnidadesPorPaquete is null or <= 1 : producto.UnidadesPorPaquete is not null)
        {
            throw new ReglaNegocioException("Un producto suelto necesita su paquete y más de 1 unidad por paquete.");
        }
    }
}
