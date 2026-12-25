using System.Diagnostics;
using FarmasilApp.Modelo.Configuracion;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.Configuracion;

/// <summary>
/// Aplica el aspecto guardado al arrancar y el que se guarda después (DEC-147). Hay una sola instancia, porque lo que se
/// guarda en la pantalla gana a una lectura del arranque que llegue tarde.
/// </summary>
/// <remarks>Se usa siempre desde el hilo de la interfaz.</remarks>
public sealed class AspectoDeLaAplicacion
{
    private readonly ConfiguracionServicio _servicio;
    private readonly IAspectoServicio _aspecto;
    private bool _guardado;

    public AspectoDeLaAplicacion(ConfiguracionServicio servicio, IAspectoServicio aspecto)
    {
        _servicio = servicio ?? throw new ArgumentNullException(nameof(servicio));
        _aspecto = aspecto ?? throw new ArgumentNullException(nameof(aspecto));
    }

    /// <summary>
    /// Espera la lectura como máximo <paramref name="plazo"/>, para que la ventana ya salga con su aspecto. Si tarda más, se
    /// abre con el predeterminado y el leído se aplica al llegar. Un fallo se registra y no impide abrir.
    /// </summary>
    /// <param name="enInterfaz">Ejecuta la acción en el hilo de la interfaz sin esperarla.</param>
    /// <returns>Termina cuando la lectura terminó y se atendió. Nunca lleva un error.</returns>
    public Task AplicarGuardado(TimeSpan plazo, Action<Action> enInterfaz)
    {
        ArgumentNullException.ThrowIfNull(enInterfaz);

        var lectura = Task.Run(Leer);
        if (lectura.Wait(plazo))
        {
            AplicarLeido(lectura.Result);
            return Task.CompletedTask;
        }

        return lectura.ContinueWith(
            terminada => enInterfaz(() => AplicarLeido(terminada.Result)), TaskScheduler.Default);
    }

    /// <summary>Guarda el aspecto y, solo si se guardó, lo aplica.</summary>
    public async Task GuardarAsync(Aspecto aspecto)
    {
        await Task.Run(() => _servicio.GuardarAspecto(aspecto));
        _guardado = true;
        _aspecto.Aplicar(aspecto);
    }

    private Aspecto? Leer()
    {
        try
        {
            return _servicio.LeerAspecto();
        }
        catch (Exception ex)
        {
            Trace.TraceError("[Configuración] Lectura del aspecto al arrancar: {0}", ex);
            return null;
        }
    }

    private void AplicarLeido(Aspecto? leido)
    {
        if (leido is not null && !_guardado)
        {
            _aspecto.Aplicar(leido);
        }
    }
}
