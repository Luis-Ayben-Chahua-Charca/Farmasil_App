using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.Seguridad;

namespace FarmasilApp.Pruebas.Seguridad;

/// <summary><see cref="ISesion.ExigirAlgunRol"/>: la única comprobación de varios roles (DEC-111).</summary>
public class ExigirAlgunRolPruebas
{
    [Theory]
    [InlineData(Rol.Administrador)]
    [InlineData(Rol.Tecnico)]
    public void UnRolDeLaListaNoLanza(Rol rol)
    {
        ISesion sesion = new SesionSimulada(rol);

        var excepcion = Record.Exception(() => sesion.ExigirAlgunRol(Rol.Administrador, Rol.Tecnico));

        Assert.Null(excepcion);
    }

    [Theory]
    [InlineData(Rol.Administrador, Rol.Tecnico)]
    [InlineData(Rol.Tecnico, Rol.Administrador)]
    public void UnRolFueraDeLaListaLanzaAccesoDenegado(Rol rolDeLaSesion, Rol rolExigido)
    {
        ISesion sesion = new SesionSimulada(rolDeLaSesion);

        Assert.Throws<AccesoDenegadoException>(() => sesion.ExigirAlgunRol(rolExigido));
    }

    [Fact]
    public void SinRolesNoSeAcepta()
    {
        ISesion sesion = new SesionSimulada();

        Assert.Throws<ArgumentException>(() => sesion.ExigirAlgunRol());
    }

    /// <summary>El rol de la sesión está en la lista y aun así se rechaza: un rol inexistente es un error de programación.</summary>
    [Fact]
    public void UnRolFueraDelDominioNoSeAcepta()
    {
        ISesion sesion = new SesionSimulada(Rol.Administrador);

        Assert.Throws<ArgumentOutOfRangeException>(() => sesion.ExigirAlgunRol(Rol.Administrador, (Rol)99));
    }

    /// <summary>La comprobación final es la de la propia sesión: si <see cref="ISesion.ExigirRol"/> deniega, se deniega.</summary>
    [Fact]
    public void SiLaSesionDeniegaSuPropioRolSeDeniega()
    {
        ISesion sesion = new SesionQueDeniega();

        Assert.Throws<AccesoDenegadoException>(() => sesion.ExigirAlgunRol(Rol.Administrador, Rol.Tecnico));
    }

    private sealed class SesionQueDeniega : ISesion
    {
        public SesionUsuario UsuarioActual { get; } = new() { IdUsuario = 1, Rol = Rol.Administrador };

        public void ExigirRol(Rol rol) => throw new AccesoDenegadoException("La sesión de prueba deniega el acceso.");
    }
}
