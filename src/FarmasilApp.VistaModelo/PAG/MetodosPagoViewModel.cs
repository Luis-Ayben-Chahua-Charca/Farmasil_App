using System.Collections.ObjectModel;
using System.Diagnostics;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.PAG;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.PAG;

/// <summary>
/// VistaModelo de la pantalla única de Métodos de Pago (ESP-0017 a ESP-0020).
/// </summary>
/// <remarks>
/// Ficha (DEC-098): con un método seleccionado es de solo lectura hasta «Actualizar», «Crear» solo se habilita sin
/// selección (HAL-033) y en edición solo queda «Guardar cambios» (HAL-034). Para la Técnica es siempre de solo lectura.
/// Los estados los decide <see cref="EstadoFicha"/>.
/// </remarks>
public sealed class MetodosPagoViewModel : ViewModelBase
{
    public const string TodosLosEstados = "Todos";
    private const string EstadoPorDefecto = "Activo";

    private readonly MetodosPagoServicio _servicio;
    private readonly IMensajeServicio _mensajes;
    private readonly ISesion _sesion;

    private string? _busqueda;
    private string _estadoFiltro = TodosLosEstados;
    private MetodoPagoConsulta? _metodoSeleccionado;
    private string _nombreMetodo = string.Empty;
    private string _estadoFicha = EstadoPorDefecto;
    private string _mensaje = string.Empty;

    public MetodosPagoViewModel(
        MetodosPagoServicio servicio,
        IMensajeServicio mensajes,
        ISesion sesion)
    {
        _servicio = servicio ?? throw new ArgumentNullException(nameof(servicio));
        _mensajes = mensajes ?? throw new ArgumentNullException(nameof(mensajes));
        _sesion = sesion ?? throw new ArgumentNullException(nameof(sesion));

        Ficha = new EstadoFicha(
            rolPuedeCrear: () => EsAdministrador,
            rolPuedeModificar: () => EsAdministrador);
        Ficha.Cambio += (_, _) =>
        {
            Notificar(nameof(EnEdicion));
            NotificarComandos();
        };

        InicializarCommand = new AsyncRelayCommand(InicializarAsync);
        BuscarCommand = new AsyncRelayCommand(ConsultarAsync);
        CrearCommand = new AsyncRelayCommand(CrearAsync, () => Ficha.PuedeCrear);
        ActualizarCommand = new RelayCommand(IniciarEdicion, () => Ficha.PuedeIniciarEdicion);
        ConfirmarActualizacionCommand = new AsyncRelayCommand(
            ConfirmarActualizacionAsync,
            () => Ficha.PuedeGuardarCambios);
        EliminarCommand = new AsyncRelayCommand(DarDeBajaAsync, () => Ficha.PuedeDarDeBaja);
        LimpiarCommand = new RelayCommand(Limpiar);
    }

    /// <summary>Estado común de la ficha (DEC-098). La Vista enlaza <c>Ficha.Editable</c> a los campos.</summary>
    public EstadoFicha Ficha { get; }

    public ObservableCollection<MetodoPagoConsulta> Metodos { get; } = new();

    public IReadOnlyList<string> FiltrosEstado { get; } =
        new[] { TodosLosEstados, "Activo", "Inactivo" };

    public IReadOnlyList<string> EstadosFicha { get; } = new[] { "Activo", "Inactivo" };

    public AsyncRelayCommand InicializarCommand { get; }

    public AsyncRelayCommand BuscarCommand { get; }

    public AsyncRelayCommand CrearCommand { get; }

    public RelayCommand ActualizarCommand { get; }

    public AsyncRelayCommand ConfirmarActualizacionCommand { get; }

    public AsyncRelayCommand EliminarCommand { get; }

    /// <summary>PAG-BTN-LIMPIAR-METODO: vuelve a la ficha en blanco (DEC-097).</summary>
    public RelayCommand LimpiarCommand { get; }

    public bool EsAdministrador => _sesion.UsuarioActual.Rol == Rol.Administrador;

    public string? MotivoAccionesAdministrador =>
        EsAdministrador ? null : MensajesPermisos.SoloAdministrador;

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

    public MetodoPagoConsulta? MetodoSeleccionado
    {
        get => _metodoSeleccionado;
        set
        {
            if (!Establecer(ref _metodoSeleccionado, value))
            {
                return;
            }

            Ficha.Seleccionar(value is not null);
            CargarFicha(value);
        }
    }

    public string NombreMetodo
    {
        get => _nombreMetodo;
        set => Establecer(ref _nombreMetodo, value);
    }

    public string EstadoFicha
    {
        get => _estadoFicha;
        set => Establecer(ref _estadoFicha, value);
    }

    public bool EnEdicion => Ficha.EnEdicion;

    public string Mensaje
    {
        get => _mensaje;
        private set => Establecer(ref _mensaje, value);
    }

    private async Task InicializarAsync()
    {
        await ConsultarAsync();
    }

    private async Task ConsultarAsync()
    {
        try
        {
            var estado = ObtenerEstadoFiltro();
            var resultados = await Task.Run(
                () => _servicio.Consultar(Busqueda, estado));

            MostrarMetodos(resultados);
            Mensaje = Metodos.Count == 0
                ? "No se encontraron métodos de pago."
                : $"Métodos de pago encontrados: {Metodos.Count}.";
        }
        catch (ReglaDeNegocioException ex)
        {
            RegistrarError("Consulta", ex);
            MostrarMetodos(Array.Empty<MetodoPagoConsulta>());
            Mensaje = ex.Message;
        }
        catch (Exception ex)
        {
            RegistrarError("Consulta", ex);
            MostrarMetodos(Array.Empty<MetodoPagoConsulta>());
            Mensaje = MensajesMetodosPago.ErrorConsulta;
        }
    }

    private Task CrearAsync() => EjecutarAsync("Creación", async () =>
    {
        var nombre = NombreMetodo;
        var estado = EstadoFicha;

        await Task.Run(() => _servicio.Crear(nombre, estado));

        _mensajes.MostrarExito(MensajesMetodosPago.Titulo, MensajesMetodosPago.MetodoRegistrado);
        await RefrescarAsync();
    });

    private void IniciarEdicion()
    {
        if (MetodoSeleccionado is null)
        {
            return;
        }

        CargarFicha(MetodoSeleccionado);
        Ficha.IniciarEdicion();
    }

    private Task ConfirmarActualizacionAsync() => EjecutarAsync("Actualización", async () =>
    {
        if (MetodoSeleccionado is not { } metodo)
        {
            return;
        }

        var nombre = NombreMetodo;
        var estado = EstadoFicha;
        await Task.Run(() => _servicio.Actualizar(metodo.IdMetodoPago, nombre, estado));

        Ficha.TerminarEdicion();
        _mensajes.MostrarExito(MensajesMetodosPago.Titulo, MensajesMetodosPago.MetodoActualizado);
        await RefrescarAsync();
    });

    private Task DarDeBajaAsync() => EjecutarAsync("Baja", async () =>
    {
        if (MetodoSeleccionado is not { } metodo)
        {
            return;
        }

        if (!_mensajes.Confirmar("PAG", null, MensajesMetodosPago.ConfirmarBaja))
        {
            return;
        }

        await Task.Run(() => _servicio.DarDeBaja(metodo.IdMetodoPago));

        _mensajes.MostrarExito(MensajesMetodosPago.Titulo, MensajesMetodosPago.MetodoDadoDeBaja);
        await RefrescarAsync();
    });

    private async Task RefrescarAsync()
    {
        await ConsultarAsync();
    }

    private void MostrarMetodos(IReadOnlyList<MetodoPagoConsulta> metodos)
    {
        Metodos.Clear();
        foreach (var metodo in metodos)
        {
            Metodos.Add(metodo);
        }

        MetodoSeleccionado = null;
        CargarFicha(null);
    }

    private void CargarFicha(MetodoPagoConsulta? metodo)
    {
        NombreMetodo = metodo?.NombreMetodo ?? string.Empty;
        EstadoFicha = metodo?.Estado ?? EstadoPorDefecto;
    }

    private string? ObtenerEstadoFiltro()
    {
        return string.IsNullOrWhiteSpace(EstadoFiltro) || EstadoFiltro == TodosLosEstados
            ? null
            : EstadoFiltro;
    }

    private async Task EjecutarAsync(string operacion, Func<Task> accion)
    {
        try
        {
            await accion();
        }
        catch (ReglaDeNegocioException ex)
        {
            _mensajes.MostrarAdvertencia(MensajesMetodosPago.Titulo, ex.Message);
        }
        catch (AccesoDenegadoException ex)
        {
            RegistrarError(operacion, ex);
            _mensajes.MostrarError(MensajesMetodosPago.Titulo, MensajesPermisos.OperacionNoPermitida);
        }
        catch (Exception ex)
        {
            RegistrarError(operacion, ex);
            _mensajes.MostrarError(MensajesMetodosPago.Titulo, MensajesMetodosPago.ErrorOperacion);
        }
    }

    private static void RegistrarError(string operacion, Exception excepcion)
    {
        Trace.TraceError("[Métodos de pago] {0}: {1}", operacion, excepcion);
    }

    /// <summary>
    /// «Limpiar» (DEC-097, HAL-052): quita la selección de la tabla, vacía la ficha y descarta la edición en curso sin
    /// guardar, así que «Crear» vuelve a estar disponible. No pide confirmación ni escribe en la base.
    /// </summary>
    private void Limpiar()
    {
        MetodoSeleccionado = null;
        CargarFicha(null);
        Ficha.Reiniciar();
    }

    private void NotificarComandos()
    {
        CrearCommand.NotificarPuedeEjecutar();
        ActualizarCommand.NotificarPuedeEjecutar();
        ConfirmarActualizacionCommand.NotificarPuedeEjecutar();
        EliminarCommand.NotificarPuedeEjecutar();
    }
}
