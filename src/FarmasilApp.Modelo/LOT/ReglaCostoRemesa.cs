using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.LOT;

/// <summary>
/// Costo por unidad de una remesa (DEC-135). Es opcional: sin costo (<c>null</c>) no es lo mismo que costo cero, que es
/// mercadería que no se pagó.
/// </summary>
public static class ReglaCostoRemesa
{
    /// <summary>DECIMAL(10,4) del diccionario de datos.</summary>
    public const decimal CostoMaximo = 999_999.9999m;

    private const int Decimales = 4;

    /// <summary>
    /// Costo por unidad de lo pagado, o <c>null</c> si no se escribió. Los dos datos van juntos o faltan los dos.
    /// </summary>
    /// <exception cref="ReglaDeNegocioException">Falta uno de los dos datos o alguno no es válido.</exception>
    public static decimal? PorUnidad(decimal? pagado, int? unidadesCompradas)
    {
        if (pagado is null && unidadesCompradas is null)
        {
            return null;
        }

        if (pagado is not { } monto || unidadesCompradas is not { } unidades)
        {
            throw new ReglaDeNegocioException(MensajesLotes.CostoIncompleto);
        }

        if (unidades <= 0)
        {
            throw new ReglaDeNegocioException(MensajesLotes.UnidadesCompradasInvalidas);
        }

        var costo = monto < 0 ? -1 : Redondear(monto / unidades);

        return costo is >= 0 and <= CostoMaximo
            ? costo
            : throw new ReglaDeNegocioException(MensajesLotes.CostoInvalido);
    }

    /// <summary>
    /// Costo de la remesa después de sumarle una entrega, ponderado por las unidades que había y las que entran. Si la
    /// entrega no trae costo, se conserva el que había; si la remesa estaba en cero, toma el de la entrega; si le quedan
    /// unidades de costo desconocido, sigue sin costo.
    /// </summary>
    public static decimal? AlSumar(decimal? costoActual, int stockActual, decimal? costoEntrada, int unidadesEntrada)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(stockActual);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(unidadesEntrada);

        if (costoEntrada is not { } entrada)
        {
            return costoActual;
        }

        if (stockActual == 0)
        {
            return entrada;
        }

        return costoActual is { } actual
            ? Redondear(((actual * stockActual) + (entrada * unidadesEntrada)) / ((decimal)stockActual + unidadesEntrada))
            : null;
    }

    private static decimal Redondear(decimal costo) => decimal.Round(costo, Decimales, MidpointRounding.AwayFromZero);
}
