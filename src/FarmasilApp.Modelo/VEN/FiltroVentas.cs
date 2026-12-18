namespace FarmasilApp.Modelo.VEN;

/// <summary>
/// Criterios de <see cref="IVentas.ConsultarVentas"/>. Todos son opcionales y se combinan con «y».
/// </summary>
public sealed class FiltroVentas
{
    /// <summary>Primer día incluido, desde las 00:00.</summary>
    public DateOnly? Desde { get; init; }

    /// <summary>Último día incluido, hasta el final del día.</summary>
    public DateOnly? Hasta { get; init; }

    /// <summary>Solo las ventas con alguna remesa de este medicamento.</summary>
    public int? IdProducto { get; init; }

    /// <summary>
    /// Solo las ventas con estos identificadores; los que no existen se ignoran. <c>null</c> no filtra. Una colección
    /// vacía no devuelve ninguna venta: no significa «todas» (DEC-116).
    /// </summary>
    public IReadOnlyCollection<int>? Ids { get; init; }

    /// <summary>Todas menos las ventas con estos identificadores. <c>null</c> o vacía no excluye ninguna (DEC-116).</summary>
    public IReadOnlyCollection<int>? IdsExcluidos { get; init; }

    /// <summary>Rechaza los criterios que no cumplen el contrato de <see cref="IVentas.ConsultarVentas"/>.</summary>
    internal void Validar()
    {
        if (Desde > Hasta)
        {
            throw new ArgumentException("La fecha inicial no puede ser posterior a la final.");
        }

        if (IdProducto is { } idProducto)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idProducto);
        }

        foreach (var id in Ids ?? [])
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, nameof(Ids));
        }

        foreach (var id in IdsExcluidos ?? [])
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, nameof(IdsExcluidos));
        }
    }
}
