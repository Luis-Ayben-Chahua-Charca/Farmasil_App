using FarmasilApp.Modelo.ALV;

namespace FarmasilApp.VistaModelo.ALV;

/// <summary>
/// Opción de un combo de lote de ALV. En <c>ALV-CMB-FILTRO-LOTE</c> se elige por <see cref="Filtro"/> (DEC-106); en
/// <c>ALV-CMB-LOTE-ALERTA</c>, por <see cref="IdLote"/>, que es nulo si el retiro ya no tiene remesa.
/// </summary>
public sealed class AlertaFiltroLote
{
    /// <summary>La opción «Todos los lotes»: una sola instancia, para que el combo la reconozca como seleccionada.</summary>
    public static AlertaFiltroLote Todos { get; } = new() { Descripcion = "Todos los lotes" };

    public int? IdLote { get; init; }
    public string Descripcion { get; init; } = string.Empty;

    /// <summary>Número de lote y medicamento de la opción; nulo en «Todos los lotes».</summary>
    public FiltroLoteAlerta? Filtro { get; init; }
}
