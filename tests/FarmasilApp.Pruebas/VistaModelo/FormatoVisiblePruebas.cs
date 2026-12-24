using System.Globalization;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.Pruebas.VistaModelo;

/// <summary>
/// Formato común de las fechas y los montos visibles (DEC-101). Cada caso se comprueba con la cultura del equipo en
/// en-US y en es-ES: el resultado no debe cambiar.
/// </summary>
public class FormatoVisiblePruebas
{
    public static TheoryData<string> CulturasDelEquipo => new() { "en-US", "es-ES", "es-PE" };

    [Theory]
    [MemberData(nameof(CulturasDelEquipo))]
    public void LaFechaSeMuestraConDiaYMesDeDosDigitos(string culturaEquipo)
    {
        ConCultura(culturaEquipo, () =>
        {
            Assert.Equal("02/05/2027", FormatoVisible.Fecha(new DateOnly(2027, 5, 2)));
            Assert.Equal("11/05/2026", FormatoVisible.Fecha(new DateTime(2026, 5, 11, 18, 45, 0)));
        });
    }

    [Theory]
    [MemberData(nameof(CulturasDelEquipo))]
    public void LaFechaYHoraSeMuestraEnVeinticuatroHoras(string culturaEquipo)
    {
        ConCultura(culturaEquipo, () =>
            Assert.Equal("05/01/2027 14:30", FormatoVisible.FechaHora(new DateTime(2027, 1, 5, 14, 30, 59))));
    }

    [Theory]
    [MemberData(nameof(CulturasDelEquipo))]
    public void ElMontoLlevaDosDecimalesConPunto(string culturaEquipo)
    {
        ConCultura(culturaEquipo, () =>
        {
            Assert.Equal("6.50", FormatoVisible.Monto(6.5m));
            Assert.Equal("1234.00", FormatoVisible.Monto(1234m));
            Assert.Equal("0.00", FormatoVisible.Monto(0m));
        });
    }

    [Theory]
    [MemberData(nameof(CulturasDelEquipo))]
    public void LaMonedaSeMuestraEnSoles(string culturaEquipo)
    {
        ConCultura(culturaEquipo, () =>
        {
            Assert.Equal("S/ 6.50", FormatoVisible.Moneda(6.5m));
            Assert.Equal("S/ 1234.57", FormatoVisible.Moneda(1234.567m));
            Assert.Equal("S/ 0.1567", FormatoVisible.Costo(0.1567m));
            Assert.Equal("-0.50", FormatoVisible.MontoExacto(-0.5m));
        });
    }

    [Theory]
    [InlineData("en-US", "5.00", 5.00)]
    [InlineData("en-US", "5,00", 5.00)]
    [InlineData("es-ES", "5.00", 5.00)]
    [InlineData("es-ES", "5,00", 5.00)]
    [InlineData("es-ES", " 12,5 ", 12.5)]
    [InlineData("en-US", "7", 7)]
    public void ElMontoEscritoAceptaPuntoOComa(string culturaEquipo, string texto, double esperado)
    {
        ConCultura(culturaEquipo, () =>
        {
            Assert.True(FormatoVisible.TryLeerMonto(texto, out var monto));
            Assert.Equal((decimal)esperado, monto);
        });
    }

    [Theory]
    [InlineData("1,234.50")]
    [InlineData("1.234,50")]
    [InlineData("1 234")]
    [InlineData("abc")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void ElMontoEscritoRechazaMilesYTextoNoNumerico(string? texto)
    {
        foreach (var culturaEquipo in new[] { "en-US", "es-ES" })
        {
            ConCultura(culturaEquipo, () => Assert.False(FormatoVisible.TryLeerMonto(texto, out _)));
        }
    }

    [Fact]
    public void LaCulturaDeLaInterfazEsDeSoloLecturaYConElFormatoComun()
    {
        var cultura = FormatoVisible.Cultura;

        Assert.True(cultura.IsReadOnly);
        Assert.Equal("dd/MM/yyyy", cultura.DateTimeFormat.ShortDatePattern);
        Assert.Equal(".", cultura.NumberFormat.NumberDecimalSeparator);
        Assert.Equal("S/ 6.50", 6.5m.ToString("C2", cultura));
    }

    private static void ConCultura(string nombre, Action accion)
    {
        var anterior = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(nombre);
            accion();
        }
        finally
        {
            CultureInfo.CurrentCulture = anterior;
        }
    }
}
