using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Pruebas.VistaModelo;
using FarmasilApp.VistaModelo.LOT;

namespace FarmasilApp.Pruebas.LOT;

/// <summary>Estados de la ficha de Lotes (DEC-098, #213).</summary>
public class LotesViewModelPruebas
{
    private static readonly DateOnly Hoy = new(2026, 11, 25);

    /// <summary>HAL-004 y HAL-005: con una remesa seleccionada no se crea otra a partir de la ficha.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0042")]
    [Trait("Tecnica", "T-016")]
    public async Task ConUnaRemesaSeleccionadaNoSePuedeCrearYLaFichaEsDeSoloLectura()
    {
        var vistaModelo = await CrearAsync(new LotesServicioPruebas.RepositorioLotesFalso { RemesaActual = Remesa() });

        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);

        vistaModelo.RemesaSeleccionada = vistaModelo.Remesas[0];

        Assert.False(vistaModelo.CrearCommand.CanExecute(null));
        Assert.True(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.False(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.True(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.False(vistaModelo.Ficha.Editable);
    }

    /// <summary>HAL-005: durante la edición solo queda habilitado «Guardar cambios» (DEC-046).</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-016")]
    public async Task AlPulsarActualizarSoloQuedaHabilitadoGuardarCambios()
    {
        var vistaModelo = await CrearAsync(new LotesServicioPruebas.RepositorioLotesFalso { RemesaActual = Remesa() });
        vistaModelo.RemesaSeleccionada = vistaModelo.Remesas[0];

        await vistaModelo.ActualizarCommand.ExecuteAsync();

        Assert.True(vistaModelo.EnEdicion);
        Assert.False(vistaModelo.CrearCommand.CanExecute(null));
        Assert.False(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.True(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.False(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);
        Assert.True(vistaModelo.PuedeCambiarProveedor);
        Assert.Null(vistaModelo.MotivoProveedorFijo);
    }

    /// <summary>HAL-013: si la remesa figura en una orden de devolución, el proveedor queda fijo y se explica por qué.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-016")]
    public async Task ConLaRemesaEnUnaDevolucionElProveedorQuedaFijoConSuMotivo()
    {
        var repositorio = new LotesServicioPruebas.RepositorioLotesFalso { RemesaActual = Remesa(), TieneDetalle = true };
        var vistaModelo = await CrearAsync(repositorio);
        vistaModelo.RemesaSeleccionada = vistaModelo.Remesas[0];

        Assert.True(vistaModelo.PuedeCambiarProveedor);

        await vistaModelo.ActualizarCommand.ExecuteAsync();

        Assert.True(vistaModelo.Ficha.Editable);
        Assert.False(vistaModelo.PuedeCambiarProveedor);
        Assert.Equal(MensajesLotes.ProveedorConDevolucion, vistaModelo.MotivoProveedorFijo);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-016")]
    public async Task VolverASeleccionarLaRemesaTerminaLaEdicionYLiberaElProveedor()
    {
        var repositorio = new LotesServicioPruebas.RepositorioLotesFalso { RemesaActual = Remesa(), TieneDetalle = true };
        var vistaModelo = await CrearAsync(repositorio);
        vistaModelo.RemesaSeleccionada = vistaModelo.Remesas[0];
        await vistaModelo.ActualizarCommand.ExecuteAsync();

        vistaModelo.RemesaSeleccionada = null;

        Assert.False(vistaModelo.EnEdicion);
        Assert.True(vistaModelo.PuedeCambiarProveedor);
        Assert.Null(vistaModelo.MotivoProveedorFijo);
        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
    }

    /// <summary>
    /// Matriz de permisos: la Técnica consulta remesas (ILA-0042) y no las registra, actualiza ni da de baja. Su ficha
    /// es de solo lectura y los botones muestran el motivo (DEC-075).
    /// </summary>
    [Fact]
    [Trait("Especificacion", "RNF-0006")]
    [Trait("Tecnica", "T-012")]
    public async Task ParaLaTecnicaLaFichaEsDeSoloLecturaYLasEscriturasEstanDeshabilitadas()
    {
        var vistaModelo = await CrearAsync(
            new LotesServicioPruebas.RepositorioLotesFalso { RemesaActual = Remesa() },
            Rol.Tecnico);

        Assert.Single(vistaModelo.Remesas);
        Assert.False(vistaModelo.CrearCommand.CanExecute(null));
        Assert.False(vistaModelo.Ficha.Editable);

        vistaModelo.RemesaSeleccionada = vistaModelo.Remesas[0];

        Assert.False(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.False(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.False(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.False(vistaModelo.Ficha.Editable);
        Assert.Equal("Solo disponible para el Administrador.", vistaModelo.MotivoAccionesAdministrador);
    }

    /// <summary>HAL-010: el estado se muestra con su rótulo y el filtro vuelve al valor (DEC-049, DEC-100).</summary>
    [Theory]
    [Trait("Especificacion", "ESP-0042")]
    [Trait("Tecnica", "T-002")]
    [InlineData("Bloqueado por devolución", EstadoLote.BloqueadoPorDevolucion)]
    [InlineData("Disponible", EstadoLote.Disponible)]
    [InlineData("Agotado", EstadoLote.Agotado)]
    [InlineData("Todos", null)]
    public async Task ElFiltroDeEstadoMuestraElRotuloYConsultaPorElEstado(string filtro, EstadoLote? esperado)
    {
        var repositorio = new LotesServicioPruebas.RepositorioLotesFalso { RemesaActual = Remesa() };
        var vistaModelo = await CrearAsync(repositorio);

        Assert.Equal(
            new[] { "Todos", "Disponible", "Bloqueado por devolución", "Agotado" },
            vistaModelo.EstadosFiltro);

        vistaModelo.EstadoFiltro = filtro;
        await vistaModelo.BuscarCommand.ExecuteAsync();

        Assert.Equal(esperado, repositorio.UltimaConsulta?.Estado);
    }

    /// <summary>HAL-010: la ficha muestra el estado con su rótulo, no con el nombre del enum.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0042")]
    [Trait("Tecnica", "T-002")]
    public async Task LaFichaMuestraElEstadoConSuRotulo()
    {
        var vistaModelo = await CrearAsync(
            new LotesServicioPruebas.RepositorioLotesFalso { RemesaActual = Remesa(EstadoLote.BloqueadoPorDevolucion) });

        Assert.Equal("Disponible", vistaModelo.EstadoFicha);

        vistaModelo.RemesaSeleccionada = vistaModelo.Remesas[0];

        Assert.Equal("Bloqueado por devolución", vistaModelo.EstadoFicha);
    }

    private static async Task<LotesViewModel> CrearAsync(
        LotesServicioPruebas.RepositorioLotesFalso repositorio,
        Rol rol = Rol.Administrador)
    {
        var sesion = new SesionSimulada(rol);
        var servicio = new LotesServicio(
            repositorio,
            new LotesServicioPruebas.InventarioFalso(),
            new LotesServicioPruebas.ProveedoresFalso(),
            sesion,
            new RelojFijo(Hoy));
        var vistaModelo = new LotesViewModel(servicio, new MensajeServicioFalso(), sesion);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        return vistaModelo;
    }

    private static RemesaConsulta Remesa(EstadoLote estado = EstadoLote.Disponible) =>
        new()
        {
            IdLote = 10,
            IdProducto = 1,
            NombreMedicamento = "Paracetamol 500 mg",
            NumeroLote = "PAR-001",
            FechaVencimiento = Hoy.AddMonths(6),
            StockActual = 10,
            Estado = estado,
            FechaIngreso = Hoy.AddMonths(-2),
            IdProveedor = 1,
        };
}
