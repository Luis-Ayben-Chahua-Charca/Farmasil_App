using System.Diagnostics;
using FarmasilApp.Persistencia;

namespace FarmasilApp.Pruebas.Persistencia;

/// <summary>DEC-145: el registro de errores en un archivo por mes.</summary>
public sealed class RegistroEnArchivoPruebas : IDisposable
{
    private readonly string _carpeta = Path.Combine(Path.GetTempPath(), $"farmasil-registro-{Guid.NewGuid():N}");

    public void Dispose()
    {
        if (Directory.Exists(_carpeta))
        {
            Directory.Delete(_carpeta, recursive: true);
        }
    }

    [Fact]
    [Trait("Especificacion", "RNF-0009")]
    [Trait("Tecnica", "T-018")]
    public void CadaAnotacionQuedaEnElArchivoDelMesConFechaYHora()
    {
        using var registro = new RegistroEnArchivo(_carpeta, new RelojDelMes(2026, 12));

        registro.TraceEvent(null, "FARMASIL", TraceEventType.Error, 0, "[Lotes] {0}: {1}", "Consulta", "falló");
        registro.TraceEvent(null, "FARMASIL", TraceEventType.Warning, 0, "Con llaves {sin} formato");
        registro.WriteLine("Suelta");

        Assert.Equal(
            new[]
            {
                "2026-12-24 15:30:05 ERROR [Lotes] Consulta: falló",
                "2026-12-24 15:30:05 AVISO Con llaves {sin} formato",
                "2026-12-24 15:30:05 Suelta",
            },
            File.ReadAllLines(Path.Combine(_carpeta, "farmasil-2026-12.log")));
    }

    [Fact]
    [Trait("Especificacion", "RNF-0009")]
    [Trait("Tecnica", "T-018")]
    public void ConservaTresMesesYNoTocaOtrosArchivos()
    {
        Directory.CreateDirectory(_carpeta);
        foreach (var nombre in new[]
            { "farmasil-2025-12.log", "farmasil-2026-10.log", "farmasil-2026-11.log", "farmasil-2026-12.log", "farmasil-notas.log", "otro.log" })
        {
            File.WriteAllText(Path.Combine(_carpeta, nombre), "x");
        }

        using var registro = new RegistroEnArchivo(_carpeta, new RelojDelMes(2027, 1));
        registro.WriteLine("Enero");

        Assert.Equal(
            new[] { "farmasil-2026-11.log", "farmasil-2026-12.log", "farmasil-2027-01.log", "farmasil-notas.log", "otro.log" },
            Directory.GetFiles(_carpeta).Select(Path.GetFileName).Order(StringComparer.Ordinal));
    }

    [Fact]
    [Trait("Especificacion", "RNF-0009")]
    [Trait("Tecnica", "T-018")]
    public void SiNoPuedeEscribirNoFalla()
    {
        // La carpeta no se puede crear porque ya hay un archivo con ese nombre.
        File.WriteAllText(_carpeta, "x");
        try
        {
            using var registro = new RegistroEnArchivo(_carpeta, new RelojDelMes(2026, 12));

            Assert.Null(Record.Exception(() => registro.WriteLine("No se guarda")));
        }
        finally
        {
            File.Delete(_carpeta);
        }
    }

    private sealed class RelojDelMes(int anio, int mes) : TimeProvider
    {
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

        public override DateTimeOffset GetUtcNow() => new(anio, mes, 24, 15, 30, 5, TimeSpan.Zero);
    }
}
