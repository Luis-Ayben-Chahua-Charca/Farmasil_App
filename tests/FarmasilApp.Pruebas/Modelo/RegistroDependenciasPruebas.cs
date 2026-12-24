using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DEV;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.PAG;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.REA;
using FarmasilApp.Modelo.REP;
using FarmasilApp.Modelo.RES;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.USR;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.DEV;
using FarmasilApp.Persistencia.LOT;
using FarmasilApp.Pruebas.INV;
using FarmasilApp.Pruebas.PAG;
using FarmasilApp.Pruebas.PRV;
using FarmasilApp.Pruebas.REA;
using FarmasilApp.Pruebas.REP;
using FarmasilApp.Pruebas.RES;
using FarmasilApp.Pruebas.USR;
using FarmasilApp.Pruebas.VEN;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FarmasilApp.Pruebas.Modelo;

public class RegistroDependenciasPruebas
{
    /// <summary>Las interfaces entre módulos de DEC-069 y la implementación que usa la aplicación.</summary>
    public static TheoryData<Type, Type> Contratos => new()
    {
        { typeof(IPagos), typeof(MetodosPagoServicio) },
        { typeof(IRestricciones), typeof(RestriccionesServicio) },
        { typeof(IProveedores), typeof(ProveedoresContrato) },
        { typeof(IInventario), typeof(InventarioContrato) },
        { typeof(ILotes), typeof(LotesSql) },
        { typeof(IVentas), typeof(VentasContrato) },
        { typeof(IDevoluciones), typeof(DevolucionesContrato) },
        { typeof(IReabastecimiento), typeof(ReabastecimientoServicio) },
    };

    /// <summary>El mismo registro y el mismo orden que App.OnStartup (VP-00), con una base que no existe.</summary>
    private static ServiceCollection CrearServicios()
    {
        var configuracion = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:DB_FARMASIL"] = "Server=prueba;Database=DB_FARMASIL" })
            .Build();
        var servicios = new ServiceCollection();
        servicios.AgregarPersistencia(configuracion);
        servicios.AgregarModelo();
        servicios.AddSingleton<IEscritorReporte, EscenarioReportes>(); // El real está en la Vista (DEC-078).
        servicios.AddSingleton<FarmasilApp.Modelo.COT.IEscritorPedido, FarmasilApp.Pruebas.COT.EscenarioCotizaciones>();
        return servicios;
    }

    private static ServiceProvider CrearProveedor()
    {
        var servicios = CrearServicios();
        // Los repositorios de prueba sustituyen a los reales: la última registración gana.
        servicios.AddSingleton<IAccionesTerapeuticasRepositorio>(new RepositorioDeAccionesFalso());
        servicios.AddSingleton<IInventarioRepositorio, RepositorioDeInventarioFalso>();
        servicios.AddSingleton<IMetodosPagoRepositorio, RepositorioDeMetodosPagoFalso>();
        servicios.AddSingleton<IRestriccionesRepositorio, RepositorioDeRestriccionesFalso>();
        servicios.AddSingleton<IProveedoresRepositorio, RepositorioDeProveedoresFalso>();
        servicios.AddSingleton<IUsuariosRepositorio, RepositorioDeUsuariosFalso>();
        servicios.AddSingleton<IVentasRepositorio, RepositorioVentasFalso>();
        servicios.AddSingleton<IReabastecimientoRepositorio, RepositorioReabastecimientoFalso>();
        return servicios.BuildServiceProvider();
    }

    [Fact]
    public void AgregarModeloDevuelveLaMismaColeccion()
    {
        var servicios = new ServiceCollection();

        var resultado = servicios.AgregarModelo();

        Assert.Same(servicios, resultado);
    }

    [Fact]
    public void AgregarModeloRegistraInventarioServicio()
    {
        var servicios = new ServiceCollection();

        servicios.AgregarModelo();

        var registro = Assert.Single(
            servicios,
            servicio => servicio.ServiceType == typeof(InventarioServicio));

        Assert.Equal(ServiceLifetime.Transient, registro.Lifetime);
    }

    [Fact]
    public void AgregarModeloRegistraMetodosPagoServicio()
    {
        var servicios = new ServiceCollection();

        servicios.AgregarModelo();

        var registro = Assert.Single(
            servicios,
            servicio => servicio.ServiceType == typeof(MetodosPagoServicio));

        Assert.Equal(ServiceLifetime.Transient, registro.Lifetime);
    }

    [Fact]
    public void AgregarModeloRegistraRestriccionesServicio()
    {
        var servicios = new ServiceCollection();

        servicios.AgregarModelo();

        var registro = Assert.Single(
            servicios,
            servicio => servicio.ServiceType == typeof(RestriccionesServicio));

        Assert.Equal(ServiceLifetime.Transient, registro.Lifetime);
    }

    [Fact]
    public void AgregarModeloRegistraProveedoresServicio()
    {
        var servicios = new ServiceCollection();

        servicios.AgregarModelo();

        var registro = Assert.Single(
            servicios,
            servicio => servicio.ServiceType == typeof(ProveedoresServicio));

        Assert.Equal(ServiceLifetime.Transient, registro.Lifetime);
    }

    [Fact]
    public void AgregarModeloSePuedeEncadenarConLasOtrasCapas()
    {
        var servicios = new ServiceCollection();

        var excepcion = Record.Exception(() => servicios.AgregarModelo().AgregarModelo());

        Assert.Null(excepcion);
    }

    [Theory]
    [MemberData(nameof(Contratos))]
    public void CadaContratoSeRegistraUnaSolaVezConSuImplementacion(Type contrato, Type implementacion)
    {
        var servicios = CrearServicios();

        var registro = Assert.Single(servicios, servicio => servicio.ServiceType == contrato);
        Assert.Equal(implementacion, registro.ImplementationType);
        Assert.Equal(ServiceLifetime.Singleton, registro.Lifetime);
    }

    [Theory]
    [MemberData(nameof(Contratos))]
    public void CadaContratoSeResuelveYEsUnaUnicaInstancia(Type contrato, Type implementacion)
    {
        using var proveedor = CrearProveedor();

        var primera = proveedor.GetRequiredService(contrato);
        var segunda = proveedor.GetRequiredService(contrato);

        Assert.IsType(implementacion, primera);
        Assert.Same(primera, segunda);
    }

    [Fact]
    public void LaSesionRealEsUnaSolaInstanciaParaISesionEIAutenticacion()
    {
        using var proveedor = CrearProveedor();

        var sesion = proveedor.GetRequiredService<ISesion>();

        Assert.Same(sesion, proveedor.GetRequiredService<IAutenticacion>());
        Assert.False(((IAutenticacion)sesion).HaySesion);
    }

    [Fact]
    public void ElRelojEsElDelSistema()
    {
        using var proveedor = CrearProveedor();

        Assert.Same(TimeProvider.System, proveedor.GetRequiredService<TimeProvider>());
    }

    [Fact]
    public void InventarioServicioSeResuelveConIProveedores()
    {
        using var proveedor = CrearProveedor();

        var excepcion = Record.Exception(() => proveedor.GetRequiredService<InventarioServicio>());

        Assert.Null(excepcion);
    }

    [Fact]
    public void ElArranqueDeLaAplicacionResuelveTodasLasDependenciasDelModeloYLaPersistencia()
    {
        // ValidateOnBuild falla si a algún servicio le falta una dependencia.
        var servicios = CrearServicios();

        var excepcion = Record.Exception(() =>
        {
            using var proveedor = servicios.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
            proveedor.GetRequiredService<InventarioServicio>();
            proveedor.GetRequiredService<ProveedoresServicio>();
            proveedor.GetRequiredService<DevolucionesServicio>();
            proveedor.GetRequiredService<RestriccionesServicio>();
            proveedor.GetRequiredService<IRestricciones>();
        });

        Assert.Null(excepcion);
    }

    /// <summary>#112: las simuladas viven solo en las pruebas, así que la aplicación no puede registrar ninguna.</summary>
    [Fact]
    public void ElProductoNoContieneImplementacionesSimuladas()
    {
        var capas = new[]
        {
            typeof(IPagos).Assembly,
            typeof(OpcionesBaseDatos).Assembly,
            typeof(FarmasilApp.VistaModelo.Comun.ViewModelBase).Assembly,
        };

        Assert.DoesNotContain(
            capas.SelectMany(capa => capa.GetTypes()),
            tipo => tipo.Name.Contains("Simulad", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void RegistrarLaImplementacionRealDespuesDeAgregarModeloLaSustituye()
    {
        // El módulo dueño cambia la línea de su interfaz: la última registración gana.
        var servicios = new ServiceCollection();
        servicios.AgregarModelo();
        servicios.AddSingleton<IPagos, PagosDeOtroModulo>();
        using var proveedor = servicios.BuildServiceProvider();

        Assert.IsType<PagosDeOtroModulo>(proveedor.GetRequiredService<IPagos>());
    }

    private sealed class PagosDeOtroModulo : IPagos
    {
        public IReadOnlyList<MetodoPagoDto> MetodosActivos() => Array.Empty<MetodoPagoDto>();

        public IReadOnlyDictionary<int, string> NombresDeMetodos(IReadOnlyCollection<int> ids) => new Dictionary<int, string>();
    }
}
