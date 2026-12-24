using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.LOT;

/// <summary>
/// Remesa completa usada por el módulo LOT para consulta, selección y edición.
/// </summary>
public sealed class RemesaConsulta
{
    public int IdLote { get; init; }

    public int IdProducto { get; init; }

    public string NombreMedicamento { get; init; } = string.Empty;

    public string NumeroLote { get; init; } = string.Empty;

    public DateOnly FechaVencimiento { get; init; }

    public int StockActual { get; init; }

    public EstadoLote Estado { get; init; }

    public DateOnly FechaIngreso { get; init; }

    public int IdProveedor { get; init; }

    /// <summary>Si es genérico o comercial (DEC-137).</summary>
    public TipoMedicamento Tipo { get; init; }

    /// <summary>Marca o laboratorio; nula si es un genérico sin marca.</summary>
    public string? Marca { get; init; }

    /// <summary>Precio de la unidad, el blíster y la caja (DEC-135).</summary>
    public PreciosRemesa Precios { get; init; } = new(0);

    /// <summary>Lo pagado por unidad; nulo si no se conoce. No sale de Lotes en ningún DTO (DEC-135).</summary>
    public decimal? CostoUnitario { get; init; }
}
