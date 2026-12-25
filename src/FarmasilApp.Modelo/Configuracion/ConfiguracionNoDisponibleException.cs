namespace FarmasilApp.Modelo.Configuracion;

/// <summary>
/// A la base le falta <c>TBL_CONFIGURACION</c>, una de sus columnas o su fila: es anterior a la aplicación (DEC-148).
/// Reintentar no sirve.
/// </summary>
public sealed class ConfiguracionNoDisponibleException : Exception
{
    public ConfiguracionNoDisponibleException(Exception? causa = null)
        : base("TBL_CONFIGURACION no existe o está incompleta: la base es anterior a la aplicación.", causa)
    {
    }
}
