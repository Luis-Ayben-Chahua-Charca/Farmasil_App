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
    public async Task UnPrecioQueNoEsNumeroMuestraElAviso()
    {
        var vm = await AbrirAsync();
        vm.IdMedicamentoFicha = 1;
        vm.IdProveedorFicha = 1;
        vm.PrecioTexto = "abc";

        await vm.CrearCommand.ExecuteAsync();

        Assert.Equal(MensajesCotizaciones.PrecioInvalido, Assert.Single(_mensajes.Advertencias).Mensaje);
        Assert.Empty(_datos.Cotizaciones);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0051")]
    public async Task AlActualizarElMedicamentoYElProveedorSonDeSoloLecturaAunqueEsteDeBaja()
    {
        _datos.Cotizar(1, 3, 3m);
        var vm = await AbrirAsync();

        vm.PestanaSeleccionada = 1;
        vm.Seleccionada = vm.Historial.Single();
        vm.ActualizarCommand.Execute(null);

        Assert.Equal(0, vm.PestanaSeleccionada);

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

    [Fact]
    [Trait("Especificacion", "ESP-0050")]
    [Trait("Tecnica", "T-002")]
    public async Task TodosEsLaPrimeraOpcionPeroNoSaleElegidaYSeExportaEnPdf()
    {
        _datos.Cotizar(1, 1, 3m);
        _datos.Reponer(1, 4);
        var vm = await AbrirAsync();

        Assert.Equal("Todos", vm.ProveedoresExportar[0].Nombre);
        Assert.Equal(0, vm.IdProveedorExportar);

        await vm.ExportarPdfCommand.ExecuteAsync();
        Assert.Equal(MensajesCotizaciones.SeleccioneProveedorExportar, Assert.Single(_mensajes.Advertencias).Mensaje);
        Assert.Empty(_datos.Archivos);

        vm.Filas.Single().IdProveedorElegido = 1;
        vm.IdProveedorExportar = vm.ProveedoresExportar[0].Id;
        await vm.LeerCommand.ExecuteAsync();
        Assert.Equal(vm.ProveedoresExportar[0].Id, vm.IdProveedorExportar);

        await vm.ExportarPdfCommand.ExecuteAsync();

        Assert.True(Assert.Single(_datos.Pedidos).TodosLosProveedores);
        Assert.EndsWith("Documentos/FarmasilApp/PDF.", Assert.Single(_mensajes.Exitos).Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0051")]
    public async Task ElegirUnaFilaDelHistorialNoTocaLaFicha()
    {
        _datos.Cotizar(1, 1, 3m);
        var vm = await AbrirAsync();
        Assert.False(vm.ActualizarCommand.CanExecute(null));
        vm.PrecioTexto = "9";

        vm.Seleccionada = vm.Historial.Single();

        Assert.Equal((0, "9"), (vm.IdMedicamentoFicha, vm.PrecioTexto));
        Assert.True(vm.CrearCommand.CanExecute(null));
        Assert.True(vm.ActualizarCommand.CanExecute(null));
        Assert.True(vm.EliminarCommand.CanExecute(null));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0051")]
    public async Task SeGuardaLaCotizacionEnEdicionAunqueCambieLaFilaElegida()
    {
        _datos.Cotizar(1, 1, 3m);
        _datos.Cotizar(2, 2, 5m);
        var vm = await AbrirAsync();
        var editada = vm.Historial.Single(c => c.IdProducto == 1);
        var otra = vm.Historial.Single(c => c.IdProducto == 2);
        vm.Seleccionada = editada;
        vm.ActualizarCommand.Execute(null);

        vm.Seleccionada = otra;

        Assert.False(vm.ActualizarCommand.CanExecute(null));
        Assert.False(vm.EliminarCommand.CanExecute(null));
        Assert.NotNull(vm.MotivoCambiarCotizacion);

        vm.PrecioTexto = "2.50";
        await vm.ConfirmarActualizacionCommand.ExecuteAsync();

        Assert.Equal(2.50m, vm.Historial.Single(c => c.IdCotizacion == editada.IdCotizacion).Precio);
        Assert.Equal(5m, vm.Historial.Single(c => c.IdCotizacion == otra.IdCotizacion).Precio);
        Assert.Equal((0, string.Empty), (vm.PestanaSeleccionada, vm.PrecioTexto));
        Assert.True(vm.CrearCommand.CanExecute(null));
        Assert.Null(vm.MotivoCambiarCotizacion);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0050")]
    [InlineData(false)]
    [InlineData(true)]
    public async Task BuscarNoDescartaLoEscritoEnLaFicha(bool editando)
    {
        _datos.Cotizar(1, 1, 3m);
        var vm = await AbrirAsync();
        if (editando)
        {
            vm.Seleccionada = vm.Historial.Single();
            vm.ActualizarCommand.Execute(null);
        }
        else
        {
            vm.IdMedicamentoFicha = 1;
            vm.IdProveedorFicha = 1;
        }

        vm.PrecioTexto = "7.10";
        vm.Promocion = "2x1";
        await vm.LeerCommand.ExecuteAsync();

        Assert.Equal((1, 1), (vm.IdMedicamentoFicha, vm.IdProveedorFicha));
        Assert.Equal(("7.10", "2x1"), (vm.PrecioTexto, vm.Promocion));
        Assert.Equal(editando, vm.Ficha.EnEdicion);
    }
}
