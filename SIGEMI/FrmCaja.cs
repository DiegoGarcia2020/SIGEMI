using SIGEMI.Entidades;
using SIGEMI.Entidades.DTO;
using SIGEMI.Negocio;

namespace SIGEMI;

/// <summary>Apertura de la caja, venta, ticket y anulación (módulo 14.6; RF-13, RF-15 a RF-22).</summary>
public partial class FrmCaja : Form
{
    private readonly VentaService _ventaService;
    private readonly CajaService _cajaService;
    private readonly CatalogoService _catalogoService;
    private readonly InventarioService _inventarioService;
    private readonly bool _administrador;
    private readonly List<LineaDeVenta> _lineas = [];

    public FrmCaja(SesionActual sesion)
    {
        InitializeComponent();
        Estilo.Aplicar(this, btnConfirmar, btnAbrirCaja);
        Estilo.Etiqueta(lblTotal, 40F);
        Estilo.Tamano(lblCambio, 20F);
        Estilo.Tamano(lblSinCaja, 22F);
        txtBuscar.Font = new Font(Font.FontFamily, 13F);
        nudRecibido.Font = new Font(Font.FontFamily, 18F);
        lblAviso.ForeColor = Estilo.Aviso;
        _administrador = sesion.ExigirSesion().EsAdministrador();
        _ventaService = new VentaService(sesion);
        _cajaService = new CajaService(sesion);
        _catalogoService = new CatalogoService(sesion);
        _inventarioService = new InventarioService(sesion);
        if (!_administrador)
        {
            tabContenido.TabPages.Remove(tabVentas);
        }
    }

    /// <summary>FrmPrincipal pregunta antes de salir si hay productos en la venta.</summary>
    public bool TieneVentaSinConfirmar => _lineas.Count > 0;

    /// <summary>Atajos de la venta, para poder hacerla completa con el teclado (RNF-05).</summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (tabContenido.SelectedTab != tabVender || !pnlVenta.Visible)
        {
            return base.ProcessCmdKey(ref msg, keyData);
        }
        return AtenderAtajo(keyData) || (txtBuscar.Focused && AtenderTeclaDeBusqueda(keyData))
            || base.ProcessCmdKey(ref msg, keyData);
    }

    private void FrmCaja_Load(object? sender, EventArgs e)
    {
        rdoEfectivo_CheckedChanged(null, EventArgs.Empty);
        MostrarLineas();
        ConsultarCaja();
    }

    private void tabContenido_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (tabContenido.SelectedTab == tabVentas)
        {
            CargarVentas();
        }
        else
        {
            ConsultarCaja();
        }
    }

    private void btnAbrirCaja_Click(object? sender, EventArgs e) => AbrirCaja();

    private void txtBuscar_TextChanged(object? sender, EventArgs e)
    {
        // Espera un cuarto de segundo: el lector de códigos escribe todas las cifras seguidas
        tmrBusqueda.Stop();
        tmrBusqueda.Start();
    }

    private void tmrBusqueda_Tick(object? sender, EventArgs e)
    {
        tmrBusqueda.Stop();
        string texto = txtBuscar.Text.Trim();
        // Si la lista ya muestra este texto no se repite: repetirla borraría el aviso de stock bajo
        if (texto != (string?)dgvResultados.Tag)
        {
            MostrarResultados(texto);
        }
    }

    private void dgvResultados_CellDoubleClick(object? sender, DataGridViewCellEventArgs e) => AgregarElegido();

    private void rdoEfectivo_CheckedChanged(object? sender, EventArgs e)
    {
        pnlEfectivo.Visible = rdoEfectivo.Checked;
        pnlTransferencia.Visible = !rdoEfectivo.Checked;
        CalcularCambio();
    }

    private void nudRecibido_ValueChanged(object? sender, EventArgs e) => CalcularCambio();

    private void btnConfirmar_Click(object? sender, EventArgs e) => ConfirmarVenta();

    private void btnAbrirPaquete_Click(object? sender, EventArgs e) => AbrirPaquete();

    private void btnAnotar_Click(object? sender, EventArgs e) => AnotarSolicitud();

    private void btnVerTicket_Click(object? sender, EventArgs e)
    {
        if (Tablas.Elegido<Venta>(dgvVentas) is Venta venta)
        {
            Dialogos.Intentar(() => MostrarTicket(_ventaService.ObtenerTicket(venta.IdVenta)));
        }
    }

    private void btnAnular_Click(object? sender, EventArgs e) => AnularVenta();

    private bool AtenderAtajo(Keys tecla)
    {
        switch (tecla)
        {
            case Keys.F2:
                txtBuscar.Focus();
                txtBuscar.SelectAll();
                return true;
            case Keys.F4:
                _ = rdoEfectivo.Checked ? nudRecibido.Focus() : chkConfirmada.Focus();
                return true;
            case Keys.F8:
                (rdoEfectivo.Checked ? rdoTransferencia : rdoEfectivo).Checked = true;
                return true;
            case Keys.F9:
                ConfirmarVenta();
                return true;
            default:
                return false;
        }
    }

    private bool AtenderTeclaDeBusqueda(Keys tecla)
    {
        bool vacia = txtBuscar.Text.Length == 0;
        switch (tecla)
        {
            case Keys.Enter:
                BuscarProducto(txtBuscar.Text.Trim());
                return true;
            case Keys.Escape:
                txtBuscar.Clear();
                return true;
            case Keys.Down or Keys.Up:
                Tablas.Mover(vacia ? dgvLineas : dgvResultados, tecla == Keys.Down ? 1 : -1);
                return true;
            case Keys.Add or Keys.Oemplus when vacia:
                CambiarCantidad(1);
                return true;
            case Keys.Subtract or Keys.OemMinus when vacia:
                CambiarCantidad(-1);
                return true;
            case Keys.Delete when vacia:
                QuitarLinea();
                return true;
            default:
                return false;
        }
    }

    private void ConsultarCaja() => Dialogos.Intentar(() =>
    {
        CajaAbiertaDTO? caja = _cajaService.ConsultarCajaAbierta();
        bool deAyer = caja?.DeUnDiaAnterior == true;
        pnlVenta.Visible = caja is not null && !deAyer;
        pnlSinCaja.Visible = !pnlVenta.Visible;
        btnAbrirCaja.Visible = !deAyer;
        lblSinCaja.Text = !deAyer ? "Abra la caja para vender"
            : $"Falta cerrar la caja del {caja!.FechaApertura:dd/MM/yyyy}"
                + (_administrador ? ". Use la opción Cerrar caja." : "; avise al Administrador");
        if (caja is not null)
        {
            lblCaja.Text = $"Caja abierta desde las {caja.FechaApertura:HH:mm}\n"
                + $"Efectivo en caja: {caja.EfectivoAcumulado:C2}";
        }
        if (pnlVenta.Visible)
        {
            txtBuscar.Select();
        }
    });

    private void AbrirCaja()
    {
        if (Dialogos.PedirNumero("Abrir la caja", "¿Con cuánto dinero empieza la caja?", 2, 0m) is decimal monto)
        {
            Dialogos.Intentar(() => _cajaService.AbrirCaja(monto));
            ConsultarCaja();
        }
    }

    private void BuscarProducto(string texto)
    {
        tmrBusqueda.Stop();
        if (texto.Length == 0)
        {
            return;
        }
        Dialogos.Intentar(() =>
        {
            if (_catalogoService.BuscarPorCodigo(texto) is ProductoCajaDTO producto)
            {
                AgregarLinea(producto, 1);
                return;
            }
            // Si la lista ya muestra este texto, Enter agrega la fila elegida; si no, primero la muestra
            if (texto != (string?)dgvResultados.Tag)
            {
                MostrarResultados(texto);
            }
            AgregarElegido();
        });
    }

    private void MostrarResultados(string texto) => Dialogos.Intentar(() =>
    {
        dgvResultados.Tag = texto;
        List<ProductoCajaDTO> productos = texto.Length == 0 ? [] : _catalogoService.BuscarPorNombre(texto);
        Tablas.Mostrar(dgvResultados, productos,
            new("Producto", 50, p => p.NombreProducto),
            new("Precio", 16, p => p.PrecioVenta),
            new("Stock", 12, p => p.Stock),
            new("", 34, DescribirProducto));
        Tablas.Elegir(dgvResultados, 0);
        lblAviso.Text = texto.Length > 0 && productos.Count == 0
            ? "No se encontró. Si el cliente lo pidió, use Anotar solicitado." : "";
    });

    private static string DescribirProducto(ProductoCajaDTO producto)
    {
        string estado = producto.Stock == 0 ? "Agotado" : producto.StockBajo ? "Stock bajo" : "";
        return producto.IdProductoPaquete is null ? estado : estado.Length == 0 ? "Suelto" : $"Suelto · {estado}";
    }

    private void AgregarElegido()
    {
        if (Tablas.Elegido<ProductoCajaDTO>(dgvResultados) is ProductoCajaDTO producto)
        {
            AgregarLinea(producto, 1);
        }
    }

    private void AgregarLinea(ProductoCajaDTO producto, int cantidad)
    {
        LineaDeVenta? linea = _lineas.Find(l => l.Producto.IdProducto == producto.IdProducto);
        int total = (linea?.Cantidad ?? 0) + cantidad;
        if (total > producto.Stock)
        {
            if (producto.StockPaquete > 0 && OfrecerPaquete(producto) is List<StockBajoDTO> bajo)
            {
                AgregarLinea(_catalogoService.BuscarPorCodigo(producto.CodigoBarras)!, cantidad);
                lblAviso.Text = bajo.Count > 0 ? StockBajoDTO.Describir(bajo) : lblAviso.Text;
                return;
            }
            lblAviso.Text = AvisarStock(producto);
            txtBuscar.SelectAll();
            return;
        }

        if (linea is not null)
        {
            _lineas.Remove(linea);
        }
        _lineas.Add(new LineaDeVenta(producto) { Cantidad = total });
        txtBuscar.Clear();
        MostrarResultados("");
        MostrarLineas();
        Tablas.Elegir(dgvLineas, _lineas.Count - 1);
        lblAviso.Text = producto.StockBajo ? $"Stock bajo: quedan {producto.Stock} de {producto.NombreProducto}." : "";
        txtBuscar.Focus();
    }

    private static string AvisarStock(ProductoCajaDTO producto) => producto.Stock switch
    {
        0 => $"Se agotó {producto.NombreProducto}",
        1 => $"Solo hay 1 unidad de {producto.NombreProducto}",
        _ => $"Solo hay {producto.Stock} unidades de {producto.NombreProducto}"
    };

    // Nulo si no se abrió el paquete; si se abrió, la lista dice si quedó en su stock mínimo
    private List<StockBajoDTO>? OfrecerPaquete(ProductoCajaDTO producto)
    {
        List<StockBajoDTO>? bajo = null;
        if (Dialogos.Confirmar($"{AvisarStock(producto)}. ¿Abrir un paquete de {producto.UnidadesPorPaquete}?"))
        {
            Dialogos.Intentar(() => bajo = _inventarioService.AbrirPaquete(producto.IdProducto, 1));
        }
        return bajo;
    }

    private void CambiarCantidad(int cambio)
    {
        if (Tablas.Elegido<LineaDeVenta>(dgvLineas) is not LineaDeVenta linea || linea.Cantidad + cambio < 1)
        {
            return;
        }
        if (linea.Cantidad + cambio > linea.Producto.Stock)
        {
            lblAviso.Text = AvisarStock(linea.Producto);
            return;
        }
        linea.Cantidad += cambio;
        lblAviso.Text = "";
        MostrarLineas();
    }

    private void QuitarLinea()
    {
        if (Tablas.Elegido<LineaDeVenta>(dgvLineas) is LineaDeVenta linea)
        {
            _lineas.Remove(linea);
            MostrarLineas();
        }
    }

    private void MostrarLineas()
    {
        Tablas.Mostrar(dgvLineas, _lineas,
            new("Producto", 50, l => l.Producto.NombreProducto),
            new("Cantidad", 16, l => l.Cantidad),
            new("Precio", 16, l => l.Producto.PrecioVenta),
            new("Subtotal", 18, l => l.Subtotal));
        lblTotal.Text = $"{_lineas.Sum(l => l.Subtotal):C2}";
        btnConfirmar.Enabled = _lineas.Count > 0;
        CalcularCambio();
    }

    private void CalcularCambio()
    {
        decimal cambio = nudRecibido.Value - _lineas.Sum(l => l.Subtotal);
        lblCambio.Text = _lineas.Count == 0 || nudRecibido.Value == 0m ? ""
            : cambio < 0m ? $"Falta {-cambio:C2}" : $"Cambio {cambio:C2}";
        lblCambio.ForeColor = cambio < 0m ? Estilo.Error : Estilo.Texto;
    }

    private void ConfirmarVenta()
    {
        // Al deshabilitar el botón, una segunda pulsación de F9 no registra la venta dos veces
        if (!btnConfirmar.Enabled)
        {
            return;
        }
        btnConfirmar.Enabled = false;
        TicketDTO? ticket = null;
        Dialogos.Intentar(() => ticket = _ventaService.ConfirmarVenta(new DatosVentaDTO
        {
            FormaPago = rdoEfectivo.Checked ? FormaPago.EFECTIVO : FormaPago.TRANSFERENCIA,
            MontoRecibido = rdoEfectivo.Checked ? nudRecibido.Value : null,
            TransferenciaConfirmada = chkConfirmada.Checked,
            ReferenciaTransferencia = txtReferencia.Text,
            Lineas = [.. _lineas.Select(l => new LineaVentaDTO
            {
                IdProducto = l.Producto.IdProducto,
                Cantidad = l.Cantidad
            })]
        }));
        if (ticket is not null)
        {
            VaciarVenta();
            MostrarTicket(ticket);
            lblAviso.Text = StockBajoDTO.Describir(ticket.StockBajo);
        }
        ConsultarCaja();
        btnConfirmar.Enabled = _lineas.Count > 0;
    }

    private void VaciarVenta()
    {
        _lineas.Clear();
        nudRecibido.Value = 0m;
        rdoEfectivo.Checked = true;
        chkConfirmada.Checked = false;
        txtReferencia.Clear();
        txtBuscar.Clear();
        lblAviso.Text = "";
        MostrarLineas();
    }

    private static void MostrarTicket(TicketDTO ticket)
    {
        using var ventana = new FrmTicket(ticket);
        ventana.ShowDialog();
    }

    private void CargarVentas() => Dialogos.Intentar(() => Tablas.Mostrar(dgvVentas, _ventaService.ListarVentasDeCaja(),
        new("N.º", 10, v => v.IdVenta),
        new("Fecha", 24, v => v.FechaVenta),
        new("Cajero", 30, v => v.UsuarioVenta.NombreCompleto),
        new("Pago", 20, v => v.FormaPago == FormaPago.EFECTIVO ? "Efectivo" : "Transferencia"),
        new("Total", 16, v => v.TotalVenta),
        new("Estado", 36, v => v.EstadoVenta == EstadoVenta.ANULADA ? $"Anulada: {v.MotivoAnulacion}" : "Confirmada")));

    private void AnularVenta()
    {
        if (Tablas.Elegido<Venta>(dgvVentas) is Venta venta
            && Dialogos.PedirMotivo($"Motivo para anular la venta {venta.IdVenta}") is string motivo
            && Dialogos.Confirmar($"¿Anular la venta {venta.IdVenta} por {venta.TotalVenta:C2}? Se repondrá el stock."))
        {
            Dialogos.Intentar(() => _ventaService.AnularVenta(venta.IdVenta, motivo));
            CargarVentas();
        }
    }

    private void AbrirPaquete()
    {
        List<StockBajoDTO> bajo = [];
        using var ventana = new FrmBuscarProducto(_catalogoService, true);
        if (ventana.ShowDialog(this) == DialogResult.OK && ventana.Elegido is ProductoCajaDTO suelto
            && Dialogos.PedirNumero("Abrir paquetes", $"Paquetes de {suelto.UnidadesPorPaquete} que se abren para "
                + $"{suelto.NombreProducto} (hay {suelto.StockPaquete})", 0, 1m) is decimal paquetes
            && Dialogos.Intentar(() => bajo = _inventarioService.AbrirPaquete(suelto.IdProducto, (int)paquetes)))
        {
            // Las líneas guardan el stock que había al agregarlas: se vuelve a leer para poder vender más
            ActualizarLinea(suelto);
            lblAviso.Text = $"Se sumaron {paquetes * suelto.UnidadesPorPaquete:0} de {suelto.NombreProducto}. "
                + StockBajoDTO.Describir(bajo);
        }
        txtBuscar.Focus();
    }

    private void ActualizarLinea(ProductoCajaDTO producto) => Dialogos.Intentar(() =>
    {
        int indice = _lineas.FindIndex(l => l.Producto.IdProducto == producto.IdProducto);
        if (indice >= 0 && _catalogoService.BuscarPorCodigo(producto.CodigoBarras) is ProductoCajaDTO nuevo)
        {
            _lineas[indice] = new LineaDeVenta(nuevo) { Cantidad = _lineas[indice].Cantidad };
            MostrarLineas();
        }
    });

    private void AnotarSolicitud()
    {
        // Solo se vincula al catálogo si el producto está agotado; si no, se anota lo que escribió el cajero
        ProductoCajaDTO? agotado = Tablas.Elegido<ProductoCajaDTO>(dgvResultados) is { Stock: 0 } p ? p : null;
        string descripcion = agotado?.NombreProducto ?? txtBuscar.Text.Trim();
        if (descripcion.Length == 0)
        {
            Dialogos.Avisar("Escriba en la búsqueda el producto que pidió el cliente.");
        }
        else if (Dialogos.Confirmar($"¿Anotar «{descripcion}» como producto solicitado?")
            && Dialogos.Intentar(() => _inventarioService.AnotarSolicitud(agotado?.IdProducto, descripcion)))
        {
            txtBuscar.Clear();
        }
        txtBuscar.Focus();
    }
}
