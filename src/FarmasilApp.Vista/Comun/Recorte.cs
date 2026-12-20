using System.Windows;
using System.Windows.Media;

namespace FarmasilApp.Vista.Comun;

/// <summary>
/// Recorta el contenido de un elemento con esquinas redondeadas. Un <c>Border</c> con <c>CornerRadius</c> no recorta a
/// sus hijos, así que la cabecera y las filas de una tabla taparían las esquinas (DEC-127).
/// </summary>
public static class Recorte
{
    public static readonly DependencyProperty RadioProperty =
        DependencyProperty.RegisterAttached(
            "Radio",
            typeof(CornerRadius),
            typeof(Recorte),
            new PropertyMetadata(default(CornerRadius), AlCambiarRadio));

    public static void SetRadio(DependencyObject elemento, CornerRadius valor)
    {
        elemento.SetValue(RadioProperty, valor);
    }

    public static CornerRadius GetRadio(DependencyObject elemento)
    {
        return (CornerRadius)elemento.GetValue(RadioProperty);
    }

    private static void AlCambiarRadio(DependencyObject objeto, DependencyPropertyChangedEventArgs evento)
    {
        if (objeto is not FrameworkElement elemento)
        {
            return;
        }

        elemento.SizeChanged -= AlCambiarTamano;
        elemento.SizeChanged += AlCambiarTamano;
        Recortar(elemento);
    }

    private static void AlCambiarTamano(object sender, SizeChangedEventArgs e)
    {
        Recortar((FrameworkElement)sender);
    }

    private static void Recortar(FrameworkElement elemento)
    {
        // El borde de la pieza mide 1: el contenido queda por dentro y su radio es uno menos.
        var radio = Math.Max(0, GetRadio(elemento).TopLeft - 1);
        elemento.Clip = new RectangleGeometry(new Rect(elemento.RenderSize), radio, radio);
    }
}
