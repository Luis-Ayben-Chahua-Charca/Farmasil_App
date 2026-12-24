using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.LOT;

/// <summary>
/// Un cambio del stock de una remesa: quién, cuándo y por qué (DEC-138). Se guarda en la misma transacción que el stock y
/// no se edita ni se borra. La suma de las unidades de una remesa es su stock.
/// </summary>
/// <param name="Unidades">Con signo: positivas si entran, negativas si salen.</param>
/// <param name="StockResultante">Lo que queda en la remesa después del cambio.</param>
/// <param name="CostoUnitario">El de la entrada en un 'Ingreso' y el de la remesa después del cambio en los demás; nulo si
/// no se conoce.</param>
/// <param name="Motivo">Solo y siempre en una 'Baja'.</param>
public sealed record MovimientoRemesa(
    TipoMovimientoLote Tipo,
    int Unidades,
    int StockResultante,
    decimal? CostoUnitario,
    DateTime FechaHora,
    int IdUsuario,
    MotivoBaja? Motivo = null,
    string? Detalle = null);

/// <summary>Fila del historial de una remesa, con el nombre de quien hizo el cambio (ESP-0057).</summary>
public sealed record MovimientoConsulta(MovimientoRemesa Movimiento, string Usuario);
