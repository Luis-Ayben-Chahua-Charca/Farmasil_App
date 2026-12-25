using FarmasilApp.Modelo.Comun;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.Principal;

/// <summary>
/// Opción del menú principal para el rol de la sesión. Todos los módulos aparecen en el menú, pero solo se
/// pueden abrir con los roles que la matriz de permisos les concede. Para los demás la opción queda
/// deshabilitada y <see cref="Motivo"/> explica por qué (RNF-0006, condición 4; DEC-075). <see cref="Abierto"/> marca
/// el módulo que está en pantalla (HAL-057).
/// </summary>
public sealed class ModuloMenuViewModel : ViewModelBase
{
    private readonly Type _pantalla;
    private bool _abierto;

    public ModuloMenuViewModel(ModuloMenu modulo, Rol rolDeLaSesion)
    {
        ArgumentNullException.ThrowIfNull(modulo);

        _pantalla = modulo.Pantalla;
        AutomationId = modulo.AutomationId;
        Nombre = modulo.Nombre;
        Habilitado = modulo.PuedeAbrirsePara(rolDeLaSesion);
        Motivo = Habilitado ? null : $"Solo disponible para {DescribirRoles(modulo.RolesPermitidos)}.";

        // El comando no se puede ejecutar si el rol no tiene permiso: así WPF deshabilita el botón.
        // Si aun así se invoca, no navega: la defensa no depende de la interfaz.
        AbrirCommand = new RelayCommand(
            () =>
            {
                if (Habilitado)
                {
                    modulo.Abrir();
                }
            },
            () => Habilitado);
    }

    /// <summary>Identificador del botón para UI Automation, <c>&lt;MOD&gt;-MNU-MODULO</c> (DEC-105).</summary>
    public string AutomationId { get; }

    public string Nombre { get; }

    public bool Habilitado { get; }

    /// <summary>Si el módulo es el que está en pantalla; el menú lo distingue de los demás (HAL-057).</summary>
    public bool Abierto
    {
        get => _abierto;
        private set => Establecer(ref _abierto, value);
    }

    /// <summary>Marca el módulo como abierto si <paramref name="actual"/> es su pantalla, y lo desmarca si no.</summary>
    public void MarcarSegun(ViewModelBase? actual) => Abierto = actual?.GetType() == _pantalla;

    /// <summary>Por qué el rol de la sesión no puede abrir el módulo; <c>null</c> si puede.</summary>
    public string? Motivo { get; }

    /// <summary>Lo que dice al pasar el cursor una opción que solo muestra un ícono: su nombre, o el motivo (DEC-149).</summary>
    public string Ayuda => Motivo ?? Nombre;

    public RelayCommand AbrirCommand { get; }

    private static string DescribirRoles(IEnumerable<Rol> roles) =>
        string.Join(" y ", roles.Select(rol => rol switch
        {
            Rol.Administrador => "el Administrador",
            Rol.Tecnico => "el Técnico",
            _ => rol.ToString()
        }));
}
