using FarmasilApp.Modelo.ALV;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DEV;
using FarmasilApp.Modelo.DOC;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.PAG;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.REA;
using FarmasilApp.Modelo.RES;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.USR;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.Pruebas.ALV;
using FarmasilApp.Pruebas.DOC;
using FarmasilApp.Pruebas.INV;
using FarmasilApp.Pruebas.PAG;
using FarmasilApp.Pruebas.PRV;
using FarmasilApp.Pruebas.REA;
using FarmasilApp.Pruebas.RES;
using FarmasilApp.Pruebas.USR;
using FarmasilApp.Pruebas.VEN;
using FarmasilApp.VistaModelo.Comun;
using FarmasilApp.VistaModelo.DEV;
using FarmasilApp.VistaModelo.DOC;
using FarmasilApp.VistaModelo.INV;
using FarmasilApp.VistaModelo.LOT;
using FarmasilApp.VistaModelo.PAG;
using FarmasilApp.VistaModelo.Principal;
using FarmasilApp.VistaModelo.PRV;
using FarmasilApp.VistaModelo.RES;
using FarmasilApp.VistaModelo.USR;
using Microsoft.Extensions.DependencyInjection;

namespace FarmasilApp.Pruebas.VistaModelo;

/// <summary>
/// OBS-001: <c>MotivoAccionesAdministrador</c> se calcula con el rol de la sesión y no avisa si la sesión cambia.
/// No hace falta, porque la pantalla no sobrevive al cambio de sesión: cerrar sesión lleva al inicio de sesión, y al
/// volver al módulo la navegación crea una VistaModelo nueva, que lee el rol de la sesión nueva. Estas pruebas lo
/// comprueban con la sesión y la navegación reales, en los siete módulos que tienen el motivo.
/// </summary>
public class CambioDeSesionPruebas
{
    private const string Contrasena = "Farmasil2026!";

    public static TheoryData<Type> ModulosConMotivo => new()
    {
        typeof(InventarioViewModel),
        typeof(LotesViewModel),
        typeof(MetodosPagoViewModel),
        typeof(RestriccionesViewModel),
        typeof(ProveedoresViewModel),
        typeof(DevolucionesViewModel),
        typeof(ComprobantesViewModel),
    };

    [Theory]
    [MemberData(nameof(ModulosConMotivo))]
    [Trait("Especificacion", "RNF-0006")]
    [Trait("Tecnica", "T-012")]
    public async Task AlCambiarDeAdministradorATecnicaElModuloSeReconstruyeConElMotivo(Type modulo)
    {
        using var proveedor = CrearProveedor();
        var principal = proveedor.GetRequiredService<MainViewModel>();

        await IniciarSesionAsync(principal, "admin");
        var deLaAdministradora = Abrir(principal, modulo);
        Assert.Null(Motivo(deLaAdministradora));

        principal.CerrarSesionCommand.Execute(null);
        await IniciarSesionAsync(principal, "tecnico");
        var deLaTecnica = Abrir(principal, modulo);

        Assert.NotSame(deLaAdministradora, deLaTecnica);
        Assert.False(string.IsNullOrWhiteSpace(Motivo(deLaTecnica)));
    }

    [Theory]
    [MemberData(nameof(ModulosConMotivo))]
    [Trait("Especificacion", "RNF-0006")]
    [Trait("Tecnica", "T-012")]
    public async Task AlCambiarDeTecnicaAAdministradorElModuloSeReconstruyeSinMotivo(Type modulo)
    {
        using var proveedor = CrearProveedor();
        var principal = proveedor.GetRequiredService<MainViewModel>();

        await IniciarSesionAsync(principal, "tecnico");
        var deLaTecnica = Abrir(principal, modulo);
        Assert.False(string.IsNullOrWhiteSpace(Motivo(deLaTecnica)));

        principal.CerrarSesionCommand.Execute(null);
        await IniciarSesionAsync(principal, "admin");
        var deLaAdministradora = Abrir(principal, modulo);

        Assert.NotSame(deLaTecnica, deLaAdministradora);
        Assert.Null(Motivo(deLaAdministradora));
    }

    private static ViewModelBase Abrir(MainViewModel principal, Type modulo)
    {
        typeof(INavegacionServicio)
            .GetMethod(nameof(INavegacionServicio.NavegarA))!
            .MakeGenericMethod(modulo)
            .Invoke(principal.Navegacion, null);

        var actual = principal.Navegacion.Actual;
        Assert.IsType(modulo, actual);
        return actual!;
    }

    private static string? Motivo(ViewModelBase vistaModelo) =>
        (string?)vistaModelo.GetType().GetProperty("MotivoAccionesAdministrador")!.GetValue(vistaModelo);

    private static async Task IniciarSesionAsync(MainViewModel principal, string usuario)
    {
        var inicio = Assert.IsType<InicioSesionViewModel>(principal.Navegacion.Actual);
        inicio.NombreUsuario = usuario;
        inicio.Contrasena = Contrasena;

        await inicio.IniciarSesionCommand.ExecuteAsync();
    }

    private static ServiceProvider CrearProveedor()
    {
        var servicios = new ServiceCollection();
        servicios.AgregarModelo();
        servicios.AddSingleton<IProveedoresRepositorio, RepositorioDeProveedoresFalso>();
        servicios.AddSingleton<IAlertasRepositorio, AlertasRepositorioFalso>();
        servicios.AddSingleton<IAccionesTerapeuticasRepositorio>(new RepositorioDeAccionesFalso());
        servicios.AddSingleton<IInventarioRepositorio, RepositorioDeInventarioFalso>();
        servicios.AddSingleton<ILotesRepositorio, RegistroDependenciasPruebas.RepositorioLotesFalso>();
        servicios.AddSingleton<IDevolucionesRepositorio, RegistroDependenciasPruebas.RepositorioDevolucionesFalso>();
        servicios.AddSingleton<IVentasRepositorio, RepositorioVentasFalso>();
        servicios.AddSingleton<ILotes, LotesSimulado>();
        servicios.AddSingleton<IDevoluciones, DevolucionesSimulado>();
        servicios.AddSingleton<IReabastecimientoRepositorio, RepositorioReabastecimientoFalso>();
        servicios.AddSingleton<IUltimaGeneracion, UltimaGeneracionFalsa>();
        servicios.AddSingleton<IComprobanteRepositorio, ComprobanteRepositorioFalso>();
        servicios.AddSingleton<IMetodosPagoRepositorio, RepositorioDeMetodosPagoFalso>();
        servicios.AddSingleton<IRestriccionesRepositorio, RepositorioDeRestriccionesFalso>();
        servicios.AddSingleton<IMensajeServicio, MensajeServicioFalso>();
        servicios.AddSingleton<IPdfServicio, PdfServicioFalso>();
        servicios.AddSingleton<IAperturaArchivos, FarmasilApp.Pruebas.REP.AperturaArchivosFalsa>();
        servicios.AgregarVistaModelo();

        // La sesión real, con una cuenta activa por rol: las VistaModelo leen el rol de aquí al crearse.
        var usuarios = new RepositorioDeUsuariosFalso();
        usuarios.Agregar("admin", Rol.Administrador, EstadoRegistro.Activo, HashDeContrasenasFalso.HashDe(Contrasena));
        usuarios.Agregar("tecnico", Rol.Tecnico, EstadoRegistro.Activo, HashDeContrasenasFalso.HashDe(Contrasena));
        servicios.AddSingleton<IUsuariosRepositorio>(usuarios);
        servicios.AddSingleton<IHashContrasenas, HashDeContrasenasFalso>();
        servicios.AddSingleton<SesionActual>();
        servicios.AddSingleton<ISesion>(p => p.GetRequiredService<SesionActual>());
        servicios.AddSingleton<IAutenticacion>(p => p.GetRequiredService<SesionActual>());

        return servicios.BuildServiceProvider();
    }
}
