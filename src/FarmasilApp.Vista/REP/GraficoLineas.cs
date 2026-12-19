using System.Windows;
using System.Windows.Media;
using FarmasilApp.VistaModelo.Comun;
using FarmasilApp.VistaModelo.REP;

namespace FarmasilApp.Vista.REP;

/// <summary><c>REP-GRF-VENTAS-PERIODO</c>: dinero vendido por día o por mes.</summary>
public sealed class GraficoLineas : GraficoBase
{
    public static readonly DependencyProperty PuntosProperty = DependencyProperty.Register(
        nameof(Puntos),
        typeof(IReadOnlyList<PuntoGrafico>),
        typeof(GraficoLineas),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, AlCambiarDatos));

    private const double MargenDerecho = 14;
    private const double MargenSuperior = 10;
    private const double MargenInferior = 22;
    private const double TamanoTexto = 11;
    private const double SeparacionRotulos = 14;

    // Con más puntos, un círculo en cada uno taparía la línea: se marcan solo con el mouse encima.
    private const int MaximoPuntosMarcados = 31;

    private static readonly Pen LapizLinea = Lapiz(PaletaGraficos.Principal, 2);
    private static readonly Pen LapizSenal = Lapiz("#9AA1AB", 1);
    private static readonly Brush PincelLinea = Pincel(PaletaGraficos.Principal);

    private Rect _area = Rect.Empty;

    public IReadOnlyList<PuntoGrafico>? Puntos
    {
        get => (IReadOnlyList<PuntoGrafico>?)GetValue(PuntosProperty);
        set => SetValue(PuntosProperty, value);
    }

    protected override void OnRender(DrawingContext dibujo)
    {
        // Sin este fondo, el mouse solo se detectaría encima de la línea.
        dibujo.DrawRectangle(Brushes.Transparent, null, new Rect(RenderSize));

        _area = Rect.Empty;
        if (Puntos is not { Count: > 0 } puntos)
        {
            return;
        }

        var escala = EscalaGrafico.Para(puntos.Max(punto => punto.Valor));
        var divisiones = (int)Math.Round(escala.Maximo / escala.Paso);
        var rotulos = Enumerable.Range(0, divisiones + 1)
            .Select(i => Texto(
                $"{FormatoVisible.SimboloMoneda} {(i * escala.Paso).ToString("0.##", FormatoVisible.Cultura)}",
                TamanoTexto,
                PincelTextoSecundario))
            .ToArray();

        var izquierda = rotulos.Max(rotulo => rotulo.Width) + 8;
        var ancho = ActualWidth - izquierda - MargenDerecho;
        var alto = ActualHeight - MargenSuperior - MargenInferior;
        if (ancho < 40 || alto < 40)
        {
            return;
        }

        _area = new Rect(izquierda, MargenSuperior, ancho, alto);
        for (var i = 0; i <= divisiones; i++)
        {
            var y = Math.Round(_area.Bottom - (alto * i / divisiones)) + 0.5;
            dibujo.DrawLine(LapizGuia, new Point(_area.Left, y), new Point(_area.Right, y));
            dibujo.DrawText(rotulos[i], new Point(izquierda - 8 - rotulos[i].Width, y - (rotulos[i].Height / 2)));
        }

        DibujarRotulosHorizontales(dibujo, puntos);
        if (ElementoSenalado >= 0 && ElementoSenalado < puntos.Count)
        {
            var x = Math.Round(Horizontal(ElementoSenalado, puntos.Count)) + 0.5;
            dibujo.DrawLine(LapizSenal, new Point(x, _area.Top), new Point(x, _area.Bottom));
        }

        var posiciones = puntos
            .Select((punto, i) => new Point(
                Horizontal(i, puntos.Count), _area.Bottom - (alto * punto.Valor / escala.Maximo)))
            .ToArray();

        var linea = new StreamGeometry();
        using (var trazo = linea.Open())
        {
            trazo.BeginFigure(posiciones[0], isFilled: false, isClosed: false);
            trazo.PolyLineTo(posiciones.Skip(1).ToArray(), isStroked: true, isSmoothJoin: true);
        }

        linea.Freeze();
        dibujo.DrawGeometry(null, LapizLinea, linea);

        for (var i = 0; i < posiciones.Length; i++)
        {
            if (i == ElementoSenalado)
            {
                DibujarPunto(dibujo, posiciones[i], 5);
            }
            else if (posiciones.Length <= MaximoPuntosMarcados)
            {
                DibujarPunto(dibujo, posiciones[i], 3.5);
            }
        }
    }

    protected override int ElementoEn(Point posicion)
    {
        if (_area.IsEmpty || Puntos is not { Count: > 0 } puntos
            || posicion.X < _area.Left - MargenDerecho || posicion.X > _area.Right + MargenDerecho)
        {
            return -1;
        }

        if (puntos.Count == 1)
        {
            return 0;
        }

        var indice = (int)Math.Round((posicion.X - _area.Left) / _area.Width * (puntos.Count - 1));
        return Math.Clamp(indice, 0, puntos.Count - 1);
    }

    protected override (string Titulo, IReadOnlyList<string> Lineas) Describir(int elemento)
    {
        var punto = Puntos![elemento];
        return (punto.Titulo, new[] { punto.Detalle });
    }

    private static void DibujarPunto(DrawingContext dibujo, Point centro, double radio)
    {
        dibujo.DrawEllipse(Brushes.White, null, centro, radio + 2, radio + 2);
        dibujo.DrawEllipse(PincelLinea, null, centro, radio, radio);
    }

    private void DibujarRotulosHorizontales(DrawingContext dibujo, IReadOnlyList<PuntoGrafico> puntos)
    {
        var anchoRotulo = Texto(puntos[^1].Etiqueta, TamanoTexto, PincelTextoSecundario).Width + SeparacionRotulos;
        var salto = EscalaGrafico.SaltoDeRotulos(puntos.Count, (int)(_area.Width / anchoRotulo));
        for (var i = 0; i < puntos.Count; i += salto)
        {
            var rotulo = Texto(puntos[i].Etiqueta, TamanoTexto, PincelTextoSecundario);
            var x = Horizontal(i, puntos.Count) - (rotulo.Width / 2);
            dibujo.DrawText(rotulo, new Point(Math.Clamp(x, 0, Math.Max(0, ActualWidth - rotulo.Width)), _area.Bottom + 6));
        }
    }

    private double Horizontal(int indice, int cantidad) => cantidad == 1
        ? _area.Left + (_area.Width / 2)
        : _area.Left + (_area.Width * indice / (cantidad - 1));
}
