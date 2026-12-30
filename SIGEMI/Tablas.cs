namespace SIGEMI;

/// <summary>Columna de una tabla: título, ancho relativo y valor que muestra de cada elemento.</summary>
internal record Columna<T>(string Titulo, int Ancho, Func<T, object?> Valor);

/// <summary>Llena las tablas con listas y devuelve el elemento elegido.</summary>
internal static class Tablas
{
    public static void Mostrar<T>(DataGridView tabla, IEnumerable<T> datos, params Columna<T>[] columnas)
    {
        int elegida = tabla.CurrentRow?.Index ?? 0;
        tabla.SuspendLayout();
        tabla.Rows.Clear();
        tabla.Columns.Clear();
        foreach (Columna<T> columna in columnas)
        {
            tabla.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = columna.Titulo,
                FillWeight = columna.Ancho,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
        }
        foreach (T dato in datos)
        {
            object?[] valores = [.. columnas.Select(c => c.Valor(dato))];
            int fila = tabla.Rows.Add([.. valores.Select(Formatear)]);
            tabla.Rows[fila].Tag = dato;
            Alinear(tabla, valores);
        }
        tabla.ResumeLayout();
        Elegir(tabla, Math.Min(elegida, tabla.Rows.Count - 1));
    }

    public static T? Elegido<T>(DataGridView tabla) where T : class => tabla.CurrentRow?.Tag as T;

    public static void Elegir(DataGridView tabla, int fila)
    {
        if (fila >= 0 && fila < tabla.Rows.Count)
        {
            tabla.CurrentCell = tabla.Rows[fila].Cells[0];
        }
    }

    /// <summary>Deja la tabla sin fila elegida, para escribir un elemento nuevo.</summary>
    public static void Quitar(DataGridView tabla) => tabla.CurrentCell = null;

    public static void Mover(DataGridView tabla, int pasos) => Elegir(tabla, (tabla.CurrentRow?.Index ?? -1) + pasos);

    private static void Alinear(DataGridView tabla, object?[] valores)
    {
        for (int i = 0; i < valores.Length; i++)
        {
            if (valores[i] is decimal or int)
            {
                tabla.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                tabla.Columns[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }
    }

    private static object Formatear(object? valor) => valor switch
    {
        null => "",
        decimal monto => monto.ToString("C2"),
        DateTime fecha => fecha.ToString("dd/MM/yyyy HH:mm"),
        DateOnly dia => dia.ToString("dd/MM/yyyy"),
        _ => valor.ToString() ?? ""
    };
}
