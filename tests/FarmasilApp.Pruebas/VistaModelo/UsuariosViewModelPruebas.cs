using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.USR;
using FarmasilApp.Pruebas.USR;
using FarmasilApp.VistaModelo.USR;

namespace FarmasilApp.Pruebas.VistaModelo;

public class UsuariosViewModelPruebas
{
    private static UsuariosViewModel Crear(RepositorioDeUsuariosFalso repositorio, MensajeServicioFalso mensajes) =>
        new(new UsuariosServicio(repositorio, new SesionSimulada(), new HashDeContrasenasFalso()), mensajes);

    [Fact]
    [Trait("Especificacion", "ESP-0036")]
    [Trait("Tecnica", "T-003")]
    public async Task NegarLaConfirmacionDeBajaConservaLasCuentasYLaSeleccion()
    {
        var repositorio = new RepositorioDeUsuariosFalso();
        repositorio.Agregar("admin_prueba", Rol.Administrador);
        var id = repositorio.Agregar("tecnico", Rol.Tecnico);
        var mensajes = new MensajeServicioFalso { RespuestaConfirmacion = false };
        var vistaModelo = Crear(repositorio, mensajes);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        var seleccionada = vistaModelo.Cuentas.Single(cuenta => cuenta.IdUsuario == id);
        vistaModelo.CuentaSeleccionada = seleccionada;
        var originales = repositorio.Cuentas.ToArray();
        var filas = vistaModelo.Cuentas.ToArray();

        await vistaModelo.EliminarCommand.ExecuteAsync();

        Assert.Equal(("USR", (string?)null, MensajesUsuarios.ConfirmarBaja), Assert.Single(mensajes.Confirmaciones));
        Assert.Null(repositorio.UltimaBaja);
        Assert.Equal(originales, repositorio.Cuentas);
        Assert.Equal(filas, vistaModelo.Cuentas);
        Assert.Same(seleccionada, vistaModelo.CuentaSeleccionada);
        Assert.Empty(mensajes.Exitos);
        Assert.Empty(mensajes.Advertencias);
        Assert.Empty(mensajes.Errores);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0036")]
    [Trait("Tecnica", "T-012")]
    public async Task LaCuentaPropiaSeRechazaAntesDeMostrarElModal()
    {
        var repositorio = new RepositorioDeUsuariosFalso();
        var id = repositorio.Agregar("admin_prueba", Rol.Administrador);
        var mensajes = new MensajeServicioFalso();
        var vistaModelo = Crear(repositorio, mensajes);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        vistaModelo.CuentaSeleccionada = vistaModelo.Cuentas.Single(cuenta => cuenta.IdUsuario == id);

        await vistaModelo.EliminarCommand.ExecuteAsync();

        Assert.Empty(mensajes.Confirmaciones);
        Assert.Equal(MensajesUsuarios.CuentaPropiaBaja, Assert.Single(mensajes.Advertencias).Mensaje);
        Assert.Empty(mensajes.Exitos);
        Assert.Null(repositorio.UltimaBaja);
        Assert.NotNull(repositorio.Buscar(id));
    }

    [Theory]
    [Trait("Especificacion", "ESP-0036")]
    [Trait("Tecnica", "T-002")]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ConfirmarLaBajaRefrescaLaListaTrasEliminarODesactivar(bool conReferencias)
    {
        var repositorio = new RepositorioDeUsuariosFalso();
        repositorio.Agregar("admin_prueba", Rol.Administrador);
        var id = repositorio.Agregar("tecnico", Rol.Tecnico);
        if (conReferencias) repositorio.MarcarConReferencias(id);
        var mensajes = new MensajeServicioFalso();
        var vistaModelo = Crear(repositorio, mensajes);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        vistaModelo.CuentaSeleccionada = vistaModelo.Cuentas.Single(cuenta => cuenta.IdUsuario == id);

        await vistaModelo.EliminarCommand.ExecuteAsync();

        Assert.Single(mensajes.Confirmaciones);
        Assert.Equal(MensajesUsuarios.CuentaDadaDeBaja, Assert.Single(mensajes.Exitos).Mensaje);
        Assert.Empty(mensajes.Advertencias);
        Assert.Empty(mensajes.Errores);
        Assert.Equal(id, repositorio.UltimaBaja);
        Assert.Null(vistaModelo.CuentaSeleccionada);
        if (conReferencias)
        {
            Assert.Equal(EstadoRegistro.Inactivo, vistaModelo.Cuentas.Single(cuenta => cuenta.IdUsuario == id).Estado);
        }
        else
        {
            Assert.DoesNotContain(vistaModelo.Cuentas, cuenta => cuenta.IdUsuario == id);
        }
    }

    [Fact]
    [Trait("Especificacion", "ESP-0033")]
    [Trait("Tecnica", "T-016")]
    public async Task SinSeleccionSePuedeCrearYLaFichaEsEditable()
    {
        var vistaModelo = await CrearConDosCuentasAsync();

        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.False(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.False(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.False(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);
    }

    /// <summary>HAL-026 y HAL-027: con una cuenta seleccionada no se crea otra a partir de la ficha.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0034")]
    [Trait("Tecnica", "T-016")]
    public async Task ConUnaCuentaSeleccionadaNoSePuedeCrearYLaFichaEsDeSoloLectura()
    {
        var vistaModelo = await CrearConDosCuentasAsync();

        vistaModelo.CuentaSeleccionada = vistaModelo.Cuentas[1];

        Assert.False(vistaModelo.CrearCommand.CanExecute(null));
        Assert.True(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.False(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.True(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.False(vistaModelo.Ficha.Editable);
    }

    /// <summary>HAL-027: durante la edición solo queda habilitado «Guardar cambios» (DEC-046).</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0035")]
    [Trait("Tecnica", "T-016")]
    public async Task AlPulsarActualizarSoloQuedaHabilitadoGuardarCambios()
    {
        var vistaModelo = await CrearConDosCuentasAsync();
        vistaModelo.CuentaSeleccionada = vistaModelo.Cuentas[1];

        vistaModelo.ActualizarCommand.Execute(null);

        Assert.True(vistaModelo.EnEdicion);
        Assert.False(vistaModelo.CrearCommand.CanExecute(null));
        Assert.False(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.True(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.False(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0035")]
    [Trait("Tecnica", "T-016")]
    public async Task ElegirOtraCuentaDuranteLaEdicionLaTerminaSinGuardar()
    {
        var vistaModelo = await CrearConDosCuentasAsync();
        vistaModelo.CuentaSeleccionada = vistaModelo.Cuentas[1];
        vistaModelo.ActualizarCommand.Execute(null);

        vistaModelo.CuentaSeleccionada = vistaModelo.Cuentas[0];

        Assert.False(vistaModelo.EnEdicion);
        Assert.False(vistaModelo.Ficha.Editable);
        Assert.Equal(vistaModelo.Cuentas[0].NombreUsuario, vistaModelo.NombreUsuario);
    }

    /// <summary>HAL-050: el filtro de rol muestra «Técnico» y consulta por el rol que se guarda (DEC-049, DEC-100).</summary>
    [Theory]
    [Trait("Especificacion", "ESP-0034")]
    [Trait("Tecnica", "T-002")]
    [InlineData("Técnico", Rol.Tecnico)]
    [InlineData("Administrador", Rol.Administrador)]
    [InlineData(UsuariosViewModel.TodosLosRoles, null)]
    public async Task ElFiltroDeRolMuestraElRotuloYConsultaPorElRol(string filtro, Rol? esperado)
    {
        var repositorio = new RepositorioDeUsuariosFalso();
        repositorio.Agregar("admin_prueba", Rol.Administrador);
        var vistaModelo = Crear(repositorio, new MensajeServicioFalso());
        await vistaModelo.InicializarCommand.ExecuteAsync();

        Assert.Equal(new[] { UsuariosViewModel.TodosLosRoles, "Administrador", "Técnico" }, vistaModelo.FiltrosRol);

        vistaModelo.FiltroRolSeleccionado = filtro;
        await vistaModelo.BuscarCommand.ExecuteAsync();

        Assert.Equal(esperado, repositorio.UltimaConsulta?.Rol);
    }

    // =============================
    // «Limpiar» (DEC-097, HAL-052)
    // =============================

    [Fact]
    [Trait("Especificacion", "ESP-0033")]
    [Trait("Tecnica", "T-016")]
    public async Task LimpiarQuitaLaSeleccionYVuelveALaFichaEnBlanco()
    {
        var vistaModelo = await CrearConDosCuentasAsync();
        vistaModelo.CuentaSeleccionada = vistaModelo.Cuentas[1];

        vistaModelo.LimpiarCommand.Execute(null);

        Assert.Null(vistaModelo.CuentaSeleccionada);
        Assert.Equal(string.Empty, vistaModelo.NombreUsuario);
        Assert.Null(vistaModelo.RolFicha);
        Assert.Equal(EstadoRegistro.Activo, vistaModelo.EstadoFicha);
        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.False(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.False(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);
        Assert.Equal(2, vistaModelo.Cuentas.Count);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0035")]
    [Trait("Tecnica", "T-016")]
    public async Task LimpiarDuranteLaEdicionLaCancelaSinGuardar()
    {
        var repositorio = new RepositorioDeUsuariosFalso();
        repositorio.Agregar("admin_prueba", Rol.Administrador);
        repositorio.Agregar("tecnico", Rol.Tecnico);
        var mensajes = new MensajeServicioFalso();
        var vistaModelo = Crear(repositorio, mensajes);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        vistaModelo.CuentaSeleccionada = vistaModelo.Cuentas[1];
        vistaModelo.ActualizarCommand.Execute(null);
        vistaModelo.NombreUsuario = "cambio_sin_guardar";

        vistaModelo.LimpiarCommand.Execute(null);

        Assert.False(vistaModelo.EnEdicion);
        Assert.False(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.Equal(string.Empty, vistaModelo.NombreUsuario);
        Assert.Null(repositorio.UltimoActualizar);
        Assert.Contains(repositorio.Cuentas, cuenta => cuenta.NombreUsuario == "tecnico");
        Assert.Empty(mensajes.Confirmaciones);
        Assert.Empty(mensajes.Exitos);
        Assert.Empty(mensajes.Advertencias);
        Assert.Empty(mensajes.Errores);
    }

    /// <summary>Sin selección, «Limpiar» también vacía un alta a medio escribir.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0033")]
    [Trait("Tecnica", "T-016")]
    public async Task LimpiarVaciaUnAltaAMedioEscribir()
    {
        var vistaModelo = await CrearConDosCuentasAsync();
        vistaModelo.NombreUsuario = "nueva_cuenta";
        vistaModelo.Contrasena = "texto";
        vistaModelo.RolFicha = Rol.Tecnico;
        vistaModelo.EstadoFicha = EstadoRegistro.Inactivo;

        vistaModelo.LimpiarCommand.Execute(null);

        Assert.Equal(string.Empty, vistaModelo.NombreUsuario);
        Assert.Equal(string.Empty, vistaModelo.Contrasena);
        Assert.Null(vistaModelo.RolFicha);
        Assert.Equal(EstadoRegistro.Activo, vistaModelo.EstadoFicha);
        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
    }

    private static async Task<UsuariosViewModel> CrearConDosCuentasAsync()
    {
        var repositorio = new RepositorioDeUsuariosFalso();
        repositorio.Agregar("admin_prueba", Rol.Administrador);
        repositorio.Agregar("tecnico", Rol.Tecnico);
        var vistaModelo = Crear(repositorio, new MensajeServicioFalso());
        await vistaModelo.InicializarCommand.ExecuteAsync();
        return vistaModelo;
    }
}
