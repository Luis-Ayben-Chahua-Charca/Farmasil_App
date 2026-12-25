namespace FarmasilApp.Modelo.Configuracion;

/// <summary>Textos de la pantalla Configuración (DEC-147, DEC-148).</summary>
public static class MensajesConfiguracion
{
    public const string Titulo = "Configuración";

    public const string Guardada = "Configuración guardada correctamente";

    public const string Restablecida = "Aspecto restablecido correctamente";

    public const string ErrorLectura = "No se pudo leer el aspecto guardado. Puede elegir uno y guardarlo.";

    /// <summary>La base es anterior a la aplicación: no se invita a guardar (DEC-148).</summary>
    public const string BaseSinActualizar =
        "Falta actualizar la base de datos: por ahora no se puede cambiar el aspecto. "
        + "Avise a la persona responsable del sistema.";

    public const string ErrorGuardado = "No se pudo guardar la configuración. Inténtelo nuevamente.";
}
