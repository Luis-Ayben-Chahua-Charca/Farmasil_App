using System.Text;
using FarmasilApp.Modelo.COT;

namespace FarmasilApp.Persistencia.COT;

/// <summary>Guarda el CSV en <c>Documentos/FarmasilApp/CSV</c>, en UTF-8 con marca para que Excel lea las tildes.</summary>
public sealed class ArchivoCotizaciones : IArchivoCotizaciones
{
    private readonly string _carpeta;

    public ArchivoCotizaciones()
        : this(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "FarmasilApp", "CSV"))
    {
    }

    public ArchivoCotizaciones(string carpeta)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(carpeta);
        _carpeta = carpeta;
    }

    public string Guardar(string nombreArchivo, string contenido)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nombreArchivo);
        ArgumentNullException.ThrowIfNull(contenido);

        Directory.CreateDirectory(_carpeta);
        var ruta = Path.Combine(_carpeta, Path.GetFileName(nombreArchivo));
        File.WriteAllText(ruta, contenido, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        return ruta;
    }
}
