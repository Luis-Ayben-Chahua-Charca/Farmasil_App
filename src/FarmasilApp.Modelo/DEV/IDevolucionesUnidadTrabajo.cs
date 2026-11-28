namespace FarmasilApp.Modelo.DEV;

/// <summary>
/// Operaciones de escritura DEV que comparten una única transacción SQL junto con <c>ILotes.Descontar</c> (ESP-0027, PEN-039).
/// </summary>
public interface IDevolucionesUnidadTrabajo
{
    OrdenDevolucionRegistro? ObtenerPorId(int idDevolucion);

    int Crear(NuevaOrdenDevolucion orden);

    void Actualizar(int idDevolucion, ActualizacionOrdenDevolucion actualizacion);

    /// <summary>ESP-0028: elimina el detalle y marca la cabecera con estado 'Eliminada'.</summary>
    void EliminarLogicamente(int idDevolucion);
}
