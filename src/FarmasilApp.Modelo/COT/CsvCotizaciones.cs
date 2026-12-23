using System.Globalization;
using System.Text;

namespace FarmasilApp.Modelo.COT;

/// <summary>Un medicamento del pedido, con el proveedor al que se le va a comprar.</summary>
public sealed record ItemExportado(string Proveedor, string Medicamento, int CantidadSugerida, decimal Precio);

/// <summary>Texto del CSV del pedido (ESP-0050, DEC-142).</summary>
public static class CsvCotizaciones
{
    private const char Separador = ';';

    /// <param name="conProveedor">Con «Todos», el proveedor va como primera columna.</param>
    public static string Generar(IEnumerable<ItemExportado> items, bool conProveedor = false)
    {
        ArgumentNullException.ThrowIfNull(items);

        var texto = new StringBuilder();
        AgregarFila("Proveedor", "Medicamento", "Cantidad sugerida", "Precio cotizado");

        foreach (var item in items)
        {
            AgregarFila(
                item.Proveedor,
                item.Medicamento,
                item.CantidadSugerida.ToString(CultureInfo.InvariantCulture),
                item.Precio.ToString("0.00", CultureInfo.InvariantCulture));
        }

        return texto.ToString();

        void AgregarFila(string proveedor, params string[] campos) =>
            Agregar(texto, conProveedor ? campos.Prepend(proveedor) : campos);
    }

    private static void Agregar(StringBuilder texto, IEnumerable<string> campos) =>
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
