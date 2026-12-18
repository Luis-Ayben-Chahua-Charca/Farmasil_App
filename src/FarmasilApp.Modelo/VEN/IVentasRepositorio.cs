namespace FarmasilApp.Modelo.VEN;

/// <summary>
/// Persistencia propia del módulo VEN (TBL_REGISTRO_VENTAS y TBL_DETALLE_VENTAS): el registro de la venta (ESP-0001) y
/// su lectura (ESP-0002 e <see cref="IVentas"/>).
/// </summary>
public interface IVentasRepositorio
{
    /// <summary>
    /// Ejecuta la operación en una transacción SQL compartida con el <c>ContextoTransaccionSql</c> (DEC-094): las
    /// escrituras de <c>ILotes</c> que se hagan dentro participan de ella. Si la operación lanza una excepción, se
    /// revierte todo y la excepción se propaga.
    /// </summary>
    T EjecutarTransaccion<T>(Func<IVentasUnidadTrabajo, T> operacion);

    /// <summary>
    /// Ventas con <c>fecha_hora</c> en [<paramref name="desde"/>, <paramref name="hasta"/>), cada una con sus líneas
    /// (DEC-037). Un límite nulo no filtra. Con <paramref name="ids"/> solo devuelve esas ventas, y con
    /// <paramref name="idsExcluidos"/> todas menos esas; nulos no filtran (DEC-116). Solo lee: no modifica nada.
    /// </summary>
    IReadOnlyList<VentaGuardada> Consultar(
        DateTime? desde,
        DateTime? hasta,
        IReadOnlyCollection<int>? ids,
        IReadOnlyCollection<int>? idsExcluidos);

    /// <summary>Venta con ese identificador y sus líneas, o <c>null</c> si no existe.</summary>
    VentaGuardada? Obtener(int idVenta);

    /// <summary>Identificadores distintos de las remesas que figuran en alguna venta (DEC-110).</summary>
    IReadOnlyList<int> LotesVendidos();
}
