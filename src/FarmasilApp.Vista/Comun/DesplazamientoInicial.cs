using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace FarmasilApp.Vista.Comun;

/// <summary>
/// Vuelve al inicio de una lista con desplazamiento cada vez que se carga de nuevo. Sin esto WPF conserva la posición
/// anterior, y las casillas marcadas, que van primero, podrían quedar fuera de la vista (DEC-136).
/// </summary>
public static class DesplazamientoInicial
{
    public static readonly DependencyProperty AlRecargarProperty = DependencyProperty.RegisterAttached(
        "AlRecargar", typeof(bool), typeof(DesplazamientoInicial), new PropertyMetadata(false, AlCambiar));

    public static bool GetAlRecargar(DependencyObject elemento) => (bool)elemento.GetValue(AlRecargarProperty);

    public static void SetAlRecargar(DependencyObject elemento, bool valor) => elemento.SetValue(AlRecargarProperty, valor);

    private static void AlCambiar(DependencyObject elemento, DependencyPropertyChangedEventArgs e)
    {
        if (elemento is not ListBox lista || e.NewValue is not true)
        {
            return;
        }

        ((INotifyCollectionChanged)lista.Items).CollectionChanged += (_, cambio) =>
        {
            // Después de agregar todas las filas: la lista se vacía primero y se llena a continuación.
            if (cambio.Action == NotifyCollectionChangedAction.Reset)
            {
                lista.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () =>
                {
                    if (lista.Items.Count > 0)
                    {
                        lista.ScrollIntoView(lista.Items[0]);
                    }
                });
            }
        };
    }
}
