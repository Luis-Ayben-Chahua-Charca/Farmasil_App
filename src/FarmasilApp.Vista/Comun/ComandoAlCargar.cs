using System.Windows;
using System.Windows.Input;

namespace FarmasilApp.Vista.Comun;

/// <summary>
/// Ejecuta un comando cuando el elemento se carga.
/// Permite mantener las vistas sin lógica en el code-behind.
/// </summary>
/// <remarks>
/// Si el comando cambia con el elemento ya cargado, por ejemplo porque la vista se reutiliza con otra VistaModelo del
/// mismo tipo, se ejecuta el comando nuevo: <c>Loaded</c> no se repite y la VistaModelo nueva quedaría sin inicializar
/// (HAL-056). En la carga normal el comando llega antes de <c>Loaded</c> y se ejecuta una sola vez.
/// </remarks>
public static class ComandoAlCargar
{
    public static readonly DependencyProperty CommandProperty =
        DependencyProperty.RegisterAttached(
            "Command",
            typeof(ICommand),
            typeof(ComandoAlCargar),
            new PropertyMetadata(null, AlCambiarCommand));

    public static void SetCommand(
        DependencyObject elemento,
        ICommand? valor)
    {
        elemento.SetValue(CommandProperty, valor);
    }

    public static ICommand? GetCommand(
        DependencyObject elemento)
    {
        return (ICommand?)elemento.GetValue(CommandProperty);
    }

    private static void AlCambiarCommand(
        DependencyObject objeto,
        DependencyPropertyChangedEventArgs evento)
    {
        if (objeto is not FrameworkElement elemento)
        {
            return;
        }

        elemento.Loaded -= AlCargar;

        if (evento.NewValue is not ICommand comando)
        {
            return;
        }

        elemento.Loaded += AlCargar;

        if (elemento.IsLoaded && comando.CanExecute(null))
        {
            comando.Execute(null);
        }
    }

    private static void AlCargar(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is FrameworkElement elemento
            && GetCommand(elemento) is ICommand comando
            && comando.CanExecute(null))
        {
            comando.Execute(null);
        }
    }
}
