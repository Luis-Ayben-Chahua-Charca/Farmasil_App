using System.Collections.ObjectModel;
using System.Diagnostics;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.RES;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.RES;

/// <summary>
/// VistaModelo de Restricciones de venta (ESP-0029 a ESP-0032).
/// </summary>
/// <remarks>
/// Ficha (DEC-098): con una restricción seleccionada es de solo lectura hasta «Actualizar», «Crear» solo se habilita
/// sin selección (HAL-036) y en edición solo queda «Guardar cambios» (HAL-037). Para la Técnica es siempre de solo
/// lectura. Los estados los decide <see cref="EstadoFicha"/>.
/// </remarks>
public sealed class RestriccionesViewModel : ViewModelBase
{
    private const string Todos = "Todos";
    private const string TipoPorDefecto = "Informativa";
    private const string EstadoPorDefecto = "Activo";

    private readonly RestriccionesServicio _servicio;
    private readonly IMensajeServicio _mensajes;
    private readonly ISesion _sesion;

    // La última carga de las listas falló: «Buscar» vuelve a intentarla, para no obligar a salir y entrar (OBS-066).
    private bool _faltanListas;

    private string? _busqueda;
    private string _tipoFiltro = Todos;
    private string _estadoFiltro = Todos;
    private RestriccionConsulta? _seleccionada;
    private MedicamentoDto? _medicamentoFicha;
    private string _tipoFicha = TipoPorDefecto;
    private string _condicionCliente = string.Empty;
    private string _motivoAdvertencia = string.Empty;
    private string _estadoFicha = EstadoPorDefecto;
    private string _mensaje = string.Empty;

    public RestriccionesViewModel(
        RestriccionesServicio servicio,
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
        BuscarCommand = new AsyncRelayCommand(BuscarAsync);
        CrearCommand = new AsyncRelayCommand(CrearAsync, () => Ficha.PuedeCrear);
        ActualizarCommand = new RelayCommand(IniciarEdicion, () => Ficha.PuedeIniciarEdicion);
        ConfirmarActualizacionCommand = new AsyncRelayCommand(ConfirmarActualizacionAsync, () => Ficha.PuedeGuardarCambios);
        EliminarCommand = new AsyncRelayCommand(DesactivarAsync, () => Ficha.PuedeDarDeBaja);
        LimpiarCommand = new RelayCommand(Limpiar);
    }

    /// <summary>Estado común de la ficha (DEC-098). La Vista enlaza <c>Ficha.Editable</c> a los campos.</summary>
    public EstadoFicha Ficha { get; }

    public ObservableCollection<RestriccionConsulta> Restricciones { get; } = new();

    public ObservableCollection<MedicamentoDto> Medicamentos { get; } = new();

    public IReadOnlyList<string> TiposFiltro { get; } =
        new[] { Todos, "Informativa", "Bloqueante" };

    public IReadOnlyList<string> EstadosFiltro { get; } =
        new[] { Todos, "Activo", "Inactivo" };

    public IReadOnlyList<string> TiposFicha { get; } =
        new[] { "Informativa", "Bloqueante" };

    public IReadOnlyList<string> EstadosFichaDisponibles { get; } =
        new[] { "Activo", "Inactivo" };

    public AsyncRelayCommand InicializarCommand { get; }

    public AsyncRelayCommand BuscarCommand { get; }

    public AsyncRelayCommand CrearCommand { get; }

    public RelayCommand ActualizarCommand { get; }

    public AsyncRelayCommand ConfirmarActualizacionCommand { get; }

    public AsyncRelayCommand EliminarCommand { get; }

    /// <summary>RES-BTN-LIMPIAR-RESTRICCION: vuelve a la ficha en blanco (DEC-097).</summary>
    public RelayCommand LimpiarCommand { get; }

    public bool EsAdministrador => _sesion.UsuarioActual.Rol == Rol.Administrador;

    public string? MotivoAccionesAdministrador =>
        EsAdministrador ? null : MensajesPermisos.SoloAdministrador;

    public string? Busqueda
    {
        get => _busqueda;
        set => Establecer(ref _busqueda, value);
    }

    public string TipoFiltro
    {
        get => _tipoFiltro;
        set => Establecer(ref _tipoFiltro, value);
    }

    public string EstadoFiltro
    {
        get => _estadoFiltro;
        set => Establecer(ref _estadoFiltro, value);
    }

    public RestriccionConsulta? Seleccionada
    {
        get => _seleccionada;
        set
        {
            if (!Establecer(ref _seleccionada, value))
            {
                return;
            }

            Ficha.Seleccionar(value is not null);
            CargarFicha(value);
        }
    }

    public MedicamentoDto? MedicamentoFicha
    {
        get => _medicamentoFicha;
        set => Establecer(ref _medicamentoFicha, value);
    }

    public string TipoFicha
    {
        get => _tipoFicha;
        set => Establecer(ref _tipoFicha, value);
    }

    public string CondicionCliente
    {
        get => _condicionCliente;
        set => Establecer(ref _condicionCliente, value);
    }

    public string MotivoAdvertencia
    {
        get => _motivoAdvertencia;
        set => Establecer(ref _motivoAdvertencia, value);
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
        try
        {
            var medicamentos = await Task.Run(_servicio.Medicamentos);
            Medicamentos.Clear();
            foreach (var medicamento in medicamentos)
            {
                Medicamentos.Add(medicamento);
            }

            _faltanListas = false;
            CargarFicha(null);
            await ConsultarAsync();
        }
        catch (Exception ex)
        {
            RegistrarError("Inicialización", ex);
            _faltanListas = true;
            Mensaje = MensajesRES.ErrorConsulta;
        }
    }

    private Task BuscarAsync() =>
        _faltanListas ? InicializarAsync() : ConsultarAsync();

    private async Task ConsultarAsync()
    {
        try
        {
            var tipo = ObtenerFiltro(TipoFiltro);
            var estado = ObtenerFiltro(EstadoFiltro);
            var resultados = await Task.Run(
                () => _servicio.Consultar(Busqueda, tipo, estado));

            Restricciones.Clear();
            foreach (var restriccion in resultados)
            {
                Restricciones.Add(restriccion);
            }

            Seleccionada = null;
            CargarFicha(null);
            Mensaje = Restricciones.Count == 0 ? MensajesRES.SinResultados : string.Empty;
        }
        catch (ReglaDeNegocioException ex)
        {
            RegistrarError("Consulta", ex);
            MostrarResultadosVacios();
            Mensaje = ex.Message;
        }
        catch (AccesoDenegadoException ex)
        {
            RegistrarError("Consulta", ex);
            MostrarResultadosVacios();
            Mensaje = MensajesRES.AccesoDenegado;
        }
        catch (Exception ex)
        {
            RegistrarError("Consulta", ex);
            MostrarResultadosVacios();
            Mensaje = MensajesRES.ErrorConsulta;
        }
    }

    private Task CrearAsync() => EjecutarAsync("Registro", async () =>
    {
        await Task.Run(() => _servicio.Crear(
            MedicamentoFicha?.IdProducto,
            TipoFicha,
            CondicionCliente,
            MotivoAdvertencia,
            EstadoFicha));

        _mensajes.MostrarExito(MensajesRES.Titulo, MensajesRES.RestriccionRegistrada);
        await RefrescarAsync();
    });

    private void IniciarEdicion()
    {
        if (Seleccionada is null)
        {
            return;
        }

        CargarFicha(Seleccionada);
        Ficha.IniciarEdicion();
    }

    private Task ConfirmarActualizacionAsync() => EjecutarAsync("Actualización", async () =>
    {
        if (Seleccionada is not { } restriccion)
        {
            return;
        }

        await Task.Run(() => _servicio.Actualizar(
            restriccion.IdRestriccion,
            MedicamentoFicha?.IdProducto,
            TipoFicha,
            CondicionCliente,
            MotivoAdvertencia,
            EstadoFicha));

        Ficha.TerminarEdicion();
        _mensajes.MostrarExito(MensajesRES.Titulo, MensajesRES.RestriccionActualizada);
        await RefrescarAsync();
    });

    private Task DesactivarAsync() => EjecutarAsync("Desactivación", async () =>
    {
        if (Seleccionada is not { } restriccion)
        {
            return;
        }

        if (!_mensajes.Confirmar("RES", null, MensajesRES.ConfirmarDesactivacion))
        {
            return;
        }

        await Task.Run(() => _servicio.Desactivar(restriccion.IdRestriccion));
        _mensajes.MostrarExito(MensajesRES.Titulo, MensajesRES.RestriccionDesactivada);
        await RefrescarAsync();
    });

    private async Task RefrescarAsync()
    {
        await ConsultarAsync();
    }

    private void CargarFicha(RestriccionConsulta? restriccion)
    {
        if (restriccion is null)
        {
            MedicamentoFicha = null;
            TipoFicha = TipoPorDefecto;
            CondicionCliente = string.Empty;
            MotivoAdvertencia = string.Empty;
            EstadoFicha = EstadoPorDefecto;
            return;
        }

        MedicamentoFicha = Medicamentos.FirstOrDefault(
            medicamento => medicamento.IdProducto == restriccion.IdProducto);
        TipoFicha = restriccion.Tipo.ToString();
        CondicionCliente = restriccion.CondicionCliente;
        MotivoAdvertencia = restriccion.MotivoAdvertencia;
        EstadoFicha = restriccion.Estado;
    }

    private void MostrarResultadosVacios()
    {
        Restricciones.Clear();
        Seleccionada = null;
        CargarFicha(null);
    }

    /// <summary>
    /// «Limpiar» (DEC-097, HAL-052): quita la selección de la tabla, vacía la ficha y descarta la edición en curso sin
    /// guardar, así que «Crear» vuelve a estar disponible. No pide confirmación ni escribe en la base.
    /// </summary>
    private void Limpiar()
    {
        Seleccionada = null;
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

    private async Task EjecutarAsync(string operacion, Func<Task> accion)
    {
        try
        {
            await accion();
        }
        catch (ReglaDeNegocioException ex)
        {
            _mensajes.MostrarAdvertencia(MensajesRES.Titulo, ex.Message);
        }
        catch (AccesoDenegadoException ex)
        {
            RegistrarError(operacion, ex);
            _mensajes.MostrarError(MensajesRES.Titulo, MensajesRES.AccesoDenegado);
        }
        catch (Exception ex)
        {
            RegistrarError(operacion, ex);
            _mensajes.MostrarError(MensajesRES.Titulo, MensajesRES.ErrorOperacion);
        }
    }

    private static string? ObtenerFiltro(string filtro) =>
        string.IsNullOrWhiteSpace(filtro) || filtro == Todos
            ? null
            : filtro;

    private static void RegistrarError(string operacion, Exception excepcion) =>
        Trace.TraceError("[Restricciones] {0}: {1}", operacion, excepcion);
}
