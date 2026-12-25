using System.IO;
using FarmasilApp.Modelo.REP;
using FarmasilApp.VistaModelo.Comun;
using FarmasilApp.VistaModelo.REP;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;

namespace FarmasilApp.Vista.REP;

/// <summary>Escribe el reporte de ventas en PDF con MigraDoc (DEC-078, DEC-124). Corre fuera del hilo de interfaz.</summary>
public sealed class EscritorReportePdf : IEscritorReporte
{
    private const int MaximoMedicamentos = 10;
    private const int MaximoRotulosDelEje = 12;

    private static readonly Color GrisTexto = Color.Parse("#5F6670");
    private static readonly Color GrisGuia = Color.Parse("#E3E6EA");
    private static readonly Color GrisEncabezado = Color.Parse("#EEF1F4");

    public void Escribir(ContenidoReporte contenido, Stream destino)
    {
        ArgumentNullException.ThrowIfNull(contenido);
        ArgumentNullException.ThrowIfNull(destino);

        var documento = Crear(contenido);
        var renderizador = new PdfDocumentRenderer { Document = documento };
        renderizador.RenderDocument();
        renderizador.PdfDocument.Save(destino, closeStream: false);
    }

    private static Document Crear(ContenidoReporte contenido)
    {
        var resumen = contenido.Resumen;
        var documento = new Document();
        documento.Info.Title = "Reporte de ventas";
        documento.Info.Author = "FarmasilApp";
        var normal = documento.Styles[StyleNames.Normal]!;
        normal.Font.Name = "Arial";
        normal.Font.Size = 10;

        var seccion = documento.AddSection();
        seccion.PageSetup.PageFormat = PageFormat.A4;
        seccion.PageSetup.TopMargin = Unit.FromCentimeter(1.8);
        seccion.PageSetup.BottomMargin = Unit.FromCentimeter(1.8);
        seccion.PageSetup.LeftMargin = Unit.FromCentimeter(2);
        seccion.PageSetup.RightMargin = Unit.FromCentimeter(2);

        var pie = seccion.Footers.Primary.AddParagraph();
        pie.Format.Font.Size = 8;
        pie.Format.Font.Color = GrisTexto;
        pie.AddText($"Generado el {FormatoVisible.FechaHora(contenido.FechaGeneracion)} · Página ");
        pie.AddPageField();
        pie.AddText(" de ");
        pie.AddNumPagesField();

        var titulo = seccion.AddParagraph("Reporte de ventas");
        titulo.Format.Font.Size = 20;
        titulo.Format.Font.Bold = true;
        var periodo = seccion.AddParagraph(resumen.Desde == resumen.Hasta
            ? $"Día: {FormatoVisible.Fecha(resumen.Desde)}"
            : $"Del {FormatoVisible.Fecha(resumen.Desde)} al {FormatoVisible.Fecha(resumen.Hasta)}");
        periodo.Format.Font.Size = 12;
        periodo.Format.SpaceBefore = Unit.FromPoint(4);
        seccion.AddParagraph($"Medicamento: {resumen.NombreMedicamento ?? "todos"}");

        AgregarResumen(seccion, resumen);
        AgregarPeriodo(seccion, contenido);
        if (contenido.IncluirPersonal)
        {
            AgregarPersonal(seccion, resumen);
        }

        AgregarMedicamentos(seccion, resumen);
        return documento;
    }

    private static void AgregarResumen(Section seccion, ResumenVentas resumen)
    {
        var tabla = seccion.AddTable();
        tabla.Format.SpaceBefore = Unit.FromPoint(3);
        tabla.Format.SpaceAfter = Unit.FromPoint(3);
        tabla.Rows.LeftIndent = 0;
        for (var i = 0; i < 3; i++)
        {
            tabla.AddColumn(Unit.FromCentimeter(17d / 3));
        }

        seccion.LastParagraph!.Format.SpaceAfter = Unit.FromPoint(10);

        var rotulos = tabla.AddRow();
        rotulos.Shading.Color = GrisEncabezado;
        rotulos.Format.Font.Color = GrisTexto;
        rotulos.Cells[0].AddParagraph(resumen.NombreMedicamento is null ? "Ventas" : "Ventas que lo incluyen");
        rotulos.Cells[1].AddParagraph("Unidades vendidas");
        rotulos.Cells[2].AddParagraph("Total vendido");

        var valores = tabla.AddRow();
        valores.Shading.Color = GrisEncabezado;
        valores.Format.Font.Size = 16;
        valores.Format.Font.Bold = true;
        valores.Cells[0].AddParagraph(resumen.CantidadVentas.ToString(FormatoVisible.Cultura));
        valores.Cells[1].AddParagraph(resumen.Unidades.ToString(FormatoVisible.Cultura));
        valores.Cells[2].AddParagraph(FormatoVisible.Moneda(resumen.Total));
    }

    private static void AgregarPeriodo(Section seccion, ContenidoReporte contenido)
    {
        var resumen = contenido.Resumen;
        AgregarSubtitulo(seccion, resumen.PorMes ? "Dinero vendido por mes (S/)" : "Dinero vendido por día (S/)");
        if (resumen.Total == 0)
        {
            AgregarSinVentas(seccion);
            return;
        }

        var escala = EscalaGrafico.Para((double)resumen.Periodo.Max(punto => punto.Total));
        // Una línea necesita al menos dos puntos: con un solo día, el PDF no se podía generar (HAL-084).
        var esUnSoloPunto = resumen.Periodo.Count == 1;
        var grafico = seccion.AddChart(esUnSoloPunto ? ChartType.Column2D : ChartType.Line);
        grafico.Width = Unit.FromCentimeter(esUnSoloPunto ? 6 : 16.5);
        grafico.Height = Unit.FromCentimeter(6.2);
        grafico.XAxis.MajorTickMark = TickMarkType.None;
        grafico.XAxis.TickLabels.Font.Size = 8;
        grafico.XAxis.TickLabels.Font.Color = GrisTexto;
        grafico.YAxis.MinimumScale = 0;
        grafico.YAxis.MaximumScale = escala.Maximo;
        grafico.YAxis.MajorTick = escala.Paso;
        grafico.YAxis.MajorTickMark = TickMarkType.None;
        grafico.YAxis.HasMajorGridlines = true;
        grafico.YAxis.MajorGridlines.LineFormat.Color = GrisGuia;
        grafico.YAxis.TickLabels.Format = escala.Paso < 1 ? "0.00" : "0";
        grafico.YAxis.TickLabels.Font.Size = 8;
        grafico.YAxis.TickLabels.Font.Color = GrisTexto;

        // Dentro del PDF, la línea de un usuario lleva el color de su sector: su puesto en el personal.
        var marcados = resumen.Personal
            .Select((persona, i) => (Persona: persona, Color: PaletaGraficos.Color(i)))
            .Where(p => contenido.UsuariosEnGrafico.Contains(p.Persona.IdUsuario))
            .ToArray();
        var colorTotal = marcados.Length == 0 ? PaletaGraficos.Principal : PaletaGraficos.Total;
        foreach (var (persona, color) in marcados)
        {
            AgregarSerie(grafico, resumen, persona.Periodo, color);
        }

        AgregarSerie(grafico, resumen, resumen.Periodo, colorTotal);

        // Los rótulos que no caben se dejan en blanco para que no se encimen.
        var salto = EscalaGrafico.SaltoDeRotulos(resumen.Periodo.Count, MaximoRotulosDelEje);
        grafico.XValues.AddXSeries().Add(resumen.Periodo
            .Select((punto, i) => i % salto == 0 ? PuntoGrafico.EtiquetaEje(punto.Fecha, resumen.PorMes) : " ")
            .ToArray());

        // Sin líneas de usuario basta el título; con ellas se necesita saber de quién es cada una.
        if (marcados.Length > 0)
        {
            var leyenda = seccion.AddParagraph();
            leyenda.Format.SpaceBefore = Unit.FromPoint(4);
            foreach (var (nombre, color) in marcados
                .Select(p => (p.Persona.Nombre, p.Color))
                .Prepend(("Total", colorTotal)))
            {
                leyenda.AddFormattedText("■ ").Color = Color.Parse(color);
                leyenda.AddText(nombre);
                leyenda.AddSpace(4);
            }
        }
    }

    private static void AgregarSerie(
        Chart grafico, ResumenVentas resumen, IReadOnlyList<PuntoPeriodo> puntos, string color)
    {
        var pintura = Color.Parse(color);
        var serie = grafico.SeriesCollection.AddSeries();
        serie.Add(puntos.Select(punto => (double)punto.Total).ToArray());
        if (resumen.Periodo.Count == 1)
        {
            serie.FillFormat.Color = pintura;
            return;
        }

        serie.LineFormat.Color = pintura;
        serie.LineFormat.Width = Unit.FromPoint(1.5);
        serie.MarkerStyle = MarkerStyle.Circle;
        serie.MarkerSize = Unit.FromPoint(resumen.Periodo.Count > 31 ? 3 : 5);
        serie.MarkerBackgroundColor = pintura;
        serie.MarkerForegroundColor = pintura;
    }

    private static void AgregarPersonal(Section seccion, ResumenVentas resumen)
    {
        AgregarSubtitulo(seccion, "Dinero vendido por personal");
        if (resumen.Total == 0)
        {
            AgregarSinVentas(seccion);
            return;
        }

        var marco = seccion.AddTable();
        marco.Rows.LeftIndent = 0;
        marco.AddColumn(Unit.FromCentimeter(6));
        marco.AddColumn(Unit.FromCentimeter(11));
        var fila = marco.AddRow();
        fila.VerticalAlignment = VerticalAlignment.Center;

        // Una parte de cero no tiene sector, pero sí su línea en la leyenda.
        var personal = resumen.Personal
            .Select((persona, i) => (Persona: persona, Color: Color.Parse(PaletaGraficos.Color(i))))
            .ToArray();
        var conParte = personal.Where(p => p.Persona.Total > 0).ToArray();
        var grafico = new Chart(ChartType.Pie2D)
        {
            Width = Unit.FromCentimeter(5),
            Height = Unit.FromCentimeter(4.6),
        };
        var serie = grafico.SeriesCollection.AddSeries();
        foreach (var (persona, color) in conParte)
        {
            var sector = serie.Add((double)persona.Total);
            sector.FillFormat.Color = color;
            // Con una sola persona, el borde blanco se vería como una raya dentro del círculo.
            sector.LineFormat.Color = conParte.Length == 1 ? color : Colors.White;
            sector.LineFormat.Width = Unit.FromPoint(1);
        }

        grafico.XValues.AddXSeries().Add(conParte.Select(p => p.Persona.Nombre).ToArray());
        fila.Cells[0].Add(grafico);

        var leyenda = new Table();
        leyenda.AddColumn(Unit.FromCentimeter(0.5));
        leyenda.AddColumn(Unit.FromCentimeter(4));
        leyenda.AddColumn(Unit.FromCentimeter(1.8));
        leyenda.AddColumn(Unit.FromCentimeter(2.6));
        leyenda.AddColumn(Unit.FromCentimeter(2));
        foreach (var (persona, color) in personal)
        {
            var linea = leyenda.AddRow();
            linea.TopPadding = Unit.FromPoint(2);
            linea.BottomPadding = Unit.FromPoint(2);
            var muestra = linea.Cells[0].AddParagraph("■");
            muestra.Format.Font.Color = color;
            linea.Cells[1].AddParagraph(persona.Nombre);
            linea.Cells[2].AddParagraph(TextosReporte.Porcentaje(persona.Proporcion));
            linea.Cells[3].AddParagraph(FormatoVisible.Moneda(persona.Total));
            linea.Cells[4].AddParagraph(TextosReporte.Ventas(persona.CantidadVentas));
            for (var i = 2; i < 5; i++)
            {
                linea.Cells[i].Format.Alignment = ParagraphAlignment.Right;
            }
        }

        fila.Cells[1].Elements.Add(leyenda);
    }

    private static void AgregarMedicamentos(Section seccion, ResumenVentas resumen)
    {
        if (resumen.Medicamentos.Count == 0)
        {
            return;
        }

        AgregarSubtitulo(seccion, resumen.Medicamentos.Count > MaximoMedicamentos
            ? $"Los {MaximoMedicamentos} medicamentos más vendidos"
            : "Medicamentos vendidos");

        var tabla = seccion.AddTable();
        tabla.Rows.LeftIndent = 0;
        tabla.Borders.Bottom.Width = 0.5;
        tabla.Borders.Bottom.Color = GrisGuia;
        tabla.AddColumn(Unit.FromCentimeter(1));
        tabla.AddColumn(Unit.FromCentimeter(10));
        tabla.AddColumn(Unit.FromCentimeter(2.5));
        tabla.AddColumn(Unit.FromCentimeter(3.5));

        var encabezado = tabla.AddRow();
        encabezado.HeadingFormat = true;
        encabezado.Format.Font.Bold = true;
        encabezado.Shading.Color = GrisEncabezado;
        Llenar(encabezado, "N.º", "Medicamento", "Unidades", "Total vendido");

        var puesto = 0;
        foreach (var medicamento in resumen.Medicamentos.Take(MaximoMedicamentos))
        {
            Llenar(
                tabla.AddRow(),
                (++puesto).ToString(FormatoVisible.Cultura),
                medicamento.Nombre,
                medicamento.Unidades.ToString(FormatoVisible.Cultura),
                FormatoVisible.Moneda(medicamento.Total));
        }
    }

    private static void Llenar(Row fila, params string[] textos)
    {
        fila.TopPadding = Unit.FromPoint(2.5);
        fila.BottomPadding = Unit.FromPoint(2.5);
        for (var i = 0; i < textos.Length; i++)
        {
            fila.Cells[i].AddParagraph(textos[i]);
            fila.Cells[i].Format.Alignment = i >= 2 ? ParagraphAlignment.Right : ParagraphAlignment.Left;
        }
    }

    private static void AgregarSubtitulo(Section seccion, string texto)
    {
        var subtitulo = seccion.AddParagraph(texto);
        subtitulo.Format.Font.Size = 12;
        subtitulo.Format.Font.Bold = true;
        subtitulo.Format.SpaceBefore = Unit.FromPoint(16);
        subtitulo.Format.SpaceAfter = Unit.FromPoint(6);
        subtitulo.Format.KeepWithNext = true;
    }

    private static void AgregarSinVentas(Section seccion)
    {
        seccion.AddParagraph("No hay dinero vendido en el período.").Format.Font.Color = GrisTexto;
    }
}
