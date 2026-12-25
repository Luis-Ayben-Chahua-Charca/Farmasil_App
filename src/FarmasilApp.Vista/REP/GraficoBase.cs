using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.Vista.REP;

/// <summary>
/// Lo común de los gráficos dibujados con figuras de WPF (DEC-124): los textos, la etiqueta que aparece al pasar el
/// mouse y el par de automatización que hace visible su identificador GRF.
/// </summary>
public abstract class GraficoBase : FrameworkElement
{
    // Los colores que siguen al estilo de la aplicación (DEC-147). Al cambiarlo, el gráfico se vuelve a dibujar.
    private static readonly DependencyProperty PincelRotulosProperty = RegistrarPincel(nameof(PincelRotulos));
    private static readonly DependencyProperty PincelGuiasProperty = RegistrarPincel(nameof(PincelGuias));
    private static readonly DependencyProperty PincelFondoProperty = RegistrarPincel(nameof(PincelFondo));
    private static readonly DependencyProperty PincelTotalProperty = RegistrarPincel(nameof(PincelTotal));
    private static readonly DependencyProperty PincelSenalProperty = RegistrarPincel(nameof(PincelSenal));

    private const double DistanciaAlCursor = 16;

    private readonly ToolTip _etiqueta;
    private int _elementoSenalado = -1;

    protected GraficoBase()
    {
        _etiqueta = new ToolTip { Placement = PlacementMode.Relative, PlacementTarget = this, IsHitTestVisible = false };
        Unloaded += (_, _) => Senalar(-1, default);
        SetResourceReference(PincelRotulosProperty, "PincelSecundario");
        SetResourceReference(PincelGuiasProperty, "PincelBorde");
        SetResourceReference(PincelFondoProperty, "PincelSuperficie");
        SetResourceReference(PincelTotalProperty, "PincelTextoFuerte");
        SetResourceReference(PincelSenalProperty, "PincelBordeCampo");
    }

    /// <summary>Texto de los ejes.</summary>
    protected Brush PincelRotulos => (Brush)GetValue(PincelRotulosProperty);

    protected Brush PincelGuias => (Brush)GetValue(PincelGuiasProperty);

    /// <summary>Superficie sobre la que se dibuja: separa los sectores y rodea los puntos.</summary>
    protected Brush PincelFondo => (Brush)GetValue(PincelFondoProperty);

    /// <summary>Línea del total cuando hay líneas de usuario (DEC-143).</summary>
    protected Brush PincelTotal => (Brush)GetValue(PincelTotalProperty);

    /// <summary>Línea vertical del elemento señalado.</summary>
    protected Brush PincelSenal => (Brush)GetValue(PincelSenalProperty);

    /// <summary>Elemento bajo el mouse, o -1.</summary>
    protected int ElementoSenalado => _elementoSenalado;

    /// <summary>Elemento del gráfico en esa posición, o -1.</summary>
    protected abstract int ElementoEn(Point posicion);

    /// <summary>Título y líneas de la etiqueta de ese elemento.</summary>
    protected abstract (string Titulo, IReadOnlyList<string> Lineas) Describir(int elemento);

    protected static Brush Pincel(string color)
    {
        var pincel = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
        pincel.Freeze();
        return pincel;
    }

    protected static Pen Lapiz(Brush pincel, double grosor)
    {
        var lapiz = new Pen(pincel, grosor)
        {
            LineJoin = PenLineJoin.Round,
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round,
        };
        lapiz.Freeze();
        return lapiz;
    }

    protected FormattedText Texto(string texto, double tamano, Brush pincel) => new(
        texto,
        FormatoVisible.Cultura,
        FlowDirection.LeftToRight,
        new Typeface(TextElement.GetFontFamily(this), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal),
        tamano,
        pincel,
        VisualTreeHelper.GetDpi(this).PixelsPerDip);

    /// <summary>Quita la etiqueta: los datos cambiaron y el elemento señalado ya no es el mismo.</summary>
    protected static void AlCambiarDatos(DependencyObject objeto, DependencyPropertyChangedEventArgs evento) =>
        ((GraficoBase)objeto).Senalar(-1, default);

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var posicion = e.GetPosition(this);
        Senalar(ElementoEn(posicion), posicion);
    }

    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);
        Senalar(-1, default);
    }

    protected override AutomationPeer OnCreateAutomationPeer() => new ParGrafico(this);

    private static DependencyProperty RegistrarPincel(string nombre) => DependencyProperty.Register(
        nombre,
        typeof(Brush),
        typeof(GraficoBase),
        new FrameworkPropertyMetadata(Brushes.Transparent, FrameworkPropertyMetadataOptions.AffectsRender));

    private void Senalar(int elemento, Point posicion)
    {
        if (elemento != _elementoSenalado)
        {
            _elementoSenalado = elemento;
            InvalidateVisual();
            if (elemento >= 0)
            {
                _etiqueta.Content = Contenido(elemento);
            }
        }

        _etiqueta.HorizontalOffset = posicion.X + DistanciaAlCursor;
        _etiqueta.VerticalOffset = posicion.Y + DistanciaAlCursor;
        _etiqueta.IsOpen = elemento >= 0;
    }

    private StackPanel Contenido(int elemento)
    {
        var (titulo, lineas) = Describir(elemento);
        var panel = new StackPanel { Margin = new Thickness(4) };
        panel.Children.Add(new TextBlock { Text = titulo, FontWeight = FontWeights.Bold });
        foreach (var linea in lineas)
        {
            panel.Children.Add(new TextBlock { Text = linea });
        }

        return panel;
    }

    private sealed class ParGrafico(GraficoBase grafico) : FrameworkElementAutomationPeer(grafico)
    {
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Image;

        protected override string GetClassNameCore() => Owner.GetType().Name;

        protected override bool IsControlElementCore() => true;

        protected override bool IsContentElementCore() => true;
    }
}
