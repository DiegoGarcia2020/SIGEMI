using SIGEMI.Entidades;

namespace SIGEMI.Pruebas;

[TestClass]
public class EntidadesPruebas
{
    [TestMethod]
    public void VerificarContrasena_Correcta_DevuelveVerdadero()
    {
        var usuario = new Usuario();
        usuario.EstablecerContrasena("Clave2026");

        Assert.IsTrue(usuario.VerificarContrasena("Clave2026"));
        Assert.IsFalse(usuario.VerificarContrasena("clave2026"));
        Assert.DoesNotContain("Clave2026", usuario.ContrasenaHash);
    }

    [TestMethod]
    [DataRow("1234567")]
    [DataRow("         ")]
    [DataRow("ññññññññññññññññññññññññññññññññññññññ")]
    public void EstablecerContrasena_LargoNoValido_LanzaReglaNegocio(string contrasena) =>
        Assert.ThrowsExactly<ReglaNegocioException>(() => new Usuario().EstablecerContrasena(contrasena));

    [TestMethod]
    public void ExigirStock_PideCuatroYHayTres_DiceCuantasHay()
    {
        var producto = new Producto { NombreProducto = "Cola", Stock = 3 };

        producto.ExigirStock(3);
        ReglaNegocioException error = Assert.ThrowsExactly<ReglaNegocioException>(() => producto.ExigirStock(4));
        Assert.StartsWith("Solo hay 3 unidades", error.Message);
    }

    [TestMethod]
    public void TieneStockBajo_IgualAlMinimo_DevuelveVerdadero()
    {
        Assert.IsTrue(new Producto { Stock = 5, StockMinimo = 5 }.TieneStockBajo());
        Assert.IsFalse(new Producto { Stock = 6, StockMinimo = 5 }.TieneStockBajo());
    }

    [TestMethod]
    public void EsDeUnDiaAnterior_CajaDeAyer_DevuelveVerdadero()
    {
        Assert.IsTrue(new Caja { FechaApertura = DateTime.Today.AddMinutes(-1) }.EsDeUnDiaAnterior());
        Assert.IsFalse(new Caja { FechaApertura = DateTime.Today }.EsDeUnDiaAnterior());
    }
}
