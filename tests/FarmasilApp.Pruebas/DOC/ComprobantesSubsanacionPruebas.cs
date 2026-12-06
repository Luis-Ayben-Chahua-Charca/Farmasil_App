using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DOC;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.Pruebas.VistaModelo;
using FarmasilApp.VistaModelo.DOC;

namespace FarmasilApp.Pruebas.DOC;

public sealed class ComprobantesSubsanacionPruebas
{
    [Fact]
    [Trait("Especificacion", "ESP-0011")]
    [Trait("Tecnica", "T-002")]
    public void ActualizarConservaElResultadoYElErrorDeRecarga()
    {
        var repositorio = CrearRepositorio();
        repositorio.DespuesDeActualizar = () => repositorio.FallarAlConsultar = true;
        var vistaModelo = Crear(repositorio, CrearVentas());
        vistaModelo.ActualizarComprobanteCommand.Execute(null);
        vistaModelo.NumeroComprobanteRegistro = "B001-0099";

        vistaModelo.ConfirmarActualizacionCommand.Execute(null);

        Assert.Equal("B001-0099", Assert.Single(repositorio.Resultados).NumeroComprobante);
        Assert.False(vistaModelo.EditandoComprobante);
        Assert.Empty(vistaModelo.Comprobantes);
        Assert.Contains(MensajesComprobantes.ActualizacionCorrecta, vistaModelo.Mensaje);
        Assert.Contains(MensajesComprobantes.ErrorConsulta, vistaModelo.Mensaje);
        Assert.DoesNotContain("Falla simulada", vistaModelo.Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0012")]
    [Trait("Tecnica", "T-002")]
    public void AnularConservaElErrorDeConsultaAunqueLasVentasSeRecarguen()
    {
        var repositorio = CrearRepositorio();
        repositorio.DespuesDeAnular = () => repositorio.FallarAlConsultar = true;
        var vistaModelo = Crear(repositorio, CrearVentas());
        vistaModelo.AnularComprobanteCommand.Execute(null);

        vistaModelo.ConfirmarAnulacionCommand.Execute(null);

        Assert.Equal("Anulado", Assert.Single(repositorio.Resultados).EstadoDocumento);
        Assert.False(vistaModelo.AnulacionVisible);
        Assert.Empty(vistaModelo.Comprobantes);
        Assert.Equal(17, Assert.Single(vistaModelo.VentasPendientes).IdVenta);
        Assert.Contains(MensajesComprobantes.AnulacionCorrecta, vistaModelo.Mensaje);
        Assert.Contains(MensajesComprobantes.ErrorConsulta, vistaModelo.Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0012")]
    [Trait("Tecnica", "T-002")]
    public void AnularInformaElErrorAlRecargarVentasSinOcultarElResultado()
    {
        var repositorio = CrearRepositorio();
        var ventas = CrearVentas();
        repositorio.DespuesDeAnular = () => ventas.FallarAlConsultar = true;
        var vistaModelo = Crear(repositorio, ventas);
        vistaModelo.AnularComprobanteCommand.Execute(null);

        vistaModelo.ConfirmarAnulacionCommand.Execute(null);

        Assert.Equal("Anulado", Assert.Single(vistaModelo.Comprobantes).EstadoDocumento);
        Assert.Empty(vistaModelo.VentasPendientes);
        Assert.Contains(MensajesComprobantes.AnulacionCorrecta, vistaModelo.Mensaje);
        Assert.Contains(MensajesComprobantes.ErrorConsultaVentasPendientes, vistaModelo.Mensaje);
        Assert.DoesNotContain("Falla simulada", vistaModelo.Mensaje);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0011")]
    [Trait("Especificacion", "ESP-0012")]
    [Trait("Tecnica", "T-002")]
    [InlineData(false)]
    [InlineData(true)]
    public void GuardarRecargaLosComprobantesYMuestraElResultado(bool anular)
    {
        var vistaModelo = Crear(CrearRepositorio(), CrearVentas());
        if (anular)
        {
            vistaModelo.AnularComprobanteCommand.Execute(null);
            vistaModelo.ConfirmarAnulacionCommand.Execute(null);
        }
        else
        {
            vistaModelo.ActualizarComprobanteCommand.Execute(null);
            vistaModelo.NumeroComprobanteRegistro = "B001-0099";
            vistaModelo.ConfirmarActualizacionCommand.Execute(null);
        }

        var comprobante = Assert.Single(vistaModelo.Comprobantes);
        Assert.Equal(anular ? "Anulado" : "Emitido", comprobante.EstadoDocumento);
        Assert.Equal(anular ? "B001-0005" : "B001-0099", comprobante.NumeroComprobante);
        Assert.Equal(anular ? MensajesComprobantes.AnulacionCorrecta : MensajesComprobantes.ActualizacionCorrecta,
            vistaModelo.Mensaje);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0011")]
    [Trait("Especificacion", "ESP-0012")]
    [Trait("Tecnica", "T-012")]
    [InlineData(Rol.Administrador, true)]
    [InlineData(Rol.Tecnico, false)]
    public void LasAccionesAdministrativasRespetanElRolYExplicanLaRestriccion(Rol rol, bool permitido)
    {
        var vistaModelo = Crear(CrearRepositorio(), CrearVentas(), rol);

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
    public void ElBloqueIndicaQueSeEstaActualizando()
    {
        var vistaModelo = Crear(CrearRepositorio(), CrearVentas());
        var notificadas = new List<string?>();
        vistaModelo.PropertyChanged += (_, e) => notificadas.Add(e.PropertyName);

        Assert.Equal("Registrar comprobante", vistaModelo.TituloBloqueRegistro);

        vistaModelo.ActualizarComprobanteCommand.Execute(null);

        Assert.True(vistaModelo.EditandoComprobante);
        Assert.Equal("Actualizar comprobante", vistaModelo.TituloBloqueRegistro);
        Assert.Contains(nameof(vistaModelo.TituloBloqueRegistro), notificadas);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-006")]
    public void LaPrevisualizacionYPdfCalculanElSubtotalDentroDeDoc()
    {
        var sesion = new SesionSimulada();
        var pdf = new PdfServicioFalso();
        var vistaModelo = new ComprobantesViewModel(
            new ComprobanteServicio(new ComprobanteRepositorioFalso(), CrearVentas(), sesion), pdf, sesion);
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

    private static ComprobantesViewModel Crear(
        ComprobanteRepositorioFalso repositorio, VentasFalsas ventas, Rol rol = Rol.Administrador)
    {
        var sesion = new SesionSimulada(rol);
        var vistaModelo = new ComprobantesViewModel(new ComprobanteServicio(repositorio, ventas, sesion),
            new PdfServicioFalso(), sesion);
        vistaModelo.ConsultarCommand.Execute(null);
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
