using FarmasilApp.Persistencia.REP;

namespace FarmasilApp.Pruebas.REP;

/// <summary>Archivos de los reportes en una carpeta temporal propia (DEC-124).</summary>
[Trait("Tecnica", "T-006")]
public sealed class ArchivoReportesPruebas : IDisposable
{
    private readonly string _carpeta = Path.Combine(Path.GetTempPath(), "farmasil-reportes-" + Guid.NewGuid().ToString("N"));

    private ArchivoReportes Archivos => new(_carpeta);

    [Fact]
    [Trait("Especificacion", "ESP-0024")]
    public void ElArchivoQuedaDeSoloLecturaYSePuedeEliminar()
    {
        var ruta = Archivos.RutaPara("reporte.pdf");
        Archivos.Guardar(ruta, destino => destino.WriteByte(7));

        Assert.True(Archivos.Existe(ruta));
        Assert.True(File.GetAttributes(ruta).HasFlag(FileAttributes.ReadOnly));
        Assert.Equal(new byte[] { 7 }, File.ReadAllBytes(ruta));

        Archivos.Eliminar(ruta);
        Archivos.Eliminar(ruta);
        Assert.False(File.Exists(ruta));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    public void SiElFormatoFallaNoQuedaArchivo()
    {
        var ruta = Archivos.RutaPara("reporte.pdf");

        Assert.Throws<InvalidOperationException>(() => Archivos.Guardar(ruta, destino =>
        {
            destino.WriteByte(7);
            throw new InvalidOperationException("Falla al dar formato.");
        }));

        Assert.False(File.Exists(ruta));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    public void UnArchivoExistenteNoSeReemplaza()
    {
        var ruta = Archivos.RutaPara("reporte.pdf");
        Archivos.Guardar(ruta, destino => destino.WriteByte(1));

        Assert.Throws<IOException>(() => Archivos.Guardar(ruta, destino => destino.WriteByte(2)));

        Assert.Equal(new byte[] { 1 }, File.ReadAllBytes(ruta));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0024")]
    public void SiEstaAbiertoNoSeBorraYSigueDeSoloLectura()
    {
        // Solo Windows impide borrar un archivo abierto.
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        var ruta = Archivos.RutaPara("reporte.pdf");
        Archivos.Guardar(ruta, destino => destino.WriteByte(1));
        using (new FileStream(ruta, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            Assert.Throws<IOException>(() => Archivos.Eliminar(ruta));
        }

        Assert.True(File.GetAttributes(ruta).HasFlag(FileAttributes.ReadOnly));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0022")]
    public void UnaRutaRelativaSeTrataComoUnArchivoQueNoEsta()
    {
        Assert.False(Archivos.Existe("reportes/ventas-diarias-prueba.pdf"));
        Archivos.Eliminar("reportes/ventas-diarias-prueba.pdf");
    }

    public void Dispose()
    {
        if (!Directory.Exists(_carpeta))
        {
            return;
        }

        foreach (var archivo in Directory.GetFiles(_carpeta))
        {
            File.SetAttributes(archivo, FileAttributes.Normal);
        }

        Directory.Delete(_carpeta, recursive: true);
    }
}
