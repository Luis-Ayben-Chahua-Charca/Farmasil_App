namespace FarmasilApp.Modelo.LOT;

/// <summary>
/// Lo que devuelve <see cref="ILotes.Reservar"/>: vale hasta que termine la transacción de quien reservó, porque nadie más
/// puede cambiar la remesa mientras tanto (DEC-125, DEC-138).
/// </summary>
public sealed record RemesaReservadaDto(DateOnly FechaVencimiento, int StockActual);
