using System.Collections.ObjectModel;
using System.Diagnostics;
using FarmasilApp.Modelo.ALV;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.ALV;

/// <summary>VistaModelo ALV: ESP-0013/0014/0015/0016. Toda escritura pasa por AlertasServicio.</summary>
/// <remarks>
/// Ficha (DEC-098): con una alerta seleccionada es de solo lectura hasta «Actualizar», «Registrar alerta» solo se
/// habilita sin selección y en edición solo queda «Guardar cambios» (HAL-042). La Técnica registra alertas y no las
/// modifica ni elimina (ILA-0014 sí; ILA-0015 e ILA-0016 no). Propio de ALV: «Actualizar» y «Eliminar» piden además que
/// la alerta seleccionada sea un retiro, y en edición la remesa queda fija.
/// </remarks>
public sealed class AlertasViewModel : ViewModelBase
{
    private readonly AlertasServicio _servicio;
    private readonly IMensajeServicio _mensajes;
    private readonly ISesion _sesion;
    private IReadOnlyList<DatosRemesaDto> _remesas = Array.Empty<DatosRemesaDto>();
    private AlertaFiltroLote? _loteSeleccionado;
    private AlertaFiltroLote? _loteFichaSeleccionado;
    private AlertaConsulta? _alertaSeleccionada;
    private string _estadoSeleccionado = "Todos";
    private string _codigoDigemid = string.Empty;
    private string _mensaje = string.Empty;
    private string _fechaFicha = string.Empty;
    private bool _defectuoso;
    private int _umbralMeses;
    private int _totalProximasAVencer;
    private DateOnly _fechaLimite;
    private AlertaFiltroLote? _loteDelRetiro;

    public AlertasViewModel(AlertasServicio servicio, IMensajeServicio mensajes, ISesion sesion)
    {
        _servicio = servicio ?? throw new ArgumentNullException(nameof(servicio));
        _mensajes = mensajes ?? throw new ArgumentNullException(nameof(mensajes));
        _sesion = sesion ?? throw new ArgumentNullException(nameof(sesion));
        Ficha = new EstadoFicha(
            rolPuedeCrear: () => _sesion.UsuarioActual.Rol is Rol.Administrador or Rol.Tecnico,
            rolPuedeModificar: () => EsAdministrador);
        Ficha.Cambio += (_, _) =>
        {
            Notificar(nameof(EnEdicion));
            Notificar(nameof(PuedeElegirRemesa));
            ActualizarBotones();
        };
        Estados.Add("Todos"); Estados.Add("Por vencer"); Estados.Add("Retirados");
        LoteSeleccionado = AlertaFiltroLote.Todos;
        Lotes.Add(AlertaFiltroLote.Todos);
        InicializarCommand = new AsyncRelayCommand(ConsultarAsync);
        ConsultarCommand = new AsyncRelayCommand(ConsultarAsync);
        CrearCommand = new AsyncRelayCommand(CrearAsync, () => PuedeCrear);
        ActualizarCommand = new RelayCommand(IniciarEdicion, () => PuedeModificar);
        ConfirmarActualizacionCommand = new AsyncRelayCommand(GuardarAsync, () => Ficha.PuedeGuardarCambios);
        EliminarCommand = new AsyncRelayCommand(EliminarAsync, () => PuedeEliminar);
        LimpiarCommand = new RelayCommand(Limpiar);
    }

    public ObservableCollection<AlertaConsulta> Alertas { get; } = new();
    public ObservableCollection<AlertaFiltroLote> Lotes { get; } = new();
    public ObservableCollection<AlertaFiltroLote> LotesFicha { get; } = new();
    public ObservableCollection<string> Estados { get; } = new();
    public AsyncRelayCommand InicializarCommand { get; }
    public AsyncRelayCommand ConsultarCommand { get; }
    public AsyncRelayCommand CrearCommand { get; }
    public RelayCommand ActualizarCommand { get; }
    public AsyncRelayCommand ConfirmarActualizacionCommand { get; }
    public AsyncRelayCommand EliminarCommand { get; }
    /// <summary>ALV-BTN-LIMPIAR-ALERTA: vuelve a la ficha en blanco (DEC-097).</summary>
    public RelayCommand LimpiarCommand { get; }

    /// <summary>Estado común de la ficha (DEC-098). La Vista enlaza <c>Ficha.Editable</c> a los campos.</summary>
    public EstadoFicha Ficha { get; }

    public bool EsAdministrador => _sesion.UsuarioActual.Rol == Rol.Administrador;
    public bool PuedeCrear => Ficha.PuedeCrear;
    public bool PuedeModificar => Ficha.PuedeIniciarEdicion && EsRetiroSeleccionado;
    public bool PuedeEliminar => Ficha.PuedeDarDeBaja && EsRetiroSeleccionado;
    public bool PuedeElegirRemesa => !EnEdicion;
    /// <summary>
    /// Por qué «Actualizar», «Guardar cambios» y «Eliminar alerta» están deshabilitados para la Técnica (DEC-075).
    /// Al Administrador no se le muestra (HAL-041): si los ve deshabilitados es por la selección, no por el rol.
    /// </summary>
    public string? MotivoSinPermiso => EsAdministrador ? null : MensajesAlertas.SoloAdministrador;

    public AlertaFiltroLote? LoteSeleccionado
    {
        get => _loteSeleccionado;
        set => Establecer(ref _loteSeleccionado, value);
    }
    public string EstadoSeleccionado
    {
        get => _estadoSeleccionado;
        set => Establecer(ref _estadoSeleccionado, value);
    }
    public AlertaFiltroLote? LoteFichaSeleccionado
    {
        get => _loteFichaSeleccionado;
        set
        {
            if (Establecer(ref _loteFichaSeleccionado, value) && !EnEdicion)
            {
                var remesa = _remesas.FirstOrDefault(r => r.IdLote == value?.IdLote);
                FechaFicha = remesa is null ? string.Empty : FormatoVisible.Fecha(remesa.FechaVencimiento);
            }
        }
    }
    public AlertaConsulta? AlertaSeleccionada
    {
        get => _alertaSeleccionada;
        set
        {
            if (!Establecer(ref _alertaSeleccionada, value)) return;
            QuitarLoteDelRetiro();
            Ficha.Seleccionar(value is not null);
            Defectuoso = value?.EsLoteDefectuoso ?? false;
            CodigoDigemid = value?.AlertaDigemid ?? string.Empty;
            if (value != null)
            {
                LoteFichaSeleccionado = BuscarOAgregarLoteDelRetiro(value);
                FechaFicha = FormatoVisible.Fecha(value.FechaVencimiento);
            }
            ActualizarBotones();
        }
    }
    public string FechaFicha
    {
        get => _fechaFicha;
        private set => Establecer(ref _fechaFicha, value);
    }
    public bool Defectuoso
    {
        get => _defectuoso;
        set => Establecer(ref _defectuoso, value);
    }
    public string CodigoDigemid
    {
        get => _codigoDigemid;
        set => Establecer(ref _codigoDigemid, value ?? string.Empty);
    }
    public bool EnEdicion => Ficha.EnEdicion;
    public string Mensaje
    {
        get => _mensaje;
        private set => Establecer(ref _mensaje, value);
    }
    public int UmbralMeses
    {
        get => _umbralMeses;
        private set => Establecer(ref _umbralMeses, value);
    }
    public DateOnly FechaLimite
    {
        get => _fechaLimite;
        private set => Establecer(ref _fechaLimite, value);
    }
    public int TotalProximasAVencer
    {
        get => _totalProximasAVencer;
        private set => Establecer(ref _totalProximasAVencer, value);
    }

    private Task ConsultarAsync() => EjecutarAsync("Consulta", async () =>
    {
        var filtro = LoteSeleccionado?.Filtro;
        var estado = EstadoSeleccionado;
        var resultado = await Task.Run(() => _servicio.Consultar(filtro, estado));
        // El filtro de lote ofrece todos los lotes con alertas, no solo los del resultado filtrado (HAL-043).
        var sinFiltros = filtro is null && estado == "Todos"
            ? resultado
            : await Task.Run(() => _servicio.Consultar());
        MostrarResultado(resultado, sinFiltros.Alertas);
        // Remesas disponibles para nueva alerta: contrato de LOT, independiente del filtro de consulta.
        var remesas = await Task.Run(_servicio.RemesasParaRegistrar);
        _remesas = remesas;
        LotesFicha.Clear();
        foreach (var r in remesas)
            LotesFicha.Add(new AlertaFiltroLote { IdLote = r.IdLote, Descripcion = $"{r.NumeroLote} — {r.NombreMedicamento}" });
        Notificar(nameof(EsAdministrador));
        ActualizarBotones();
    });

    private void MostrarResultado(ResultadoAlertas resultado, IReadOnlyList<AlertaConsulta> todasLasAlertas)
    {
        Alertas.Clear();
        foreach (var alerta in resultado.Alertas) { Alertas.Add(alerta); }
        UmbralMeses = resultado.UmbralMeses;
        FechaLimite = resultado.FechaLimite;
        TotalProximasAVencer = resultado.TotalProximasAVencer;
        // Se guarda antes de vaciar la lista: al vaciarla, el combo deja la selección en nulo (HAL-043).
        var filtroPrevio = LoteSeleccionado?.Filtro;
        Lotes.Clear();
        Lotes.Add(AlertaFiltroLote.Todos);
        // Por número de lote y medicamento, también los retiros sin remesa (DEC-106).
        foreach (var filtro in todasLasAlertas
            .Select(a => new FiltroLoteAlerta(a.NumeroLote, a.Medicamento))
            .Distinct()
            .OrderBy(f => f.NumeroLote, StringComparer.CurrentCulture)
            .ThenBy(f => f.Medicamento, StringComparer.CurrentCulture))
        {
            Lotes.Add(new AlertaFiltroLote { Filtro = filtro, Descripcion = $"{filtro.NumeroLote} — {filtro.Medicamento}" });
        }
        LoteSeleccionado = Lotes.FirstOrDefault(x => x.Filtro is not null && x.Filtro == filtroPrevio)
            ?? AlertaFiltroLote.Todos;
        AlertaSeleccionada = null;
        LoteFichaSeleccionado = null;
        FechaFicha = string.Empty;
        Mensaje = Alertas.Count == 0
            ? "No se encontraron alertas con los filtros seleccionados."
            : $"Resultados: {Alertas.Count}. Próximas a vencer (sin filtros): {TotalProximasAVencer}.";
    }

    private Task CrearAsync() => EjecutarAsync("Registro", async () =>
    {
        var idLote = LoteFichaSeleccionado?.IdLote ?? 0;
        var defecto = Defectuoso;
        var codigo = CodigoDigemid;
        await Task.Run(() => _servicio.Registrar(idLote, defecto, codigo));
        _mensajes.MostrarExito(MensajesAlertas.Titulo, MensajesAlertas.Registrada);
        await ConsultarAsync();
    });

    private void IniciarEdicion()
    {
        if (!PuedeModificar) return;
        Ficha.IniciarEdicion(); // la remesa queda inmutable, solo se editan defecto y DIGEMID.
    }

    private Task GuardarAsync() => EjecutarAsync("Actualización", async () =>
    {
        if (AlertaSeleccionada?.IdRetiro is not int id) return;
        await Task.Run(() => _servicio.Modificar(id, Defectuoso, CodigoDigemid));
        Ficha.TerminarEdicion();
        _mensajes.MostrarExito(MensajesAlertas.Titulo, MensajesAlertas.Actualizada);
        await ConsultarAsync();
    });

    private Task EliminarAsync() => EjecutarAsync("Eliminación", async () =>
    {
        if (AlertaSeleccionada?.IdRetiro is not int id) return;
        // Mismo patrón de Usuarios: comprobar antes de abrir el modal, repetir dentro de la transacción.
        await Task.Run(() => _servicio.VerificarEliminacion(id));
        if (!_mensajes.Confirmar("ALV", null, MensajesAlertas.ConfirmarEliminacion)) return;
        var mensaje = await Task.Run(() => _servicio.Eliminar(id));
        _mensajes.MostrarExito(MensajesAlertas.Titulo, mensaje);
        await ConsultarAsync();
    });

    /// <summary>
    /// Una remesa con alerta ya no está entre las disponibles que ofrece LOT (queda bloqueada), pero ESP-0015 pide
    /// mostrarla en solo lectura: se agrega al combo mientras su retiro está seleccionado.
    /// </summary>
    private AlertaFiltroLote? BuscarOAgregarLoteDelRetiro(AlertaConsulta alerta)
    {
        // Un retiro cuya remesa se eliminó no tiene id_lote: se muestra con las copias que guardó (HAL-043).
        if (alerta.IdLote is int idLote)
        {
            var existente = LotesFicha.FirstOrDefault(l => l.IdLote == idLote);
            if (existente is not null) return existente;
        }
        _loteDelRetiro = new AlertaFiltroLote
        {
            IdLote = alerta.IdLote,
            Descripcion = $"{alerta.NumeroLote} — {alerta.Medicamento}"
        };
        LotesFicha.Add(_loteDelRetiro);
        return _loteDelRetiro;
    }

    private bool EsRetiroSeleccionado => AlertaSeleccionada?.IdRetiro is > 0;

    private void QuitarLoteDelRetiro()
    {
        if (_loteDelRetiro is null) return;
        var lote = _loteDelRetiro;
        _loteDelRetiro = null;
        LotesFicha.Remove(lote);
    }

    /// <summary>
    /// «Limpiar» (DEC-097, HAL-052): quita la selección de la tabla, vacía la ficha y descarta la edición en curso sin
    /// guardar, así que «Crear» vuelve a estar disponible. No pide confirmación ni escribe en la base.
    /// </summary>
    private void Limpiar()
    {
        AlertaSeleccionada = null;
        LoteFichaSeleccionado = null;
        FechaFicha = string.Empty;
        Defectuoso = false;
        CodigoDigemid = string.Empty;
        Ficha.Reiniciar();
    }

    private void ActualizarBotones()
    {
        Notificar(nameof(PuedeCrear));
        Notificar(nameof(PuedeModificar));
        Notificar(nameof(PuedeEliminar));
        CrearCommand.NotificarPuedeEjecutar();
        ActualizarCommand.NotificarPuedeEjecutar();
        ConfirmarActualizacionCommand.NotificarPuedeEjecutar();
        EliminarCommand.NotificarPuedeEjecutar();
    }

    private async Task EjecutarAsync(string operacion, Func<Task> accion)
    {
        try { await accion(); }
        catch (ReglaDeNegocioException ex) { _mensajes.MostrarAdvertencia(MensajesAlertas.Titulo, ex.Message); }
        catch (AccesoDenegadoException ex)
        {
            Trace.TraceError("[ALV] {0}: {1}", operacion, ex);
            _mensajes.MostrarError(MensajesAlertas.Titulo, MensajesAlertas.SoloAdministrador);
        }
        catch (Exception ex)
        {
            Trace.TraceError("[ALV] {0}: {1}", operacion, ex);
            _mensajes.MostrarError(MensajesAlertas.Titulo, MensajesAlertas.ErrorTecnico);
        }
    }
}
