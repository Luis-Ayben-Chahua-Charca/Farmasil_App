namespace FarmasilApp.Modelo.DEV;

/// <summary>
/// Persistencia propia del módulo DEV (TBL_ORDENES_DEVOLUCION y TBL_DETALLE_DEVOLUCION).
/// </summary>
public interface IDevolucionesRepositorio
{
    /// <summary>
    /// Lista las órdenes vigentes (excluyendo 'Eliminada'), opcionalmente filtradas por proveedor.
    /// </summary>
    IReadOnlyList<OrdenDevolucionRegistro> Consultar(int? idProveedor);

    OrdenDevolucionRegistro? ObtenerPorId(int idDevolucion);

    /// <summary>
    /// Ejecuta la operación en una transacción SQL compartida con el <c>ContextoTransaccionSql</c>.
    /// </summary>
    T EjecutarTransaccion<T>(Func<IDevolucionesUnidadTrabajo, T> operacion);
}
