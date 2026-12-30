using SIGEMI.Entidades.DTO;

namespace SIGEMI;

/// <summary>Ventana auxiliar para elegir el respaldo que se restaura (RF-29).</summary>
public partial class FrmRestaurar : Form
{
    private const decimal BytesPorMegabyte = 1024m * 1024m;

    public FrmRestaurar(List<RespaldoDTO> respaldos)
    {
        InitializeComponent();
        Estilo.Aplicar(this, btnRestaurar);
        Tablas.Mostrar(dgvRespaldos, respaldos,
            new("Fecha", 30, r => r.Fecha),
            new("Dónde está", 35, r => r.EnMemoriaUsb ? "Memoria USB" : "Esta computadora"),
            new("Tamaño", 20, r => $"{r.TamanoBytes / BytesPorMegabyte:N1} MB"));
        btnRestaurar.Enabled = respaldos.Count > 0;
    }

    public RespaldoDTO? Elegido => Tablas.Elegido<RespaldoDTO>(dgvRespaldos);

    private void btnRestaurar_Click(object? sender, EventArgs e) => DialogResult = DialogResult.OK;
}
