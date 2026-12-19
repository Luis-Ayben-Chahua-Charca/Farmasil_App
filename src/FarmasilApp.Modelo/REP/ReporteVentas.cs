namespace FarmasilApp.Modelo.REP;

/// <summary>Fila de <c>TBL_REPORTES_VENTAS</c>: un PDF exportado con su intervalo y su total.</summary>
public sealed record ReporteVentas(
    int IdReporte,
    string Tipo,
    string Formato,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    decimal TotalRecaudado,
    DateTime FechaGeneracion,
    string RutaArchivo,
    int? IdProducto);

/// <summary>Datos que se guardan al exportar o regenerar un reporte.</summary>
public sealed record DatosReporte(
    DateOnly FechaInicio,
    DateOnly FechaFin,
    decimal TotalRecaudado,
    DateTime FechaGeneracion,
    string RutaArchivo);

/// <summary>Fila de <c>REP-TBL-REPORTES</c> (ESP-0022).</summary>
/// <param name="NombreMedicamento">Medicamento del filtro, o <c>null</c> si el reporte es de todos.</param>
public sealed record ReporteConsulta(
    int IdReporte,
    string Tipo,
    string Formato,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    decimal TotalRecaudado,
    DateTime FechaGeneracion,
    int? IdProducto,
    string? NombreMedicamento);

/// <summary>Dominio cerrado de <c>tipo_reporte</c>: lo pone el sistema según el filtro (DEC-124).</summary>
public static class TiposReporte
{
    public const string ConsolidadoGeneral = "Consolidado general";
    public const string VentasPorMedicamento = "Ventas por medicamento";

    /// <summary>Único formato que se genera hoy (DEC-124).</summary>
    public const string FormatoPdf = "PDF";

    public static string Segun(int? idProducto) => idProducto is null ? ConsolidadoGeneral : VentasPorMedicamento;
}
