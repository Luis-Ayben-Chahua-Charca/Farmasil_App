namespace FarmasilApp.Modelo.ALV;

/// <summary>
/// Lote elegido en <c>ALV-CMB-FILTRO-LOTE</c> (ESP-0013, DEC-106): el número de lote y el medicamento tal como los
/// muestra la consulta, es decir, las copias del retiro o el nombre del producto de la remesa. No usa <c>id_lote</c>,
/// que es nulo en un retiro cuya remesa se eliminó (DEC-006).
/// </summary>
public sealed record FiltroLoteAlerta(string NumeroLote, string Medicamento);
