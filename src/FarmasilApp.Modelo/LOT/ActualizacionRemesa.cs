using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.LOT;

/// <summary>
/// Datos validados necesarios para actualizar una remesa existente.
/// El medicamento, el estado y la fecha de ingreso no se modifican.
/// </summary>
public sealed class ActualizacionRemesa
{
    public int IdProveedor { get; init; }

    public string NumeroLote { get; init; } = string.Empty;

    public DateOnly FechaVencimiento { get; init; }

    public int StockActual { get; init; }

    /// <summary>Si es genérico o comercial (DEC-137).</summary>
    public TipoMedicamento Tipo { get; init; }

    /// <summary>Marca o laboratorio; nula si es un genérico sin marca.</summary>
    public string? Marca { get; init; }

    /// <summary>Precio de la unidad, el blíster y la caja (DEC-135).</summary>
    public PreciosRemesa Precios { get; init; } = new(0);

    /// <summary>Lo pagado por unidad, ya resuelto: el que se escribió o el que la remesa tenía.</summary>
    public decimal? CostoUnitario { get; init; }
}
