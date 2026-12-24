using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.VEN;

/// <summary>
/// Línea de una venta (TBL_DETALLE_VENTAS): una por remesa y presentación vendida (DEC-036, DEC-135).
/// Incluye producto y lote para la previsualización de DOC y para Reportes.
/// </summary>
public sealed class DetalleVentaDto : IVendidoPorPresentacion
{
    public int IdLote { get; init; }

    /// <summary>Medicamento de la remesa. Reportes agrupa y filtra por él (DEC-124).</summary>
    public int IdProducto { get; init; }

    public string NombreProducto { get; init; } = string.Empty;

    public string NumeroLote { get; init; } = string.Empty;

    /// <summary>Marca o laboratorio de la remesa; nula si es un genérico sin marca (DEC-137).</summary>
    public string? Marca { get; init; }

    public Presentacion Presentacion { get; init; }

    /// <summary>Cuántas presentaciones se vendieron: unidades, blísteres o cajas.</summary>
    public int Cantidad { get; init; }

    /// <summary>Total de unidades de la línea. Reportes suma estas (DEC-135).</summary>
    public int Unidades { get; init; }

    public int UnidadesPorPresentacion => Cantidad == 0 ? 1 : Unidades / Cantidad;

    /// <summary>Precio de una presentación.</summary>
    public decimal PrecioUnitario { get; init; }
}
