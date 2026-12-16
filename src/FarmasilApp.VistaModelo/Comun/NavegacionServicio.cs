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

        Actual = _proveedor.GetRequiredService<TViewModel>();
    }
}
