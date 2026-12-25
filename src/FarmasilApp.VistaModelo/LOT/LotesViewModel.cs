using System.Collections.ObjectModel;
using System.Diagnostics;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.LOT;

/// <summary>
/// VistaModelo del módulo de Lotes:
/// ESP-0041 alta, ESP-0042 consulta,
/// ESP-0043 actualización y ESP-0044 baja.
/// </summary>
/// <remarks>
/// <para>Ficha (DEC-098): con una remesa seleccionada es de solo lectura hasta «Actualizar», «Crear remesa» solo se
/// habilita sin selección (HAL-004) y en edición solo queda «Guardar cambios» (HAL-005). La Técnica solo consulta, como
/// indica la matriz de permisos (ILA-0042 sí; ILA-0041, ILA-0043 e ILA-0044 no), así que su ficha es de solo lectura.
/// Los estados comunes los decide <see cref="EstadoFicha"/>.</para>
/// <para>Propio de LOT: en edición, el medicamento y la fecha de ingreso quedan fijos, y el proveedor también si la
/// remesa figura en una orden de devolución, con el motivo de ESP-0043 (HAL-013).</para>
/// <para>Código de barras (DEC-137): el lector lo escribe y manda Enter, que ejecuta <see cref="BuscarCodigoCommand"/>. Un
/// código conocido propone el medicamento, el tipo y la marca, y en una remesa nueva también los precios de la última
/// (DEC-135); uno nuevo se registra con la remesa.</para>
/// <para>Remesa repetida (DEC-135): si el medicamento ya tiene ese lote y esa marca, «Crear remesa» ofrece sumarle las
/// unidades en <c>LOT-MDL-CONFIRMAR-SUMA</c>.</para>
/// </remarks>
public sealed class LotesViewModel : ViewModelBase
{
    private const string Todos = "Todos";
    private const string SinCosto = "Sin costo registrado";

    /// <summary>Opción «Todos» de <c>LOT-CMB-FILTRO-PRODUCTO</c> (HAL-012): no filtra por medicamento.</summary>
    public static readonly MedicamentoDto TodosLosMedicamentos = new() { Nombre = Todos };

    private readonly LotesServicio _servicio;
    private readonly IMensajeServicio _mensajes;
    private readonly ISesion _sesion;

    private MedicamentoDto? _medicamentoFiltro = TodosLosMedicamentos;
    private string? _numeroLoteFiltro;
    private string _estadoFiltro = Todos;
    private RemesaConsulta? _remesaSeleccionada;

    private int? _idLoteFicha;
    private MedicamentoDto? _medicamentoFicha;
    private ProveedorDto? _proveedorFicha;
    private string _numeroLote = string.Empty;
    private DateTime? _fechaVencimiento;
    private string _stock = string.Empty;
    private DateTime? _fechaIngreso;
    private string _estadoFicha = "Disponible";
    private string _codigoBarras = string.Empty;
    private string _avisoCodigo = string.Empty;
    private string? _tipoFicha;
    private string _marca = string.Empty;
    private string _precioUnidad = string.Empty;
    private string _precioBlister = string.Empty;
    private string _unidadesBlister = string.Empty;
    private string _precioCaja = string.Empty;
    private string _unidadesCaja = string.Empty;
    private string _costoPagado = string.Empty;
    private string _unidadesCompradas = string.Empty;
    private string _costoUnitario = SinCosto;
    private IReadOnlyDictionary<int, IReadOnlyList<string>> _marcasPorMedicamento =
        new Dictionary<int, IReadOnlyList<string>>();
    private bool _proveedorFijoPorDevolucion;

    // La última carga de las listas falló: «Buscar» vuelve a intentarla, para no obligar a salir y entrar (OBS-066).
    private bool _faltanListas;
    private string _mensaje = string.Empty;

    // Medicamento descontinuado o proveedor dado de baja de la remesa seleccionada: la ficha los muestra aunque no se
    // ofrezcan para registrar (AUD-PAN-014). Se agregan a su combo mientras la remesa está seleccionada.
    private MedicamentoDto? _medicamentoAgregado;
    private ProveedorDto? _proveedorAgregado;
    private readonly Dictionary<int, ProveedorDto> _proveedoresDadosDeBaja = new();

    public LotesViewModel(
        LotesServicio servicio,
        IMensajeServicio mensajes,
        ISesion sesion)
    {
        _servicio = servicio
            ?? throw new ArgumentNullException(nameof(servicio));

        _mensajes = mensajes
            ?? throw new ArgumentNullException(nameof(mensajes));

        _sesion = sesion
            ?? throw new ArgumentNullException(nameof(sesion));

        Ficha = new EstadoFicha(
            rolPuedeCrear: PuedeRegistrar,
            rolPuedeModificar: PuedeRegistrar,
            rolPuedeDarDeBaja: () => EsAdministrador);
        Historial = new HistorialRemesaViewModel(servicio);
        Ficha.Cambio += (_, _) => AlCambiarFicha();

        InicializarCommand =
            new AsyncRelayCommand(InicializarAsync);

        BuscarCommand =
            new AsyncRelayCommand(BuscarAsync);

        CrearCommand =
            new AsyncRelayCommand(
                CrearAsync,
                () => Ficha.PuedeCrear);

        ActualizarCommand =
            new AsyncRelayCommand(
                IniciarEdicionAsync,
                () => Ficha.PuedeIniciarEdicion);

        ConfirmarActualizacionCommand =
            new AsyncRelayCommand(
                ConfirmarActualizacionAsync,
                () => Ficha.PuedeGuardarCambios);

        EliminarCommand =
            new AsyncRelayCommand(
                DarDeBajaAsync,
                () => Ficha.PuedeDarDeBaja);

        LimpiarCommand =
            new RelayCommand(Limpiar);

        BuscarCodigoCommand =
            new AsyncRelayCommand(
                BuscarCodigoAsync,
                () => Ficha.Editable);
    }

    // DEC-138: los dos roles registran y actualizan; la baja y el historial son del Administrador.
    private bool PuedeRegistrar() =>
        _sesion.UsuarioActual.Rol is Rol.Administrador or Rol.Tecnico;

    public bool EsAdministrador =>
        _sesion.UsuarioActual.Rol == Rol.Administrador;

    /// <summary>Por qué la baja y el historial están deshabilitados para el Técnico (DEC-075).</summary>
    public string? MotivoAccionesAdministrador =>
        EsAdministrador
            ? null
            : MensajesPermisos.SoloAdministrador;

    /// <summary>Estado común de la ficha (DEC-098). La Vista enlaza <c>Ficha.Editable</c> a los campos.</summary>
    public EstadoFicha Ficha { get; }

    /// <summary>Pestaña del historial de la remesa seleccionada (ESP-0057).</summary>
    public HistorialRemesaViewModel Historial { get; }

    /// <summary>
    /// <c>LOT-CMB-PROVEEDOR-LOTE</c> admite cambios: falso en la edición de una remesa que figura en una orden de
    /// devolución (HAL-013). Se combina con <c>Ficha.Editable</c>.
    /// </summary>
    public bool PuedeCambiarProveedor => !(EnEdicion && _proveedorFijoPorDevolucion);

    /// <summary>Motivo que muestra el proveedor deshabilitado por HAL-013; nulo si se puede cambiar.</summary>
    public string? MotivoProveedorFijo =>
        PuedeCambiarProveedor ? null : MensajesLotes.ProveedorConDevolucion;

    public ObservableCollection<RemesaConsulta> Remesas { get; } = new();

    /// <summary>Medicamentos que se pueden elegir para registrar una remesa: solo los disponibles.</summary>
    public ObservableCollection<MedicamentoDto> Medicamentos { get; } = new();

    /// <summary>Opciones de <c>LOT-CMB-FILTRO-PRODUCTO</c>: «Todos» y todos los medicamentos, también los descontinuados (HAL-012).</summary>
    public ObservableCollection<MedicamentoDto> MedicamentosFiltro { get; } = new();

    public ObservableCollection<ProveedorDto> Proveedores { get; } = new();

    public ObservableCollection<string> EstadosFiltro { get; } = new();

    /// <summary>Rótulos de <c>LOT-CMB-TIPO-MEDICAMENTO</c> (DEC-137).</summary>
    public IReadOnlyList<string> Tipos { get; } = EtiquetasDominio.Rotulos<TipoMedicamento>();

    /// <summary>Marcas ya usadas en el medicamento de la ficha; en <c>LOT-CMB-MARCA</c> también se escribe una nueva.</summary>
    public ObservableCollection<string> Marcas { get; } = new();

    public AsyncRelayCommand InicializarCommand { get; }

    public AsyncRelayCommand BuscarCommand { get; }


    public AsyncRelayCommand CrearCommand { get; }

    public AsyncRelayCommand ActualizarCommand { get; }

    public AsyncRelayCommand ConfirmarActualizacionCommand { get; }

    public AsyncRelayCommand EliminarCommand { get; }

    /// <summary>LOT-BTN-LIMPIAR-LOTE: vuelve a la ficha en blanco (DEC-097).</summary>
    public RelayCommand LimpiarCommand { get; }

    /// <summary>Enter en <c>LOT-TXT-CODIGO-BARRAS</c>: propone los datos del código (DEC-137).</summary>
    public AsyncRelayCommand BuscarCodigoCommand { get; }

    public MedicamentoDto? MedicamentoFiltro
    {
        get => _medicamentoFiltro;
        set => Establecer(ref _medicamentoFiltro, value);
    }

    public string? NumeroLoteFiltro
    {
        get => _numeroLoteFiltro;
        set => Establecer(ref _numeroLoteFiltro, value);
    }

    public string EstadoFiltro
    {
        get => _estadoFiltro;
        set => Establecer(ref _estadoFiltro, value);
    }

    public RemesaConsulta? RemesaSeleccionada
    {
        get => _remesaSeleccionada;
        set
        {
            if (!Establecer(ref _remesaSeleccionada, value))
            {
                return;
            }

            _proveedorFijoPorDevolucion = false;
            Ficha.Seleccionar(value is not null);
            CargarFicha(value);
            Historial.Mostrar(value);
        }
    }

    public int? IdLoteFicha
    {
        get => _idLoteFicha;
        private set
        {
            if (Establecer(ref _idLoteFicha, value))
            {
                CrearCommand.NotificarPuedeEjecutar();
            }
        }
    }

    public MedicamentoDto? MedicamentoFicha
    {
        get => _medicamentoFicha;
        set
        {
            if (Establecer(ref _medicamentoFicha, value))
            {
                CargarMarcas();

                // Con una remesa seleccionada la ficha muestra el proveedor de la remesa, no el habitual.
                if (RemesaSeleccionada is null)
                {
                    ProponerProveedor();
                }
            }
        }
    }

    public string CodigoBarras
    {
        get => _codigoBarras;
        set
        {
            if (Establecer(ref _codigoBarras, value))
            {
                AvisoCodigo = string.Empty;
            }
        }
    }

    /// <summary>Qué se encontró al leer el código; vacío hasta que se busca.</summary>
    public string AvisoCodigo
    {
        get => _avisoCodigo;
        private set => Establecer(ref _avisoCodigo, value);
    }

    /// <summary>Rótulo del tipo elegido, o nulo si falta elegirlo.</summary>
    public string? TipoFicha
    {
        get => _tipoFicha;
        set => Establecer(ref _tipoFicha, value);
    }

    public string Marca
    {
        get => _marca;
        set => Establecer(ref _marca, value ?? string.Empty);
    }

    /// <summary><c>LOT-NUM-PRECIO-UNIDAD</c>, obligatorio.</summary>
    public string PrecioUnidad
    {
        get => _precioUnidad;
        set => Establecer(ref _precioUnidad, value ?? string.Empty);
    }

    /// <summary><c>LOT-NUM-PRECIO-BLISTER</c>; va con sus unidades.</summary>
    public string PrecioBlister
    {
        get => _precioBlister;
        set => Establecer(ref _precioBlister, value ?? string.Empty);
    }

    /// <summary><c>LOT-NUM-UNIDADES-BLISTER</c>: cambian con el medicamento, la marca y el lote.</summary>
    public string UnidadesBlister
    {
        get => _unidadesBlister;
        set => Establecer(ref _unidadesBlister, value ?? string.Empty);
    }

    /// <summary><c>LOT-NUM-PRECIO-CAJA</c>; va con sus unidades.</summary>
    public string PrecioCaja
    {
        get => _precioCaja;
        set => Establecer(ref _precioCaja, value ?? string.Empty);
    }

    /// <summary><c>LOT-NUM-UNIDADES-CAJA</c>.</summary>
    public string UnidadesCaja
    {
        get => _unidadesCaja;
        set => Establecer(ref _unidadesCaja, value ?? string.Empty);
    }

    /// <summary><c>LOT-NUM-COSTO-PAGADO</c>: siempre empieza vacío; vacío conserva el costo de la remesa.</summary>
    public string CostoPagado
    {
        get => _costoPagado;
        set => Establecer(ref _costoPagado, value ?? string.Empty);
    }

    /// <summary><c>LOT-NUM-UNIDADES-COMPRADAS</c>: las que trajo ese pago.</summary>
    public string UnidadesCompradas
    {
        get => _unidadesCompradas;
        set => Establecer(ref _unidadesCompradas, value ?? string.Empty);
    }

    /// <summary><c>LOT-LBL-COSTO-UNITARIO</c>: el costo por unidad de la remesa seleccionada (DEC-135).</summary>
    public string CostoUnitario
    {
        get => _costoUnitario;
        private set => Establecer(ref _costoUnitario, value);
    }

    public ProveedorDto? ProveedorFicha
    {
        get => _proveedorFicha;
        set => Establecer(ref _proveedorFicha, value);
    }

    public string NumeroLote
    {
        get => _numeroLote;
        set => Establecer(ref _numeroLote, value);
    }

    public DateTime? FechaVencimiento
    {
        get => _fechaVencimiento;
        set => Establecer(ref _fechaVencimiento, value);
    }

    public string Stock
    {
        get => _stock;
        set => Establecer(ref _stock, value);
    }

    public DateTime? FechaIngreso
    {
        get => _fechaIngreso;
        set => Establecer(ref _fechaIngreso, value);
    }

    public string EstadoFicha
    {
        get => _estadoFicha;
        private set => Establecer(ref _estadoFicha, value);
    }

    public bool EnEdicion => Ficha.EnEdicion;

    public string Mensaje
    {
        get => _mensaje;
        private set => Establecer(ref _mensaje, value);
    }

    public bool EsNueva =>
        IdLoteFicha is null;

    private Task InicializarAsync()
    {
        CargarEstados();
        return CargarListasYConsultarAsync();
    }

    private Task BuscarAsync() =>
        _faltanListas ? CargarListasYConsultarAsync() : ConsultarAsync();

    private async Task CargarListasYConsultarAsync()
    {
        var listasCargadas = await CargarCatalogosAsync();
        PrepararNueva();
        await ConsultarAsync();

        if (!listasCargadas)
        {
            Mensaje =
                $"No se pudieron cargar las listas de la ficha. {Mensaje}";
        }
    }

    /// <summary>
    /// Devuelve <c>false</c> si alguna lectura falla: las listas quedan como estaban y la pantalla sigue abierta. El error
    /// no puede salir del comando, porque cerraría la aplicación (HAL-079).
    /// </summary>
    private async Task<bool> CargarCatalogosAsync()
    {
        try
        {
            var medicamentos = await Task.Run(
                () => _servicio.MedicamentosDisponibles());

            var todosLosMedicamentos = await Task.Run(
                () => _servicio.MedicamentosParaConsulta());

            var proveedores = await Task.Run(
                () => _servicio.ProveedoresActivos());

            _marcasPorMedicamento = await Task.Run(
                () => _servicio.MarcasPorMedicamento());

            _medicamentoAgregado = null;
            _proveedorAgregado = null;
            Medicamentos.Clear();

            foreach (var medicamento in medicamentos)
            {
                Medicamentos.Add(medicamento);
            }

            // El filtro elegido se conserva por su identificador: la lista se vuelve a armar con objetos nuevos.
            var idFiltroPrevio = MedicamentoFiltro?.IdProducto ?? 0;
            MedicamentosFiltro.Clear();
            MedicamentosFiltro.Add(TodosLosMedicamentos);

            foreach (var medicamento in todosLosMedicamentos)
            {
                MedicamentosFiltro.Add(medicamento);
            }

            MedicamentoFiltro =
                MedicamentosFiltro.FirstOrDefault(x => x.IdProducto == idFiltroPrevio && idFiltroPrevio > 0)
                ?? TodosLosMedicamentos;

            Proveedores.Clear();

            foreach (var proveedor in proveedores)
            {
                Proveedores.Add(proveedor);
            }

            _faltanListas = false;
            return true;
        }
        catch (Exception ex)
        {
            RegistrarError(
                "Carga de las listas",
                ex);

            _faltanListas = true;

            if (MedicamentosFiltro.Count == 0)
            {
                MedicamentosFiltro.Add(TodosLosMedicamentos);
                MedicamentoFiltro = TodosLosMedicamentos;
            }

            return false;
        }
    }

    private void CargarEstados()
    {
        EstadosFiltro.Clear();
        EstadosFiltro.Add(Todos);

        // Rótulos de EstadoLote (DEC-049); el filtro vuelve al valor con la misma clase (DEC-100).
        foreach (var rotulo in EtiquetasDominio.Rotulos<EstadoLote>())
        {
            EstadosFiltro.Add(rotulo);
        }

        EstadoFiltro = Todos;
    }

    private async Task ConsultarAsync()
    {
        try
        {
            var estado =
                ObtenerEstadoFiltro();

            var resultados = await Task.Run(
                () => _servicio.Consultar(
                    MedicamentoFiltro is { IdProducto: > 0 } filtro ? filtro.IdProducto : null,
                    NumeroLoteFiltro,
                    estado));

            await CargarProveedoresDadosDeBajaAsync(resultados);

            Remesas.Clear();

            foreach (var remesa in resultados)
            {
                Remesas.Add(remesa);
            }

            RemesaSeleccionada = null;

            Mensaje = Remesas.Count == 0
                ? "No se encontraron remesas."
                : $"Remesas encontradas: {Remesas.Count}.";
        }
        catch (Exception ex)
        {
            RegistrarError(
                "Consulta de remesas",
                ex);

            Remesas.Clear();
            RemesaSeleccionada = null;

            Mensaje =
                "No fue posible consultar las remesas.";
        }
    }

    private Task CrearAsync() =>
        EjecutarAsync(
            "Registro de remesa",
            async () =>
            {
                var stock =
                    ObtenerStockParaCrear();

                var vencimiento =
                    ObtenerFechaVencimiento();

                var ingreso =
                    ObtenerFechaIngreso();

                var precios =
                    ObtenerPrecios();

                var (pagado, compradas) =
                    ObtenerCosto();

                // Los datos se toman una vez: lo que se confirma es lo que se guarda, aunque la ficha cambie después.
                var (idProducto, idProveedor, numeroLote, tipo, marca, codigo) =
                    (MedicamentoFicha?.IdProducto, ProveedorFicha?.IdProveedor, NumeroLote, TipoElegido(), Marca, CodigoBarras);

                SumaRemesa? confirmada = null;

                while (true)
                {
                    var intento = confirmada;
                    var resultado = await Task.Run(
                        () => _servicio.Crear(
                            idProducto,
                            idProveedor,
                            numeroLote,
                            vencimiento,
                            stock,
                            ingreso,
                            tipo,
                            marca,
                            codigo,
                            precios,
                            pagado,
                            compradas,
                            intento));

                    if (resultado.PorConfirmar is not { } suma)
                    {
                        break;
                    }

                    // DEC-135: ya estaba registrada, o cambió mientras se confirmaba.
                    var proveedor = suma.IdProveedorConservado is { } id
                        ? await Task.Run(() => _servicio.ObtenerProveedor(id)?.RazonSocial ?? $"proveedor {id}")
                        : null;

                    if (!_mensajes.Confirmar(
                            "LOT",
                            MensajesLotes.TituloSuma,
                            TextoSumaRemesa.De(suma, proveedor),
                            ConfirmacionDialogViewModel.AccionSuma))
                    {
                        return;
                    }

                    confirmada = suma;
                }

                _mensajes.MostrarExito(
                    "Lotes",
                    confirmada is null ? MensajesLotes.Registrada : MensajesLotes.Sumada);

                await RefrescarAsync();
            });

    private Task IniciarEdicionAsync() =>
        EjecutarAsync(
            "Inicio de la actualización de remesa",
            async () =>
            {
                if (RemesaSeleccionada is not { } remesa)
                {
                    return;
                }

                // HAL-013: se averigua antes de habilitar la ficha si el proveedor queda fijo.
                var proveedorFijo = await Task.Run(
                    () => _servicio.ProveedorFijoPorDevolucion(remesa.IdLote));

                if (!ReferenceEquals(remesa, RemesaSeleccionada))
                {
                    return;
                }

                CargarFicha(remesa);
                _proveedorFijoPorDevolucion = proveedorFijo;
                Ficha.IniciarEdicion();
            });

    private Task ConfirmarActualizacionAsync() =>
        EjecutarAsync(
            "Actualización de remesa",
            async () =>
            {
                if (RemesaSeleccionada is not { } remesa)
                {
                    return;
                }

                var stock =
                    ObtenerStockParaActualizar();

                var vencimiento =
                    ObtenerFechaVencimiento();

                var precios =
                    ObtenerPrecios();

                var (pagado, compradas) =
                    ObtenerCosto();

                await Task.Run(
                    () => _servicio.Actualizar(
                        remesa.IdLote,
                        remesa.StockActual,
                        ProveedorFicha?.IdProveedor,
                        NumeroLote,
                        vencimiento,
                        stock,
                        TipoElegido(),
                        Marca,
                        CodigoBarras,
                        precios,
                        pagado,
                        compradas));

                Ficha.TerminarEdicion();
                _mensajes.MostrarExito(
                    "Lotes",
                    MensajesLotes.Actualizada);

                await RefrescarAsync();
            });

    private Task DarDeBajaAsync() =>
        EjecutarAsync(
            "Baja de remesa",
            async () =>
            {
                if (RemesaSeleccionada is not { } remesa)
                {
                    return;
                }

                await Task.Run(
                    () => _servicio.VerificarBaja(
                        remesa.IdLote));

                var motivo = new MotivoBajaViewModel();

                if (!_mensajes.ConfirmarBaja(
                        "LOT",
                        MensajesLotes.ConfirmarBaja(remesa.StockActual),
                        motivo))
                {
                    return;
                }

                await Task.Run(
                    () => _servicio.DarDeBaja(
                        remesa.IdLote,
                        remesa.StockActual,
                        motivo.Motivo,
                        motivo.Detalle));

                _mensajes.MostrarExito(
                    "Lotes",
                    MensajesLotes.DadaDeBaja);

                await RefrescarAsync();
            });

    private Task BuscarCodigoAsync() =>
        EjecutarAsync(
            "Búsqueda del código de barras",
            async () =>
            {
                if (string.IsNullOrWhiteSpace(CodigoBarras))
                {
                    return;
                }

                var codigo = CodigoBarras;
                var propuesta = await Task.Run(
                    () => _servicio.BuscarCodigo(codigo));

                // Mientras se consultaba pudo cambiar el código o la remesa de la ficha.
                if (codigo != CodigoBarras || !Ficha.Editable)
                {
                    return;
                }

                if (propuesta?.Codigo is not { } registrado)
                {
                    AvisoCodigo = MensajesLotes.CodigoNuevo;
                    return;
                }

                // El medicamento de una remesa registrada no cambia (ESP-0043).
                if (EnEdicion && registrado.IdProducto != MedicamentoFicha?.IdProducto)
                {
                    throw new ReglaDeNegocioException(
                        ReglaCodigoBarras.PerteneceAOtro(registrado));
                }

                if (!EnEdicion)
                {
                    MedicamentoFicha =
                        Medicamentos.FirstOrDefault(
                            x => x.IdProducto == registrado.IdProducto);

                    // Los de la última remesa de esa marca. El costo no se propone: es lo que se pagó por esta (DEC-135).
                    EscribirPrecios(propuesta.Precios);
                }

                TipoFicha = EtiquetasDominio.Rotulo(registrado.Tipo);
                Marca = registrado.Marca ?? string.Empty;
                AvisoCodigo =
                    $"{registrado.NombreMedicamento}, {ReglaTipoYMarca.Describir(registrado.Tipo, registrado.Marca)}.";
            });

    private TipoMedicamento? TipoElegido() =>
        EtiquetasDominio.TryValor<TipoMedicamento>(TipoFicha, out var tipo)
            ? tipo
            : null;

    // El combo editable pierde su texto al vaciar la lista si estaba elegido de ella: se repone.
    private void CargarMarcas()
    {
        var escrita = Marca;
        Marcas.Clear();

        if (MedicamentoFicha is { } medicamento
            && _marcasPorMedicamento.TryGetValue(medicamento.IdProducto, out var marcas))
        {
            foreach (var marca in marcas)
            {
                Marcas.Add(marca);
            }
        }

        Marca = escrita;
    }

    private void CargarFicha(
        RemesaConsulta? remesa)
    {
        // OBS-063: sin remesa seleccionada la ficha queda en blanco, también cuando la quita «Buscar».
        if (remesa is null)
        {
            PrepararNueva();
            return;
        }

        QuitarAgregados();

        IdLoteFicha =
            remesa.IdLote;

        MedicamentoFicha =
            Medicamentos.FirstOrDefault(
                x => x.IdProducto
                    == remesa.IdProducto)
            ?? AgregarMedicamentoDeLaRemesa(remesa.IdProducto);

        ProveedorFicha =
            Proveedores.FirstOrDefault(
                x => x.IdProveedor
                    == remesa.IdProveedor)
            ?? AgregarProveedorDeLaRemesa(remesa.IdProveedor);

        NumeroLote =
            remesa.NumeroLote;

        FechaVencimiento =
            remesa.FechaVencimiento
                .ToDateTime(
                    TimeOnly.MinValue);

        Stock =
            remesa.StockActual.ToString();

        FechaIngreso =
            remesa.FechaIngreso
                .ToDateTime(
                    TimeOnly.MinValue);

        EstadoFicha =
            EtiquetasDominio.Rotulo(
                remesa.Estado);

        // La remesa no guarda el código: el campo queda libre para agregar uno al actualizarla (DEC-137).
        CodigoBarras = string.Empty;
        TipoFicha = EtiquetasDominio.Rotulo(remesa.Tipo);
        Marca = remesa.Marca ?? string.Empty;

        EscribirPrecios(remesa.Precios);
        CostoPagado = string.Empty;
        UnidadesCompradas = string.Empty;
        CostoUnitario = remesa.CostoUnitario is { } costo ? $"{FormatoVisible.Costo(costo)} por unidad" : SinCosto;
    }

    private void EscribirPrecios(PreciosRemesa? precios)
    {
        PrecioUnidad = Monto(precios?.PrecioUnidad);
        PrecioBlister = Monto(precios?.PrecioBlister);
        UnidadesBlister = Entero(precios?.UnidadesBlister);
        PrecioCaja = Monto(precios?.PrecioCaja);
        UnidadesCaja = Entero(precios?.UnidadesCaja);

        static string Monto(decimal? monto) => monto is { } valor ? FormatoVisible.Monto(valor) : string.Empty;
        static string Entero(int? entero) => entero?.ToString(FormatoVisible.Cultura) ?? string.Empty;
    }

    private void PrepararNueva()
    {
        RemesaSeleccionada = null;
        QuitarAgregados();
        IdLoteFicha = null;

        MedicamentoFicha =
            Medicamentos.FirstOrDefault();

        // También si el medicamento no cambió: el proveedor elegido antes no se arrastra a la remesa nueva.
        ProponerProveedor();

        NumeroLote = string.Empty;
        FechaVencimiento = null;
        Stock = string.Empty;
        FechaIngreso = DateTime.Today;
        EstadoFicha = EtiquetasDominio.Rotulo(EstadoLote.Disponible);
        CodigoBarras = string.Empty;
        TipoFicha = null;
        Marca = string.Empty;
        EscribirPrecios(null);
        CostoPagado = string.Empty;
        UnidadesCompradas = string.Empty;
        CostoUnitario = SinCosto;
    }

    // ESP-0041: el valor inicial es el proveedor habitual del medicamento (HAL-078). Si está dado de baja no se propone
    // otro: el combo queda vacío y hay que elegirlo.
    private void ProponerProveedor() =>
        ProveedorFicha =
            Proveedores.FirstOrDefault(
                x => x.IdProveedor == MedicamentoFicha?.IdProveedor);

    /// <summary>
    /// «Limpiar» (DEC-097, HAL-006): quita la selección de la tabla, vacía la ficha y descarta la edición en curso sin
    /// guardar, así que «Crear» vuelve a estar disponible. No pide confirmación ni escribe en la base.
    /// </summary>
    private void Limpiar()
    {
        PrepararNueva();
        Ficha.Reiniciar();
    }

    private void AlCambiarFicha()
    {
        Notificar(nameof(EnEdicion));
        Notificar(nameof(PuedeCambiarProveedor));
        Notificar(nameof(MotivoProveedorFijo));
        CrearCommand.NotificarPuedeEjecutar();
        ActualizarCommand.NotificarPuedeEjecutar();
        ConfirmarActualizacionCommand.NotificarPuedeEjecutar();
        EliminarCommand.NotificarPuedeEjecutar();
        BuscarCodigoCommand.NotificarPuedeEjecutar();
    }

    /// <summary>
    /// Resuelve los proveedores dados de baja de las remesas consultadas, para que la ficha los muestre sin consultar la
    /// base al seleccionar (AUD-PAN-014).
    /// </summary>
    private async Task CargarProveedoresDadosDeBajaAsync(IReadOnlyList<RemesaConsulta> remesas)
    {
        var faltantes = remesas
            .Select(r => r.IdProveedor)
            .Distinct()
            .Where(id => Proveedores.All(p => p.IdProveedor != id) && !_proveedoresDadosDeBaja.ContainsKey(id))
            .ToArray();

        if (faltantes.Length == 0)
        {
            return;
        }

        var encontrados = await Task.Run(
            () => faltantes
                .Select(_servicio.ObtenerProveedor)
                .OfType<ProveedorDto>()
                .ToArray());

        foreach (var proveedor in encontrados)
        {
            _proveedoresDadosDeBaja[proveedor.IdProveedor] = proveedor;
        }
    }

    private MedicamentoDto? AgregarMedicamentoDeLaRemesa(int idProducto)
    {
        _medicamentoAgregado =
            MedicamentosFiltro.FirstOrDefault(
                x => x.IdProducto == idProducto && x.IdProducto > 0);

        if (_medicamentoAgregado is not null)
        {
            Medicamentos.Add(_medicamentoAgregado);
        }

        return _medicamentoAgregado;
    }

    private ProveedorDto? AgregarProveedorDeLaRemesa(int idProveedor)
    {
        _proveedorAgregado =
            _proveedoresDadosDeBaja.GetValueOrDefault(idProveedor);

        if (_proveedorAgregado is not null)
        {
            Proveedores.Add(_proveedorAgregado);
        }

        return _proveedorAgregado;
    }

    private void QuitarAgregados()
    {
        // Sin la remesa, la ficha no puede quedarse con un medicamento o un proveedor que no se ofrece para registrar.
        if (_medicamentoAgregado is not null)
        {
            if (MedicamentoFicha == _medicamentoAgregado)
            {
                MedicamentoFicha = null;
            }

            Medicamentos.Remove(_medicamentoAgregado);
            _medicamentoAgregado = null;
        }

        if (_proveedorAgregado is not null)
        {
            if (ProveedorFicha == _proveedorAgregado)
            {
                ProveedorFicha = null;
            }

            Proveedores.Remove(_proveedorAgregado);
            _proveedorAgregado = null;
        }
    }

    private async Task RefrescarAsync()
    {
        await CargarCatalogosAsync();
        await ConsultarAsync();
        PrepararNueva();
    }

    private EstadoLote? ObtenerEstadoFiltro()
    {
        return EtiquetasDominio.TryValor<EstadoLote>(EstadoFiltro, out var estado)
            ? estado
            : null;
    }

    private int ObtenerStockParaCrear()
    {
        if (!int.TryParse(
                Stock,
                out var stock)
            || stock <= 0)
        {
            throw new ReglaDeNegocioException(
                MensajesLotes.StockInicialInvalido);
        }

        return stock;
    }

    private int ObtenerStockParaActualizar()
    {
        if (!int.TryParse(
                Stock,
                out var stock)
            || stock < 0)
        {
            throw new ReglaDeNegocioException(
                MensajesLotes.StockInvalido);
        }

        return stock;
    }

    // Un campo vacío es un dato que falta, no un cero; qué datos van juntos lo decide el Modelo (DEC-135).
    private PreciosRemesa ObtenerPrecios() =>
        new(
            LeerMonto(PrecioUnidad, MensajesLotes.PrecioInvalido)
                ?? throw new ReglaDeNegocioException(MensajesLotes.PrecioUnidadObligatorio),
            LeerMonto(PrecioBlister, MensajesLotes.PrecioInvalido),
            LeerEntero(UnidadesBlister, MensajesLotes.UnidadesBlisterInvalidas),
            LeerMonto(PrecioCaja, MensajesLotes.PrecioInvalido),
            LeerEntero(UnidadesCaja, MensajesLotes.UnidadesCajaInvalidas));

    private (decimal? Pagado, int? UnidadesCompradas) ObtenerCosto() =>
        (LeerMonto(CostoPagado, MensajesLotes.CostoInvalido),
            LeerEntero(UnidadesCompradas, MensajesLotes.UnidadesCompradasInvalidas));

    private static decimal? LeerMonto(string texto, string mensaje) =>
        string.IsNullOrWhiteSpace(texto) ? null
        : FormatoVisible.TryLeerMonto(texto, out var monto) ? monto
        : throw new ReglaDeNegocioException(mensaje);

    private static int? LeerEntero(string texto, string mensaje) =>
        string.IsNullOrWhiteSpace(texto) ? null
        : int.TryParse(texto, out var entero) ? entero
        : throw new ReglaDeNegocioException(mensaje);

    private DateOnly ObtenerFechaVencimiento()
    {
        if (!FechaVencimiento.HasValue)
        {
            throw new ReglaDeNegocioException(
                MensajesLotes.FechaVencimientoInvalida);
        }

        return DateOnly.FromDateTime(
            FechaVencimiento.Value);
    }

    private DateOnly ObtenerFechaIngreso()
    {
        if (!FechaIngreso.HasValue)
        {
            throw new ReglaDeNegocioException(
                MensajesLotes.FechaIngresoInvalida);
        }

        return DateOnly.FromDateTime(
            FechaIngreso.Value);
    }

    private async Task EjecutarAsync(
        string operacion,
        Func<Task> accion)
    {
        try
        {
            await accion();
        }
        catch (ReglaDeNegocioException ex)
        {
            _mensajes.MostrarAdvertencia(
                "Lotes",
                ex.Message);

            // La tabla se vuelve a leer: al seleccionar la remesa otra vez se ve su stock actual (DEC-138).
            if (ex.Message == MensajesLotes.RemesaCambiada)
            {
                await ConsultarAsync();
            }
        }
        catch (AccesoDenegadoException ex)
        {
            RegistrarError(
                operacion,
                ex);

            _mensajes.MostrarError(
                "Lotes",
                MensajesPermisos.OperacionNoPermitida);
        }
        catch (Exception ex)
        {
            RegistrarError(
                operacion,
                ex);

            _mensajes.MostrarError(
                "Lotes",
                "No fue posible completar la operación.");
        }
    }

    private static void RegistrarError(
        string operacion,
        Exception excepcion)
    {
        Trace.TraceError(
            "[Lotes] {0}: {1}",
            operacion,
            excepcion);
    }
}
