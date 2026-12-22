using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Pruebas.PRV;
using FarmasilApp.VistaModelo.PRV;

namespace FarmasilApp.Pruebas.VistaModelo;

public class ProveedoresViewModelPruebas
{
    private static ProveedoresViewModel Crear(
        RepositorioDeProveedoresFalso repositorio,
        MensajeServicioFalso? mensajes = null,
        Rol rol = Rol.Administrador)
    {
        var sesion = new SesionSimulada(rol);
        return new(
            new ProveedoresServicio(repositorio, sesion),
            mensajes ?? new MensajeServicioFalso(),
            sesion);
    }

    // =============================
    // ESP-0038: Consulta (existentes actualizados)
    // =============================

    [Fact]
    [Trait("Especificacion", "ESP-0038")]
    [Trait("Tecnica", "T-002")]
    public async Task AlInicializarEstadosEsTodosActivoInactivoYElSeleccionadoEsTodos()
    {
        var repositorio = new RepositorioDeProveedoresFalso();
        var vistaModelo = Crear(repositorio);

        await vistaModelo.InicializarCommand.ExecuteAsync();

        Assert.Equal(new[] { "Todos", "Activo", "Inactivo" }, vistaModelo.Estados);
        Assert.Equal("Todos", vistaModelo.EstadoSeleccionado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0038")]
    [Trait("Tecnica", "T-001")]
    public async Task ConTodosSeleccionadoLaConsultaLlegaSinFiltroDeEstado()
    {
        var repositorio = new RepositorioDeProveedoresFalso();
        var vistaModelo = Crear(repositorio);
        await vistaModelo.InicializarCommand.ExecuteAsync();

        vistaModelo.EstadoSeleccionado = "Todos";
        await vistaModelo.BuscarCommand.ExecuteAsync();

        Assert.NotNull(repositorio.UltimaConsulta);
        Assert.Null(repositorio.UltimaConsulta.Value.Estado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0038")]
    [Trait("Tecnica", "T-001")]
    public async Task AlElegirActivoLaConsultaLlegaConActivo()
    {
        var repositorio = new RepositorioDeProveedoresFalso();
        var vistaModelo = Crear(repositorio);
        await vistaModelo.InicializarCommand.ExecuteAsync();

        vistaModelo.EstadoSeleccionado = "Activo";
        await vistaModelo.BuscarCommand.ExecuteAsync();

        Assert.NotNull(repositorio.UltimaConsulta);
        Assert.Equal("Activo", repositorio.UltimaConsulta.Value.Estado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0038")]
    [Trait("Tecnica", "T-002")]
    public async Task ConsultaConResultadosLlenaProveedoresYMuestraMensaje()
    {
        var repositorio = new RepositorioDeProveedoresFalso();
        repositorio.Resultados.Add(new ProveedorConsulta
        {
            IdProveedor = 1,
            Ruc = "20100070970",
            RazonSocial = "Drogueria Andina SAC",
            Telefono = "054223344",
            Estado = "Activo"
        });
        repositorio.Resultados.Add(new ProveedorConsulta
        {
            IdProveedor = 2,
            Ruc = "20200080980",
            RazonSocial = "Laboratorios del Sur SAC",
            Telefono = null,
            Estado = "Activo"
        });
        var vistaModelo = Crear(repositorio);

        await vistaModelo.InicializarCommand.ExecuteAsync();

        Assert.Equal(2, vistaModelo.Proveedores.Count);
        Assert.Equal("Proveedores encontrados: 2.", vistaModelo.Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0038")]
    [Trait("Tecnica", "T-001")]
    public async Task ConsultaSinResultadosDejaProveedoresVacioYMuestraMensaje()
    {
        var repositorio = new RepositorioDeProveedoresFalso();
        var vistaModelo = Crear(repositorio);

        await vistaModelo.InicializarCommand.ExecuteAsync();

        Assert.Empty(vistaModelo.Proveedores);
        Assert.Equal("No se encontraron proveedores.", vistaModelo.Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0038")]
    [Trait("Tecnica", "T-002")]
    public async Task SiElRepositorioFallaProveedoresQuedaVacioYMuestraMensajeDeError()
    {
        var repositorio = new RepositorioDeProveedoresFalso { FallaAlConsultar = true };
        var vistaModelo = Crear(repositorio);

        await vistaModelo.InicializarCommand.ExecuteAsync();

        Assert.Empty(vistaModelo.Proveedores);
        Assert.Equal(MensajesProveedores.ErrorConsulta, vistaModelo.Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0038")]
    [Trait("Tecnica", "T-002")]
    public async Task SeleccionarProveedorCargaLaFichaYDespuesDeConsultaVuelveANulo()
    {
        var repositorio = new RepositorioDeProveedoresFalso();
        var proveedor = new ProveedorConsulta
        {
            IdProveedor = 1,
            Ruc = "20100070970",
            RazonSocial = "Drogueria Andina SAC",
            Telefono = "054223344",
            Estado = "Activo"
        };
        repositorio.Resultados.Add(proveedor);
        var vistaModelo = Crear(repositorio);
        await vistaModelo.InicializarCommand.ExecuteAsync();

        vistaModelo.ProveedorSeleccionado = vistaModelo.Proveedores[0];

        Assert.NotNull(vistaModelo.ProveedorSeleccionado);
        Assert.Equal("Drogueria Andina SAC", vistaModelo.ProveedorSeleccionado.RazonSocial);
        Assert.Equal("20100070970", vistaModelo.Ruc);
        Assert.Equal("Drogueria Andina SAC", vistaModelo.RazonSocial);

        await vistaModelo.BuscarCommand.ExecuteAsync();

        Assert.Null(vistaModelo.ProveedorSeleccionado);
    }

    // =============================
    // ESP-0037: Crear
    // =============================

    [Fact]
    [Trait("Especificacion", "ESP-0037")]
    [Trait("Tecnica", "T-001")]
    public async Task CrearConDatosValidosMuestraMensajeDeExito()
    {
        var repositorio = new RepositorioDeProveedoresFalso { IdProveedorADevolver = 5 };
        var mensajes = new MensajeServicioFalso();
        var vistaModelo = Crear(repositorio, mensajes);

        vistaModelo.Ruc = "20100070970";
        vistaModelo.RazonSocial = "Drogueria Andina SAC";
        vistaModelo.Telefono = "054223344";

        await vistaModelo.CrearCommand.ExecuteAsync();

        Assert.Single(mensajes.Exitos);
        Assert.Equal(MensajesProveedores.Titulo, mensajes.Exitos[0].Titulo);
        Assert.Equal(MensajesProveedores.ProveedorRegistrado, mensajes.Exitos[0].Mensaje);
        Assert.Null(vistaModelo.IdProveedorFicha);
        Assert.Equal(string.Empty, vistaModelo.Ruc);
        Assert.Equal("Activo", vistaModelo.EstadoFicha);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0037")]
    [Trait("Tecnica", "T-002")]
    public async Task CrearConRucInvalidoMuestraUnAviso()
    {
        var repositorio = new RepositorioDeProveedoresFalso();
        var mensajes = new MensajeServicioFalso();
        var vistaModelo = Crear(repositorio, mensajes);

        vistaModelo.Ruc = "12345";
        vistaModelo.RazonSocial = "Drogueria SAC";

        await vistaModelo.CrearCommand.ExecuteAsync();

        Assert.Single(mensajes.Advertencias);
        Assert.Equal(MensajesProveedores.RucInvalido, mensajes.Advertencias[0].Mensaje);
        Assert.Null(repositorio.UltimoCreado);
    }

    // =============================
    // ESP-0039: Actualizar
    // =============================

    [Fact]
    [Trait("Especificacion", "ESP-0039")]
    [Trait("Tecnica", "T-001")]
    public async Task ConfirmarActualizacionConDatosValidosMuestraMensajeDeExito()
    {
        var repositorio = new RepositorioDeProveedoresFalso();
        repositorio.Resultados.Add(new ProveedorConsulta
        {
            IdProveedor = 1,
            Ruc = "20100070970",
            RazonSocial = "Drogueria Andina SAC",
            Telefono = "054223344",
            Estado = "Activo"
        });
        var mensajes = new MensajeServicioFalso();
        var vistaModelo = Crear(repositorio, mensajes);
        await vistaModelo.InicializarCommand.ExecuteAsync();

        // Seleccionar y editar
        vistaModelo.ProveedorSeleccionado = vistaModelo.Proveedores[0];
        vistaModelo.RazonSocial = "Drogueria Andina SAC Actualizada";

        // Forzar EnEdicion
        vistaModelo.ActualizarCommand.Execute(null);

        await vistaModelo.ConfirmarActualizacionCommand.ExecuteAsync();

        Assert.Single(mensajes.Exitos);
        Assert.Equal(MensajesProveedores.ProveedorActualizado, mensajes.Exitos[0].Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0037")]
    [Trait("Tecnica", "T-006")]
    public async Task CrearConEstadoInactivoDeLaFichaLoEnviaAlRepositorio()
    {
        var repositorio = new RepositorioDeProveedoresFalso();
        var vistaModelo = Crear(repositorio);

        vistaModelo.Ruc = "20100070970";
        vistaModelo.RazonSocial = "Drogueria Andina SAC";
        vistaModelo.EstadoFicha = "Inactivo";

        await vistaModelo.CrearCommand.ExecuteAsync();

        Assert.Equal("Inactivo", repositorio.UltimoCreado!.Estado);
        Assert.Equal("Activo", vistaModelo.EstadoFicha);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0037")]
    [Trait("Tecnica", "T-002")]
    public void LaFichaNuevaOfreceActivoEInactivoYEmpiezaEnActivo()
    {
        var vistaModelo = Crear(new RepositorioDeProveedoresFalso());

        Assert.Equal(new[] { "Activo", "Inactivo" }, vistaModelo.EstadosFicha);
        Assert.Equal("Activo", vistaModelo.EstadoFicha);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0039")]
    [Trait("Tecnica", "T-007")]
    public async Task ConfirmarActualizacionConEstadoCambiadoLoEnviaAlRepositorio()
    {
        var repositorio = new RepositorioDeProveedoresFalso();
        repositorio.Resultados.Add(new ProveedorConsulta
        {
            IdProveedor = 1,
            Ruc = "20100070970",
            RazonSocial = "Drogueria Andina SAC",
            Telefono = "054223344",
            Estado = "Activo"
        });
        var vistaModelo = Crear(repositorio);
        await vistaModelo.InicializarCommand.ExecuteAsync();

        vistaModelo.ProveedorSeleccionado = vistaModelo.Proveedores[0];
        vistaModelo.ActualizarCommand.Execute(null);
        vistaModelo.EstadoFicha = "Inactivo";

        await vistaModelo.ConfirmarActualizacionCommand.ExecuteAsync();

        Assert.Equal(1, repositorio.UltimaActualizacion!.Value.IdProveedor);
        Assert.Equal("Inactivo", repositorio.UltimaActualizacion.Value.Proveedor.Estado);
    }

    // =============================
    // ESP-0040: Baja
    // =============================

    [Fact]
    [Trait("Especificacion", "ESP-0040")]
    [Trait("Tecnica", "T-001")]
    public async Task DarDeBajaConConfirmacionMuestraMensajeDeExito()
    {
        var repositorio = new RepositorioDeProveedoresFalso
        {
            OrdenesDevPendientes = false,
            ResultadoBajaADevolver = ResultadoBajaProveedor.Eliminado
        };
        repositorio.Resultados.Add(new ProveedorConsulta
        {
            IdProveedor = 1,
            Ruc = "20100070970",
            RazonSocial = "Drogueria Andina SAC",
            Telefono = "054223344",
            Estado = "Activo"
        });
        var mensajes = new MensajeServicioFalso { RespuestaConfirmacion = true };
        var vistaModelo = Crear(repositorio, mensajes);
        await vistaModelo.InicializarCommand.ExecuteAsync();

        vistaModelo.ProveedorSeleccionado = vistaModelo.Proveedores[0];
        await vistaModelo.EliminarCommand.ExecuteAsync();

        Assert.Single(mensajes.Confirmaciones);
        Assert.Equal(MensajesProveedores.ConfirmarBaja, mensajes.Confirmaciones[0].Mensaje);
        Assert.Single(mensajes.Exitos);
        Assert.Equal(MensajesProveedores.ProveedorDadoDeBaja, mensajes.Exitos[0].Mensaje);
        Assert.Equal(1, repositorio.UltimaBaja);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0040")]
    [Trait("Tecnica", "T-002")]
    public async Task DarDeBajaConOrdenesPendientesMuestraUnAviso()
    {
        var repositorio = new RepositorioDeProveedoresFalso { OrdenesDevPendientes = true };
        repositorio.Resultados.Add(new ProveedorConsulta
        {
            IdProveedor = 1,
            Ruc = "20100070970",
            RazonSocial = "Drogueria Andina SAC",
            Telefono = "054223344",
            Estado = "Activo"
        });
        var mensajes = new MensajeServicioFalso();
        var vistaModelo = Crear(repositorio, mensajes);
        await vistaModelo.InicializarCommand.ExecuteAsync();

        vistaModelo.ProveedorSeleccionado = vistaModelo.Proveedores[0];
        await vistaModelo.EliminarCommand.ExecuteAsync();

        Assert.Single(mensajes.Advertencias);
        Assert.Equal(MensajesProveedores.OrdenesPendientes, mensajes.Advertencias[0].Mensaje);
        Assert.Empty(mensajes.Confirmaciones);
        Assert.Null(repositorio.UltimaBaja);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0040")]
    [Trait("Tecnica", "T-002")]
    public async Task DarDeBajaConConfirmacionCanceladaNoEjecuta()
    {
        var repositorio = new RepositorioDeProveedoresFalso { OrdenesDevPendientes = false };
        repositorio.Resultados.Add(new ProveedorConsulta
        {
            IdProveedor = 1,
            Ruc = "20100070970",
            RazonSocial = "Drogueria Andina SAC",
            Telefono = "054223344",
            Estado = "Activo"
        });
        var mensajes = new MensajeServicioFalso { RespuestaConfirmacion = false };
        var vistaModelo = Crear(repositorio, mensajes);
        await vistaModelo.InicializarCommand.ExecuteAsync();

        vistaModelo.ProveedorSeleccionado = vistaModelo.Proveedores[0];
        await vistaModelo.EliminarCommand.ExecuteAsync();

        Assert.Single(mensajes.Confirmaciones);
        Assert.Null(repositorio.UltimaBaja);
    }

    // =============================
    // DEC-075: Administrador-only
    // =============================

    [Fact]
    [Trait("Especificacion", "ESP-0038")]
    [Trait("Tecnica", "T-002")]
    public void MotivoAccionesAdministradorEsNuloParaAdministrador()
    {
        var repositorio = new RepositorioDeProveedoresFalso();
        var vistaModelo = Crear(repositorio, rol: Rol.Administrador);

        Assert.Null(vistaModelo.MotivoAccionesAdministrador);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0038")]
    [Trait("Tecnica", "T-002")]
    public void MotivoAccionesAdministradorExplicaParaTecnico()
    {
        var repositorio = new RepositorioDeProveedoresFalso();
        var vistaModelo = Crear(repositorio, rol: Rol.Tecnico);

        Assert.NotNull(vistaModelo.MotivoAccionesAdministrador);
        Assert.Contains("Administrador", vistaModelo.MotivoAccionesAdministrador);
    }

    /// <summary>
    /// AUD-PAN-010: si una operación llega al servicio sin permiso, la pantalla muestra el texto de su clase de
    /// mensajes. La VistaModelo se crea con la sesión del Administrador y el servicio, con la de la Técnica.
    /// </summary>
    [Fact]
    [Trait("Especificacion", "RNF-0006")]
    [Trait("Tecnica", "T-012")]
    public async Task UnaOperacionSinPermisoMuestraElTextoDeSuClaseDeMensajes()
    {
        var mensajes = new MensajeServicioFalso();
        var vistaModelo = new ProveedoresViewModel(
            new ProveedoresServicio(new RepositorioDeProveedoresFalso(), new SesionSimulada(Rol.Tecnico)),
            mensajes,
            new SesionSimulada(Rol.Administrador))
        {
            Ruc = "20123456789",
            RazonSocial = "Proveedor de prueba",
            Telefono = "014445566"
        };

        await vistaModelo.CrearCommand.ExecuteAsync();

        var error = Assert.Single(mensajes.Errores);
        Assert.Equal(MensajesProveedores.Titulo, error.Titulo);
        Assert.Equal(MensajesProveedores.OperacionNoPermitida, error.Mensaje);
    }

    // =============================
    // Estados de la ficha (DEC-098, #213)
    // =============================

    /// <summary>HAL-004: con un proveedor seleccionado no se crea otro a partir de la ficha.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0038")]
    [Trait("Tecnica", "T-016")]
    public async Task ConUnProveedorSeleccionadoNoSePuedeCrearYLaFichaEsDeSoloLectura()
    {
        var vistaModelo = await CrearConUnProveedorAsync();

        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);

        vistaModelo.ProveedorSeleccionado = vistaModelo.Proveedores[0];

        Assert.False(vistaModelo.CrearCommand.CanExecute(null));
        Assert.True(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.False(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.True(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.False(vistaModelo.Ficha.Editable);
    }

    /// <summary>HAL-028: durante la edición solo queda habilitado «Guardar cambios».</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0039")]
    [Trait("Tecnica", "T-016")]
    public async Task AlPulsarActualizarSoloQuedaHabilitadoGuardarCambios()
    {
        var vistaModelo = await CrearConUnProveedorAsync();
        vistaModelo.ProveedorSeleccionado = vistaModelo.Proveedores[0];

        vistaModelo.ActualizarCommand.Execute(null);

        Assert.True(vistaModelo.EnEdicion);
        Assert.False(vistaModelo.CrearCommand.CanExecute(null));
        Assert.False(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.True(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.False(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);
    }

    /// <summary>PRV es exclusivo del Administrador: con la sesión de la Técnica no hay alta ni ficha editable.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0037")]
    [Trait("Tecnica", "T-012")]
    public async Task ParaLaTecnicaLaFichaEsDeSoloLecturaYNoSePuedeCrear()
    {
        var vistaModelo = await CrearConUnProveedorAsync(Rol.Tecnico);

        Assert.False(vistaModelo.CrearCommand.CanExecute(null));
        Assert.False(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.False(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.False(vistaModelo.Ficha.Editable);
    }

    // =============================
    // «Limpiar» (DEC-097, HAL-052)
    // =============================

    [Fact]
    [Trait("Especificacion", "ESP-0037")]
    [Trait("Tecnica", "T-016")]
    public async Task LimpiarQuitaLaSeleccionYVuelveALaFichaEnBlanco()
    {
        var vistaModelo = await CrearConUnProveedorAsync();
        vistaModelo.ProveedorSeleccionado = vistaModelo.Proveedores[0];

        vistaModelo.LimpiarCommand.Execute(null);

        Assert.Null(vistaModelo.ProveedorSeleccionado);
        Assert.Null(vistaModelo.IdProveedorFicha);
        Assert.Equal(string.Empty, vistaModelo.Ruc);
        Assert.Equal(string.Empty, vistaModelo.RazonSocial);
        Assert.Equal(string.Empty, vistaModelo.Telefono);
        Assert.Equal("Activo", vistaModelo.EstadoFicha);
        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.False(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.False(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);
        Assert.Single(vistaModelo.Proveedores);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0039")]
    [Trait("Tecnica", "T-016")]
    public async Task LimpiarDuranteLaEdicionLaCancelaSinGuardar()
    {
        var repositorio = new RepositorioDeProveedoresFalso();
        repositorio.Resultados.Add(new ProveedorConsulta
        {
            IdProveedor = 1,
            Ruc = "20100070970",
            RazonSocial = "Drogueria Andina SAC",
            Telefono = "054223344",
            Estado = "Activo"
        });
        var mensajes = new MensajeServicioFalso();
        var vistaModelo = Crear(repositorio, mensajes);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        vistaModelo.ProveedorSeleccionado = vistaModelo.Proveedores[0];
        vistaModelo.ActualizarCommand.Execute(null);
        vistaModelo.RazonSocial = "Cambio sin guardar";

        vistaModelo.LimpiarCommand.Execute(null);

        Assert.False(vistaModelo.EnEdicion);
        Assert.False(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.Equal(string.Empty, vistaModelo.RazonSocial);
        Assert.Null(repositorio.UltimaActualizacion);
        Assert.Empty(mensajes.Confirmaciones);
        Assert.Empty(mensajes.Exitos);
        Assert.Empty(mensajes.Advertencias);
        Assert.Empty(mensajes.Errores);
    }

    private static async Task<ProveedoresViewModel> CrearConUnProveedorAsync(Rol rol = Rol.Administrador)
    {
        var repositorio = new RepositorioDeProveedoresFalso();
        repositorio.Resultados.Add(new ProveedorConsulta
        {
            IdProveedor = 1,
            Ruc = "20100070970",
            RazonSocial = "Drogueria Andina SAC",
            Telefono = "054223344",
            Estado = "Activo"
        });
        var vistaModelo = Crear(repositorio, rol: rol);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        return vistaModelo;
    }
}
