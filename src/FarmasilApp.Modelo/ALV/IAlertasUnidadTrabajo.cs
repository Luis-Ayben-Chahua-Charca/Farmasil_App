namespace FarmasilApp.Modelo.ALV;

/// <summary>Operaciones ALV que comparten UNA transacción SQL, sin escribir tablas de LOT ni DEV.</summary>
/// <remarks>
/// Toda operación que agrega o quita un retiro de una remesa la reserva antes, con <c>ILotes.Bloquear</c> o
/// <c>ILotes.Reservar</c>, igual que la baja de la remesa (DEC-125).
/// </remarks>
public interface IAlertasUnidadTrabajo
{
    /// <summary>El retiro, reservado hasta que termine la transacción; nulo si no existe.</summary>
    AlertaRetiro? ObtenerRetiro(int idRetiro);
    int Insertar(NuevaAlertaRetiro retiro);
    bool Actualizar(int idRetiro, bool esDefectuoso, string? codigoDigemid);
    bool Eliminar(int idRetiro);

    /// <summary>
    /// Retiros de la remesa. Solo es seguro con la remesa ya reservada en esta transacción: es lo que impide que otra
    /// operación cambie el número después de contarlo.
    /// </summary>
    int ContarRetiros(int idLote);
}
