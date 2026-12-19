using FarmasilApp.Modelo.ALV;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.REP;
using FarmasilApp.Persistencia.ALV;
using FarmasilApp.Persistencia;
using FarmasilApp.Pruebas.REP;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FarmasilApp.Pruebas.ALV;

public sealed class RegistroAlertasSqlPruebas
{
    [Fact]
    public void ArranqueResuelveElServicioAlvSinCambiarContratoGlobalDeLotes()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(
            new Dictionary<string, string?> { ["ConnectionStrings:DB_FARMASIL"] = "Server=prueba;Database=DB_FARMASIL" })
            .Build();
        var servicios = new ServiceCollection();
        servicios.AgregarPersistencia(config);
        servicios.AgregarModelo();
        servicios.AddSingleton<IEscritorReporte, EscenarioReportes>(); // El real está en la Vista (DEC-078).
        servicios.AgregarConsultaAlertasSql();

        using var proveedor = servicios.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true,
        });

        Assert.IsType<LotesSimulado>(proveedor.GetRequiredService<ILotes>());
        Assert.NotNull(proveedor.GetRequiredService<AlertasServicio>());
        Assert.Single(servicios, d => d.ServiceType == typeof(AlertasServicio));
    }
}
