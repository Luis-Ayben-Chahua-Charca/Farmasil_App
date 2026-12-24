using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Pruebas.INV;
using FarmasilApp.VistaModelo.INV;

namespace FarmasilApp.Pruebas.VistaModelo;

/// <summary>Pestaña «Acciones terapéuticas» de Inventario (ESP-0053 a ESP-0056, DEC-136).</summary>
public sealed class AccionesTerapeuticasViewModelPruebas
{
    private readonly RepositorioDeAccionesFalso _repositorio = new("Laxante", "Vitamina");
    private readonly MensajeServicioFalso _mensajes = new();
    private int _avisos;

    [Fact]
    [Trait("Especificacion", "ESP-0053")]
    [Trait("Tecnica", "T-002")]
    public async Task CrearGuardaAvisaYVaciaLaFicha()
    {
        var vistaModelo = await CrearAsync();
        vistaModelo.NombreAccion = "Antiácido";

        await vistaModelo.CrearCommand.ExecuteAsync();

        Assert.Equal(["Antiácido", "Laxante", "Vitamina"], vistaModelo.Acciones.Select(a => a.Nombre));
        Assert.Equal((string.Empty, "Activo"), (vistaModelo.NombreAccion, vistaModelo.EstadoAccion));
        Assert.Equal(MensajesAccionesTerapeuticas.AccionRegistrada, Assert.Single(_mensajes.Exitos).Mensaje);
        Assert.Equal(1, _avisos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0053")]
    [Trait("Tecnica", "T-001")]
    public async Task UnRechazoAdvierteYConservaLoEscrito()
    {
        var vistaModelo = await CrearAsync();
        vistaModelo.NombreAccion = "laxante";

        await vistaModelo.CrearCommand.ExecuteAsync();

        Assert.Contains("«Laxante»", Assert.Single(_mensajes.Advertencias).Mensaje, StringComparison.Ordinal);
        Assert.Equal("laxante", vistaModelo.NombreAccion);
        Assert.Equal(0, _avisos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0055")]
    [Trait("Tecnica", "T-016")]
    public async Task ActualizarCambiaElNombreYReactiva()
    {
        _repositorio.Desactivar(1);
        var vistaModelo = await CrearAsync();
        vistaModelo.AccionSeleccionada = vistaModelo.Acciones[0];
        Assert.False(vistaModelo.Ficha.Editable);
        Assert.Equal(("Laxante", "Inactivo"), (vistaModelo.NombreAccion, vistaModelo.EstadoAccion));

        vistaModelo.ActualizarCommand.Execute(null);
        vistaModelo.NombreAccion = "Laxante suave";
        vistaModelo.EstadoAccion = "Activo";
        await vistaModelo.ConfirmarActualizacionCommand.ExecuteAsync();

        Assert.Equal(("Laxante suave", EstadoRegistro.Activo), (_repositorio.Acciones[0].Nombre, _repositorio.Acciones[0].Estado));
        Assert.False(vistaModelo.Ficha.EnEdicion);
        Assert.Equal(1, _avisos);
    }

    [Theory]
    [InlineData(false, EstadoRegistro.Activo)]
    [InlineData(true, EstadoRegistro.Inactivo)]
    [Trait("Especificacion", "ESP-0056")]
    [Trait("Tecnica", "T-003")]
    public async Task DesactivarPideConfirmacion(bool respuesta, EstadoRegistro esperado)
    {
        _mensajes.RespuestaConfirmacion = respuesta;
        var vistaModelo = await CrearAsync();
        vistaModelo.AccionSeleccionada = vistaModelo.Acciones[0];

        await vistaModelo.DesactivarCommand.ExecuteAsync();

        var confirmacion = Assert.Single(_mensajes.Confirmaciones);
        Assert.Equal(("INV", MensajesAccionesTerapeuticas.ConfirmarDesactivacion("Laxante")), (confirmacion.Modulo, confirmacion.Mensaje));
        Assert.Equal(esperado, _repositorio.Acciones[0].Estado);
        Assert.Equal(respuesta ? 1 : 0, _avisos);
    }

    /// <summary>Al pasar de una fila a otra se habilita según la fila, aunque la ficha no cambie de estado.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0056")]
    [Trait("Tecnica", "T-016")]
    public async Task UnaAccionInactivaNoSeDesactivaDeNuevo()
    {
        _repositorio.Desactivar(1);
        var vistaModelo = await CrearAsync();
        var cambios = 0;
        vistaModelo.DesactivarCommand.CanExecuteChanged += (_, _) => cambios++;

        vistaModelo.AccionSeleccionada = vistaModelo.Acciones[0];
        Assert.False(vistaModelo.DesactivarCommand.CanExecute(null));

        cambios = 0;
        vistaModelo.AccionSeleccionada = vistaModelo.Acciones[1];
        Assert.True(vistaModelo.DesactivarCommand.CanExecute(null));
        Assert.NotEqual(0, cambios);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0054")]
    [Trait("Tecnica", "T-001")]
    public async Task ElFiltroPorEstadoYNombreSeAplicaAlBuscar()
    {
        _repositorio.Desactivar(1);
        var vistaModelo = await CrearAsync();

        vistaModelo.EstadoFiltro = "Inactivo";
        await vistaModelo.BuscarCommand.ExecuteAsync();
        Assert.Equal("Laxante", Assert.Single(vistaModelo.Acciones).Nombre);

        vistaModelo.Busqueda = "vita";
        await vistaModelo.BuscarCommand.ExecuteAsync();
        Assert.Empty(vistaModelo.Acciones);
        Assert.Equal("No se encontraron acciones terapéuticas.", vistaModelo.Mensaje);
    }

    private async Task<AccionesTerapeuticasViewModel> CrearAsync()
    {
        var sesion = new SesionSimulada();
        var vistaModelo = new AccionesTerapeuticasViewModel(
            new AccionesTerapeuticasServicio(_repositorio, sesion),
            _mensajes,
            sesion,
            () =>
            {
                _avisos++;
                return Task.CompletedTask;
            });
        await vistaModelo.ConsultarAsync();
        return vistaModelo;
    }
}
