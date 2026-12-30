using System.Data;
using Microsoft.Data.SqlClient;

namespace SIGEMI.Datos;

/// <summary>Métodos cortos para agregar parámetros con su tipo y leer columnas que pueden ser nulas.</summary>
internal static class SqlExtensiones
{
    public static void Agregar(this SqlCommand comando, string nombre, SqlDbType tipo, object? valor) =>
        comando.Parameters.Add(nombre, tipo).Value = valor ?? DBNull.Value;

    /// <summary>Monto DECIMAL(10,2), como en todas las tablas (A13, E10).</summary>
    public static void AgregarMonto(this SqlCommand comando, string nombre, decimal? valor)
    {
        SqlParameter parametro = comando.Parameters.Add(nombre, SqlDbType.Decimal);
        parametro.Precision = 10;
        parametro.Scale = 2;
        parametro.Value = valor is null ? DBNull.Value : valor.Value;
    }

    /// <summary>Líneas de una venta o de un ingreso, en un parámetro de tabla (TT1 y TT2 del A9).</summary>
    public static void AgregarTabla(this SqlCommand comando, string nombre, string tipo, DataTable filas)
    {
        SqlParameter parametro = comando.Parameters.Add(nombre, SqlDbType.Structured);
        parametro.TypeName = tipo;
        parametro.Value = filas;
    }

    public static SqlParameter AgregarSalida(this SqlCommand comando, string nombre, SqlDbType tipo)
    {
        SqlParameter parametro = comando.Parameters.Add(nombre, tipo);
        parametro.Direction = ParameterDirection.Output;
        return parametro;
    }

    public static string? TextoONulo(this SqlDataReader lector, string columna) =>
        lector.IsDBNull(columna) ? null : lector.GetString(columna);

    public static int? EnteroONulo(this SqlDataReader lector, string columna) =>
        lector.IsDBNull(columna) ? null : lector.GetInt32(columna);

    public static decimal? MontoONulo(this SqlDataReader lector, string columna) =>
        lector.IsDBNull(columna) ? null : lector.GetDecimal(columna);

    public static DateTime? FechaONula(this SqlDataReader lector, string columna) =>
        lector.IsDBNull(columna) ? null : lector.GetDateTime(columna);

    public static T Valor<T>(this SqlDataReader lector, string columna) where T : struct, Enum =>
        Enum.Parse<T>(lector.GetString(columna));
}
