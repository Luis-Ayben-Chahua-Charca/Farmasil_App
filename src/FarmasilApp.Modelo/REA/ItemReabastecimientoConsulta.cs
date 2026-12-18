using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.REA;

/// <summary>Ítem de la lista con los datos de su medicamento y las cantidades calculadas (ESP-0046).</summary>
public sealed class ItemReabastecimientoConsulta
{
    public int IdReabastecimiento { get; init; }

    public int IdProducto { get; init; }

    public string NombreMedicamento { get; init; } = string.Empty;

    public OrigenReabastecimiento Origen { get; init; }

    public Prioridad Prioridad { get; init; }

    public DateOnly FechaInclusion { get; init; }

    public int StockVendible { get; init; }

    public int StockMinimo { get; init; }

    /// <summary>Calculada; no se guarda (PEN-033).</summary>
    public int CantidadSugerida => ReglaReabastecimiento.CantidadSugerida(StockMinimo, StockVendible);
}
