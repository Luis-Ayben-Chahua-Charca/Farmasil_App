using System.ComponentModel;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DEV;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Pruebas.VistaModelo;
using FarmasilApp.VistaModelo.DEV;
using static FarmasilApp.Pruebas.DEV.DevolucionesServicioPruebas;

namespace FarmasilApp.Pruebas.DEV;

public sealed class DevolucionesSubsanacionPruebas
{
    private static readonly TimeSpan Limite = TimeSpan.FromSeconds(10);

    [Theory]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-002")]
    [InlineData(2)]
    [InlineData(0)]
    [InlineData(1)]
    public async Task CambiarLaSeleccionDuranteLaVerificacionDescartaLaEdicionAnterior(int seleccionFinal)
    {
        var (vistaModelo, repositorio, _, mensajes) = await CrearAsync();
        var primera = vistaModelo.Ordenes.Single(o => o.IdDevolucion == 1);
        var segunda = vistaModelo.Ordenes.Single(o => o.IdDevolucion == 2);
        await SeleccionarAsync(vistaModelo, primera);
        using var pausa = new Pausa();
        var pendiente = 1;
        repositorio.AntesDeObtener = _ =>
        {
            if (Interlocked.Exchange(ref pendiente, 0) == 1)
            {
                pausa.Esperar();
            }
        };

        var edicion = vistaModelo.ActualizarCommand.ExecuteAsync();
        try
        {
            await pausa.Entrada.WaitAsync(Limite);
            await SeleccionarAsync(vistaModelo, segunda);
            if (seleccionFinal == 0)
            {
                vistaModelo.OrdenSeleccionada = null;
            }
            else if (seleccionFinal == 1)
            {
                await SeleccionarAsync(vistaModelo, primera);
            }
        }
        finally
        {
            pausa.Liberar();
            await edicion.WaitAsync(Limite);
        }

        Assert.False(vistaModelo.EnEdicion);
        Assert.False(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        if (seleccionFinal != 0)
        {
            Assert.Equal(seleccionFinal, vistaModelo.IdDevolucionFicha);
        }

        await vistaModelo.ConfirmarActualizacionCommand.ExecuteAsync();
        Assert.Null(repositorio.ObtenerPorId(1)!.Comentario);
        Assert.Null(repositorio.ObtenerPorId(2)!.Comentario);
        Assert.Empty(mensajes.Exitos);
        Assert.Empty(mensajes.Advertencias);
        Assert.Empty(mensajes.Errores);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-002")]
    public async Task CambiarLaSeleccionDuranteLaCargaDeRemesasConservaLaFichaNuevaSinHabilitarGuardar()
    {
        var (vistaModelo, _, lotes, mensajes) = await CrearAsync(idProveedorSegunda: 3);
        var primera = vistaModelo.Ordenes.Single(o => o.IdDevolucion == 1);
        var segunda = vistaModelo.Ordenes.Single(o => o.IdDevolucion == 2);
        await SeleccionarAsync(vistaModelo, primera);
        using var pausa = new Pausa();
        var pendiente = 1;
        lotes.AntesDeConsultarRemesas = _ =>
        {
            if (Interlocked.Exchange(ref pendiente, 0) == 1)
            {
                pausa.Esperar();
            }
        };

        var edicion = vistaModelo.ActualizarCommand.ExecuteAsync();
        try
        {
            await pausa.Entrada.WaitAsync(Limite);
            await SeleccionarAsync(vistaModelo, segunda);
        }
        finally
        {
            pausa.Liberar();
            await edicion.WaitAsync(Limite);
        }

        Assert.Equal(segunda.IdDevolucion, vistaModelo.IdDevolucionFicha);
        Assert.Equal(segunda.IdProveedor, vistaModelo.ProveedorFicha?.IdProveedor);
        Assert.All(vistaModelo.RemesasDisponibles, r => Assert.Equal(segunda.IdProveedor, r.IdProveedor));
        Assert.Equal(segunda.IdProveedor, vistaModelo.RemesaFicha?.IdProveedor);
        Assert.False(vistaModelo.EnEdicion);
        Assert.False(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        await vistaModelo.ConfirmarActualizacionCommand.ExecuteAsync();
        Assert.Empty(mensajes.Exitos);
        Assert.Empty(mensajes.Advertencias);
        Assert.Empty(mensajes.Errores);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-002")]
    public async Task UnaLineaPreparadaParaLaOrdenAnteriorNoSeAgregaALaNuevaSeleccion()
    {
        var (vistaModelo, _, lotes, mensajes) = await CrearAsync();
        await SeleccionarAsync(vistaModelo, vistaModelo.Ordenes.Single(o => o.IdDevolucion == 1));
        await vistaModelo.ActualizarCommand.ExecuteAsync();
        Assert.True(vistaModelo.AgregarLineaCommand.CanExecute(null));
        vistaModelo.RemesaFicha = vistaModelo.RemesasDisponibles.Single(r => r.IdLote == 1);
        using var pausa = new Pausa();
        var pendiente = 1;
        lotes.AntesDeObtenerDatosRemesas = () =>
        {
            if (Interlocked.Exchange(ref pendiente, 0) == 1)
            {
                pausa.Esperar();
            }
        };

        var agregar = vistaModelo.AgregarLineaCommand.ExecuteAsync();
        try
        {
            await pausa.Entrada.WaitAsync(Limite);
            await SeleccionarAsync(vistaModelo, vistaModelo.Ordenes.Single(o => o.IdDevolucion == 2));
        }
        finally
        {
            pausa.Liberar();
            await agregar.WaitAsync(Limite);
        }

        Assert.Equal(2, vistaModelo.IdDevolucionFicha);
        var linea = Assert.Single(vistaModelo.LineasDetalle);
        Assert.Equal(2, linea.IdLote);
        Assert.Equal(2, linea.CantidadDevolver);
        Assert.False(vistaModelo.EnEdicion);
        Assert.Empty(mensajes.Exitos);
        Assert.Empty(mensajes.Advertencias);
        Assert.Empty(mensajes.Errores);
    }

    /// <summary>
    /// HAL-045 (DEC-098): con una orden seleccionada no se registra otra a partir de la ficha, y la ficha y sus líneas
    /// son de solo lectura hasta «Actualizar».
    /// </summary>
    [Fact]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-016")]
    public async Task ConUnaOrdenSeleccionadaNoSePuedeRegistrarNiCambiarLasLineas()
    {
        var (vistaModelo, _, _, _) = await CrearAsync();
        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);

        await SeleccionarAsync(vistaModelo, vistaModelo.Ordenes.Single(o => o.IdDevolucion == 1));
        vistaModelo.LineaSeleccionada = vistaModelo.LineasDetalle[0];

        Assert.False(vistaModelo.CrearCommand.CanExecute(null));
        Assert.True(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.False(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.True(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.False(vistaModelo.Ficha.Editable);
        Assert.False(vistaModelo.AgregarLineaCommand.CanExecute(null));
        Assert.False(vistaModelo.QuitarLineaCommand.CanExecute(null));
    }

    /// <summary>HAL-046 (DEC-046 y DEC-098): durante la edición solo queda habilitado «Guardar cambios».</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-016")]
    public async Task AlPulsarActualizarSoloQuedaHabilitadoGuardarCambios()
    {
        var (vistaModelo, _, _, _) = await CrearAsync();
        await SeleccionarAsync(vistaModelo, vistaModelo.Ordenes.Single(o => o.IdDevolucion == 1));

        await vistaModelo.ActualizarCommand.ExecuteAsync();
        vistaModelo.LineaSeleccionada = vistaModelo.LineasDetalle[0];

        Assert.True(vistaModelo.EnEdicion);
        Assert.False(vistaModelo.CrearCommand.CanExecute(null));
        Assert.False(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.True(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.False(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);
        Assert.True(vistaModelo.AgregarLineaCommand.CanExecute(null));
        Assert.True(vistaModelo.QuitarLineaCommand.CanExecute(null));
    }

    /// <summary>Quitar la selección vuelve a la ficha de registro (DEC-098).</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-016")]
    public async Task QuitarLaSeleccionDuranteLaEdicionVuelveAlRegistro()
    {
        var (vistaModelo, _, _, _) = await CrearAsync();
        await SeleccionarAsync(vistaModelo, vistaModelo.Ordenes.Single(o => o.IdDevolucion == 1));
        await vistaModelo.ActualizarCommand.ExecuteAsync();

        vistaModelo.OrdenSeleccionada = null;

        Assert.False(vistaModelo.EnEdicion);
        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.False(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-002")]
    public async Task GuardarLaEdicionActualizaSoloLaOrdenQueSeCargoParaEditar()
    {
        var (vistaModelo, repositorio, _, mensajes) = await CrearAsync();
        await SeleccionarAsync(vistaModelo, vistaModelo.Ordenes.Single(o => o.IdDevolucion == 1));
        Assert.False(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));

        await vistaModelo.ActualizarCommand.ExecuteAsync();
        Assert.True(vistaModelo.EnEdicion);
        Assert.True(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        vistaModelo.Comentario = "Ajuste de la primera orden";

        await vistaModelo.ConfirmarActualizacionCommand.ExecuteAsync();

        Assert.Equal("Ajuste de la primera orden", repositorio.ObtenerPorId(1)!.Comentario);
        Assert.Null(repositorio.ObtenerPorId(2)!.Comentario);
        Assert.False(vistaModelo.EnEdicion);
        Assert.False(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.Equal(MensajesDevolucion.OrdenActualizada, Assert.Single(mensajes.Exitos).Mensaje);
        Assert.Empty(mensajes.Advertencias);
        Assert.Empty(mensajes.Errores);
    }

    /// <summary>AUD-PAN-037: las órdenes de un proveedor dado de baja se pueden buscar con el filtro de proveedor.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0026")]
    [Trait("Tecnica", "T-002")]
    public async Task ElFiltroDeProveedorPermiteBuscarLasOrdenesDeUnProveedorDadoDeBaja()
    {
        var dadoDeBaja = ProveedoresFalso.DadoDeBaja.IdProveedor;
        var (vistaModelo, _, _, _) = await CrearAsync(idProveedorSegunda: dadoDeBaja);

        Assert.DoesNotContain(vistaModelo.Proveedores, p => p.IdProveedor == dadoDeBaja);
        var opcion = Assert.Single(vistaModelo.ProveedoresFiltro, p => p.IdProveedor == dadoDeBaja);
        Assert.Equal("Farmacorp Retirada SAC", opcion.RazonSocial);

        vistaModelo.ProveedorFiltro = opcion;
        await vistaModelo.BuscarCommand.ExecuteAsync();

        Assert.Equal(2, Assert.Single(vistaModelo.Ordenes).IdDevolucion);
    }

    /// <summary>HAL-052 (DEC-097): «Limpiar» quita la orden seleccionada y vuelve a la ficha de registro.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-016")]
    public async Task LimpiarQuitaLaSeleccionYVuelveALaFichaEnBlanco()
    {
        var (vistaModelo, _, _, _) = await CrearAsync();
        await SeleccionarAsync(vistaModelo, vistaModelo.Ordenes.Single(o => o.IdDevolucion == 1));

        await vistaModelo.LimpiarCommand.ExecuteAsync();

        Assert.Null(vistaModelo.OrdenSeleccionada);
        Assert.Null(vistaModelo.IdDevolucionFicha);
        Assert.Equal("Nueva", vistaModelo.CodigoVisibleFicha);
        Assert.Empty(vistaModelo.LineasDetalle);
        Assert.Equal(string.Empty, vistaModelo.Comentario);
        Assert.Equal(OrdenDevolucion.MotivoPorVencimiento, vistaModelo.MotivoFicha);
        Assert.Equal(OrdenDevolucion.EstadoPendiente, vistaModelo.EstadoFicha);
        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.False(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.False(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);
        Assert.Equal(2, vistaModelo.Ordenes.Count);
    }

    /// <summary>HAL-052 (DEC-097): «Limpiar» cancela la actualización de la orden sin guardar.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-016")]
    public async Task LimpiarDuranteLaEdicionLaCancelaSinGuardar()
    {
        var (vistaModelo, repositorio, _, mensajes) = await CrearAsync();
        await SeleccionarAsync(vistaModelo, vistaModelo.Ordenes.Single(o => o.IdDevolucion == 1));
        await vistaModelo.ActualizarCommand.ExecuteAsync();
        vistaModelo.Comentario = "Cambio sin guardar";

        await vistaModelo.LimpiarCommand.ExecuteAsync();

        Assert.False(vistaModelo.EnEdicion);
        Assert.False(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.Equal(string.Empty, vistaModelo.Comentario);
        Assert.Null(repositorio.ObtenerPorId(1)!.Comentario);
        Assert.Empty(mensajes.Confirmaciones);
        Assert.Empty(mensajes.Exitos);
        Assert.Empty(mensajes.Advertencias);
        Assert.Empty(mensajes.Errores);
    }

    /// <summary>HAL-071 (DEC-129): una regla de negocio se avisa como advertencia, no como error.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-001")]
    public async Task CrearUnaOrdenSinProveedorSeMuestraComoAdvertencia()
    {
        var (vistaModelo, _, _, mensajes) = await CrearAsync();
        vistaModelo.ProveedorFicha = null;

        await vistaModelo.CrearCommand.ExecuteAsync();

        Assert.Equal(
            (MensajesDevolucion.Titulo, MensajesDevolucion.ProveedorObligatorio), Assert.Single(mensajes.Advertencias));
        Assert.Empty(mensajes.Errores);
        Assert.Empty(mensajes.Exitos);
    }

    /// <summary>OBS-066: si la pantalla se abrió sin base, «Buscar» recarga también las listas cuando la base vuelve.</summary>
    [Fact]
    [Trait("Especificacion", "RNF-0009")]
    [Trait("Tecnica", "T-002")]
    public async Task BuscarRecargaLasListasSiFallaronAlAbrir()
    {
        var hoy = new DateOnly(2026, 11, 28);
        var proveedores = new ProveedoresFalso { Falla = true };
        var sesion = new SesionSimulada(Rol.Administrador);
        var servicio = new DevolucionesServicio(
            new RepositorioDevolucionesFalso(), new LotesFalso(), proveedores, sesion, new RelojFijo(hoy));
        var vistaModelo = new DevolucionesViewModel(servicio, new MensajeServicioFalso(), sesion);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        Assert.Empty(vistaModelo.Proveedores);

        proveedores.Falla = false;
        await vistaModelo.BuscarCommand.ExecuteAsync();

        Assert.Equal(2, vistaModelo.Proveedores.Count);
        Assert.Equal(3, vistaModelo.ProveedoresFiltro.Count);
        Assert.NotNull(vistaModelo.ProveedorFicha);
        Assert.NotEmpty(vistaModelo.RemesasDisponibles);
    }

    private static async Task<(
        DevolucionesViewModel VistaModelo,
        RepositorioDevolucionesFalso Repositorio,
        LotesFalso Lotes,
        MensajeServicioFalso Mensajes)> CrearAsync(int idProveedorSegunda = 1)
    {
        var hoy = new DateOnly(2026, 11, 28);
        var repositorio = new RepositorioDevolucionesFalso();
        repositorio.SembrarOrden(1, 1, OrdenDevolucion.EstadoPendiente, hoy, (1, 3));
        repositorio.SembrarOrden(2, idProveedorSegunda, OrdenDevolucion.EstadoPendiente, hoy,
            (idProveedorSegunda == 1 ? 2 : 3, 2));
        var lotes = new LotesFalso();
        var sesion = new SesionSimulada(Rol.Administrador);
        var mensajes = new MensajeServicioFalso();
        var servicio = new DevolucionesServicio(
            repositorio, lotes, new ProveedoresFalso(), sesion, new RelojFijo(hoy));
        var vistaModelo = new DevolucionesViewModel(servicio, mensajes, sesion);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        Assert.Empty(mensajes.Advertencias);
        Assert.Empty(mensajes.Errores);
        return (vistaModelo, repositorio, lotes, mensajes);
    }

    private static async Task SeleccionarAsync(DevolucionesViewModel vistaModelo, OrdenDevolucion orden)
    {
        vistaModelo.RemesaFicha = null;
        var cargada = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        void AlCambiar(object? remitente, PropertyChangedEventArgs evento)
        {
            if (evento.PropertyName == nameof(vistaModelo.RemesaFicha)
                && vistaModelo.RemesaFicha?.IdProveedor == orden.IdProveedor)
            {
                cargada.TrySetResult();
            }
        }

        vistaModelo.PropertyChanged += AlCambiar;
        try
        {
            vistaModelo.OrdenSeleccionada = orden;
            await cargada.Task.WaitAsync(Limite);
        }
        finally
        {
            vistaModelo.PropertyChanged -= AlCambiar;
        }
    }

    private sealed class Pausa : IDisposable
    {
        private readonly TaskCompletionSource _entrada = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly ManualResetEventSlim _salida = new();

        public Task Entrada => _entrada.Task;

        public void Esperar()
        {
            _entrada.TrySetResult();
            if (!_salida.Wait(Limite))
            {
                throw new TimeoutException("La prueba no liberó la consulta de la orden.");
            }
        }

        public void Liberar() => _salida.Set();

        public void Dispose() => _salida.Dispose();
    }
}
