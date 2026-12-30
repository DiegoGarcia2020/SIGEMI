using System.Data;
using Microsoft.Data.SqlClient;
using SIGEMI.Entidades;

namespace SIGEMI.Datos;

/// <summary>Caja diaria (D7).</summary>
public class CajaDAO(ConexionBD conexion)
{
    private const string Columnas = """
        SELECT id_caja, id_usuario_apertura, fecha_apertura, monto_inicial, estado_caja, fecha_cierre,
               efectivo_esperado, efectivo_contado
          FROM dbo.caja
        """;

    private readonly ConexionBD _conexion = conexion;

    public Caja? ObtenerAbierta()
    {
        const string Sql = Columnas + " WHERE estado_caja = 'ABIERTA';";
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        using SqlDataReader lector = comando.ExecuteReader();
        return lector.Read() ? Leer(lector) : null;
    }

    /// <summary>Impide que la caja se cierre hasta que termine la transacción (A9).</summary>
    public Caja? BloquearAbierta(SqlTransaction tx)
    {
        // Primero se busca el id sin retener bloqueos y luego se bloquea la fila por su clave, como PA5.
        // Bloquear también el índice de la caja abierta dejaría a una venta y a un cierre esperándose entre sí.
        const string Sql = """
            DECLARE @id_caja INT = (SELECT id_caja FROM dbo.caja WHERE estado_caja = 'ABIERTA');
            SELECT id_caja, id_usuario_apertura, fecha_apertura, monto_inicial, estado_caja, fecha_cierre,
                   efectivo_esperado, efectivo_contado
              FROM dbo.caja WITH (REPEATABLEREAD, INDEX (pk_caja))
             WHERE id_caja = @id_caja
               AND estado_caja = 'ABIERTA';
            """;
        using var comando = new SqlCommand(Sql, tx.Connection, tx);
        using SqlDataReader lector = comando.ExecuteReader();
        return lector.Read() ? Leer(lector) : null;
    }

    public int Abrir(Caja caja)
    {
        const string Sql = """
            INSERT INTO dbo.caja (id_usuario_apertura, monto_inicial) VALUES (@id_usuario, @monto_inicial);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        comando.Agregar("@id_usuario", SqlDbType.Int, caja.UsuarioApertura.IdUsuario);
        comando.AgregarMonto("@monto_inicial", caja.MontoInicial);
        return (int)comando.ExecuteScalar();
    }

    /// <summary>Cierra la caja con el procedimiento PA5 del A9 y devuelve el efectivo esperado.</summary>
    public decimal Cerrar(int idCaja, int idUsuario, decimal contado, SqlTransaction tx)
    {
        using var comando = new SqlCommand("dbo.usp_caja_cerrar", tx.Connection, tx);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Agregar("@id_caja", SqlDbType.Int, idCaja);
        comando.Agregar("@id_usuario", SqlDbType.Int, idUsuario);
        comando.AgregarMonto("@efectivo_contado", contado);
        SqlParameter esperado = comando.AgregarSalida("@efectivo_esperado", SqlDbType.Decimal);
        esperado.Precision = 10;
        esperado.Scale = 2;
        comando.ExecuteNonQuery();
        return (decimal)esperado.Value;
    }

    public decimal ObtenerEfectivoEsperado(int idCaja)
    {
        const string Sql = "SELECT dbo.fn_efectivo_esperado(@id_caja);";
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        comando.Agregar("@id_caja", SqlDbType.Int, idCaja);
        return (decimal)comando.ExecuteScalar();
    }

    public decimal SumarTransferencias(int idCaja)
    {
        const string Sql = """
            SELECT COALESCE(SUM(total_venta), 0)
              FROM dbo.venta
             WHERE id_caja = @id_caja
               AND forma_pago = 'TRANSFERENCIA'
               AND estado_venta = 'CONFIRMADA';
            """;
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        comando.Agregar("@id_caja", SqlDbType.Int, idCaja);
        return (decimal)comando.ExecuteScalar();
    }

    private static Caja Leer(SqlDataReader lector) => new()
    {
        IdCaja = lector.GetInt32("id_caja"),
        UsuarioApertura = new Usuario { IdUsuario = lector.GetInt32("id_usuario_apertura") },
        FechaApertura = lector.GetDateTime("fecha_apertura"),
        MontoInicial = lector.GetDecimal("monto_inicial"),
        EstadoCaja = lector.Valor<EstadoCaja>("estado_caja"),
        FechaCierre = lector.FechaONula("fecha_cierre"),
        EfectivoEsperado = lector.MontoONulo("efectivo_esperado"),
        EfectivoContado = lector.MontoONulo("efectivo_contado")
    };
}
