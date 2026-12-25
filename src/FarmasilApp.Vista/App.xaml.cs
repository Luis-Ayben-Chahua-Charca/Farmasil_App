using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Threading;
using FarmasilApp.Vista.Comun;
using FarmasilApp.Modelo.COT;
using FarmasilApp.Vista.COT;
using FarmasilApp.Modelo.ALV;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.REA;
using FarmasilApp.Modelo.REP;
using FarmasilApp.Persistencia;
using FarmasilApp.Vista.Principal;
using FarmasilApp.Vista.REP;
using FarmasilApp.VistaModelo.Comun;
using FarmasilApp.VistaModelo.Configuracion;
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
    /// <summary>Lo que se espera el aspecto guardado antes de abrir con el predeterminado (DEC-147).</summary>
    private static readonly TimeSpan PlazoDelAspecto = TimeSpan.FromSeconds(1);

    private ServiceProvider? _proveedor;
    private CancellationTokenSource? _cancelacionProcesos;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // DEC-145: antes que nada, para que un fallo al arrancar también se registre y se avise. Todavía no hay contenedor.
        var errores = AtenderErrores();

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
        servicios.AgregarVistaModelo();
        servicios.AddSingleton<IMensajeServicio, MensajeServicio>();
        servicios.AddSingleton<IAspectoServicio, AspectoServicio>();
        // Issue #84: la interfaz pertenece a VistaModelo; la implementación WPF usa MigraDoc.
        servicios.AddSingleton<IPdfServicio, PdfServicio>();
        servicios.AddSingleton<IEscritorReporte, EscritorReportePdf>();
        servicios.AddSingleton<IEscritorPedido, EscritorPedidoPdf>();
        servicios.AddSingleton<IAperturaArchivos, AperturaArchivos>();
        servicios.AddSingleton<MainWindow>();
        _proveedor = servicios.BuildServiceProvider();

        _ = _proveedor.GetRequiredService<AspectoDeLaAplicacion>()
            .AplicarGuardado(PlazoDelAspecto, accion => Dispatcher.BeginInvoke(accion));
        _proveedor.GetRequiredService<MainWindow>().Show();
        errores.Iniciada = true;
        _proveedor.GetRequiredService<MainViewModel>()
            .ConfigurarContextoAvisos(new DispatcherSynchronizationContext(Dispatcher));

        // RNF-0010: los dos procesos programados se lanzan después de crear la ventana, sin bloquear el hilo WPF.
        // No requieren que se haya iniciado sesión (VP-00) y registran sus propios fallos, así que no se esperan.
        _cancelacionProcesos = new CancellationTokenSource();
        _ = _proveedor.GetRequiredService<ProcesoDiarioVencimientos>().EjecutarAsync(_cancelacionProcesos.Token);
        _ = _proveedor.GetRequiredService<GeneracionListaReabastecimiento>().EjecutarAsync(_cancelacionProcesos.Token);
    }

    private AtencionErrores AtenderErrores()
    {
        Trace.Listeners.Add(new RegistroEnArchivo(RegistroEnArchivo.CarpetaPredeterminada, TimeProvider.System));

        var mensajes = new MensajeServicio();
        var errores = new AtencionErrores(
            TimeProvider.System, aviso => mensajes.MostrarError(AtencionErrores.Titulo, aviso), Shutdown);

        DispatcherUnhandledException += (_, evento) =>
        {
            evento.Handled = true;
            errores.Atender(evento.Exception);
        };

        // Los errores de otros hilos solo se registran.
        AppDomain.CurrentDomain.UnhandledException += (_, evento) =>
            Trace.TraceError("[Error no controlado en otro hilo] {0}", evento.ExceptionObject);
        TaskScheduler.UnobservedTaskException += (_, evento) =>
            Trace.TraceError("[Tarea con error sin atender] {0}", evento.Exception);

        return errores;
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
