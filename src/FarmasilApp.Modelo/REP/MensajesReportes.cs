namespace FarmasilApp.Modelo.REP;

public static class MensajesReportes
{
    public const string Titulo = "Reportes de ventas";

    public const string ReporteActualizado = "Reporte actualizado correctamente";
    public const string ConfirmarEliminacion =
        "¿Está seguro de eliminar este reporte? Las ventas originales no se verán afectadas.";
    public const string ReporteEliminado = "Reporte eliminado correctamente";
    public const string ReporteExportado = "Reporte {0} exportado. Se guardó en Documentos/FarmasilApp/Reportes.";

    public const string IndiqueFechas = "Indique la fecha de inicio y la fecha de fin.";
    public const string IntervaloInvalido = "La fecha de inicio no puede ser posterior a la fecha de fin.";
    public const string SinVentas = "No hay ventas en el período elegido.";
    public const string SinReportes = "No hay reportes guardados para la búsqueda.";
    public const string SeleccioneReporte = "Seleccione un reporte de la lista.";
    public const string ReporteInexistente = "El reporte ya no está registrado.";
    public const string ArchivoNoEncontrado =
        "El archivo del reporte no está en esta computadora. Puede generarlo otra vez con «Actualizar».";
    public const string ArchivoEnUso =
        "No se pudo borrar el archivo del reporte. Si lo tiene abierto, ciérrelo e inténtelo nuevamente.";
    public const string RutaDemasiadoLarga =
        "La ruta de la carpeta Documentos es demasiado larga para guardar el reporte.";
    public const string SinProgramaParaAbrir =
        "Esta computadora no tiene un programa para abrir archivos PDF. El reporte está en Documentos/FarmasilApp/Reportes.";
    public const string AccesoDenegado = "Su rol no permite usar los reportes de ventas.";

    public const string ErrorConsulta = "No se pudieron consultar las ventas. Inténtelo nuevamente.";
    public const string ErrorConsultaReportes = "No se pudieron consultar los reportes. Inténtelo nuevamente.";
    public const string ErrorGeneracion = "No se pudo generar el reporte. Inténtelo nuevamente.";
    public const string ErrorActualizacion =
        "No se pudo actualizar el reporte. Se conserva la versión anterior. Inténtelo nuevamente.";
    public const string ErrorOperacion = "No se pudo completar la operación. Inténtelo nuevamente.";
}
