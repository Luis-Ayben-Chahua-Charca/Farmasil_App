namespace FarmasilApp.Modelo.Configuracion;

/// <summary>Acceso a <c>TBL_CONFIGURACION</c>, de una sola fila (DEC-147).</summary>
/// <exception cref="ConfiguracionNoDisponibleException">A la base le falta la tabla, una columna o su fila (DEC-148).</exception>
public interface IConfiguracionRepositorio
{
    Aspecto LeerAspecto();

    void GuardarAspecto(Aspecto aspecto);
}
