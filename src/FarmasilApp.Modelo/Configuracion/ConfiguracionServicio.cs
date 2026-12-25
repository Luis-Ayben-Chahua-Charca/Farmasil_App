using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.Seguridad;

namespace FarmasilApp.Modelo.Configuracion;

/// <summary>
/// Configuración de la aplicación. Es transversal, como el inicio de sesión: no es un módulo ni una dependencia de negocio
/// (DEC-147).
/// </summary>
public sealed class ConfiguracionServicio
{
    private readonly IConfiguracionRepositorio _repositorio;
    private readonly ISesion _sesion;

    public ConfiguracionServicio(IConfiguracionRepositorio repositorio, ISesion sesion)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        _sesion = sesion ?? throw new ArgumentNullException(nameof(sesion));
    }

    /// <summary>No exige sesión: se lee antes de iniciarla, para mostrar el inicio de sesión con su aspecto.</summary>
    public Aspecto LeerAspecto() => _repositorio.LeerAspecto();

    /// <exception cref="AccesoDenegadoException">La sesión no es de un Administrador, o no hay sesión.</exception>
    public void GuardarAspecto(Aspecto aspecto)
    {
        _sesion.ExigirRol(Rol.Administrador);
        ArgumentNullException.ThrowIfNull(aspecto);
        if (!Enum.IsDefined(aspecto.Estilo))
        {
            throw new ArgumentOutOfRangeException(nameof(aspecto), aspecto.Estilo, "Estilo desconocido.");
        }

        _repositorio.GuardarAspecto(aspecto);
    }
}
