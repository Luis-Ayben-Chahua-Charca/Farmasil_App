using System.Windows;
using System.Windows.Markup;
using System.Windows.Threading;
using FarmasilApp.Vista.Comun;
using FarmasilApp.Modelo.ALV;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.REA;
using FarmasilApp.Modelo.REP;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.ALV;
using FarmasilApp.Persistencia.DEV;
using FarmasilApp.Persistencia.LOT;
using FarmasilApp.Vista.Principal;
using FarmasilApp.Vista.REP;
using FarmasilApp.VistaModelo.Comun;
using FarmasilApp.VistaModelo.Principal;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FarmasilApp.Vista;

/// <summary>
/// Punto de entrada de la aplicación WPF. Lee la configuración, registra las dependencias una sola vez
/// al arrancar (VP-00) y abre la ventana principal.
/// </summary>
public partial class App : Application
{
    private ServiceProvider? _proveedor;
    private CancellationTokenSource? _cancelacionProcesos;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // DEC-101: red de seguridad para que ningún enlace sin convertidor quede en en-US. El formato oficial de las
        // fechas y los montos es el de FormatoVisible; la cultura del proceso no se cambia.
        FrameworkElement.LanguageProperty.OverrideMetadata(
            typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(FormatoVisible.Cultura.IetfLanguageTag)));

        // appsettings.local.json es opcional y no se versiona: permite apuntar a otra instancia o base.
        var configuracion = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.local.json", optional: true)
            .Build();

        var servicios = new ServiceCollection();
        servicios.AgregarPersistencia(configuracion);
        servicios.AgregarModelo();
        servicios.AgregarLotesSql();
        servicios.AgregarDevolucionesSql();
        servicios.AgregarConsultaAlertasSql();
        servicios.AgregarVistaModelo();
        servicios.AddSingleton<IMensajeServicio, MensajeServicio>();
        // Issue #84: la interfaz pertenece a VistaModelo; la implementación WPF usa MigraDoc.
        servicios.AddSingleton<IPdfServicio, PdfServicio>();
        servicios.AddSingleton<IEscritorReporte, EscritorReportePdf>();
        servicios.AddSingleton<IAperturaArchivos, AperturaArchivos>();
        servicios.AddSingleton<MainWindow>();
        _proveedor = servicios.BuildServiceProvider();

        _proveedor.GetRequiredService<MainWindow>().Show();
        _proveedor.GetRequiredService<MainViewModel>()
            .ConfigurarContextoAvisos(new DispatcherSynchronizationContext(Dispatcher));

        // RNF-0010: los dos procesos programados se lanzan después de crear la ventana, sin bloquear el hilo WPF.
        // No requieren que se haya iniciado sesión (VP-00) y registran sus propios fallos, así que no se esperan.
        _cancelacionProcesos = new CancellationTokenSource();
        _ = _proveedor.GetRequiredService<ProcesoDiarioVencimientos>().EjecutarAsync(_cancelacionProcesos.Token);
        _ = _proveedor.GetRequiredService<GeneracionListaReabastecimiento>().EjecutarAsync(_cancelacionProcesos.Token);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        // Al cerrar se cancela el retraso periódico; no esperamos SQL bloqueando la interfaz.
        _cancelacionProcesos?.Cancel();
        _cancelacionProcesos?.Dispose();
        _proveedor?.Dispose();
        base.OnExit(e);
    }
}
