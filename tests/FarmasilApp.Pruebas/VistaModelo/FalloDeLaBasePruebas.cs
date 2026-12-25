using System.Reflection;
using FarmasilApp.Modelo.COT;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.REP;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Persistencia;
using FarmasilApp.Pruebas.Configuracion;
using FarmasilApp.Pruebas.COT;
using FarmasilApp.Pruebas.REP;
using FarmasilApp.VistaModelo.Comun;
using FarmasilApp.VistaModelo.LOT;
using FarmasilApp.VistaModelo.Principal;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FarmasilApp.Pruebas.VistaModelo;

/// <summary>
/// HAL-079: con la base caída ninguna pantalla deja escapar el error de un comando. <see cref="AsyncRelayCommand"/> lo
/// lanzaría en el hilo de la interfaz y cerraría la aplicación. Usa los servicios y repositorios reales contra un puerto
/// donde no hay ningún servidor; no necesita SQL Server.
/// </summary>
public sealed class FalloDeLaBasePruebas
{
    private const string BaseInaccesible =
        "Server=tcp:127.0.0.1,1;Database=SIN_SERVIDOR;User ID=nadie;Password=nadie;" +
        "Connect Timeout=1;ConnectRetryCount=0;Pooling=false";

    [Fact]
    [Trait("Especificacion", "RNF-0009")]
    [Trait("Tecnica", "T-006")]
    public async Task NingunaPantallaDejaEscaparElErrorAlAbrirseNiAlUsarSusBotones()
    {
        using var proveedor = CrearProveedor();
        var modulos = proveedor.GetServices<ModuloMenu>().ToArray();
        Assert.Equal(14, modulos.Length);

        var escapes = await Task.WhenAll(modulos.Select(modulo => Task.Run(() => ErroresQueEscapan(proveedor, modulo))));

        Assert.Empty(escapes.SelectMany(errores => errores));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0042")]
    [Trait("Tecnica", "T-006")]
    public async Task LotesSigueAbiertoYAvisaSiNoPuedeLeerSusListas()
    {
        using var proveedor = CrearProveedor();
        var lotes = proveedor.GetRequiredService<LotesViewModel>();

        await lotes.InicializarCommand.ExecuteAsync();

        Assert.Equal(
            "No se pudieron cargar las listas de la ficha. No fue posible consultar las remesas.",
            lotes.Mensaje);
        Assert.Same(Assert.Single(lotes.MedicamentosFiltro), lotes.MedicamentoFiltro);
        Assert.True(lotes.BuscarCommand.CanExecute(null));
    }

    private static async Task<IReadOnlyList<string>> ErroresQueEscapan(IServiceProvider proveedor, ModuloMenu modulo)
    {
        var pantalla = proveedor.GetRequiredService(modulo.Pantalla);
        var comandos = pantalla.GetType()
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(propiedad => propiedad.PropertyType == typeof(AsyncRelayCommand))
            .OrderByDescending(propiedad => propiedad.Name == "InicializarCommand")
            .ToArray();
        Assert.NotEmpty(comandos);

        var escapes = new List<string>();
        foreach (var propiedad in comandos)
        {
            var comando = (AsyncRelayCommand)propiedad.GetValue(pantalla)!;
            if (await Record.ExceptionAsync(comando.ExecuteAsync) is { } error)
            {
                escapes.Add($"{modulo.Prefijo} {propiedad.Name}: {error.Message}");
            }
        }

        return escapes;
    }

    private static ServiceProvider CrearProveedor()
    {
        var servicios = new ServiceCollection();
        servicios.AgregarPersistencia(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"ConnectionStrings:{OpcionesBaseDatos.NombreCadena}"] = BaseInaccesible,
            })
            .Build());
        servicios.AgregarModelo();
        servicios.AgregarVistaModelo();
        servicios.AddSingleton<ISesion>(new SesionSimulada());
        servicios.AddSingleton<IMensajeServicio, MensajeServicioFalso>();
        servicios.AddSingleton<IAspectoServicio, AspectoServicioFalso>();
        servicios.AddSingleton<IPdfServicio, PdfServicioFalso>();
        servicios.AddSingleton<IAperturaArchivos, AperturaArchivosFalsa>();
        servicios.AddSingleton<IEscritorReporte>(new EscenarioReportes());
        servicios.AddSingleton<IEscritorPedido>(new EscenarioCotizaciones());
        return servicios.BuildServiceProvider();
    }
}
