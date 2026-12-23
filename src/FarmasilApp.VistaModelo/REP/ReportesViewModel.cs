using System.Collections.ObjectModel;
using System.Diagnostics;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.REP;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.REP;

/// <summary>VistaModelo de los reportes de ventas (ESP-0021 a ESP-0024, DEC-124). Solo la abre el Administrador.</summary>
/// <remarks>
/// <para><b>Resumen de ventas.</b> Se consulta solo al cambiar un filtro, sin guardar nada. Si una consulta anterior
/// termina después de otra más nueva, su resultado se descarta.</para>
/// <para><b>Reportes guardados.</b> Elegir una fila no cambia la primera pestaña; «Actualizar» la abre con el intervalo
/// del reporte y su medicamento fijo. El reporte en edición se guarda aparte de la fila elegida (DEC-122).</para>
/// </remarks>
public sealed class ReportesViewModel : ViewModelBase
{
    private const int PestanaResumen = 0;
    private const int PestanaGuardados = 1;

    private static readonly OpcionMedicamento TodosLosMedicamentos = new(0, "Todos");

    private readonly ReportesServicio _servicio;
    private readonly IMensajeServicio _mensajes;
    private readonly IAperturaArchivos _apertura;

    // Cada persona conserva su color al cambiar los filtros, aunque cambie de puesto o desaparezca alguna.
    private readonly Dictionary<int, string> _colores = new();

    // Usuarios con línea en el gráfico; sobrevive al cambiar de período o medicamento (DEC-143).
    private readonly HashSet<int> _marcados = new();

    private IReadOnlyList<OpcionMedicamento> _medicamentosConVentas = Array.Empty<OpcionMedicamento>();
    private IReadOnlyList<OpcionMedicamento> _medicamentosFiltro = new[] { TodosLosMedicamentos };
    private PeriodoReporte _periodo = PeriodoReporte.EsteMes;
    private DateTime? _fechaInicio;
    private DateTime? _fechaFin;
    private int _idMedicamento;
    private bool _incluirPersonal = true;
    private string _cantidadVentas = string.Empty;
    private string _unidadesVendidas = string.Empty;
    private string _totalVendido = string.Empty;
    private IReadOnlyList<PuntoGrafico> _puntos = Array.Empty<PuntoGrafico>();
    private IReadOnlyList<SectorPersonal> _sectores = Array.Empty<SectorPersonal>();
    private IReadOnlyList<LineaUsuario> _lineas = Array.Empty<LineaUsuario>();
    private IReadOnlyList<SerieGrafico> _series = Array.Empty<SerieGrafico>();
    private ResumenVentas? _resumen;
    private IReadOnlyList<MedicamentoVendido> _detalle = Array.Empty<MedicamentoVendido>();
    private string _mensaje = string.Empty;
    private string? _busqueda;
    private ReporteConsulta? _seleccionado;
    private ReporteConsulta? _editando;
    private string _mensajeReportes = string.Empty;
    private int _pestana = PestanaResumen;
    private int _consulta;

    public ReportesViewModel(ReportesServicio servicio, IMensajeServicio mensajes, IAperturaArchivos apertura)
    {
        _servicio = servicio ?? throw new ArgumentNullException(nameof(servicio));
        _mensajes = mensajes ?? throw new ArgumentNullException(nameof(mensajes));
        _apertura = apertura ?? throw new ArgumentNullException(nameof(apertura));

        AplicarPeriodo();
        MostrarVacio();

        InicializarCommand = new AsyncRelayCommand(InicializarAsync);
        ExportarCommand = new AsyncRelayCommand(ExportarAsync, () => !Editando);
        GuardarCambiosCommand = new AsyncRelayCommand(GuardarCambiosAsync, () => Editando);
        LimpiarCommand = new AsyncRelayCommand(LimpiarAsync, () => Editando);
        LeerReportesCommand = new AsyncRelayCommand(LeerReportesAsync);
        AbrirCommand = new AsyncRelayCommand(AbrirAsync, () => Seleccionado is not null);
        ModificarCommand = new AsyncRelayCommand(ModificarAsync, PuedeCambiar);
        EliminarCommand = new AsyncRelayCommand(EliminarAsync, PuedeCambiar);
    }

    /// <summary>Opciones de <c>REP-CMB-PERIODO</c>.</summary>
    public IReadOnlyList<OpcionPeriodo> Periodos { get; } = new OpcionPeriodo[]
    {
        new(PeriodoReporte.Hoy, "Hoy"),
        new(PeriodoReporte.UltimosSieteDias, "Últimos 7 días"),
        new(PeriodoReporte.EsteMes, "Este mes"),
        new(PeriodoReporte.MesAnterior, "Mes anterior"),
        new(PeriodoReporte.EsteAnio, "Este año"),
        new(PeriodoReporte.Personalizado, "Personalizado"),
    };

    public ObservableCollection<ReporteConsulta> Reportes { get; } = new();

    /// <summary>Carga la pantalla al abrirla.</summary>
    public AsyncRelayCommand InicializarCommand { get; }

    /// <summary><c>REP-BTN-GENERAR-REPORTE</c>, «Exportar PDF».</summary>
    public AsyncRelayCommand ExportarCommand { get; }

    /// <summary><c>REP-BTN-CONFIRMAR-ACTUALIZACION</c>.</summary>
    public AsyncRelayCommand GuardarCambiosCommand { get; }

    /// <summary><c>REP-BTN-LIMPIAR-REPORTE</c>: sale de la edición sin guardar.</summary>
    public AsyncRelayCommand LimpiarCommand { get; }

    /// <summary><c>REP-BTN-LEER-REPORTE</c>.</summary>
    public AsyncRelayCommand LeerReportesCommand { get; }

    /// <summary><c>REP-BTN-ABRIR-REPORTE</c>.</summary>
    public AsyncRelayCommand AbrirCommand { get; }

    /// <summary><c>REP-BTN-ACTUALIZAR-REPORTE</c>, «Actualizar».</summary>
    public AsyncRelayCommand ModificarCommand { get; }

    /// <summary><c>REP-BTN-ELIMINAR-REPORTE</c>.</summary>
    public AsyncRelayCommand EliminarCommand { get; }

    /// <summary>Última consulta del resumen que se inició al cambiar un filtro.</summary>
    public Task ConsultaEnCurso { get; private set; } = Task.CompletedTask;

    /// <summary>Pestaña abierta: 0 es «Resumen de ventas» y 1, «Reportes guardados».</summary>
    public int PestanaSeleccionada
    {
        get => _pestana;
        set => Establecer(ref _pestana, value);
    }

    public PeriodoReporte Periodo
    {
        get => _periodo;
        set
        {
            if (!Establecer(ref _periodo, value))
            {
                return;
            }

            Notificar(nameof(FechasEditables));
            if (value != PeriodoReporte.Personalizado)
            {
                AplicarPeriodo();
                ConsultaEnCurso = ConsultarAsync();
            }
        }
    }

    /// <summary>Las fechas se escriben solo con «Personalizado»; en los demás períodos muestran su intervalo.</summary>
    public bool FechasEditables => Periodo == PeriodoReporte.Personalizado;

    public DateTime? FechaInicio
    {
        get => _fechaInicio;
        set
        {
            if (Establecer(ref _fechaInicio, value))
            {
                ConsultaEnCurso = ConsultarAsync();
            }
        }
    }

    public DateTime? FechaFin
    {
        get => _fechaFin;
        set
        {
            if (Establecer(ref _fechaFin, value))
            {
                ConsultaEnCurso = ConsultarAsync();
            }
        }
    }

    /// <summary>Opciones de <c>REP-CMB-FILTRO-MEDICAMENTO</c>: «Todos» y los que tienen ventas.</summary>
    public IReadOnlyList<OpcionMedicamento> MedicamentosFiltro
    {
        get => _medicamentosFiltro;
        private set => Establecer(ref _medicamentosFiltro, value);
    }

    /// <summary>Medicamento elegido, o 0 para «Todos».</summary>
    public int IdMedicamento
    {
        get => _idMedicamento;
        set
        {
            if (Establecer(ref _idMedicamento, value))
            {
                ConsultaEnCurso = ConsultarAsync();
            }
        }
    }

    /// <summary><c>REP-CHK-INCLUIR-PERSONAL</c>: si el PDF lleva el gráfico de ventas por personal.</summary>
    public bool IncluirPersonal
    {
        get => _incluirPersonal;
        set => Establecer(ref _incluirPersonal, value);
    }

    public string CantidadVentas
    {
        get => _cantidadVentas;
        private set => Establecer(ref _cantidadVentas, value);
    }

    public string UnidadesVendidas
    {
        get => _unidadesVendidas;
        private set => Establecer(ref _unidadesVendidas, value);
    }

    public string TotalVendido
    {
        get => _totalVendido;
        private set => Establecer(ref _totalVendido, value);
    }

    public IReadOnlyList<PuntoGrafico> Puntos
    {
        get => _puntos;
        private set => Establecer(ref _puntos, value);
    }

    public IReadOnlyList<SectorPersonal> Sectores
    {
        get => _sectores;
        private set => Establecer(ref _sectores, value);
    }

    /// <summary>Una casilla por usuario con ventas en el período.</summary>
    public IReadOnlyList<LineaUsuario> Lineas
    {
        get => _lineas;
        private set => Establecer(ref _lineas, value);
    }

    /// <summary>Líneas marcadas, además del total.</summary>
    public IReadOnlyList<SerieGrafico> Series
    {
        get => _series;
        private set
        {
            if (Establecer(ref _series, value))
            {
                Notificar(nameof(ColorTotal));
            }
        }
    }

    /// <summary>Color de la línea del total: cambia mientras haya alguna línea de usuario.</summary>
    public string ColorTotal => Series.Count == 0 ? PaletaGraficos.Principal : PaletaGraficos.Total;

    /// <summary>Al modificar un reporte guardado, el PDF lleva solo el total y las casillas no se usan.</summary>
    public bool LineasEditables => !Editando;

    public string? MotivoLineas =>
        Editando ? "Al modificar un reporte guardado, el PDF lleva solo el total." : null;

    /// <summary>Filas de <c>REP-TBL-DETALLE-REPORTE</c>.</summary>
    public IReadOnlyList<MedicamentoVendido> Detalle
    {
        get => _detalle;
        private set => Establecer(ref _detalle, value);
    }

    public string Mensaje
    {
        get => _mensaje;
        private set => Establecer(ref _mensaje, value);
    }

    /// <summary><c>REP-SRH-REPORTE</c>: número o tipo del reporte.</summary>
    public string? Busqueda
    {
        get => _busqueda;
        set => Establecer(ref _busqueda, value);
    }

    public ReporteConsulta? Seleccionado
    {
        get => _seleccionado;
        set
        {
            if (Establecer(ref _seleccionado, value))
            {
                NotificarComandos();
            }
        }
    }

    public string MensajeReportes
    {
        get => _mensajeReportes;
        private set => Establecer(ref _mensajeReportes, value);
    }

    /// <summary>Si la primera pestaña muestra un reporte guardado que se modifica.</summary>
    public bool Editando => _editando is not null;

    public bool MedicamentoEditable => !Editando;

    /// <summary>Qué reporte se modifica; vacío si ninguno.</summary>
    public string ReporteEnEdicion => _editando is { } reporte
        ? $"Modificando el reporte {reporte.IdReporte}: cambie las fechas y pulse «Guardar cambios»."
        : string.Empty;

    /// <summary>Por qué «Actualizar» y «Eliminar» están deshabilitados; <c>null</c> si no se está editando.</summary>
    public string? MotivoCambiarReporte =>
        Editando ? "Termine la edición en «Resumen de ventas»: guarde los cambios o pulse «Limpiar»." : null;

    private int? IdProducto => IdMedicamento > 0 ? IdMedicamento : null;

    private bool PuedeCambiar() => Seleccionado is not null && !Editando;

    private async Task InicializarAsync()
    {
        await CargarMedicamentosAsync();
        ConsultaEnCurso = ConsultarAsync();
        await Task.WhenAll(ConsultaEnCurso, LeerReportesAsync());
    }

    private async Task CargarMedicamentosAsync()
    {
        try
        {
            var vendidos = await Task.Run(_servicio.MedicamentosConVentas);
            _medicamentosConVentas = vendidos
                .Select(medicamento => new OpcionMedicamento(medicamento.IdProducto, medicamento.Nombre))
                .ToArray();
            if (!Editando)
            {
                MostrarMedicamentos(new[] { TodosLosMedicamentos }.Concat(_medicamentosConVentas).ToArray(), _idMedicamento);
            }
        }
        catch (Exception ex)
        {
            // La consulta del resumen informa el error en la pantalla; aquí el filtro se queda como estaba.
            RegistrarError("Medicamentos", ex);
        }
    }

    // Al cambiar las opciones, el combo pierde su selección: se avisa aunque el valor sea el mismo.
    private void MostrarMedicamentos(IReadOnlyList<OpcionMedicamento> opciones, int elegido)
    {
        MedicamentosFiltro = opciones;
        _idMedicamento = opciones.Any(opcion => opcion.Id == elegido) ? elegido : TodosLosMedicamentos.Id;
        Notificar(nameof(IdMedicamento));
    }

    private void AplicarPeriodo()
    {
        var (desde, hasta) = IntervalosReporte.De(_periodo, _servicio.Hoy);
        MostrarFechas(desde, hasta);
    }

    private void MostrarFechas(DateOnly desde, DateOnly hasta)
    {
        _fechaInicio = desde.ToDateTime(TimeOnly.MinValue);
        _fechaFin = hasta.ToDateTime(TimeOnly.MinValue);
        Notificar(nameof(FechaInicio));
        Notificar(nameof(FechaFin));
    }

    private async Task ConsultarAsync()
    {
        var consulta = ++_consulta;
        var (desde, hasta, idProducto) = (Dia(FechaInicio), Dia(FechaFin), IdProducto);

        ResumenVentas? resumen = null;
        string mensaje;
        try
        {
            resumen = await Task.Run(() => _servicio.Consultar(desde, hasta, idProducto));
            mensaje = resumen.CantidadVentas == 0 ? MensajesReportes.SinVentas : string.Empty;
        }
        catch (ReglaDeNegocioException ex)
        {
            mensaje = ex.Message;
        }
        catch (AccesoDenegadoException ex)
        {
            RegistrarError("Consulta", ex);
            mensaje = MensajesReportes.AccesoDenegado;
        }
        catch (Exception ex)
        {
            RegistrarError("Consulta", ex);
            mensaje = MensajesReportes.ErrorConsulta;
        }

        // El filtro cambió mientras se leía: manda la consulta más nueva.
        if (consulta != _consulta)
        {
            return;
        }

        if (resumen is null)
        {
            MostrarVacio();
        }
        else
        {
            Mostrar(resumen);
        }

        Mensaje = mensaje;
    }

    private void Mostrar(ResumenVentas resumen)
    {
        CantidadVentas = resumen.CantidadVentas.ToString(FormatoVisible.Cultura);
        UnidadesVendidas = resumen.Unidades.ToString(FormatoVisible.Cultura);
        TotalVendido = FormatoVisible.Moneda(resumen.Total);
        Puntos = resumen.Periodo.Select(punto => PuntoGrafico.De(punto, resumen.PorMes)).ToArray();
        Sectores = resumen.Personal.Select(Sector).ToArray();
        Detalle = resumen.Medicamentos;

        _resumen = resumen;
        _marcados.IntersectWith(resumen.Personal.Select(persona => persona.IdUsuario));
        Lineas = resumen.Personal
            .Select(persona => new LineaUsuario(
                persona.IdUsuario,
                persona.Nombre,
                _colores[persona.IdUsuario],
                _marcados.Contains(persona.IdUsuario),
                AlMarcarLinea))
            .ToArray();
        ActualizarSeries();
    }

    private void AlMarcarLinea(LineaUsuario linea)
    {
        if (linea.Marcada)
        {
            _marcados.Add(linea.IdUsuario);
        }
        else
        {
            _marcados.Remove(linea.IdUsuario);
        }

        ActualizarSeries();
    }

    private void ActualizarSeries()
    {
        Series = _resumen is null
            ? Array.Empty<SerieGrafico>()
            : _resumen.Personal
                .Where(persona => _marcados.Contains(persona.IdUsuario))
                .Select(persona => new SerieGrafico(
                    persona.Nombre,
                    _colores[persona.IdUsuario],
                    persona.Periodo.Select(punto => (double)punto.Total).ToArray(),
                    persona.Periodo.Select(punto => $"{persona.Nombre}: {FormatoVisible.Moneda(punto.Total)}").ToArray()))
                .ToArray();
    }

    private void MostrarVacio()
    {
        CantidadVentas = "—";
        UnidadesVendidas = "—";
        TotalVendido = "—";
        Puntos = Array.Empty<PuntoGrafico>();
        Sectores = Array.Empty<SectorPersonal>();
        Detalle = Array.Empty<MedicamentoVendido>();
        _resumen = null;
        Lineas = Array.Empty<LineaUsuario>();
        ActualizarSeries();
    }

    private SectorPersonal Sector(VentasPersonal persona)
    {
        if (!_colores.TryGetValue(persona.IdUsuario, out var color))
        {
            color = PaletaGraficos.Color(_colores.Count);
            _colores.Add(persona.IdUsuario, color);
        }

        return new SectorPersonal(
            color,
            persona.Nombre,
            TextosReporte.Porcentaje(persona.Proporcion),
            $"{FormatoVisible.Moneda(persona.Total)} · {TextosReporte.Ventas(persona.CantidadVentas)}",
            (double)persona.Proporcion,
            persona.MasVendidos
                .Select(medicamento => $"{medicamento.Nombre}: {TextosReporte.Unidades(medicamento.Unidades)}")
                .ToArray());
    }

    private Task ExportarAsync() => EjecutarAsync("Exportación", MensajesReportes.ErrorGeneracion, async () =>
    {
        var (desde, hasta, idProducto, personal) = (Dia(FechaInicio), Dia(FechaFin), IdProducto, IncluirPersonal);
        var lineas = _marcados.ToArray();

        var reporte = await Task.Run(() => _servicio.Exportar(desde, hasta, idProducto, personal, lineas));
        Mensaje = string.Format(FormatoVisible.Cultura, MensajesReportes.ReporteExportado, reporte.IdReporte);
        AbrirArchivo(reporte.RutaArchivo);
        await LeerReportesAsync();
    });

    private Task GuardarCambiosAsync() => EjecutarAsync("Actualización", MensajesReportes.ErrorActualizacion, async () =>
    {
        if (_editando is not { } reporte)
        {
            return;
        }

        var (desde, hasta, personal) = (Dia(FechaInicio), Dia(FechaFin), IncluirPersonal);

        await Task.Run(() => _servicio.Actualizar(reporte.IdReporte, desde, hasta, personal));
        _mensajes.MostrarExito(MensajesReportes.Titulo, MensajesReportes.ReporteActualizado);
        PestanaSeleccionada = PestanaGuardados;
        await LimpiarAsync();
        await LeerReportesAsync();
        Seleccionado = Reportes.FirstOrDefault(fila => fila.IdReporte == reporte.IdReporte);
    });

    private async Task LeerReportesAsync()
    {
        IReadOnlyList<ReporteConsulta> reportes = Array.Empty<ReporteConsulta>();
        string mensaje;
        var criterio = Busqueda;
        try
        {
            reportes = await Task.Run(() => _servicio.ConsultarReportes(criterio));
            mensaje = reportes.Count == 0 ? MensajesReportes.SinReportes : string.Empty;
        }
        catch (AccesoDenegadoException ex)
        {
            RegistrarError("Consulta de reportes", ex);
            mensaje = MensajesReportes.AccesoDenegado;
        }
        catch (Exception ex)
        {
            RegistrarError("Consulta de reportes", ex);
            mensaje = MensajesReportes.ErrorConsultaReportes;
        }

        Reportes.Clear();
        foreach (var reporte in reportes)
        {
            Reportes.Add(reporte);
        }

        Seleccionado = null;
        MensajeReportes = mensaje;
    }

    private Task AbrirAsync() => EjecutarAsync("Apertura", MensajesReportes.ErrorOperacion, async () =>
    {
        if (Seleccionado is { } reporte)
        {
            AbrirArchivo(await Task.Run(() => _servicio.RutaParaAbrir(reporte.IdReporte)));
        }
    });

    private void AbrirArchivo(string ruta)
    {
        if (!_apertura.Abrir(ruta))
        {
            _mensajes.MostrarAdvertencia(MensajesReportes.Titulo, MensajesReportes.SinProgramaParaAbrir);
        }
    }

    private async Task ModificarAsync()
    {
        if (Seleccionado is not { } reporte)
        {
            return;
        }

        Editar(reporte);
        Mensaje = string.Empty;
        _periodo = PeriodoReporte.Personalizado;
        Notificar(nameof(Periodo));
        Notificar(nameof(FechasEditables));
        MostrarFechas(reporte.FechaInicio, reporte.FechaFin);

        // Solo el suyo: puede no tener ya ninguna venta y aun así se regenera.
        var suyo = reporte.IdProducto is { } id
            ? new OpcionMedicamento(id, reporte.NombreMedicamento ?? string.Empty)
            : TodosLosMedicamentos;
        MostrarMedicamentos(new[] { suyo }, suyo.Id);
        PestanaSeleccionada = PestanaResumen;

        ConsultaEnCurso = ConsultarAsync();
        await ConsultaEnCurso;
    }

    /// <summary>Sale de la edición sin guardar y vuelve a las ventas de este mes.</summary>
    private async Task LimpiarAsync()
    {
        Editar(null);
        _periodo = PeriodoReporte.EsteMes;
        Notificar(nameof(Periodo));
        Notificar(nameof(FechasEditables));
        AplicarPeriodo();
        MostrarMedicamentos(
            new[] { TodosLosMedicamentos }.Concat(_medicamentosConVentas).ToArray(), TodosLosMedicamentos.Id);

        ConsultaEnCurso = ConsultarAsync();
        await ConsultaEnCurso;
    }

    private void Editar(ReporteConsulta? reporte)
    {
        _editando = reporte;
        if (reporte is not null)
        {
            _marcados.Clear();
            foreach (var linea in Lineas)
            {
                linea.Marcada = false;
            }
        }

        Notificar(nameof(Editando));
        Notificar(nameof(LineasEditables));
        Notificar(nameof(MotivoLineas));
        Notificar(nameof(MedicamentoEditable));
        Notificar(nameof(ReporteEnEdicion));
        NotificarComandos();
    }

    private Task EliminarAsync() => EjecutarAsync("Eliminación", MensajesReportes.ErrorOperacion, async () =>
    {
        if (Seleccionado is not { } reporte
            || !_mensajes.Confirmar("REP", null, MensajesReportes.ConfirmarEliminacion))
        {
            return;
        }

        await Task.Run(() => _servicio.Eliminar(reporte.IdReporte));
        _mensajes.MostrarExito(MensajesReportes.Titulo, MensajesReportes.ReporteEliminado);
        await LeerReportesAsync();
    });

    private static DateOnly? Dia(DateTime? fecha) => fecha is { } dia ? DateOnly.FromDateTime(dia) : null;

    private void NotificarComandos()
    {
        ExportarCommand.NotificarPuedeEjecutar();
        GuardarCambiosCommand.NotificarPuedeEjecutar();
        LimpiarCommand.NotificarPuedeEjecutar();
        AbrirCommand.NotificarPuedeEjecutar();
        ModificarCommand.NotificarPuedeEjecutar();
        EliminarCommand.NotificarPuedeEjecutar();
        Notificar(nameof(MotivoCambiarReporte));
    }

    private async Task EjecutarAsync(string operacion, string mensajeError, Func<Task> accion)
    {
        try
        {
            await accion();
        }
        catch (ReglaDeNegocioException ex)
        {
            _mensajes.MostrarAdvertencia(MensajesReportes.Titulo, ex.Message);
        }
        catch (AccesoDenegadoException ex)
        {
            RegistrarError(operacion, ex);
            _mensajes.MostrarError(MensajesReportes.Titulo, MensajesReportes.AccesoDenegado);
        }
        catch (Exception ex)
        {
            RegistrarError(operacion, ex);
            _mensajes.MostrarError(MensajesReportes.Titulo, mensajeError);
        }
    }

    private static void RegistrarError(string operacion, Exception excepcion) =>
        Trace.TraceError("[Reportes] {0}: {1}", operacion, excepcion);
}

/// <summary>Opción del filtro por medicamento; 0 es «Todos».</summary>
public sealed record OpcionMedicamento(int Id, string Nombre);

/// <summary>Opción del filtro por período.</summary>
public sealed record OpcionPeriodo(PeriodoReporte Valor, string Nombre);
