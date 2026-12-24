using System.IO;
using System.Globalization;
using FarmasilApp.Modelo.DOC;
using FarmasilApp.VistaModelo.Comun;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;

namespace FarmasilApp.Vista.Comun;

/// <summary>Escribe la nota de venta con PDFsharp + MigraDoc 6.2.4 (DEC-078, DEC-139).</summary>
public sealed class PdfServicio : IPdfServicio
{
    private readonly string _carpeta;

    public PdfServicio()
        : this(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "FarmasilApp", "PDF"))
    {
    }

    public PdfServicio(string carpeta)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(carpeta);
        _carpeta = carpeta;
    }

    public string PrepararCarpeta()
    {
        Directory.CreateDirectory(_carpeta);
        return _carpeta;
    }

    public string GenerarNotaVenta(DatosComprobantePdf datos)
    {
        ArgumentNullException.ThrowIfNull(datos);
        ArgumentException.ThrowIfNullOrWhiteSpace(datos.NumeroComprobante);
        ArgumentException.ThrowIfNullOrWhiteSpace(datos.CodigoVenta);
        ArgumentNullException.ThrowIfNull(datos.Detalle);

        var documento = CrearDocumentoBase(
            $"Nota de venta {datos.NumeroComprobante}",
            MensajesComprobantes.SinValidez);
        var seccion = documento.AddSection();
        seccion.PageSetup.TopMargin = Unit.FromCentimeter(1.6);
        seccion.PageSetup.BottomMargin = Unit.FromCentimeter(1.6);

        AgregarTitulo(seccion, "Nota de venta");

        var advertencia = seccion.AddParagraph(MensajesComprobantes.SinValidez);
        advertencia.Format.Font.Bold = true;
        advertencia.Format.Font.Color = Colors.DarkRed;
        advertencia.Format.Alignment = ParagraphAlignment.Center;
        advertencia.Format.SpaceAfter = Unit.FromCentimeter(0.5);

        // También en el pie, para que se lea en todas las páginas.
        var pie = seccion.Footers.Primary.AddParagraph(MensajesComprobantes.SinValidez);
        pie.Format.Font.Size = 8;
        pie.Format.Alignment = ParagraphAlignment.Center;

        var cabecera = seccion.AddTable();
        cabecera.Borders.Width = 0.5;
        cabecera.AddColumn(Unit.FromCentimeter(4.2));
        cabecera.AddColumn(Unit.FromCentimeter(12.0));
        AgregarFila(cabecera, "Número", datos.NumeroComprobante, encabezado: true);
        AgregarFila(cabecera, "Fecha de emisión", datos.FechaEmision.ToString("dd/MM/yyyy"));
        AgregarFila(cabecera, "Venta asociada", datos.CodigoVenta, encabezado: true);
        AgregarFila(cabecera, "Fecha de venta", datos.FechaVenta.ToString("dd/MM/yyyy HH:mm"));

        seccion.AddParagraph().Format.SpaceAfter = Unit.FromCentimeter(0.35);
        var tituloDetalle = seccion.AddParagraph("Detalle de productos");
        tituloDetalle.Format.Font.Bold = true;
        tituloDetalle.Format.SpaceAfter = Unit.FromCentimeter(0.2);

        var tabla = seccion.AddTable();
        tabla.Borders.Width = 0.5;
        tabla.AddColumn(Unit.FromCentimeter(4.0));
        tabla.AddColumn(Unit.FromCentimeter(2.3));
        tabla.AddColumn(Unit.FromCentimeter(2.4));
        tabla.AddColumn(Unit.FromCentimeter(2.3));
        tabla.AddColumn(Unit.FromCentimeter(1.6)).Format.Alignment = ParagraphAlignment.Right;
        tabla.AddColumn(Unit.FromCentimeter(1.8)).Format.Alignment = ParagraphAlignment.Right;
        tabla.AddColumn(Unit.FromCentimeter(1.8)).Format.Alignment = ParagraphAlignment.Right;

        var encabezado = tabla.AddRow();
        encabezado.HeadingFormat = true;
        encabezado.Format.Font.Bold = true;
        encabezado.Shading.Color = Colors.LightGray;
        encabezado.Cells[0].AddParagraph("Producto");
        encabezado.Cells[1].AddParagraph("Lote");
        encabezado.Cells[2].AddParagraph("Marca");
        encabezado.Cells[3].AddParagraph("Presentación");
        encabezado.Cells[4].AddParagraph("Cantidad");
        encabezado.Cells[5].AddParagraph("Precio unitario");
        encabezado.Cells[6].AddParagraph("Subtotal");

        foreach (var linea in datos.Detalle)
        {
            var fila = tabla.AddRow();
            fila.Cells[0].AddParagraph(linea.NombreProducto);
            fila.Cells[1].AddParagraph(linea.NumeroLote);
            fila.Cells[2].AddParagraph(linea.Marca ?? string.Empty);
            fila.Cells[3].AddParagraph(EtiquetasDominio.Rotulo((object)linea));
            fila.Cells[4].AddParagraph(linea.Cantidad.ToString());
            var cultura = CultureInfo.GetCultureInfo("es-PE");
            fila.Cells[5].AddParagraph(linea.PrecioUnitario.ToString("C2", cultura));
            fila.Cells[6].AddParagraph(linea.Subtotal.ToString("C2", cultura));
        }

        seccion.AddParagraph().Format.SpaceAfter = Unit.FromCentimeter(0.25);
        var total = seccion.AddParagraph(
            $"TOTAL DE LA VENTA: {datos.MontoTotal.ToString("C2", CultureInfo.GetCultureInfo("es-PE"))}");
        total.Format.Font.Bold = true;
        total.Format.Font.Size = 13;
        total.Format.Alignment = ParagraphAlignment.Right;
        total.Format.SpaceBefore = Unit.FromCentimeter(0.2);

        return Guardar(documento, $"Nota de venta {datos.NumeroComprobante}.pdf");
    }

    private static Document CrearDocumentoBase(string titulo, string asunto)
    {
        var documento = new Document();
        documento.Info.Title = titulo;
        documento.Info.Subject = asunto;
        documento.Info.Author = "FarmasilApp";

        var estiloNormal = documento.Styles[StyleNames.Normal];
        if (estiloNormal is not null)
        {
            estiloNormal.Font.Name = "Arial";
            estiloNormal.Font.Size = 9;
        }

        return documento;
    }

    private static void AgregarTitulo(Section seccion, string texto)
    {
        var titulo = seccion.AddParagraph(texto);
        titulo.Format.Font.Size = 20;
        titulo.Format.Font.Bold = true;
        titulo.Format.Alignment = ParagraphAlignment.Center;
        titulo.Format.SpaceAfter = Unit.FromCentimeter(0.35);
    }

    private static void AgregarFila(Table tabla, string campo, string valor, bool encabezado = false)
    {
        var fila = tabla.AddRow();
        if (encabezado)
        {
            fila.Format.Font.Bold = true;
            fila.Shading.Color = Colors.LightGray;
        }

        fila.Cells[0].AddParagraph(campo);
        fila.Cells[1].AddParagraph(valor);
    }

    private string Guardar(Document documento, string nombre)
    {
        // Se arma en memoria: si el documento falla, no queda un archivo a medias.
        var renderizador = new PdfDocumentRenderer { Document = documento };
        renderizador.RenderDocument();
        using var contenido = new MemoryStream();
        renderizador.PdfDocument.Save(contenido, closeStream: false);

        var ruta = Path.Combine(PrepararCarpeta(), nombre);
        File.WriteAllBytes(ruta, contenido.ToArray());
        return ruta;
    }
}
