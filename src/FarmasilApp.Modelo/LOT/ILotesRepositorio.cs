using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.LOT;

/// <summary>
/// Persistencia propia del módulo LOT para ESP-0041 a ESP-0044.
/// LOT escribe únicamente TBL_LOTES y puede leer las tablas de devoluciones
/// para las precondiciones autorizadas por DEC-055.
/// </summary>
public interface ILotesRepositorio
{
    /// <summary>
    /// Consulta las remesas aplicando únicamente los filtros informados,
    /// ordenadas por fecha de vencimiento ascendente.
    /// </summary>
    IReadOnlyList<RemesaConsulta> Consultar(
        int? idProducto,
        string? numeroLote,
        EstadoLote? estado);

    /// <summary>Obtiene una remesa por identificador o null si no existe.</summary>
    RemesaConsulta? ObtenerPorId(int idLote);

    /// <summary>
    /// Indica si el producto ya tiene una remesa con ese número de lote y esa marca (DEC-137). Sin marca es un valor más.
    /// excluirIdLote permite validar una actualización sin colisionar consigo misma.
    /// </summary>
    bool ExisteNumeroLote(
        int idProducto,
        string numeroLote,
        string? marca,
        int? excluirIdLote = null);

    /// <summary>Marcas ya usadas en las remesas de cada medicamento, por nombre, para <c>LOT-CMB-MARCA</c> (DEC-137).</summary>
    IReadOnlyDictionary<int, IReadOnlyList<string>> MarcasPorMedicamento();

    /// <summary>
    /// Precios de la última remesa registrada de ese medicamento, tipo y marca, en cualquier estado, o <c>null</c> si no
    /// hay ninguna (DEC-135).
    /// </summary>
    PreciosRemesa? UltimosPrecios(int idProducto, TipoMedicamento tipo, string? marca);

    /// <summary>
    /// Ejecuta la operación en una transacción SQL compartida con el <c>ContextoTransaccionSql</c> (DEC-094). Se confirma
    /// al terminar y se revierte si la operación falla.
    /// </summary>
    T EjecutarTransaccion<T>(Func<ILotesUnidadTrabajo, T> operacion);

    /// <summary>
    /// Indica si la remesa aparece en cualquier detalle de devolución,
    /// independientemente del estado de la orden.
    /// </summary>
    bool TieneDetalleDevolucion(int idLote);

    /// <summary>
    /// Cantidad total comprometida para la remesa en órdenes de devolución pendientes.
    /// </summary>
    int CantidadComprometidaPendiente(int idLote);

    /// <summary>
    /// Indica si la remesa participa en alguna orden de devolución pendiente.
    /// </summary>
    bool TieneDevolucionPendiente(int idLote);

    /// <summary>
    /// ESP-0044. Intenta el borrado físico y, si una referencia lo impide,
    /// aplica la baja lógica según DEC-009 y DEC-029.
    /// </summary>
    ResultadoBajaRemesa DarDeBaja(int idLote);
}
