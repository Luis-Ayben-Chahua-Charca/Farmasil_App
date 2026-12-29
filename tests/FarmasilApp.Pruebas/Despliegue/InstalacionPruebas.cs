using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using FarmasilApp.Pruebas.CargaDeDatos;

namespace FarmasilApp.Pruebas.Despliegue;

/// <summary>
/// DEC-133: <c>instalar.ps1</c> instala, reemplaza y quita la aplicación sin tocar nada más. Usa un paquete de mentira en
/// una carpeta temporal, así que no necesita permiso de administrador ni toca Archivos de programa.
/// </summary>
/// <remarks>Solo corren en Windows, en el job <c>build-and-test</c>: el script usa los accesos directos de Windows.</remarks>
[Trait("Tecnica", "T-020")]
[Trait("Especificacion", "RNF-0008")]
public sealed class InstalacionPruebas : IDisposable
{
    private readonly string _raiz = Path.Combine(Path.GetTempPath(), "farmasil-instalar-" + Guid.NewGuid().ToString("N"));
    private readonly string _origen;
    private readonly string _destino;
    private readonly string _accesos;
    private readonly string _acceso;

    public InstalacionPruebas()
    {
        _origen = Path.Combine(_raiz, "paquete", "aplicacion");
        _destino = Path.Combine(_raiz, "Archivos de programa", "FARMASIL");
        _accesos = Path.Combine(_raiz, "escritorio");
        _acceso = Path.Combine(_accesos, "RE umed.lnk");

        Directory.CreateDirectory(Path.Combine(_origen, "es"));
        Directory.CreateDirectory(Path.GetDirectoryName(_destino)!);
        Directory.CreateDirectory(_accesos);

        File.Copy(Repositorio.Ruta("despliegue", "paquete", "instalar.ps1"), Path.Combine(_raiz, "paquete", "instalar.ps1"));
        File.WriteAllText(Path.Combine(_origen, "FarmasilApp.exe"), "nueva");
        File.WriteAllText(Path.Combine(_origen, "es", "textos.dll"), "nueva");
        File.WriteAllText(Path.Combine(_origen, "version.txt"), "FARMASIL 2.0.0");
    }

    public void Dispose() => Directory.Delete(_raiz, recursive: true);

    [Fact]
    public void InstalarCopiaLaAplicacionYCreaElAccesoDirecto()
    {
        var (codigo, salida) = Instalar();

        Assert.True(codigo == 0, salida);
        Assert.Equal("nueva", Leer("FarmasilApp.exe"));
        Assert.Equal("nueva", Leer("es", "textos.dll"));
        Assert.True(File.Exists(_acceso));
        Assert.Contains("FARMASIL 2.0.0", salida, StringComparison.Ordinal);
    }

    [Fact]
    public void ActualizarReemplazaLaCarpetaEnteraSinRestosDeLaVersionAnterior()
    {
        ConVersionAnterior();

        var (codigo, salida) = Instalar();

        Assert.True(codigo == 0, salida);
        Assert.Equal("nueva", Leer("FarmasilApp.exe"));
        Assert.False(File.Exists(Path.Combine(_destino, "retirada.dll")));
        Assert.Equal([_destino], Directory.GetDirectories(Path.GetDirectoryName(_destino)!));
    }

    [Theory]
    [Trait("Decision", "DEC-147")]
    [Trait("Decision", "DEC-150")]
    [InlineData("FARMASIL.lnk", "", true)]
    [InlineData("FARMASIL.lnk", "-Desinstalar", false)]
    [InlineData("Mi Reumed.lnk", "", true)]
    [InlineData("Mi Reumed.lnk", "-Desinstalar", false)]
    public void ElAccesoConElNombreAnteriorSeRetira(string nombreAnterior, string opcion, bool quedaElNuevo)
    {
        ConVersionAnterior();
        Directory.CreateDirectory(_accesos);
        var anterior = Path.Combine(_accesos, nombreAnterior);
        File.WriteAllText(anterior, "acceso");

        var (codigo, salida) = Instalar(opcion);

        Assert.True(codigo == 0, salida);
        Assert.False(File.Exists(anterior));
        Assert.Equal(quedaElNuevo, File.Exists(_acceso));
    }

    [Fact]
    public void SiLaActualizacionFallaSeConservaLaVersionAnterior()
    {
        ConVersionAnterior();

        // Un archivo en uso impide mover la carpeta, como un antivirus o una consola abierta en ella.
        using (File.Open(Path.Combine(_destino, "retirada.dll"), FileMode.Open, FileAccess.Read, FileShare.None))
        {
            var (codigo, salida) = Instalar();

            Assert.Equal(1, codigo);
            Assert.Contains("Se conserva la versión anterior", salida, StringComparison.Ordinal);
        }

        Assert.Equal("anterior", Leer("FarmasilApp.exe"));
        Assert.True(File.Exists(Path.Combine(_destino, "retirada.dll")));
        Assert.Equal([_destino], Directory.GetDirectories(Path.GetDirectoryName(_destino)!));
    }

    [Fact]
    public void UnaActualizacionCortadaALaMitadNoPierdeLaVersionAnterior()
    {
        ConVersionAnterior();
        Directory.Move(_destino, _destino + ".anterior");
        File.Delete(Path.Combine(_origen, "FarmasilApp.exe"));

        // Con un paquete incompleto no se toca nada: la versión guardada sigue disponible para el siguiente intento.
        Assert.Equal(1, Instalar().Codigo);
        Assert.True(File.Exists(Path.Combine(_destino + ".anterior", "FarmasilApp.exe")));

        File.WriteAllText(Path.Combine(_origen, "FarmasilApp.exe"), "nueva");
        var (codigo, salida) = Instalar();

        Assert.True(codigo == 0, salida);
        Assert.Contains("Se reemplaza: FARMASIL 1.0.0", salida, StringComparison.Ordinal);
        Assert.Equal("nueva", Leer("FarmasilApp.exe"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("-Desinstalar")]
    public void UnaCarpetaQueNoEsDeFarmasilNoSeReemplazaNiSeBorra(string opcion)
    {
        Directory.CreateDirectory(_destino);
        File.WriteAllText(Path.Combine(_destino, "fotos.txt"), "ajeno");

        var (codigo, salida) = Instalar(opcion);

        Assert.Equal(1, codigo);
        Assert.Contains("no contiene FARMASIL", salida, StringComparison.Ordinal);
        Assert.Equal("ajeno", Leer("fotos.txt"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("-Desinstalar")]
    public void ConLaAplicacionAbiertaNoSeCambiaNada(string opcion)
    {
        ConVersionAnterior();
        var ejecutable = Path.Combine(_destino, "FarmasilApp.exe");
        File.Copy(Path.Combine(Environment.SystemDirectory, "PING.EXE"), ejecutable, overwrite: true);

        using var abierta = Process.Start(new ProcessStartInfo(ejecutable, "-n 60 127.0.0.1")
        {
            CreateNoWindow = true,
            RedirectStandardOutput = true,
        })!;

        try
        {
            var (codigo, salida) = Instalar(opcion);

            Assert.Equal(1, codigo);
            Assert.Contains("FARMASIL está abierto", salida, StringComparison.Ordinal);
            Assert.True(File.Exists(Path.Combine(_destino, "retirada.dll")));
        }
        finally
        {
            abierta.Kill();
            abierta.WaitForExit();
        }
    }

    [Fact]
    public void DesinstalarQuitaSoloLaAplicacionYSuAcceso()
    {
        Assert.Equal(0, Instalar().Codigo);
        var vecino = Path.Combine(Path.GetDirectoryName(_destino)!, "OtraAplicacion");
        Directory.CreateDirectory(vecino);
        File.WriteAllText(Path.Combine(_accesos, "Otra.lnk"), "ajeno");

        var (codigo, salida) = Instalar("-Desinstalar");

        Assert.True(codigo == 0, salida);
        Assert.False(Directory.Exists(_destino));
        Assert.False(File.Exists(_acceso));
        Assert.True(Directory.Exists(vecino));
        Assert.True(File.Exists(Path.Combine(_accesos, "Otra.lnk")));
    }

    /// <summary>Salidas reales de <c>fsutil fsinfo sectorinfo</c>: Windows traduce los nombres, y el tamaño se lee igual.</summary>
    [Theory]
    [InlineData("LogicalBytesPerSector :", "PhysicalBytesPerSectorForAtomicity :", "PhysicalBytesPerSectorForPerformance :", "Device Alignment :", "Aligned")]
    [InlineData("BytesLógicosPorSector:", "BytesFísicosPorSectorParaAtomicidad:", "BytesFísicosPorSectorParaRendimiento:", "Alineación del dispositivo:", "Alineado")]
    public void ElTamanoDeSectorSeLeeEnCualquierIdioma(string logico, string atomicidad, string rendimiento, string alineacion, string alineado)
    {
        var salida = $"{logico}   512\r\n{atomicidad}   4096\r\n{rendimiento}   16384\r\n{alineacion}   {alineado} (0x000)\r\n" +
            "SlabSize:   1,048,576 bytes (1.0 MB)\r\n";
        var script = File.ReadAllText(Repositorio.Ruta("despliegue", "paquete", "instalar.ps1"));
        var patron = Regex.Match(script, @"\$PatronSector = '([^']+)'").Groups[1].Value;

        var tamanos = Regex.Matches(salida, patron).Select(m => int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture));

        Assert.Equal([512, 4096, 16384], tamanos);
    }

    /// <summary>La configuración de quien publica apunta a su propia base: no puede llegar a la farmacia.</summary>
    [Fact]
    public void LaConfiguracionLocalNoSePublica()
    {
        var proyecto = XDocument.Load(Repositorio.Ruta("src", "FarmasilApp.Vista", "FarmasilApp.Vista.csproj"));

        var local = Assert.Single(proyecto.Descendants("Content"), c => (string?)c.Attribute("Include") == "appsettings.local.json");

        Assert.Equal("Never", (string?)local.Attribute("CopyToPublishDirectory"));
    }

    private void ConVersionAnterior()
    {
        Directory.CreateDirectory(_destino);
        File.WriteAllText(Path.Combine(_destino, "FarmasilApp.exe"), "anterior");
        File.WriteAllText(Path.Combine(_destino, "retirada.dll"), "anterior");
        File.WriteAllText(Path.Combine(_destino, "version.txt"), "FARMASIL 1.0.0");
    }

    private string Leer(params string[] partes) => File.ReadAllText(Path.Combine([_destino, .. partes]));

    private (int Codigo, string Salida) Instalar(string opcion = "") => ScriptPowerShell.Ejecutar(
        Path.Combine(_raiz, "paquete", "instalar.ps1"),
        $"-Destino {ScriptPowerShell.Texto(_destino)} -CarpetasAccesos {ScriptPowerShell.Texto(_accesos)} {opcion}");
}
