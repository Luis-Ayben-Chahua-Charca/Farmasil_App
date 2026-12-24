using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.REA;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Pruebas.VistaModelo;
using FarmasilApp.VistaModelo.REA;

namespace FarmasilApp.Pruebas.REA;

public sealed class ReabastecimientoViewModelPruebas
{
    private static readonly DateOnly Hoy = new(2026, 12, 18);

    private readonly RepositorioReabastecimientoFalso _repositorio = new();
    private readonly InventarioEnMemoria _inventario = new();
    private readonly MensajeServicioFalso _mensajes = new();

    public ReabastecimientoViewModelPruebas()
    {
        _inventario.Poner(1, "Paracetamol", stockMinimo: 10);
        _inventario.Poner(2, "Ibuprofeno", stockMinimo: 8);
        _inventario.Poner(3, "Jarabe antiguo", stockMinimo: 5, EstadoProducto.Descontinuado);
        _repositorio.Poner(2, OrigenReabastecimiento.Automatico, Prioridad.Urgente, new DateOnly(2026, 12, 1));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0046")]
    [Trait("Tecnica", "T-002")]
    public async Task AlAbrirMuestraLaListaYUnaFichaEnBlanco()
    {
        var vistaModelo = await AbrirAsync();

        Assert.Equal("Ibuprofeno", Assert.Single(vistaModelo.Items).NombreMedicamento);
        Assert.Equal(new[] { "Ibuprofeno", "Paracetamol" }, vistaModelo.Medicamentos.Select(m => m.Nombre));
        Assert.Null(vistaModelo.MedicamentoFicha);
        Assert.Null(vistaModelo.CantidadSugerida);
        Assert.Equal((Hoy, OrigenReabastecimiento.Manual), (vistaModelo.FechaInclusion, vistaModelo.Origen));
        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.False(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.False(vistaModelo.EliminarCommand.CanExecute(null));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0046")]
    [Trait("Tecnica", "T-002")]
    public async Task LosFiltrosUsanElRotuloConTilde()
    {
        _repositorio.Poner(1);
        var vistaModelo = await AbrirAsync();
        Assert.Equal(new[] { "Todos", "Automático", "Manual" }, vistaModelo.OrigenesFiltro);
        Assert.Equal(new[] { "Todas", "Normal", "Urgente" }, vistaModelo.PrioridadesFiltro);

        vistaModelo.OrigenFiltro = "Automático";
        await vistaModelo.BuscarCommand.ExecuteAsync();
        Assert.Equal(2, Assert.Single(vistaModelo.Items).IdProducto);

        vistaModelo.OrigenFiltro = "Todos";
        vistaModelo.PrioridadFiltro = "Normal";
        await vistaModelo.BuscarCommand.ExecuteAsync();
        Assert.Equal(1, Assert.Single(vistaModelo.Items).IdProducto);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0045")]
    [Trait("Tecnica", "T-002")]
    public async Task RegistrarAgregaElMedicamentoElegidoYActualizaLaLista()
    {
        var vistaModelo = await AbrirAsync();
        vistaModelo.MedicamentoFicha = vistaModelo.Medicamentos.Single(m => m.IdProducto == 1);
        Assert.Equal(10, vistaModelo.CantidadSugerida);

        await vistaModelo.CrearCommand.ExecuteAsync();

        Assert.Equal(MensajesReabastecimiento.ItemAgregado, Assert.Single(_mensajes.Exitos).Mensaje);
        Assert.Equal(2, vistaModelo.Items.Count);
        Assert.Null(vistaModelo.MedicamentoFicha);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0045")]
    [Trait("Tecnica", "T-003")]
    public async Task SiElMedicamentoYaFiguraLoInforma()
    {
        var vistaModelo = await AbrirAsync();
        vistaModelo.MedicamentoFicha = vistaModelo.Medicamentos.Single(m => m.IdProducto == 2);

        await vistaModelo.CrearCommand.ExecuteAsync();

        Assert.Equal(MensajesReabastecimiento.YaFigura, Assert.Single(_mensajes.Advertencias).Mensaje);
        Assert.Empty(_mensajes.Exitos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0047")]
    [Trait("Tecnica", "T-002")]
    public async Task ActualizarEsDeDosPasosYSoloCambiaLaPrioridad()
    {
        var vistaModelo = await AbrirAsync();
        vistaModelo.Seleccionado = vistaModelo.Items[0];

        Assert.Equal("Ibuprofeno", vistaModelo.MedicamentoFicha?.Nombre);
        Assert.Equal(Prioridad.Urgente, vistaModelo.PrioridadFicha);
        Assert.Equal(
            (new DateOnly(2026, 12, 1), OrigenReabastecimiento.Automatico),
            (vistaModelo.FechaInclusion, vistaModelo.Origen));
        Assert.False(vistaModelo.CrearCommand.CanExecute(null));
        Assert.False(vistaModelo.Ficha.Editable);

        vistaModelo.ActualizarCommand.Execute(null);

        Assert.True(vistaModelo.Ficha.Editable);
        Assert.False(vistaModelo.Ficha.PuedeCrear); // el medicamento sigue fijo
        Assert.False(vistaModelo.EliminarCommand.CanExecute(null));

        vistaModelo.PrioridadFicha = Prioridad.Normal;
        await vistaModelo.ConfirmarActualizacionCommand.ExecuteAsync();

        Assert.Equal(Prioridad.Normal, Assert.Single(_repositorio.Items).Prioridad);
        Assert.Equal(MensajesReabastecimiento.ItemActualizado, Assert.Single(_mensajes.Exitos).Mensaje);
        Assert.False(vistaModelo.Ficha.EnEdicion);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0048")]
    [Trait("Tecnica", "T-003")]
    [InlineData(true)]
    [InlineData(false)]
    public async Task EliminarPideConfirmacion(bool confirma)
    {
        _mensajes.RespuestaConfirmacion = confirma;
        var vistaModelo = await AbrirAsync();
        vistaModelo.Seleccionado = vistaModelo.Items[0];

        await vistaModelo.EliminarCommand.ExecuteAsync();

        Assert.Equal(
            ("REA", (string?)null, "¿Está seguro de quitar este ítem de la lista de reabastecimiento?"),
            Assert.Single(_mensajes.Confirmaciones));
        Assert.Equal(confirma ? 0 : 1, _repositorio.Items.Count);
        Assert.Equal(confirma ? 1 : 0, _mensajes.Exitos.Count);
    }

    [Fact]
    [Trait("Decision", "DEC-120")]
    [Trait("Tecnica", "T-002")]
    public async Task LimpiarDescartaLaEdicionYPermiteVolverARegistrar()
    {
        var vistaModelo = await AbrirAsync();
        vistaModelo.Seleccionado = vistaModelo.Items[0];
        vistaModelo.ActualizarCommand.Execute(null);
        vistaModelo.PrioridadFicha = Prioridad.Normal;

        vistaModelo.LimpiarCommand.Execute(null);

        Assert.Null(vistaModelo.Seleccionado);
        Assert.Null(vistaModelo.MedicamentoFicha);
        Assert.Equal(2, vistaModelo.Medicamentos.Count);
        Assert.Equal(Hoy, vistaModelo.FechaInclusion);
        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.Equal(Prioridad.Urgente, Assert.Single(_repositorio.Items).Prioridad);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0047")]
    [Trait("Tecnica", "T-007")]
    public async Task UnItemDescontinuadoMuestraSuNombreEnLaFicha()
    {
        _repositorio.Items.Clear();
        _repositorio.Poner(3);
        var vistaModelo = await AbrirAsync();

        vistaModelo.Seleccionado = vistaModelo.Items[0];

        Assert.Equal("Jarabe antiguo", vistaModelo.MedicamentoFicha?.Nombre);
        Assert.Same(vistaModelo.MedicamentoFicha, Assert.Single(vistaModelo.Medicamentos));
    }

    /// <summary>HAL-080: una búsqueda sin resultados se avisa, como en los demás módulos.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0046")]
    [Trait("Tecnica", "T-001")]
    public async Task UnaBusquedaSinResultadosLoAvisa()
    {
        var vistaModelo = await AbrirAsync();
        Assert.Equal((1, string.Empty), (vistaModelo.Items.Count, vistaModelo.Mensaje));

        vistaModelo.Busqueda = "no hay ninguno así";
        await vistaModelo.BuscarCommand.ExecuteAsync();

        Assert.Empty(vistaModelo.Items);
        Assert.Equal(MensajesReabastecimiento.SinResultados, vistaModelo.Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0046")]
    [Trait("Tecnica", "T-003")]
    public async Task UnaFallaDeLaBaseSeInformaSinDetallesTecnicos()
    {
        var vistaModelo = await AbrirAsync();
        _repositorio.Falla = true;

        await vistaModelo.BuscarCommand.ExecuteAsync();
        await vistaModelo.CrearCommand.ExecuteAsync();

        Assert.Equal(MensajesReabastecimiento.ErrorConsulta, vistaModelo.Mensaje);
        Assert.Empty(vistaModelo.Items);

        vistaModelo.MedicamentoFicha = vistaModelo.Medicamentos[0];
        await vistaModelo.CrearCommand.ExecuteAsync();
        Assert.Equal(MensajesReabastecimiento.ErrorOperacion, _mensajes.Errores[^1].Mensaje);
    }

    private async Task<ReabastecimientoViewModel> AbrirAsync()
    {
        var servicio = new ReabastecimientoServicio(
            _repositorio, _inventario, new SesionSimulada(), new RelojFijo(Hoy));
        var vistaModelo = new ReabastecimientoViewModel(servicio, _mensajes);
        await vistaModelo.BuscarCommand.ExecuteAsync();
        return vistaModelo;
    }
}
