using FarmasilApp.Modelo.Comun;
using FarmasilApp.VistaModelo.ALV;
using FarmasilApp.VistaModelo.Configuracion;
using FarmasilApp.VistaModelo.DEV;
using FarmasilApp.VistaModelo.INV;
using FarmasilApp.VistaModelo.LOT;
using FarmasilApp.VistaModelo.DOC;
using FarmasilApp.VistaModelo.Principal;
using FarmasilApp.VistaModelo.PAG;
using FarmasilApp.VistaModelo.PRV;
using FarmasilApp.VistaModelo.COT;
using FarmasilApp.VistaModelo.REA;
using FarmasilApp.VistaModelo.REP;
using FarmasilApp.VistaModelo.RES;
using FarmasilApp.VistaModelo.USR;
using FarmasilApp.VistaModelo.VEN;
using Microsoft.Extensions.DependencyInjection;

namespace FarmasilApp.VistaModelo.Comun;

/// <summary>
/// Registro de las dependencias de la capa VistaModelo. La aplicación lo invoca una sola vez al arrancar (VP-00).
/// Cada VistaModelo nueva se agrega aquí.
/// </summary>
public static class RegistroDependencias
{
    public static IServiceCollection AgregarVistaModelo(this IServiceCollection servicios)
    {
        servicios.AddSingleton<INavegacionServicio, NavegacionServicio>();

        servicios.AddSingleton<MainViewModel>();
        servicios.AddTransient<InicioSesionViewModel>();
        servicios.AddSingleton<AspectoDeLaAplicacion>();

        // Menú por rol: un módulo por línea, en el orden del catálogo, con su prefijo oficial (DEC-105) y los roles
        // que la matriz de permisos le concede para abrirlo. Los demás roles lo ven deshabilitado, con el motivo (DEC-075).
        servicios.AgregarModuloNavegable<VentaViewModel>("VEN", "Ventas", Rol.Administrador, Rol.Tecnico);
        servicios.AgregarModuloNavegable<ComprobantesViewModel>("DOC", "Notas de venta", Rol.Administrador, Rol.Tecnico);
        servicios.AgregarModuloNavegable<InventarioViewModel>("INV", "Inventario", Rol.Administrador, Rol.Tecnico);
        servicios.AgregarModuloNavegable<LotesViewModel>("LOT", "Lotes", Rol.Administrador, Rol.Tecnico);
        servicios.AgregarModuloNavegable<AlertasViewModel>("ALV", "Alertas de vencimiento", Rol.Administrador, Rol.Tecnico);
        servicios.AgregarModuloNavegable<MetodosPagoViewModel>("PAG", "Métodos de pago", Rol.Administrador, Rol.Tecnico);
        servicios.AgregarModuloNavegable<RestriccionesViewModel>("RES", "Restricciones de venta", Rol.Administrador, Rol.Tecnico);
        servicios.AgregarModuloNavegable<ReportesViewModel>("REP", "Reportes de ventas", Rol.Administrador);
        servicios.AgregarModuloNavegable<UsuariosViewModel>("USR", "Usuarios", Rol.Administrador);
        servicios.AgregarModuloNavegable<ProveedoresViewModel>("PRV", "Proveedores", Rol.Administrador);
        servicios.AgregarModuloNavegable<DevolucionesViewModel>("DEV", "Devoluciones a proveedores", Rol.Administrador);
        servicios.AgregarModuloNavegable<ReabastecimientoViewModel>("REA", "Reabastecimiento", Rol.Administrador);
        servicios.AgregarModuloNavegable<CotizacionesViewModel>("COT", "Cotizaciones", Rol.Administrador);

        // No es un módulo: es transversal, como el inicio de sesión (DEC-147), y va al pie de la barra (DEC-149).
        servicios.AgregarOpcion<ConfiguracionViewModel>("CFG", "Configuración", alPie: true, Rol.Administrador);

        return servicios;
    }

    /// <summary>
    /// Registra la VistaModelo de un módulo como transitoria y su opción del menú principal, con los roles que
    /// pueden abrirlo según la matriz de permisos. <paramref name="prefijo"/> es el prefijo oficial del módulo, explícito
    /// y no derivado del nombre de la clase: el botón del menú se identifica <c>&lt;prefijo&gt;-MNU-MODULO</c> (DEC-105).
    /// No se registra la VistaModelo otra vez con <c>AddTransient</c>.
    /// </summary>
    public static IServiceCollection AgregarModuloNavegable<TViewModel>(
        this IServiceCollection servicios,
        string prefijo,
        string nombre,
        params Rol[] rolesPermitidos)
        where TViewModel : ViewModelBase =>
        servicios.AgregarOpcion<TViewModel>(prefijo, nombre, alPie: false, rolesPermitidos);

    private static IServiceCollection AgregarOpcion<TViewModel>(
        this IServiceCollection servicios,
        string prefijo,
        string nombre,
        bool alPie,
        params Rol[] rolesPermitidos)
        where TViewModel : ViewModelBase
    {
        ArgumentNullException.ThrowIfNull(servicios);

        servicios.AddTransient<TViewModel>();
        servicios.AddSingleton(proveedor =>
            new ModuloMenu(
                prefijo,
                nombre,
                typeof(TViewModel),
                () => proveedor.GetRequiredService<INavegacionServicio>().NavegarA<TViewModel>(),
                rolesPermitidos)
            {
                AlPie = alPie,
            });

        return servicios;
    }
}
