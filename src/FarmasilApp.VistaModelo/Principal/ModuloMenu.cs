using System.Text.RegularExpressions;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.Principal;

/// <summary>
/// Módulo registrado para el menú principal: su prefijo, su nombre, la pantalla que abre, cómo se abre y los roles
/// que la matriz de permisos (<c>diseno/07-matriz-permisos.md</c>) le concede para abrirlo. Se registra con
/// <c>AgregarModuloNavegable</c>; la ventana principal arma con él una <see cref="ModuloMenuViewModel"/>
/// para el rol de la sesión.
/// </summary>
public sealed class ModuloMenu
{
    private static readonly Regex FormatoPrefijo = new("^[A-Z]{3}$", RegexOptions.CultureInvariant);

    private readonly Rol[] _rolesPermitidos;

    public ModuloMenu(string prefijo, string nombre, Type pantalla, Action abrir, params Rol[] rolesPermitidos)
    {
        ArgumentNullException.ThrowIfNull(prefijo);
        ArgumentException.ThrowIfNullOrWhiteSpace(nombre);
        ArgumentNullException.ThrowIfNull(pantalla);
        ArgumentNullException.ThrowIfNull(abrir);
        ArgumentNullException.ThrowIfNull(rolesPermitidos);

        if (!FormatoPrefijo.IsMatch(prefijo))
        {
            throw new ArgumentException("El prefijo del módulo son tres letras mayúsculas.", nameof(prefijo));
        }

        if (!typeof(ViewModelBase).IsAssignableFrom(pantalla))
        {
            throw new ArgumentException("La pantalla del módulo debe ser una VistaModelo.", nameof(pantalla));
        }

        if (rolesPermitidos.Length == 0 || rolesPermitidos.Any(rol => !Enum.IsDefined(rol)))
        {
            throw new ArgumentException("Se requieren roles válidos para el módulo.", nameof(rolesPermitidos));
        }

        Prefijo = prefijo;
        Nombre = nombre;
        Pantalla = pantalla;
        Abrir = abrir;
        _rolesPermitidos = rolesPermitidos.Distinct().ToArray();
    }

    /// <summary>Prefijo oficial del módulo que abre, por ejemplo <c>VEN</c> (DEC-105).</summary>
    public string Prefijo { get; }

    /// <summary>Identificador del botón del menú para UI Automation: <c>&lt;MOD&gt;-MNU-MODULO</c> (DEC-105).</summary>
    public string AutomationId => $"{Prefijo}-MNU-MODULO";

    public string Nombre { get; }

    /// <summary>Si va al pie de la barra, junto a «Cerrar sesión», y no entre los módulos (DEC-149).</summary>
    public bool AlPie { get; init; }

    /// <summary>Tipo de la VistaModelo que abre el módulo: con él se sabe si es el módulo en pantalla (HAL-057).</summary>
    public Type Pantalla { get; }

    /// <summary>Navega a la pantalla del módulo.</summary>
    public Action Abrir { get; }

    /// <summary>Roles que pueden abrir el módulo, en el orden en que se registraron.</summary>
    public IReadOnlyList<Rol> RolesPermitidos => _rolesPermitidos;

    public bool PuedeAbrirsePara(Rol rol) => _rolesPermitidos.Contains(rol);
}
