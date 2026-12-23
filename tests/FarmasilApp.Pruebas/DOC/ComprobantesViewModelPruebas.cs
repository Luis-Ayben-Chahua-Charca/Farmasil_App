using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DOC;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.Pruebas.DOC;
using FarmasilApp.Pruebas.REP;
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
                    NumeroComprobante = "NV-000001",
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
        Assert.Equal("Se encontraron 1 nota(s) de venta.", vistaModelo.Mensaje);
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
        vistaModelo.NumeroComprobante = new string('1', 21);

        await vistaModelo.ConsultarCommand.ExecuteAsync();

        Assert.Empty(vistaModelo.Comprobantes);
        Assert.Equal((MensajesComprobantes.Titulo, MensajesComprobantes.NumeroDemasiadoLargo), Assert.Single(_mensajes.Advertencias));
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
            Resultados = new[] { new ComprobanteTributario { IdVenta = 1, FechaEmision = new DateTime(2026, 11, 17) } }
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
            (MensajesComprobantes.Titulo, MensajesComprobantes.SeleccioneVenta), Assert.Single(_mensajes.Advertencias));
        Assert.Empty(_mensajes.Errores);
        Assert.False(vistaModelo.PrevisualizacionVisible);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Decision", "DEC-139")]
    [Trait("Tecnica", "T-006")]
    public async Task DescargarGuardaLaNotaElegidaLasVecesQueSeQuiera()
    {
        var pdf = new PdfServicioFalso();
        var vistaModelo = await CrearConNota("Emitido", pdf);
        Assert.Null(vistaModelo.MotivoDescarga);

        await vistaModelo.DescargarPdfCommand.ExecuteAsync();
        await vistaModelo.DescargarPdfCommand.ExecuteAsync();

        Assert.Equal(2, pdf.Llamadas);
        Assert.Equal(
            ("NV-000012", "VEN-2026-042", 24.00m),
            (pdf.UltimosDatosComprobante!.NumeroComprobante, pdf.UltimosDatosComprobante.CodigoVenta, pdf.UltimosDatosComprobante.MontoTotal));
        Assert.Equal(2, _mensajes.Exitos.Count);
        Assert.Equal("Se guardó «Nota de venta NV-000012.pdf» en Documentos/FarmasilApp/PDF.", _mensajes.Exitos[0].Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Decision", "DEC-139")]
    [Trait("Tecnica", "T-004")]
    public async Task UnaNotaAnuladaNoSeDescargaYSeDiceElMotivo()
    {
        var vistaModelo = await CrearConNota("Anulado", new PdfServicioFalso());

        Assert.False(vistaModelo.DescargarPdfCommand.CanExecute(null));
        Assert.Equal(MensajesComprobantes.AnuladaNoSeDescarga, vistaModelo.MotivoDescarga);

        vistaModelo.ComprobanteSeleccionado = null;
        Assert.False(vistaModelo.DescargarPdfCommand.CanExecute(null));
        Assert.Equal(MensajesComprobantes.SeleccioneNota, vistaModelo.MotivoDescarga);
    }

    /// <summary>La tabla puede estar desactualizada: otro puesto anuló la nota.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Decision", "DEC-139")]
    [Trait("Tecnica", "T-012")]
    public async Task SiLaNotaSeAnuloEnOtroPuestoNoSeGuardaElPdf()
    {
        var pdf = new PdfServicioFalso();
        var repositorio = RepositorioConNota("Emitido");
        var vistaModelo = await CrearConNota(repositorio, pdf);
        repositorio.Anular(12);

        await vistaModelo.DescargarPdfCommand.ExecuteAsync();

        Assert.Equal(0, pdf.Llamadas);
        Assert.Equal(MensajesComprobantes.AnuladaNoSeDescarga, Assert.Single(_mensajes.Advertencias).Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-002")]
    public async Task SiElArchivoNoSePuedeEscribirSeAvisa()
    {
        var pdf = new PdfServicioFalso { Excepcion = new IOException("El archivo está en uso.") };
        var vistaModelo = await CrearConNota("Emitido", pdf);

        await vistaModelo.DescargarPdfCommand.ExecuteAsync();

        Assert.Empty(_mensajes.Exitos);
        Assert.Equal(MensajesComprobantes.ErrorPdf, Assert.Single(_mensajes.Errores).Mensaje);
        Assert.True(vistaModelo.DescargarPdfCommand.CanExecute(null));
    }

    [Theory]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Decision", "DEC-139")]
    [Trait("Tecnica", "T-002")]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AbrirCarpetaAbreLaDeLosPdfOAvisa(bool seAbre)
    {
        var apertura = new AperturaArchivosFalsa { HayPrograma = seAbre };
        var pdf = new PdfServicioFalso();
        var vistaModelo = await Crear(new ComprobanteRepositorioFalso(), new VentasFalsas(), pdf, apertura);

        vistaModelo.AbrirCarpetaCommand.Execute(null);

        Assert.Equal(pdf.Carpeta, Assert.Single(apertura.Abiertos));
        Assert.Equal(seAbre ? 0 : 1, _mensajes.Advertencias.Count);
    }

    private Task<ComprobantesViewModel> CrearConNota(string estado, PdfServicioFalso pdf) =>
        CrearConNota(RepositorioConNota(estado), pdf);

    /// <summary>La pantalla con la nota NV-000012, de la venta 42, elegida en la tabla.</summary>
    private async Task<ComprobantesViewModel> CrearConNota(ComprobanteRepositorioFalso repositorio, PdfServicioFalso pdf)
    {
        var ventas = new VentasFalsas();
        ventas.Agregar(new VentaDto { IdVenta = 42, FechaHora = new DateTime(2026, 11, 25, 10, 30, 0), MontoTotal = 24.00m });
        var vistaModelo = await Crear(repositorio, ventas, pdf);
        await vistaModelo.ConsultarCommand.ExecuteAsync();
        vistaModelo.ComprobanteSeleccionado = Assert.Single(vistaModelo.Comprobantes);
        return vistaModelo;
    }

    private static ComprobanteRepositorioFalso RepositorioConNota(string estado) => new()
    {
        Resultados = new[]
        {
            new ComprobanteTributario
            {
                IdComprobante = 12, IdVenta = 42, NumeroComprobante = "NV-000012",
                FechaEmision = new DateTime(2026, 11, 25), EstadoDocumento = estado
            }
        }
    };

    /// <summary>La pantalla ya abierta: con las ventas pendientes cargadas.</summary>
    private async Task<ComprobantesViewModel> Crear(
        ComprobanteRepositorioFalso repositorio,
        VentasFalsas ventas,
        PdfServicioFalso? pdf = null,
        AperturaArchivosFalsa? apertura = null)
    {
        var sesion = new SesionSimulada();
        var vistaModelo = new ComprobantesViewModel(
            new ComprobanteServicio(repositorio, ventas, sesion, TimeProvider.System),
            pdf ?? new PdfServicioFalso(),
            _mensajes,
            apertura ?? new AperturaArchivosFalsa(),
            sesion);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        return vistaModelo;
    }
}
