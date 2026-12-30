using SIGEMI.Entidades;
using SIGEMI.Entidades.DTO;
using SIGEMI.Negocio;

namespace SIGEMI;

/// <summary>Catálogo, precios y categorías (módulo 14.4, RF-05 a RF-08). El Cajero solo busca.</summary>
public partial class FrmProductos : Form
{
    private readonly CatalogoService _catalogoService;
    private readonly bool _administrador;
    private List<Producto> _productos = [];
    private Producto? _producto;
    private Categoria? _categoria;

    public FrmProductos(SesionActual sesion)
    {
        InitializeComponent();
        Estilo.Aplicar(this, btnGuardar, btnGuardarCategoria);
        Estilo.Tamano(lblEdicion, 12F);
        Estilo.Tamano(lblCategoriaEdicion, 12F);
        _catalogoService = new CatalogoService(sesion);
        _administrador = sesion.ExigirSesion().EsAdministrador();
        if (_administrador)
        {
            CargarCatalogo();
        }
        else
        {
            tabContenido.TabPages.Remove(tabCategorias);
            pnlEdicion.Visible = false;
            dgvProductos.Width = pnlEdicion.Right - dgvProductos.Left;
            Buscar();
        }
    }

    private void txtBuscar_TextChanged(object? sender, EventArgs e) => Buscar();

    private void dgvProductos_SelectionChanged(object? sender, EventArgs e) =>
        Editar(Tablas.Elegido<Producto>(dgvProductos));

    private void chkSuelto_CheckedChanged(object? sender, EventArgs e)
    {
        cboPaquete.Enabled = chkSuelto.Checked;
        nudUnidades.Enabled = chkSuelto.Checked;
    }

    private void btnGuardar_Click(object? sender, EventArgs e) => GuardarProducto();

    private void btnNuevo_Click(object? sender, EventArgs e)
    {
        Tablas.Quitar(dgvProductos);
        Editar(null);
        txtCodigo.Focus();
    }

    private void btnPrecio_Click(object? sender, EventArgs e) => CambiarPrecio();

    private void btnDesactivar_Click(object? sender, EventArgs e) => DesactivarProducto();

    private void dgvCategorias_SelectionChanged(object? sender, EventArgs e) =>
        EditarCategoria(Tablas.Elegido<Categoria>(dgvCategorias));

    private void btnGuardarCategoria_Click(object? sender, EventArgs e) => GuardarCategoria();

    private void btnNuevaCategoria_Click(object? sender, EventArgs e)
    {
        Tablas.Quitar(dgvCategorias);
        EditarCategoria(null);
        txtCategoria.Focus();
    }

    private void btnDesactivarCategoria_Click(object? sender, EventArgs e) => DesactivarCategoria();

    private void Buscar()
    {
        string texto = txtBuscar.Text.Trim();
        if (_administrador)
        {
            Tablas.Mostrar(dgvProductos, _productos.Where(p => Coincide(p, texto)),
                new("Código", 36, p => p.CodigoBarras),
                new("Producto", 44, p => p.NombreProducto),
                new("Costo", 16, p => p.Costo),
                new("Precio", 16, p => p.PrecioVenta),
                new("Stock", 12, p => p.Stock),
                new("Estado", 22, p => !p.Activo ? "Desactivado" : p.TieneStockBajo() ? "Stock bajo" : ""));
            return;
        }
        Dialogos.Intentar(() => Tablas.Mostrar(dgvProductos, _catalogoService.BuscarPorNombre(texto),
            new Columna<ProductoCajaDTO>("Código", 30, p => p.CodigoBarras),
            new Columna<ProductoCajaDTO>("Producto", 50, p => p.NombreProducto),
            new Columna<ProductoCajaDTO>("Precio", 16, p => p.PrecioVenta),
            new Columna<ProductoCajaDTO>("Stock", 14, p => p.Stock),
            new Columna<ProductoCajaDTO>("Estado", 22, p => p.StockBajo ? "Stock bajo" : "")));
    }

    private static bool Coincide(Producto producto, string texto) =>
        producto.CodigoBarras.Equals(texto, StringComparison.OrdinalIgnoreCase)
        || Thread.CurrentThread.CurrentCulture.CompareInfo.IndexOf(producto.NombreProducto, texto,
            System.Globalization.CompareOptions.IgnoreCase | System.Globalization.CompareOptions.IgnoreNonSpace) >= 0;

    private void CargarCatalogo()
    {
        List<Categoria> categorias = _catalogoService.ListarCategorias(true);
        _productos = _catalogoService.ListarProductos();
        Tablas.Mostrar(dgvCategorias, categorias,
            new("Categoría", 60, c => c.NombreCategoria),
            new("Estado", 25, c => c.Activo ? "Activa" : "Desactivada"));
        cboCategoria.DisplayMember = nameof(Categoria.NombreCategoria);
        cboCategoria.DataSource = categorias.Where(c => c.Activo).ToList();
        cboPaquete.DisplayMember = nameof(Producto.NombreProducto);
        cboPaquete.DataSource = _productos.Where(p => p.Activo && !p.EsSuelto()).ToList();
        Buscar();
        Tablas.Quitar(dgvProductos);
        Tablas.Quitar(dgvCategorias);
        Editar(null);
        EditarCategoria(null);
    }

    private void Editar(Producto? producto)
    {
        _producto = producto;
        lblEdicion.Text = producto is null ? "Producto nuevo" : "Editar producto";
        txtCodigo.Text = producto?.CodigoBarras;
        txtNombre.Text = producto?.NombreProducto;
        Elegir<Categoria>(cboCategoria, c => c.IdCategoria == producto?.Categoria.IdCategoria);
        nudCosto.Value = producto?.Costo ?? 0m;
        nudPrecio.Value = producto?.PrecioVenta ?? 0m;
        nudPrecio.Enabled = producto is null;
        nudStockMinimo.Value = producto?.StockMinimo ?? 5;
        lblStock.Text = producto is null ? "" : $"Stock actual\n{producto.Stock} unidades";
        chkSuelto.Checked = producto?.EsSuelto() == true;
        Elegir<Producto>(cboPaquete, p => p.IdProducto == producto?.ProductoPaquete?.IdProducto);
        nudUnidades.Value = producto?.UnidadesPorPaquete ?? 0;
        chkSuelto_CheckedChanged(null, EventArgs.Empty);
        btnPrecio.Enabled = producto is not null;
        btnDesactivar.Enabled = producto is not null;
        btnDesactivar.Text = producto?.Activo == false ? "Activar" : "Desactivar";
    }

    private static void Elegir<T>(ComboBox combo, Func<T, bool> condicion) =>
        combo.SelectedItem = combo.Items.Cast<T>().FirstOrDefault(condicion);

    private void GuardarProducto()
    {
        if (!AceptaPrecio(nudPrecio.Value, nudCosto.Value))
        {
            return;
        }
        Dialogos.Intentar(() =>
        {
            _catalogoService.GuardarProducto(new Producto
            {
                IdProducto = _producto?.IdProducto ?? 0,
                CodigoBarras = txtCodigo.Text,
                NombreProducto = txtNombre.Text,
                Categoria = cboCategoria.SelectedItem as Categoria ?? _producto?.Categoria ?? new Categoria(),
                Costo = nudCosto.Value,
                PrecioVenta = nudPrecio.Value,
                StockMinimo = (int)nudStockMinimo.Value,
                ProductoPaquete = chkSuelto.Checked ? cboPaquete.SelectedItem as Producto : null,
                UnidadesPorPaquete = chkSuelto.Checked ? (int)nudUnidades.Value : null,
                Activo = _producto?.Activo ?? true
            });
            CargarCatalogo();
        });
    }

    private void CambiarPrecio()
    {
        if (_producto is Producto producto
            && Dialogos.PedirNumero("Cambiar precio", $"Precio nuevo de {producto.NombreProducto}", 2,
                producto.PrecioVenta)
                is decimal precio
            && AceptaPrecio(precio, producto.Costo))
        {
            Dialogos.Intentar(() =>
            {
                _catalogoService.CambiarPrecio(producto.IdProducto, precio);
                CargarCatalogo();
            });
        }
    }

    // RF-08 y RN-02: un precio igual o menor al costo se avisa, pero se puede aceptar
    private static bool AceptaPrecio(decimal precio, decimal costo) => precio <= 0m || precio > costo
        || Dialogos.Confirmar($"El precio {precio:C2} es igual o menor al costo {costo:C2}. ¿Guardar de todos modos?");

    private void DesactivarProducto()
    {
        if (_producto is not Producto producto)
        {
            return;
        }
        if (!producto.Activo)
        {
            producto.Activo = true;
            Dialogos.Intentar(() => _catalogoService.GuardarProducto(producto));
            Dialogos.Intentar(CargarCatalogo);
        }
        else if (Dialogos.Confirmar($"¿Desactivar {producto.NombreProducto}? No se podrá vender."))
        {
            Dialogos.Intentar(() =>
            {
                _catalogoService.DesactivarProducto(producto.IdProducto);
                CargarCatalogo();
            });
        }
    }

    private void EditarCategoria(Categoria? categoria)
    {
        _categoria = categoria;
        lblCategoriaEdicion.Text = categoria is null ? "Categoría nueva" : "Editar categoría";
        txtCategoria.Text = categoria?.NombreCategoria;
        btnDesactivarCategoria.Enabled = categoria is not null;
        btnDesactivarCategoria.Text = categoria?.Activo == false ? "Activar" : "Desactivar";
    }

    private void GuardarCategoria() => Dialogos.Intentar(() =>
    {
        _catalogoService.GuardarCategoria(new Categoria
        {
            IdCategoria = _categoria?.IdCategoria ?? 0,
            NombreCategoria = txtCategoria.Text,
            Activo = _categoria?.Activo ?? true
        });
        CargarCatalogo();
    });

    private void DesactivarCategoria()
    {
        if (_categoria is not Categoria categoria
            || (categoria.Activo && !Dialogos.Confirmar($"¿Desactivar la categoría {categoria.NombreCategoria}?")))
        {
            return;
        }
        Dialogos.Intentar(() =>
        {
            if (categoria.Activo)
            {
                _catalogoService.DesactivarCategoria(categoria);
            }
            else
            {
                categoria.Activo = true;
                _catalogoService.GuardarCategoria(categoria);
            }
        });
        Dialogos.Intentar(CargarCatalogo);
    }
}
