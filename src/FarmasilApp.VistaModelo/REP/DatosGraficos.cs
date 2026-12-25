using FarmasilApp.Modelo.REP;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.REP;

/// <summary>Punto de <c>REP-GRF-VENTAS-PERIODO</c>, con los textos del eje y de la etiqueta emergente.</summary>
public sealed record PuntoGrafico(string Etiqueta, string Titulo, string Detalle, double Valor)
{
    public static PuntoGrafico De(PuntoPeriodo punto, bool porMes) => new(
        EtiquetaEje(punto.Fecha, porMes),
        porMes ? punto.Fecha.ToString("MMMM yyyy", FormatoVisible.Cultura) : FormatoVisible.Fecha(punto.Fecha),
        $"{TextosReporte.Ventas(punto.CantidadVentas)} · {FormatoVisible.Moneda(punto.Total)}",
        (double)punto.Total);

    public static string EtiquetaEje(DateOnly fecha, bool porMes) =>
        fecha.ToString(porMes ? "MM/yyyy" : "dd/MM", FormatoVisible.Cultura);
}

/// <summary>Sector de <c>REP-GRF-VENTAS-PERSONAL</c> y su línea en la leyenda.</summary>
/// <param name="MasVendidos">Hasta tres medicamentos con sus unidades, ya redactados.</param>
public sealed record SectorPersonal(
    string Color,
    string Nombre,
    string Porcentaje,
    string Detalle,
    double Proporcion,
    IReadOnlyList<string> MasVendidos);

/// <summary>Línea de un usuario en <c>REP-GRF-VENTAS-PERIODO</c>, con un valor por punto del total (DEC-143).</summary>
/// <param name="Textos">Lo que dice la etiqueta emergente de cada punto.</param>
public sealed record SerieGrafico(string Nombre, string Color, IReadOnlyList<double> Valores, IReadOnlyList<string> Textos);

/// <summary><c>REP-CHK-LINEA-USUARIO</c>: muestra u oculta la línea de un usuario.</summary>
public sealed class LineaUsuario : ViewModelBase
{
    private readonly Action<LineaUsuario> _alMarcar;
    private bool _marcada;

    public LineaUsuario(int idUsuario, string nombre, string color, bool marcada, Action<LineaUsuario> alMarcar)
    {
        IdUsuario = idUsuario;
        Nombre = nombre;
        Color = color;
        _marcada = marcada;
        _alMarcar = alMarcar;
    }

    public int IdUsuario { get; }

    public string Nombre { get; }

    public string Color { get; }

    public bool Marcada
    {
        get => _marcada;
        set
        {
            if (Establecer(ref _marcada, value))
            {
                _alMarcar(this);
            }
        }
    }
}

/// <summary>Textos que comparten la pantalla y el PDF.</summary>
public static class TextosReporte
{
    public static string Ventas(int cantidad) => cantidad == 1 ? "1 venta" : $"{cantidad} ventas";

    public static string Unidades(int cantidad) => cantidad == 1 ? "1 unidad" : $"{cantidad} unidades";

    public static string Porcentaje(decimal proporcion) => (proporcion * 100).ToString("0.0", FormatoVisible.Cultura) + " %";
}

/// <summary>Colores de los gráficos, en un orden fijo que distinguen también las personas con daltonismo.</summary>
public static class PaletaGraficos
{
    /// <summary>Color de la línea y de la primera persona.</summary>
    public const string Principal = "#257DE0";

    /// <summary>
    /// Solo en el PDF, que no sigue el estilo de la aplicación (DEC-147): color de la línea del total cuando hay líneas de usuario marcadas, para no confundirse con la primera persona.
    /// Es más oscuro que el gris de quien pasa de la octava posición (DEC-143).
    /// </summary>
    public const string Total = "#1F2937";

    private const string SinColorPropio = "#8A8A8A";

    private static readonly string[] Colores =
    {
        Principal, "#F47230", "#00B894", "#F2A600", "#EE7FAC", "#008A17", "#6A4CE2", "#EC4647",
    };

    /// <summary>Color de esa posición. Desde la novena es gris: la leyenda sigue dando el nombre.</summary>
    public static string Color(int posicion) =>
        posicion >= 0 && posicion < Colores.Length ? Colores[posicion] : SinColorPropio;
}

/// <summary>Eje vertical desde cero, con un paso redondo (1, 2 o 5 por una potencia de diez).</summary>
public readonly record struct EscalaGrafico(double Maximo, double Paso)
{
    private const int DivisionesDeseadas = 5;

    public static EscalaGrafico Para(double valorMaximo)
    {
        // Sin ventas, un eje de 0 a 5 deja la línea en la base.
        if (!(valorMaximo > 0))
        {
            return new EscalaGrafico(5, 1);
        }

        var bruto = valorMaximo / DivisionesDeseadas;
        var potencia = Math.Pow(10, Math.Floor(Math.Log10(bruto)));
        var paso = new[] { 1d, 2d, 5d, 10d }.First(factor => factor * potencia >= bruto * 0.999999) * potencia;
        return new EscalaGrafico(Math.Ceiling(valorMaximo / paso * 0.999999) * paso, paso);
    }

    /// <summary>Cada cuántos puntos se rotula el eje horizontal para que quepan <paramref name="maximo"/> rótulos.</summary>
    public static int SaltoDeRotulos(int puntos, int maximo) =>
        Math.Max(1, (int)Math.Ceiling(puntos / (double)Math.Max(1, maximo)));
}
