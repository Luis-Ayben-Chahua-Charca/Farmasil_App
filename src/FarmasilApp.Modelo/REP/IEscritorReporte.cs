namespace FarmasilApp.Modelo.REP;

/// <summary>Da formato al reporte. La implementación está en la Vista, que tiene la biblioteca de PDF (DEC-078).</summary>
public interface IEscritorReporte
{
    void Escribir(ContenidoReporte contenido, Stream destino);
}

/// <summary>Lo que lleva el archivo: el resumen completo; el escritor toma los medicamentos más vendidos.</summary>
/// <param name="IncluirPersonal"><c>REP-CHK-INCLUIR-PERSONAL</c>: si lleva el gráfico de ventas por personal.</param>
public sealed record ContenidoReporte(ResumenVentas Resumen, bool IncluirPersonal, DateTime FechaGeneracion);

/// <summary>Guarda y elimina los archivos de los reportes.</summary>
public interface IArchivoReportes
{
    /// <summary>Ruta completa que tendrá un archivo con ese nombre.</summary>
    string RutaPara(string nombreArchivo);

    /// <summary>Crea el archivo, de solo lectura. Si falla, no deja uno a medias; si ya existe, no lo reemplaza.</summary>
    void Guardar(string ruta, Action<Stream> escribir);

    bool Existe(string ruta);

    /// <summary>Elimina el archivo. Si no existe, no hace nada.</summary>
    /// <exception cref="IOException">Otro programa lo tiene abierto.</exception>
    /// <exception cref="UnauthorizedAccessException">La cuenta no puede borrarlo.</exception>
    void Eliminar(string ruta);
}
