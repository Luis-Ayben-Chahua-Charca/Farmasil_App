using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.PAG;
using FarmasilApp.Modelo.RES;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.Pruebas.VEN;
using FarmasilApp.VistaModelo.VEN;

namespace FarmasilApp.Pruebas.VistaModelo;

/// <summary>
/// Actualizar (ESP-0003) y eliminar (ESP-0004) una venta desde la pantalla de venta (DEC-118), con el servicio real sobre
/// los dobles de VEN y los datos de database/002_datos_prueba.sql.
/// </summary>
[Trait("Tecnica", "T-002")]
public class CambiosDeVentaViewModelPruebas
{
    private static readonly DateOnly Hoy = new(2026, 11, 14);
    private static readonly DateTime FechaVenta = Hoy.ToDateTime(new TimeOnly(9, 0));

    private readonly RepositorioVentasFalso _repositorio = new();
    private readonly LotesVentaFalso _lotes = new(new RelojFijo(Hoy));
    private readonly MensajeServicioFalso _mensajes = new();

    public CambiosDeVentaViewModelPruebas()
    {
        _repositorio.Guardar(7, FechaVenta, (1, 2, 2.00m), (3, 1, 3.80m));
    }

    /// <summary>Abre la pantalla, consulta las ventas y elige la venta 7.</summary>
    private async Task<VentaViewModel> CrearAsync(Rol rol = Rol.Administrador)
    {
        var sesion = new SesionSimulada(rol);
        var servicio = new VentaServicio(
            _repositorio, _lotes, new RestriccionesSimulado(), new PagosSimulado(), new UsuariosSimulado(), sesion, new RelojFijo(Hoy));
        var vm = new VentaViewModel(servicio, _mensajes, sesion);
        await vm.InicializarCommand.ExecuteAsync();
        vm.PestanaSeleccionada = 1;
        await vm.LeerVentasCommand.ExecuteAsync();
        vm.VentaRegistradaSeleccionada = vm.VentasRegistradas.Single(v => v.Venta.IdVenta == 7);
        return vm;
    }

    private async Task<VentaViewModel> EditandoAsync()
    {
        var vm = await CrearAsync();
        await vm.ActualizarVentaCommand.ExecuteAsync();
        Assert.True(vm.EditandoVenta);
        return vm;
    }

    private static void EnAlta(VentaViewModel vm)
    {
        Assert.False(vm.EditandoVenta);
        Assert.Empty(vm.VentaEnEdicion);
        Assert.Empty(vm.Lineas);
        Assert.True(vm.CrearVentaCommand.CanExecute(null));
        Assert.False(vm.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.False(vm.LimpiarVentaCommand.CanExecute(null));
        Assert.Equal(Hoy, DateOnly.FromDateTime(vm.FechaVenta));
        Assert.NotEqual(FechaVenta, vm.FechaVenta);
        Assert.Equal(new[] { 1, 3 }, vm.Medicamentos.Select(m => m.IdProducto));
        Assert.Equal(1, vm.MetodoPagoSeleccionado?.IdMetodoPago);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public async Task ActualizarCargaLaVentaEnLaPrimeraPestana()
    {
        _repositorio.Guardadas[0] = _repositorio.Guardadas[0] with { IdMetodoPago = 2 };

        var vm = await EditandoAsync();

        Assert.Equal(0, vm.PestanaSeleccionada);
        Assert.Equal("Actualizando la venta VEN-2026-007", vm.VentaEnEdicion);
        Assert.Equal(new[] { (1, 2), (3, 1) }, vm.Lineas.Select(l => (l.IdLote, l.Cantidad)));
        Assert.Equal(7.80m, vm.MontoTotal);
        Assert.Equal("Yape", vm.MetodoPagoSeleccionado?.Nombre);
        Assert.Equal(FechaVenta, vm.FechaVenta);
        Assert.Equal(new[] { 1, 2, 3 }, vm.Medicamentos.Select(m => m.IdProducto));
        Assert.False(vm.CrearVentaCommand.CanExecute(null));
        Assert.True(vm.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.True(vm.LimpiarVentaCommand.CanExecute(null));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public async Task MientrasSeEditaNoSePuedeEmpezarConOtraVenta()
    {
        var vm = await EditandoAsync();

        Assert.NotNull(vm.VentaRegistradaSeleccionada);
        Assert.False(vm.ActualizarVentaCommand.CanExecute(null));
        Assert.False(vm.EliminarVentaCommand.CanExecute(null));
        Assert.Equal(MensajesVentas.EdicionEnCurso, vm.MotivoCambiarVenta);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public async Task ConUnaVentaEnCursoNoSeEmpiezaYSeConserva()
    {
        var vm = await CrearAsync();
        vm.SeleccionarProductoCommand.Execute(vm.Medicamentos[0]);
        await vm.AgregarProductoCommand.ExecuteAsync();

        await vm.ActualizarVentaCommand.ExecuteAsync();

        Assert.False(vm.EditandoVenta);
        Assert.Equal(1, Assert.Single(vm.Lineas).Cantidad);
        Assert.Equal(MensajesVentas.VentaEnCursoConLineas, Assert.Single(_mensajes.Advertencias).Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public async Task ConUnComprobanteEmitidoSeAvisaYNoSeEdita()
    {
        _repositorio.ComprobantesPorVenta[7] = ComprobantesDeVenta.Emitido;
        var vm = await CrearAsync();

        await vm.ActualizarVentaCommand.ExecuteAsync();

        EnAlta(vm);
        Assert.Equal(1, vm.PestanaSeleccionada);
        Assert.Equal(MensajesVentas.ComprobanteEmitido, Assert.Single(_mensajes.Advertencias).Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public async Task GuardarActualizaLaVentaRefrescaLaConsultaYVuelveAVentaNueva()
    {
        var vm = await EditandoAsync();
        vm.SeleccionarProductoCommand.Execute(vm.Medicamentos.Single(m => m.IdProducto == 1));
        Assert.Equal("Unidad · S/ 2.00", vm.PresentacionSeleccionada?.Texto);
        vm.Cantidad = "3";
        await vm.AgregarProductoCommand.ExecuteAsync();
        vm.LineaSeleccionada = vm.Lineas.Single(l => l.IdLote == 3);
        vm.QuitarProductoCommand.Execute(null);
        vm.MetodoPagoSeleccionado = vm.MetodosPago.Single(m => m.Nombre == "Yape");

        await vm.ConfirmarActualizacionCommand.ExecuteAsync();

        EnAlta(vm);
        Assert.Equal("Venta actualizada correctamente", Assert.Single(_mensajes.Exitos).Mensaje);
        var fila = Assert.Single(vm.VentasRegistradas);
        Assert.Equal((10.00m, 2), (fila.Venta.MontoTotal, fila.Venta.IdMetodoPago));
        Assert.Empty(_repositorio.Confirmadas);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    [Trait("Decision", "DEC-140")]
    public async Task QuitarUnaUnidadTambienCorrigeUnaVentaRegistrada()
    {
        var vm = await EditandoAsync();
        vm.LineaSeleccionada = vm.Lineas.Single(l => l.IdLote == 1);

        vm.ReducirCantidadCommand.Execute(null);
        await vm.ConfirmarActualizacionCommand.ExecuteAsync();

        Assert.Equal(new[] { (1, 1), (3, 1) }, _repositorio.Guardadas[0].Lineas.Select(l => (l.IdLote, l.Cantidad)));
        Assert.Single(_mensajes.Exitos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public async Task SiNoSePuedeGuardarSeConservanLosCambios()
    {
        var vm = await EditandoAsync();
        vm.LineaSeleccionada = vm.Lineas.Single(l => l.IdLote == 3);
        vm.QuitarProductoCommand.Execute(null);
        _repositorio.ComprobantesPorVenta[7] = ComprobantesDeVenta.Emitido;

        await vm.ConfirmarActualizacionCommand.ExecuteAsync();

        Assert.True(vm.EditandoVenta);
        Assert.Single(vm.Lineas);
        Assert.Equal(MensajesVentas.ComprobanteEmitido, vm.Advertencias);
        Assert.True(vm.LimpiarVentaCommand.CanExecute(null));
        Assert.Empty(_mensajes.Exitos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public async Task LimpiarDescartaLosCambiosSinConfirmarNiGuardar()
    {
        var vm = await EditandoAsync();
        vm.LineaSeleccionada = vm.Lineas[0];
        vm.QuitarProductoCommand.Execute(null);

        await vm.LimpiarVentaCommand.ExecuteAsync();

        EnAlta(vm);
        Assert.Empty(_mensajes.Confirmaciones);
        Assert.Equal(0, _repositorio.Transacciones);
        Assert.Equal(2, _repositorio.Guardadas[0].Lineas.Count);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0004")]
    public async Task EliminarPideConfirmacionYRefrescaLaConsulta()
    {
        var vm = await CrearAsync();

        await vm.EliminarVentaCommand.ExecuteAsync();

        Assert.Equal(
            ("VEN", null, "¿Está seguro de eliminar este registro de venta? El stock de los productos será restituido."),
            Assert.Single(_mensajes.Confirmaciones));
        Assert.Equal("Venta eliminada correctamente", Assert.Single(_mensajes.Exitos).Mensaje);
        Assert.Empty(vm.VentasRegistradas);
        Assert.Empty(vm.DetalleVentaRegistrada);
        Assert.Equal(new[] { (1, 2), (3, 1) }, _lotes.Restituciones);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0004")]
    [Trait("Tecnica", "T-001")]
    public async Task ResponderNoDejaLaVentaComoEstaba()
    {
        _mensajes.RespuestaConfirmacion = false;
        var vm = await CrearAsync();

        await vm.EliminarVentaCommand.ExecuteAsync();

        Assert.Single(_mensajes.Confirmaciones);
        Assert.Single(_repositorio.Guardadas);
        Assert.Equal(0, _repositorio.Transacciones);
        Assert.Empty(_mensajes.Exitos);
        Assert.NotNull(vm.VentaRegistradaSeleccionada);
    }

    [Theory]
    [InlineData(ComprobantesDeVenta.Emitido)]
    [InlineData(ComprobantesDeVenta.SoloAnulados)]
    [Trait("Especificacion", "ESP-0004")]
    public async Task ConUnComprobanteNoLlegaAPedirLaConfirmacion(ComprobantesDeVenta comprobantes)
    {
        _repositorio.ComprobantesPorVenta[7] = comprobantes;
        var vm = await CrearAsync();

        await vm.EliminarVentaCommand.ExecuteAsync();

        Assert.Empty(_mensajes.Confirmaciones);
        Assert.Equal(MensajesVentas.ComprobanteAsociado, Assert.Single(_mensajes.Advertencias).Mensaje);
        Assert.Single(_repositorio.Guardadas);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    [Trait("Especificacion", "ESP-0004")]
    [Trait("Tecnica", "T-012")]
    public async Task ElTecnicoVeLasAccionesDeshabilitadasConElMotivo()
    {
        var vm = await CrearAsync(Rol.Tecnico);

        Assert.False(vm.ActualizarVentaCommand.CanExecute(null));
        Assert.False(vm.EliminarVentaCommand.CanExecute(null));
        Assert.Equal(MensajesPermisos.SoloAdministrador, vm.MotivoCambiarVenta);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public async Task SinVentaElegidaNoSePuedeActualizarNiEliminar()
    {
        var vm = await CrearAsync();
        vm.VentaRegistradaSeleccionada = null;

        Assert.False(vm.ActualizarVentaCommand.CanExecute(null));
        Assert.False(vm.EliminarVentaCommand.CanExecute(null));
        Assert.Null(vm.MotivoCambiarVenta);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0004")]
    public async Task UnErrorTecnicoMuestraUnMensajeGenerico()
    {
        var vm = await CrearAsync();
        _repositorio.FallarAlLeer = true;

        await vm.ActualizarVentaCommand.ExecuteAsync();
        await vm.EliminarVentaCommand.ExecuteAsync();

        Assert.Equal(
            new[] { MensajesVentas.ErrorActualizacion, MensajesVentas.ErrorEliminacion },
            _mensajes.Errores.Select(e => e.Mensaje));
        Assert.False(vm.EditandoVenta);
    }
}
