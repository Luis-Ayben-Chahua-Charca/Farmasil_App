using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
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
    /// DEC-138: el Técnico registra y actualiza remesas; no las da de baja ni ve su historial, y se le dice por qué (DEC-075).
    /// </summary>
    [Fact]
    [Trait("Especificacion", "RNF-0006")]
    [Trait("Tecnica", "T-012")]
    public async Task ElTecnicoRegistraYActualizaYNoDaDeBaja()
    {
        var vistaModelo = await CrearAsync(
            new LotesServicioPruebas.RepositorioLotesFalso { RemesaActual = Remesa() },
            Rol.Tecnico);

        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);

        vistaModelo.RemesaSeleccionada = vistaModelo.Remesas[0];

        Assert.True(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.False(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.False(vistaModelo.EsAdministrador);
        Assert.Equal("Solo disponible para el Administrador.", vistaModelo.MotivoAccionesAdministrador);

        await vistaModelo.ActualizarCommand.ExecuteAsync();

        Assert.True(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);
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

    /// <summary>HAL-012: el filtro de medicamento vuelve a «Todos» y ofrece también los descontinuados.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0042")]
    [Trait("Tecnica", "T-002")]
    public async Task ElFiltroDeMedicamentoTieneTodosYOfreceLosDescontinuados()
    {
        var repositorio = new LotesServicioPruebas.RepositorioLotesFalso { RemesaActual = Remesa() };
        var vistaModelo = await CrearAsync(repositorio);

        Assert.Same(LotesViewModel.TodosLosMedicamentos, vistaModelo.MedicamentosFiltro[0]);
        Assert.Same(LotesViewModel.TodosLosMedicamentos, vistaModelo.MedicamentoFiltro);
        Assert.Equal(new[] { 2, 1 }, vistaModelo.MedicamentosFiltro.Skip(1).Select(x => x.IdProducto));
        Assert.DoesNotContain(vistaModelo.Medicamentos, x => x.IdProducto == 2);

        vistaModelo.MedicamentoFiltro = vistaModelo.MedicamentosFiltro.Single(x => x.IdProducto == 2);
        await vistaModelo.BuscarCommand.ExecuteAsync();
        Assert.Equal(2, repositorio.UltimaConsulta!.Value.IdProducto);

        vistaModelo.MedicamentoFiltro = LotesViewModel.TodosLosMedicamentos;
        await vistaModelo.BuscarCommand.ExecuteAsync();
        Assert.Null(repositorio.UltimaConsulta!.Value.IdProducto);
    }

    /// <summary>
    /// AUD-PAN-014: la ficha muestra el medicamento descontinuado y el proveedor dado de baja de una remesa, y deja de
    /// ofrecerlos al quitar la selección.
    /// </summary>
    [Fact]
    [Trait("Especificacion", "ESP-0042")]
    [Trait("Tecnica", "T-002")]
    public async Task LaFichaMuestraElMedicamentoDescontinuadoYElProveedorDadoDeBaja()
    {
        var remesa = new RemesaConsulta
        {
            IdLote = 11,
            IdProducto = 2,
            NombreMedicamento = "Ibuprofeno 400 mg",
            NumeroLote = "IBU-001",
            FechaVencimiento = Hoy.AddMonths(6),
            StockActual = 5,
            Estado = EstadoLote.Disponible,
            FechaIngreso = Hoy.AddMonths(-1),
            IdProveedor = LotesServicioPruebas.ProveedoresFalso.DadoDeBaja.IdProveedor,
        };
        var vistaModelo = await CrearAsync(new LotesServicioPruebas.RepositorioLotesFalso { RemesaActual = remesa });

        vistaModelo.RemesaSeleccionada = vistaModelo.Remesas[0];

        Assert.Equal(2, vistaModelo.MedicamentoFicha?.IdProducto);
        Assert.Equal("Laboratorios Retirados SAC", vistaModelo.ProveedorFicha?.RazonSocial);
        Assert.Contains(vistaModelo.MedicamentoFicha, vistaModelo.Medicamentos);
        Assert.Contains(vistaModelo.ProveedorFicha, vistaModelo.Proveedores);

        vistaModelo.RemesaSeleccionada = null;

        Assert.DoesNotContain(vistaModelo.Medicamentos, x => x.IdProducto == 2);
        Assert.DoesNotContain(vistaModelo.Proveedores, x => x.IdProveedor == 3);
        // La ficha queda en blanco: el primer medicamento disponible y su proveedor habitual.
        Assert.Equal(1, vistaModelo.MedicamentoFicha?.IdProducto);
        Assert.Equal(1, vistaModelo.ProveedorFicha?.IdProveedor);
        Assert.Null(vistaModelo.IdLoteFicha);
    }

    /// <summary>OBS-038: si la dueña responde «No» en la confirmación, la remesa no se da de baja.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-003")]
    public async Task LaBajaConConfirmacionNegativaNoDaDeBajaLaRemesa()
    {
        var repositorio = new LotesServicioPruebas.RepositorioLotesFalso { RemesaActual = Remesa() };
        var mensajes = new MensajeServicioFalso { RespuestaConfirmacion = false };
        var vistaModelo = await CrearAsync(repositorio, mensajes: mensajes);
        vistaModelo.RemesaSeleccionada = vistaModelo.Remesas[0];

        await vistaModelo.EliminarCommand.ExecuteAsync();

        Assert.Equal(MensajesLotes.ConfirmarBaja(10), Assert.Single(mensajes.Confirmaciones).Mensaje);
        Assert.Null(repositorio.UltimaBaja);
        Assert.Empty(mensajes.Exitos);
        Assert.Empty(mensajes.Advertencias);
        Assert.Empty(mensajes.Errores);
        Assert.NotNull(vistaModelo.RemesaSeleccionada);
    }

    /// <summary>OBS-038: con la confirmación, la remesa se da de baja, se avisa y la consulta se refresca.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-003")]
    public async Task LaBajaConfirmadaDaDeBajaLaRemesaYRefrescaLaConsulta()
    {
        var repositorio = new LotesServicioPruebas.RepositorioLotesFalso { RemesaActual = Remesa() };
        var mensajes = new MensajeServicioFalso { RespuestaConfirmacion = true };
        var vistaModelo = await CrearAsync(repositorio, mensajes: mensajes);
        vistaModelo.RemesaSeleccionada = vistaModelo.Remesas[0];
        var consultasPrevias = repositorio.Consultas;

        await vistaModelo.EliminarCommand.ExecuteAsync();

        Assert.Single(mensajes.Confirmaciones);
        Assert.Equal((10, EstadoLote.Agotado), repositorio.UltimaBaja);
        Assert.Equal(MotivoBaja.Deterioro, repositorio.UltimoMovimiento?.Motivo);
        Assert.Equal(MensajesLotes.DadaDeBaja, Assert.Single(mensajes.Exitos).Mensaje);
        Assert.True(repositorio.Consultas > consultasPrevias);
    }

    /// <summary>OBS-038: con una devolución pendiente, la baja se rechaza antes de pedir la confirmación.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-003")]
    public async Task ConUnaDevolucionPendienteLaBajaSeRechazaSinPedirConfirmacion()
    {
        var repositorio = new LotesServicioPruebas.RepositorioLotesFalso { RemesaActual = Remesa(), TienePendiente = true };
        var mensajes = new MensajeServicioFalso();
        var vistaModelo = await CrearAsync(repositorio, mensajes: mensajes);
        vistaModelo.RemesaSeleccionada = vistaModelo.Remesas[0];

        await vistaModelo.EliminarCommand.ExecuteAsync();

        Assert.Empty(mensajes.Confirmaciones);
        Assert.Equal(MensajesLotes.DevolucionPendiente, Assert.Single(mensajes.Advertencias).Mensaje);
        Assert.Null(repositorio.UltimaBaja);
        Assert.Empty(mensajes.Exitos);
    }

    /// <summary>HAL-006 (DEC-097): «Limpiar» vuelve a la ficha de una remesa nueva.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-016")]
    public async Task LimpiarQuitaLaSeleccionYVuelveALaFichaEnBlanco()
    {
        var vistaModelo = await CrearAsync(new LotesServicioPruebas.RepositorioLotesFalso { RemesaActual = Remesa() });
        var medicamentoInicial = vistaModelo.MedicamentoFicha;
        vistaModelo.RemesaSeleccionada = vistaModelo.Remesas[0];

        vistaModelo.LimpiarCommand.Execute(null);

        Assert.Null(vistaModelo.RemesaSeleccionada);
        Assert.True(vistaModelo.EsNueva);
        Assert.Null(vistaModelo.IdLoteFicha);
        Assert.Equal(string.Empty, vistaModelo.NumeroLote);
        Assert.Null(vistaModelo.FechaVencimiento);
        Assert.Equal(string.Empty, vistaModelo.Stock);
        Assert.Same(medicamentoInicial, vistaModelo.MedicamentoFicha);
        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.False(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.False(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);
    }

    /// <summary>HAL-006 (DEC-097): «Limpiar» cancela la actualización sin guardar y libera el proveedor fijo (HAL-013).</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-016")]
    public async Task LimpiarDuranteLaEdicionLaCancelaSinGuardar()
    {
        var repositorio = new LotesServicioPruebas.RepositorioLotesFalso { RemesaActual = Remesa(), TieneDetalle = true };
        var mensajes = new MensajeServicioFalso();
        var vistaModelo = await CrearAsync(repositorio, mensajes: mensajes);
        vistaModelo.RemesaSeleccionada = vistaModelo.Remesas[0];
        await vistaModelo.ActualizarCommand.ExecuteAsync();
        vistaModelo.NumeroLote = "CAMBIO-SIN-GUARDAR";

        vistaModelo.LimpiarCommand.Execute(null);

        Assert.False(vistaModelo.EnEdicion);
        Assert.False(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.True(vistaModelo.PuedeCambiarProveedor);
        Assert.Equal(string.Empty, vistaModelo.NumeroLote);
        Assert.Null(repositorio.UltimaActualizacion);
        Assert.Empty(mensajes.Confirmaciones);
        Assert.Empty(mensajes.Exitos);
        Assert.Empty(mensajes.Advertencias);
        Assert.Empty(mensajes.Errores);
    }

    /// <summary>DEC-137: el lector escribe el código y Enter propone el medicamento, el tipo y la marca.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-002")]
    public async Task UnCodigoConocidoProponeMedicamentoTipoYMarca()
    {
        var inventario = InventarioConCodigos(segundoDisponible: true);
        var vistaModelo = await CrearAsync(new LotesServicioPruebas.RepositorioLotesFalso(), inventario: inventario);
        vistaModelo.MedicamentoFicha = vistaModelo.Medicamentos.Single(x => x.IdProducto == 1);
        vistaModelo.CodigoBarras = "222";

        await vistaModelo.BuscarCodigoCommand.ExecuteAsync();

        Assert.Equal(2, vistaModelo.MedicamentoFicha?.IdProducto);
        Assert.Equal("Comercial", vistaModelo.TipoFicha);
        Assert.Equal("Marca Sur", vistaModelo.Marca);
        Assert.Equal("Ibuprofeno 400 mg, comercial de Marca Sur.", vistaModelo.AvisoCodigo);

        vistaModelo.CodigoBarras = "333";
        Assert.Empty(vistaModelo.AvisoCodigo);
    }

    /// <summary>DEC-137: un código nuevo no cambia la ficha y se registra al crear la remesa.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-002")]
    public async Task UnCodigoNuevoSeAvisaYSeRegistraConLaRemesa()
    {
        var repositorio = new LotesServicioPruebas.RepositorioLotesFalso();
        var inventario = InventarioConCodigos();
        var mensajes = new MensajeServicioFalso();
        var vistaModelo = await CrearAsync(repositorio, mensajes: mensajes, inventario: inventario);
        vistaModelo.CodigoBarras = "999";

        await vistaModelo.BuscarCodigoCommand.ExecuteAsync();

        Assert.Equal(MensajesLotes.CodigoNuevo, vistaModelo.AvisoCodigo);
        Assert.Null(vistaModelo.TipoFicha);

        vistaModelo.NumeroLote = "PAR-137";
        vistaModelo.FechaVencimiento = Hoy.AddMonths(6).ToDateTime(TimeOnly.MinValue);
        vistaModelo.FechaIngreso = Hoy.ToDateTime(TimeOnly.MinValue);
        vistaModelo.Stock = "10";
        vistaModelo.PrecioUnidad = "2.50";
        await vistaModelo.CrearCommand.ExecuteAsync();
        Assert.Equal(ReglaTipoYMarca.TipoObligatorio, Assert.Single(mensajes.Advertencias).Mensaje);
        Assert.Null(repositorio.UltimaCreacion);

        vistaModelo.TipoFicha = "Genérico";
        await vistaModelo.CrearCommand.ExecuteAsync();

        Assert.Equal(MensajesLotes.Registrada, Assert.Single(mensajes.Exitos).Mensaje);
        Assert.Equal(TipoMedicamento.Generico, repositorio.UltimaCreacion!.Tipo);
        Assert.Equal(("999", 1, TipoMedicamento.Generico, null), inventario.UltimoCodigo);
        Assert.Empty(vistaModelo.CodigoBarras);
        Assert.Null(vistaModelo.TipoFicha);
    }

    /// <summary>DEC-137: el código de un medicamento descontinuado se avisa y no propone nada.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-002")]
    public async Task ElCodigoDeUnDescontinuadoSeAvisaYNoCambiaLaFicha()
    {
        var mensajes = new MensajeServicioFalso();
        var vistaModelo = await CrearAsync(
            new LotesServicioPruebas.RepositorioLotesFalso(), mensajes: mensajes, inventario: InventarioConCodigos());
        vistaModelo.CodigoBarras = "222";

        await vistaModelo.BuscarCodigoCommand.ExecuteAsync();

        Assert.Contains("descontinuado", Assert.Single(mensajes.Advertencias).Mensaje);
        Assert.Equal(1, vistaModelo.MedicamentoFicha?.IdProducto);
        Assert.Null(vistaModelo.TipoFicha);
        Assert.Empty(vistaModelo.Marca);
    }

    /// <summary>El medicamento de una remesa registrada no cambia (ESP-0043), así que un código de otro se rechaza.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-002")]
    public async Task AlActualizarSoloSePropongaUnCodigoDelMismoMedicamento()
    {
        var mensajes = new MensajeServicioFalso();
        var vistaModelo = await CrearAsync(
            new LotesServicioPruebas.RepositorioLotesFalso { RemesaActual = Remesa() },
            mensajes: mensajes,
            inventario: InventarioConCodigos(segundoDisponible: true));
        vistaModelo.RemesaSeleccionada = vistaModelo.Remesas[0];
        Assert.False(vistaModelo.BuscarCodigoCommand.CanExecute(null));
        await vistaModelo.ActualizarCommand.ExecuteAsync();

        vistaModelo.CodigoBarras = "222";
        await vistaModelo.BuscarCodigoCommand.ExecuteAsync();

        Assert.Contains("ya pertenece a Ibuprofeno 400 mg", Assert.Single(mensajes.Advertencias).Mensaje);
        Assert.Equal("Genérico", vistaModelo.TipoFicha);

        vistaModelo.CodigoBarras = "111";
        await vistaModelo.BuscarCodigoCommand.ExecuteAsync();

        Assert.Equal(1, vistaModelo.MedicamentoFicha?.IdProducto);
        Assert.Equal(("Comercial", "Marca Andina"), (vistaModelo.TipoFicha, vistaModelo.Marca));
    }

    /// <summary>DEC-137: se ofrecen las marcas ya usadas en el medicamento y lo escrito se conserva al cambiarlo.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-002")]
    public async Task LasMarcasSonLasDelMedicamentoElegido()
    {
        var repositorio = new LotesServicioPruebas.RepositorioLotesFalso();
        repositorio.Marcas[1] = new[] { "Marca Andina", "Marca Norte" };
        var vistaModelo = await CrearAsync(
            repositorio, inventario: new LotesServicioPruebas.InventarioFalso(segundoDisponible: true));

        vistaModelo.MedicamentoFicha = vistaModelo.Medicamentos.Single(x => x.IdProducto == 1);
        Assert.Equal(new[] { "Marca Andina", "Marca Norte" }, vistaModelo.Marcas);

        vistaModelo.Marca = "Marca Nueva";
        vistaModelo.MedicamentoFicha = vistaModelo.Medicamentos.Single(x => x.IdProducto == 2);
        Assert.Empty(vistaModelo.Marcas);
        Assert.Equal("Marca Nueva", vistaModelo.Marca);
    }

    /// <summary>HAL-078: en una remesa nueva se propone el proveedor habitual del medicamento elegido (ESP-0041).</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-002")]
    public async Task AlElegirOtroMedicamentoSeProponeSuProveedorHabitual()
    {
        var repositorio = new LotesServicioPruebas.RepositorioLotesFalso();
        var vistaModelo = await CrearAsync(repositorio, inventario: InventarioConCodigos(true, idProveedorSegundo: 2));

        // La lista va por nombre: la ficha abre en Ibuprofeno, con su proveedor.
        Assert.Equal(2, vistaModelo.ProveedorFicha?.IdProveedor);
        Elegir(vistaModelo, medicamento: 1);
        Assert.Equal(1, vistaModelo.ProveedorFicha?.IdProveedor);

        Elegir(vistaModelo, medicamento: 2);
        Assert.Equal(2, vistaModelo.ProveedorFicha?.IdProveedor);

        // Lo elegido a mano era para el medicamento anterior.
        vistaModelo.ProveedorFicha = vistaModelo.Proveedores.Single(x => x.IdProveedor == 2);
        Elegir(vistaModelo, medicamento: 1);
        Assert.Equal(1, vistaModelo.ProveedorFicha?.IdProveedor);

        // El propuesto se puede cambiar antes de registrar.
        Elegir(vistaModelo, medicamento: 2);
        vistaModelo.ProveedorFicha = vistaModelo.Proveedores.Single(x => x.IdProveedor == 1);
        CompletarRemesa(vistaModelo);
        await vistaModelo.CrearCommand.ExecuteAsync();
        Assert.Equal(1, repositorio.UltimaCreacion?.IdProveedor);
    }

    /// <summary>HAL-078: igual cuando el medicamento lo propone el código de barras (DEC-137).</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-002")]
    public async Task ElCodigoDeBarrasProponeElProveedorSoloSiCambiaElMedicamento()
    {
        var vistaModelo = await CrearAsync(
            new LotesServicioPruebas.RepositorioLotesFalso(),
            inventario: InventarioConCodigos(true, idProveedorSegundo: 2));
        Elegir(vistaModelo, medicamento: 1);
        vistaModelo.ProveedorFicha = vistaModelo.Proveedores.Single(x => x.IdProveedor == 1);
        vistaModelo.CodigoBarras = "222";

        await vistaModelo.BuscarCodigoCommand.ExecuteAsync();
        Assert.Equal(2, vistaModelo.ProveedorFicha?.IdProveedor);

        vistaModelo.ProveedorFicha = vistaModelo.Proveedores.Single(x => x.IdProveedor == 1);
        await vistaModelo.BuscarCodigoCommand.ExecuteAsync();
        Assert.Equal(1, vistaModelo.ProveedorFicha?.IdProveedor);
    }

    /// <summary>Con el proveedor habitual dado de baja no se propone otro: hay que elegirlo.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-002")]
    public async Task ConElProveedorHabitualDadoDeBajaElComboQuedaVacio()
    {
        var repositorio = new LotesServicioPruebas.RepositorioLotesFalso();
        var mensajes = new MensajeServicioFalso();
        var vistaModelo = await CrearAsync(
            repositorio, mensajes: mensajes, inventario: InventarioConCodigos(true, idProveedorSegundo: 3));

        Elegir(vistaModelo, medicamento: 1);
        Assert.Equal(1, vistaModelo.ProveedorFicha?.IdProveedor);
        Elegir(vistaModelo, medicamento: 2);
        Assert.Null(vistaModelo.ProveedorFicha);

        CompletarRemesa(vistaModelo);
        await vistaModelo.CrearCommand.ExecuteAsync();
        Assert.Equal(MensajesLotes.ProveedorObligatorio, Assert.Single(mensajes.Advertencias).Mensaje);
        Assert.Null(repositorio.UltimaCreacion);
    }

    /// <summary>La ficha en blanco sigue la misma regla, también tras «Limpiar».</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-002")]
    public async Task LaFichaEnBlancoNoProponeOtroProveedorQueElHabitual()
    {
        var vistaModelo = await CrearAsync(
            new LotesServicioPruebas.RepositorioLotesFalso(),
            inventario: InventarioConCodigos(idProveedorPrimero: 3));
        Assert.Null(vistaModelo.ProveedorFicha);

        vistaModelo.ProveedorFicha = vistaModelo.Proveedores[0];
        vistaModelo.LimpiarCommand.Execute(null);

        Assert.Null(vistaModelo.ProveedorFicha);
    }

    /// <summary>La propuesta no pisa el proveedor de una remesa registrada, aunque no sea el habitual.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-002")]
    public async Task UnaRemesaRegistradaConservaSuProveedorYSinSeleccionSeVuelveAProponer()
    {
        // El habitual del medicamento 1 es el proveedor 2; la remesa es del 1.
        var vistaModelo = await CrearAsync(
            new LotesServicioPruebas.RepositorioLotesFalso { RemesaActual = Remesa() },
            inventario: InventarioConCodigos(true, idProveedorPrimero: 2, idProveedorSegundo: 2));

        vistaModelo.RemesaSeleccionada = vistaModelo.Remesas[0];
        Assert.Equal(1, vistaModelo.ProveedorFicha?.IdProveedor);
        await vistaModelo.ActualizarCommand.ExecuteAsync();
        Assert.Equal(1, vistaModelo.ProveedorFicha?.IdProveedor);

        // «Buscar» quita la selección y la ficha vuelve a ser de una remesa nueva.
        await vistaModelo.BuscarCommand.ExecuteAsync();
        Elegir(vistaModelo, medicamento: 1);
        Assert.Equal(2, vistaModelo.ProveedorFicha?.IdProveedor);
    }

    /// <summary>OBS-063: si «Buscar» quita la selección, la ficha queda como después de «Limpiar».</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [Trait("Especificacion", "ESP-0042")]
    [Trait("Tecnica", "T-002")]
    public async Task BuscarConUnaRemesaSeleccionadaVaciaLaFichaYConservaLaConsulta(bool editando)
    {
        var repositorio = new LotesServicioPruebas.RepositorioLotesFalso { RemesaActual = Remesa() };
        var vistaModelo = await CrearAsync(repositorio);
        var medicamentoInicial = vistaModelo.MedicamentoFicha;
        vistaModelo.NumeroLoteFiltro = "PAR";
        vistaModelo.EstadoFiltro = "Disponible";
        vistaModelo.RemesaSeleccionada = vistaModelo.Remesas[0];

        if (editando)
        {
            await vistaModelo.ActualizarCommand.ExecuteAsync();
            vistaModelo.NumeroLote = "CAMBIO-SIN-GUARDAR";
        }

        await vistaModelo.BuscarCommand.ExecuteAsync();

        Assert.Null(vistaModelo.RemesaSeleccionada);
        Assert.False(vistaModelo.EnEdicion);
        Assert.Null(vistaModelo.IdLoteFicha);
        Assert.Same(medicamentoInicial, vistaModelo.MedicamentoFicha);
        Assert.Equal(1, vistaModelo.ProveedorFicha?.IdProveedor);
        Assert.Equal(string.Empty, vistaModelo.NumeroLote);
        Assert.Null(vistaModelo.FechaVencimiento);
        Assert.Equal(string.Empty, vistaModelo.Stock);
        Assert.Equal(DateTime.Today, vistaModelo.FechaIngreso);
        Assert.Null(vistaModelo.TipoFicha);
        Assert.Empty(vistaModelo.Marca);
        Assert.Equal("Disponible", vistaModelo.EstadoFicha);
        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.Null(repositorio.UltimaActualizacion);

        Assert.Single(vistaModelo.Remesas);
        Assert.Equal("PAR", vistaModelo.NumeroLoteFiltro);
        Assert.Equal("Disponible", vistaModelo.EstadoFiltro);
    }

    /// <summary>Lo que se está escribiendo en una remesa nueva no se pierde al buscar.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0042")]
    [Trait("Tecnica", "T-002")]
    public async Task SinSeleccionBuscarNoBorraLoEscritoEnLaFicha()
    {
        var vistaModelo = await CrearAsync(new LotesServicioPruebas.RepositorioLotesFalso { RemesaActual = Remesa() });
        CompletarRemesa(vistaModelo);
        vistaModelo.ProveedorFicha = vistaModelo.Proveedores.Single(x => x.IdProveedor == 2);

        await vistaModelo.BuscarCommand.ExecuteAsync();

        Assert.Equal("NUE-001", vistaModelo.NumeroLote);
        Assert.Equal("10", vistaModelo.Stock);
        Assert.Equal("Genérico", vistaModelo.TipoFicha);
        Assert.Equal(Hoy.AddMonths(6).ToDateTime(TimeOnly.MinValue), vistaModelo.FechaVencimiento);
        Assert.Equal(2, vistaModelo.ProveedorFicha?.IdProveedor);
    }

    // =============================
    // Precios, costo y remesa repetida (DEC-135)
    // =============================

    [Theory]
    [InlineData("", "", "", "", "", MensajesLotes.PrecioUnidadObligatorio)]
    [InlineData("abc", "", "", "", "", MensajesLotes.PrecioInvalido)]
    [InlineData("2.555", "", "", "", "", MensajesLotes.PrecioInvalido)]
    [InlineData("2.50", "20", "", "", "", MensajesLotes.BlisterIncompleto)]
    [InlineData("2.50", "20", "1", "", "", MensajesLotes.UnidadesBlisterInvalidas)]
    [InlineData("2.50", "20", "diez", "", "", MensajesLotes.UnidadesBlisterInvalidas)]
    [InlineData("2.50", "", "", "abc", "", MensajesLotes.CostoInvalido)]
    [InlineData("2.50", "", "", "", "300", MensajesLotes.CostoIncompleto)]
    [InlineData("2.50", "", "", "60", "0", MensajesLotes.UnidadesCompradasInvalidas)]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    public async Task UnPrecioOUnCostoMalEscritoSeAvisaYNoSeRegistra(
        string unidad, string blister, string enBlister, string pagado, string compradas, string mensaje)
    {
        var repositorio = new LotesServicioPruebas.RepositorioLotesFalso();
        var mensajes = new MensajeServicioFalso();
        var vistaModelo = await CrearAsync(repositorio, mensajes: mensajes);
        CompletarRemesa(vistaModelo);
        (vistaModelo.PrecioUnidad, vistaModelo.PrecioBlister, vistaModelo.UnidadesBlister) = (unidad, blister, enBlister);
        (vistaModelo.CostoPagado, vistaModelo.UnidadesCompradas) = (pagado, compradas);

        await vistaModelo.CrearCommand.ExecuteAsync();

        Assert.Equal(mensaje, Assert.Single(mensajes.Advertencias).Mensaje);
        Assert.Null(repositorio.UltimaCreacion);
        Assert.Equal("NUE-001", vistaModelo.NumeroLote);
    }

    /// <summary>HAL-051: los montos se leen con punto o con coma decimal (DEC-101). El costo se guarda por unidad.</summary>
    [Theory]
    [InlineData("5.50", "3.80")]
    [InlineData("5,50", "3,80")]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-002")]
    public async Task LaFichaRegistraLosPreciosLasPresentacionesYElCosto(string blister, string pagado)
    {
        var repositorio = new LotesServicioPruebas.RepositorioLotesFalso();
        var vistaModelo = await CrearAsync(repositorio);
        CompletarRemesa(vistaModelo);
        (vistaModelo.PrecioBlister, vistaModelo.UnidadesBlister) = (blister, "14");
        (vistaModelo.CostoPagado, vistaModelo.UnidadesCompradas) = (pagado, "30");

        await vistaModelo.CrearCommand.ExecuteAsync();

        Assert.Equal(new PreciosRemesa(2.50m, 5.50m, 14), repositorio.UltimaCreacion!.Precios);
        Assert.Equal(0.1267m, repositorio.UltimaCreacion.CostoUnitario);
        Assert.Equal(string.Empty, vistaModelo.PrecioUnidad + vistaModelo.PrecioBlister + vistaModelo.CostoPagado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-002")]
    public async Task LaFichaMuestraLosPreciosYElCostoYAlGuardarSinCostoLoConserva()
    {
        var repositorio = new LotesServicioPruebas.RepositorioLotesFalso
        {
            RemesaActual = Remesa(precios: new PreciosRemesa(2.5m, PrecioCaja: 70, UnidadesCaja: 30), costo: 0.1567m),
        };
        var vistaModelo = await CrearAsync(repositorio);
        Assert.Equal("Sin costo registrado", vistaModelo.CostoUnitario);

        vistaModelo.RemesaSeleccionada = vistaModelo.Remesas[0];

        Assert.Equal(
            ("2.50", "", "", "70.00", "30"),
            (vistaModelo.PrecioUnidad, vistaModelo.PrecioBlister, vistaModelo.UnidadesBlister, vistaModelo.PrecioCaja, vistaModelo.UnidadesCaja));
        Assert.Equal(("S/ 0.1567 por unidad", "", ""), (vistaModelo.CostoUnitario, vistaModelo.CostoPagado, vistaModelo.UnidadesCompradas));

        await vistaModelo.ActualizarCommand.ExecuteAsync();
        (vistaModelo.PrecioCaja, vistaModelo.UnidadesCaja) = ("", "");
        await vistaModelo.ConfirmarActualizacionCommand.ExecuteAsync();

        var guardada = repositorio.UltimaActualizacion!.Value.Remesa;
        Assert.Equal((new PreciosRemesa(2.5m), 0.1567m), (guardada.Precios, guardada.CostoUnitario));
        Assert.Equal("Sin costo registrado", vistaModelo.CostoUnitario);
    }

    /// <summary>Un código conocido propone los precios solo en una remesa nueva, y nunca el costo.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-002")]
    public async Task UnCodigoConocidoProponeLosPreciosDeLaUltimaRemesaDeEsaMarca()
    {
        var repositorio = new LotesServicioPruebas.RepositorioLotesFalso
        {
            RemesaActual = Remesa(),
            UltimosPreciosRegistrados = new PreciosRemesa(0.6m, 5.5m, 10),
        };
        var vistaModelo = await CrearAsync(repositorio, inventario: InventarioConCodigos());
        vistaModelo.CodigoBarras = "111";

        await vistaModelo.BuscarCodigoCommand.ExecuteAsync();

        Assert.Equal((1, TipoMedicamento.Comercial, "Marca Andina"), repositorio.PreciosPedidos);
        Assert.Equal(
            ("0.60", "5.50", "10", "", ""),
            (vistaModelo.PrecioUnidad, vistaModelo.PrecioBlister, vistaModelo.UnidadesBlister, vistaModelo.PrecioCaja, vistaModelo.CostoPagado));

        vistaModelo.RemesaSeleccionada = vistaModelo.Remesas[0];
        await vistaModelo.ActualizarCommand.ExecuteAsync();
        vistaModelo.CodigoBarras = "111";
        await vistaModelo.BuscarCodigoCommand.ExecuteAsync();

        Assert.Equal(("Marca Andina", "2.50"), (vistaModelo.Marca, vistaModelo.PrecioUnidad));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-002")]
    public async Task UnaRemesaRepetidaPideConfirmarLaSuma(bool acepta)
    {
        var mensajes = new MensajeServicioFalso { RespuestaConfirmacion = acepta };
        var repositorio = new LotesServicioPruebas.RepositorioLotesFalso
        {
            Repetida = Remesa(EstadoLote.BloqueadoPorDevolucion, new PreciosRemesa(2m, 18m, 10)),
        };
        var vistaModelo = await CrearAsync(repositorio, mensajes: mensajes);
        CompletarRemesa(vistaModelo);
        vistaModelo.ProveedorFicha = vistaModelo.Proveedores.Single(x => x.IdProveedor == 2);
        (vistaModelo.PrecioCaja, vistaModelo.UnidadesCaja) = ("60", "30");

        await vistaModelo.CrearCommand.ExecuteAsync();

        var (modulo, titulo, mensaje) = Assert.Single(mensajes.Confirmaciones);
        Assert.Equal(("LOT", MensajesLotes.TituloSuma, "SUMA"), (modulo, titulo, Assert.Single(mensajes.Acciones)));
        Assert.Contains("Tiene 10 unidades y se le sumarán 10: quedará con 20.", mensaje);
        Assert.Contains("Unidad a S/ 2.00 pasa a Unidad a S/ 2.50", mensaje);
        Assert.Contains("Caja de 30 a S/ 60.00, que antes no se vendía así", mensaje);
        Assert.DoesNotContain("Blíster", mensaje);
        Assert.Contains("Conserva su proveedor, Drogueria Andina SAC", mensaje);
        Assert.Contains("seguirá bloqueada", mensaje);

        Assert.Null(repositorio.UltimaCreacion);
        if (acepta)
        {
            Assert.Equal(20, repositorio.UltimaSuma?.Stock);
            Assert.Equal(MensajesLotes.Sumada, Assert.Single(mensajes.Exitos).Mensaje);
            Assert.Empty(vistaModelo.NumeroLote);
        }
        else
        {
            Assert.Null(repositorio.UltimaSuma);
            Assert.Empty(mensajes.Exitos);
            Assert.Equal(("NUE-001", "60"), (vistaModelo.NumeroLote, vistaModelo.PrecioCaja));
        }
    }

    private static void Elegir(LotesViewModel vistaModelo, int medicamento) =>
        vistaModelo.MedicamentoFicha = vistaModelo.Medicamentos.Single(x => x.IdProducto == medicamento);

    private static void CompletarRemesa(LotesViewModel vistaModelo)
    {
        vistaModelo.NumeroLote = "NUE-001";
        vistaModelo.FechaVencimiento = Hoy.AddMonths(6).ToDateTime(TimeOnly.MinValue);
        vistaModelo.FechaIngreso = Hoy.ToDateTime(TimeOnly.MinValue);
        vistaModelo.Stock = "10";
        vistaModelo.TipoFicha = "Genérico";
        vistaModelo.PrecioUnidad = "2.50";
    }

    private static LotesServicioPruebas.InventarioFalso InventarioConCodigos(
        bool segundoDisponible = false, int idProveedorPrimero = 1, int idProveedorSegundo = 1)
    {
        var inventario = new LotesServicioPruebas.InventarioFalso(
            segundoDisponible, idProveedorPrimero, idProveedorSegundo);
        inventario.Codigos.Add(new CodigoBarrasDto
        {
            Codigo = "111", IdProducto = 1, NombreMedicamento = "Paracetamol 500 mg",
            Tipo = TipoMedicamento.Comercial, Marca = "Marca Andina",
        });
        inventario.Codigos.Add(new CodigoBarrasDto
        {
            Codigo = "222", IdProducto = 2, NombreMedicamento = "Ibuprofeno 400 mg",
            Tipo = TipoMedicamento.Comercial, Marca = "Marca Sur",
        });
        return inventario;
    }

    /// <summary>OBS-066: si la pantalla se abrió sin base, «Buscar» recarga también las listas cuando la base vuelve.</summary>
    [Fact]
    [Trait("Especificacion", "RNF-0009")]
    [Trait("Tecnica", "T-002")]
    public async Task BuscarRecargaLasListasSiFallaronAlAbrir()
    {
        var proveedores = new LotesServicioPruebas.ProveedoresFalso { Falla = true };
        var sesion = new SesionSimulada(Rol.Administrador);
        var servicio = new LotesServicio(
            new LotesServicioPruebas.RepositorioLotesFalso { RemesaActual = Remesa() },
            new LotesServicioPruebas.InventarioFalso(),
            proveedores,
            new UsuariosSimulado(),
            sesion,
            new RelojFijo(Hoy));
        var vistaModelo = new LotesViewModel(servicio, new MensajeServicioFalso(), sesion);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        Assert.Empty(vistaModelo.Proveedores);
        vistaModelo.EstadoFiltro = "Disponible";

        await vistaModelo.BuscarCommand.ExecuteAsync();
        Assert.StartsWith("No se pudieron cargar las listas de la ficha.", vistaModelo.Mensaje);

        proveedores.Falla = false;
        await vistaModelo.BuscarCommand.ExecuteAsync();

        Assert.Equal(2, vistaModelo.Proveedores.Count);
        Assert.NotEmpty(vistaModelo.Medicamentos);
        Assert.NotNull(vistaModelo.MedicamentoFicha);
        Assert.Equal("Disponible", vistaModelo.EstadoFiltro);
        Assert.Equal("Remesas encontradas: 1.", vistaModelo.Mensaje);
    }

    private static async Task<LotesViewModel> CrearAsync(
        LotesServicioPruebas.RepositorioLotesFalso repositorio,
        Rol rol = Rol.Administrador,
        MensajeServicioFalso? mensajes = null,
        LotesServicioPruebas.InventarioFalso? inventario = null)
    {
        var sesion = new SesionSimulada(rol);
        var servicio = new LotesServicio(
            repositorio,
            inventario ?? new LotesServicioPruebas.InventarioFalso(),
            new LotesServicioPruebas.ProveedoresFalso(),
            new UsuariosSimulado(),
            sesion,
            new RelojFijo(Hoy));
        var vistaModelo = new LotesViewModel(servicio, mensajes ?? new MensajeServicioFalso(), sesion);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        return vistaModelo;
    }

    private static RemesaConsulta Remesa(
        EstadoLote estado = EstadoLote.Disponible, PreciosRemesa? precios = null, decimal? costo = null) =>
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
            Precios = precios ?? new PreciosRemesa(2.50m),
            CostoUnitario = costo,
        };
}
