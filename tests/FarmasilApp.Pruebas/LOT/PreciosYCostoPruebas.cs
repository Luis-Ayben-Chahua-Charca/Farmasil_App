using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;

namespace FarmasilApp.Pruebas.LOT;

/// <summary>Reglas de los precios, las presentaciones y el costo de una remesa (DEC-135).</summary>
[Trait("Especificacion", "ESP-0041")]
[Trait("Tecnica", "T-001")]
public class PreciosYCostoPruebas
{
    [Fact]
    public void LasPresentacionesEmpiezanPorLaUnidadYSoloTraenLasQueSeVenden()
    {
        Assert.Equal(
            new[] { new PresentacionDto(Presentacion.Unidad, 1, 0.30m) },
            new PreciosRemesa(0.30m).Presentaciones());
        Assert.Equal(
            new[]
            {
                new PresentacionDto(Presentacion.Unidad, 1, 0.30m),
                new PresentacionDto(Presentacion.Blister, 14, 2.50m),
                new PresentacionDto(Presentacion.Caja, 28, 4.50m),
            },
            new PreciosRemesa(0.30m, 2.50m, 14, 4.50m, 28).Presentaciones());
    }

    [Theory]
    [InlineData("0", null, null, null, null, null)]
    [InlineData("99999999.99", "0", 2, "0.05", 2, null)]
    [InlineData("-0.01", null, null, null, null, MensajesLotes.PrecioInvalido)]
    [InlineData("100000000", null, null, null, null, MensajesLotes.PrecioInvalido)]
    [InlineData("1.005", null, null, null, null, MensajesLotes.PrecioInvalido)]
    [InlineData("1", "2", null, null, null, MensajesLotes.BlisterIncompleto)]
    [InlineData("1", null, 10, null, null, MensajesLotes.BlisterIncompleto)]
    [InlineData("1", "-2", 10, null, null, MensajesLotes.PrecioInvalido)]
    [InlineData("1", "2", 1, null, null, MensajesLotes.UnidadesBlisterInvalidas)]
    [InlineData("1", null, null, "2", null, MensajesLotes.CajaIncompleta)]
    [InlineData("1", null, null, "2", 0, MensajesLotes.UnidadesCajaInvalidas)]
    public void CadaPrecioVaConSusUnidades(
        string unidad, string? blister, int? enBlister, string? caja, int? enCaja, string? mensaje)
    {
        var precios = new PreciosRemesa(Decimal(unidad)!.Value, Decimal(blister), enBlister, Decimal(caja), enCaja);

        var error = Record.Exception(precios.Validar);

        Assert.Equal(mensaje, error?.Message);
        Assert.True(error is null or ReglaDeNegocioException);
    }

    [Theory]
    [InlineData(null, null, null)]
    [InlineData("60", 300, "0.2")]
    [InlineData("0", 5, "0")]
    [InlineData("1", 3, "0.3333")]
    [InlineData("123.45", 1000, "0.1235")]
    public void ElCostoSeGuardaPorUnidadConCuatroDecimales(string? pagado, int? compradas, string? costo)
    {
        Assert.Equal(Decimal(costo), ReglaCostoRemesa.PorUnidad(Decimal(pagado), compradas));
    }

    [Theory]
    [InlineData("60", null, MensajesLotes.CostoIncompleto)]
    [InlineData(null, 300, MensajesLotes.CostoIncompleto)]
    [InlineData("60", 0, MensajesLotes.UnidadesCompradasInvalidas)]
    [InlineData("-1", 1000000, MensajesLotes.CostoInvalido)]
    [InlineData("1000000", 1, MensajesLotes.CostoInvalido)]
    public void UnCostoMalEscritoSeRechaza(string? pagado, int? compradas, string mensaje)
    {
        var error = Assert.Throws<ReglaDeNegocioException>(() => ReglaCostoRemesa.PorUnidad(Decimal(pagado), compradas));

        Assert.Equal(mensaje, error.Message);
    }

    /// <summary>El promedio pondera con lo que había y lo que entra al stock, y se redondea solo al final.</summary>
    [Theory]
    [InlineData("0.20", 100, "0.30", 300, "0.275")]
    [InlineData("0.10", 1, "0.20", 2, "0.1667")]
    [InlineData("0", 10, "0.50", 10, "0.25")]
    [InlineData("0.20", 100, null, 300, "0.20")]
    [InlineData(null, 100, "0.30", 300, null)]
    [InlineData(null, 100, null, 300, null)]
    [InlineData("0.20", 0, "0.30", 300, "0.30")]
    [InlineData(null, 0, "0.30", 300, "0.30")]
    [InlineData("0.20", 0, null, 300, "0.20")]
    [InlineData("999999.9999", 2147483647, "999999.9999", 2147483647, "999999.9999")]
    public void ElCostoAlSumarSigueLasReglas(string? actual, int stock, string? entrada, int entran, string? esperado)
    {
        Assert.Equal(Decimal(esperado), ReglaCostoRemesa.AlSumar(Decimal(actual), stock, Decimal(entrada), entran));
    }

    private static decimal? Decimal(string? texto) =>
        texto is null ? null : decimal.Parse(texto, System.Globalization.CultureInfo.InvariantCulture);
}
