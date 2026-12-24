using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace FarmasilApp.Persistencia;

/// <summary>
/// Guarda lo que se escribe con <see cref="Trace"/> en <c>%LOCALAPPDATA%\FARMASIL\registro\farmasil-AAAA-MM.log</c>, con
/// fecha y hora, y conserva los tres últimos meses (DEC-145).
/// </summary>
/// <remarks>
/// Abre y cierra el archivo en cada anotación: así queda en el disco aunque la aplicación termine enseguida. Si no puede
/// escribir, la anotación se pierde y la aplicación sigue.
/// </remarks>
public sealed class RegistroEnArchivo : TraceListener
{
    private const int MesesConservados = 3;
    private const string Prefijo = "farmasil-";
    private const string FormatoMes = "yyyy-MM";

    private readonly string _carpeta;
    private readonly TimeProvider _reloj;
    private readonly Lock _turno = new();
    private DateOnly _mesDepurado;

    public RegistroEnArchivo(string carpeta, TimeProvider reloj)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(carpeta);
        _carpeta = carpeta;
        _reloj = reloj ?? throw new ArgumentNullException(nameof(reloj));
    }

    public static string CarpetaPredeterminada => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "FARMASIL",
        "registro");

    public override bool IsThreadSafe => true;

    public override void Write(string? message) => Anotar(null, message);

    public override void WriteLine(string? message) => Anotar(null, message);

    public override void TraceEvent(
        TraceEventCache? eventCache, string source, TraceEventType eventType, int id, string? message) =>
        Anotar(eventType, message);

    public override void TraceEvent(
        TraceEventCache? eventCache, string source, TraceEventType eventType, int id, string? format, params object?[]? args) =>
        Anotar(eventType, args is null || format is null ? format : string.Format(CultureInfo.InvariantCulture, format, args));

    private void Anotar(TraceEventType? tipo, string? mensaje)
    {
        try
        {
            lock (_turno)
            {
                var ahora = _reloj.GetLocalNow().DateTime;
                Directory.CreateDirectory(_carpeta);
                Depurar(new DateOnly(ahora.Year, ahora.Month, 1));

                var archivo = Path.Combine(
                    _carpeta, $"{Prefijo}{ahora.ToString(FormatoMes, CultureInfo.InvariantCulture)}.log");
                var fecha = ahora.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                File.AppendAllText(archivo, $"{fecha} {Rotulo(tipo)}{mensaje}{Environment.NewLine}", Encoding.UTF8);
            }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            // DEC-145: sin registro, la aplicación sigue igual.
        }
    }

    private static string Rotulo(TraceEventType? tipo) => tipo switch
    {
        TraceEventType.Critical or TraceEventType.Error => "ERROR ",
        TraceEventType.Warning => "AVISO ",
        _ => string.Empty,
    };

    // Solo borra los archivos con su propio nombre, una vez por mes.
    private void Depurar(DateOnly mes)
    {
        if (mes == _mesDepurado)
        {
            return;
        }

        _mesDepurado = mes;
        foreach (var archivo in Directory.EnumerateFiles(_carpeta, $"{Prefijo}*.log").ToArray())
        {
            if (DateOnly.TryParseExact(
                    Path.GetFileNameWithoutExtension(archivo)[Prefijo.Length..],
                    FormatoMes, CultureInfo.InvariantCulture, DateTimeStyles.None, out var guardado)
                && guardado <= mes.AddMonths(-MesesConservados))
            {
                File.Delete(archivo);
            }
        }
    }
}
