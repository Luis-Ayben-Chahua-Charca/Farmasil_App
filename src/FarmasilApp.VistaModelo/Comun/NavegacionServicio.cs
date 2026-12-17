using Microsoft.Extensions.DependencyInjection;

namespace FarmasilApp.VistaModelo.Comun;

/// <inheritdoc cref="INavegacionServicio"/>
public class NavegacionServicio : ViewModelBase, INavegacionServicio
{
    private readonly IServiceProvider _proveedor;
    private ViewModelBase? _actual;

    public NavegacionServicio(IServiceProvider proveedor)
    {
        _proveedor = proveedor ?? throw new ArgumentNullException(nameof(proveedor));
    }

    public ViewModelBase? Actual
    {
        get => _actual;
        private set => Establecer(ref _actual, value);
    }

    public void NavegarA<TViewModel>() where TViewModel : ViewModelBase
    {
        // HAL-056: pulsar en el menú el módulo abierto no lo reemplaza. Una VistaModelo nueva del mismo tipo reutilizaría
        // la vista ya cargada, que no vuelve a inicializarse, y se perderían los datos y la ficha en edición.
        if (Actual?.GetType() == typeof(TViewModel))
        {
            return;
        }

        // OBS-001: las VistaModelo son transitorias y cerrar sesión lleva al inicio de sesión, así que al volver a un
        // módulo se crea una nueva, que lee el rol de la sesión nueva. Por eso lo que depende del rol, como
        // MotivoAccionesAdministrador, se calcula al crearse y no avisa de cambios (CambioDeSesionPruebas).
        Actual = _proveedor.GetRequiredService<TViewModel>();
    }
}
