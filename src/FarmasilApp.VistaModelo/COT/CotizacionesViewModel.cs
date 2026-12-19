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
/// Ficha (DEC-098, DEC-120): «Registrar» solo se habilita sin selección. Con una cotización seleccionada en el
/// historial, la ficha es de solo lectura hasta «Actualizar», y entonces se corrigen precio, fecha y promoción
/// (ESP-0051).
/// </remarks>
public sealed class CotizacionesViewModel : ViewModelBase
{
    private static readonly OpcionCotizacion TodosLosMedicamentos = new(0, "Todos");
    private static readonly OpcionCotizacion SinElegir = new(0, "Sin elegir");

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
        ActualizarCommand = new RelayCommand(() => Ficha.IniciarEdicion(), () => Ficha.PuedeIniciarEdicion);
        ConfirmarActualizacionCommand = new AsyncRelayCommand(ConfirmarActualizacionAsync, () => Ficha.PuedeGuardarCambios);
        EliminarCommand = new AsyncRelayCommand(EliminarAsync, () => Ficha.PuedeDarDeBaja);
        LimpiarCommand = new RelayCommand(Limpiar);
        ExportarCommand = new AsyncRelayCommand(ExportarAsync);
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

    public AsyncRelayCommand ExportarCommand { get; }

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

    public CotizacionConsulta? Seleccionada
    {
        get => _seleccionada;
        set
        {
            if (!Establecer(ref _seleccionada, value))
            {
                return;
            }

            Ficha.Seleccionar(value is not null);
            CargarFicha();
        }
    }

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

        _medicamentos = medicamentos;
        _proveedoresActivos = proveedores.Select(p => new OpcionCotizacion(p.IdProveedor, p.RazonSocial)).ToArray();

        MedicamentosFiltro = new[] { TodosLosMedicamentos }.Concat(medicamentos).ToArray();
        ProveedoresExportar = _proveedoresActivos;

        _idFiltroProducto = medicamentos.Any(m => m.Id == filtro) ? filtro : 0;
        Notificar(nameof(IdFiltroProducto));
        _idProveedorExportar = _proveedoresActivos.Any(p => p.Id == exportar) ? exportar : 0;
        Notificar(nameof(IdProveedorExportar));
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

        Limpiar();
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
        await ConsultarAsync();
    });

    private Task ConfirmarActualizacionAsync() => EjecutarAsync("Actualización", MensajesCotizaciones.ErrorOperacion, async () =>
    {
        if (Seleccionada is not { } cotizacion)
        {
            return;
        }

        var precio = LeerPrecio();
        var fecha = LeerFecha();
        var promocion = Promocion;

        await Task.Run(() => _servicio.Actualizar(cotizacion.IdCotizacion, precio, fecha, promocion));
        _mensajes.MostrarExito(MensajesCotizaciones.Titulo, MensajesCotizaciones.CotizacionActualizada);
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

    private Task ExportarAsync() => EjecutarAsync("Exportación", MensajesCotizaciones.ErrorExportacion, async () =>
    {
        var proveedor = IdProveedorExportar;
        var elegidos = new Dictionary<int, int>(_elegidos);

        var ruta = await Task.Run(() => _servicio.Exportar(proveedor, elegidos));
        _mensajes.MostrarExito(
            MensajesCotizaciones.Titulo,
            string.Format(MensajesCotizaciones.ArchivoGenerado, Path.GetFileName(ruta)));
    });

    // Un texto que no es un número llega al servicio como «sin precio», que lo rechaza con su mensaje.
    private decimal? LeerPrecio() => FormatoVisible.TryLeerMonto(PrecioTexto, out var precio) ? precio : null;

    private DateOnly? LeerFecha() => Fecha is { } dia ? DateOnly.FromDateTime(dia) : null;

    private DateTime HoyComoFecha() => _servicio.Hoy.ToDateTime(TimeOnly.MinValue);

    /// <summary>Quita la selección, vacía la ficha y descarta la edición sin guardar; no escribe en la base.</summary>
    private void Limpiar()
    {
        Seleccionada = null;
        CargarFicha();
        Ficha.Reiniciar();
    }

    private void CargarFicha()
    {
        if (Seleccionada is { } cotizacion)
        {
            // Solo las suyas: el proveedor puede estar de baja y aun así se corrige o elimina (DEC-121).
            MedicamentosFicha = new[] { new OpcionCotizacion(cotizacion.IdProducto, cotizacion.NombreMedicamento) };
            ProveedoresFicha = new[] { new OpcionCotizacion(cotizacion.IdProveedor, cotizacion.NombreProveedor) };
            _idMedicamentoFicha = cotizacion.IdProducto;
            _idProveedorFicha = cotizacion.IdProveedor;
            PrecioTexto = FormatoVisible.Monto(cotizacion.Precio);
            Fecha = cotizacion.Fecha.ToDateTime(TimeOnly.MinValue);
            Promocion = cotizacion.Promocion;
        }
        else
        {
            MedicamentosFicha = _medicamentos;
            ProveedoresFicha = _proveedoresActivos;
            _idMedicamentoFicha = 0;
            _idProveedorFicha = 0;
            PrecioTexto = string.Empty;
            Fecha = HoyComoFecha();
            Promocion = null;
        }

        Notificar(nameof(IdMedicamentoFicha));
        Notificar(nameof(IdProveedorFicha));
    }

    private void NotificarComandos()
    {
        CrearCommand.NotificarPuedeEjecutar();
        ActualizarCommand.NotificarPuedeEjecutar();
        ConfirmarActualizacionCommand.NotificarPuedeEjecutar();
        EliminarCommand.NotificarPuedeEjecutar();
    }

    private async Task EjecutarAsync(string operacion, string mensajeError, Func<Task> accion)
    {
        try
        {
            await accion();
        }
        catch (ReglaDeNegocioException ex)
        {
            _mensajes.MostrarError(MensajesCotizaciones.Titulo, ex.Message);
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
