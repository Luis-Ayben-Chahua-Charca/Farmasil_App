using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.LOT;

/// <summary>
/// Escrituras de la ficha de la remesa que comparten una transacción con <c>IInventario.RegistrarCodigo</c> (DEC-137).
/// </summary>
/// <remarks>
/// Cada operación que cambia el stock guarda el movimiento que recibe en la misma transacción: el stock de la remesa es
/// siempre <see cref="MovimientoRemesa.StockResultante"/> (DEC-138).
/// </remarks>
public interface ILotesUnidadTrabajo
{
    /// <summary>
    /// La remesa, reservada hasta el final de la transacción, o <c>null</c> si no existe. Con ella se comprueba que nadie
    /// cambió el stock que mostraba la ficha (DEC-138).
    /// </summary>
    RemesaConsulta? Reservar(int idLote);

    /// <summary>
    /// Remesa registrada con ese medicamento, número de lote y marca, reservada hasta el final de la transacción, o
    /// <c>null</c> si no hay. En los dos casos nadie más puede registrar esa misma remesa mientras tanto (DEC-135).
    /// </summary>
    RemesaConsulta? ReservarRepetida(int idProducto, string numeroLote, string? marca);

    /// <summary>
    /// Suma una entrega a la remesa: guarda sus existencias, el estado que resulta, los precios y el costo en la misma
    /// sentencia (DEC-034, DEC-135).
    /// </summary>
    void Sumar(
        int idLote, EstadoLote estadoNuevo, PreciosRemesa precios, decimal? costoUnitario, MovimientoRemesa ingreso);

    /// <summary>ESP-0041. Registra una nueva remesa y devuelve su identificador.</summary>
    int Crear(NuevaRemesa remesa, MovimientoRemesa ingreso);

    /// <summary>
    /// ESP-0043. Actualiza únicamente los campos editables de la remesa
    /// y persiste el estado derivado en la misma sentencia que el stock.
    /// </summary>
    /// <param name="ajuste">El cambio de las existencias, o <c>null</c> si no cambian.</param>
    void Actualizar(
        int idLote,
        ActualizacionRemesa remesa,
        EstadoLote estadoNuevo,
        MovimientoRemesa? ajuste);

    /// <summary>ESP-0044. Deja la remesa sin existencias, con ese estado. No la borra (DEC-138).</summary>
    void DarDeBaja(int idLote, EstadoLote estadoNuevo, MovimientoRemesa baja);
}
