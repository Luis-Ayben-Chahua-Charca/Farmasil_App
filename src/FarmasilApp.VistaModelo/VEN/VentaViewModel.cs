using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.PAG;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.VEN;

/// <summary>
/// VistaModelo de la pantalla de venta, <c>ART-MKP-VEN-0001</c> (ESP-0001; DEC-066, DEC-067): catálogo de medicamentos
/// vendibles, detalle del medicamento con la remesa FEFO, y detalle de la venta con su total.
/// </summary>
/// <remarks>
/// <para><b>Qué hace y qué no.</b> Enlaza la pantalla con <see cref="VentaServicio"/> y con el <see cref="CarritoVenta"/>
/// en curso. No contiene reglas de negocio: cada línea la valida el servicio. El detalle no se guarda; salir de la
/// pantalla lo descarta (DEC-067).</para>
/// <para><b>Errores (DEC-072).</b> Una línea rechazada muestra el mensaje de <see cref="ReglaDeNegocioException"/> en
/// <c>VEN-LBL-ADVERTENCIAS</c>. <see cref="AccesoDenegadoException"/> y cualquier otra excepción se registran con
/// <see cref="Trace"/> y muestran un mensaje de <see cref="MensajesVentas"/>, nunca el texto técnico.</para>
/// <para><b>Restricciones 'Bloqueante' (DEC-131).</b> Si la línea es válida y el medicamento tiene alguna, se confirman en
/// <c>VEN-MDL-CONFIRMAR-RESTRICCION</c> antes de agregarla, una sola vez por venta (DEC-140); con «Cancelar» la línea no se
/// agrega.</para>
/// <para><b>Registrar la venta.</b> <c>VEN-BTN-CREAR-VENTA</c> llama a <see cref="VentaServicio.RegistrarVenta"/>, que
/// valida el detalle y el método de pago (ESP-0001). Si se registra, se vacía el detalle, se recarga el catálogo, cuyo
/// stock cambió, y se informa con <see cref="IMensajeServicio.MostrarExito"/>, como en los demás módulos; si no, el
/// motivo va a <c>VEN-LBL-ADVERTENCIAS</c> y el detalle se conserva (VP-01).</para>
/// <para><b>Ventas registradas (ESP-0002, DEC-110).</b> La segunda pestaña filtra por día y por medicamento con
/// <c>VEN-BTN-LEER-VENTA</c>, carga <c>VEN-TBL-REGISTRO-VENTAS</c> y muestra el detalle de la venta elegida en
/// <c>VEN-TBL-DETALLE-VENTA-REGISTRADA</c>, sin tocar la venta en curso. Sus mensajes van a <see cref="MensajeConsulta"/>.
/// Después de registrar, actualizar o eliminar una venta, la consulta ya hecha se repite con los mismos filtros.</para>
/// <para><b>Actualizar y eliminar (ESP-0003, ESP-0004, DEC-118).</b> Parten de la venta elegida en la segunda pestaña y son
/// del Administrador. Actualizar la carga en la primera, en lugar de la venta en curso, que debe estar vacía: los mismos
/// controles trabajan entonces sobre esa venta hasta guardar los cambios o descartarlos con <c>VEN-BTN-LIMPIAR-VENTA</c>.
/// Lo que impide empezar o eliminar se informa con <see cref="IMensajeServicio.MostrarAdvertencia"/> (DEC-129); lo que
/// impide guardar, en <c>VEN-LBL-ADVERTENCIAS</c>, y los cambios se conservan.</para>
/// </remarks>
public sealed class VentaViewModel : ViewModelBase
{
    /// <summary>Opción del filtro de acción terapéutica que no filtra.</summary>
    public const string TodasLasAcciones = "Todas";

    /// <summary>Opción de <c>VEN-CMB-PRODUCTO-VENTA</c> que no filtra por medicamento.</summary>
    public static readonly MedicamentoConVentasDto TodosLosMedicamentos = new(0, "Todos");

    private readonly VentaServicio _servicio;
    private readonly IMensajeServicio _mensajes;
    private readonly ISesion _sesion;
    private readonly CarritoVenta _carrito = new();

    private IReadOnlyList<MedicamentoVendibleDto> _catalogo = Array.Empty<MedicamentoVendibleDto>();
    private string? _busqueda;
    private string _accionSeleccionada = TodasLasAcciones;
    private MedicamentoVendibleDto? _medicamentoSeleccionado;
    private RemesaVendibleDto? _remesaSeleccionada;
    private PresentacionOpcion? _presentacionSeleccionada;
    private string _cantidad = string.Empty;
    private LineaVenta? _lineaSeleccionada;
    private MetodoPagoDto? _metodoPagoSeleccionado;
    private DateTime _fechaVenta;
    private string _advertencias = string.Empty;
    private DateTime? _fechaConsulta;
    private int _idProductoConsulta;
    private VentaRegistradaFila? _ventaRegistradaSeleccionada;
    private string _mensajeConsulta = string.Empty;
    private bool _consultaRealizada;
    private int _turnoConsulta;
    private int _pestanaSeleccionada;
    private VentaEnEdicion? _edicion;
    private bool _detalleOcupado;

    public VentaViewModel(VentaServicio servicio, IMensajeServicio mensajes, ISesion sesion)
    {
        _servicio = servicio ?? throw new ArgumentNullException(nameof(servicio));
        _mensajes = mensajes ?? throw new ArgumentNullException(nameof(mensajes));
        _sesion = sesion ?? throw new ArgumentNullException(nameof(sesion));

        InicializarCommand = new AsyncRelayCommand(InicializarAsync);
        SeleccionarProductoCommand = new RelayCommand<MedicamentoVendibleDto>(SeleccionarProducto);
        AgregarProductoCommand = new AsyncRelayCommand(
            AgregarProductoAsync, () => RemesaSeleccionada is not null && PresentacionSeleccionada is not null);
        QuitarProductoCommand = new RelayCommand(QuitarProducto, () => LineaSeleccionada is not null);
        ReducirCantidadCommand = new RelayCommand(ReducirCantidad, () => LineaSeleccionada is { Cantidad: > 1 });
        CrearVentaCommand = new AsyncRelayCommand(CrearVentaAsync, () => !EditandoVenta);
        LeerVentasCommand = new AsyncRelayCommand(LeerVentasAsync);
        ActualizarVentaCommand = new AsyncRelayCommand(ActualizarVentaAsync, PuedeCambiarVenta);
        ConfirmarActualizacionCommand = new AsyncRelayCommand(ConfirmarActualizacionAsync, () => EditandoVenta);
        LimpiarVentaCommand = new AsyncRelayCommand(LimpiarVentaAsync, () => EditandoVenta && !_detalleOcupado);
        EliminarVentaCommand = new AsyncRelayCommand(EliminarVentaAsync, PuedeCambiarVenta);
    }

    /// <summary>Tarjetas de <c>VEN-PNL-CATALOGO</c>: el catálogo con el buscador y el filtro aplicados.</summary>
    public ObservableCollection<MedicamentoVendibleDto> Medicamentos { get; } = new();

    /// <summary>Opciones de <c>VEN-CMB-FILTRO-ACCION-TERAPEUTICA</c>.</summary>
    public ObservableCollection<string> AccionesTerapeuticas { get; } = new() { TodasLasAcciones };

    /// <summary>Opciones de <c>VEN-CMB-LOTE-VENTA</c>: las remesas vendibles del medicamento, la FEFO primero.</summary>
    public ObservableCollection<RemesaVendibleDto> Remesas { get; } = new();

    /// <summary>Opciones de <c>VEN-CMB-PRESENTACION-VENTA</c>: cómo se vende la remesa elegida, la unidad primero (DEC-135).</summary>
    public ObservableCollection<PresentacionOpcion> Presentaciones { get; } = new();

    /// <summary>Filas de <c>VEN-TBL-DETALLE-VENTA</c>.</summary>
    public ObservableCollection<LineaVenta> Lineas { get; } = new();

    /// <summary>Opciones de <c>VEN-CMB-METODO-PAGO</c>.</summary>
    public ObservableCollection<MetodoPagoDto> MetodosPago { get; } = new();

    public AsyncRelayCommand InicializarCommand { get; }

    /// <summary><c>VEN-BTN-SELECCIONAR-PRODUCTO</c>: elige el medicamento y prepara la remesa FEFO con cantidad 1.</summary>
    public RelayCommand<MedicamentoVendibleDto> SeleccionarProductoCommand { get; }

    /// <summary><c>VEN-BTN-AGREGAR-PRODUCTO</c>: el único camino que valida y agrega una línea (DEC-067).</summary>
    public AsyncRelayCommand AgregarProductoCommand { get; }

    /// <summary><c>VEN-BTN-QUITAR-PRODUCTO</c>.</summary>
    public RelayCommand QuitarProductoCommand { get; }

    /// <summary><c>VEN-BTN-REDUCIR-CANTIDAD</c>: resta 1 a la cantidad de la línea elegida, si es mayor que 1 (DEC-140, DEC-135).</summary>
    public RelayCommand ReducirCantidadCommand { get; }

    /// <summary><c>VEN-BTN-CREAR-VENTA</c>: registra la venta (ESP-0001).</summary>
    public AsyncRelayCommand CrearVentaCommand { get; }

    /// <summary><c>VEN-BTN-LEER-VENTA</c>: consulta las ventas registradas (ESP-0002).</summary>
    public AsyncRelayCommand LeerVentasCommand { get; }

    /// <summary><c>VEN-BTN-ACTUALIZAR-VENTA</c>: carga la venta elegida para modificarla (ESP-0003).</summary>
    public AsyncRelayCommand ActualizarVentaCommand { get; }

    /// <summary><c>VEN-BTN-CONFIRMAR-ACTUALIZACION</c>: guarda los cambios de la venta que se actualiza (ESP-0003).</summary>
    public AsyncRelayCommand ConfirmarActualizacionCommand { get; }

    /// <summary><c>VEN-BTN-LIMPIAR-VENTA</c>: descarta los cambios y vuelve a una venta nueva, sin confirmar (DEC-118).</summary>
    public AsyncRelayCommand LimpiarVentaCommand { get; }

    /// <summary><c>VEN-BTN-ELIMINAR-VENTA</c>: elimina la venta elegida, tras confirmar (ESP-0004).</summary>
    public AsyncRelayCommand EliminarVentaCommand { get; }

    /// <summary>Pestaña <c>VEN-PNL-VENTAS-REGISTRADAS</c>; la 0 es <c>VEN-PNL-NUEVA-VENTA</c>.</summary>
    public const int PestanaVentasRegistradas = 1;

    /// <summary>Última consulta que la pantalla inició sola al abrir la pestaña (DEC-128); las pruebas la esperan.</summary>
    public Task ConsultaEnCurso { get; private set; } = Task.CompletedTask;

    /// <summary>
    /// Pestaña abierta: 0 es <c>VEN-PNL-NUEVA-VENTA</c> y 1, <c>VEN-PNL-VENTAS-REGISTRADAS</c>. La primera vez que se
    /// abre la segunda consulta sola, con la fecha de hoy y «Todos» (DEC-128, HAL-068); después solo se refresca al
    /// registrar, actualizar o eliminar, o al pulsar <c>VEN-BTN-LEER-VENTA</c>.
    /// </summary>
    public int PestanaSeleccionada
    {
        get => _pestanaSeleccionada;
        set
        {
            if (!Establecer(ref _pestanaSeleccionada, value))
            {
                return;
            }

            if (value == PestanaVentasRegistradas && !_consultaRealizada && FechaConsulta is not null)
            {
                ConsultaEnCurso = LeerVentasAsync();
            }
        }
    }

    /// <summary>Si la primera pestaña muestra una venta registrada que se actualiza, en vez de la venta en curso.</summary>
    public bool EditandoVenta => _edicion is not null;

    /// <summary><c>VEN-LBL-VENTA-EN-EDICION</c>: qué venta se actualiza; vacío si ninguna.</summary>
    public string VentaEnEdicion => _edicion is null
        ? string.Empty
        : string.Format(
            CultureInfo.CurrentCulture,
            MensajesVentas.VentaEnEdicion,
            CodigoVisible.Venta(_edicion.IdVenta, _edicion.FechaHora));

    private bool EsAdministrador => _sesion.UsuarioActual.Rol == Rol.Administrador;

    /// <summary>Por qué no se puede actualizar ni eliminar, o <c>null</c> si se puede (DEC-075, DEC-118).</summary>
    public string? MotivoCambiarVenta =>
        !EsAdministrador ? MensajesPermisos.SoloAdministrador
        : EditandoVenta ? MensajesVentas.EdicionEnCurso
        : null;

    /// <summary>Opciones de <c>VEN-CMB-PRODUCTO-VENTA</c>: «Todos» y los medicamentos con ventas (DEC-110).</summary>
    public ObservableCollection<MedicamentoConVentasDto> MedicamentosConsulta { get; } = new() { TodosLosMedicamentos };

    /// <summary>Filas de <c>VEN-TBL-REGISTRO-VENTAS</c>.</summary>
    public ObservableCollection<VentaRegistradaFila> VentasRegistradas { get; } = new();

    /// <summary>Filas de <c>VEN-TBL-DETALLE-VENTA-REGISTRADA</c>: el detalle de la venta elegida.</summary>
    public ObservableCollection<LineaVentaRegistradaFila> DetalleVentaRegistrada { get; } = new();

    /// <summary><c>VEN-FEC-FECHA-VENTA</c>: día de la consulta; al abrir la pantalla, el de hoy.</summary>
    public DateTime? FechaConsulta
    {
        get => _fechaConsulta;
        set => Establecer(ref _fechaConsulta, value);
    }

    /// <summary>
    /// <c>VEN-CMB-PRODUCTO-VENTA</c>: el medicamento elegido, o 0 para «Todos». Se enlaza por valor
    /// (<c>SelectedValue</c>): así el combo encuentra la opción aunque sus elementos lleguen después del enlace.
    /// </summary>
    public int IdProductoConsulta
    {
        get => _idProductoConsulta;
        set => Establecer(ref _idProductoConsulta, value);
    }

    /// <summary>Venta elegida en <c>VEN-TBL-REGISTRO-VENTAS</c>; carga su detalle.</summary>
    public VentaRegistradaFila? VentaRegistradaSeleccionada
    {
        get => _ventaRegistradaSeleccionada;
        set
        {
            if (Establecer(ref _ventaRegistradaSeleccionada, value))
            {
                DetalleVentaRegistrada.Clear();
                foreach (var linea in value?.Detalle ?? Array.Empty<LineaVentaRegistradaFila>())
                {
                    DetalleVentaRegistrada.Add(linea);
                }

                NotificarCambiosDeVenta();
            }
        }
    }

    /// <summary>Resultado o motivo de la última consulta de ventas registradas.</summary>
    public string MensajeConsulta
    {
        get => _mensajeConsulta;
        private set => Establecer(ref _mensajeConsulta, value);
    }

    /// <summary><c>VEN-SRH-PRODUCTO</c>: filtra el catálogo por nombre mientras se escribe.</summary>
    public string? Busqueda
    {
        get => _busqueda;
        set
        {
            if (Establecer(ref _busqueda, value))
            {
                AplicarFiltro();
            }
        }
    }

    /// <summary><c>VEN-CMB-FILTRO-ACCION-TERAPEUTICA</c>.</summary>
    public string AccionSeleccionada
    {
        get => _accionSeleccionada;
        set
        {
            if (Establecer(ref _accionSeleccionada, value ?? TodasLasAcciones))
            {
                AplicarFiltro();
            }
        }
    }

    /// <summary>Medicamento elegido: alimenta <c>VEN-PNL-DETALLE-MEDICAMENTO</c>.</summary>
    public MedicamentoVendibleDto? MedicamentoSeleccionado
    {
        get => _medicamentoSeleccionado;
        private set
        {
            if (Establecer(ref _medicamentoSeleccionado, value))
            {
                Notificar(nameof(HayMedicamentoSeleccionado));
            }
        }
    }

    public bool HayMedicamentoSeleccionado => MedicamentoSeleccionado is not null;

    /// <summary><c>VEN-CMB-LOTE-VENTA</c>.</summary>
    public RemesaVendibleDto? RemesaSeleccionada
    {
        get => _remesaSeleccionada;
        set
        {
            if (Establecer(ref _remesaSeleccionada, value))
            {
                Notificar(nameof(FechaVencimientoRemesa));
                CargarPresentaciones(value);
                AgregarProductoCommand.NotificarPuedeEjecutar();
            }
        }
    }

    /// <summary><c>VEN-CMB-PRESENTACION-VENTA</c>: cómo se vende, con su precio.</summary>
    public PresentacionOpcion? PresentacionSeleccionada
    {
        get => _presentacionSeleccionada;
        set
        {
            if (Establecer(ref _presentacionSeleccionada, value))
            {
                AgregarProductoCommand.NotificarPuedeEjecutar();
            }
        }
    }

    /// <summary><c>VEN-LBL-FECHA-VENCIMIENTO</c>: vencimiento de la remesa elegida, solo lectura.</summary>
    public string FechaVencimientoRemesa =>
        RemesaSeleccionada is null
            ? string.Empty
            : FormatoVisible.Fecha(RemesaSeleccionada.FechaVencimiento);

    /// <summary><c>VEN-NUM-CANTIDAD-VENTA</c>. Es texto: la validación de entero positivo es del servicio.</summary>
    public string Cantidad
    {
        get => _cantidad;
        set => Establecer(ref _cantidad, value ?? string.Empty);
    }

    /// <summary>Línea elegida en <c>VEN-TBL-DETALLE-VENTA</c>.</summary>
    public LineaVenta? LineaSeleccionada
    {
        get => _lineaSeleccionada;
        set
        {
            if (Establecer(ref _lineaSeleccionada, value))
            {
                QuitarProductoCommand.NotificarPuedeEjecutar();
                ReducirCantidadCommand.NotificarPuedeEjecutar();
            }
        }
    }

    /// <summary><c>VEN-CMB-METODO-PAGO</c>.</summary>
    public MetodoPagoDto? MetodoPagoSeleccionado
    {
        get => _metodoPagoSeleccionado;
        set => Establecer(ref _metodoPagoSeleccionado, value);
    }

    /// <summary><c>VEN-LBL-MONTO-TOTAL</c>.</summary>
    public decimal MontoTotal => _carrito.MontoTotal;

    /// <summary>
    /// <c>VEN-LBL-FECHA-VENTA</c>: fecha y hora del sistema al abrir la pantalla; al actualizar una venta, la de esa venta,
    /// que no cambia.
    /// </summary>
    public DateTime FechaVenta
    {
        get => _fechaVenta;
        private set => Establecer(ref _fechaVenta, value);
    }

    /// <summary><c>VEN-LBL-ADVERTENCIAS</c>: motivo del último rechazo o avisos informativos; vacío si no hay.</summary>
    public string Advertencias
    {
        get => _advertencias;
        private set => Establecer(ref _advertencias, value);
    }

    private async Task InicializarAsync()
    {
        await EjecutarAsync("Carga", MensajesVentas.ErrorCarga, async () =>
        {
            var (catalogo, metodos, fecha, vendidos) = await Task.Run(() =>
                (_servicio.MedicamentosVendibles(), _servicio.MetodosPagoActivos(), _servicio.FechaHoraSistema(),
                    _servicio.MedicamentosConVentas()));

            _catalogo = catalogo;
            CargarAccionesTerapeuticas(catalogo);
            CargarMetodosPago(metodos);
            FechaVenta = fecha;
            FechaConsulta ??= fecha.Date;
            CargarMedicamentosConsulta(vendidos);
            AplicarFiltro();
        });
    }

    // La lista no se vacía: el combo de WPF pierde lo que muestra al quitar la opción elegida y no la recupera en la
    // aplicación (HAL-065). Solo salen las acciones que dejaron de figurar; «Todas» queda siempre primera.
    private void CargarAccionesTerapeuticas(IReadOnlyList<MedicamentoVendibleDto> catalogo)
    {
        var acciones = catalogo.SelectMany(m => m.AccionesTerapeuticas).Distinct().Order().ToList();

        if (AccionSeleccionada != TodasLasAcciones && !acciones.Contains(AccionSeleccionada))
        {
            AccionSeleccionada = TodasLasAcciones;
        }

        for (var i = AccionesTerapeuticas.Count - 1; i > 0; i--)
        {
            if (!acciones.Contains(AccionesTerapeuticas[i]))
            {
                AccionesTerapeuticas.RemoveAt(i);
            }
        }

        for (var i = 0; i < acciones.Count; i++)
        {
            if (!AccionesTerapeuticas.Contains(acciones[i]))
            {
                AccionesTerapeuticas.Insert(i + 1, acciones[i]);
            }
        }
    }

    private void CargarMetodosPago(IReadOnlyList<MetodoPagoDto> metodos)
    {
        MetodosPago.Clear();
        foreach (var metodo in metodos)
        {
            MetodosPago.Add(metodo);
        }

        MetodoPagoSeleccionado = metodos.FirstOrDefault();
    }

    private void CargarMedicamentosConsulta(IReadOnlyList<MedicamentoConVentasDto> vendidos)
    {
        MedicamentosConsulta.Clear();
        MedicamentosConsulta.Add(TodosLosMedicamentos);
        foreach (var medicamento in vendidos)
        {
            MedicamentosConsulta.Add(medicamento);
        }

        // Al vaciar la lista, el combo pierde su selección: se avisa para que vuelva a mostrar la elegida, o «Todos» si
        // ese medicamento ya no figura.
        if (MedicamentosConsulta.All(m => m.IdProducto != _idProductoConsulta))
        {
            _idProductoConsulta = TodosLosMedicamentos.IdProducto;
        }

        Notificar(nameof(IdProductoConsulta));
    }

    private async Task LeerVentasAsync()
    {
        var fecha = FechaConsulta is { } dia ? DateOnly.FromDateTime(dia) : (DateOnly?)null;
        var idProducto = IdProductoConsulta == TodosLosMedicamentos.IdProducto ? (int?)null : IdProductoConsulta;

        // Si otra consulta empieza mientras esta espera (la automática y el botón), solo vale la última.
        var turno = ++_turnoConsulta;
        VentaRegistradaSeleccionada = null;
        VentasRegistradas.Clear();

        try
        {
            var (ventas, vendedores, metodos) = await Task.Run(() =>
            {
                var consultadas = _servicio.ConsultarVentas(fecha, idProducto);
                return (consultadas, _servicio.Vendedores(consultadas), _servicio.NombresDeMetodosPago(consultadas));
            });

            if (turno != _turnoConsulta)
            {
                return;
            }

            foreach (var venta in ventas)
            {
                VentasRegistradas.Add(new VentaRegistradaFila(
                    venta,
                    vendedores.GetValueOrDefault(venta.IdUsuario, $"Usuario {venta.IdUsuario}"),
                    metodos.GetValueOrDefault(venta.IdMetodoPago, $"Método {venta.IdMetodoPago}")));
            }

            _consultaRealizada = true;
            MensajeConsulta = ventas.Count == 0
                ? MensajesVentas.SinVentas
                : string.Format(CultureInfo.CurrentCulture, MensajesVentas.VentasEncontradas, ventas.Count);
        }
        catch (ReglaDeNegocioException ex)
        {
            MensajeConsulta = ex.Message;
        }
        catch (AccesoDenegadoException ex)
        {
            Registrar("Consultar ventas", ex);
            MensajeConsulta = MensajesVentas.AccesoDenegado;
        }
        catch (Exception ex)
        {
            Registrar("Consultar ventas", ex);
            MensajeConsulta = MensajesVentas.ErrorConsulta;
        }
    }

    private void AplicarFiltro()
    {
        var accion = AccionSeleccionada == TodasLasAcciones ? null : AccionSeleccionada;

        Medicamentos.Clear();
        foreach (var medicamento in VentaServicio.Filtrar(_catalogo, Busqueda, accion))
        {
            Medicamentos.Add(medicamento);
        }
    }

    private void SeleccionarProducto(MedicamentoVendibleDto? medicamento)
    {
        if (medicamento is null)
        {
            return;
        }

        try
        {
            var remesas = _edicion is { } edicion
                ? _servicio.RemesasParaActualizar(medicamento.IdProducto, edicion)
                : _servicio.RemesasSugeridas(medicamento.IdProducto);

            // Otro medicamento empieza por unidad.
            PresentacionSeleccionada = null;
            MedicamentoSeleccionado = medicamento;
            Remesas.Clear();
            foreach (var remesa in remesas)
            {
                Remesas.Add(remesa);
            }

            // La primera es la FEFO. Sin remesas vendibles no se puede agregar nada.
            RemesaSeleccionada = remesas.FirstOrDefault();
            Cantidad = "1";
            Advertencias = remesas.Count == 0 ? MensajesVentas.SinRemesa : string.Empty;
        }
        catch (Exception ex)
        {
            Registrar("Selección", ex);
            Advertencias = ex is AccesoDenegadoException ? MensajesVentas.AccesoDenegado : MensajesVentas.ErrorCarga;
        }
    }

    // Al cambiar de lote se conserva la presentación elegida, si el otro lote también se vende así.
    private void CargarPresentaciones(RemesaVendibleDto? remesa)
    {
        var elegida = PresentacionSeleccionada?.Presentacion.Presentacion;

        Presentaciones.Clear();
        foreach (var presentacion in remesa?.Presentaciones ?? Array.Empty<PresentacionDto>())
        {
            Presentaciones.Add(new PresentacionOpcion(presentacion));
        }

        PresentacionSeleccionada =
            Presentaciones.FirstOrDefault(p => p.Presentacion.Presentacion == elegida) ?? Presentaciones.FirstOrDefault();
    }

    private async Task AgregarProductoAsync()
    {
        var (remesa, presentacion, texto, edicion) =
            (RemesaSeleccionada, PresentacionSeleccionada?.Presentacion, Cantidad, _edicion);

        OcuparDetalle(true);
        await EjecutarAsync("Agregar producto", MensajesVentas.ErrorOperacion, async () =>
        {
            // «Agregar producto» es el único camino que valida; un texto que no es entero positivo es cantidad inválida.
            var cantidad = int.TryParse(texto?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var valor) ? valor : 0;

            var porConfirmar = await Task.Run(
                () => _servicio.RestriccionesPorConfirmar(_carrito, remesa, presentacion, cantidad, edicion));
            if (porConfirmar.Count > 0
                && !_mensajes.Confirmar(
                    "VEN",
                    MensajesVentas.TituloRestriccion,
                    MensajesVentas.ConfirmarRestricciones(remesa!.NombreMedicamento, porConfirmar),
                    ConfirmacionDialogViewModel.AccionRestriccion))
            {
                Advertencias = string.Empty;
                return;
            }

            var confirmadas = porConfirmar.Select(r => r.IdRestriccion).ToArray();
            var avisos = await Task.Run(
                () => _servicio.AgregarLinea(_carrito, remesa, presentacion, cantidad, edicion, confirmadas));

            Advertencias = string.Join(Environment.NewLine, avisos);
            ActualizarDetalle();
        });
        OcuparDetalle(false);
    }

    private void QuitarProducto()
    {
        if (LineaSeleccionada is not { } linea)
        {
            return;
        }

        _carrito.Quitar(linea.IdLote, linea.Presentacion);
        Advertencias = string.Empty;
        ActualizarDetalle();
    }

    // La línea sigue elegida, para poder restar varias veces seguidas.
    private void ReducirCantidad()
    {
        if (LineaSeleccionada is not { } linea || !_carrito.QuitarUno(linea.IdLote, linea.Presentacion))
        {
            return;
        }

        Advertencias = string.Empty;
        ActualizarDetalle();
        LineaSeleccionada = Lineas.First(l => l.IdLote == linea.IdLote && l.Presentacion == linea.Presentacion);
    }

    private async Task CrearVentaAsync()
    {
        var metodo = MetodoPagoSeleccionado;
        var registrada = false;

        await EjecutarAsync("Registrar venta", MensajesVentas.ErrorRegistro, async () =>
        {
            await Task.Run(() => _servicio.RegistrarVenta(_carrito, metodo));
            registrada = true;
        });

        if (!registrada)
        {
            return;
        }

        _carrito.Vaciar();
        LimpiarDetalle();
        await RecargarAsync();
        _mensajes.MostrarExito(MensajesVentas.Titulo, MensajesVentas.VentaRegistrada);
    }

    private bool PuedeCambiarVenta() =>
        EsAdministrador && !EditandoVenta && VentaRegistradaSeleccionada is not null;

    private async Task ActualizarVentaAsync()
    {
        if (VentaRegistradaSeleccionada is not { } fila)
        {
            return;
        }

        await EjecutarSobreRegistradaAsync("Cargar la venta", MensajesVentas.ErrorActualizacion, async () =>
        {
            ExigirVentaEnCursoVacia();
            var (edicion, catalogo, metodos) = await Task.Run(() =>
            {
                var cargada = _servicio.IniciarActualizacion(fila.Venta.IdVenta);
                return (cargada, _servicio.MedicamentosParaActualizar(cargada), _servicio.MetodosPagoParaActualizar(cargada));
            });

            // Mientras se cargaba pudo agregarse un producto a la venta en curso.
            ExigirVentaEnCursoVacia();

            _carrito.Cargar(edicion.Lineas);
            EstablecerEdicion(edicion);
            LimpiarDetalle();
            _catalogo = catalogo;
            AplicarFiltro();
            CargarMetodosPago(metodos);
            MetodoPagoSeleccionado = metodos.First(m => m.IdMetodoPago == edicion.IdMetodoPago);
            FechaVenta = edicion.FechaHora;
            PestanaSeleccionada = 0;
        });
    }

    private void ExigirVentaEnCursoVacia()
    {
        if (_carrito.Lineas.Count > 0)
        {
            throw new ReglaDeNegocioException(MensajesVentas.VentaEnCursoConLineas);
        }
    }

    private async Task ConfirmarActualizacionAsync()
    {
        if (_edicion is not { } edicion)
        {
            return;
        }

        var metodo = MetodoPagoSeleccionado;
        var actualizada = false;

        OcuparDetalle(true);
        await EjecutarAsync("Actualizar venta", MensajesVentas.ErrorActualizacion, async () =>
        {
            await Task.Run(() => _servicio.ActualizarVenta(edicion, _carrito, metodo));
            actualizada = true;
        });
        OcuparDetalle(false);

        if (!actualizada)
        {
            return;
        }

        await VolverAVentaNuevaAsync();
        _mensajes.MostrarExito(MensajesVentas.Titulo, MensajesVentas.VentaActualizada);
    }

    private Task LimpiarVentaAsync() => VolverAVentaNuevaAsync();

    private async Task VolverAVentaNuevaAsync()
    {
        _carrito.Vaciar();
        EstablecerEdicion(null);
        LimpiarDetalle();
        MetodoPagoSeleccionado = null;
        await RecargarAsync();
    }

    private async Task EliminarVentaAsync()
    {
        if (VentaRegistradaSeleccionada is not { } fila)
        {
            return;
        }

        var eliminada = false;
        await EjecutarSobreRegistradaAsync("Eliminar venta", MensajesVentas.ErrorEliminacion, async () =>
        {
            await Task.Run(() => _servicio.VerificarEliminacion(fila.Venta.IdVenta));
            if (!_mensajes.Confirmar("VEN", null, MensajesVentas.ConfirmarEliminacion))
            {
                return;
            }

            await Task.Run(() => _servicio.EliminarVenta(fila.Venta));
            eliminada = true;
        });

        if (eliminada)
        {
            await RecargarAsync();
            _mensajes.MostrarExito(MensajesVentas.Titulo, MensajesVentas.VentaEliminada);
        }
    }

    private void EstablecerEdicion(VentaEnEdicion? edicion)
    {
        _edicion = edicion;
        Notificar(nameof(EditandoVenta));
        Notificar(nameof(VentaEnEdicion));
        CrearVentaCommand.NotificarPuedeEjecutar();
        ConfirmarActualizacionCommand.NotificarPuedeEjecutar();
        LimpiarVentaCommand.NotificarPuedeEjecutar();
        NotificarCambiosDeVenta();
    }

    private void NotificarCambiosDeVenta()
    {
        Notificar(nameof(MotivoCambiarVenta));
        ActualizarVentaCommand.NotificarPuedeEjecutar();
        EliminarVentaCommand.NotificarPuedeEjecutar();
    }

    // Mientras se valida una línea o se guardan los cambios, «Limpiar» no puede vaciar el detalle que se está usando.
    private void OcuparDetalle(bool ocupado)
    {
        _detalleOcupado = ocupado;
        LimpiarVentaCommand.NotificarPuedeEjecutar();
    }

    private void LimpiarDetalle()
    {
        ActualizarDetalle();
        MedicamentoSeleccionado = null;
        Remesas.Clear();
        RemesaSeleccionada = null;
        Cantidad = string.Empty;
        Advertencias = string.Empty;
    }

    /// <summary>
    /// El stock vendible cambió: recarga el catálogo, los métodos de pago, la fecha y los medicamentos con ventas, y repite
    /// la consulta de ventas ya hecha. Si la recarga falla, la operación ya quedó guardada: se avisa sin deshacer nada.
    /// </summary>
    private async Task RecargarAsync()
    {
        try
        {
            var (catalogo, metodos, fecha, vendidos) = await Task.Run(() =>
                (_servicio.MedicamentosVendibles(), _servicio.MetodosPagoActivos(), _servicio.FechaHoraSistema(),
                    _servicio.MedicamentosConVentas()));

            var elegido = MetodoPagoSeleccionado?.IdMetodoPago;
            _catalogo = catalogo;
            CargarMetodosPago(metodos);
            MetodoPagoSeleccionado = metodos.FirstOrDefault(m => m.IdMetodoPago == elegido) ?? metodos.FirstOrDefault();
            FechaVenta = fecha;
            CargarMedicamentosConsulta(vendidos);
            AplicarFiltro();
        }
        catch (Exception ex)
        {
            Registrar("Recarga", ex);
            Advertencias = MensajesVentas.ErrorCarga;
        }

        // ESP-0001, ESP-0003 y ESP-0004 actualizan VEN-TBL-REGISTRO-VENTAS: si ya se consultó, se repite la consulta con
        // los mismos filtros.
        if (_consultaRealizada)
        {
            await LeerVentasAsync();
        }
    }

    private void ActualizarDetalle()
    {
        Lineas.Clear();
        foreach (var linea in _carrito.Lineas)
        {
            Lineas.Add(linea);
        }

        LineaSeleccionada = null;
        Notificar(nameof(MontoTotal));
    }

    private Task EjecutarAsync(string operacion, string mensajeError, Func<Task> accion) =>
        EjecutarAsync(
            operacion, mensajeError, accion, mensaje => Advertencias = mensaje, mensaje => Advertencias = mensaje);

    // VEN-LBL-ADVERTENCIAS está en la otra pestaña: lo que falla sobre una venta registrada se muestra en un mensaje.
    private Task EjecutarSobreRegistradaAsync(string operacion, string mensajeError, Func<Task> accion) =>
        EjecutarAsync(
            operacion,
            mensajeError,
            accion,
            mensaje => _mensajes.MostrarAdvertencia(MensajesVentas.Titulo, mensaje),
            mensaje => _mensajes.MostrarError(MensajesVentas.Titulo, mensaje));

    private static async Task EjecutarAsync(
        string operacion,
        string mensajeError,
        Func<Task> accion,
        Action<string> mostrarAdvertencia,
        Action<string> mostrarError)
    {
        try
        {
            await accion();
        }
        catch (ReglaDeNegocioException ex)
        {
            mostrarAdvertencia(ex.Message);
        }
        catch (AccesoDenegadoException ex)
        {
            Registrar(operacion, ex);
            mostrarError(MensajesVentas.AccesoDenegado);
        }
        catch (Exception ex)
        {
            Registrar(operacion, ex);
            mostrarError(mensajeError);
        }
    }

    private static void Registrar(string operacion, Exception excepcion)
    {
        Trace.TraceError("[Ventas] {0}: {1}", operacion, excepcion);
    }
}
