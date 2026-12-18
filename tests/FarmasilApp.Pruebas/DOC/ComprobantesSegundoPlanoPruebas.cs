using FarmasilApp.Modelo.DOC;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.Pruebas.VistaModelo;
using FarmasilApp.VistaModelo.Comun;
using FarmasilApp.VistaModelo.DOC;

namespace FarmasilApp.Pruebas.DOC;

/// <summary>
/// OBS-013: las lecturas y escrituras de DOC no se hacen en el hilo de la interfaz y, mientras duran, los botones que
/// usan la base quedan deshabilitados.
/// </summary>
public sealed class ComprobantesSegundoPlanoPruebas
{
    public static TheoryData<string> Operaciones => new()
    {
        "Inicializar", "CargarVentasPendientes", "Consultar", "ConfirmarEmision",
        "IniciarActualizacion", "ConfirmarActualizacion", "SolicitarAnulacion", "ConfirmarAnulacion"
    };

    [Theory]
    [MemberData(nameof(Operaciones))]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Especificacion", "ESP-0011")]
    [Trait("Especificacion", "ESP-0012")]
    [Trait("Tecnica", "T-004")]
    public async Task MientrasLaBaseRespondeLaPantallaSigueLibreYLosBotonesDeshabilitados(string operacion)
    {
        var repositorio = CrearRepositorio();
        var vistaModelo = CrearVistaModelo(repositorio);
        var comando = await Preparar(vistaModelo, operacion);
        using var baseResponde = new ManualResetEventSlim();
        repositorio.AlAcceder = () => Assert.True(baseResponde.Wait(TimeSpan.FromSeconds(30)));

        // Si la operación usara este hilo, se quedaría esperando aquí y no llegaría a las comprobaciones.
        var enCurso = comando.ExecuteAsync();

        Assert.False(enCurso.IsCompleted);
        Assert.True(vistaModelo.Consultando || vistaModelo.Registrando);
        Assert.All(ComandosConBase(vistaModelo), c => Assert.False(c.CanExecute(null)));

        baseResponde.Set();
        await enCurso;

        Assert.False(vistaModelo.Consultando);
        Assert.False(vistaModelo.Registrando);
        // Durante la edición y con el modal abierto la consulta sigue disponible.
        Assert.True(vistaModelo.ConsultarCommand.CanExecute(null));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-004")]
    public async Task ElAvisoDeLaListaDistingueCargandoDeSinVentas()
    {
        var vistaModelo = CrearVistaModelo(CrearRepositorio(1, 2));

        Assert.Equal(MensajesComprobantes.CargandoVentasPendientes, vistaModelo.AvisoVentasPendientes);
        await vistaModelo.InicializarCommand.ExecuteAsync();

        Assert.Empty(vistaModelo.VentasPendientes);
        Assert.Equal(MensajesComprobantes.SinVentasPendientes, vistaModelo.AvisoVentasPendientes);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-004")]
    public async Task ElAvisoDeLaListaDistingueUnErrorDeSinVentas()
    {
        var repositorio = CrearRepositorio();
        repositorio.AlAcceder = () => throw new InvalidOperationException("Falla simulada.");
        var vistaModelo = CrearVistaModelo(repositorio);

        await vistaModelo.InicializarCommand.ExecuteAsync();

        Assert.Equal(MensajesComprobantes.VentasPendientesNoCargadas, vistaModelo.AvisoVentasPendientes);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0012")]
    [Trait("Tecnica", "T-004")]
    public async Task ElModalDeAnulacionConservaElComprobanteValidadoAunqueCambieLaSeleccion()
    {
        var repositorio = CrearRepositorio();
        var vistaModelo = CrearVistaModelo(repositorio);
        var anular = await Preparar(vistaModelo, "SolicitarAnulacion");
        var validado = vistaModelo.ComprobanteSeleccionado;
        using var baseResponde = new ManualResetEventSlim();
        repositorio.AlAcceder = () => Assert.True(baseResponde.Wait(TimeSpan.FromSeconds(30)));

        var enCurso = anular.ExecuteAsync();
        vistaModelo.ComprobanteSeleccionado = null;
        baseResponde.Set();
        await enCurso;

        Assert.True(vistaModelo.AnulacionVisible);
        Assert.Same(validado, vistaModelo.ComprobanteSeleccionado);
    }

    /// <summary>Deja la pantalla en el punto en que la operación puede ejecutarse y devuelve su comando.</summary>
    private static async Task<AsyncRelayCommand> Preparar(ComprobantesViewModel vistaModelo, string operacion)
    {
        if (operacion == "Inicializar")
        {
            return vistaModelo.InicializarCommand;
        }

        await vistaModelo.InicializarCommand.ExecuteAsync();
        await vistaModelo.ConsultarCommand.ExecuteAsync();
        vistaModelo.ComprobanteSeleccionado = Assert.Single(vistaModelo.Comprobantes);

        switch (operacion)
        {
            case "CargarVentasPendientes":
                return vistaModelo.CargarVentasPendientesCommand;
            case "Consultar":
                return vistaModelo.ConsultarCommand;
            case "ConfirmarEmision":
                vistaModelo.VentaSeleccionada = Assert.Single(vistaModelo.VentasPendientes);
                vistaModelo.NumeroComprobanteRegistro = "B001-0002";
                vistaModelo.FechaEmisionRegistroTexto = "24/11/2026";
                vistaModelo.CrearComprobanteCommand.Execute(null);
                return vistaModelo.ConfirmarEmisionCommand;
            case "IniciarActualizacion":
                return vistaModelo.ActualizarComprobanteCommand;
            case "ConfirmarActualizacion":
                await vistaModelo.ActualizarComprobanteCommand.ExecuteAsync();
                return vistaModelo.ConfirmarActualizacionCommand;
            case "SolicitarAnulacion":
                return vistaModelo.AnularComprobanteCommand;
            case "ConfirmarAnulacion":
                await vistaModelo.AnularComprobanteCommand.ExecuteAsync();
                return vistaModelo.ConfirmarAnulacionCommand;
            default:
                throw new ArgumentOutOfRangeException(nameof(operacion), operacion, null);
        }
    }

    private static System.Windows.Input.ICommand[] ComandosConBase(ComprobantesViewModel vistaModelo) =>
    [
        vistaModelo.ConsultarCommand, vistaModelo.CargarVentasPendientesCommand, vistaModelo.CrearComprobanteCommand,
        vistaModelo.CancelarEmisionCommand, vistaModelo.ConfirmarEmisionCommand, vistaModelo.DescargarPdfCommand,
        vistaModelo.ActualizarComprobanteCommand, vistaModelo.ConfirmarActualizacionCommand,
        vistaModelo.AnularComprobanteCommand, vistaModelo.ConfirmarAnulacionCommand, vistaModelo.CancelarAnulacionCommand
    ];

    private static ComprobantesViewModel CrearVistaModelo(ComprobanteRepositorioFalso repositorio)
    {
        var ventas = new VentasFalsas();
        ventas.Agregar(new VentaDto { IdVenta = 1, FechaHora = new DateTime(2026, 11, 20), MontoTotal = 5m });
        ventas.Agregar(new VentaDto { IdVenta = 2, FechaHora = new DateTime(2026, 11, 21), MontoTotal = 4m });
        var sesion = new SesionSimulada();
        return new ComprobantesViewModel(
            new ComprobanteServicio(repositorio, ventas, sesion), new PdfServicioFalso(), new MensajeServicioFalso(), sesion);
    }

    private static ComprobanteRepositorioFalso CrearRepositorio(params int[] emitidas) => new()
    {
        IdsVentasConComprobanteEmitido = emitidas.Length == 0 ? new[] { 1 } : emitidas,
        Resultados = new[]
        {
            new ComprobanteTributario
            {
                IdComprobante = 5, IdVenta = 1, NumeroComprobante = "B001-0001", TipoComprobante = "Boleta",
                FechaEmision = new DateTime(2026, 11, 25), EstadoDocumento = "Emitido"
            }
        }
    };
}
