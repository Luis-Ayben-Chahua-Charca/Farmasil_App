using System.Diagnostics;

namespace FarmasilApp.Modelo.Comun;

/// <summary>
/// Ciclo común de los procesos programados de RNF-0010 (VL-03, VP-00, DEC-120): se ejecuta al iniciar la aplicación y
/// luego cada 24 horas mientras siga abierta, en un hilo de fondo. Un fallo no interrumpe la operación ni detiene el
/// ciclo: deja constancia y se reintenta en la siguiente vuelta.
/// </summary>
public abstract class ProcesoProgramado
{
    public static readonly TimeSpan Intervalo = TimeSpan.FromHours(24);

    private readonly string _nombre;
    private readonly Func<TimeSpan, CancellationToken, Task> _esperar;

    /// <param name="nombre">Cómo se identifica el proceso en la traza de un fallo.</param>
    /// <param name="esperar">La espera entre vueltas; las pruebas la controlan para no esperar un día.</param>
    protected ProcesoProgramado(string nombre, Func<TimeSpan, CancellationToken, Task> esperar)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nombre);
        _nombre = nombre;
        _esperar = esperar ?? throw new ArgumentNullException(nameof(esperar));
    }

    /// <summary>La espera real, con el reloj de la aplicación.</summary>
    protected static Func<TimeSpan, CancellationToken, Task> EsperaCon(TimeProvider reloj)
    {
        ArgumentNullException.ThrowIfNull(reloj);
        return (tiempo, cancelacion) => Task.Delay(tiempo, reloj, cancelacion);
    }

    public Task EjecutarAsync(CancellationToken cancelacion) => Task.Run(async () =>
    {
        while (!cancelacion.IsCancellationRequested)
        {
            try
            {
                // Lee y escribe en la base de forma sincrónica; nunca en el hilo de interfaz.
                Ejecutar();
            }
            catch (Exception ex)
            {
                Trace.TraceError("[RNF-0010] {0}: {1}", _nombre, ex);
            }

            try { await _esperar(Intervalo, cancelacion).ConfigureAwait(false); }
            catch (OperationCanceledException) when (cancelacion.IsCancellationRequested) { break; }
        }
    });

    /// <summary>Lo que hace el proceso en cada vuelta.</summary>
    protected abstract void Ejecutar();
}
