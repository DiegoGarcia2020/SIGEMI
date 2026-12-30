using Microsoft.Data.SqlClient;
using SIGEMI.Datos;
using SIGEMI.Entidades;
using SIGEMI.Entidades.DTO;

namespace SIGEMI.Negocio;

/// <summary>Proveedores, ingresos, bajas, apertura de paquetes y productos solicitados (RF-09 a RF-15).</summary>
public class InventarioService(SesionActual sesion, ConexionBD conexion)
{
    private readonly SesionActual _sesion = sesion;
    private readonly ConexionBD _conexion = conexion;
    private readonly ProveedorDAO _proveedorDAO = new(conexion);
    private readonly IngresoDAO _ingresoDAO = new(conexion);
    private readonly MovimientoDAO _movimientoDAO = new();
    private readonly SolicitudDAO _solicitudDAO = new(conexion);
    private readonly ProductoDAO _productoDAO = new(conexion);

    public InventarioService(SesionActual sesion) : this(sesion, new ConexionBD(Configuracion.Cargar()))
    {
    }

    /// <summary>Lista los proveedores activos (RF-09).</summary>
    public List<Proveedor> ListarProveedores()
    {
        _sesion.ExigirAdministrador();
        return _proveedorDAO.Listar();
    }

    /// <summary>Crea el proveedor si su id es 0; si no, lo actualiza. Solo el nombre es obligatorio (RF-09).</summary>
    public void GuardarProveedor(Proveedor proveedor)
    {
        _sesion.ExigirAdministrador();
        proveedor.NombreProveedor = Validacion.Texto(proveedor.NombreProveedor, "el nombre del proveedor", 100);
        proveedor.Telefono = Validacion.TextoOpcional(proveedor.Telefono, "el teléfono", 15);
        proveedor.Ruc = Validacion.TextoOpcional(proveedor.Ruc, "el RUC", 13);
        try
        {
            if (proveedor.IdProveedor == 0)
            {
                _proveedorDAO.Insertar(proveedor);
            }
            else
            {
                _proveedorDAO.Actualizar(proveedor);
            }
        }
        catch (SqlException error)
        {
            throw ConexionBD.Traducir(error);
        }
    }

    /// <summary>Desactiva el proveedor; no lo borra (RF-09, RN-11).</summary>
    public void DesactivarProveedor(Proveedor proveedor)
    {
        proveedor.Activo = false;
        GuardarProveedor(proveedor);
    }

    /// <summary>Lista los ingresos de un período, del más reciente al más antiguo (RF-11).</summary>
    public List<Ingreso> ListarIngresos(DateOnly desde, DateOnly hasta)
    {
        _sesion.ExigirAdministrador();
        Validacion.Periodo(desde, hasta);
        return _ingresoDAO.ListarPorPeriodo(desde, hasta);
    }

    /// <summary>Registra una factura: suma el stock y reemplaza el costo de cada producto (RF-10, RN-05).</summary>
    public int RegistrarIngreso(DatosIngresoDTO datos)
    {
        Usuario administrador = _sesion.ExigirAdministrador();
        ValidarIngreso(datos);
        try
        {
            if (_ingresoDAO.ExisteFactura(datos.IdProveedor, datos.NumeroFactura))
            {
                throw new ReglaNegocioException("Esa factura del proveedor ya está registrada.");
            }

            using SqlConnection conexion = _conexion.Abrir();
            using SqlTransaction tx = conexion.BeginTransaction();

            // Los productos se bloquean antes de crear el ingreso para copiar el costo anterior correcto (A9, C8)
            List<Producto> productos = _productoDAO.BloquearParaActualizar(
                [.. datos.Lineas.Select(l => l.IdProducto)], tx);
            Ingreso ingreso = CrearIngreso(datos, productos, administrador);
            int idIngreso = _ingresoDAO.Registrar(ingreso, tx);
            foreach (DetalleIngreso detalle in ingreso.Detalles)
            {
                _productoDAO.CambiarStock(detalle.Producto.IdProducto, detalle.Cantidad, tx);
                _productoDAO.CambiarCosto(detalle.Producto.IdProducto, detalle.CostoUnitario, tx);
            }
            tx.Commit();
            return idIngreso;
        }
        catch (SqlException error)
        {
            throw ConexionBD.Traducir(error);
        }
    }

    /// <summary>Anula un ingreso: resta el stock y deja el costo que corresponde (RF-11, RN-10).</summary>
    /// <returns>Los productos que quedaron en su stock mínimo o menos (RF-14).</returns>
    public List<StockBajoDTO> AnularIngreso(int idIngreso, string motivo)
    {
        _sesion.ExigirAdministrador();
        motivo = Validacion.Texto(motivo, "el motivo de la anulación", 200);
        try
        {
            using SqlConnection conexion = _conexion.Abrir();
            using SqlTransaction tx = conexion.BeginTransaction();
            Ingreso ingreso = _ingresoDAO.Obtener(idIngreso, tx)
                ?? throw new ReglaNegocioException("El ingreso no existe.");
            if (ingreso.EstadoIngreso == EstadoIngreso.ANULADO)
            {
                throw new ReglaNegocioException("El ingreso ya está anulado.");
            }

            List<Producto> productos = _productoDAO.BloquearParaActualizar(
                [.. ingreso.Detalles.Select(d => d.Producto.IdProducto)], tx);
            _ingresoDAO.Anular(idIngreso, motivo, tx);
            var stockBajo = new List<StockBajoDTO>();
            foreach (DetalleIngreso detalle in ingreso.Detalles)
            {
                Producto producto = productos.First(p => p.IdProducto == detalle.Producto.IdProducto);
                stockBajo.AddRange(producto.AvisarStockBajo(RevertirLinea(detalle, producto, idIngreso, tx)));
            }
            tx.Commit();
            return stockBajo;
        }
        catch (SqlException error)
        {
            throw ConexionBD.Traducir(error);
        }
    }

    /// <summary>Da de baja unidades dañadas o vencidas (RF-12, RN-03).</summary>
    /// <returns>El producto, si quedó en su stock mínimo o menos (RF-14).</returns>
    public List<StockBajoDTO> RegistrarBaja(int idProducto, int cantidad, string motivo)
    {
        Usuario administrador = _sesion.ExigirAdministrador();
        Validacion.Cantidad(cantidad);
        motivo = Validacion.Texto(motivo, "el motivo de la baja", 200);
        try
        {
            using SqlConnection conexion = _conexion.Abrir();
            using SqlTransaction tx = conexion.BeginTransaction();
            Producto producto = _productoDAO.BloquearParaActualizar([idProducto], tx)[0];
            producto.ExigirStock(cantidad);
            int stock = Mover(producto, administrador, TipoMovimiento.BAJA, -cantidad, motivo, tx);
            tx.Commit();
            return producto.AvisarStockBajo(stock);
        }
        catch (SqlException error)
        {
            throw ConexionBD.Traducir(error);
        }
    }

    /// <summary>Abre paquetes: los resta y suma sus unidades al producto suelto (RF-13, RN-04).</summary>
    /// <returns>El paquete, si quedó en su stock mínimo o menos (RF-14).</returns>
    public List<StockBajoDTO> AbrirPaquete(int idSuelto, int paquetes)
    {
        Usuario usuario = _sesion.ExigirSesion();
        Validacion.Cantidad(paquetes);
        try
        {
            Producto? suelto = _productoDAO.Obtener(idSuelto);
            if (_productoDAO.ObtenerIdPaquete(idSuelto) is not int idPaquete
                || suelto?.UnidadesPorPaquete is not int unidades)
            {
                throw new ReglaNegocioException("El producto elegido no es un suelto con paquete.");
            }

            using SqlConnection conexion = _conexion.Abrir();
            using SqlTransaction tx = conexion.BeginTransaction();
            List<Producto> productos = _productoDAO.BloquearParaActualizar([idSuelto, idPaquete], tx);
            Producto paquete = productos.First(p => p.IdProducto == idPaquete);
            paquete.ExigirStock(paquetes);
            int stock = Mover(paquete, usuario, TipoMovimiento.APERTURA_SALIDA, -paquetes, null, tx);
            Mover(suelto, usuario, TipoMovimiento.APERTURA_ENTRADA, checked(paquetes * unidades), null, tx);
            tx.Commit();
            return paquete.AvisarStockBajo(stock);
        }
        catch (SqlException error)
        {
            throw ConexionBD.Traducir(error);
        }
    }

    /// <summary>Anota un producto que pidieron y no había; si ya está pendiente, suma una solicitud (RF-15).</summary>
    public void AnotarSolicitud(int? idProducto, string descripcion)
    {
        Usuario usuario = _sesion.ExigirSesion();
        descripcion = Validacion.Texto(descripcion, "el producto solicitado", 100);
        try
        {
            using SqlConnection conexion = _conexion.Abrir();
            using SqlTransaction tx = conexion.BeginTransaction();
            ProductoSolicitado? pendiente = _solicitudDAO.BuscarPendiente(descripcion, tx);
            if (pendiente is null)
            {
                _solicitudDAO.Insertar(new ProductoSolicitado
                {
                    Producto = idProducto is int id ? new Producto { IdProducto = id } : null,
                    Usuario = usuario,
                    DescripcionProducto = descripcion
                }, tx);
            }
            else
            {
                _solicitudDAO.SumarSolicitud(pendiente.IdSolicitud, tx);
            }
            tx.Commit();
        }
        catch (SqlException error)
        {
            throw ConexionBD.Traducir(error);
        }
    }

    /// <summary>Lista las solicitudes pendientes, primero las más pedidas (RF-15).</summary>
    public List<ProductoSolicitado> ListarSolicitudesPendientes()
    {
        _sesion.ExigirAdministrador();
        return _solicitudDAO.ListarPendientes();
    }

    /// <summary>Marca una solicitud como atendida (RF-15).</summary>
    public void AtenderSolicitud(int idSolicitud)
    {
        _sesion.ExigirAdministrador();
        try
        {
            _solicitudDAO.Atender(idSolicitud);
        }
        catch (SqlException error)
        {
            throw ConexionBD.Traducir(error);
        }
    }

    /// <summary>Lista los productos con stock igual o menor al mínimo (RF-14).</summary>
    public List<StockBajoDTO> ListarStockBajo()
    {
        _sesion.ExigirAdministrador();
        return _productoDAO.ListarStockBajo();
    }

    private static void ValidarIngreso(DatosIngresoDTO datos)
    {
        if (datos.IdProveedor == 0)
        {
            throw new ReglaNegocioException("Elija el proveedor.");
        }
        datos.NumeroFactura = Validacion.Texto(datos.NumeroFactura, "el número de la factura", 20);
        Validacion.Monto(datos.TotalIngreso, "el total de la factura");
        if (datos.FechaFactura > DateOnly.FromDateTime(DateTime.Today))
        {
            throw new ReglaNegocioException("La fecha de la factura no puede ser posterior a hoy.");
        }
        if (datos.Lineas.Count == 0)
        {
            throw new ReglaNegocioException("Agregue al menos un producto a la factura.");
        }
        if (datos.Lineas.DistinctBy(l => l.IdProducto).Count() < datos.Lineas.Count)
        {
            throw new ReglaNegocioException("Un producto está repetido en la factura. Deje una sola línea.");
        }
        foreach (LineaIngresoDTO linea in datos.Lineas)
        {
            Validacion.Cantidad(linea.Cantidad);
            Validacion.Monto(linea.CostoUnitario, "el costo");
        }
    }

    private static Ingreso CrearIngreso(DatosIngresoDTO datos, List<Producto> productos, Usuario administrador)
    {
        var ingreso = new Ingreso
        {
            Proveedor = new Proveedor { IdProveedor = datos.IdProveedor },
            UsuarioRegistro = administrador,
            NumeroFactura = datos.NumeroFactura,
            FechaFactura = datos.FechaFactura,
            TotalIngreso = datos.TotalIngreso
        };
        foreach (LineaIngresoDTO linea in datos.Lineas)
        {
            Producto producto = productos.First(p => p.IdProducto == linea.IdProducto);
            producto.ExigirStock(0);
            ingreso.AgregarDetalle(new DetalleIngreso
            {
                Producto = producto,
                Cantidad = linea.Cantidad,
                CostoUnitario = linea.CostoUnitario,
                CostoAnterior = producto.Costo
            });
        }
        return ingreso;
    }

    private int RevertirLinea(DetalleIngreso detalle, Producto producto, int idIngreso, SqlTransaction tx)
    {
        if (producto.Stock < detalle.Cantidad)
        {
            throw new ReglaNegocioException($"No se puede anular: ingresaron {detalle.Cantidad} unidades de "
                + $"{producto.NombreProducto} y solo quedan {producto.Stock}.");
        }
        int stock = _productoDAO.CambiarStock(producto.IdProducto, -detalle.Cantidad, tx);
        if (_ingresoDAO.CostoARestaurar(producto.IdProducto, idIngreso, tx) is decimal costo)
        {
            _productoDAO.CambiarCosto(producto.IdProducto, costo, tx);
        }
        return stock;
    }

    private int Mover(Producto producto, Usuario usuario, TipoMovimiento tipo, int cantidad, string? motivo,
        SqlTransaction tx)
    {
        int stock = _productoDAO.CambiarStock(producto.IdProducto, cantidad, tx);
        _movimientoDAO.Insertar(new MovimientoInventario
        {
            Producto = producto,
            Usuario = usuario,
            TipoMovimiento = tipo,
            Cantidad = cantidad,
            StockResultante = stock,
            Motivo = motivo
        }, tx);
        return stock;
    }
}
