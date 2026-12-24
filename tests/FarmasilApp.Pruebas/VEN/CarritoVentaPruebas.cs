using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.VEN;

namespace FarmasilApp.Pruebas.VEN;

/// <summary>Detalle de la venta en curso (ESP-0001; DEC-036, DEC-067).</summary>
[Trait("Especificacion", "ESP-0001")]
[Trait("Tecnica", "T-002")]
public class CarritoVentaPruebas
{
    private static RemesaVendibleDto Remesa(int idLote, decimal precio, int idProducto = 1, PreciosRemesa? precios = null) => new()
    {
        IdLote = idLote,
        IdProducto = idProducto,
        NombreMedicamento = $"Medicamento {idProducto}",
        NumeroLote = $"LOTE-{idLote}",
        Marca = "Marca Andina",
        Presentaciones = (precios ?? new PreciosRemesa(precio)).Presentaciones(),
        FechaVencimiento = new DateOnly(2027, 11, 14),
        StockActual = 100,
    };

    [Fact]
    public void UnCarritoNuevoEstaVacioYSuTotalEsCero()
    {
        var carrito = new CarritoVenta();

        Assert.Empty(carrito.Lineas);
        Assert.Equal(0m, carrito.MontoTotal);
    }

    [Fact]
    public void AgregarUnaRemesaCreaUnaLineaConSuPrecioYSuSubtotal()
    {
        var carrito = new CarritoVenta();

        carrito.Agregar(Remesa(1, 2.50m), 3);

        var linea = Assert.Single(carrito.Lineas);
        Assert.Equal(1, linea.IdLote);
        Assert.Equal("LOTE-1", linea.NumeroLote);
        Assert.Equal("Marca Andina", linea.Marca);
        Assert.Equal(3, linea.Cantidad);
        Assert.Equal(2.50m, linea.PrecioUnitario);
        Assert.Equal(7.50m, linea.Subtotal);
        Assert.Equal(7.50m, carrito.MontoTotal);
    }

    [Fact]
    public void AgregarLaMismaRemesaAcumulaLaCantidadEnUnaSolaLinea()
    {
        var carrito = new CarritoVenta();
        carrito.Agregar(Remesa(1, 2.50m), 2);

        carrito.Agregar(Remesa(1, 2.50m), 3);

        var linea = Assert.Single(carrito.Lineas);
        Assert.Equal(5, linea.Cantidad);
        Assert.Equal(12.50m, carrito.MontoTotal);
        Assert.Equal(5, carrito.UnidadesDe(1));
    }

    [Fact]
    public void LaLineaExistenteConservaSuPrecioUnitarioAunqueCambieElPrecioVigente()
    {
        var carrito = new CarritoVenta();
        carrito.Agregar(Remesa(1, 2.50m), 1);

        carrito.Agregar(Remesa(1, 9.99m), 1);

        Assert.Equal(2.50m, Assert.Single(carrito.Lineas).PrecioUnitario);
    }

    [Fact]
    public void ElTotalSumaTodasLasLineasSinErrorDeRedondeo()
    {
        var carrito = new CarritoVenta();
        carrito.Agregar(Remesa(1, 0.10m), 3);
        carrito.Agregar(Remesa(2, 0.20m, idProducto: 2), 3);

        Assert.Equal(0.90m, carrito.MontoTotal);
    }

    [Fact]
    public void QuitarRetiraSoloLaLineaIndicadaYActualizaElTotal()
    {
        var carrito = new CarritoVenta();
        carrito.Agregar(Remesa(1, 2.50m), 2);
        carrito.Agregar(Remesa(2, 4.00m, idProducto: 2), 1);

        var quitada = carrito.Quitar(1);

        Assert.True(quitada);
        Assert.Equal(new[] { 2 }, carrito.Lineas.Select(linea => linea.IdLote));
        Assert.Equal(4.00m, carrito.MontoTotal);
        Assert.Equal(0, carrito.UnidadesDe(1));
    }

    [Fact]
    public void QuitarUnaRemesaQueNoFiguraNoCambiaNadaYDevuelveFalso()
    {
        var carrito = new CarritoVenta();
        carrito.Agregar(Remesa(1, 2.50m), 1);

        Assert.False(carrito.Quitar(99));

        Assert.Single(carrito.Lineas);
    }

    [Fact]
    [Trait("Decision", "DEC-140")]
    public void QuitarUnidadRestaUnoYConservaElPrecioYElLugarDeLaLinea()
    {
        var carrito = new CarritoVenta();
        carrito.Agregar(Remesa(1, 2.50m), 3);
        carrito.Agregar(Remesa(2, 4.00m, idProducto: 2), 1);

        Assert.True(carrito.QuitarUno(1));

        Assert.Equal(new[] { (1, 2, 2.50m), (2, 1, 4.00m) }, carrito.Lineas.Select(l => (l.IdLote, l.Cantidad, l.PrecioUnitario)));
        Assert.Equal(9.00m, carrito.MontoTotal);
    }

    [Theory]
    [Trait("Decision", "DEC-140")]
    [InlineData(1)]
    [InlineData(99)]
    public void QuitarUnidadNoRetiraLaUltimaNiCambiaNadaSiLaRemesaNoFigura(int idLote)
    {
        var carrito = new CarritoVenta();
        carrito.Agregar(Remesa(1, 2.50m), 1);

        Assert.False(carrito.QuitarUno(idLote));

        Assert.Equal(1, Assert.Single(carrito.Lineas).Cantidad);
    }

    [Fact]
    [Trait("Decision", "DEC-140")]
    public void LasConfirmacionesSeOlvidanAlQuitarLaUltimaLineaYNoAntes()
    {
        var carrito = new CarritoVenta();
        carrito.Agregar(Remesa(1, 2.50m), 1);
        carrito.Agregar(Remesa(2, 4.00m, idProducto: 2), 1);
        carrito.Confirmar(new[] { 2 });

        carrito.Quitar(1);
        Assert.True(carrito.EstaConfirmada(2));

        carrito.Quitar(2);
        Assert.False(carrito.EstaConfirmada(2));
    }

    [Fact]
    public void VaciarDejaElCarritoSinLineas()
    {
        var carrito = new CarritoVenta();
        carrito.Agregar(Remesa(1, 2.50m), 1);

        carrito.Vaciar();

        Assert.Empty(carrito.Lineas);
        Assert.Equal(0m, carrito.MontoTotal);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void UnaCantidadNoPositivaSeRechazaEnElCarrito(int cantidad)
    {
        var carrito = new CarritoVenta();

        Assert.Throws<ArgumentOutOfRangeException>(() => carrito.Agregar(Remesa(1, 2.50m), cantidad));
    }

    [Fact]
    public void SinRemesaOSinPresentacionSeRechaza()
    {
        var remesa = Remesa(1, 2.50m);

        Assert.Throws<ArgumentNullException>(() => new CarritoVenta().Agregar(null!, remesa.Unidad(), 1));
        Assert.Throws<ArgumentNullException>(() => new CarritoVenta().Agregar(remesa, null!, 1));
    }

    /// <summary>DEC-135: la unidad y el blíster de la misma remesa son dos líneas, y el stock ve la suma en unidades.</summary>
    [Fact]
    public void CadaPresentacionDeLaRemesaEsUnaLinea()
    {
        var carrito = new CarritoVenta();
        var remesa = Remesa(1, 0.30m, precios: new PreciosRemesa(0.30m, 2.50m, 10, 22m, 100));

        carrito.Agregar(remesa, 3);
        carrito.Agregar(remesa, remesa.En(Presentacion.Blister), 2);
        carrito.Agregar(remesa, 1);

        Assert.Equal(
            new[] { (Presentacion.Unidad, 4, 4, 1.20m), (Presentacion.Blister, 2, 20, 5.00m) },
            carrito.Lineas.Select(l => (l.Presentacion, l.Cantidad, l.Unidades, l.Subtotal)));
        Assert.Equal((24, 6.20m), (carrito.UnidadesDe(1), carrito.MontoTotal));

        // «Quitar uno» y «Quitar producto» actúan solo sobre su línea.
        Assert.True(carrito.QuitarUno(1, Presentacion.Blister));
        Assert.False(carrito.QuitarUno(1, Presentacion.Blister));
        Assert.False(carrito.QuitarUno(1, Presentacion.Caja));
        Assert.Equal(14, carrito.UnidadesDe(1));
        Assert.True(carrito.Quitar(1, Presentacion.Unidad));
        Assert.Equal(Presentacion.Blister, Assert.Single(carrito.Lineas).Presentacion);
    }
}
