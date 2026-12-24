using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.LOT;

/// <summary>Presentación en que se vende una remesa, con las unidades que trae y su precio (DEC-135).</summary>
public sealed record PresentacionDto(
    Presentacion Presentacion,
    int Unidades,
    decimal Precio);
