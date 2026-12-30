using System.Data;
using Microsoft.Data.SqlClient;
using SIGEMI.Entidades;

namespace SIGEMI.Datos;

/// <summary>Bajas y aperturas de paquete (D5). Sus operaciones usan siempre la conexión del servicio.</summary>
public class MovimientoDAO
{
    public void Insertar(MovimientoInventario movimiento, SqlTransaction tx)
    {
        const string Sql = """
            INSERT INTO dbo.movimiento_inventario (id_producto, id_usuario, tipo_movimiento, cantidad,
                                                   stock_resultante, motivo)
            VALUES (@id_producto, @id_usuario, @tipo_movimiento, @cantidad, @stock_resultante, @motivo);
            """;
        using var comando = new SqlCommand(Sql, tx.Connection, tx);
        comando.Agregar("@id_producto", SqlDbType.Int, movimiento.Producto.IdProducto);
        comando.Agregar("@id_usuario", SqlDbType.Int, movimiento.Usuario.IdUsuario);
        comando.Agregar("@tipo_movimiento", SqlDbType.VarChar, movimiento.TipoMovimiento.ToString());
        comando.Agregar("@cantidad", SqlDbType.Int, movimiento.Cantidad);
        comando.Agregar("@stock_resultante", SqlDbType.Int, movimiento.StockResultante);
        comando.Agregar("@motivo", SqlDbType.NVarChar, movimiento.Motivo);
        comando.ExecuteNonQuery();
    }
}
