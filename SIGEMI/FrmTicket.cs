using SIGEMI.Entidades;
using SIGEMI.Entidades.DTO;

namespace SIGEMI;

/// <summary>Ticket de una venta, sin valor tributario (RF-20, RN-12).</summary>
public partial class FrmTicket : Form
{
    public FrmTicket(TicketDTO ticket)
    {
        InitializeComponent();
        Estilo.Aplicar(this, btnCerrar);
        Estilo.Titulo(lblLocal);
        Estilo.Tamano(lblTotal, 14F);
        Estilo.Etiqueta(lblCambio, 22F);
        bool efectivo = ticket.FormaPago == FormaPago.EFECTIVO;
        lblLocal.Text = ticket.NombreLocal;
        lblDatos.Text = $"Venta N.º {ticket.IdVenta} · {ticket.FechaVenta:dd/MM/yyyy HH:mm}\nAtendió: {ticket.Cajero}";
        lblTotal.Text = $"Total: {ticket.TotalVenta:C2}";
        lblPago.Text = efectivo ? $"Efectivo recibido: {ticket.MontoRecibido:C2}" : "Pago por transferencia";
        lblCambio.Text = efectivo ? $"Cambio: {ticket.Cambio:C2}" : "Sin cambio";
        Tablas.Mostrar(dgvLineas, ticket.Lineas,
            new("Producto", 50, l => l.NombreProducto),
            new("Cant.", 14, l => l.Cantidad),
            new("Precio", 20, l => l.PrecioUnitario),
            new("Subtotal", 22, l => l.Subtotal));
        dgvLineas.TabStop = false;
    }
}
