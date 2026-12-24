namespace FarmasilApp.Modelo.VEN;

/// <summary>
/// Línea de una venta (TBL_DETALLE_VENTAS): una por remesa vendida (DEC-036).
/// Incluye producto y lote para la previsualización de DOC y para Reportes.
/// </summary>
public sealed class DetalleVentaDto
{
    public int IdLote { get; init; }

    /// <summary>Medicamento de la remesa. Reportes agrupa y filtra por él (DEC-124).</summary>
    public int IdProducto { get; init; }

    public string NombreProducto { get; init; } = string.Empty;

    public string NumeroLote { get; init; } = string.Empty;

    /// <summary>Marca o laboratorio de la remesa; nula si es un genérico sin marca (DEC-137).</summary>
    public string? Marca { get; init; }

    public int Cantidad { get; init; }

    public decimal PrecioUnitario { get; init; }
}
