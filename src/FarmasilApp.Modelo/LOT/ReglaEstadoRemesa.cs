using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.LOT;

/// <summary>
/// Regla única del estado de una remesa, ESTADO_LOTE_DERIVADO de ESP-0043 (DEC-034). Vive solo aquí (DEC-112):
/// la usan <see cref="LotesServicio"/> al actualizar una remesa y la implementación SQL de <see cref="ILotes"/>
/// en cada escritura que cambia el stock o el bloqueo, que guarda stock y estado en una sola sentencia.
/// </summary>
public static class ReglaEstadoRemesa
{
    /// <summary>
    /// Estado de la remesa después de cambiar su stock: el bloqueo por devolución se mantiene; sin stock queda
    /// Agotado; una remesa Agotado que recupera stock y no está vencida vuelve a Disponible; en otro caso conserva
    /// su estado.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">El stock es negativo.</exception>
    public static EstadoLote Derivar(
        EstadoLote estadoActual,
        int stock,
        DateOnly fechaVencimiento,
        DateOnly hoy)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(stock);

        if (estadoActual == EstadoLote.BloqueadoPorDevolucion)
        {
            return EstadoLote.BloqueadoPorDevolucion;
        }

        if (stock == 0)
        {
            return EstadoLote.Agotado;
        }

        if (estadoActual == EstadoLote.Agotado
            && fechaVencimiento > hoy)
        {
            return EstadoLote.Disponible;
        }

        return estadoActual;
    }

    /// <summary>
    /// Estado de la remesa al levantar el bloqueo por devolución (<see cref="ILotes.Liberar"/>): Disponible si le
    /// queda stock, Agotado si no. No usa <see cref="Derivar"/>, que mantendría el bloqueo.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">El stock es negativo.</exception>
    public static EstadoLote AlLiberar(int stock)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(stock);

        return stock > 0
            ? EstadoLote.Disponible
            : EstadoLote.Agotado;
    }
}
