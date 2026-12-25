using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.Configuracion;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Pruebas.USR;
using FarmasilApp.Pruebas.VistaModelo;
using FarmasilApp.VistaModelo.Configuracion;

namespace FarmasilApp.Pruebas.Configuracion;

/// <summary>DEC-147: quién cambia el aspecto, cuándo se aplica y qué pasa si no se puede leer.</summary>
[Trait("Decision", "DEC-147")]
public sealed class ConfiguracionPruebas
{
    private static readonly TimeSpan Holgado = TimeSpan.FromSeconds(30);
    private static readonly Aspecto TurquesaOscuro = new(EstiloAspecto.Turquesa, ModoOscuro: true);

    private readonly RepositorioDeConfiguracionFalso _repositorio = new();
    private readonly AspectoServicioFalso _aspecto = new();
    private readonly MensajeServicioFalso _mensajes = new();

    [Fact]
    public void ElAspectoSeLeeSinSesionYNoSeGuardaSinElla()
    {
        var servicio = new ConfiguracionServicio(
            _repositorio, new SesionActual(new RepositorioDeUsuariosFalso(), new HashContrasenasPbkdf2()));

        Assert.Equal(new Aspecto(EstiloAspecto.Violeta, false), servicio.LeerAspecto());
        Assert.Throws<AccesoDenegadoException>(() => servicio.GuardarAspecto(TurquesaOscuro));
    }

    [Fact]
    [Trait("Especificacion", "RNF-0006")]
    public void SoloElAdministradorLoGuarda()
    {
        Assert.Throws<AccesoDenegadoException>(() => Servicio(Rol.Tecnico).GuardarAspecto(TurquesaOscuro));
        Assert.Equal(Aspecto.Predeterminado, _repositorio.Guardado);

        Servicio().GuardarAspecto(TurquesaOscuro);
        Assert.Equal(TurquesaOscuro, _repositorio.Guardado);
    }

    [Fact]
    public void UnEstiloQueNoExisteSeRechaza() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Servicio().GuardarAspecto(new Aspecto((EstiloAspecto)99, false)));

    [Fact]
    public void AlArrancarSeAplicaElGuardadoAntesDeSeguir()
    {
        _repositorio.Guardado = TurquesaOscuro;

        Aplicacion().AplicarGuardado(Holgado, _ => Assert.Fail("Llegó a tiempo: no se deja para después."));

        Assert.Equal(new[] { TurquesaOscuro }, _aspecto.Aplicados);
    }

    [Fact]
    [Trait("Tecnica", "T-006")]
    public void SiNoSePuedeLeerNoFallaNiCambiaElPredeterminado()
    {
        _repositorio.Error = new InvalidOperationException("sin base");

        Aplicacion().AplicarGuardado(Holgado, accion => accion());

        Assert.Empty(_aspecto.Aplicados);
    }

    [Theory]
    [Trait("Tecnica", "T-006")]
    [InlineData(false)]
    [InlineData(true)]
    public async Task UnaLecturaTardiaSeAplicaAlLlegarSalvoQueFalle(bool falla)
    {
        _repositorio.Guardado = TurquesaOscuro;
        _repositorio.Lectura.Reset();

        var pendiente = Aplicacion().AplicarGuardado(TimeSpan.Zero, accion => accion());
        Assert.False(pendiente.IsCompleted);
        Assert.Empty(_aspecto.Aplicados);

        _repositorio.Error = falla ? new InvalidOperationException("sin base") : null;
        _repositorio.Lectura.Set();
        await pendiente.WaitAsync(Holgado);

        Assert.Equal(falla ? Array.Empty<Aspecto>() : new[] { TurquesaOscuro }, _aspecto.Aplicados);
    }

    [Fact]
    [Trait("Tecnica", "T-006")]
    public async Task UnaLecturaTardiaNoPisaLoQueSeGuardoMientrasTanto()
    {
        var aplicacion = Aplicacion();
        _repositorio.Lectura.Reset();
        var pendiente = aplicacion.AplicarGuardado(TimeSpan.Zero, accion => accion());

        await aplicacion.GuardarAsync(TurquesaOscuro);
        _repositorio.Lectura.Set();
        await pendiente.WaitAsync(Holgado);

        Assert.Equal(new[] { TurquesaOscuro }, _aspecto.Aplicados);
    }

    [Fact]
    public async Task LaPantallaMuestraElGuardadoYElegirNoAplicaNada()
    {
        _repositorio.Guardado = TurquesaOscuro;
        var pantalla = await AbrirAsync();

        Assert.Equal(
            new[] { "Gris", "Azul y blanco", "Violeta Reumed", "Turquesa", "Marrón" },
            pantalla.Estilos.Select(tarjeta => tarjeta.Nombre));
        Assert.Equal((EstiloAspecto.Turquesa, true), (pantalla.EstiloElegido.Estilo, pantalla.ModoOscuro));
        Assert.All(pantalla.Estilos, tarjeta => Assert.Equal(new Aspecto(tarjeta.Estilo, true), tarjeta.Muestra));

        pantalla.EstiloElegido = pantalla.Estilos[0];
        pantalla.ModoOscuro = false;

        Assert.All(pantalla.Estilos, tarjeta => Assert.False(tarjeta.Muestra.ModoOscuro));
        Assert.Empty(_aspecto.Aplicados);
        Assert.Equal(TurquesaOscuro, _repositorio.Guardado);
    }

    [Fact]
    public async Task GuardarYRestablecerGuardanYAplicanAlMomento()
    {
        var pantalla = await AbrirAsync();
        pantalla.EstiloElegido = pantalla.Estilos.Single(tarjeta => tarjeta.Estilo == EstiloAspecto.Turquesa);
        pantalla.ModoOscuro = true;

        await pantalla.GuardarCommand.ExecuteAsync();
        Assert.Equal(TurquesaOscuro, _repositorio.Guardado);

        await pantalla.RestablecerCommand.ExecuteAsync();
        Assert.Equal(Aspecto.Predeterminado, _repositorio.Guardado);
        Assert.Equal((EstiloAspecto.Violeta, false), (pantalla.EstiloElegido.Estilo, pantalla.ModoOscuro));

        Assert.Equal(new[] { TurquesaOscuro, Aspecto.Predeterminado }, _aspecto.Aplicados);
        Assert.Equal(
            new[] { MensajesConfiguracion.Guardada, MensajesConfiguracion.Restablecida },
            _mensajes.Exitos.Select(exito => exito.Mensaje));
    }

    [Theory]
    [Trait("Tecnica", "T-006")]
    [InlineData(Rol.Administrador, MensajesConfiguracion.ErrorGuardado)]
    [InlineData(Rol.Tecnico, MensajesPermisos.OperacionNoPermitida)]
    public async Task LoQueNoSeGuardaNoSeAplicaYSeAvisa(Rol rol, string aviso)
    {
        var pantalla = await AbrirAsync(rol);
        _repositorio.Error = new InvalidOperationException("sin base");
        pantalla.EstiloElegido = pantalla.Estilos[0];

        await pantalla.GuardarCommand.ExecuteAsync();

        Assert.Empty(_aspecto.Aplicados);
        Assert.Empty(_mensajes.Exitos);
        Assert.Equal((MensajesConfiguracion.Titulo, aviso), Assert.Single(_mensajes.Errores));
        Assert.Equal(EstiloAspecto.Gris, pantalla.EstiloElegido.Estilo);
    }

    [Fact]
    [Trait("Tecnica", "T-006")]
    public async Task SiLaPantallaNoPuedeLeerLoDiceYPermiteGuardar()
    {
        _repositorio.Error = new InvalidOperationException("sin base");
        var pantalla = await AbrirAsync();
        Assert.Equal(MensajesConfiguracion.ErrorLectura, pantalla.Mensaje);

        _repositorio.Error = null;
        await pantalla.GuardarCommand.ExecuteAsync();

        Assert.Empty(pantalla.Mensaje);
        Assert.Single(_aspecto.Aplicados);
    }

    /// <summary>DEC-148: con la base sin actualizar no se invita a guardar, y al volver a abrir con la base al día se puede.</summary>
    [Theory]
    [Trait("Decision", "DEC-148")]
    [Trait("Tecnica", "T-006")]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SiLaBaseNoEstaActualizadaLoDiceYNoDejaGuardar(bool seSabeAlGuardar)
    {
        var sinTabla = new ConfiguracionNoDisponibleException(new InvalidOperationException("sin tabla"));
        _repositorio.Error = seSabeAlGuardar ? new InvalidOperationException("sin conexión") : sinTabla;
        var pantalla = await AbrirAsync();
        Assert.Equal(seSabeAlGuardar, pantalla.PuedeCambiar);

        _repositorio.Error = sinTabla;
        await pantalla.GuardarCommand.ExecuteAsync();

        Assert.Equal(MensajesConfiguracion.BaseSinActualizar, pantalla.Mensaje);
        Assert.False(pantalla.PuedeCambiar);
        Assert.False(pantalla.GuardarCommand.CanExecute(null));
        Assert.False(pantalla.RestablecerCommand.CanExecute(null));
        Assert.Empty(_aspecto.Aplicados);

        _repositorio.Error = null;
        await pantalla.InicializarCommand.ExecuteAsync();
        Assert.Empty(pantalla.Mensaje);
        Assert.True(pantalla.GuardarCommand.CanExecute(null));
    }

    private ConfiguracionServicio Servicio(Rol rol = Rol.Administrador) => new(_repositorio, new SesionSimulada(rol));

    private AspectoDeLaAplicacion Aplicacion() => new(Servicio(), _aspecto);

    private async Task<ConfiguracionViewModel> AbrirAsync(Rol rol = Rol.Administrador)
    {
        var servicio = Servicio(rol);
        var pantalla = new ConfiguracionViewModel(servicio, new AspectoDeLaAplicacion(servicio, _aspecto), _mensajes);
        await pantalla.InicializarCommand.ExecuteAsync();
        return pantalla;
    }
}
