using FarmasilApp.Modelo.REP;

namespace FarmasilApp.Persistencia.REP;

/// <summary>Guarda los reportes en <c>Documentos/FarmasilApp/Reportes</c>, marcados como de solo lectura.</summary>
public sealed class ArchivoReportes : IArchivoReportes
{
    private readonly string _carpeta;

    public ArchivoReportes()
        : this(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "FarmasilApp", "Reportes"))
    {
    }

    public ArchivoReportes(string carpeta)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(carpeta);
        _carpeta = carpeta;
    }

    public string RutaPara(string nombreArchivo)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nombreArchivo);

        return Path.GetFullPath(Path.Combine(_carpeta, Path.GetFileName(nombreArchivo)));
    }

    public void Guardar(string ruta, Action<Stream> escribir)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ruta);
        ArgumentNullException.ThrowIfNull(escribir);

        // Se escribe en memoria primero: si el formato falla, no llega a haber archivo.
        using var contenido = new MemoryStream();
        escribir(contenido);

        Directory.CreateDirectory(Path.GetDirectoryName(ruta)!);
        var creado = false;
        try
        {
            using (var archivo = new FileStream(ruta, FileMode.CreateNew, FileAccess.Write))
            {
                creado = true;
                contenido.WriteTo(archivo);
            }

            File.SetAttributes(ruta, FileAttributes.ReadOnly);
        }
        catch
        {
            // Solo el que se creó aquí: si ya había uno con ese nombre, no se toca.
            if (creado)
            {
                Eliminar(ruta);
            }

            throw;
        }
    }

    public bool Existe(string ruta) => EsRutaCompleta(ruta) && File.Exists(ruta);

    public void Eliminar(string ruta)
    {
        if (!Existe(ruta))
        {
            return;
        }

        // Windows no borra un archivo de solo lectura. Si está abierto, se le devuelve el atributo.
        var atributos = File.GetAttributes(ruta);
        File.SetAttributes(ruta, atributos & ~FileAttributes.ReadOnly);
        try
        {
            File.Delete(ruta);
        }
        catch
        {
            File.SetAttributes(ruta, atributos);
            throw;
        }
    }

    // Una ruta relativa, como las de los datos de prueba, dependería de la carpeta desde la que se abrió la aplicación.
    private static bool EsRutaCompleta(string ruta) => !string.IsNullOrWhiteSpace(ruta) && Path.IsPathFullyQualified(ruta);
}
