using System.Globalization;
using System.IO.Compression;
using System.Xml.Linq;

namespace FarmasilApp.Pruebas.CargaDeDatos;

/// <summary>
/// Copia temporal de la plantilla versionada, llena con datos inventados. Escribe el XML de las hojas, así que las
/// pruebas usan la plantilla real y controlan cómo guarda Excel cada celda (texto, número o error).
/// </summary>
internal sealed class PlantillaDePrueba : IDisposable
{
    public const string Proveedores = "Proveedores";
    public const string Medicamentos = "Medicamentos";
    public const string Remesas = "Remesas";
    public const string MetodosDePago = "Métodos de pago";

    private static readonly XNamespace Hoja = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    private static readonly XNamespace Relacion = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

    public PlantillaDePrueba()
    {
        Ruta = Path.Combine(Path.GetTempPath(), $"farmasil-{Guid.NewGuid():N}.xlsx");
        File.Copy(RutaVersionada, Ruta);
    }

    public static string RutaVersionada => Repositorio.Ruta("database", "plantilla_datos_farmacia.xlsx");

    public string Ruta { get; }

    /// <summary>Dos proveedores, dos medicamentos, cinco remesas y dos métodos de pago, sin errores.</summary>
    public static PlantillaDePrueba Valida()
    {
        var plantilla = new PlantillaDePrueba();

        plantilla.Llenar(
            Proveedores,
            ["20100000001", "Droguería Ñusta SAC", "054000111"],
            ["20100000002", "Distribuidora Sur SAC", null]);

        // El jarabe repite una acción del paracetamol con otra escritura, y una suya sin tilde (DEC-136).
        plantilla.Llenar(
            Medicamentos,
            ["Paracetamol 500 mg", "Analgésico; Antipirético", 10, "Droguería Ñusta SAC"],
            ["  Jarabe 120 ml ", " ANTIPIRETICO ;; Antitusígeno;antitusigeno", 0, "distribuidora sur sac"]);

        // La segunda remesa la entregó otro proveedor y la tercera trae la fecha escrita como texto. Las dos últimas tienen
        // el mismo lote que otra, de otra marca, y repiten el código de barras de la suya (DEC-137).
        // La primera se vende por unidad, blíster y caja; las demás, sin caja, y solo dos traen costo (DEC-135): 1.2346 sale
        // de redondear 123.46 entre 100. Excel guarda 2.55 como el número binario más cercano.
        plantilla.Llenar(
            Remesas,
            ["Paracetamol 500 mg", "0012", new DateOnly(2099, 12, 31), 40, null, "Genérico", null, new Numero("2.5499999999999998"), new Numero("20.5"), 10, 180, 100, new Numero("123.46"), 100],
            ["Paracetamol 500 mg", "12E5", new DateOnly(2098, 6, 30), 15, "Distribuidora Sur SAC", "Comercial", "Marca Ñandú", 3, 42, 14, null, null, null, null, "0750000000011"],
            ["Jarabe 120 ml", "0012", "05/03/2099", 7, null, "generico", "Laboratorio Sur", 18, null, null, null, null, null, null, "0750000000028"],
            ["Paracetamol 500 mg", "0012", new DateOnly(2099, 12, 31), 6, null, "COMERCIAL", "Marca Ñandú", 4, null, null, null, null, 0, 6, "0750000000011"],
            ["Paracetamol 500 mg", "12E5", new DateOnly(2098, 6, 30), 9, null, "Comercial", "Marca Andina", new Numero("3.5"), null, null, null, null, null, null, "0750000000035"]);

        plantilla.Llenar(MetodosDePago, ["Efectivo"], ["Yape"]);

        return plantilla;
    }

    /// <summary>Escribe las filas desde la 2. Un valor nulo deja la celda vacía y una fila vacía se salta.</summary>
    public void Llenar(string hoja, params object?[][] filas)
    {
        using var zip = ZipFile.Open(Ruta, ZipArchiveMode.Update);

        var libro = Leer(zip, "xl/workbook.xml");
        var id = libro.Descendants(Hoja + "sheet").Single(s => (string?)s.Attribute("name") == hoja).Attribute(Relacion + "id")!.Value;
        var destino = Leer(zip, "xl/_rels/workbook.xml.rels").Root!.Elements().Single(r => (string?)r.Attribute("Id") == id).Attribute("Target")!.Value;
        var parte = destino.StartsWith('/') ? destino[1..] : "xl/" + destino;

        var documento = Leer(zip, parte);
        var datos = documento.Descendants(Hoja + "sheetData").Single();
        datos.Elements(Hoja + "row").Where(f => (int)f.Attribute("r")! > 1).Remove();

        for (var i = 0; i < filas.Length; i++)
        {
            var numero = i + 2;
            datos.Add(new XElement(
                Hoja + "row",
                new XAttribute("r", numero),
                filas[i].Select((valor, columna) => Celda($"{(char)('A' + columna)}{numero}", valor))));
        }

        zip.GetEntry(parte)!.Delete();
        using var salida = zip.CreateEntry(parte).Open();
        documento.Save(salida);
    }

    public void Dispose() => File.Delete(Ruta);

    private static XDocument Leer(ZipArchive zip, string parte)
    {
        using var entrada = zip.GetEntry(parte)!.Open();
        return XDocument.Load(entrada);
    }

    private static XElement? Celda(string referencia, object? valor)
    {
        var r = new XAttribute("r", referencia);

        return valor switch
        {
            null => null,
            string texto => new XElement(
                Hoja + "c", r, new XAttribute("t", "inlineStr"), new XElement(Hoja + "is", new XElement(Hoja + "t", texto))),
            ErrorDeExcel error => new XElement(Hoja + "c", r, new XAttribute("t", "e"), new XElement(Hoja + "v", error.Texto)),
            Numero numero => new XElement(Hoja + "c", r, new XElement(Hoja + "v", numero.Crudo)),
            DateOnly fecha => new XElement(
                Hoja + "c", r, new XElement(Hoja + "v", fecha.ToDateTime(TimeOnly.MinValue).ToOADate().ToString(CultureInfo.InvariantCulture))),
            int entero => new XElement(Hoja + "c", r, new XElement(Hoja + "v", entero.ToString(CultureInfo.InvariantCulture))),
            _ => throw new ArgumentException($"Tipo de celda no previsto: {valor.GetType()}", nameof(valor)),
        };
    }

    /// <summary>Un número tal como lo guarda Excel en el XML.</summary>
    internal sealed record Numero(string Crudo);

    internal sealed record ErrorDeExcel(string Texto);
}
