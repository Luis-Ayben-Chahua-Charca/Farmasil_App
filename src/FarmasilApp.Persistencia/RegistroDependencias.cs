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
using FarmasilApp.Modelo.USR;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.Persistencia.ALV;
using FarmasilApp.Persistencia.Configuracion;
using FarmasilApp.Persistencia.DEV;
using FarmasilApp.Persistencia.DOC;
using FarmasilApp.Persistencia.INV;
using FarmasilApp.Persistencia.LOT;
using FarmasilApp.Persistencia.PAG;
using FarmasilApp.Persistencia.PRV;
using FarmasilApp.Persistencia.COT;
using FarmasilApp.Persistencia.REA;
using FarmasilApp.Persistencia.REP;
using FarmasilApp.Persistencia.RES;
using FarmasilApp.Persistencia.USR;
using FarmasilApp.Persistencia.VEN;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FarmasilApp.Persistencia;

/// <summary>
/// Registro de las dependencias de la capa Persistencia. La aplicación lo invoca una sola vez al arrancar (VP-00).
/// Cada repositorio nuevo se agrega aquí, y los contratos entre módulos que viven en esta capa.
/// </summary>
public static class RegistroDependencias
{
    public static IServiceCollection AgregarPersistencia(this IServiceCollection servicios, IConfiguration configuracion)
    {
        ArgumentNullException.ThrowIfNull(configuracion);

        var cadena = configuracion.GetConnectionString(OpcionesBaseDatos.NombreCadena);
        if (string.IsNullOrWhiteSpace(cadena))
        {
            throw new InvalidOperationException(
                $"Falta la cadena de conexión '{OpcionesBaseDatos.NombreCadena}' en la sección ConnectionStrings de appsettings.json.");
        }

        servicios.AddSingleton(new OpcionesBaseDatos(cadena));
        servicios.AddSingleton<ContextoTransaccionSql>();
        servicios.AddTransient<IAlertasRepositorio, AlertasRepositorio>();
        servicios.AddTransient<IComprobanteRepositorio, ComprobanteRepositorio>();
        servicios.AddTransient<IConfiguracionRepositorio, ConfiguracionRepositorio>();
        servicios.AddTransient<IDevolucionesRepositorio, DevolucionesRepositorio>();
        servicios.AddTransient<IAccionesTerapeuticasRepositorio, AccionesTerapeuticasRepositorio>();
        servicios.AddTransient<IInventarioRepositorio, InventarioRepositorio>();
        servicios.AddTransient<ILotesRepositorio, LotesRepositorio>();
        servicios.AddTransient<IMetodosPagoRepositorio, MetodosPagoRepositorio>();
        servicios.AddTransient<IProveedoresRepositorio, ProveedoresRepositorio>();
        servicios.AddTransient<IReabastecimientoRepositorio, ReabastecimientoRepositorio>();
        servicios.AddTransient<ICotizacionesRepositorio, CotizacionesRepositorio>();
        servicios.AddTransient<IArchivoCotizaciones>(_ => new ArchivoCotizaciones());
        servicios.AddSingleton<IUltimaGeneracion>(proveedor => new UltimaGeneracionArchivo(
            proveedor.GetRequiredService<OpcionesBaseDatos>(),
            UltimaGeneracionArchivo.RutaPredeterminada));
        servicios.AddTransient<IReportesRepositorio, ReportesRepositorio>();
        servicios.AddTransient<IArchivoReportes>(_ => new ArchivoReportes());
        servicios.AddTransient<IRestriccionesRepositorio, RestriccionesRepositorio>();
        servicios.AddTransient<IUsuariosRepositorio, UsuariosRepositorio>();
        servicios.AddTransient<IVentasRepositorio, VentasRepositorio>();

        // Contratos entre módulos que se resuelven con SQL propio (DEC-069); los demás los registra AgregarModelo.
        servicios.AddSingleton<ILotes, LotesSql>();
        servicios.AddSingleton<IDevoluciones, DevolucionesContrato>();
        return servicios;
    }
}
