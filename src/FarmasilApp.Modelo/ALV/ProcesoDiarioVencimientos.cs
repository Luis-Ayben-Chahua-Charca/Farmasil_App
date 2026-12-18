using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.ALV;

/// <summary>
/// RNF-0010, proceso 1 (VP-04): evalúa los vencimientos en cada vuelta del ciclo. Si falla, no se publica el aviso.
/// </summary>
public sealed class ProcesoDiarioVencimientos : ProcesoProgramado
{
    private readonly EvaluacionVencimientosServicio _evaluador;

    public ProcesoDiarioVencimientos(EvaluacionVencimientosServicio evaluador, TimeProvider reloj)
        : this(evaluador, EsperaCon(reloj))
    {
    }

    /// <summary>La espera inyectable permite verificar 24 h con tiempo controlado, sin esperar un día.</summary>
    public ProcesoDiarioVencimientos(EvaluacionVencimientosServicio evaluador,
        Func<TimeSpan, CancellationToken, Task> esperar)
        : base("Evaluación de vencimientos", esperar)
    {
        _evaluador = evaluador ?? throw new ArgumentNullException(nameof(evaluador));
    }

    protected override void Ejecutar() => _evaluador.Evaluar();
}
