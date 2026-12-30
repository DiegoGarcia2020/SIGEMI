using SIGEMI.Entidades;
using SIGEMI.Entidades.DTO;
using SIGEMI.Negocio;

namespace SIGEMI;

/// <summary>Proveedores, ingresos, bajas, paquetes, solicitados y stock bajo (módulo 14.5, RF-09 a RF-15).</summary>
public partial class FrmInventario : Form
{
    private readonly InventarioService _inventarioService;
    private readonly CatalogoService _catalogoService;
    private readonly List<LineaIngresoDTO> _lineas = [];
    private readonly Dictionary<int, string> _nombres = [];
    private ProductoCajaDTO? _productoIngreso;
    private ProductoCajaDTO? _productoBaja;
    private ProductoCajaDTO? _productoSuelto;
    private Proveedor? _proveedor;

    public FrmInventario(SesionActual sesion, PestanaInventario pestana = PestanaInventario.Ingreso)
    {
        InitializeComponent();
        Estilo.Aplicar(this, btnRegistrar, btnBaja, btnAbrirPaquete, btnGuardarProveedor, btnAnotar);
        foreach (Label titulo in new[] { lblTituloBaja, lblTituloPaquete, lblProveedorEdicion, lblSuma })
        {
            Estilo.Tamano(titulo, 12F);
        }
        dtpDesde.Value = DateTime.Today.AddDays(-30);
        dtpFecha.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);
        _inventarioService = new InventarioService(sesion);
        _catalogoService = new CatalogoService(sesion);
        CargarProveedores();
        MostrarLineas();
        tabContenido.SelectedIndex = (int)pestana;
    }

    private void tabContenido_SelectedIndexChanged(object? sender, EventArgs e) => Dialogos.Intentar(() =>
    {
        switch ((PestanaInventario)tabContenido.SelectedIndex)
        {
            case PestanaInventario.Facturas:
                CargarIngresos();
                break;
            case PestanaInventario.Solicitados:
                CargarSolicitudes();
                break;
            case PestanaInventario.StockBajo:
                CargarStockBajo();
                break;
        }
    });

    private void btnElegirProducto_Click(object? sender, EventArgs e)
    {
        _productoIngreso = ElegirProducto(lblProducto, false);
        nudCantidad.Focus();
    }

    private void btnAgregar_Click(object? sender, EventArgs e) => AgregarLinea();

    private void btnQuitar_Click(object? sender, EventArgs e)
    {
        if (Tablas.Elegido<LineaIngresoDTO>(dgvLineas) is LineaIngresoDTO linea)
        {
            _lineas.Remove(linea);
            MostrarLineas();
        }
    }

    private void btnRegistrar_Click(object? sender, EventArgs e) => RegistrarIngreso();

    private void btnConsultar_Click(object? sender, EventArgs e) => Dialogos.Intentar(CargarIngresos);

    private void btnAnular_Click(object? sender, EventArgs e) => AnularIngreso();

    private void btnProductoBaja_Click(object? sender, EventArgs e) =>
        _productoBaja = ElegirProducto(lblProductoBaja, false);

    private void btnBaja_Click(object? sender, EventArgs e) => RegistrarBaja();

    private void btnProductoSuelto_Click(object? sender, EventArgs e) =>
        _productoSuelto = ElegirProducto(lblProductoSuelto, true);

    private void btnAbrirPaquete_Click(object? sender, EventArgs e) => AbrirPaquete();

    private void btnAnotar_Click(object? sender, EventArgs e) => AnotarSolicitud();

    private void btnAtender_Click(object? sender, EventArgs e) => AtenderSolicitud();

    private void dgvProveedores_SelectionChanged(object? sender, EventArgs e) =>
        EditarProveedor(Tablas.Elegido<Proveedor>(dgvProveedores));

    private void btnGuardarProveedor_Click(object? sender, EventArgs e) => GuardarProveedor();

    private void btnNuevoProveedor_Click(object? sender, EventArgs e)
    {
        Tablas.Quitar(dgvProveedores);
        EditarProveedor(null);
        txtNombreProveedor.Focus();
    }

    private void btnDesactivarProveedor_Click(object? sender, EventArgs e) => DesactivarProveedor();

    private ProductoCajaDTO? ElegirProducto(Label etiqueta, bool soloSueltos)
    {
        using var ventana = new FrmBuscarProducto(_catalogoService, soloSueltos);
        ProductoCajaDTO? producto = ventana.ShowDialog(this) == DialogResult.OK ? ventana.Elegido : null;
        etiqueta.Text = producto switch
        {
            null => "Ningún producto elegido",
            { StockPaquete: int paquetes } => $"{producto.NombreProducto}\nStock: {producto.Stock} · Paquetes de "
                + $"{producto.UnidadesPorPaquete}: {paquetes}",
            _ => $"{producto.NombreProducto}\nStock: {producto.Stock} · Precio: {producto.PrecioVenta:C2}"
        };
        return producto;
    }

    private void AgregarLinea()
    {
        if (_productoIngreso is not ProductoCajaDTO producto)
        {
            Dialogos.Avisar("Elija un producto.");
            return;
        }
        if (_lineas.Exists(l => l.IdProducto == producto.IdProducto))
        {
            Dialogos.Avisar("Ese producto ya está en la factura. Quite la línea para corregirla.");
            return;
        }
        // RN-02: se avisa, pero no se impide registrar la compra
        if (nudCosto.Value >= producto.PrecioVenta && !Dialogos.Confirmar(
            $"El costo {nudCosto.Value:C2} iguala o supera el precio de venta {producto.PrecioVenta:C2}. ¿Agregarlo?"))
        {
            return;
        }

        _nombres[producto.IdProducto] = producto.NombreProducto;
        _lineas.Add(new LineaIngresoDTO
        {
            IdProducto = producto.IdProducto,
            Cantidad = (int)nudCantidad.Value,
            CostoUnitario = nudCosto.Value
        });
        _productoIngreso = null;
        lblProducto.Text = "Ningún producto elegido";
        nudCantidad.Value = 1;
        nudCosto.Value = 0m;
        MostrarLineas();
        btnElegirProducto.Focus();
    }

    private void MostrarLineas()
    {
        Tablas.Mostrar(dgvLineas, _lineas,
            new("Producto", 50, l => _nombres[l.IdProducto]),
            new("Cantidad", 15, l => l.Cantidad),
            new("Costo unitario", 18, l => l.CostoUnitario),
            new("Subtotal", 18, l => l.Cantidad * l.CostoUnitario));
        lblSuma.Text = $"Suma de los productos: {_lineas.Sum(l => l.Cantidad * l.CostoUnitario):C2}";
    }

    private void RegistrarIngreso()
    {
        decimal suma = _lineas.Sum(l => l.Cantidad * l.CostoUnitario);
        if (_lineas.Count > 0 && suma != nudTotal.Value && !Dialogos.Confirmar(
            $"El total de la factura es {nudTotal.Value:C2} y los productos suman {suma:C2}. ¿Registrarla así?"))
        {
            return;
        }
        Dialogos.Intentar(() =>
        {
            _inventarioService.RegistrarIngreso(new DatosIngresoDTO
            {
                IdProveedor = (cboProveedor.SelectedItem as Proveedor)?.IdProveedor ?? 0,
                NumeroFactura = txtFactura.Text,
                FechaFactura = DateOnly.FromDateTime(dtpFecha.Value),
                TotalIngreso = nudTotal.Value,
                Lineas = _lineas
            });
            _lineas.Clear();
            txtFactura.Clear();
            nudTotal.Value = 0m;
            MostrarLineas();
            Dialogos.Informar("La factura se registró y el stock se actualizó.");
        });
    }

    private void CargarIngresos() => Tablas.Mostrar(dgvIngresos,
        _inventarioService.ListarIngresos(DateOnly.FromDateTime(dtpDesde.Value), DateOnly.FromDateTime(dtpHasta.Value)),
        new("Registrada", 24, i => i.FechaRegistro),
        new("Proveedor", 36, i => i.Proveedor.NombreProveedor),
        new("Factura", 22, i => i.NumeroFactura),
        new("Fecha", 18, i => i.FechaFactura),
        new("Total", 16, i => i.TotalIngreso),
        new("Estado", 36,
            i => i.EstadoIngreso == EstadoIngreso.ANULADO ? $"Anulada: {i.MotivoAnulacion}" : "Registrada"));

    private void AnularIngreso()
    {
        if (Tablas.Elegido<Ingreso>(dgvIngresos) is Ingreso ingreso
            && Dialogos.PedirMotivo($"Motivo para anular la factura {ingreso.NumeroFactura}") is string motivo
            && Dialogos.Confirmar($"¿Anular la factura {ingreso.NumeroFactura}? Se restará su stock."))
        {
            Dialogos.Intentar(() =>
            {
                List<StockBajoDTO> bajo = _inventarioService.AnularIngreso(ingreso.IdIngreso, motivo);
                CargarIngresos();
                if (bajo.Count > 0)
                {
                    Dialogos.Avisar(StockBajoDTO.Describir(bajo));
                }
            });
        }
    }

    private void RegistrarBaja()
    {
        if (_productoBaja is not ProductoCajaDTO producto)
        {
            Dialogos.Avisar("Elija un producto.");
            return;
        }
        int cantidad = (int)nudCantidadBaja.Value;
        List<StockBajoDTO> bajo = [];
        if (Dialogos.Confirmar($"¿Dar de baja {cantidad} de {producto.NombreProducto}?") && Dialogos.Intentar(
            () => bajo = _inventarioService.RegistrarBaja(producto.IdProducto, cantidad, txtMotivoBaja.Text)))
        {
            _productoBaja = null;
            lblProductoBaja.Text = $"Se dieron de baja {cantidad} de {producto.NombreProducto}.\n"
                + StockBajoDTO.Describir(bajo);
            nudCantidadBaja.Value = 1;
            txtMotivoBaja.Clear();
        }
    }

    private void AbrirPaquete()
    {
        if (_productoSuelto is not ProductoCajaDTO producto)
        {
            Dialogos.Avisar("Elija un producto suelto.");
            return;
        }
        int paquetes = (int)nudPaquetes.Value;
        List<StockBajoDTO> bajo = [];
        if (Dialogos.Intentar(() => bajo = _inventarioService.AbrirPaquete(producto.IdProducto, paquetes)))
        {
            _productoSuelto = null;
            lblProductoSuelto.Text =
                $"Se sumaron {paquetes * producto.UnidadesPorPaquete} de {producto.NombreProducto}.\n"
                + StockBajoDTO.Describir(bajo);
            nudPaquetes.Value = 1;
        }
    }

    private void AnotarSolicitud() => Dialogos.Intentar(() =>
    {
        _inventarioService.AnotarSolicitud(null, txtSolicitud.Text);
        txtSolicitud.Clear();
        CargarSolicitudes();
    });

    private void AtenderSolicitud()
    {
        if (Tablas.Elegido<ProductoSolicitado>(dgvSolicitudes) is ProductoSolicitado solicitud)
        {
            Dialogos.Intentar(() =>
            {
                _inventarioService.AtenderSolicitud(solicitud.IdSolicitud);
                CargarSolicitudes();
            });
        }
    }

    private void CargarSolicitudes() => Tablas.Mostrar(dgvSolicitudes, _inventarioService.ListarSolicitudesPendientes(),
        new("Producto", 50, s => s.DescripcionProducto),
        new("Solicitudes", 15, s => s.NumeroSolicitudes),
        new("Primera vez", 22, s => s.FechaPrimeraSolicitud),
        new("Última vez", 22, s => s.FechaUltimaSolicitud));

    private void CargarStockBajo() => Tablas.Mostrar(dgvStockBajo, _inventarioService.ListarStockBajo(),
        new("Producto", 60, p => p.NombreProducto),
        new("Stock", 15, p => p.Stock),
        new("Stock mínimo", 15, p => p.StockMinimo));

    private void CargarProveedores()
    {
        List<Proveedor> proveedores = _inventarioService.ListarProveedores();
        Tablas.Mostrar(dgvProveedores, proveedores,
            new("Proveedor", 50, p => p.NombreProveedor),
            new("Teléfono", 25, p => p.Telefono),
            new("RUC", 25, p => p.Ruc));
        cboProveedor.DisplayMember = nameof(Proveedor.NombreProveedor);
        cboProveedor.DataSource = proveedores;
        cboProveedor.SelectedIndex = -1;
        Tablas.Quitar(dgvProveedores);
        EditarProveedor(null);
    }

    private void EditarProveedor(Proveedor? proveedor)
    {
        _proveedor = proveedor;
        lblProveedorEdicion.Text = proveedor is null ? "Proveedor nuevo" : "Editar proveedor";
        txtNombreProveedor.Text = proveedor?.NombreProveedor;
        txtTelefono.Text = proveedor?.Telefono;
        txtRuc.Text = proveedor?.Ruc;
        btnDesactivarProveedor.Enabled = proveedor is not null;
    }

    private void GuardarProveedor() => Dialogos.Intentar(() =>
    {
        _inventarioService.GuardarProveedor(new Proveedor
        {
            IdProveedor = _proveedor?.IdProveedor ?? 0,
            NombreProveedor = txtNombreProveedor.Text,
            Telefono = txtTelefono.Text,
            Ruc = txtRuc.Text
        });
        CargarProveedores();
    });

    private void DesactivarProveedor()
    {
        if (_proveedor is Proveedor proveedor && Dialogos.Confirmar($"¿Desactivar a {proveedor.NombreProveedor}?"))
        {
            Dialogos.Intentar(() => _inventarioService.DesactivarProveedor(proveedor));
            Dialogos.Intentar(CargarProveedores);
        }
    }
}
