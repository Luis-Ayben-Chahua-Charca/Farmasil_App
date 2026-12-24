using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DOC;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.Pruebas.REP;
using FarmasilApp.Pruebas.VistaModelo;
using FarmasilApp.VistaModelo.DOC;

namespace FarmasilApp.Pruebas.DOC;

public sealed class ComprobantesSubsanacionPruebas
{
    private readonly MensajeServicioFalso _mensajes = new();

    [Fact]
    [Trait("Especificacion", "ESP-0012")]
    [Trait("Tecnica", "T-002")]
    public async Task AnularConservaElErrorDeConsultaAunqueLasVentasSeRecarguen()
    {
        var repositorio = CrearRepositorio();
        repositorio.DespuesDeAnular = () => repositorio.FallarAlConsultar = true;
        var vistaModelo = await Crear(repositorio, CrearVentas());
        await vistaModelo.AnularComprobanteCommand.ExecuteAsync();

        await vistaModelo.ConfirmarAnulacionCommand.ExecuteAsync();

        Assert.Equal("Anulado", Assert.Single(repositorio.Resultados).EstadoDocumento);
        Assert.False(vistaModelo.AnulacionVisible);
        Assert.Empty(vistaModelo.Comprobantes);
        Assert.Equal(17, Assert.Single(vistaModelo.VentasPendientes).IdVenta);
        Assert.Equal(MensajesComprobantes.AnulacionCorrecta, Assert.Single(_mensajes.Exitos).Mensaje);
        Assert.Equal(MensajesComprobantes.ErrorConsulta, Assert.Single(_mensajes.Errores).Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0012")]
    [Trait("Tecnica", "T-002")]
    public async Task AnularInformaElErrorAlRecargarVentasSinOcultarElResultado()
    {
        var repositorio = CrearRepositorio();
        var ventas = CrearVentas();
        repositorio.DespuesDeAnular = () => ventas.FallarAlConsultarPendientes = true;
        var vistaModelo = await Crear(repositorio, ventas);
        await vistaModelo.AnularComprobanteCommand.ExecuteAsync();

        await vistaModelo.ConfirmarAnulacionCommand.ExecuteAsync();

        Assert.Equal("Anulado", Assert.Single(vistaModelo.Comprobantes).EstadoDocumento);
        Assert.Empty(vistaModelo.VentasPendientes);
        Assert.Equal(MensajesComprobantes.AnulacionCorrecta, Assert.Single(_mensajes.Exitos).Mensaje);
        Assert.Equal(MensajesComprobantes.ErrorConsultaVentasPendientes, Assert.Single(_mensajes.Errores).Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-002")]
    public async Task GenerarConservaElResultadoYElErrorDeRecarga()
    {
        var repositorio = CrearRepositorio();
        var vistaModelo = await Crear(repositorio, CrearVentas());
        await vistaModelo.AnularComprobanteCommand.ExecuteAsync();
        await vistaModelo.ConfirmarAnulacionCommand.ExecuteAsync();
        _mensajes.Exitos.Clear();
        repositorio.DespuesDeRegistrar = () => repositorio.FallarAlConsultar = true;
        vistaModelo.VentaSeleccionada = Assert.Single(vistaModelo.VentasPendientes);
        vistaModelo.CrearComprobanteCommand.Execute(null);

        await vistaModelo.ConfirmarEmisionCommand.ExecuteAsync();

        Assert.Equal("NV-000006", repositorio.Resultados[1].NumeroComprobante);
        Assert.False(vistaModelo.PrevisualizacionVisible);
        Assert.Empty(vistaModelo.Comprobantes);
        Assert.Null(vistaModelo.ComprobanteSeleccionado);
        Assert.Equal(MensajesComprobantes.RegistroCorrecto, Assert.Single(_mensajes.Exitos).Mensaje);
        Assert.Equal(MensajesComprobantes.ErrorConsulta, Assert.Single(_mensajes.Errores).Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0012")]
    [Trait("Tecnica", "T-002")]
    public async Task AnularRecargaLasNotasYMuestraElResultado()
    {
        var vistaModelo = await Crear(CrearRepositorio(), CrearVentas());

        await vistaModelo.AnularComprobanteCommand.ExecuteAsync();
        await vistaModelo.ConfirmarAnulacionCommand.ExecuteAsync();

        var nota = Assert.Single(vistaModelo.Comprobantes);
        Assert.Equal(("NV-000005", "Anulado"), (nota.NumeroComprobante, nota.EstadoDocumento));
        Assert.Equal(MensajesComprobantes.AnulacionCorrecta, Assert.Single(_mensajes.Exitos).Mensaje);
        Assert.Empty(_mensajes.Advertencias);
        Assert.Empty(_mensajes.Errores);
        Assert.Equal("Se encontraron 1 nota(s) de venta.", vistaModelo.Mensaje);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0012")]
    [Trait("Tecnica", "T-012")]
    [InlineData(Rol.Administrador, true)]
    [InlineData(Rol.Tecnico, false)]
    public async Task LasAccionesAdministrativasRespetanElRolYExplicanLaRestriccion(Rol rol, bool permitido)
    {
        var vistaModelo = await Crear(CrearRepositorio(), CrearVentas(), rol);

        // DEC-139: descargar es de los dos roles.
        Assert.True(vistaModelo.DescargarPdfCommand.CanExecute(null));
        Assert.True(vistaModelo.AbrirCarpetaCommand.CanExecute(null));
        Assert.Equal(permitido, vistaModelo.AnularComprobanteCommand.CanExecute(null));
        // HAL-048: el motivo es el de DEC-075, el mismo de los demás módulos.
        Assert.Equal(permitido ? null : "Solo disponible para el Administrador.",
            vistaModelo.MotivoAccionesAdministrador);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-006")]
    public async Task LaVistaPreviaCalculaElSubtotalDentroDeDoc()
    {
        var sesion = new SesionSimulada();
        var vistaModelo = new ComprobantesViewModel(
            new ComprobanteServicio(new ComprobanteRepositorioFalso(), CrearVentas(), sesion, TimeProvider.System),
            new PdfServicioFalso(), _mensajes, new AperturaArchivosFalsa(), sesion);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        vistaModelo.VentaSeleccionada = Assert.Single(vistaModelo.VentasPendientes);
        vistaModelo.CrearComprobanteCommand.Execute(null);

        var linea = Assert.Single(vistaModelo.DetalleVentaPrevisualizada);
        Assert.Equal(("Producto de prueba", "L-2026-01", 24m), (linea.NombreProducto, linea.NumeroLote, linea.Subtotal));
        // La nota todavía no existe: no hay nada que descargar (DEC-139).
        Assert.False(vistaModelo.DescargarPdfCommand.CanExecute(null));
    }

    private async Task<ComprobantesViewModel> Crear(
        ComprobanteRepositorioFalso repositorio, VentasFalsas ventas, Rol rol = Rol.Administrador)
    {
        var sesion = new SesionSimulada(rol);
        var vistaModelo = new ComprobantesViewModel(new ComprobanteServicio(repositorio, ventas, sesion, TimeProvider.System),
            new PdfServicioFalso(), _mensajes, new AperturaArchivosFalsa(), sesion);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        await vistaModelo.ConsultarCommand.ExecuteAsync();
        vistaModelo.ComprobanteSeleccionado = Assert.Single(vistaModelo.Comprobantes);
        return vistaModelo;
    }

    private static ComprobanteRepositorioFalso CrearRepositorio() => new()
    {
        IdsVentasConComprobanteEmitido = new[] { 17 },
        Resultados = new[]
        {
            new ComprobanteTributario
            {
                IdComprobante = 5, IdVenta = 17, NumeroComprobante = "NV-000005",
                FechaEmision = new DateTime(2026, 11, 25), EstadoDocumento = "Emitido"
            }
        }
    };

    private static VentasFalsas CrearVentas()
    {
        var ventas = new VentasFalsas();
        ventas.Agregar(new VentaDto
        {
            IdVenta = 17, FechaHora = new DateTime(2026, 11, 25), MontoTotal = 24m,
            Detalle = new[]
            {
                new DetalleVentaDto
                {
                    NombreProducto = "Producto de prueba", NumeroLote = "L-2026-01", Cantidad = 2, Unidades = 2, PrecioUnitario = 12m
                }
            }
        });
        return ventas;
    }
}
