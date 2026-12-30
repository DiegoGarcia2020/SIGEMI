using Microsoft.Data.SqlClient;
using SIGEMI.Datos;
using SIGEMI.Entidades;
using SIGEMI.Entidades.DTO;

namespace SIGEMI.Negocio;

/// <summary>Confirmación, ticket y anulación de ventas (RF-16 a RF-21).</summary>
public class VentaService(SesionActual sesion, ConexionBD conexion)
{
    private readonly SesionActual _sesion = sesion;
    private readonly ConexionBD _conexion = conexion;
    private readonly VentaDAO _ventaDAO = new(conexion);
    private readonly ProductoDAO _productoDAO = new(conexion);
    private readonly CajaDAO _cajaDAO = new(conexion);

    public VentaService(SesionActual sesion) : this(sesion, new ConexionBD(Configuracion.Cargar()))
    {
    }

    /// <summary>Guarda la venta y descuenta el stock en una sola operación (RF-19, RNF-07).</summary>
    /// <exception cref="ReglaNegocioException">
    /// No hay caja abierta o es de un día anterior (RF-22), no alcanza el stock o falta el pago.
    /// </exception>
    public TicketDTO ConfirmarVenta(DatosVentaDTO datos)
    {
        Usuario usuario = _sesion.ExigirSesion();
        ValidarLineas(datos);
        try
        {
            using SqlConnection conexion = _conexion.Abrir();
            using SqlTransaction tx = conexion.BeginTransaction();

            // La caja se bloquea antes que los productos: es el orden del A9 y evita interbloqueos.
            Caja caja = _cajaDAO.BloquearAbierta(tx) ?? throw new ReglaNegocioException("Abra la caja para vender");
            if (caja.EsDeUnDiaAnterior())
            {
                throw new ReglaNegocioException(
                    $"Falta cerrar la caja del {caja.FechaApertura:dd/MM/yyyy}; avise al Administrador.");
            }
            List<Producto> productos = _productoDAO.BloquearParaActualizar(
                [.. datos.Lineas.Select(l => l.IdProducto)], tx);
            Venta venta = CrearVenta(datos, productos, caja, usuario);
            venta.IdVenta = _ventaDAO.Registrar(venta, tx);
            var stockBajo = new List<StockBajoDTO>();
            foreach (DetalleVenta detalle in venta.Detalles)
            {
                int stock = _productoDAO.CambiarStock(detalle.Producto.IdProducto, -detalle.Cantidad, tx);
                stockBajo.AddRange(detalle.Producto.AvisarStockBajo(stock));
            }
            tx.Commit();
            TicketDTO ticket = CrearTicket(venta);
            ticket.StockBajo = stockBajo;
            return ticket;
        }
        catch (SqlException error)
        {
            throw ConexionBD.Traducir(error);
        }
    }

    /// <summary>Devuelve el ticket de una venta ya confirmada (RF-20).</summary>
    public TicketDTO ObtenerTicket(int idVenta)
    {
        _sesion.ExigirSesion();
        Venta venta = _ventaDAO.Obtener(idVenta, null) ?? throw new ReglaNegocioException("La venta no existe.");
        return CrearTicket(venta);
    }

    /// <summary>Lista las ventas de la caja abierta, las únicas que se pueden anular (RF-21).</summary>
    public List<Venta> ListarVentasDeCaja()
    {
        _sesion.ExigirAdministrador();
        Caja? caja = _cajaDAO.ObtenerAbierta();
        return caja is null ? [] : _ventaDAO.ListarPorCaja(caja.IdCaja);
    }

    /// <summary>Anula una venta de la caja abierta y repone el stock (RF-21, RN-10).</summary>
    /// <exception cref="ReglaNegocioException">La venta no es de la caja abierta o ya está anulada.</exception>
    public void AnularVenta(int idVenta, string motivo)
    {
        Usuario administrador = _sesion.ExigirAdministrador();
        motivo = Validacion.Texto(motivo, "el motivo de la anulación", 200);
        try
        {
            using SqlConnection conexion = _conexion.Abrir();
            using SqlTransaction tx = conexion.BeginTransaction();
            Caja? caja = _cajaDAO.BloquearAbierta(tx);
            Venta? venta = _ventaDAO.Obtener(idVenta, tx);
            if (caja is null || venta is null || venta.Caja.IdCaja != caja.IdCaja)
            {
                throw new ReglaNegocioException("Solo se anulan ventas de la caja abierta.");
            }
            if (venta.EstadoVenta == EstadoVenta.ANULADA)
            {
                throw new ReglaNegocioException("La venta ya está anulada.");
            }

            _productoDAO.BloquearParaActualizar([.. venta.Detalles.Select(d => d.Producto.IdProducto)], tx);
            _ventaDAO.Anular(idVenta, administrador.IdUsuario, motivo, tx);
            foreach (DetalleVenta detalle in venta.Detalles)
            {
                _productoDAO.CambiarStock(detalle.Producto.IdProducto, detalle.Cantidad, tx);
            }
            tx.Commit();
        }
        catch (SqlException error)
        {
            throw ConexionBD.Traducir(error);
        }
    }

    private static void ValidarLineas(DatosVentaDTO datos)
    {
        if (datos.Lineas.Count == 0)
        {
            throw new ReglaNegocioException("Agregue al menos un producto a la venta.");
        }
        if (datos.Lineas.DistinctBy(l => l.IdProducto).Count() < datos.Lineas.Count)
        {
            throw new ReglaNegocioException("Un producto está repetido en la venta. Deje una sola línea.");
        }
        foreach (LineaVentaDTO linea in datos.Lineas)
        {
            Validacion.Cantidad(linea.Cantidad);
        }
    }

    // El precio y el costo se copian del producto ya bloqueado, no de la pantalla (RN-05)
    private static Venta CrearVenta(DatosVentaDTO datos, List<Producto> productos, Caja caja, Usuario usuario)
    {
        var venta = new Venta
        {
            FechaVenta = DateTime.Now,
            Caja = caja,
            UsuarioVenta = usuario,
            FormaPago = datos.FormaPago
        };
        foreach (LineaVentaDTO linea in datos.Lineas)
        {
            Producto producto = productos.First(p => p.IdProducto == linea.IdProducto);
            producto.ExigirStock(linea.Cantidad);
            venta.AgregarDetalle(new DetalleVenta
            {
                Producto = producto,
                Cantidad = linea.Cantidad,
                PrecioUnitario = producto.PrecioVenta,
                CostoUnitario = producto.Costo
            });
        }
        venta.TotalVenta = venta.CalcularTotal();
        AplicarPago(venta, datos);
        return venta;
    }

    private static void AplicarPago(Venta venta, DatosVentaDTO datos)
    {
        if (datos.FormaPago == FormaPago.EFECTIVO)
        {
            decimal recibido = datos.MontoRecibido ?? 0m;
            if (recibido < venta.TotalVenta)
            {
                throw new ReglaNegocioException($"Falta {venta.TotalVenta - recibido:C2} para completar el pago.");
            }
            venta.MontoRecibido = recibido;
            return;
        }

        if (!datos.TransferenciaConfirmada)
        {
            throw new ReglaNegocioException("Confirme que vio el aviso del banco con la transferencia.");
        }
        venta.TransferenciaConfirmada = true;
        venta.ReferenciaTransferencia = Validacion.TextoOpcional(
            datos.ReferenciaTransferencia, "el número de comprobante", 30);
    }

    private TicketDTO CrearTicket(Venta venta) => new()
    {
        NombreLocal = _conexion.Configuracion.NombreLocal,
        IdVenta = venta.IdVenta,
        FechaVenta = venta.FechaVenta,
        Cajero = venta.UsuarioVenta.NombreCompleto,
        FormaPago = venta.FormaPago,
        TotalVenta = venta.TotalVenta,
        MontoRecibido = venta.MontoRecibido,
        Cambio = venta.ObtenerCambio(),
        Lineas = [.. venta.Detalles.Select(d => new LineaTicketDTO
        {
            NombreProducto = d.Producto.NombreProducto,
            Cantidad = d.Cantidad,
            PrecioUnitario = d.PrecioUnitario,
            Subtotal = d.ObtenerSubtotal()
        })]
    };
}
