using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.LOT;

/// <summary>
/// Remesa vendible que sugiere <see cref="ILotes.SugerirFefo"/>. Trae el nombre del medicamento
/// y las presentaciones en que se vende: así Ventas no depende de Inventario (VL-04).
/// </summary>
public sealed class RemesaVendibleDto
{
    public int IdLote { get; init; }

    public int IdProducto { get; init; }

    public string NombreMedicamento { get; init; } = string.Empty;

    public string NumeroLote { get; init; } = string.Empty;

    public DateOnly FechaVencimiento { get; init; }

    public int StockActual { get; init; }

    /// <summary>Si es genérico o comercial (DEC-137).</summary>
    public TipoMedicamento Tipo { get; init; }

    /// <summary>Marca o laboratorio; nula si es un genérico sin marca.</summary>
    public string? Marca { get; init; }

    /// <summary>Cómo se vende, con la unidad primero (DEC-135).</summary>
    public IReadOnlyList<PresentacionDto> Presentaciones { get; init; } = Array.Empty<PresentacionDto>();

    /// <summary>Número de lote y marca, para elegirla entre remesas que pueden diferir solo en la marca (DEC-137).</summary>
    public string LoteYMarca => Marca is null ? NumeroLote : $"{NumeroLote} · {Marca}";
}
