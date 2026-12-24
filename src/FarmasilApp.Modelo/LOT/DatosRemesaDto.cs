using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.LOT;

/// <summary>
/// Datos de una remesa (TBL_LOTES) para los módulos que la consultan sin ser su dueño: Ventas, Devoluciones,
/// Alertas de Vencimiento y Reabastecimiento (DEC-057). Ventas usa <see cref="IdProducto"/> para filtrar su consulta por
/// medicamento sin leer TBL_LOTES (DEC-110).
/// </summary>
public sealed class DatosRemesaDto
{
    public int IdLote { get; init; }

    /// <summary>Medicamento de la remesa (TBL_LOTES.id_producto).</summary>
    public int IdProducto { get; init; }

    public string NumeroLote { get; init; } = string.Empty;

    public DateOnly FechaVencimiento { get; init; }

    public string NombreMedicamento { get; init; } = string.Empty;

    public int IdProveedor { get; init; }

    public EstadoLote EstadoLote { get; init; }

    public int StockActual { get; init; }

    /// <summary>Si es genérico o comercial (DEC-137).</summary>
    public TipoMedicamento Tipo { get; init; }

    /// <summary>Marca o laboratorio; nula si es un genérico sin marca.</summary>
    public string? Marca { get; init; }

    /// <summary>Cómo se vende, con la unidad primero (DEC-135). Ventas las ofrece al corregir una venta.</summary>
    public IReadOnlyList<PresentacionDto> Presentaciones { get; init; } = Array.Empty<PresentacionDto>();

    /// <summary>Número de lote y marca, para elegirla entre remesas que pueden diferir solo en la marca (DEC-137).</summary>
    public string LoteYMarca => Marca is null ? NumeroLote : $"{NumeroLote} · {Marca}";
}
