using FarmasilApp.Modelo.DEV;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.PAG;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.REA;
using FarmasilApp.Modelo.RES;
using FarmasilApp.Modelo.USR;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.ALV;
using FarmasilApp.Persistencia.DEV;
using FarmasilApp.Persistencia.INV;
using FarmasilApp.Persistencia.LOT;
using FarmasilApp.Persistencia.PAG;
using FarmasilApp.Persistencia.PRV;
using FarmasilApp.Persistencia.REA;
using FarmasilApp.Persistencia.RES;
using FarmasilApp.Persistencia.USR;
using FarmasilApp.Persistencia.VEN;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FarmasilApp.Pruebas.Persistencia;

public class RegistroDependenciasPruebas
{
    private static IConfiguration Configuracion(string? cadena)
    {
        var valores = new Dictionary<string, string?>();
        if (cadena is not null)
        {
            valores["ConnectionStrings:DB_FARMASIL"] = cadena;
        }

        return new ConfigurationBuilder().AddInMemoryCollection(valores).Build();
    }

    [Fact]
    public void RegistraLasOpcionesConLaCadenaDeLaConfiguracion()
    {
        var servicios = new ServiceCollection();

        servicios.AgregarPersistencia(Configuracion("Server=prueba;Database=DB_FARMASIL"));

        using var proveedor = servicios.BuildServiceProvider();
        var opciones = proveedor.GetRequiredService<OpcionesBaseDatos>();
        Assert.Equal("Server=prueba;Database=DB_FARMASIL", opciones.CadenaConexion);
    }

    [Fact]
    public void LasOpcionesSonUnaUnicaInstancia()
    {
        var servicios = new ServiceCollection();
        servicios.AgregarPersistencia(Configuracion("Server=prueba"));

        using var proveedor = servicios.BuildServiceProvider();

        Assert.Same(
            proveedor.GetRequiredService<OpcionesBaseDatos>(),
            proveedor.GetRequiredService<OpcionesBaseDatos>());
    }

    [Fact]
    public void SiFaltaLaCadenaFallaConUnMensajeQueNombraLaClave()
    {
        var servicios = new ServiceCollection();

        var excepcion = Assert.Throws<InvalidOperationException>(
            () => servicios.AgregarPersistencia(Configuracion(null)));

        Assert.Contains("DB_FARMASIL", excepcion.Message);
        Assert.Contains("ConnectionStrings", excepcion.Message);
    }

    [Fact]
    public void SiLaCadenaEstaEnBlancoFalla()
    {
        var servicios = new ServiceCollection();

        Assert.Throws<InvalidOperationException>(() => servicios.AgregarPersistencia(Configuracion("   ")));
    }

    [Fact]
    public void LaConfiguracionEsObligatoria()
    {
        var servicios = new ServiceCollection();

        Assert.Throws<ArgumentNullException>(() => servicios.AgregarPersistencia(null!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void LasOpcionesRechazanUnaCadenaVacia(string? cadena)
    {
        Assert.Throws<ArgumentException>(() => new OpcionesBaseDatos(cadena!));
    }

    [Fact]
    public void AgregarPersistenciaRegistraInventarioRepositorio()
    {
        var servicios = new ServiceCollection();

        servicios.AgregarPersistencia(Configuracion("Server=prueba"));

        var registro = Assert.Single(
            servicios,
            servicio => servicio.ServiceType == typeof(IInventarioRepositorio));

        Assert.Equal(typeof(InventarioRepositorio), registro.ImplementationType);
        Assert.Equal(ServiceLifetime.Transient, registro.Lifetime);
    }

    [Fact]
    public void AgregarPersistenciaRegistraAccionesTerapeuticasRepositorio()
    {
        var servicios = new ServiceCollection();

        servicios.AgregarPersistencia(Configuracion("Server=prueba"));

        var registro = Assert.Single(
            servicios,
            servicio => servicio.ServiceType == typeof(IAccionesTerapeuticasRepositorio));

        Assert.Equal(typeof(AccionesTerapeuticasRepositorio), registro.ImplementationType);
        Assert.Equal(ServiceLifetime.Transient, registro.Lifetime);
    }

    [Fact]
    public void AgregarPersistenciaRegistraMetodosPagoRepositorio()
    {
        var servicios = new ServiceCollection();

        servicios.AgregarPersistencia(Configuracion("Server=prueba"));

        var registro = Assert.Single(
            servicios,
            servicio => servicio.ServiceType == typeof(IMetodosPagoRepositorio));

        Assert.Equal(typeof(MetodosPagoRepositorio), registro.ImplementationType);
        Assert.Equal(ServiceLifetime.Transient, registro.Lifetime);
    }

    [Fact]
    public void AgregarPersistenciaRegistraProveedoresRepositorio()
    {
        var servicios = new ServiceCollection();

        servicios.AgregarPersistencia(Configuracion("Server=prueba"));

        var registro = Assert.Single(
            servicios,
            servicio => servicio.ServiceType == typeof(IProveedoresRepositorio));

        Assert.Equal(typeof(ProveedoresRepositorio), registro.ImplementationType);
        Assert.Equal(ServiceLifetime.Transient, registro.Lifetime);
    }

    [Fact]
    public void AgregarPersistenciaRegistraRestriccionesRepositorio()
    {
        var servicios = new ServiceCollection();

        servicios.AgregarPersistencia(Configuracion("Server=prueba"));

        var registro = Assert.Single(
            servicios,
            servicio => servicio.ServiceType == typeof(IRestriccionesRepositorio));

        Assert.Equal(typeof(RestriccionesRepositorio), registro.ImplementationType);
        Assert.Equal(ServiceLifetime.Transient, registro.Lifetime);
    }

    [Fact]
    public void AgregarPersistenciaRegistraUsuariosRepositorio()
    {
        var servicios = new ServiceCollection();

        servicios.AgregarPersistencia(Configuracion("Server=prueba"));

        var registro = Assert.Single(
            servicios,
            servicio => servicio.ServiceType == typeof(IUsuariosRepositorio));

        Assert.Equal(typeof(UsuariosRepositorio), registro.ImplementationType);
        Assert.Equal(ServiceLifetime.Transient, registro.Lifetime);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-006")]
    public void AgregarPersistenciaRegistraDevolucionesRepositorio()
    {
        var servicios = new ServiceCollection();

        servicios.AgregarPersistencia(Configuracion("Server=prueba"));

        var registro = Assert.Single(
            servicios,
            servicio => servicio.ServiceType == typeof(IDevolucionesRepositorio));

        Assert.Equal(typeof(DevolucionesRepositorio), registro.ImplementationType);
        Assert.Equal(ServiceLifetime.Transient, registro.Lifetime);
    }

    [Fact]
    public void AgregarPersistenciaRegistraLoDeReabastecimiento()
    {
        var servicios = new ServiceCollection();

        servicios.AgregarPersistencia(Configuracion("Server=prueba"));

        using var proveedor = servicios.BuildServiceProvider();
        Assert.IsType<ReabastecimientoRepositorio>(proveedor.GetRequiredService<IReabastecimientoRepositorio>());
        Assert.IsType<UltimaGeneracionArchivo>(proveedor.GetRequiredService<IUltimaGeneracion>());
        Assert.EndsWith(Path.Combine("FARMASIL", "procesos.json"), UltimaGeneracionArchivo.RutaPredeterminada);
    }

    [Fact]
    public void AgregarPersistenciaRegistraVentasRepositorio()
    {
        var servicios = new ServiceCollection();

        servicios.AgregarPersistencia(Configuracion("Server=prueba"));

        var registro = Assert.Single(
            servicios,
            servicio => servicio.ServiceType == typeof(IVentasRepositorio));

        Assert.Equal(typeof(VentasRepositorio), registro.ImplementationType);
        Assert.Equal(ServiceLifetime.Transient, registro.Lifetime);
    }

    /// <summary>
    /// DEC-094: los repositorios que comparten una transacción con otro módulo reciben ContextoTransaccionSql solo por
    /// inyección. Un constructor que creara su propio contexto rompería la atomicidad sin aviso.
    /// </summary>
    [Theory]
    [InlineData(typeof(AlertasRepositorio))]
    [InlineData(typeof(DevolucionesRepositorio))]
    [InlineData(typeof(VentasRepositorio))]
    [InlineData(typeof(LotesRepositorio))]
    [InlineData(typeof(InventarioRepositorio))]
    public void LosRepositoriosCoordinadoresSoloRecibenElContextoPorInyeccion(Type repositorio)
    {
        var constructor = Assert.Single(repositorio.GetConstructors());

        Assert.Contains(constructor.GetParameters(), p => p.ParameterType == typeof(ContextoTransaccionSql));
    }
}
