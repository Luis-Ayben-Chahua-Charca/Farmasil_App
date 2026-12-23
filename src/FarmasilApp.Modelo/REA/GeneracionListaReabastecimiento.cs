using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;

namespace FarmasilApp.Modelo.REA;

/// <summary>
/// RNF-0010, proceso 2 (VP-12, SEC-02): cada 15 días agrega a la lista los medicamentos 'Disponible' cuyo stock
/// vendible es inferior a su stock mínimo, y sube a 'Urgente' los que ya figuran y se agotaron (DEC-141). Nunca baja una
/// prioridad, cambia un origen ni retira un ítem, y no necesita una sesión iniciada.
/// </summary>
/// <remarks>
/// Comprueba en cada vuelta si ya pasaron los 15 días. La fecha se registra solo si la generación terminó sin error,
/// así que una que falla se reintenta en la vuelta siguiente (DEC-120).
/// </remarks>
public sealed class GeneracionListaReabastecimiento : ProcesoProgramado
{
    public const int DiasEntreGeneraciones = 15;

    private readonly IReabastecimientoRepositorio _repositorio;
    private readonly IInventario _inventario;
    private readonly IUltimaGeneracion _ultimaGeneracion;
    private readonly TimeProvider _reloj;

    public GeneracionListaReabastecimiento(
        IReabastecimientoRepositorio repositorio,
        IInventario inventario,
        IUltimaGeneracion ultimaGeneracion,
        TimeProvider reloj)
        : this(repositorio, inventario, ultimaGeneracion, reloj, EsperaCon(reloj))
    {
    }

    /// <summary>La espera inyectable permite verificar el ciclo con tiempo controlado.</summary>
    public GeneracionListaReabastecimiento(
        IReabastecimientoRepositorio repositorio,
        IInventario inventario,
        IUltimaGeneracion ultimaGeneracion,
        TimeProvider reloj,
        Func<TimeSpan, CancellationToken, Task> esperar)
        : base("Generación de la lista de reabastecimiento", esperar)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        _inventario = inventario ?? throw new ArgumentNullException(nameof(inventario));
        _ultimaGeneracion = ultimaGeneracion ?? throw new ArgumentNullException(nameof(ultimaGeneracion));
        _reloj = reloj ?? throw new ArgumentNullException(nameof(reloj));
    }

    protected override void Ejecutar() => GenerarSiCorresponde();

    /// <summary>Genera la lista si pasaron 15 días o más, o si no hay una fecha válida. Devuelve si la generó.</summary>
    public bool GenerarSiCorresponde()
    {
        var hoy = DateOnly.FromDateTime(_reloj.GetLocalNow().DateTime);

        // Una fecha futura no es válida: el reloj del equipo estuvo adelantado.
        if (_ultimaGeneracion.Leer() is { } ultima
            && ultima <= hoy
            && hoy.DayNumber - ultima.DayNumber < DiasEntreGeneraciones)
        {
            return false;
        }

        var medicamentos = _inventario.Medicamentos()
            .Where(medicamento => medicamento.Estado == EstadoProducto.Disponible)
            .ToArray();

        // Base todavía sin cargar: no se registra la fecha, para no dejar la lista 15 días sin generar.
        if (medicamentos.Length == 0)
        {
            return false;
        }

        var stock = _repositorio.StockVendible();
        var yaFiguran = _repositorio.Consultar().Select(item => item.IdProducto).ToHashSet();

        foreach (var medicamento in medicamentos.Where(medicamento => !yaFiguran.Contains(medicamento.IdProducto)))
        {
            var vendible = stock.GetValueOrDefault(medicamento.IdProducto);
            if (ReglaReabastecimiento.EstaBajoElMinimo(medicamento.StockMinimo, vendible))
            {
                // Si la dueña lo agregó mientras tanto, la unicidad lo rechaza: ya figura y se continúa (DEC-020).
                _repositorio.Agregar(
                    medicamento.IdProducto,
                    OrigenReabastecimiento.Automatico,
                    ReglaReabastecimiento.PrioridadAutomatica(vendible),
                    hoy);
            }
        }

        SubirAgotados(medicamentos, stock);

        _ultimaGeneracion.Registrar(hoy);
        return true;
    }

    // DEC-141. Se lee la lista otra vez para incluir lo que la dueña haya agregado durante la generación.
    private void SubirAgotados(IEnumerable<MedicamentoDto> disponibles, IReadOnlyDictionary<int, int> stock)
    {
        var agotados = disponibles
            .Select(medicamento => medicamento.IdProducto)
            .Where(id => ReglaReabastecimiento.PrioridadAutomatica(stock.GetValueOrDefault(id)) == Prioridad.Urgente)
            .ToHashSet();

        foreach (var item in _repositorio.Consultar()
            .Where(item => item.Prioridad != Prioridad.Urgente && agotados.Contains(item.IdProducto)))
        {
            _repositorio.ActualizarPrioridad(item.IdReabastecimiento, Prioridad.Urgente);
        }
    }
}
