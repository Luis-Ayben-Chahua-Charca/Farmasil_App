using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.RES;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Pruebas.VistaModelo;
using FarmasilApp.VistaModelo.RES;

namespace FarmasilApp.Pruebas.RES;

public class RestriccionesViewModelPruebas
{
    [Fact]
    [Trait("Especificacion", "ESP-0030")]
    [Trait("Tecnica", "T-002")]
    public async Task ConsultarActualizaLaColeccionYLosFiltrosDeLaPantalla()
    {
        var (vistaModelo, repositorio, _) = Crear();
        repositorio.Agregar(Restriccion(1));
        vistaModelo.Busqueda = "Amoxi";
        vistaModelo.TipoFiltro = "Bloqueante";
        vistaModelo.EstadoFiltro = "Activo";

        await vistaModelo.BuscarCommand.ExecuteAsync();

        Assert.Equal(("Bloqueante", "Activo"), repositorio.UltimaConsulta);
        Assert.Equal("Amoxicilina", Assert.Single(vistaModelo.Restricciones).NombreMedicamento);
        Assert.Null(vistaModelo.Seleccionada);
    }

    /// <summary>OBS-066: si la pantalla se abrió sin base, «Buscar» recarga también las listas cuando la base vuelve.</summary>
    [Fact]
    [Trait("Especificacion", "RNF-0009")]
    [Trait("Tecnica", "T-002")]
    public async Task BuscarRecargaLasListasSiFallaronAlAbrir()
    {
        var inventario = InventarioPrueba.Crear();
        inventario.Falla = true;
        var sesion = new SesionSimulada(Rol.Administrador);
        var servicio = new RestriccionesServicio(new RepositorioDeRestriccionesFalso(), inventario, sesion);
        var vistaModelo = new RestriccionesViewModel(servicio, new MensajeServicioFalso(), sesion);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        Assert.Empty(vistaModelo.Medicamentos);

        inventario.Falla = false;
        await vistaModelo.BuscarCommand.ExecuteAsync();

        Assert.Single(vistaModelo.Medicamentos);
        Assert.Equal(MensajesRES.SinResultados, vistaModelo.Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0030")]
    [Trait("Tecnica", "T-002")]
    public async Task SeleccionarUnaRestriccionCargaLaFicha()
    {
        var (vistaModelo, repositorio, _) = Crear();
        repositorio.Agregar(Restriccion(1));
        await vistaModelo.InicializarCommand.ExecuteAsync();

        vistaModelo.Seleccionada = vistaModelo.Restricciones[0];

        Assert.Equal(1, vistaModelo.MedicamentoFicha?.IdProducto);
        Assert.Equal("Bloqueante", vistaModelo.TipoFicha);
        Assert.Equal("Texto libre", vistaModelo.CondicionCliente);
        Assert.Equal("Advertencia", vistaModelo.MotivoAdvertencia);
        Assert.Equal("Activo", vistaModelo.EstadoFicha);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0029")]
    [Trait("Tecnica", "T-002")]
    public async Task CrearGuardaYActualizaLaColeccionDeResultados()
    {
        var (vistaModelo, repositorio, mensajes) = Crear();
        await vistaModelo.InicializarCommand.ExecuteAsync();
        vistaModelo.MedicamentoFicha = vistaModelo.Medicamentos[0];
        vistaModelo.TipoFicha = "Informativa";
        vistaModelo.CondicionCliente = "Gestante";
        vistaModelo.MotivoAdvertencia = "Consultar dosis";

        await vistaModelo.CrearCommand.ExecuteAsync();

        Assert.NotNull(repositorio.UltimaCreacion);
        Assert.Equal(MensajesRES.RestriccionRegistrada, Assert.Single(mensajes.Exitos).Mensaje);
        Assert.Single(vistaModelo.Restricciones);
        Assert.Null(vistaModelo.Seleccionada);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0031")]
    [Trait("Tecnica", "T-002")]
    public async Task ActualizarEsDeDosPasosYUsaElBotonConfirmarActualizacion()
    {
        var (vistaModelo, repositorio, mensajes) = Crear();
        repositorio.Agregar(Restriccion(1));
        await vistaModelo.InicializarCommand.ExecuteAsync();
        vistaModelo.Seleccionada = vistaModelo.Restricciones[0];
        vistaModelo.ActualizarCommand.Execute(null);

        Assert.True(vistaModelo.EnEdicion);
        Assert.Null(repositorio.UltimaActualizacion);
        vistaModelo.TipoFicha = "Informativa";
        vistaModelo.MotivoAdvertencia = "Nuevo motivo";

        await vistaModelo.ConfirmarActualizacionCommand.ExecuteAsync();

        Assert.Equal(TipoRestriccion.Informativa, repositorio.UltimaActualizacion?.Escritura.Tipo);
        Assert.Equal("Nuevo motivo", repositorio.UltimaActualizacion?.Escritura.MotivoAdvertencia);
        Assert.Equal(MensajesRES.RestriccionActualizada, Assert.Single(mensajes.Exitos).Mensaje);
        Assert.False(vistaModelo.EnEdicion);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0032")]
    [Trait("Tecnica", "T-003")]
    public async Task CancelarLaConfirmacionNoDesactivaLaRestriccion()
    {
        var (vistaModelo, repositorio, mensajes) = Crear(respuestaConfirmacion: false);
        repositorio.Agregar(Restriccion(1));
        await vistaModelo.InicializarCommand.ExecuteAsync();
        vistaModelo.Seleccionada = vistaModelo.Restricciones[0];

        await vistaModelo.EliminarCommand.ExecuteAsync();

        Assert.Equal(
            ("RES", (string?)null, MensajesRES.ConfirmarDesactivacion),
            Assert.Single(mensajes.Confirmaciones));
        Assert.Null(repositorio.UltimaDesactivacion);
        Assert.Equal("Activo", Assert.Single(repositorio.Resultados).Estado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0032")]
    [Trait("Tecnica", "T-007")]
    public async Task ConfirmarDesactivacionConservaElRegistroInactivo()
    {
        var (vistaModelo, repositorio, mensajes) = Crear();
        repositorio.Agregar(Restriccion(1));
        await vistaModelo.InicializarCommand.ExecuteAsync();
        vistaModelo.Seleccionada = vistaModelo.Restricciones[0];

        await vistaModelo.EliminarCommand.ExecuteAsync();

        Assert.Equal(1, repositorio.UltimaDesactivacion);
        Assert.Single(repositorio.Resultados);
        Assert.Equal("Inactivo", repositorio.Resultados[0].Estado);
        Assert.Equal(MensajesRES.ConfirmarDesactivacion, Assert.Single(mensajes.Confirmaciones).Mensaje);
        Assert.Equal(MensajesRES.RestriccionDesactivada, Assert.Single(mensajes.Exitos).Mensaje);
        Assert.Equal("Inactivo", Assert.Single(vistaModelo.Restricciones).Estado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0030")]
    [Trait("Tecnica", "T-012")]
    public async Task TecnicoPuedeConsultarPeroNoPuedeUsarControlesDeEscritura()
    {
        var (vistaModelo, repositorio, _) = Crear(Rol.Tecnico);
        repositorio.Agregar(Restriccion(1));
        await vistaModelo.InicializarCommand.ExecuteAsync();
        vistaModelo.Seleccionada = vistaModelo.Restricciones[0];

        Assert.False(vistaModelo.EsAdministrador);
        Assert.Equal("Solo disponible para el Administrador.", vistaModelo.MotivoAccionesAdministrador);
        Assert.False(vistaModelo.CrearCommand.CanExecute(null));
        Assert.False(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.False(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.False(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.Single(vistaModelo.Restricciones);
        Assert.False(vistaModelo.Ficha.Editable);
    }

    /// <summary>HAL-036 y HAL-037: con una restricción seleccionada no se crea otra a partir de la ficha.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0030")]
    [Trait("Tecnica", "T-016")]
    public async Task ConUnaRestriccionSeleccionadaNoSePuedeCrearYLaFichaEsDeSoloLectura()
    {
        var (vistaModelo, repositorio, _) = Crear();
        repositorio.Agregar(Restriccion(1));
        await vistaModelo.InicializarCommand.ExecuteAsync();

        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);

        vistaModelo.Seleccionada = vistaModelo.Restricciones[0];

        Assert.False(vistaModelo.CrearCommand.CanExecute(null));
        Assert.True(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.False(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.True(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.False(vistaModelo.Ficha.Editable);
    }

    /// <summary>HAL-037: durante la edición solo queda habilitado «Guardar cambios» (DEC-046).</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0031")]
    [Trait("Tecnica", "T-016")]
    public async Task AlPulsarActualizarSoloQuedaHabilitadoGuardarCambios()
    {
        var (vistaModelo, repositorio, _) = Crear();
        repositorio.Agregar(Restriccion(1));
        await vistaModelo.InicializarCommand.ExecuteAsync();
        vistaModelo.Seleccionada = vistaModelo.Restricciones[0];

        vistaModelo.ActualizarCommand.Execute(null);

        Assert.True(vistaModelo.EnEdicion);
        Assert.False(vistaModelo.CrearCommand.CanExecute(null));
        Assert.False(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.True(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.False(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);
    }

    /// <summary>HAL-052 (DEC-097): «Limpiar» quita la selección y vuelve a habilitar «Crear».</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0029")]
    [Trait("Tecnica", "T-016")]
    public async Task LimpiarQuitaLaSeleccionYVuelveALaFichaEnBlanco()
    {
        var (vistaModelo, repositorio, _) = Crear();
        repositorio.Agregar(Restriccion(1));
        await vistaModelo.InicializarCommand.ExecuteAsync();
        vistaModelo.Seleccionada = vistaModelo.Restricciones[0];

        vistaModelo.LimpiarCommand.Execute(null);

        Assert.Null(vistaModelo.Seleccionada);
        Assert.Null(vistaModelo.MedicamentoFicha);
        Assert.Equal("Informativa", vistaModelo.TipoFicha);
        Assert.Equal(string.Empty, vistaModelo.CondicionCliente);
        Assert.Equal(string.Empty, vistaModelo.MotivoAdvertencia);
        Assert.Equal("Activo", vistaModelo.EstadoFicha);
        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.False(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.False(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);
    }

    /// <summary>HAL-052 (DEC-097): «Limpiar» cancela la actualización sin guardar ni pedir confirmación.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0031")]
    [Trait("Tecnica", "T-016")]
    public async Task LimpiarDuranteLaEdicionLaCancelaSinGuardar()
    {
        var (vistaModelo, repositorio, mensajes) = Crear();
        repositorio.Agregar(Restriccion(1));
        await vistaModelo.InicializarCommand.ExecuteAsync();
        vistaModelo.Seleccionada = vistaModelo.Restricciones[0];
        vistaModelo.ActualizarCommand.Execute(null);
        vistaModelo.MotivoAdvertencia = "Cambio sin guardar";

        vistaModelo.LimpiarCommand.Execute(null);

        Assert.False(vistaModelo.EnEdicion);
        Assert.False(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.Equal(string.Empty, vistaModelo.MotivoAdvertencia);
        Assert.Null(repositorio.UltimaActualizacion);
        Assert.Empty(mensajes.Confirmaciones);
        Assert.Empty(mensajes.Exitos);
        Assert.Empty(mensajes.Advertencias);
        Assert.Empty(mensajes.Errores);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0030")]
    [Trait("Tecnica", "T-012")]
    public async Task SiLaSesionNoPuedeConsultarSeMuestraElTextoDelModulo()
    {
        var sesion = new SesionSinRolConocido();
        var servicio = new RestriccionesServicio(new RepositorioDeRestriccionesFalso(), InventarioPrueba.Crear(), sesion);
        var vistaModelo = new RestriccionesViewModel(servicio, new MensajeServicioFalso(), sesion);

        await vistaModelo.BuscarCommand.ExecuteAsync();

        Assert.Equal(MensajesRES.AccesoDenegado, vistaModelo.Mensaje);
        Assert.Empty(vistaModelo.Restricciones);
    }

    /// <summary>HAL-080: una búsqueda sin resultados se avisa, como en los demás módulos.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0030")]
    [Trait("Tecnica", "T-001")]
    public async Task UnaBusquedaSinResultadosLoAvisa()
    {
        var (vistaModelo, repositorio, _) = Crear();
        repositorio.Agregar(Restriccion(1));
        await vistaModelo.BuscarCommand.ExecuteAsync();
        Assert.Equal((1, string.Empty), (vistaModelo.Restricciones.Count, vistaModelo.Mensaje));

        vistaModelo.Busqueda = "no hay ninguno así";
        await vistaModelo.BuscarCommand.ExecuteAsync();

        Assert.Empty(vistaModelo.Restricciones);
        Assert.Equal(MensajesRES.SinResultados, vistaModelo.Mensaje);
    }

    /// <summary>HAL-071 (DEC-129): una regla de negocio se avisa como advertencia, no como error.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0029")]
    [Trait("Tecnica", "T-001")]
    public async Task CrearSinCondicionDelClienteSeMuestraComoAdvertencia()
    {
        var (vistaModelo, _, mensajes) = Crear();
        await vistaModelo.InicializarCommand.ExecuteAsync();
        vistaModelo.MedicamentoFicha = vistaModelo.Medicamentos[0];
        vistaModelo.MotivoAdvertencia = "Consultar dosis";

        await vistaModelo.CrearCommand.ExecuteAsync();

        Assert.Equal((MensajesRES.Titulo, MensajesRES.CondicionVacia), Assert.Single(mensajes.Advertencias));
        Assert.Empty(mensajes.Errores);
        Assert.Empty(mensajes.Exitos);
    }

    private sealed class SesionSinRolConocido : ISesion
    {
        public SesionUsuario UsuarioActual { get; } = new() { IdUsuario = 1, Rol = (Rol)99 };

        public void ExigirRol(Rol rol)
        {
        }
    }

    private static (RestriccionesViewModel VistaModelo, RepositorioDeRestriccionesFalso Repositorio, MensajeServicioFalso Mensajes) Crear(
        Rol rol = Rol.Administrador,
        bool respuestaConfirmacion = true)
    {
        var repositorio = new RepositorioDeRestriccionesFalso();
        var inventario = InventarioPrueba.Crear();
        var sesion = new SesionSimulada(rol);
        var servicio = new RestriccionesServicio(repositorio, inventario, sesion);
        var mensajes = new MensajeServicioFalso { RespuestaConfirmacion = respuestaConfirmacion };
        return (new RestriccionesViewModel(servicio, mensajes, sesion), repositorio, mensajes);
    }

    private static RestriccionConsulta Restriccion(int id) =>
        new()
        {
            IdRestriccion = id,
            IdProducto = 1,
            CondicionCliente = "Texto libre",
            Tipo = TipoRestriccion.Bloqueante,
            MotivoAdvertencia = "Advertencia",
            Estado = "Activo",
        };
}

internal static class InventarioPrueba
{
    public static InventarioDeRestriccionesFalso Crear()
    {
        var inventario = new InventarioDeRestriccionesFalso();
        inventario.Productos.Add(new FarmasilApp.Modelo.INV.MedicamentoDto
        {
            IdProducto = 1,
            Nombre = "Amoxicilina",
        });
        return inventario;
    }
}
