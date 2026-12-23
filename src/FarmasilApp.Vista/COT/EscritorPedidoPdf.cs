using System.IO;
using FarmasilApp.Modelo.COT;
using FarmasilApp.VistaModelo.Comun;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;

namespace FarmasilApp.Vista.COT;

/// <summary>Escribe el pedido a proveedores en PDF con MigraDoc (DEC-078, DEC-142). Corre fuera del hilo de interfaz.</summary>
public sealed class EscritorPedidoPdf : IEscritorPedido
{
    private const string AvisoUsoInterno = "Uso interno: incluye los precios de todos los proveedores";

    private static readonly Color GrisTexto = Color.Parse("#5F6670");
    private static readonly Color GrisGuia = Color.Parse("#E3E6EA");
    private static readonly Color GrisEncabezado = Color.Parse("#EEF1F4");

    public void Escribir(ContenidoPedido contenido, Stream destino)
    {
        ArgumentNullException.ThrowIfNull(contenido);
        ArgumentNullException.ThrowIfNull(destino);

        var renderizador = new PdfDocumentRenderer { Document = Crear(contenido) };
        renderizador.RenderDocument();
        renderizador.PdfDocument.Save(destino, closeStream: false);
    }

    private static Document Crear(ContenidoPedido contenido)
    {
        var documento = new Document();
        documento.Info.Title = "Pedido a proveedores";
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

        var titulo = seccion.AddParagraph("Pedido a proveedores");
        titulo.Format.Font.Size = 20;
        titulo.Format.Font.Bold = true;

        if (contenido.TodosLosProveedores)
        {
            var aviso = seccion.AddParagraph(AvisoUsoInterno);
            aviso.Format.Font.Bold = true;
            aviso.Format.Font.Color = Color.Parse("#B42318");
            aviso.Format.SpaceBefore = Unit.FromPoint(4);
        }

        foreach (var proveedor in contenido.Items.GroupBy(item => item.Proveedor))
        {
            AgregarProveedor(seccion, proveedor.Key, proveedor);
        }

        return documento;
    }

    private static void AgregarProveedor(Section seccion, string proveedor, IEnumerable<ItemExportado> items)
    {
        var encabezado = seccion.AddParagraph($"Proveedor elegido: {proveedor}");
        encabezado.Format.Font.Size = 12;
        encabezado.Format.Font.Bold = true;
        encabezado.Format.SpaceBefore = Unit.FromPoint(16);
        encabezado.Format.SpaceAfter = Unit.FromPoint(6);
        encabezado.Format.KeepWithNext = true;

        var tabla = seccion.AddTable();
        tabla.Borders.Bottom.Color = GrisGuia;
        tabla.Borders.Bottom.Width = Unit.FromPoint(0.5);
        tabla.AddColumn(Unit.FromCentimeter(10));
        tabla.AddColumn(Unit.FromCentimeter(3.5)).Format.Alignment = ParagraphAlignment.Right;
        tabla.AddColumn(Unit.FromCentimeter(3.5)).Format.Alignment = ParagraphAlignment.Right;

        var cabecera = tabla.AddRow();
        cabecera.HeadingFormat = true;
        cabecera.Shading.Color = GrisEncabezado;
        cabecera.Format.Font.Bold = true;
        Llenar(cabecera, "Medicamento", "Cantidad sugerida", "Precio cotizado");

        foreach (var item in items)
        {
            Llenar(
                tabla.AddRow(),
                item.Medicamento,
                item.CantidadSugerida.ToString(),
                FormatoVisible.Moneda(item.Precio));
        }
    }

    private static void Llenar(Row fila, params string[] textos)
    {
        fila.TopPadding = Unit.FromPoint(2);
        fila.BottomPadding = Unit.FromPoint(2);
        for (var i = 0; i < textos.Length; i++)
        {
            fila.Cells[i].AddParagraph(textos[i]);
        }
    }
}
