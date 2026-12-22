using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DOC;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.Pruebas.VistaModelo;
using FarmasilApp.VistaModelo.DOC;

namespace FarmasilApp.Pruebas.DOC;

public sealed class ComprobantesSubsanacionPruebas
{
    private readonly MensajeServicioFalso _mensajes = new();

    [Fact]
    [Trait("Especificacion", "ESP-0011")]
    [Trait("Tecnica", "T-002")]
    public async Task ActualizarConservaElResultadoYElErrorDeRecarga()
    {
        var repositorio = CrearRepositorio();
        repositorio.DespuesDeActualizar = () => repositorio.FallarAlConsultar = true;
        var vistaModelo = await Crear(repositorio, CrearVentas());
        await vistaModelo.ActualizarComprobanteCommand.ExecuteAsync();
        vistaModelo.NumeroComprobanteRegistro = "B001-0099";

        await vistaModelo.ConfirmarActualizacionCommand.ExecuteAsync();

        Assert.Equal("B001-0099", Assert.Single(repositorio.Resultados).NumeroComprobante);
        Assert.False(vistaModelo.EditandoComprobante);
        Assert.Empty(vistaModelo.Comprobantes);
        Assert.Equal(MensajesComprobantes.ActualizacionCorrecta, Assert.Single(_mensajes.Exitos).Mensaje);
        Assert.Equal(MensajesComprobantes.ErrorConsulta, Assert.Single(_mensajes.Errores).Mensaje);
    }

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

    [Theory]
    [Trait("Especificacion", "ESP-0011")]
    [Trait("Especificacion", "ESP-0012")]
    [Trait("Tecnica", "T-002")]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GuardarRecargaLosComprobantesYMuestraElResultado(bool anular)
    {
        var vistaModelo = await Crear(CrearRepositorio(), CrearVentas());
        if (anular)
        {
            await vistaModelo.AnularComprobanteCommand.ExecuteAsync();
            await vistaModelo.ConfirmarAnulacionCommand.ExecuteAsync();
        }
        else
        {
            await vistaModelo.ActualizarComprobanteCommand.ExecuteAsync();
            vistaModelo.NumeroComprobanteRegistro = "B001-0099";
            await vistaModelo.ConfirmarActualizacionCommand.ExecuteAsync();
        }

        var comprobante = Assert.Single(vistaModelo.Comprobantes);
        Assert.Equal(anular ? "Anulado" : "Emitido", comprobante.EstadoDocumento);
        Assert.Equal(anular ? "B001-0005" : "B001-0099", comprobante.NumeroComprobante);
        Assert.Equal(anular ? MensajesComprobantes.AnulacionCorrecta : MensajesComprobantes.ActualizacionCorrecta,
            Assert.Single(_mensajes.Exitos).Mensaje);
        Assert.Empty(_mensajes.Advertencias);
        Assert.Empty(_mensajes.Errores);
        Assert.Equal("Se encontraron 1 comprobante(s).", vistaModelo.Mensaje);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0011")]
    [Trait("Especificacion", "ESP-0012")]
    [Trait("Tecnica", "T-012")]
    [InlineData(Rol.Administrador, true)]
    [InlineData(Rol.Tecnico, false)]
    public async Task LasAccionesAdministrativasRespetanElRolYExplicanLaRestriccion(Rol rol, bool permitido)
    {
        var vistaModelo = await Crear(CrearRepositorio(), CrearVentas(), rol);

        Assert.Equal(permitido, vistaModelo.ActualizarComprobanteCommand.CanExecute(null));
        Assert.Equal(permitido, vistaModelo.AnularComprobanteCommand.CanExecute(null));
        // HAL-048: el motivo es el de DEC-075, el mismo de los demás módulos.
        Assert.Equal(permitido ? null : "Solo disponible para el Administrador.",
            vistaModelo.MotivoAccionesAdministrador);
    }

    /// <summary>HAL-047: mientras se actualiza un comprobante, el bloque indica que se está actualizando.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0011")]
    [Trait("Tecnica", "T-002")]
    public async Task ElBloqueIndicaQueSeEstaActualizando()
    {
        var vistaModelo = await Crear(CrearRepositorio(), CrearVentas());
        var notificadas = new List<string?>();
        vistaModelo.PropertyChanged += (_, e) => notificadas.Add(e.PropertyName);

        Assert.Equal("Registrar comprobante", vistaModelo.TituloBloqueRegistro);

        await vistaModelo.ActualizarComprobanteCommand.ExecuteAsync();

        Assert.True(vistaModelo.EditandoComprobante);
        Assert.Equal("Actualizar comprobante", vistaModelo.TituloBloqueRegistro);
        Assert.Contains(nameof(vistaModelo.TituloBloqueRegistro), notificadas);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-006")]
    public async Task LaPrevisualizacionYPdfCalculanElSubtotalDentroDeDoc()
    {
        var sesion = new SesionSimulada();
        var pdf = new PdfServicioFalso();
        var vistaModelo = new ComprobantesViewModel(
            new ComprobanteServicio(new ComprobanteRepositorioFalso(), CrearVentas(), sesion), pdf, _mensajes, sesion);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        vistaModelo.VentaSeleccionada = Assert.Single(vistaModelo.VentasPendientes);
        vistaModelo.NumeroComprobanteRegistro = "B001-0017";
        vistaModelo.FechaEmisionRegistroTexto = "28/11/2026";
        vistaModelo.CrearComprobanteCommand.Execute(null);

        var linea = Assert.Single(vistaModelo.DetalleVentaPrevisualizada);
        Assert.Equal("Producto de prueba", linea.NombreProducto);
        Assert.Equal("L-2026-01", linea.NumeroLote);
        Assert.Equal(24m, linea.Subtotal);
        vistaModelo.DescargarPdfCommand.Execute(null);
        Assert.NotNull(pdf.UltimosDatosComprobante);
        Assert.Equal(linea.Subtotal, Assert.Single(pdf.UltimosDatosComprobante.Detalle).Subtotal);
    }

    private async Task<ComprobantesViewModel> Crear(
        ComprobanteRepositorioFalso repositorio, VentasFalsas ventas, Rol rol = Rol.Administrador)
    {
        var sesion = new SesionSimulada(rol);
        var vistaModelo = new ComprobantesViewModel(new ComprobanteServicio(repositorio, ventas, sesion),
            new PdfServicioFalso(), _mensajes, sesion);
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
                IdComprobante = 5, IdVenta = 17, NumeroComprobante = "B001-0005", TipoComprobante = "Boleta",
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
                    NombreProducto = "Producto de prueba", NumeroLote = "L-2026-01", Cantidad = 2, PrecioUnitario = 12m
                }
            }
        });
        return ventas;
    }
}
