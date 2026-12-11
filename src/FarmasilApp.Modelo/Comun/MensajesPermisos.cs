namespace FarmasilApp.Modelo.Comun;

/// <summary>
/// Textos de permisos comunes a todos los módulos. Son la única copia: las clases de mensajes de cada
/// módulo y las VistaModelos los toman de aquí (#238).
/// </summary>
public static class MensajesPermisos
{
    /// <summary>Motivo de lo que el rol de la sesión no puede usar: se ve deshabilitado con este texto (DEC-075).</summary>
    public const string SoloAdministrador = "Solo disponible para el Administrador.";

    /// <summary>
    /// Lo que ve la pantalla si una operación llega al servicio sin permiso (AUD-PAN-010). Texto no fijado por la ESP.
    /// </summary>
    public const string OperacionNoPermitida = "No tiene permisos para realizar esta operación.";
}
