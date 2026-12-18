using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.Seguridad;

/// <summary>
/// Sesión activa. Aspecto transversal, no dependencia de negocio (contexto de arquitectura, §4):
/// da la autoría de las operaciones y el rol (RNF-0006). Firma formal: matriz de interfaces, sección 5 bis (DEC-069).
/// </summary>
public interface ISesion
{
    /// <summary>Usuario de la sesión activa, sin el hash de su contraseña.</summary>
    SesionUsuario UsuarioActual { get; }

    /// <summary>
    /// Exige que la sesión tenga exactamente este rol. Es una defensa adicional: la interfaz
    /// ya oculta o inhabilita lo que el rol no puede usar (DEC-050).
    /// </summary>
    /// <exception cref="AccesoDenegadoException">La sesión tiene otro rol.</exception>
    void ExigirRol(Rol rol);

    /// <summary>
    /// Exige que el rol de la sesión sea uno de los indicados. Es la única comprobación de varios roles: los módulos
    /// no comparan el rol por su cuenta (DEC-111). Misma defensa adicional que <see cref="ExigirRol"/> (DEC-050).
    /// </summary>
    /// <exception cref="ArgumentException">No se indicó ningún rol.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Alguno de los roles indicados no existe.</exception>
    /// <exception cref="AccesoDenegadoException">El rol de la sesión no está entre los indicados, o no hay sesión.</exception>
    void ExigirAlgunRol(params Rol[] roles)
    {
        ArgumentNullException.ThrowIfNull(roles);
        if (roles.Length == 0)
        {
            throw new ArgumentException("Indique al menos un rol.", nameof(roles));
        }

        foreach (var rol in roles)
        {
            if (!Enum.IsDefined(rol))
            {
                throw new ArgumentOutOfRangeException(nameof(roles), rol, "Rol desconocido.");
            }
        }

        var rolActual = UsuarioActual.Rol;
        if (!roles.Contains(rolActual))
        {
            throw new AccesoDenegadoException(
                $"La operación exige uno de estos roles: {string.Join(", ", roles)}; la sesión tiene el rol {rolActual}.");
        }

        ExigirRol(rolActual);
    }
}
