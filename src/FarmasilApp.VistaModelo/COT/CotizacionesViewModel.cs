using System.Collections.ObjectModel;
using System.Diagnostics;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.COT;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.COT;

/// <summary>VistaModelo de la comparación de precios (ESP-0049 a ESP-0052). Solo la abre el Administrador.</summary>
/// <remarks>
/// Dos pestañas (DEC-122): «Comparativa», con la ficha, y «Cotizaciones registradas», con el historial. Elegir una fila
/// del historial no toca la ficha; «Actualizar» la carga, inicia la edición y abre «Comparativa». La cotización en
/// edición se guarda aparte de la fila seleccionada, que puede cambiar mientras tanto.
/// </remarks>
public sealed class CotizacionesViewModel : ViewModelBase
{
    private const int PestanaComparativa = 0;

    private static readonly OpcionCotizacion TodosLosMedicamentos = new(0, "Todos");
    private static readonly OpcionCotizacion SinElegir = new(0, "Sin elegir");
    private static readonly OpcionCotizacion TodosLosProveedores = new(CotizacionesServicio.TodosLosProveedores, "Todos");

    private readonly CotizacionesServicio _servicio;
    private readonly IMensajeServicio _mensajes;

    // Proveedor elegido por medicamento. Vive mientras la pantalla está abierta: no se guarda (ESP-0050).
    private readonly Dictionary<int, int> _elegidos = new();

    private IReadOnlyList<OpcionCotizacion> _medicamentos = Array.Empty<OpcionCotizacion>();
    private IReadOnlyList<OpcionCotizacion> _proveedoresActivos = Array.Empty<OpcionCotizacion>();
    private IReadOnlyList<OpcionCotizacion> _medicamentosFiltro = new[] { TodosLosMedicamentos };
    private IReadOnlyList<OpcionCotizacion> _medicamentosFicha = Array.Empty<OpcionCotizacion>();
    private IReadOnlyList<OpcionCotizacion> _proveedoresFicha = Array.Empty<OpcionCotizacion>();
    private IReadOnlyList<OpcionCotizacion> _proveedoresExportar = Array.Empty<OpcionCotizacion>();
    private IReadOnlyList<ProveedorComparado> _columnas = Array.Empty<ProveedorComparado>();
    private int _idFiltroProducto;
    private int _idMedicamentoFicha;
    private int _idProveedorFicha;
    private int _idProveedorExportar;
    private string? _busqueda;
    private string _precioTexto = string.Empty;
    private DateTime? _fecha;
    private string? _promocion;
    private CotizacionConsulta? _seleccionada;
    private CotizacionConsulta? _editando;
    private int _pestana = PestanaComparativa;
    private string _mensaje = string.Empty;

    public CotizacionesViewModel(CotizacionesServicio servicio, IMensajeServicio mensajes)
    {
        _servicio = servicio ?? throw new ArgumentNullException(nameof(servicio));
        _mensajes = mensajes ?? throw new ArgumentNullException(nameof(mensajes));
        _fecha = HoyComoFecha();

        // El servicio vuelve a exigir el rol en cada operación.
        Ficha = new EstadoFicha(rolPuedeCrear: () => true, rolPuedeModificar: () => true);
        Ficha.Cambio += (_, _) => NotificarComandos();

        LeerCommand = new AsyncRelayCommand(ConsultarAsync);
        CrearCommand = new AsyncRelayCommand(CrearAsync, () => Ficha.PuedeCrear);
        ActualizarCommand = new RelayCommand(Actualizar, () => PuedeElegirCotizacion);
        ConfirmarActualizacionCommand = new AsyncRelayCommand(ConfirmarActualizacionAsync, () => Ficha.PuedeGuardarCambios);
        EliminarCommand = new AsyncRelayCommand(EliminarAsync, () => PuedeElegirCotizacion);
        LimpiarCommand = new RelayCommand(Limpiar);
        ExportarCommand = new AsyncRelayCommand(() => ExportarAsync(FormatoPedido.Csv));
        ExportarPdfCommand = new AsyncRelayCommand(() => ExportarAsync(FormatoPedido.Pdf));
    }

    public EstadoFicha Ficha { get; }

    public ObservableCollection<CotizacionConsulta> Historial { get; } = new();

    public ObservableCollection<FilaComparativa> Filas { get; } = new();

    /// <summary>Carga la pantalla al abrirla y con <c>COT-BTN-LEER-COTIZACION</c>.</summary>
    public AsyncRelayCommand LeerCommand { get; }

    public AsyncRelayCommand CrearCommand { get; }

    public RelayCommand ActualizarCommand { get; }

    public AsyncRelayCommand ConfirmarActualizacionCommand { get; }

    public AsyncRelayCommand EliminarCommand { get; }

    /// <summary><c>COT-BTN-LIMPIAR-COTIZACION</c> (DEC-097, DEC-120).</summary>
    public RelayCommand LimpiarCommand { get; }

    /// <summary><c>COT-BTN-EXPORTAR-PROVEEDOR</c>: el pedido en CSV.</summary>
    public AsyncRelayCommand ExportarCommand { get; }

    /// <summary><c>COT-BTN-EXPORTAR-PDF</c> (DEC-142).</summary>
    public AsyncRelayCommand ExportarPdfCommand { get; }

    /// <summary>Columnas de la comparativa: un proveedor activo por columna (DEC-121).</summary>
    public IReadOnlyList<ProveedorComparado> Columnas
    {
        get => _columnas;
        private set => Establecer(ref _columnas, value);
    }

    public IReadOnlyList<OpcionCotizacion> MedicamentosFiltro
    {
        get => _medicamentosFiltro;
        private set => Establecer(ref _medicamentosFiltro, value);
    }

    public int IdFiltroProducto
    {
        get => _idFiltroProducto;
        set => Establecer(ref _idFiltroProducto, value);
    }

    public string? Busqueda
    {
        get => _busqueda;
        set => Establecer(ref _busqueda, value);
    }

    public IReadOnlyList<OpcionCotizacion> MedicamentosFicha
    {
        get => _medicamentosFicha;
        private set => Establecer(ref _medicamentosFicha, value);
    }

    public IReadOnlyList<OpcionCotizacion> ProveedoresFicha
    {
        get => _proveedoresFicha;
        private set => Establecer(ref _proveedoresFicha, value);
    }

    public IReadOnlyList<OpcionCotizacion> ProveedoresExportar
    {
        get => _proveedoresExportar;
        private set => Establecer(ref _proveedoresExportar, value);
    }

    public int IdMedicamentoFicha
    {
        get => _idMedicamentoFicha;
        set => Establecer(ref _idMedicamentoFicha, value);
    }

    public int IdProveedorFicha
    {
        get => _idProveedorFicha;
        set => Establecer(ref _idProveedorFicha, value);
    }

    public int IdProveedorExportar
    {
        get => _idProveedorExportar;
        set => Establecer(ref _idProveedorExportar, value);
    }

    public string PrecioTexto
    {
        get => _precioTexto;
        set => Establecer(ref _precioTexto, value ?? string.Empty);
    }

    public DateTime? Fecha
    {
        get => _fecha;
        set => Establecer(ref _fecha, value);
    }

    public string? Promocion
    {
        get => _promocion;
        set => Establecer(ref _promocion, value);
    }

    /// <summary>Pestaña abierta: 0 es «Comparativa» y 1, «Cotizaciones registradas».</summary>
    public int PestanaSeleccionada
    {
        get => _pestana;
        set => Establecer(ref _pestana, value);
    }

    /// <summary>Fila elegida en el historial. No carga la ficha: solo habilita «Actualizar» y «Eliminar».</summary>
    public CotizacionConsulta? Seleccionada
    {
        get => _seleccionada;
        set
        {
            if (Establecer(ref _seleccionada, value))
            {
                NotificarComandos();
            }
        }
    }

    /// <summary>Por qué «Actualizar» y «Eliminar» están deshabilitados; <c>null</c> si no se está editando.</summary>
    public string? MotivoCambiarCotizacion =>
        Ficha.EnEdicion ? "Termine la edición en «Comparativa»: guarde los cambios o pulse «Limpiar»." : null;

    private bool PuedeElegirCotizacion => Seleccionada is not null && !Ficha.EnEdicion;

    public string Mensaje
    {
        get => _mensaje;
        private set => Establecer(ref _mensaje, value);
    }

    private async Task ConsultarAsync()
    {
        try
        {
            int? idProducto = IdFiltroProducto > 0 ? IdFiltroProducto : null;
            var texto = Busqueda;

            var (medicamentos, proveedores, consulta) = await Task.Run(() => (
                _servicio.Medicamentos(),
                _servicio.ProveedoresActivos(),
                _servicio.Consultar(idProducto, texto)));

            CargarOpciones(
                medicamentos.Select(m => new OpcionCotizacion(m.IdProducto, m.Nombre)).ToArray(), proveedores);
            Mostrar(consulta);
            Mensaje = consulta.Historial.Count == 0 ? "No hay cotizaciones registradas para la consulta." : string.Empty;
        }
        catch (AccesoDenegadoException ex)
        {
            RegistrarError("Consulta", ex);
            Mostrar(Vacia());
            Mensaje = MensajesCotizaciones.AccesoDenegado;
        }
        catch (Exception ex)
        {
            RegistrarError("Consulta", ex);
            Mostrar(Vacia());
            Mensaje = MensajesCotizaciones.ErrorConsulta;
        }
    }

    private static ConsultaCotizaciones Vacia() => new(
        Array.Empty<CotizacionConsulta>(),
        new ComparativaPrecios(Array.Empty<ProveedorComparado>(), Array.Empty<FilaComparada>()));

    private void CargarOpciones(IReadOnlyList<OpcionCotizacion> medicamentos, IReadOnlyList<ProveedorDto> proveedores)
    {
        // Se guardan antes de cambiar las listas: el combo pierde su selección al cambiarlas.
        var filtro = IdFiltroProducto;
        var exportar = IdProveedorExportar;
        var (productoFicha, proveedorFicha) = (IdMedicamentoFicha, IdProveedorFicha);

        _medicamentos = medicamentos;
        _proveedoresActivos = proveedores.Select(p => new OpcionCotizacion(p.IdProveedor, p.RazonSocial)).ToArray();

        MedicamentosFiltro = new[] { TodosLosMedicamentos }.Concat(medicamentos).ToArray();
        ProveedoresExportar = new[] { TodosLosProveedores }.Concat(_proveedoresActivos).ToArray();

        _idFiltroProducto = medicamentos.Any(m => m.Id == filtro) ? filtro : 0;
        Notificar(nameof(IdFiltroProducto));
        _idProveedorExportar = ProveedoresExportar.Any(p => p.Id == exportar) ? exportar : 0;
        Notificar(nameof(IdProveedorExportar));
        ActualizarListasDeLaFicha(productoFicha, proveedorFicha);
    }

    // Buscar recarga las listas, pero no descarta lo escrito en la ficha (DEC-122).
    private void ActualizarListasDeLaFicha(int producto, int proveedor)
    {
        if (_editando is not null)
        {
            return;
        }

        MedicamentosFicha = _medicamentos;
        ProveedoresFicha = _proveedoresActivos;
        _idMedicamentoFicha = _medicamentos.Any(m => m.Id == producto) ? producto : 0;
        _idProveedorFicha = _proveedoresActivos.Any(p => p.Id == proveedor) ? proveedor : 0;
        Notificar(nameof(IdMedicamentoFicha));
        Notificar(nameof(IdProveedorFicha));
    }

    private void Mostrar(ConsultaCotizaciones consulta)
    {
        Columnas = consulta.Comparativa.Proveedores;

        Filas.Clear();
        foreach (var fila in consulta.Comparativa.Filas)
        {
            var elegido = _elegidos.GetValueOrDefault(fila.IdProducto);
            Filas.Add(new FilaComparativa(
                fila.IdProducto,
                fila.NombreMedicamento,
                fila.Precios
                    .Select(p => new CeldaPrecio(
                        p.Precio is { } precio ? FormatoVisible.Moneda(precio) : string.Empty, p.EsMejor))
                    .ToArray(),
                new[] { SinElegir }
                    .Concat(fila.Cotizantes.Select(p => new OpcionCotizacion(p.IdProveedor, p.Nombre)))
                    .ToArray(),
                fila.MejorPrecio,
                fila.Cotizantes.Any(p => p.IdProveedor == elegido) ? elegido : 0,
                Elegir));
        }

        Historial.Clear();
        foreach (var cotizacion in consulta.Historial)
        {
            Historial.Add(cotizacion);
        }

        Seleccionada = null;
    }

    private void Elegir(int idProducto, int idProveedor) => _elegidos[idProducto] = idProveedor;

    private Task CrearAsync() => EjecutarAsync("Registro", MensajesCotizaciones.ErrorOperacion, async () =>
    {
        var (producto, proveedor) = (IdMedicamentoFicha, IdProveedorFicha);
        var precio = LeerPrecio();
        var fecha = LeerFecha();
        var promocion = Promocion;

        await Task.Run(() => _servicio.Registrar(producto, proveedor, precio, fecha, promocion));
        _mensajes.MostrarExito(MensajesCotizaciones.Titulo, MensajesCotizaciones.CotizacionRegistrada);
        Limpiar();
        await ConsultarAsync();
    });

    private Task ConfirmarActualizacionAsync() => EjecutarAsync("Actualización", MensajesCotizaciones.ErrorOperacion, async () =>
    {
        if (_editando is not { } cotizacion)
        {
            return;
        }

        var precio = LeerPrecio();
        var fecha = LeerFecha();
        var promocion = Promocion;

        await Task.Run(() => _servicio.Actualizar(cotizacion.IdCotizacion, precio, fecha, promocion));
        _mensajes.MostrarExito(MensajesCotizaciones.Titulo, MensajesCotizaciones.CotizacionActualizada);
        Limpiar();
        await ConsultarAsync();
    });

    private Task EliminarAsync() => EjecutarAsync("Eliminación", MensajesCotizaciones.ErrorOperacion, async () =>
    {
        if (Seleccionada is not { } cotizacion
            || !_mensajes.Confirmar("COT", null, MensajesCotizaciones.ConfirmarEliminacion))
        {
            return;
        }

        await Task.Run(() => _servicio.Eliminar(cotizacion.IdCotizacion));
        _mensajes.MostrarExito(MensajesCotizaciones.Titulo, MensajesCotizaciones.CotizacionEliminada);
        await ConsultarAsync();
    });

    private Task ExportarAsync(FormatoPedido formato) => EjecutarAsync("Exportación", MensajesCotizaciones.ErrorExportacion, async () =>
    {
        var proveedor = IdProveedorExportar;
        var elegidos = new Dictionary<int, int>(_elegidos);

        var ruta = await Task.Run(() => _servicio.Exportar(proveedor, elegidos, formato));
        _mensajes.MostrarExito(
            MensajesCotizaciones.Titulo,
            string.Format(
                MensajesCotizaciones.ArchivoGenerado,
                Path.GetFileName(ruta),
                formato == FormatoPedido.Csv ? "CSV" : "PDF"));
    });

    // Un texto que no es un número llega al servicio como «sin precio», que lo rechaza con su mensaje.
    private decimal? LeerPrecio() => FormatoVisible.TryLeerMonto(PrecioTexto, out var precio) ? precio : null;

    private DateOnly? LeerFecha() => Fecha is { } dia ? DateOnly.FromDateTime(dia) : null;

    private DateTime HoyComoFecha() => _servicio.Hoy.ToDateTime(TimeOnly.MinValue);

    private void Actualizar()
    {
        if (Seleccionada is not { } cotizacion)
        {
            return;
        }

        _editando = cotizacion;

        // Solo los suyos: el proveedor puede estar de baja y aun así se corrige (DEC-121).
        MedicamentosFicha = new[] { new OpcionCotizacion(cotizacion.IdProducto, cotizacion.NombreMedicamento) };
        ProveedoresFicha = new[] { new OpcionCotizacion(cotizacion.IdProveedor, cotizacion.NombreProveedor) };
        _idMedicamentoFicha = cotizacion.IdProducto;
        _idProveedorFicha = cotizacion.IdProveedor;
        Notificar(nameof(IdMedicamentoFicha));
        Notificar(nameof(IdProveedorFicha));
        PrecioTexto = FormatoVisible.Monto(cotizacion.Precio);
        Fecha = cotizacion.Fecha.ToDateTime(TimeOnly.MinValue);
        Promocion = cotizacion.Promocion;

        Ficha.Seleccionar(true);
        Ficha.IniciarEdicion();
        PestanaSeleccionada = PestanaComparativa;
    }

    /// <summary>Vacía la ficha y descarta la edición sin guardar; no escribe en la base.</summary>
    private void Limpiar()
    {
        _editando = null;
        Seleccionada = null;
        MedicamentosFicha = _medicamentos;
        ProveedoresFicha = _proveedoresActivos;
        _idMedicamentoFicha = 0;
        _idProveedorFicha = 0;
        Notificar(nameof(IdMedicamentoFicha));
        Notificar(nameof(IdProveedorFicha));
        PrecioTexto = string.Empty;
        Fecha = HoyComoFecha();
        Promocion = null;
        Ficha.Reiniciar();
    }

    private void NotificarComandos()
    {
        CrearCommand.NotificarPuedeEjecutar();
        ActualizarCommand.NotificarPuedeEjecutar();
        ConfirmarActualizacionCommand.NotificarPuedeEjecutar();
        EliminarCommand.NotificarPuedeEjecutar();
        Notificar(nameof(MotivoCambiarCotizacion));
    }

    private async Task EjecutarAsync(string operacion, string mensajeError, Func<Task> accion)
    {
        try
        {
            await accion();
        }
        catch (ReglaDeNegocioException ex)
        {
            _mensajes.MostrarAdvertencia(MensajesCotizaciones.Titulo, ex.Message);
        }
        catch (AccesoDenegadoException ex)
        {
            RegistrarError(operacion, ex);
            _mensajes.MostrarError(MensajesCotizaciones.Titulo, MensajesCotizaciones.AccesoDenegado);
        }
        catch (Exception ex)
        {
            RegistrarError(operacion, ex);
            _mensajes.MostrarError(MensajesCotizaciones.Titulo, mensajeError);
        }
    }

    private static void RegistrarError(string operacion, Exception excepcion) =>
        Trace.TraceError("[Cotizaciones] {0}: {1}", operacion, excepcion);
}
