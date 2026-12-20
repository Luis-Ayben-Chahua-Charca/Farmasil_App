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
    private const double DistanciaAlCursor = 16;

    private readonly ToolTip _etiqueta;
    private int _elementoSenalado = -1;

    protected GraficoBase()
    {
        _etiqueta = new ToolTip { Placement = PlacementMode.Relative, PlacementTarget = this, IsHitTestVisible = false };
        Unloaded += (_, _) => Senalar(-1, default);
    }

    protected static Brush PincelTexto { get; } = Pincel("#334155");

    protected static Brush PincelTextoSecundario { get; } = Pincel("#64748B");

    protected static Pen LapizGuia { get; } = Lapiz("#E2E8F0", 1);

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

    protected static Pen Lapiz(string color, double grosor)
    {
        var lapiz = new Pen(Pincel(color), grosor)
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
