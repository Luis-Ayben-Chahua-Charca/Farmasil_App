namespace FarmasilApp.Modelo.ALV;

public sealed class ResultadoAlertas
{
    public int UmbralMeses { get; init; }
    public DateOnly FechaLimite { get; init; }
    /// <summary>Conteo completo del proceso 1 de RNF-0010, sin filtros de interfaz.</summary>
    public int TotalProximasAVencer { get; init; }
    /// <summary>Todos los lotes con alertas, también cerradas, sin aplicar los filtros (HAL-043).</summary>
    public IReadOnlyList<FiltroLoteAlerta> Lotes { get; init; } = Array.Empty<FiltroLoteAlerta>();
    public IReadOnlyList<AlertaConsulta> Alertas { get; init; } = Array.Empty<AlertaConsulta>();
}
