using System.Collections.ObjectModel;
using System.Diagnostics;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.REA;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.REA;

/// <summary>VistaModelo de la lista de reabastecimiento (ESP-0045 a ESP-0048). Solo la abre el Administrador.</summary>
/// <remarks>
/// Ficha (DEC-098, DEC-120): «Registrar en lista» solo se habilita sin selección. Con un ítem seleccionado, la ficha es
/// de solo lectura hasta «Actualizar ítem», y entonces solo se puede cambiar la prioridad (ESP-0047).
/// </remarks>
public sealed class ReabastecimientoViewModel : ViewModelBase
{
    private const string TodasLasPrioridades = "Todas";
    private const string TodosLosOrigenes = "Todos";

    private readonly ReabastecimientoServicio _servicio;
    private readonly IMensajeServicio _mensajes;

    private IReadOnlyList<MedicamentoReabastecible> _disponibles = Array.Empty<MedicamentoReabastecible>();
    private IReadOnlyList<MedicamentoReabastecible> _medicamentos = Array.Empty<MedicamentoReabastecible>();
    private string? _busqueda;
    private string _prioridadFiltro = TodasLasPrioridades;
    private string _origenFiltro = TodosLosOrigenes;
    private ItemReabastecimientoConsulta? _seleccionado;
    private MedicamentoReabastecible? _medicamentoFicha;
    private Prioridad _prioridadFicha = Prioridad.Normal;
    private string _mensaje = string.Empty;

    public ReabastecimientoViewModel(ReabastecimientoServicio servicio, IMensajeServicio mensajes)
    {
        _servicio = servicio ?? throw new ArgumentNullException(nameof(servicio));
        _mensajes = mensajes ?? throw new ArgumentNullException(nameof(mensajes));

        // El servicio vuelve a exigir el rol en cada operación.
        Ficha = new EstadoFicha(rolPuedeCrear: () => true, rolPuedeModificar: () => true);
        Ficha.Cambio += (_, _) => NotificarComandos();

        BuscarCommand = new AsyncRelayCommand(ConsultarAsync);
        CrearCommand = new AsyncRelayCommand(CrearAsync, () => Ficha.PuedeCrear);
        ActualizarCommand = new RelayCommand(() => Ficha.IniciarEdicion(), () => Ficha.PuedeIniciarEdicion);
        ConfirmarActualizacionCommand = new AsyncRelayCommand(ConfirmarActualizacionAsync, () => Ficha.PuedeGuardarCambios);
        EliminarCommand = new AsyncRelayCommand(EliminarAsync, () => Ficha.PuedeDarDeBaja);
        LimpiarCommand = new RelayCommand(Limpiar);
    }

    /// <summary>Estado común de la ficha (DEC-098).</summary>
    public EstadoFicha Ficha { get; }

    public ObservableCollection<ItemReabastecimientoConsulta> Items { get; } = new();

    public IReadOnlyList<string> PrioridadesFiltro { get; } =
        new[] { TodasLasPrioridades }.Concat(EtiquetasDominio.Rotulos<Prioridad>()).ToArray();

    public IReadOnlyList<string> OrigenesFiltro { get; } =
        new[] { TodosLosOrigenes }.Concat(EtiquetasDominio.Rotulos<OrigenReabastecimiento>()).ToArray();

    public IReadOnlyList<Prioridad> Prioridades { get; } = Enum.GetValues<Prioridad>();

    /// <summary>Carga la lista al abrir la pantalla y con «Buscar».</summary>
    public AsyncRelayCommand BuscarCommand { get; }

    public AsyncRelayCommand CrearCommand { get; }

    public RelayCommand ActualizarCommand { get; }

    public AsyncRelayCommand ConfirmarActualizacionCommand { get; }

    public AsyncRelayCommand EliminarCommand { get; }

    /// <summary>REA-BTN-LIMPIAR-ITEM: vuelve a la ficha en blanco (DEC-097, DEC-120).</summary>
    public RelayCommand LimpiarCommand { get; }

    public string? Busqueda
    {
        get => _busqueda;
        set => Establecer(ref _busqueda, value);
    }

    public string PrioridadFiltro
    {
        get => _prioridadFiltro;
        set => Establecer(ref _prioridadFiltro, value);
    }

    public string OrigenFiltro
    {
        get => _origenFiltro;
        set => Establecer(ref _origenFiltro, value);
    }

    public ItemReabastecimientoConsulta? Seleccionado
    {
        get => _seleccionado;
        set
        {
            if (!Establecer(ref _seleccionado, value))
            {
                return;
            }

            Ficha.Seleccionar(value is not null);
            CargarFicha();
        }
    }

    /// <summary>
    /// Opciones de REA-CMB-PRODUCTO: los medicamentos 'Disponible' para un alta, o solo el del ítem seleccionado, que
    /// puede haberse descontinuado después de entrar en la lista.
    /// </summary>
    public IReadOnlyList<MedicamentoReabastecible> Medicamentos
    {
        get => _medicamentos;
        private set => Establecer(ref _medicamentos, value);
    }

    public MedicamentoReabastecible? MedicamentoFicha
    {
        get => _medicamentoFicha;
        set
        {
            if (Establecer(ref _medicamentoFicha, value))
            {
                Notificar(nameof(CantidadSugerida));
            }
        }
    }

    public Prioridad PrioridadFicha
    {
        get => _prioridadFicha;
        set => Establecer(ref _prioridadFicha, value);
    }

    /// <summary>La del medicamento de la ficha; informativa, no se guarda (PEN-033).</summary>
    public int? CantidadSugerida => MedicamentoFicha?.CantidadSugerida;

    /// <summary>La del ítem seleccionado o, para un alta, la de hoy.</summary>
    public DateOnly FechaInclusion => Seleccionado?.FechaInclusion ?? _servicio.Hoy;

    /// <summary>El del ítem seleccionado o, para un alta, 'Manual'.</summary>
    public OrigenReabastecimiento Origen => Seleccionado?.Origen ?? OrigenReabastecimiento.Manual;

    public string Mensaje
    {
        get => _mensaje;
        private set => Establecer(ref _mensaje, value);
    }

    private async Task ConsultarAsync()
    {
        try
        {
            Prioridad? prioridad = EtiquetasDominio.TryValor<Prioridad>(PrioridadFiltro, out var p) ? p : null;
            OrigenReabastecimiento? origen =
                EtiquetasDominio.TryValor<OrigenReabastecimiento>(OrigenFiltro, out var o) ? o : null;

            // Los medicamentos se releen con la lista, para que su cantidad sugerida siga al stock.
            var (disponibles, items) = await Task.Run(
                () => (_servicio.Medicamentos(), _servicio.Consultar(Busqueda, prioridad, origen)));

            _disponibles = disponibles;
            Mostrar(items);
            Mensaje = items.Count == 0 ? MensajesReabastecimiento.SinResultados : string.Empty;
        }
        catch (AccesoDenegadoException ex)
        {
            RegistrarError("Consulta", ex);
            Mostrar(Array.Empty<ItemReabastecimientoConsulta>());
            Mensaje = MensajesReabastecimiento.AccesoDenegado;
        }
        catch (Exception ex)
        {
            RegistrarError("Consulta", ex);
            Mostrar(Array.Empty<ItemReabastecimientoConsulta>());
            Mensaje = MensajesReabastecimiento.ErrorConsulta;
        }
    }

    private Task CrearAsync() => EjecutarAsync("Registro", async () =>
    {
        await Task.Run(() => _servicio.Agregar(MedicamentoFicha?.IdProducto, PrioridadFicha));
        _mensajes.MostrarExito(MensajesReabastecimiento.Titulo, MensajesReabastecimiento.ItemAgregado);
        await ConsultarAsync();
    });

    private Task ConfirmarActualizacionAsync() => EjecutarAsync("Actualización", async () =>
    {
        if (Seleccionado is not { } item)
        {
            return;
        }

        await Task.Run(() => _servicio.ActualizarPrioridad(item.IdReabastecimiento, PrioridadFicha));
        _mensajes.MostrarExito(MensajesReabastecimiento.Titulo, MensajesReabastecimiento.ItemActualizado);
        await ConsultarAsync();
    });

    private Task EliminarAsync() => EjecutarAsync("Eliminación", async () =>
    {
        if (Seleccionado is not { } item
            || !_mensajes.Confirmar("REA", null, MensajesReabastecimiento.ConfirmarEliminacion))
        {
            return;
        }

        await Task.Run(() => _servicio.Eliminar(item.IdReabastecimiento));
        _mensajes.MostrarExito(MensajesReabastecimiento.Titulo, MensajesReabastecimiento.ItemEliminado);
        await ConsultarAsync();
    });

    /// <summary>
    /// «Limpiar» (DEC-097): quita la selección, vacía la ficha y descarta la edición sin guardar. No pide confirmación ni
    /// escribe en la base.
    /// </summary>
    private void Limpiar()
    {
        Seleccionado = null;
        CargarFicha();
        Ficha.Reiniciar();
    }

    private void Mostrar(IReadOnlyList<ItemReabastecimientoConsulta> items)
    {
        Items.Clear();
        foreach (var item in items)
        {
            Items.Add(item);
        }

        Limpiar();
    }

    private void CargarFicha()
    {
        if (Seleccionado is { } item)
        {
            var medicamento = new MedicamentoReabastecible
            {
                IdProducto = item.IdProducto,
                Nombre = item.NombreMedicamento,
                CantidadSugerida = item.CantidadSugerida,
            };
            Medicamentos = new[] { medicamento };
            MedicamentoFicha = medicamento;
            PrioridadFicha = item.Prioridad;
        }
        else
        {
            Medicamentos = _disponibles;
            MedicamentoFicha = null;
            PrioridadFicha = Prioridad.Normal;
        }

        Notificar(nameof(FechaInclusion));
        Notificar(nameof(Origen));
    }

    private void NotificarComandos()
    {
        CrearCommand.NotificarPuedeEjecutar();
        ActualizarCommand.NotificarPuedeEjecutar();
        ConfirmarActualizacionCommand.NotificarPuedeEjecutar();
        EliminarCommand.NotificarPuedeEjecutar();
    }

    private async Task EjecutarAsync(string operacion, Func<Task> accion)
    {
        try
        {
            await accion();
        }
        catch (ReglaDeNegocioException ex)
        {
            _mensajes.MostrarAdvertencia(MensajesReabastecimiento.Titulo, ex.Message);
        }
        catch (AccesoDenegadoException ex)
        {
            RegistrarError(operacion, ex);
            _mensajes.MostrarError(MensajesReabastecimiento.Titulo, MensajesReabastecimiento.AccesoDenegado);
        }
        catch (Exception ex)
        {
            RegistrarError(operacion, ex);
            _mensajes.MostrarError(MensajesReabastecimiento.Titulo, MensajesReabastecimiento.ErrorOperacion);
        }
    }

    private static void RegistrarError(string operacion, Exception excepcion) =>
        Trace.TraceError("[Reabastecimiento] {0}: {1}", operacion, excepcion);
}
