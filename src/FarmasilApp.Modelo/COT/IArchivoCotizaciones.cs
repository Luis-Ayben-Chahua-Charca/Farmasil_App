namespace FarmasilApp.Modelo.COT;

/// <summary>Deja a disposición el archivo exportado (ESP-0050). No se registra nada en la base de datos.</summary>
public interface IArchivoCotizaciones
{
    /// <summary>Guarda el CSV con el nombre indicado y devuelve la ruta del archivo.</summary>
    string Guardar(string nombreArchivo, string contenido);

    /// <summary>Guarda el PDF que produce <paramref name="escribir"/> y devuelve la ruta del archivo.</summary>
    string GuardarPdf(string nombreArchivo, Action<Stream> escribir);
}
