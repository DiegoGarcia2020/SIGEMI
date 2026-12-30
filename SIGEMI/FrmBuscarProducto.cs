using SIGEMI.Entidades.DTO;
using SIGEMI.Negocio;

namespace SIGEMI;

/// <summary>Ventana auxiliar para elegir un producto. Un código exacto, como el del lector, lo elige directo.</summary>
public partial class FrmBuscarProducto : Form
{
    private readonly CatalogoService _catalogoService;
    private readonly bool _soloSueltos;

    public FrmBuscarProducto(CatalogoService catalogoService, bool soloSueltos)
    {
        InitializeComponent();
        Estilo.Aplicar(this, btnElegir);
        _catalogoService = catalogoService;
        _soloSueltos = soloSueltos;
    }

    public ProductoCajaDTO? Elegido { get; private set; }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Down:
                Tablas.Mover(dgvProductos, 1);
                return true;
            case Keys.Up:
                Tablas.Mover(dgvProductos, -1);
                return true;
            case Keys.Enter when txtBuscar.Focused && txtBuscar.Text.Trim() != (string?)dgvProductos.Tag:
                Buscar();
                return true;
            case Keys.Enter when txtBuscar.Focused || dgvProductos.Focused:
                Elegir();
                return true;
            default:
                return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    private void btnBuscar_Click(object? sender, EventArgs e) => Buscar();

    private void btnElegir_Click(object? sender, EventArgs e) => Elegir();

    private void dgvProductos_CellDoubleClick(object? sender, DataGridViewCellEventArgs e) => Elegir();

    private void Buscar() => Dialogos.Intentar(() =>
    {
        string texto = txtBuscar.Text.Trim();
        ProductoCajaDTO? exacto = _catalogoService.BuscarPorCodigo(texto);
        if (exacto is not null && EsValido(exacto))
        {
            Elegido = exacto;
            DialogResult = DialogResult.OK;
            return;
        }
        // Tag recuerda la búsqueda: otro Enter con el mismo texto elige la fila
        dgvProductos.Tag = texto;
        Tablas.Mostrar(dgvProductos, _catalogoService.BuscarPorNombre(texto, _soloSueltos),
            new("Código", 26, p => p.CodigoBarras),
            new("Producto", 50, p => p.NombreProducto),
            new("Precio", 16, p => p.PrecioVenta),
            new("Stock", 14, p => p.Stock));
    });

    private void Elegir()
    {
        Elegido = Tablas.Elegido<ProductoCajaDTO>(dgvProductos);
        if (Elegido is not null)
        {
            DialogResult = DialogResult.OK;
        }
    }

    private bool EsValido(ProductoCajaDTO producto) => !_soloSueltos || producto.IdProductoPaquete is not null;
}
