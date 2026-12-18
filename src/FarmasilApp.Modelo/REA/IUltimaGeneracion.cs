namespace FarmasilApp.Modelo.REA;

/// <summary>
/// Fecha de la última generación automática de la lista, en la configuración local de la aplicación y no en la base
/// (RNF-0010, proceso 2; DEC-120).
/// </summary>
public interface IUltimaGeneracion
{
    /// <summary>La última fecha registrada para la base en uso, o <c>null</c> si no hay ninguna que se pueda leer.</summary>
    DateOnly? Leer();

    void Registrar(DateOnly fecha);
}
