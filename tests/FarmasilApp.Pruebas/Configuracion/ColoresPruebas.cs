using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using FarmasilApp.Modelo.Configuracion;

namespace FarmasilApp.Pruebas.Configuracion;

/// <summary>
/// DEC-147: los diez diccionarios de colores de la Vista. Lee los archivos XAML, así que no depende de WPF ni de Windows.
/// </summary>
[Trait("Decision", "DEC-147")]
public sealed partial class ColoresPruebas
{
    private const double ContrasteMinimo = 4.5;

    /// <summary>Cada texto con los fondos sobre los que aparece. No están los de lo deshabilitado.</summary>
    private static readonly (string Texto, string[] Fondos)[] Pares =
    {
        ("PincelTextoPrincipal", new[] { "PincelSuperficie", "PincelSuperficieSuave", "PincelFondoAplicacion", "PincelSeleccion", "PincelBorde" }),
        ("PincelTextoFuerte", new[] { "PincelSuperficie", "PincelSuperficieSuave", "PincelSeleccion", "PincelFondoAplicacion" }),
        ("PincelTextoCabecera", new[] { "PincelSuperficieSuave", "PincelFondoAplicacion", "PincelBorde" }),
        ("PincelSecundario", new[] { "PincelSuperficie", "PincelSuperficieSuave" }),
        ("PincelMarcaTexto", new[] { "PincelMarca", "PincelMarcaSobre" }),
        ("PincelMarcaFuerte", new[] { "PincelSuperficie" }),
        ("PincelMenuTitulo", new[] { "PincelMenuFondo" }),
        ("PincelMenuTexto", new[] { "PincelMenuFondo", "PincelMenuSobre", "PincelMenuPresionado" }),
        ("PincelMenuActivoTexto", new[] { "PincelMenuActivo" }),
        ("PincelPeligroTexto", new[] { "PincelSuperficie" }),
        ("PincelPeligroContraste", new[] { "PincelPeligro", "PincelPeligroSobre", "PincelPeligroFuerte" }),
        ("PincelAvisoTexto", new[] { "PincelAvisoFondo" }),
        ("PincelVerdeTexto", new[] { "PincelVerdeFondo" }),
        ("PincelGrisTexto", new[] { "PincelGrisFondo" }),
        ("PincelRojoTexto", new[] { "PincelRojoFondo", "PincelPeligroSuave", "PincelSuperficie" }),
        ("PincelAmbarTexto", new[] { "PincelAmbarFondo" }),
        // «Cancelar» del modal de confirmación, relleno de gris.
        ("PincelSuperficie", new[] { "PincelSecundario", "PincelTextoCabecera", "PincelTextoPrincipal" }),
    };

    public static TheoryData<EstiloAspecto, bool> Combinaciones()
    {
        var datos = new TheoryData<EstiloAspecto, bool>();
        foreach (var estilo in Enum.GetValues<EstiloAspecto>())
        {
            datos.Add(estilo, false);
            datos.Add(estilo, true);
        }

        return datos;
    }

    [Theory]
    [MemberData(nameof(Combinaciones))]
    public void CadaCombinacionDefineLosMismosColoresYTodosLosQueSeUsan(EstiloAspecto estilo, bool oscuro)
    {
        var propios = Colores(estilo, oscuro);
        var usados = Directory
            .EnumerateFiles(Repositorio.Ruta("src", "FarmasilApp.Vista"), "*.*", SearchOption.AllDirectories)
            .Where(archivo => archivo.EndsWith(".xaml", StringComparison.Ordinal) || archivo.EndsWith(".cs", StringComparison.Ordinal))
            .Where(archivo => !archivo.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            .SelectMany(archivo => ColorUsado().Matches(File.ReadAllText(archivo)).Select(uso => uso.Groups[1].Value))
            .Distinct();

        Assert.Equal(Colores(EstiloAspecto.Violeta, false).Keys.Order(), propios.Keys.Order());
        Assert.Empty(usados.Except(propios.Keys).Except(Fijos().Keys));
    }

    [Theory]
    [MemberData(nameof(Combinaciones))]
    public void TodoTextoSeLeeSobreSuFondo(EstiloAspecto estilo, bool oscuro)
    {
        var colores = Colores(estilo, oscuro).Concat(Fijos()).ToDictionary(par => par.Key, par => par.Value);

        var insuficientes =
            from par in Pares
            from fondo in par.Fondos
            let contraste = Contraste(colores[par.Texto], colores[fondo])
            where contraste < ContrasteMinimo
            select string.Create(CultureInfo.InvariantCulture, $"{par.Texto} sobre {fondo}: {contraste:0.00}");

        Assert.Empty(insuficientes);
    }

    /// <summary>Un StaticResource no cambiaría con el estilo.</summary>
    [Fact]
    public void NingunaVistaTomaUnColorComoRecursoEstatico()
    {
        var estaticos = Directory
            .EnumerateFiles(Repositorio.Ruta("src", "FarmasilApp.Vista"), "*.xaml", SearchOption.AllDirectories)
            .Where(archivo => File.ReadAllText(archivo).Contains("StaticResource Pincel", StringComparison.Ordinal));

        Assert.Empty(estaticos);
    }

    private static Dictionary<string, string> Fijos() => Leer("Estilos.xaml");

    private static Dictionary<string, string> Colores(EstiloAspecto estilo, bool oscuro)
    {
        var modo = oscuro ? "Oscuro" : "Claro";
        var propios = Leer("Colores", $"{estilo}{modo}.xaml");
        foreach (var (clave, color) in Leer("Colores", $"{modo}.xaml"))
        {
            propios.Add(clave, color);
        }

        return propios;
    }

    private static Dictionary<string, string> Leer(params string[] ruta)
    {
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
        return XDocument.Load(Repositorio.Ruta(["src", "FarmasilApp.Vista", "Comun", .. ruta]))
            .Descendants()
            .Where(elemento => elemento.Name.LocalName == "SolidColorBrush" && elemento.Attribute(x + "Key") is not null)
            .ToDictionary(pincel => pincel.Attribute(x + "Key")!.Value, pincel => pincel.Attribute("Color")!.Value);
    }

    /// <summary>Razón de contraste de WCAG 2.</summary>
    private static double Contraste(string uno, string otro)
    {
        var (a, b) = (Luminancia(uno), Luminancia(otro));
        return (Math.Max(a, b) + 0.05) / (Math.Min(a, b) + 0.05);
    }

    private static double Luminancia(string color)
    {
        Assert.Matches("^#[0-9A-F]{6}$", color);
        var canales = Enumerable.Range(0, 3)
            .Select(i => Convert.ToInt32(color.Substring(1 + (2 * i), 2), 16) / 255d)
            .Select(canal => canal <= 0.04045 ? canal / 12.92 : Math.Pow((canal + 0.055) / 1.055, 2.4))
            .ToArray();
        return (0.2126 * canales[0]) + (0.7152 * canales[1]) + (0.0722 * canales[2]);
    }

    [GeneratedRegex(@"(?:Resource |"")(Pincel[A-Z]\w+)")]
    private static partial Regex ColorUsado();
}
