using FarmasilApp.Modelo.ALV;
using FarmasilApp.Modelo.Configuracion;
using FarmasilApp.Modelo.DEV;
using FarmasilApp.Modelo.DOC;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.PAG;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.COT;
using FarmasilApp.Modelo.REA;
using FarmasilApp.Modelo.REP;
using FarmasilApp.Modelo.RES;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.USR;
using FarmasilApp.Modelo.VEN;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FarmasilApp.Modelo.Comun;

/// <summary>
/// Registro de las dependencias de la capa Modelo. La aplicación lo invoca una sola vez al arrancar (VP-00).
/// </summary>
public static class RegistroDependencias
{
    /// <summary>
    /// Cada servicio del Modelo y cada interfaz entre módulos se registra aquí. <c>ILotes</c> e <c>IDevoluciones</c>
    /// los registra la Persistencia, donde están sus implementaciones.
    /// </summary>
    public static IServiceCollection AgregarModelo(this IServiceCollection servicios)
    {
        servicios.AddTransient<AccionesTerapeuticasServicio>();
        servicios.AddTransient<AlertasServicio>();
        servicios.AddSingleton<CanalAvisosVencimientos>();
        servicios.AddTransient<EvaluacionVencimientosServicio>();
        servicios.AddSingleton<ProcesoDiarioVencimientos>();
        servicios.AddTransient<ComprobanteServicio>();
        servicios.AddTransient<DevolucionesServicio>();
        servicios.AddTransient<InventarioServicio>();
        servicios.AddTransient<LotesServicio>();
        servicios.AddTransient<MetodosPagoServicio>();
        servicios.AddTransient<ProveedoresServicio>();
        servicios.AddTransient<ReabastecimientoServicio>();
        servicios.AddTransient<CotizacionesServicio>();
        servicios.AddSingleton<GeneracionListaReabastecimiento>();
        servicios.AddTransient<ReportesServicio>();
        servicios.AddTransient<RestriccionesServicio>();
        servicios.AddTransient<UsuariosServicio>();
        servicios.AddTransient<VentaServicio>();

        // Aspecto de la aplicación (DEC-147): transversal, no es un módulo.
        servicios.AddTransient<ConfiguracionServicio>();

        // El hash no tiene estado: una sola instancia sirve a Usuarios y al inicio de sesión (#88).
        servicios.AddSingleton<IHashContrasenas, HashContrasenasPbkdf2>();

        // Contratos entre módulos (DEC-069): una línea por interfaz.
        servicios.TryAddSingleton(TimeProvider.System);
        // Sesión real (#88): una sola instancia para ISesion (los módulos) e IAutenticacion (inicio de sesión y ventana
        // principal).
        servicios.AddSingleton<SesionActual>();
        servicios.AddSingleton<ISesion>(proveedor => proveedor.GetRequiredService<SesionActual>());
        servicios.AddSingleton<IAutenticacion>(proveedor => proveedor.GetRequiredService<SesionActual>());
        // Consulta transversal de los nombres de usuario (DEC-123): no es una dependencia de negocio.
        servicios.AddSingleton<IUsuarios, UsuariosContrato>();
        servicios.AddSingleton<IPagos, MetodosPagoServicio>();
        servicios.AddSingleton<IRestricciones, RestriccionesServicio>();
        servicios.AddSingleton<IProveedores, ProveedoresContrato>();
        servicios.AddSingleton<IInventario, InventarioContrato>();
        servicios.AddSingleton<IVentas, VentasContrato>();
        servicios.AddSingleton<IReabastecimiento, ReabastecimientoServicio>();

        return servicios;
    }
}
