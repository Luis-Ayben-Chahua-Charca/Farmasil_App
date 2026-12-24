using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.LOT;

/// <summary>
/// Escrituras de la ficha de la remesa que comparten una transacción con <c>IInventario.RegistrarCodigo</c> (DEC-137).
/// </summary>
public interface ILotesUnidadTrabajo
{
    /// <summary>
    /// Remesa registrada con ese medicamento, número de lote y marca, reservada hasta el final de la transacción, o
    /// <c>null</c> si no hay. En los dos casos nadie más puede registrar esa misma remesa mientras tanto (DEC-135).
    /// </summary>
    RemesaConsulta? ReservarRepetida(int idProducto, string numeroLote, string? marca);

    /// <summary>
    /// Suma una entrega a la remesa: guarda sus existencias, el estado que resulta, los precios y el costo en la misma
    /// sentencia (DEC-034, DEC-135).
    /// </summary>
    void Sumar(int idLote, int stockNuevo, EstadoLote estadoNuevo, PreciosRemesa precios, decimal? costoUnitario);

    /// <summary>ESP-0041. Registra una nueva remesa y devuelve su identificador.</summary>
    int Crear(NuevaRemesa remesa);

    /// <summary>
    /// ESP-0043. Actualiza únicamente los campos editables de la remesa
    /// y persiste el estado derivado en la misma sentencia que el stock.
    /// </summary>
    void Actualizar(
        int idLote,
        ActualizacionRemesa remesa,
        EstadoLote estadoNuevo);
}
