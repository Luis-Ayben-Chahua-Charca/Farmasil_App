using FarmasilApp.Modelo.COT;
using FarmasilApp.Pruebas.COT;
using FarmasilApp.VistaModelo.COT;

namespace FarmasilApp.Pruebas.VistaModelo;

[Trait("Tecnica", "T-002")]
public class CotizacionesViewModelPruebas
{
    private readonly EscenarioCotizaciones _datos = new();
    private readonly MensajeServicioFalso _mensajes = new();

    private async Task<CotizacionesViewModel> AbrirAsync()
    {
        var vm = new CotizacionesViewModel(_datos.Servicio(), _mensajes);
        await vm.LeerCommand.ExecuteAsync();
        return vm;
    }

    [Fact]
    [Trait("Especificacion", "ESP-0049")]
    public async Task RegistrarGuardaActualizaLasTablasYAvisa()
    {
        var vm = await AbrirAsync();
        vm.IdMedicamentoFicha = 1;
        vm.IdProveedorFicha = 2;
        vm.PrecioTexto = "2,80";

        await vm.CrearCommand.ExecuteAsync();

        Assert.Equal(2.80m, Assert.Single(vm.Historial).Precio);
        Assert.Equal("Genfar", Assert.Single(vm.Filas).MejorPrecio);
        Assert.Equal(MensajesCotizaciones.CotizacionRegistrada, Assert.Single(_mensajes.Exitos).Mensaje);
        Assert.Equal(string.Empty, vm.PrecioTexto);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0049")]
    public async Task UnPrecioQueNoEsNumeroMuestraElError()
    {
        var vm = await AbrirAsync();
        vm.IdMedicamentoFicha = 1;
        vm.IdProveedorFicha = 1;
        vm.PrecioTexto = "abc";

        await vm.CrearCommand.ExecuteAsync();

        Assert.Equal(MensajesCotizaciones.PrecioInvalido, Assert.Single(_mensajes.Errores).Mensaje);
        Assert.Empty(_datos.Cotizaciones);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0051")]
    public async Task AlActualizarElMedicamentoYElProveedorSonDeSoloLecturaAunqueEsteDeBaja()
    {
        _datos.Cotizar(1, 3, 3m);
        var vm = await AbrirAsync();

        vm.Seleccionada = vm.Historial.Single();
        Assert.False(vm.Ficha.Editable);
        vm.ActualizarCommand.Execute(null);

        Assert.True(vm.Ficha.Editable);
        Assert.False(vm.Ficha.PuedeCrear);
        Assert.Equal("Portugal", Assert.Single(vm.ProveedoresFicha).Nombre);
        Assert.Equal(3, vm.IdProveedorFicha);

        vm.PrecioTexto = "2.50";
        await vm.ConfirmarActualizacionCommand.ExecuteAsync();

        Assert.Equal(2.50m, Assert.Single(vm.Historial).Precio);
        Assert.Equal(MensajesCotizaciones.CotizacionActualizada, Assert.Single(_mensajes.Exitos).Mensaje);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0052")]
    [InlineData(true, 0)]
    [InlineData(false, 1)]
    public async Task EliminarPideConfirmacion(bool confirma, int quedan)
    {
        _datos.Cotizar(1, 1, 3m);
        var vm = await AbrirAsync();
        vm.Seleccionada = vm.Historial.Single();
        _mensajes.RespuestaConfirmacion = confirma;

        await vm.EliminarCommand.ExecuteAsync();

        Assert.Equal(
            ("COT", MensajesCotizaciones.ConfirmarEliminacion),
            (_mensajes.Confirmaciones[0].Modulo, _mensajes.Confirmaciones[0].Mensaje));
        Assert.Equal(quedan, _datos.Cotizaciones.Count);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0050")]
    public async Task ElProveedorElegidoEmpiezaVacioSeConservaAlBuscarYSeExporta()
    {
        _datos.Cotizar(1, 1, 3m);
        _datos.Reponer(1, 4);
        var vm = await AbrirAsync();
        Assert.Equal(0, vm.Filas.Single().IdProveedorElegido);

        vm.Filas.Single().IdProveedorElegido = 1;
        vm.IdFiltroProducto = 1;
        vm.IdProveedorExportar = 1;
        await vm.LeerCommand.ExecuteAsync();

        Assert.Equal(1, vm.Filas.Single().IdProveedorElegido);
        Assert.Equal((1, 1), (vm.IdFiltroProducto, vm.IdProveedorExportar));

        await vm.ExportarCommand.ExecuteAsync();

        Assert.Contains("Paracetamol;4;3.00", Assert.Single(_datos.Archivos).Contenido);
        Assert.Single(_mensajes.Exitos);
    }
}
