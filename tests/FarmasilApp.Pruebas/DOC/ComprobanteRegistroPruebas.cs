using FarmasilApp.Modelo.DOC;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.Pruebas.REP;
using FarmasilApp.Pruebas.VistaModelo;
using FarmasilApp.VistaModelo.DOC;
namespace FarmasilApp.Pruebas.DOC;

/// <summary>
/// ESP-0009: lista de ventas pendientes, monto tomado de la venta y flujo de la VistaModelo.
/// </summary>
public class ComprobanteRegistroPruebas
{
    private readonly MensajeServicioFalso _mensajes = new();

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-004")]
    public void LaListaPendienteExcluyeLasVentasConComprobanteEmitido()
    {
        var repositorio = new ComprobanteRepositorioFalso
        {
            IdsVentasConComprobanteEmitido = new[] { 1 }
        };
        var ventas = CrearVentas();
        var servicio = CrearServicio(repositorio, ventas);

        var pendientes = servicio.ConsultarVentasPendientes();

        Assert.Equal(new[] { 2, 3 }, pendientes.Select(v => v.IdVenta));
        // OBS-051: Ventas recibe las que debe excluir; no devuelve todas para descartarlas en memoria.
        Assert.Equal(new[] { 1 }, Assert.Single(ventas.Filtros).IdsExcluidos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-004")]
    public void LaListaPendienteIncluyeLaVentaCuyoComprobanteEstaAnulado()
    {
        // La venta 3 solo tiene un comprobante Anulado, así que el repositorio no la informa como Emitida.
        var repositorio = new ComprobanteRepositorioFalso
        {
            IdsVentasConComprobanteEmitido = new[] { 1 }
        };
        var servicio = CrearServicio(repositorio, CrearVentas());

        var pendientes = servicio.ConsultarVentasPendientes();

        Assert.Contains(pendientes, v => v.IdVenta == 3);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-006")]
    public async Task AlSeleccionarUnaVentaSeMuestraSuMontoYNoSePuedeEditar()
    {
        var vistaModelo = await CrearVistaModelo(new ComprobanteRepositorioFalso());

        vistaModelo.VentaSeleccionada = vistaModelo.VentasPendientes.Single(v => v.IdVenta == 2);

        Assert.Equal(4.00m, vistaModelo.MontoTotalSeleccionado);
        Assert.Null(typeof(ComprobantesViewModel)
            .GetProperty(nameof(ComprobantesViewModel.MontoTotalSeleccionado))!.SetMethod);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-004")]
    public async Task AlIniciarLaListaDeVentasNoIncluyeLasEmitidas()
    {
        var repositorio = new ComprobanteRepositorioFalso
        {
            IdsVentasConComprobanteEmitido = new[] { 1 }
        };

        var vistaModelo = await CrearVistaModelo(repositorio);

        Assert.Equal(new[] { 2, 3 }, vistaModelo.VentasPendientes.Select(v => v.IdVenta));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-002")]
    public async Task ConfirmarLaEmisionRegistraYActualizaLaTablaDeComprobantes()
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var vistaModelo = await CrearVistaModelo(repositorio);
        PrepararEmision(vistaModelo, idVenta: 2);

        await vistaModelo.ConfirmarEmisionCommand.ExecuteAsync();

        Assert.Equal(2, repositorio.UltimaVentaRegistrada);
        Assert.Contains(vistaModelo.Comprobantes, c => c.NumeroComprobante == "NV-000001");
        Assert.DoesNotContain(vistaModelo.VentasPendientes, v => v.IdVenta == 2);
        Assert.False(vistaModelo.PrevisualizacionVisible);
        Assert.Equal((MensajesComprobantes.Titulo, MensajesComprobantes.RegistroCorrecto), Assert.Single(_mensajes.Exitos));
        Assert.Empty(_mensajes.Advertencias);
        Assert.Empty(_mensajes.Errores);
        Assert.Equal("Se encontraron 1 nota(s) de venta.", vistaModelo.Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-002")]
    public async Task CancelarLaEmisionNoRegistraNada()
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var vistaModelo = await CrearVistaModelo(repositorio);
        PrepararEmision(vistaModelo, idVenta: 2);

        vistaModelo.CancelarEmisionCommand.Execute(null);

        Assert.Null(repositorio.UltimaVentaRegistrada);
        Assert.False(vistaModelo.PrevisualizacionVisible);
        Assert.Contains(vistaModelo.VentasPendientes, v => v.IdVenta == 2);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Decision", "DEC-139")]
    [Trait("Tecnica", "T-004")]
    public async Task LaNotaNuevaQuedaElegidaAunqueLosFiltrosLaOcultaran()
    {
        var repositorio = new ComprobanteRepositorioFalso();
        repositorio.Registrar(new DateTime(2026, 11, 20), 1);
        var vistaModelo = await CrearVistaModelo(repositorio);
        vistaModelo.NumeroComprobante = "NV-000001";
        vistaModelo.FechaEmisionTexto = "20/11/2026";
        PrepararEmision(vistaModelo, idVenta: 2);

        await vistaModelo.ConfirmarEmisionCommand.ExecuteAsync();

        Assert.Equal("NV-000002", vistaModelo.ComprobanteSeleccionado?.NumeroComprobante);
        Assert.Equal(2, vistaModelo.Comprobantes.Count);
        Assert.Equal((string.Empty, string.Empty), (vistaModelo.NumeroComprobante, vistaModelo.FechaEmisionTexto));
        Assert.True(vistaModelo.DescargarPdfCommand.CanExecute(null));
    }

    /// <summary>Desde otro puesto se generó la nota de la misma venta con la vista previa abierta.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-012")]
    public async Task SiLaVentaYaTieneNotaSeAvisaYNoSeGeneraOtra()
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var vistaModelo = await CrearVistaModelo(repositorio);
        PrepararEmision(vistaModelo, idVenta: 2);
        repositorio.IdsVentasConComprobanteEmitido = new[] { 2 };

        await vistaModelo.ConfirmarEmisionCommand.ExecuteAsync();

        Assert.Equal((MensajesComprobantes.Titulo, MensajesComprobantes.VentaYaEmitida), Assert.Single(_mensajes.Advertencias));
        Assert.Empty(_mensajes.Exitos);
        Assert.True(vistaModelo.PrevisualizacionVisible);
        Assert.Null(repositorio.UltimaVentaRegistrada);
    }

    private static void PrepararEmision(ComprobantesViewModel vistaModelo, int idVenta)
    {
        vistaModelo.VentaSeleccionada = vistaModelo.VentasPendientes.Single(v => v.IdVenta == idVenta);
        vistaModelo.CrearComprobanteCommand.Execute(null);
    }

    private async Task<ComprobantesViewModel> CrearVistaModelo(ComprobanteRepositorioFalso repositorio)
    {
        var vistaModelo = new ComprobantesViewModel(
            CrearServicio(repositorio, CrearVentas()),
            new PdfServicioFalso(),
            _mensajes,
            new AperturaArchivosFalsa(),
            new SesionSimulada());
        await vistaModelo.InicializarCommand.ExecuteAsync();
        return vistaModelo;
    }

    private static ComprobanteServicio CrearServicio(ComprobanteRepositorioFalso repositorio, VentasFalsas ventas)
        => new(repositorio, ventas, new SesionSimulada(), TimeProvider.System);

    private static VentasFalsas CrearVentas()
    {
        var ventas = new VentasFalsas();
        ventas.Agregar(Venta(1, 5.00m));
        ventas.Agregar(Venta(2, 4.00m));
        ventas.Agregar(Venta(3, 2.50m));
        return ventas;
    }

    private static VentaDto Venta(int id, decimal monto) => new()
    {
        IdVenta = id,
        FechaHora = new DateTime(2026, 11, 20, 10, 0, 0),
        MontoTotal = monto,
        IdMetodoPago = 1,
        IdUsuario = 2,
        Detalle = new[]
        {
            new DetalleVentaDto
            {
                IdLote = 1,
                NombreProducto = "Paracetamol",
                NumeroLote = "PAR-001",
                Cantidad = 1,
                Unidades = 1,
                PrecioUnitario = monto
            }
        }
    };
}
