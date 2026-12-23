using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.LOT;

/// <summary>
/// Escrituras de la ficha de la remesa que comparten una transacción con <c>IInventario.RegistrarCodigo</c> (DEC-137).
/// </summary>
public interface ILotesUnidadTrabajo
{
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
