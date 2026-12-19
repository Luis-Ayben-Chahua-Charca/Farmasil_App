using System.Windows;
using System.Windows.Media;
using FarmasilApp.VistaModelo.REP;

namespace FarmasilApp.Vista.REP;

/// <summary><c>REP-GRF-VENTAS-PERSONAL</c>: parte del dinero vendido por cada cuenta de usuario.</summary>
public sealed class GraficoCircular : GraficoBase
{
    public static readonly DependencyProperty SectoresProperty = DependencyProperty.Register(
        nameof(Sectores),
        typeof(IReadOnlyList<SectorPersonal>),
        typeof(GraficoCircular),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, AlCambiarDatos));

    private const double Margen = 5;
    private const double RealceDelSenalado = 4;

    // Desde aquí, un arco empieza y termina en el mismo punto y no se dibujaría: es el círculo completo.
    private const double CasiTodo = 0.9999;

    private static readonly Pen LapizSeparacion = Lapiz("#FFFFFF", 2);

    public IReadOnlyList<SectorPersonal>? Sectores
    {
        get => (IReadOnlyList<SectorPersonal>?)GetValue(SectoresProperty);
        set => SetValue(SectoresProperty, value);
    }

    private Point Centro => new(ActualWidth / 2, ActualHeight / 2);

    private double Radio => Math.Max(0, (Math.Min(ActualWidth, ActualHeight) / 2) - Margen);

    protected override void OnRender(DrawingContext dibujo)
    {
        dibujo.DrawRectangle(Brushes.Transparent, null, new Rect(RenderSize));
        if (Sectores is not { } sectores || Radio <= 0)
        {
            return;
        }

        var inicio = 0d;
        for (var i = 0; i < sectores.Count; i++)
        {
            var parte = sectores[i].Proporcion;
            var radio = Radio + (i == ElementoSenalado ? RealceDelSenalado : 0);
            if (parte >= CasiTodo)
            {
                dibujo.DrawEllipse(Pincel(sectores[i].Color), null, Centro, radio, radio);
            }
            else if (parte > 0)
            {
                dibujo.DrawGeometry(Pincel(sectores[i].Color), LapizSeparacion, Sector(inicio, parte, radio));
            }

            inicio += parte;
        }
    }

    protected override int ElementoEn(Point posicion)
    {
        var desdeCentro = posicion - Centro;
        if (Sectores is not { } sectores || desdeCentro.Length > Radio)
        {
            return -1;
        }

        // Desde las doce y en el sentido del reloj, de 0 a 1.
        var giro = Math.Atan2(desdeCentro.X, -desdeCentro.Y) / (2 * Math.PI);
        giro = giro < 0 ? giro + 1 : giro;

        var fin = 0d;
        for (var i = 0; i < sectores.Count; i++)
        {
            fin += sectores[i].Proporcion;
            if (giro < fin)
            {
                return i;
            }
        }

        return -1;
    }

    protected override (string Titulo, IReadOnlyList<string> Lineas) Describir(int elemento)
    {
        var sector = Sectores![elemento];
        return (
            $"{sector.Nombre} · {sector.Porcentaje}",
            new[] { sector.Detalle, "Más vendidos:" }.Concat(sector.MasVendidos).ToArray());
    }

    private StreamGeometry Sector(double inicio, double parte, double radio)
    {
        var figura = new StreamGeometry();
        using (var trazo = figura.Open())
        {
            trazo.BeginFigure(Centro, isFilled: true, isClosed: true);
            trazo.LineTo(EnCirculo(inicio, radio), isStroked: true, isSmoothJoin: true);
            trazo.ArcTo(
                EnCirculo(inicio + parte, radio),
                new Size(radio, radio),
                rotationAngle: 0,
                isLargeArc: parte > 0.5,
                SweepDirection.Clockwise,
                isStroked: true,
                isSmoothJoin: true);
        }

        figura.Freeze();
        return figura;
    }

    private Point EnCirculo(double giro, double radio)
    {
        var angulo = giro * 2 * Math.PI;
        return new Point(Centro.X + (radio * Math.Sin(angulo)), Centro.Y - (radio * Math.Cos(angulo)));
    }
}
