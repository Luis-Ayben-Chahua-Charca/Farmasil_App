using System.Text;
using FarmasilApp.Modelo.COT;

namespace FarmasilApp.Persistencia.COT;

/// <summary>
/// Guarda el CSV en <c>Documentos/FarmasilApp/CSV</c>, en UTF-8 con marca para que Excel lea las tildes, y el PDF en
/// <c>Documentos/FarmasilApp/PDF</c> (DEC-142).
/// </summary>
public sealed class ArchivoCotizaciones : IArchivoCotizaciones
{
    private readonly string _carpetaCsv;
    private readonly string _carpetaPdf;

    public ArchivoCotizaciones()
        : this(Carpeta("CSV"), Carpeta("PDF"))
    {
    }

    public ArchivoCotizaciones(string carpetaCsv, string carpetaPdf)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(carpetaCsv);
        ArgumentException.ThrowIfNullOrWhiteSpace(carpetaPdf);
        _carpetaCsv = carpetaCsv;
        _carpetaPdf = carpetaPdf;
    }

    public string Guardar(string nombreArchivo, string contenido)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nombreArchivo);
        ArgumentNullException.ThrowIfNull(contenido);

        var ruta = Preparar(_carpetaCsv, nombreArchivo);
        File.WriteAllText(ruta, contenido, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        return ruta;
    }

    public string GuardarPdf(string nombreArchivo, Action<Stream> escribir)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nombreArchivo);
        ArgumentNullException.ThrowIfNull(escribir);

        // Se arma en memoria: si el documento falla, no queda un archivo a medias.
        using var documento = new MemoryStream();
        escribir(documento);

        var ruta = Preparar(_carpetaPdf, nombreArchivo);
        File.WriteAllBytes(ruta, documento.ToArray());
        return ruta;
    }

    private static string Carpeta(string nombre) => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "FarmasilApp", nombre);

    private static string Preparar(string carpeta, string nombreArchivo)
    {
        Directory.CreateDirectory(carpeta);
        return Path.Combine(carpeta, Path.GetFileName(nombreArchivo));
    }
}
