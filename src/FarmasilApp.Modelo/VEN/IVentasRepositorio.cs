namespace FarmasilApp.Modelo.VEN;

/// <summary>
/// Persistencia propia del módulo VEN (TBL_REGISTRO_VENTAS y TBL_DETALLE_VENTAS).
/// </summary>
public interface IVentasRepositorio
{
    /// <summary>
    /// Ejecuta la operación en una transacción SQL compartida con el <c>ContextoTransaccionSql</c> (DEC-094): las
    /// escrituras de <c>ILotes</c> que se hagan dentro participan de ella. Si la operación lanza una excepción, se
    /// revierte todo y la excepción se propaga.
    /// </summary>
    T EjecutarTransaccion<T>(Func<IVentasUnidadTrabajo, T> operacion);
}
