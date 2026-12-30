using SIGEMI.Entidades;

namespace SIGEMI.Pruebas;

/// <summary>Operaciones simultáneas: comprueban los bloqueos, que una simulación no puede probar (A13, E62).</summary>
[TestClass]
public class ConcurrenciaPruebas : PruebaConBase
{
    [TestMethod]
    public void ConfirmarVenta_VeinteALaVezConStockParaDiez_VendeSoloDiez()
    {
        int id = CrearProducto("Cola", 0.40m, 1m, 10);
        Cajas.AbrirCaja(0m);

        int rechazadas = Repetir(20, _ => Vender(id, 1, 1m));

        Assert.AreEqual(10, rechazadas);
        Assert.AreEqual(0, Stock(id));
        Assert.AreEqual(10, Contar("venta"));
    }

    [TestMethod]
    public void AnularVenta_DosALaVez_ReponeElStockUnaSolaVez()
    {
        int id = CrearProducto("Cola", 0.40m, 1m, 10);
        Cajas.AbrirCaja(0m);
        int venta = Vender(id, 2, 2m).IdVenta;

        Assert.AreEqual(1, Repetir(2, _ => Ventas.AnularVenta(venta, "Error")));
        Assert.AreEqual(10, Stock(id));
    }

    [TestMethod]
    public void CerrarCaja_MientrasSeVende_ElEsperadoIncluyeTodasLasVentas()
    {
        int id = CrearProducto("Cola", 0.40m, 1m, 500);
        for (int ronda = 0; ronda < 5; ronda++)
        {
            Cajas.AbrirCaja(0m);
            Repetir(16, i =>
            {
                if (i == 8)
                {
                    Cajas.CerrarCaja(0m);
                }
                else
                {
                    Vender(id, 1, 1m);
                }
            }, "Abra la caja para vender", "La caja no está abierta.");
        }

        Assert.AreEqual(0, BaseDePruebas.Consultar<int>("""
            SELECT COUNT(*) FROM dbo.caja c
             WHERE c.estado_caja <> 'CERRADA'
                OR c.efectivo_esperado <> (SELECT COALESCE(SUM(total_venta), 0)
                                                  FROM dbo.venta WHERE id_caja = c.id_caja);
            """));
        Assert.AreEqual(500 - Contar("venta"), Stock(id));
    }

    // Devuelve cuántas se rechazaron. Con mensajes, solo acepta esos: un interbloqueo hace fallar la prueba
    private static int Repetir(int veces, Action<int> operacion, params string[] mensajes)
    {
        int rechazadas = 0;
        Task[] tareas = [.. Enumerable.Range(0, veces).Select(i => Task.Factory.StartNew(() =>
        {
            try
            {
                operacion(i);
            }
            catch (ReglaNegocioException error) when (mensajes.Length == 0 || mensajes.Contains(error.Message))
            {
                Interlocked.Increment(ref rechazadas);
            }
        }, TaskCreationOptions.LongRunning))];
        Task.WaitAll(tareas);
        return rechazadas;
    }
}
