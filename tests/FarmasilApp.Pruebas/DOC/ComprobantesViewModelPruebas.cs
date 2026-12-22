using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DOC;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.Pruebas.DOC;
using FarmasilApp.VistaModelo.DOC;

namespace FarmasilApp.Pruebas.VistaModelo;

public class ComprobantesViewModelPruebas
{
    private readonly MensajeServicioFalso _mensajes = new();

    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-002")]
    public async Task InicializaFiltrosYComandoDeConsulta()
    {
        var vistaModelo = await Crear(new ComprobanteRepositorioFalso(), new VentasFalsas());

        Assert.Equal(new[] { "Todos", "Boleta", "Factura" }, vistaModelo.TiposComprobante);
        Assert.Equal("Todos", vistaModelo.TipoComprobanteSeleccionado);
        Assert.Empty(vistaModelo.Comprobantes);
        Assert.True(vistaModelo.ConsultarCommand.CanExecute(null));
        Assert.False(vistaModelo.Consultando);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-002")]
    public async Task ConsultarCargaResultadosYMuestraCantidad()
    {
        var repositorio = new ComprobanteRepositorioFalso
        {
            Resultados = new[]
            {
                new ComprobanteTributario
                {
                    IdComprobante = 1,
                    IdVenta = 10,
                    NumeroComprobante = "B001-000001",
                    TipoComprobante = "Boleta",
                    FechaEmision = new DateTime(2026, 11, 17),
                    EstadoDocumento = "Emitido"
                }
            }
        };
        var ventas = new VentasFalsas();
        ventas.Agregar(new VentaDto { IdVenta = 10, MontoTotal = 35.90m });
        var vistaModelo = await Crear(repositorio, ventas);

        await vistaModelo.ConsultarCommand.ExecuteAsync();

        var comprobante = Assert.Single(vistaModelo.Comprobantes);
        Assert.Equal(35.90m, comprobante.MontoTotal);
        Assert.Equal("Se encontraron 1 comprobante(s).", vistaModelo.Mensaje);
        Assert.False(vistaModelo.Consultando);
        Assert.True(vistaModelo.ConsultarCommand.CanExecute(null));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-002")]
    public async Task ConsultaSinResultadosMuestraMensajeYListaVacia()
    {
        var vistaModelo = await Crear(new ComprobanteRepositorioFalso(), new VentasFalsas());

        await vistaModelo.ConsultarCommand.ExecuteAsync();

        Assert.Empty(vistaModelo.Comprobantes);
        Assert.Equal(MensajesComprobantes.SinResultados, vistaModelo.Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-001")]
    public async Task ReglaDeNegocioMuestraSuMensajeYLimpiaResultados()
    {
        var repositorio = new ComprobanteRepositorioFalso
        {
            Resultados = new[]
            {
                new ComprobanteTributario { IdComprobante = 1, IdVenta = 10 }
            }
        };
        var vistaModelo = await Crear(repositorio, new VentasFalsas());
        await vistaModelo.ConsultarCommand.ExecuteAsync();
        vistaModelo.TipoComprobanteSeleccionado = "Nota de crédito";

        await vistaModelo.ConsultarCommand.ExecuteAsync();

        Assert.Empty(vistaModelo.Comprobantes);
        Assert.Equal((MensajesComprobantes.Titulo, MensajesComprobantes.TipoInvalido), Assert.Single(_mensajes.Advertencias));
        Assert.Equal(MensajesComprobantes.IndicacionInicial, vistaModelo.Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-002")]
    public async Task ErrorTecnicoMuestraMensajeGenericoYLimpiaResultados()
    {
        var repositorio = new ComprobanteRepositorioFalso
        {
            Resultados = new[]
            {
                new ComprobanteTributario { IdComprobante = 1, IdVenta = 10 }
            }
        };
        var vistaModelo = await Crear(repositorio, new VentasFalsas());
        await vistaModelo.ConsultarCommand.ExecuteAsync();
        repositorio.FallarAlConsultar = true;

        await vistaModelo.ConsultarCommand.ExecuteAsync();

        Assert.Empty(vistaModelo.Comprobantes);
        Assert.Equal((MensajesComprobantes.Titulo, MensajesComprobantes.ErrorConsulta), Assert.Single(_mensajes.Errores));
        Assert.False(vistaModelo.Consultando);
        Assert.True(vistaModelo.ConsultarCommand.CanExecute(null));
    }

    [Theory]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-001")]
    [InlineData(false)]
    [InlineData(true)]
    public async Task FechaInvalidaCancelaInclusoDespuesDeUnaConsultaConFechaValida(bool consultaPrevia)
    {
        var repositorio = new ComprobanteRepositorioFalso
        {
            Resultados = new[] { new ComprobanteTributario { IdVenta = 1 } }
        };
        var vistaModelo = await Crear(repositorio, new VentasFalsas());
        if (consultaPrevia)
        {
            vistaModelo.FechaEmision = new DateTime(2026, 11, 17);
            await vistaModelo.ConsultarCommand.ExecuteAsync();
            Assert.Single(vistaModelo.Comprobantes);
        }

        var llamadasPrevias = repositorio.Consultas;
        vistaModelo.FechaEmisionTexto = "31/02/2026";
        await vistaModelo.ConsultarCommand.ExecuteAsync();

        Assert.Equal(llamadasPrevias, repositorio.Consultas);
        Assert.Empty(vistaModelo.Comprobantes);
        Assert.Equal("31/02/2026", vistaModelo.FechaEmisionTexto);
        Assert.Equal(MensajesComprobantes.FechaInvalida, Assert.Single(_mensajes.Advertencias).Mensaje);
        Assert.True(vistaModelo.ConsultarCommand.CanExecute(null));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-002")]
    public async Task FechaDelCalendarioAlimentaElFiltroYElTextoVacioLoQuita()
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var vistaModelo = await Crear(repositorio, new VentasFalsas());
        vistaModelo.FechaEmision = new DateTime(2026, 11, 17);
        Assert.Equal("17/11/2026", vistaModelo.FechaEmisionTexto);
        await vistaModelo.ConsultarCommand.ExecuteAsync();
        Assert.Equal(new DateTime(2026, 11, 17), repositorio.UltimoFiltro!.FechaEmision);

        vistaModelo.FechaEmisionTexto = string.Empty;
        await vistaModelo.ConsultarCommand.ExecuteAsync();
        Assert.Null(repositorio.UltimoFiltro!.FechaEmision);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-001")]
    public async Task ElCalendarioPermiteVolverALaMismaFechaTrasUnaEntradaInvalida()
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var vistaModelo = await Crear(repositorio, new VentasFalsas());
        var fecha = new DateTime(2026, 11, 17);
        vistaModelo.FechaEmision = fecha;
        vistaModelo.FechaEmisionTexto = "31/02/2026";
        Assert.Null(vistaModelo.FechaEmision);

        vistaModelo.FechaEmision = fecha;
        await vistaModelo.ConsultarCommand.ExecuteAsync();
        Assert.Equal("17/11/2026", vistaModelo.FechaEmisionTexto);
        Assert.Equal(fecha, repositorio.UltimoFiltro!.FechaEmision);
    }


    /// <summary>DEC-129: el aviso no viene de una excepción, pero la usuaria lo resuelve eligiendo la venta.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-001")]
    public async Task SinVentaElegidaSeMuestraUnaAdvertencia()
    {
        var vistaModelo = await Crear(new ComprobanteRepositorioFalso(), new VentasFalsas());

        vistaModelo.CrearComprobanteCommand.Execute(null);

        Assert.Equal(
            (MensajesComprobantes.Titulo, "Seleccione una venta pendiente."), Assert.Single(_mensajes.Advertencias));
        Assert.Empty(_mensajes.Errores);
        Assert.False(vistaModelo.PrevisualizacionVisible);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-001")]
    public async Task PrevisualizacionNoSeAbreSiFaltaElNumeroDeComprobante()
    {
        var ventas = new VentasFalsas();
        ventas.Agregar(new VentaDto
        {
            IdVenta = 43,
            FechaHora = new DateTime(2026, 11, 25),
            MontoTotal = 10m
        });
        var vistaModelo = await Crear(new ComprobanteRepositorioFalso(), ventas);

        vistaModelo.VentaSeleccionada = Assert.Single(vistaModelo.VentasPendientes);
        vistaModelo.CrearComprobanteCommand.Execute(null);

        Assert.False(vistaModelo.PrevisualizacionVisible);
        Assert.Equal(MensajesComprobantes.NumeroObligatorio, Assert.Single(_mensajes.Advertencias).Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-006")]
    public async Task DescargarPdfEnvíaAlServicioLosDatosDeLaVentaPrevisualizada()
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var ventas = new VentasFalsas();
        ventas.Agregar(new VentaDto
        {
            IdVenta = 42,
            FechaHora = new DateTime(2026, 11, 25, 10, 30, 0),
            MontoTotal = 24.00m,
            Detalle = new[]
            {
                new DetalleVentaDto
                {
                    NombreProducto = "Producto de prueba",
                    NumeroLote = "L-2026-01",
                    Cantidad = 2,
                    PrecioUnitario = 12.00m
                }
            }
        });
        var pdf = new PdfServicioFalso();
        var vistaModelo = await Crear(repositorio, ventas, pdf);

        vistaModelo.VentaSeleccionada = Assert.Single(vistaModelo.VentasPendientes);
        vistaModelo.NumeroComprobanteRegistro = "B001-000042";
        vistaModelo.CrearComprobanteCommand.Execute(null);
        vistaModelo.DescargarPdfCommand.Execute(null);

        Assert.Equal(1, pdf.Llamadas);
        Assert.NotNull(pdf.UltimosDatosComprobante);
        Assert.Equal("B001-000042", pdf.UltimosDatosComprobante.NumeroComprobante);
        Assert.Equal("VEN-2026-042", pdf.UltimosDatosComprobante.CodigoVenta);
        Assert.Equal(24.00m, pdf.UltimosDatosComprobante.MontoTotal);
        var detalle = Assert.Single(pdf.UltimosDatosComprobante.Detalle);
        Assert.Equal(24.00m, detalle.Subtotal);
        Assert.Contains("Borrador PDF generado", Assert.Single(_mensajes.Exitos).Mensaje);
    }

    /// <summary>La pantalla ya abierta: con las ventas pendientes cargadas.</summary>
    private async Task<ComprobantesViewModel> Crear(
        ComprobanteRepositorioFalso repositorio,
        VentasFalsas ventas,
        PdfServicioFalso? pdf = null)
    {
        var sesion = new SesionSimulada();
        var vistaModelo = new ComprobantesViewModel(
            new ComprobanteServicio(repositorio, ventas, sesion),
            pdf ?? new PdfServicioFalso(),
            _mensajes,
            sesion);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        return vistaModelo;
    }
}
