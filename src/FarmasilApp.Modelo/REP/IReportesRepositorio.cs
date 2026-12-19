namespace FarmasilApp.Modelo.REP;

/// <summary>Acceso a <c>TBL_REPORTES_VENTAS</c>.</summary>
public interface IReportesRepositorio
{
    /// <summary>Todos los reportes, el más reciente primero.</summary>
    IReadOnlyList<ReporteVentas> Consultar();

    ReporteVentas? Obtener(int idReporte);

    /// <summary>Registra el reporte y devuelve su identificador.</summary>
    int Crear(string tipo, string formato, int? idProducto, DatosReporte datos);

    /// <summary>
    /// Cambia el intervalo, el total, la fecha de generación y la ruta. Devuelve la ruta que tenía, o <c>null</c> si el
    /// reporte ya no existe.
    /// </summary>
    string? Actualizar(int idReporte, DatosReporte datos);

    /// <summary>
    /// Borra la fila y, antes de confirmar, llama a <paramref name="antesDeConfirmar"/> con la ruta de su archivo: si
    /// falla, la fila se conserva (DEC-124). Devuelve falso si el reporte ya no existe.
    /// </summary>
    bool Eliminar(int idReporte, Action<string> antesDeConfirmar);
}
