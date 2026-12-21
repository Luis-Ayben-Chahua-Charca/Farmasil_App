namespace FarmasilApp.VistaModelo.Comun;

/// <summary>Presenta confirmaciones y mensajes de resultado desde la capa de presentación.</summary>
public interface IMensajeServicio
{
    /// <summary>
    /// Muestra el modal común de confirmación del módulo con el mensaje de su especificación.
    /// Si <paramref name="titulo"/> es nulo o vacío, usa el título del mockup ART-MKP-CONFIRM-0001.
    /// </summary>
    /// <param name="accion">Final del identificador del modal, <c>[MODULO]-MDL-CONFIRMAR-[ACCION]</c>: la baja, salvo que
    /// se indique otra (DEC-131).</param>
    bool Confirmar(
        string modulo, string? titulo, string mensaje, string accion = ConfirmacionDialogViewModel.AccionEliminacion);

    void MostrarExito(string titulo, string mensaje);

    void MostrarError(string titulo, string mensaje);
}
