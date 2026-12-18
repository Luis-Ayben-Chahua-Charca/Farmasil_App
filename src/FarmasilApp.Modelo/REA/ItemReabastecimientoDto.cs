using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.REA;

/// <summary>
/// Ítem de la lista de reabastecimiento que ofrece <see cref="IReabastecimiento"/> (TBL_LISTA_REABASTECIMIENTO).
/// </summary>
public sealed class ItemReabastecimientoDto
{
    public int IdProducto { get; init; }

    public OrigenReabastecimiento Origen { get; init; }

    public Prioridad Prioridad { get; init; }

    public DateOnly FechaInclusion { get; init; }

    /// <summary>
    /// Lo que falta para llegar al stock mínimo, según <see cref="ReglaReabastecimiento"/>. Se calcula en cada consulta
    /// y no se guarda (PEN-033, DEC-091).
    /// </summary>
    public int CantidadSugerida { get; init; }
}
