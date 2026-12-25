using System.Diagnostics;

namespace FarmasilApp.VistaModelo.Comun;

/// <summary>
/// Última red para el error que ninguna VistaModelo controló (DEC-145): lo registra, avisa sin el texto técnico y deja la
/// aplicación abierta. La cierra si todavía no se mostró la ventana principal o si los errores se repiten.
/// </summary>
/// <remarks>Se usa siempre desde el hilo de la interfaz.</remarks>
public sealed class AtencionErrores
{
    public const string Titulo = NombreAplicacion.Visible;

    /// <summary>No dice que la operación falló: el error puede salir después de guardar.</summary>
    public const string Inesperado =
        "Ocurrió un error inesperado. Antes de repetir la operación, revise si quedó registrada. " +
        "Si el error vuelve a aparecer, cierre " + NombreAplicacion.Visible + " y vuelva a abrir la aplicación.";

    public const string Repetido =
        "El error se repite y " + NombreAplicacion.Visible +
        " se cerrará. Al volver a abrir la aplicación, revise si la última operación quedó registrada.";

    public const string SinIniciar =
        NombreAplicacion.Visible + " no pudo iniciarse. Avise a la persona responsable del sistema.";

    private const int ErroresParaCerrar = 3;
    private static readonly TimeSpan Plazo = TimeSpan.FromMinutes(1);

    private readonly TimeProvider _reloj;
    private readonly Action<string> _avisar;
    private readonly Action _cerrar;
    private readonly Queue<DateTimeOffset> _recientes = new();
    private bool _avisando;
    private bool _cerrando;

    /// <param name="avisar">Muestra el aviso y vuelve cuando se cierra.</param>
    public AtencionErrores(TimeProvider reloj, Action<string> avisar, Action cerrar)
    {
        _reloj = reloj ?? throw new ArgumentNullException(nameof(reloj));
        _avisar = avisar ?? throw new ArgumentNullException(nameof(avisar));
        _cerrar = cerrar ?? throw new ArgumentNullException(nameof(cerrar));
    }

    /// <summary>Indica que la ventana principal ya se mostró. Antes de eso, un error impide usar la aplicación.</summary>
    public bool Iniciada { get; set; }

    public void Atender(Exception error)
    {
        ArgumentNullException.ThrowIfNull(error);
        Trace.TraceError("[Error no controlado] {0}", error);

        var ahora = _reloj.GetUtcNow();
        _recientes.Enqueue(ahora);
        while (ahora - _recientes.Peek() > Plazo)
        {
            _recientes.Dequeue();
        }

        if (_avisando || _cerrando)
        {
            return;
        }

        _cerrando = !Iniciada || _recientes.Count >= ErroresParaCerrar;
        _avisando = true;
        try
        {
            _avisar(!Iniciada ? SinIniciar : _cerrando ? Repetido : Inesperado);
        }
        finally
        {
            _avisando = false;
            if (_cerrando)
            {
                _cerrar();
            }
        }
    }
}
