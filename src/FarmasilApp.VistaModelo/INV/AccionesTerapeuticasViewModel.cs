using System.Collections.ObjectModel;
using System.Diagnostics;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.INV;

/// <summary>
/// Pestaña «Acciones terapéuticas» de Inventario (ESP-0053 a ESP-0056, DEC-136), solo para el Administrador. La crea
/// <see cref="InventarioViewModel"/>, que actualiza la pestaña «Productos» después de cada cambio.
/// </summary>
/// <remarks>Ficha (DEC-098): los estados los decide <see cref="EstadoFicha"/>, como en las demás pantallas.</remarks>
public sealed class AccionesTerapeuticasViewModel : ViewModelBase
{
    public const string TodosLosEstados = "Todos";

    private const string Titulo = "Acciones terapéuticas";

    private static readonly string EstadoPorDefecto = EtiquetasDominio.Rotulo(EstadoRegistro.Activo);

    private readonly AccionesTerapeuticasServicio _servicio;
    private readonly IMensajeServicio _mensajes;
    private readonly ISesion _sesion;
    private readonly Func<Task> _alCambiar;

    private string? _busqueda;
    private string _estadoFiltro = TodosLosEstados;
    private AccionTerapeuticaDto? _accionSeleccionada;
    private string _nombreAccion = string.Empty;
    private string _estadoAccion = EstadoPorDefecto;
    private string _mensaje = string.Empty;

    /// <param name="alCambiar">Se espera después de crear, actualizar o desactivar una acción.</param>
    public AccionesTerapeuticasViewModel(
        AccionesTerapeuticasServicio servicio,
        IMensajeServicio mensajes,
        ISesion sesion,
        Func<Task> alCambiar)
    {
        _servicio = servicio ?? throw new ArgumentNullException(nameof(servicio));
        _mensajes = mensajes ?? throw new ArgumentNullException(nameof(mensajes));
        _sesion = sesion ?? throw new ArgumentNullException(nameof(sesion));
        _alCambiar = alCambiar ?? throw new ArgumentNullException(nameof(alCambiar));

        Ficha = new EstadoFicha(rolPuedeCrear: () => EsAdministrador, rolPuedeModificar: () => EsAdministrador);
        Ficha.Cambio += (_, _) => NotificarComandos();

        BuscarCommand = new AsyncRelayCommand(ConsultarAsync, () => EsAdministrador);
        CrearCommand = new AsyncRelayCommand(CrearAsync, () => Ficha.PuedeCrear);
        ActualizarCommand = new RelayCommand(IniciarEdicion, () => Ficha.PuedeIniciarEdicion);
        ConfirmarActualizacionCommand = new AsyncRelayCommand(ConfirmarActualizacionAsync, () => Ficha.PuedeGuardarCambios);
        DesactivarCommand = new AsyncRelayCommand(
            DesactivarAsync,
            () => Ficha.PuedeDarDeBaja && AccionSeleccionada is { Estado: EstadoRegistro.Activo });
        LimpiarCommand = new RelayCommand(Limpiar);
    }

    private bool EsAdministrador => _sesion.UsuarioActual.Rol == Rol.Administrador;

    public EstadoFicha Ficha { get; }

    public ObservableCollection<AccionTerapeuticaDto> Acciones { get; } = new();

    public IReadOnlyList<string> FiltrosEstado { get; } =
        [TodosLosEstados, .. EtiquetasDominio.Rotulos<EstadoRegistro>()];

    public IReadOnlyList<string> Estados { get; } = EtiquetasDominio.Rotulos<EstadoRegistro>();

    /// <summary>INV-BTN-LEER-ACCION (ESP-0054).</summary>
    public AsyncRelayCommand BuscarCommand { get; }

    /// <summary>INV-BTN-CREAR-ACCION (ESP-0053).</summary>
    public AsyncRelayCommand CrearCommand { get; }

    /// <summary>INV-BTN-ACTUALIZAR-ACCION (ESP-0055).</summary>
    public RelayCommand ActualizarCommand { get; }

    /// <summary>INV-BTN-CONFIRMAR-ACTUALIZACION-ACCION (ESP-0055).</summary>
    public AsyncRelayCommand ConfirmarActualizacionCommand { get; }

    /// <summary>INV-BTN-ELIMINAR-ACCION, «Desactivar» (ESP-0056). Una acción ya inactiva no se desactiva de nuevo.</summary>
    public AsyncRelayCommand DesactivarCommand { get; }

    /// <summary>INV-BTN-LIMPIAR-ACCION (DEC-097).</summary>
    public RelayCommand LimpiarCommand { get; }

    public string? Busqueda
    {
        get => _busqueda;
        set => Establecer(ref _busqueda, value);
    }

    public string EstadoFiltro
    {
        get => _estadoFiltro;
        set => Establecer(ref _estadoFiltro, value);
    }

    public AccionTerapeuticaDto? AccionSeleccionada
    {
        get => _accionSeleccionada;
        set
        {
            if (!Establecer(ref _accionSeleccionada, value))
            {
                return;
            }

            Ficha.Seleccionar(value is not null);
            CargarFicha(value);

            // Al pasar de una fila a otra la ficha no cambia de estado, pero «Desactivar» depende de la fila.
            NotificarComandos();
        }
    }

    public string NombreAccion
    {
        get => _nombreAccion;
        set => Establecer(ref _nombreAccion, value);
    }

    public string EstadoAccion
    {
        get => _estadoAccion;
        set => Establecer(ref _estadoAccion, value);
    }

    public string Mensaje
    {
        get => _mensaje;
        private set => Establecer(ref _mensaje, value);
    }

    /// <summary>Carga la tabla con los filtros elegidos. El Técnico no la consulta: su pestaña está deshabilitada.</summary>
    public async Task ConsultarAsync()
    {
        if (!EsAdministrador)
        {
            return;
        }

        try
        {
            var busqueda = Busqueda;
            EstadoRegistro? estado = EtiquetasDominio.TryValor<EstadoRegistro>(EstadoFiltro, out var elegido) ? elegido : null;

            Mostrar(await Task.Run(() => _servicio.Consultar(busqueda, estado)));
            Mensaje = Acciones.Count == 0
                ? "No se encontraron acciones terapéuticas."
                : $"Acciones terapéuticas encontradas: {Acciones.Count}.";
        }
        catch (Exception ex)
        {
            RegistrarError("Consulta", ex);
            Mostrar([]);
            Mensaje = "No se pudieron consultar las acciones terapéuticas. Inténtelo nuevamente.";
        }
    }

    private Task CrearAsync() => EjecutarAsync("Creación", async () =>
    {
        var nombre = NombreAccion;
        var estado = EstadoElegido;

        await Task.Run(() => _servicio.Crear(nombre, estado));
        await TerminarAsync(MensajesAccionesTerapeuticas.AccionRegistrada);
    });

    private void IniciarEdicion()
    {
        CargarFicha(AccionSeleccionada);
        Ficha.IniciarEdicion();
    }

    private Task ConfirmarActualizacionAsync() => EjecutarAsync("Actualización", async () =>
    {
        if (AccionSeleccionada is not { } accion)
        {
            return;
        }

        var nombre = NombreAccion;
        var estado = EstadoElegido;

        await Task.Run(() => _servicio.Actualizar(accion.IdAccion, nombre, estado));
        await TerminarAsync(MensajesAccionesTerapeuticas.AccionActualizada);
    });

    private Task DesactivarAsync() => EjecutarAsync("Desactivación", async () =>
    {
        if (AccionSeleccionada is not { } accion
            || !_mensajes.Confirmar("INV", null, MensajesAccionesTerapeuticas.ConfirmarDesactivacion(accion.Nombre)))
        {
            return;
        }

        await Task.Run(() => _servicio.Desactivar(accion.IdAccion));
        await TerminarAsync(MensajesAccionesTerapeuticas.AccionDesactivada);
    });

    private async Task TerminarAsync(string mensaje)
    {
        Ficha.TerminarEdicion();
        _mensajes.MostrarExito(Titulo, mensaje);
        await ConsultarAsync();
        await _alCambiar();
    }

    private EstadoRegistro? EstadoElegido =>
        EtiquetasDominio.TryValor<EstadoRegistro>(EstadoAccion, out var elegido) ? elegido : null;

    private void Mostrar(IReadOnlyList<AccionTerapeuticaDto> acciones)
    {
        Acciones.Clear();

        foreach (var accion in acciones)
        {
            Acciones.Add(accion);
        }

        Limpiar();
    }

    private void CargarFicha(AccionTerapeuticaDto? accion)
    {
        NombreAccion = accion?.Nombre ?? string.Empty;
        EstadoAccion = accion is null ? EstadoPorDefecto : EtiquetasDominio.Rotulo(accion.Estado);
    }

    /// <summary>
    /// «Limpiar» (DEC-097): quita la selección, vacía la ficha y descarta la edición sin guardar. No escribe en la base.
    /// </summary>
    private void Limpiar()
    {
        AccionSeleccionada = null;
        CargarFicha(null);
        Ficha.Reiniciar();
    }

    private void NotificarComandos()
    {
        CrearCommand.NotificarPuedeEjecutar();
        ActualizarCommand.NotificarPuedeEjecutar();
        ConfirmarActualizacionCommand.NotificarPuedeEjecutar();
        DesactivarCommand.NotificarPuedeEjecutar();
    }

    private async Task EjecutarAsync(string operacion, Func<Task> accion)
    {
        try
        {
            await accion();
        }
        catch (ReglaDeNegocioException ex)
        {
            _mensajes.MostrarAdvertencia(Titulo, ex.Message);
        }
        catch (AccesoDenegadoException ex)
        {
            RegistrarError(operacion, ex);
            _mensajes.MostrarError(Titulo, MensajesPermisos.OperacionNoPermitida);
        }
        catch (Exception ex)
        {
            RegistrarError(operacion, ex);
            _mensajes.MostrarError(Titulo, "No se pudo completar la operación. Inténtelo nuevamente.");
        }
    }

    private static void RegistrarError(string operacion, Exception excepcion) =>
        Trace.TraceError("[Acciones terapéuticas] {0}: {1}", operacion, excepcion);
}
