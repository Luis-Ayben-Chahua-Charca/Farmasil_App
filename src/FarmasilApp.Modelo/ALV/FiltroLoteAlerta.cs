namespace FarmasilApp.Modelo.ALV;

/// <summary>
/// Lote elegido en <c>ALV-CMB-FILTRO-LOTE</c> (ESP-0013, DEC-106): el número de lote, la marca y el medicamento tal como
/// los muestra la consulta, es decir, las copias del retiro o los datos de la remesa. Dos remesas pueden diferir solo en la
/// marca (DEC-137).
/// </summary>
public sealed record FiltroLoteAlerta(string NumeroLote, string? Marca, string Medicamento);
