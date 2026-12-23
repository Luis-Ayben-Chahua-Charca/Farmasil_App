using FarmasilApp.Modelo.DOC;

namespace FarmasilApp.VistaModelo.Comun;

/// <summary>Contrato para generar documentos PDF sin acoplar la VistaModelo a PDFsharp/MigraDoc.</summary>
public interface IPdfServicio
{
    /// <summary>
    /// Guarda la nota de venta en Documentos/FarmasilApp/PDF y devuelve su ruta. Volver a descargarla reemplaza el archivo
    /// (DEC-139).
    /// </summary>
    string GenerarNotaVenta(DatosComprobantePdf datos);

    /// <summary>Devuelve la carpeta de los PDF y la crea si todavía no existe.</summary>
    string PrepararCarpeta();
}
