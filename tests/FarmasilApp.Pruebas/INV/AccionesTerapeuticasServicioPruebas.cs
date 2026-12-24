using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.Seguridad;

namespace FarmasilApp.Pruebas.INV;

/// <summary>ESP-0053 a ESP-0056: reglas de las acciones terapéuticas (DEC-136).</summary>
public sealed class AccionesTerapeuticasServicioPruebas
{
    [Fact]
    [Trait("Especificacion", "ESP-0053")]
    [Trait("Tecnica", "T-002")]
    public void CrearQuitaLosEspaciosSobrantes()
    {
        var repositorio = new RepositorioDeAccionesFalso();

        Servicio(repositorio).Crear("  Protector   gástrico ", EstadoRegistro.Activo);

        var accion = Assert.Single(repositorio.Acciones);
        Assert.Equal(("Protector gástrico", EstadoRegistro.Activo), (accion.Nombre, accion.Estado));
    }

    [Theory]
    [InlineData(null, MensajesAccionesTerapeuticas.NombreVacio)]
    [InlineData("  \t ", MensajesAccionesTerapeuticas.NombreVacio)]
    [InlineData("Analgésico; Antipirético", MensajesAccionesTerapeuticas.NombreConPuntoYComa)]
    [Trait("Especificacion", "ESP-0053")]
    [Trait("Especificacion", "ESP-0055")]
    [Trait("Tecnica", "T-001")]
    public void UnNombreNoValidoSeRechaza(string? nombre, string mensaje)
    {
        var servicio = Servicio(new RepositorioDeAccionesFalso("Laxante"));

        Assert.Equal(mensaje, Rechazo(() => servicio.Crear(nombre, EstadoRegistro.Activo)));
        Assert.Equal(mensaje, Rechazo(() => servicio.Actualizar(1, nombre, EstadoRegistro.Activo)));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0053")]
    [Trait("Tecnica", "T-001")]
    public void ElNombreAdmiteHasta150Caracteres()
    {
        var repositorio = new RepositorioDeAccionesFalso();

        Servicio(repositorio).Crear(new string('a', 150), EstadoRegistro.Activo);

        Assert.Single(repositorio.Acciones);
        Assert.Equal(
            MensajesAccionesTerapeuticas.NombreDemasiadoLargo,
            Rechazo(() => Servicio(repositorio).Crear(new string('b', 151), EstadoRegistro.Activo)));
    }

    /// <summary>Un nombre que solo cambia en mayúsculas o tildes es el mismo; si está inactiva, el mensaje lo dice.</summary>
    [Theory]
    [InlineData(EstadoRegistro.Activo, false)]
    [InlineData(EstadoRegistro.Inactivo, true)]
    [Trait("Especificacion", "ESP-0053")]
    [Trait("Especificacion", "ESP-0055")]
    [Trait("Tecnica", "T-001")]
    public void UnNombreRepetidoSeRechazaYAvisaSiEstaInactiva(EstadoRegistro estado, bool avisa)
    {
        var repositorio = new RepositorioDeAccionesFalso("Laxante");
        repositorio.Crear("Analgésico", estado);
        var servicio = Servicio(repositorio);

        var alCrear = Rechazo(() => servicio.Crear("ANALGESICO", EstadoRegistro.Activo));
        var alRenombrar = Rechazo(() => servicio.Actualizar(1, "analgesico", EstadoRegistro.Activo));

        Assert.Equal(alCrear, alRenombrar);
        Assert.Contains("«Analgésico»", alCrear, StringComparison.Ordinal);
        Assert.Equal(avisa, alCrear.Contains("inactiva", StringComparison.Ordinal));
        Assert.Equal(2, repositorio.Acciones.Count);
    }

    /// <summary>La acción no choca consigo misma al corregir su nombre, y actualizar el estado la reactiva.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0053")]
    [Trait("Tecnica", "T-001")]
    public void ActualizarCorrigeSoloLasTildesDeLaMismaAccionYLaReactiva()
    {
        var repositorio = new RepositorioDeAccionesFalso();
        repositorio.Crear("analgesico", EstadoRegistro.Inactivo);

        Servicio(repositorio).Actualizar(1, "Analgésico", EstadoRegistro.Activo);

        var accion = Assert.Single(repositorio.Acciones);
        Assert.Equal(("Analgésico", EstadoRegistro.Activo), (accion.Nombre, accion.Estado));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0055")]
    [Trait("Tecnica", "T-001")]
    public void SinEstadoNoSeGuarda()
    {
        var servicio = Servicio(new RepositorioDeAccionesFalso("Laxante"));

        Assert.Equal(MensajesAccionesTerapeuticas.EstadoInvalido, Rechazo(() => servicio.Crear("Antiácido", null)));
        Assert.Equal(MensajesAccionesTerapeuticas.EstadoInvalido, Rechazo(() => servicio.Actualizar(1, "Laxante", null)));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0056")]
    [Trait("Tecnica", "T-002")]
    public void DesactivarConservaLaAccion()
    {
        var repositorio = new RepositorioDeAccionesFalso("Laxante");

        Servicio(repositorio).Desactivar(1);

        Assert.Equal(EstadoRegistro.Inactivo, Assert.Single(repositorio.Acciones).Estado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0054")]
    [Trait("Tecnica", "T-001")]
    public void ConsultarSinAccionesNoFallaYCombinaNombreYEstado()
    {
        var repositorio = new RepositorioDeAccionesFalso();
        var servicio = Servicio(repositorio);
        Assert.Empty(servicio.Consultar());

        repositorio.Crear("Antiácido", EstadoRegistro.Activo);
        repositorio.Crear("Antibiótico", EstadoRegistro.Inactivo);
        repositorio.Crear("Laxante", EstadoRegistro.Activo);

        Assert.Equal(3, servicio.Consultar("  ").Count);
        Assert.Equal("Antiácido", Assert.Single(servicio.Consultar(" anti ", EstadoRegistro.Activo)).Nombre);
    }

    [Fact]
    [Trait("Especificacion", "RNF-0006")]
    [Trait("Tecnica", "T-012")]
    public void ElTecnicoNoAdministraLasAcciones()
    {
        var repositorio = new RepositorioDeAccionesFalso("Laxante");
        var servicio = Servicio(repositorio, Rol.Tecnico);

        Assert.Throws<AccesoDenegadoException>(() => servicio.Consultar());
        Assert.Throws<AccesoDenegadoException>(() => servicio.Crear("Antiácido", EstadoRegistro.Activo));
        Assert.Throws<AccesoDenegadoException>(() => servicio.Actualizar(1, "Antiácido", EstadoRegistro.Activo));
        Assert.Throws<AccesoDenegadoException>(() => servicio.Desactivar(1));
        Assert.Equal(("Laxante", EstadoRegistro.Activo), (repositorio.Acciones[0].Nombre, repositorio.Acciones[0].Estado));
    }

    private static string Rechazo(Action accion) => Assert.Throws<ReglaDeNegocioException>(accion).Message;

    private static AccionesTerapeuticasServicio Servicio(RepositorioDeAccionesFalso repositorio, Rol rol = Rol.Administrador) =>
        new(repositorio, new SesionSimulada(rol));
}
