using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.REA;

/// <summary>Fila de TBL_LISTA_REABASTECIMIENTO, tal como está guardada.</summary>
public sealed class ItemReabastecimientoRegistro
{
    public int IdReabastecimiento { get; init; }

    public int IdProducto { get; init; }

    public OrigenReabastecimiento Origen { get; init; }

    public Prioridad Prioridad { get; init; }

    public DateOnly FechaInclusion { get; init; }
}
