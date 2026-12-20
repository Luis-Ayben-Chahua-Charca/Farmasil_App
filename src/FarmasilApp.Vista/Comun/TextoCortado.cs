using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace FarmasilApp.Vista.Comun;

/// <summary>
/// Celda de tabla cuyo texto no cabe: termina en puntos suspensivos y ofrece el texto completo en un tooltip (HAL-049,
/// HAL-055, DEC-127). Si cabe, no hay tooltip. Lo activa el estilo común de <c>DataGridCell</c>, en Piezas.xaml.
/// </summary>
public static class TextoCortado
{
    public static readonly DependencyProperty AvisarProperty =
        DependencyProperty.RegisterAttached(
            "Avisar",
            typeof(bool),
            typeof(TextoCortado),
            new PropertyMetadata(false, AlCambiarAvisar));

    public static void SetAvisar(DependencyObject elemento, bool valor)
    {
        elemento.SetValue(AvisarProperty, valor);
    }

    public static bool GetAvisar(DependencyObject elemento)
    {
        return (bool)elemento.GetValue(AvisarProperty);
    }

    private static void AlCambiarAvisar(DependencyObject objeto, DependencyPropertyChangedEventArgs evento)
    {
        if (objeto is not DataGridCell celda)
        {
            return;
        }

        celda.Loaded -= AlCargar;
        celda.MouseEnter -= AlEntrar;
        if (evento.NewValue is true)
        {
            celda.Loaded += AlCargar;
            celda.MouseEnter += AlEntrar;
        }
    }

    private static void AlCargar(object sender, RoutedEventArgs e)
    {
        if (((DataGridCell)sender).Content is TextBlock texto)
        {
            texto.TextTrimming = TextTrimming.CharacterEllipsis;
        }
    }

    private static void AlEntrar(object sender, MouseEventArgs e)
    {
        var celda = (DataGridCell)sender;
        if (celda.Content is TextBlock texto && EstaCortado(texto))
        {
            celda.ToolTip = texto.Text;
        }
        else
        {
            celda.ClearValue(FrameworkElement.ToolTipProperty);
        }
    }

    private static bool EstaCortado(TextBlock texto)
    {
        // Un texto que pasa a otra línea solo se corta si un tramo sin salto no cabe. WPF salta en los espacios y
        // después de un guion, salvo si lo sigue un número: «IBU-VENC-001» se parte en «IBU-» y «VENC-001».
        var partes = texto.TextWrapping == TextWrapping.NoWrap
            ? [texto.Text]
            : Regex.Split(texto.Text, @"\s+|(?<=-)(?!\d)");
        return partes.Any(parte => Ancho(texto, parte) > texto.ActualWidth + 0.5);
    }

    private static double Ancho(TextBlock modelo, string contenido)
    {
        var completo = new TextBlock
        {
            Text = contenido,
            FontFamily = modelo.FontFamily,
            FontSize = modelo.FontSize,
            FontWeight = modelo.FontWeight,
            FontStyle = modelo.FontStyle,
        };
        completo.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        return completo.DesiredSize.Width;
    }
}
