using FarmasilApp.Modelo.INV;

namespace FarmasilApp.Modelo.LOT;

/// <summary>
/// Lo que propone un código de barras conocido (DEC-137) y los precios de la última remesa de ese medicamento, tipo y
/// marca, o nulos si no tiene ninguna (DEC-135).
/// </summary>
public sealed record PropuestaDeCodigo(
    CodigoBarrasDto Codigo,
    PreciosRemesa? Precios);
