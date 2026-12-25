namespace FarmasilApp.Modelo.Configuracion;

/// <summary>Acceso a <c>TBL_CONFIGURACION</c>, de una sola fila (DEC-147).</summary>
public interface IConfiguracionRepositorio
{
    Aspecto LeerAspecto();

    void GuardarAspecto(Aspecto aspecto);
}
