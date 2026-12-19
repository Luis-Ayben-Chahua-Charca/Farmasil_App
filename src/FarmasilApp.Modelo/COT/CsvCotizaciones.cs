using System.Globalization;
using System.Text;

namespace FarmasilApp.Modelo.COT;

/// <summary>Un medicamento del archivo de un proveedor.</summary>
public sealed record ItemExportado(string Medicamento, int CantidadSugerida, decimal Precio);

/// <summary>
/// Texto del CSV por proveedor (ESP-0050). El contenido y el formato son provisionales hasta que la dueña responda
/// PEN-002.
/// </summary>
public static class CsvCotizaciones
{
    private const char Separador = ';';

    public static string Generar(IEnumerable<ItemExportado> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        var texto = new StringBuilder();
        Agregar(texto, "Medicamento", "Cantidad sugerida", "Precio cotizado");

        foreach (var item in items)
        {
            Agregar(
                texto,
                item.Medicamento,
                item.CantidadSugerida.ToString(CultureInfo.InvariantCulture),
                item.Precio.ToString("0.00", CultureInfo.InvariantCulture));
        }

        return texto.ToString();
    }

    private static void Agregar(StringBuilder texto, params string[] campos) =>
        texto.Append(string.Join(Separador, campos.Select(Campo))).Append("\r\n");

    private static string Campo(string valor)
    {
        // Una hoja de cálculo ejecutaría como fórmula un nombre que empiece con estos signos.
        if (valor.Length > 0 && valor[0] is '=' or '+' or '-' or '@' or '\t' or '\r')
        {
            valor = "'" + valor;
        }

        return valor.IndexOfAny(new[] { Separador, '"', '\r', '\n' }) < 0
            ? valor
            : "\"" + valor.Replace("\"", "\"\"") + "\"";
    }
}
