using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DEV;
using FarmasilApp.Modelo.REP;
using FarmasilApp.Persistencia.DEV;
using FarmasilApp.Persistencia;
using FarmasilApp.Pruebas.REP;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FarmasilApp.Pruebas.DEV;

public sealed class RegistroDevolucionesSqlPruebas
{
    [Fact]
    public void AgregarDevolucionesSqlSustituyeElContratoPorLaImplementacionReal()
    {
        var configuracion = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DB_FARMASIL"] = "Server=prueba;Database=DB_FARMASIL",
            })
            .Build();

        var servicios = new ServiceCollection();
        servicios.AgregarPersistencia(configuracion);
        servicios.AgregarModelo();
        servicios.AddSingleton<IEscritorReporte, EscenarioReportes>(); // El real está en la Vista (DEC-078).
        servicios.AgregarDevolucionesSql();

        using var proveedor = servicios.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true,
        });

        Assert.IsType<DevolucionesContrato>(proveedor.GetRequiredService<IDevoluciones>());
        Assert.NotNull(proveedor.GetRequiredService<DevolucionesServicio>());
        Assert.Single(servicios, d => d.ServiceType == typeof(IDevoluciones));
    }

    [Fact]
    public void DevolucionesContratoExigeOpciones()
    {
        Assert.Throws<ArgumentNullException>(() => new DevolucionesContrato(null!));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void DevolucionesContratoRechazaIdLoteNoPositivo(int idLote)
    {
        var contrato = new DevolucionesContrato(new OpcionesBaseDatos("Server=prueba;Database=DB_FARMASIL"));

        Assert.Throws<ArgumentOutOfRangeException>(() => contrato.OrdenesPendientesDeRemesa(idLote));
    }
}
