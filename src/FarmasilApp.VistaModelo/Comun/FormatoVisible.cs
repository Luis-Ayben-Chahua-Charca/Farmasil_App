using System.Globalization;

namespace FarmasilApp.VistaModelo.Comun;

/// <summary>
/// Formato de las fechas y los montos que muestra la interfaz, y lectura de los montos que se escriben en las fichas
/// (DEC-101). Es el único lugar con esos patrones: las VistaModelo lo usan directamente y la Vista, a través del
/// convertidor de <c>Vista/Comun</c>, que solo delega aquí.
/// </summary>
/// <remarks>
/// Usa una cultura propia y explícita, nunca <see cref="CultureInfo.CurrentCulture"/>: el resultado no depende de la
/// configuración del equipo. No cambia la cultura del proceso, así que Modelo, Persistencia y el PDF quedan igual.
/// </remarks>
public static class FormatoVisible
{
    /// <summary>Fecha visible: día y mes con dos dígitos (<c>05/01/2027</c>).</summary>
    public const string PatronFecha = "dd/MM/yyyy";

    /// <summary>Fecha y hora visibles, en 24 horas (<c>05/01/2027 14:30</c>).</summary>
    public const string PatronFechaHora = "dd/MM/yyyy HH:mm";

    /// <summary>Monto sin símbolo, con dos decimales y punto decimal (<c>6.50</c>).</summary>
    public const string PatronMonto = "0.00";

    /// <summary>Costo por unidad, que se guarda con cuatro decimales: se ven los que hagan falta (<c>1.40</c>, <c>0.1567</c>).</summary>
    public const string PatronCosto = "0.00##";

    /// <summary>Símbolo de los soles que antecede a un monto con moneda (<c>S/ 6.50</c>).</summary>
    public const string SimboloMoneda = "S/";

    /// <summary>
    /// Cultura de la interfaz: un clon de es-PE de solo lectura con la fecha corta <c>dd/MM/yyyy</c>, la hora de
    /// 24 horas, el punto decimal y el símbolo «S/». La Vista la usa también como idioma de los enlaces.
    /// </summary>
    public static CultureInfo Cultura { get; } = CrearCultura();

    public static string Fecha(DateOnly fecha) => fecha.ToString(PatronFecha, Cultura);

    public static string Fecha(DateTime fecha) => fecha.ToString(PatronFecha, Cultura);

    public static string FechaHora(DateTime fecha) => fecha.ToString(PatronFechaHora, Cultura);

    public static string Monto(decimal monto) => monto.ToString(PatronMonto, Cultura);

    /// <summary>Monto en soles: <c>S/ 6.50</c>.</summary>
    public static string Moneda(decimal monto) => SimboloMoneda + " " + Monto(monto);

    /// <summary>Costo por unidad en soles: <c>S/ 0.1567</c> (DEC-135).</summary>
    public static string Costo(decimal costo) => SimboloMoneda + " " + MontoExacto(costo);

    /// <summary>Monto sin símbolo, con los decimales de un costo por unidad: <c>0.3433</c> (DEC-144).</summary>
    public static string MontoExacto(decimal monto) => monto.ToString(PatronCosto, Cultura);

    /// <summary>Varios textos en una línea, separados como en la plantilla de datos: <c>Analgésico; Antipirético</c> (DEC-136).</summary>
    public static string Lista(IEnumerable<string> textos) => string.Join("; ", textos);

    /// <summary>
    /// Lee un monto escrito en una ficha. Acepta el punto o la coma como separador decimal, con un signo inicial
    /// opcional, y no acepta separador de miles ni los dos separadores a la vez. Si el texto no es un monto, devuelve
    /// <see langword="false"/> y la VistaModelo informa el error como hasta ahora.
    /// </summary>
    public static bool TryLeerMonto(string? texto, out decimal monto)
    {
        monto = 0m;
        if (string.IsNullOrWhiteSpace(texto))
        {
            return false;
        }

        var limpio = texto.Trim();
        if (limpio.Contains('.') && limpio.Contains(','))
        {
            return false;
        }

        return decimal.TryParse(
            limpio.Replace(',', '.'),
            NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            Cultura,
            out monto);
    }

    private static CultureInfo CrearCultura()
    {
        var cultura = (CultureInfo)CultureInfo.GetCultureInfo("es-PE").Clone();

        var fechas = cultura.DateTimeFormat;
        fechas.DateSeparator = "/";
        fechas.ShortDatePattern = PatronFecha;
        fechas.ShortTimePattern = "HH:mm";
        fechas.LongTimePattern = "HH:mm:ss";

        var numeros = cultura.NumberFormat;
        numeros.NumberDecimalSeparator = ".";
        numeros.NumberGroupSeparator = ",";
        numeros.CurrencyDecimalSeparator = ".";
        numeros.CurrencyGroupSeparator = ",";
        numeros.CurrencySymbol = SimboloMoneda;
        numeros.CurrencyPositivePattern = 2; // «S/ n»
        numeros.CurrencyNegativePattern = 12; // «S/ -n»
        numeros.PercentDecimalSeparator = ".";

        return CultureInfo.ReadOnly(cultura);
    }
}
