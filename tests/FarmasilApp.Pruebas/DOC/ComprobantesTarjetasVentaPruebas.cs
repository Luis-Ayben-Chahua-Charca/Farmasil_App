using System.Collections.Specialized;
using FarmasilApp.Modelo.DOC;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.Pruebas.REP;
using FarmasilApp.Pruebas.VistaModelo;
using FarmasilApp.VistaModelo.DOC;

namespace FarmasilApp.Pruebas.DOC;

/// <summary>
/// ESP-0009 y HAL-059: DOC-PNL-VENTAS muestra una tarjeta DOC-CRD-VENTA por venta pendiente, los filtros
/// DOC-SRH-VENTA y DOC-FEC-FILTRO-VENTA reducen la lista y DOC-BTN-SELECCIONAR-VENTA lleva la venta a la ficha.
/// </summary>
public class ComprobantesTarjetasVentaPruebas
{
    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-002")]
    public async Task HayUnaTarjetaPorVentaPendienteConSuCodigoFechaYMonto()
    {
        var vistaModelo = await CrearVistaModelo(idsConComprobanteEmitido: 2);

        Assert.Equal(new[] { 1, 3 }, vistaModelo.VentasPendientes.Select(v => v.IdVenta));
        var tarjeta = vistaModelo.VentasPendientes[1];
        Assert.Equal("VEN-2026-003", tarjeta.CodigoVenta);
        Assert.Equal(new DateTime(2026, 11, 21, 16, 30, 0), tarjeta.FechaHora);
        Assert.Equal(88.00m, tarjeta.MontoTotal);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-002")]
    public async Task SeleccionarDesdeLaTarjetaLlevaElCodigoYElTotalALaFicha()
    {
        var vistaModelo = await CrearVistaModelo();
        var tarjeta = vistaModelo.VentasPendientes.Single(v => v.IdVenta == 2);

        Assert.True(vistaModelo.SeleccionarVentaCommand.CanExecute(tarjeta));
        vistaModelo.SeleccionarVentaCommand.Execute(tarjeta);

        Assert.Same(tarjeta, vistaModelo.VentaSeleccionada);
        Assert.Equal("VEN-2026-002", vistaModelo.CodigoVentaSeleccionada);
        Assert.Equal(120.00m, vistaModelo.MontoTotalSeleccionado);
        Assert.True(vistaModelo.CrearComprobanteCommand.CanExecute(null));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-001")]
    public async Task SeleccionarSinTarjetaNoCambiaLaFicha()
    {
        var vistaModelo = await CrearVistaModelo();
        var elegida = vistaModelo.VentasPendientes[0];
        vistaModelo.SeleccionarVentaCommand.Execute(elegida);

        Assert.False(vistaModelo.SeleccionarVentaCommand.CanExecute(null));
        vistaModelo.SeleccionarVentaCommand.Execute(null);

        Assert.Same(elegida, vistaModelo.VentaSeleccionada);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-001")]
    public async Task ElCodigoFiltraLasTarjetasPorCoincidenciaParcial()
    {
        var vistaModelo = await CrearVistaModelo();

        vistaModelo.BuscarCodigoVenta = "003";
        Assert.Equal(new[] { 3 }, vistaModelo.VentasPendientes.Select(v => v.IdVenta));

        vistaModelo.BuscarCodigoVenta = "VEN-2025";
        Assert.Empty(vistaModelo.VentasPendientes);

        vistaModelo.BuscarCodigoVenta = "  ven-2026-002 ";
        Assert.Equal(new[] { 2 }, vistaModelo.VentasPendientes.Select(v => v.IdVenta));

        vistaModelo.BuscarCodigoVenta = string.Empty;
        Assert.Equal(3, vistaModelo.VentasPendientes.Count);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-001")]
    public async Task LaFechaFiltraLasTarjetasPorDiaSinImportarLaHora()
    {
        var vistaModelo = await CrearVistaModelo();

        vistaModelo.FechaFiltroVenta = new DateTime(2026, 11, 21);

        Assert.Equal(new[] { 2, 3 }, vistaModelo.VentasPendientes.Select(v => v.IdVenta));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-001")]
    public async Task FiltrarQuitaLaSeleccionSiSuTarjetaDejaDeVerseYNoSePuedeElegirUnaOculta()
    {
        var vistaModelo = await CrearVistaModelo();
        var primera = vistaModelo.VentasPendientes[0];
        vistaModelo.SeleccionarVentaCommand.Execute(primera);

        vistaModelo.FechaFiltroVenta = new DateTime(2026, 11, 21);
        Assert.Null(vistaModelo.VentaSeleccionada);
        Assert.Equal(string.Empty, vistaModelo.CodigoVentaSeleccionada);

        vistaModelo.SeleccionarVentaCommand.Execute(primera);
        Assert.Null(vistaModelo.VentaSeleccionada);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-001")]
    public async Task FiltrarConservaLaSeleccionSiSuTarjetaSigueVisibleAunqueElComboLaVacie()
    {
        var vistaModelo = await CrearVistaModelo();
        // Como DOC-CMB-CODIGO-VENTA: al vaciarse su lista, el combo deja la selección en null.
        vistaModelo.VentasPendientes.CollectionChanged += (_, e) =>
        {
            if (e.Action == NotifyCollectionChangedAction.Reset)
            {
                vistaModelo.VentaSeleccionada = null;
            }
        };
        var tercera = vistaModelo.VentasPendientes.Single(v => v.IdVenta == 3);
        vistaModelo.SeleccionarVentaCommand.Execute(tercera);

        vistaModelo.BuscarCodigoVenta = "003";

        Assert.Same(tercera, vistaModelo.VentaSeleccionada);
        Assert.Equal(88.00m, vistaModelo.MontoTotalSeleccionado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-004")]
    public async Task LaVentaPendienteSeNombraConSuCodigoVisible()
    {
        var vistaModelo = await CrearVistaModelo();

        Assert.Equal("VEN-2026-001", vistaModelo.VentasPendientes[0].ToString());
    }

    private static async Task<ComprobantesViewModel> CrearVistaModelo(params int[] idsConComprobanteEmitido)
    {
        var ventas = new VentasFalsas();
        ventas.Agregar(Venta(1, new DateTime(2026, 11, 20, 9, 15, 0), 45.50m));
        ventas.Agregar(Venta(2, new DateTime(2026, 11, 21, 8, 0, 0), 120.00m));
        ventas.Agregar(Venta(3, new DateTime(2026, 11, 21, 16, 30, 0), 88.00m));
        var repositorio = new ComprobanteRepositorioFalso
        {
            IdsVentasConComprobanteEmitido = idsConComprobanteEmitido
        };
        var sesion = new SesionSimulada();
        var vistaModelo = new ComprobantesViewModel(
            new ComprobanteServicio(repositorio, ventas, sesion, TimeProvider.System),
            new PdfServicioFalso(),
            new MensajeServicioFalso(),
            new AperturaArchivosFalsa(),
            sesion);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        return vistaModelo;
    }

    private static VentaDto Venta(int id, DateTime fechaHora, decimal monto) => new()
    {
        IdVenta = id,
        FechaHora = fechaHora,
        MontoTotal = monto
    };
}
