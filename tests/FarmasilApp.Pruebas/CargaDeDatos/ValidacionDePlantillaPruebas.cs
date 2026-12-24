using static FarmasilApp.Pruebas.CargaDeDatos.PlantillaDePrueba;

namespace FarmasilApp.Pruebas.CargaDeDatos;

/// <summary>
/// DEC-115: <c>cargar_datos.ps1 -SoloValidar</c> revisa la plantilla de datos reales sin conectarse a la base. Repite
/// las reglas de alta de Modelo, así que estas pruebas fijan que rechaza lo mismo.
/// </summary>
public sealed class ValidacionDePlantillaPruebas
{
    [Fact]
    [Trait("Especificacion", "RNF-0009")]
    [Trait("Tecnica", "T-018")]
    public void LaPlantillaVersionadaEstaVaciaYConservaSusTitulos()
    {
        var (codigo, salida) = Validar(RutaVersionada);

        // Protege además los datos reales: una plantilla llena no debe llegar al repositorio.
        Assert.Equal(1, codigo);
        Assert.Equal(
            [
                "La hoja «Proveedores» no tiene datos.",
                "La hoja «Medicamentos» no tiene datos.",
                "La hoja «Métodos de pago» no tiene datos.",
            ],
            Errores(salida));
        Assert.Contains("Remesas: 0 filas", salida, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    public void UnaPlantillaCorrectaNoTieneErrores()
    {
        using var plantilla = Valida();

        var (codigo, salida) = Validar(plantilla.Ruta);

        Assert.True(codigo == 0, salida);
        Assert.Contains("La plantilla no tiene errores.", salida, StringComparison.Ordinal);
        Assert.Contains("Remesas: 5 filas", salida, StringComparison.Ordinal);
    }

    /// <summary>
    /// DEC-136: une las acciones que solo difieren en mayúsculas, tildes o espacios, con la primera escritura, lo avisa sin
    /// detener la carga y muestra la lista final. No une las parecidas, y la ñ es otra letra.
    /// </summary>
    [Fact]
    [Trait("Especificacion", "ESP-0005")]
    [Trait("Tecnica", "T-001")]
    public void UneLasAccionesRepetidasYMuestraLaListaFinal()
    {
        using var plantilla = Valida();
        plantilla.Llenar(
            Medicamentos,
            ["Paracetamol 500 mg", "Protector  gástrico; Analgésico; analgésico", 10, "Droguería Ñusta SAC"],
            ["Jarabe 120 ml", " PROTECTOR GASTRICO ;;Analgesicos; Caña; Cana", 0, "Distribuidora Sur SAC"]);

        var (codigo, salida) = Validar(plantilla.Ruta);

        Assert.True(codigo == 0, salida);
        Assert.Equal(
            [
                "Analgésico: 1 medicamento",
                "Analgesicos: 1 medicamento",
                "Cana: 1 medicamento",
                "Caña: 1 medicamento",
                "Protector gástrico: 2 medicamentos",
            ],
            Lista(salida, "Acciones terapéuticas (5)"));
        Assert.Equal(
            ["«analgésico» se une a «Analgésico».", "«PROTECTOR GASTRICO» se une a «Protector gástrico»."],
            Lista(salida, "Aviso: acciones que solo difieren"));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0005")]
    [Trait("Especificacion", "ESP-0017")]
    [Trait("Especificacion", "ESP-0037")]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    public void InformaTodosLosErroresConSuHojaYFila()
    {
        var hoy = DateOnly.FromDateTime(TimeProvider.System.GetLocalNow().DateTime);
        using var plantilla = new PlantillaDePrueba();

        plantilla.Llenar(
            Proveedores,
            ["20100000001", "Uno SAC", null],
            ["2010000000", "Dos SAC", null],
            ["20100000001", "Tres SAC", null],
            ["20100000004", "UNO SAC", null],
            [new Numero("20100000005"), null, new string('9', 16)]);

        plantilla.Llenar(
            Medicamentos,
            ["Paracetamol", "Analgésico", 0, "Uno SAC"],
            ["Ibuprofeno", null, -1, "Otro SAC"],
            ["paracetamol", "Analgésico", new Numero("1.5"), "Uno SAC"],
            [],
            [new ErrorDeExcel("#N/A"), "Analgésico;" + new string('a', 151), null, null],
            ["Jarabe", " ; ; ", 0, "Uno SAC"]);

        plantilla.Llenar(
            Remesas,
            ["Paracetamol", "A1", new DateOnly(2099, 1, 1), 1, null, "Genérico", null, 1, null, null, null, null, null, null, "111"],
            ["Paracetamol", "a1", hoy, 0, "Otro SAC", "Generico", null, -1],
            ["Aspirina", null, "2099-01-01", new Numero("1.5"), null, "De marca", null, new Numero("2.555"), new Numero("20.5"), null, null, 100],
            [null, new Numero("1200000"), null, "diez", null, null, null, "2,50", 10, 1, 90, new Numero("1.5"), 60],
            ["Paracetamol", "A1", new DateOnly(2099, 1, 1), 1, null, "Comercial", null, 1, null, null, null, null, 60, 0],
            ["Paracetamol", "A2", new DateOnly(2099, 1, 1), 1, null, "Comercial", "Marca Sur", 1, null, null, null, null, 99999999, 1, "111"],
            ["Paracetamol", "A2", new DateOnly(2099, 1, 1), 1, null, "Genérico", "marca sur", 1, null, null, null, null, null, 300, new Numero("7750000000011")],
            ["Paracetamol", "A3", new DateOnly(2099, 1, 1), 1, null, "Genérico", new string('m', 61), 1, null, null, null, null, null, null, new string('1', 51)]);

        plantilla.Llenar(MetodosDePago, ["Efectivo"], ["EFECTIVO"], [new string('m', 51)]);

        var (codigo, salida) = Validar(plantilla.Ruta);

        Assert.Equal(1, codigo);
        Assert.Equal(
            [
                "Proveedores, fila 3: El RUC debe tener 11 dígitos («2010000000»).",
                "Proveedores, fila 4: El RUC 20100000001 ya está en la hoja (fila 2).",
                "Proveedores, fila 5: La razón social «UNO SAC» ya está en la hoja (fila 2).",
                "Proveedores, fila 6: «RUC» está guardado como número. Ponga la celda en formato Texto y vuelva a escribirlo.",
                "Proveedores, fila 6: Falta «Razón social».",
                "Proveedores, fila 6: «Teléfono» supera los 15 caracteres.",
                "Medicamentos, fila 3: Falta «Acción terapéutica».",
                "Medicamentos, fila 3: «Stock mínimo» debe ser un entero mayor o igual a cero.",
                "Medicamentos, fila 3: El proveedor «Otro SAC» no está en la hoja Proveedores.",
                "Medicamentos, fila 4: «Stock mínimo» debe ser un entero mayor o igual a cero.",
                "Medicamentos, fila 4: El medicamento «paracetamol» ya está en la hoja; agregue lo que los distingue (fila 2).",
                "Medicamentos, fila 6: «Nombre» no tiene un valor válido (#N/A).",
                "Medicamentos, fila 6: «Acción terapéutica»: cada acción admite hasta 150 caracteres.",
                "Medicamentos, fila 6: Falta «Stock mínimo».",
                "Medicamentos, fila 6: Falta «Proveedor habitual».",
                "Medicamentos, fila 7: «Acción terapéutica» no tiene ninguna acción.",
                "Remesas, fila 3: «Cantidad» debe ser un entero mayor que cero. No anote remesas sin unidades.",
                "Remesas, fila 3: «Precio por unidad» debe estar entre 0 y 99999999.99.",
                "Remesas, fila 3: El lote «a1» de «Paracetamol» ya está en la hoja (fila 2).",
                "Remesas, fila 3: El proveedor «Otro SAC» no está en la hoja Proveedores.",
                $"Remesas, fila 3: La fecha de vencimiento ({hoy:dd'/'MM'/'yyyy}) debe ser posterior a hoy. No anote remesas vencidas.",
                "Remesas, fila 4: Falta «Número de lote».",
                "Remesas, fila 4: «Fecha de vencimiento» debe ser una fecha, por ejemplo 31/12/2027 («2099-01-01»).",
                "Remesas, fila 4: «Cantidad» debe ser un entero mayor que cero. No anote remesas sin unidades.",
                "Remesas, fila 4: «Tipo» debe ser Genérico o Comercial («De marca»).",
                "Remesas, fila 4: «Precio por unidad» admite solo dos decimales.",
                "Remesas, fila 4: «Precio por blíster» y «Unidades por blíster» van juntos: llene los dos o deje los dos vacíos.",
                "Remesas, fila 4: «Precio por caja» y «Unidades por caja» van juntos: llene los dos o deje los dos vacíos.",
                "Remesas, fila 4: El medicamento «Aspirina» no está en la hoja Medicamentos.",
                "Remesas, fila 5: Falta «Medicamento».",
                "Remesas, fila 5: «Número de lote» está guardado como número. Ponga la celda en formato Texto y vuelva a escribirlo.",
                "Remesas, fila 5: Falta «Fecha de vencimiento».",
                "Remesas, fila 5: «Cantidad» debe ser un número, sin letras ni símbolos («diez»).",
                "Remesas, fila 5: Falta «Tipo».",
                "Remesas, fila 5: «Precio por unidad» debe ser un número, sin letras ni símbolos («2,50»).",
                "Remesas, fila 5: «Unidades por blíster» debe ser un entero mayor que uno.",
                "Remesas, fila 5: «Unidades por caja» debe ser un entero mayor que uno.",
                "Remesas, fila 5: «Costo pagado» y «Unidades compradas por ese costo» van juntos: llene los dos o deje los dos vacíos.",
                "Remesas, fila 6: «Unidades compradas por ese costo» debe ser un entero mayor que cero.",
                "Remesas, fila 6: Falta «Marca o laboratorio», obligatoria si el tipo es Comercial.",
                "Remesas, fila 6: El lote «A1» de «Paracetamol» ya está en la hoja (fila 2).",
                "Remesas, fila 7: El costo por unidad supera 999999.9999. Revise «Costo pagado» y «Unidades compradas por ese costo».",
                "Remesas, fila 7: El código de barras «111» ya está en otro medicamento, tipo o marca (fila 2).",
                "Remesas, fila 8: «Código de barras» está guardado como número. Ponga la celda en formato Texto y vuelva a escribirlo.",
                "Remesas, fila 8: «Costo pagado» y «Unidades compradas por ese costo» van juntos: llene los dos o deje los dos vacíos.",
                "Remesas, fila 8: El lote «A2» de «Paracetamol», marca «marca sur», ya está en la hoja (fila 7).",
                "Remesas, fila 9: «Marca o laboratorio» supera los 60 caracteres.",
                "Remesas, fila 9: «Código de barras» supera los 50 caracteres.",
                "Métodos de pago, fila 3: El método «EFECTIVO» ya está en la hoja (fila 2).",
                "Métodos de pago, fila 4: «Método de pago» supera los 50 caracteres.",
            ],
            Errores(salida));
    }

    private static (int Codigo, string Salida) Validar(string ruta) =>
        ScriptPowerShell.Ejecutar("cargar_datos.ps1", $"-Plantilla {ScriptPowerShell.Texto(ruta)} -SoloValidar");

    private static string[] Errores(string salida) => Lista(salida, "Errores en la plantilla");

    // Las líneas con guion que siguen al título.
    private static string[] Lista(string salida, string titulo) =>
        salida[salida.IndexOf(titulo, StringComparison.Ordinal)..]
            .Split('\n')
            .Skip(1)
            .Select(linea => linea.TrimEnd('\r'))
            .TakeWhile(linea => linea.StartsWith("  - ", StringComparison.Ordinal))
            .Select(linea => linea[4..])
            .ToArray();
}
