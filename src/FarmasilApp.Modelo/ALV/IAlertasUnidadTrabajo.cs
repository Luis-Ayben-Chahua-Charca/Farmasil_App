namespace FarmasilApp.Modelo.ALV;

/// <summary>Operaciones ALV que comparten UNA transacción SQL, sin escribir tablas de LOT ni DEV.</summary>
/// <remarks>
/// Toda operación que agrega o cierra un retiro de una remesa la reserva antes, con <c>ILotes.Bloquear</c> o
/// <c>ILotes.Reservar</c>, igual que la baja de la remesa (DEC-125).
/// </remarks>
public interface IAlertasUnidadTrabajo
{
    /// <summary>El retiro, reservado hasta que termine la transacción; nulo si no existe.</summary>
    AlertaRetiro? ObtenerRetiro(int idRetiro);
    int Insertar(NuevaAlertaRetiro retiro);

    /// <summary>Falso si el retiro no existe o está cerrado: no cambia nada.</summary>
    bool Actualizar(int idRetiro, bool esDefectuoso, string? codigoDigemid);

    /// <summary>Lo conserva con su fecha y su usuario de cierre (DEC-138). Falso si no existe o ya estaba cerrado.</summary>
    bool Cerrar(int idRetiro, DateOnly fecha, int idUsuario);

    /// <summary>
    /// Retiros abiertos de la remesa. Solo es seguro con la remesa ya reservada en esta transacción: es lo que impide que otra
    /// operación cambie el número después de contarlo.
    /// </summary>
    int ContarRetirosAbiertos(int idLote);
}
