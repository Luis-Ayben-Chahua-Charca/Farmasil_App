using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.Pruebas.VistaModelo;

/// <summary>
/// <see cref="IMensajeServicio"/> de prueba: no abre ventanas, anota lo que se mostró y responde a la confirmación con
/// <see cref="RespuestaConfirmacion"/>. Sirve para probar cualquier VistaModelo que confirme una baja o muestre mensajes.
/// </summary>
internal sealed class MensajeServicioFalso : IMensajeServicio
{
    /// <summary>Lo que responde la dueña en el modal: <c>true</c> es USR-BTN-CONFIRMAR-SI.</summary>
    public bool RespuestaConfirmacion { get; set; } = true;

    public List<(string Modulo, string? Titulo, string Mensaje)> Confirmaciones { get; } = new();

    public List<(string Titulo, string Mensaje)> Exitos { get; } = new();

    /// <summary>Los avisos con ícono de advertencia (DEC-129).</summary>
    public List<(string Titulo, string Mensaje)> Advertencias { get; } = new();

    public List<(string Titulo, string Mensaje)> Errores { get; } = new();

    /// <summary>La acción de cada confirmación: el final del identificador del modal.</summary>
    public List<string> Acciones { get; } = new();

    public bool Confirmar(
        string modulo, string? titulo, string mensaje, string accion = ConfirmacionDialogViewModel.AccionEliminacion)
    {
        Acciones.Add(accion);
        Confirmaciones.Add((modulo, titulo, mensaje));
        return RespuestaConfirmacion;
    }

    /// <summary>Lo que se elige en el modal de la baja antes de responder (DEC-138).</summary>
    public (string? Motivo, string Detalle) MotivoDeBaja { get; set; } = ("Deterioro", string.Empty);

    public bool ConfirmarBaja(string modulo, string mensaje, MotivoBajaViewModel motivo)
    {
        (motivo.OpcionElegida, motivo.Detalle) = MotivoDeBaja;
        return Confirmar(modulo, null, mensaje);
    }

    public void MostrarExito(string titulo, string mensaje) => Exitos.Add((titulo, mensaje));

    public void MostrarAdvertencia(string titulo, string mensaje) => Advertencias.Add((titulo, mensaje));

    public void MostrarError(string titulo, string mensaje) => Errores.Add((titulo, mensaje));
}
