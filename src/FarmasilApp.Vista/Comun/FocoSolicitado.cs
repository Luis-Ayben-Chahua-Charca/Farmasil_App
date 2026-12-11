using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace FarmasilApp.Vista.Comun;

/// <summary>
/// Da el foco del teclado a un control cuando la VistaModelo lo pide, sin código en el code-behind.
/// </summary>
/// <remarks>
/// Cuando la propiedad enlazada pasa a verdadero, el control recibe el foco. Se hace en la cola del Dispatcher para
/// que antes se apliquen los cambios de habilitación del mismo ciclo (un control inhabilitado no puede recibirlo).
/// Uso: <c>comun:FocoSolicitado.Cuando="{Binding EnfocarContrasena}"</c> (HAL-003).
/// </remarks>
public static class FocoSolicitado
{
    public static readonly DependencyProperty CuandoProperty =
        DependencyProperty.RegisterAttached(
            "Cuando",
            typeof(bool),
            typeof(FocoSolicitado),
            new PropertyMetadata(false, AlCambiar));

    public static bool GetCuando(DependencyObject elemento)
    {
        return (bool)elemento.GetValue(CuandoProperty);
    }

    public static void SetCuando(DependencyObject elemento, bool valor)
    {
        elemento.SetValue(CuandoProperty, valor);
    }

    private static void AlCambiar(DependencyObject objeto, DependencyPropertyChangedEventArgs evento)
    {
        if (objeto is not UIElement elemento || evento.NewValue is not true)
        {
            return;
        }

        elemento.Dispatcher.BeginInvoke(
            DispatcherPriority.Input,
            () =>
            {
                if (elemento.IsEnabled && elemento.IsVisible)
                {
                    elemento.Focus();
                    Keyboard.Focus(elemento);
                }
            });
    }
}
