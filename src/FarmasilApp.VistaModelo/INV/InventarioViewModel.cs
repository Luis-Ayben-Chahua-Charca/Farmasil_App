using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.INV;

/// <summary>
/// VistaModelo de Inventario:
/// ESP-0005 creación, ESP-0006 consulta,
/// ESP-0007 actualización y ESP-0008 baja.
/// La pestaña de acciones terapéuticas la lleva <see cref="AccionesTerapeuticasViewModel"/> (DEC-136).
/// </summary>
/// <remarks>
/// Ficha (DEC-098): con un producto seleccionado es de solo lectura hasta «Actualizar producto», «Crear producto» solo
/// se habilita sin selección (HAL-004) y en edición solo queda «Guardar cambios» (HAL-020). Para la Técnica la ficha es
/// siempre de solo lectura, porque solo consulta (HAL-031). Los estados los decide <see cref="EstadoFicha"/>.
/// </remarks>
public sealed class InventarioViewModel : ViewModelBase
{
    /// <summary>Opción «Todos» del filtro de acción: no filtra.</summary>
    private static readonly AccionTerapeuticaDto TodasLasAcciones = new() { Nombre = "Todos" };

    private readonly InventarioServicio _servicio;
    private readonly AccionesTerapeuticasServicio _servicioAcciones;
    private readonly IMensajeServicio _mensajes;
    private readonly ISesion _sesion;

    private string? _busqueda;
    private ProveedorFiltro? _proveedorSeleccionado = ProveedorFiltro.Todos;
    private AccionTerapeuticaDto? _accionTerapeuticaSeleccionada = TodasLasAcciones;
    private ProductoInventario? _productoSeleccionado;

    private int? _idProductoFicha;
    private string _nombreProducto = string.Empty;
    private ProveedorDto? _proveedorFicha;
    private string _stockMinimoTexto = string.Empty;
    private string _mensaje = string.Empty;

    // Todas las acciones, para armar las casillas de la ficha; el Técnico no las consulta. Y las que el producto de la
    // ficha tiene guardadas, que se ofrecen aunque estén inactivas.
    private IReadOnlyList<AccionTerapeuticaDto> _accionesRegistradas = [];
    private IReadOnlyList<AccionTerapeuticaDto> _accionesDelProducto = [];

    // La tabla se está recargando sin tocar la ficha: se ignora que la tabla pierda su selección.
    private bool _recargandoProductos;

    // La última carga de las listas falló: «Buscar» vuelve a intentarla, para no obligar a salir y entrar (OBS-066).
    private bool _faltanListas;

    private CodigoBarrasDto? _codigoSeleccionado;
    private string _codigoTexto = string.Empty;
    private string? _tipoCodigo;
    private string _marcaCodigo = string.Empty;

    public InventarioViewModel(
        InventarioServicio servicio,
        AccionesTerapeuticasServicio servicioAcciones,
        IMensajeServicio mensajes,
        ISesion sesion)
    {
        _servicio = servicio
            ?? throw new ArgumentNullException(nameof(servicio));

        _servicioAcciones = servicioAcciones
            ?? throw new ArgumentNullException(nameof(servicioAcciones));

        _mensajes = mensajes
            ?? throw new ArgumentNullException(nameof(mensajes));

        _sesion = sesion
            ?? throw new ArgumentNullException(nameof(sesion));

        Ficha = new EstadoFicha(
            rolPuedeCrear: () => EsAdministrador,
            rolPuedeModificar: () => EsAdministrador);
        Ficha.Cambio += (_, _) => AlCambiarFicha();

        Acciones = new AccionesTerapeuticasViewModel(
            servicioAcciones,
            mensajes,
            sesion,
            ActualizarPorCambioDeAccionesAsync);

        InicializarCommand =
            new AsyncRelayCommand(InicializarAsync);

        BuscarCommand =
            new AsyncRelayCommand(BuscarAsync);

        CrearCommand =
            new AsyncRelayCommand(
                CrearAsync,
                () => Ficha.PuedeCrear);

        ActualizarCommand =
            new RelayCommand(
                IniciarEdicion,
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

        ActualizarCodigoCommand =
            new AsyncRelayCommand(
                ActualizarCodigoAsync,
                () => PuedeCambiarCodigo);

        QuitarCodigoCommand =
            new AsyncRelayCommand(
                QuitarCodigoAsync,
                () => PuedeCambiarCodigo);
    }

    /// <summary>Pestaña «Acciones terapéuticas», <c>INV-PNL-ACCIONES-TERAPEUTICAS</c> (DEC-136).</summary>
    public AccionesTerapeuticasViewModel Acciones { get; }

    /// <summary>Además de las escrituras, habilita la pestaña «Acciones terapéuticas».</summary>
    public bool EsAdministrador =>
        _sesion.UsuarioActual.Rol == Rol.Administrador;

    /// <summary>
    /// RNF-0006, condición 4: explica por qué las operaciones
    /// de escritura están deshabilitadas para la Técnica.
    /// </summary>
    public string? MotivoAccionesAdministrador =>
        EsAdministrador
            ? null
            : MensajesPermisos.SoloAdministrador;

    /// <summary>Estado común de la ficha (DEC-098). La Vista enlaza <c>Ficha.Editable</c> al panel de campos.</summary>
    public EstadoFicha Ficha { get; }

    public ObservableCollection<ProductoInventario> Productos { get; } = new();

    public ObservableCollection<ProveedorFiltro> Proveedores { get; } = new();

    /// <summary>Opciones del filtro: «Todos» y las acciones que tiene algún producto, también las inactivas.</summary>
    public ObservableCollection<AccionTerapeuticaDto> AccionesTerapeuticas { get; } = new();

    /// <summary>
    /// Casillas de la ficha, <c>INV-PNL-ACCIONES-PRODUCTO</c>: las acciones activas y las inactivas que el producto ya
    /// tiene (DEC-136). Las marcadas van primero, y ese orden no cambia al marcar.
    /// </summary>
    public ObservableCollection<AccionDeFicha> AccionesFicha { get; } = new();

    /// <summary>
    /// Proveedores que se pueden elegir en la ficha: los activos. Si el producto seleccionado es de un proveedor dado de
    /// baja, se agrega mientras está seleccionado para que la ficha lo muestre (AUD-PAN-012).
    /// </summary>
    public ObservableCollection<ProveedorDto> ProveedoresActivos { get; } = new();

    private ProveedorDto? _proveedorAgregado;

    public AsyncRelayCommand InicializarCommand { get; }

    public AsyncRelayCommand BuscarCommand { get; }

    public AsyncRelayCommand CrearCommand { get; }

    public RelayCommand ActualizarCommand { get; }

    public AsyncRelayCommand ConfirmarActualizacionCommand { get; }

    public AsyncRelayCommand EliminarCommand { get; }

    /// <summary>INV-BTN-LIMPIAR-PRODUCTO: vuelve a la ficha en blanco (DEC-097).</summary>
    public RelayCommand LimpiarCommand { get; }

    /// <summary>INV-BTN-ACTUALIZAR-CODIGO: corrige el código, el tipo o la marca del código elegido (DEC-137).</summary>
    public AsyncRelayCommand ActualizarCodigoCommand { get; }

    /// <summary>INV-BTN-ELIMINAR-CODIGO: quita el código elegido (DEC-137).</summary>
    public AsyncRelayCommand QuitarCodigoCommand { get; }

    /// <summary>Códigos de barras del producto seleccionado, <c>INV-TBL-CODIGOS-BARRAS</c> (DEC-137).</summary>
    public ObservableCollection<CodigoBarrasDto> CodigosBarras { get; } = new();

    /// <summary>Rótulos de <c>INV-CMB-TIPO-CODIGO</c>.</summary>
    public IReadOnlyList<string> Tipos { get; } = EtiquetasDominio.Rotulos<TipoMedicamento>();

    /// <summary>La última carga de los códigos, para saber cuándo terminó.</summary>
    public Task CargaDeCodigos { get; private set; } = Task.CompletedTask;

    /// <summary>
    /// Los códigos se corrigen aparte de la ficha, así que no se cambian mientras se edita el producto. Solo el
    /// Administrador.
    /// </summary>
    public bool PuedeCambiarCodigo => EsAdministrador && CodigoSeleccionado is not null && !EnEdicion;

    public CodigoBarrasDto? CodigoSeleccionado
    {
        get => _codigoSeleccionado;
        set
        {
            if (!Establecer(ref _codigoSeleccionado, value))
            {
                return;
            }

            CodigoTexto = value?.Codigo ?? string.Empty;
            TipoCodigo = value is null ? null : EtiquetasDominio.Rotulo(value.Tipo);
            MarcaCodigo = value?.Marca ?? string.Empty;
            NotificarCodigos();
        }
    }

    public string CodigoTexto
    {
        get => _codigoTexto;
        set => Establecer(ref _codigoTexto, value);
    }

    /// <summary>Rótulo del tipo del código, o nulo si no hay ninguno elegido.</summary>
    public string? TipoCodigo
    {
        get => _tipoCodigo;
        set => Establecer(ref _tipoCodigo, value);
    }

    public string MarcaCodigo
    {
        get => _marcaCodigo;
        set => Establecer(ref _marcaCodigo, value);
    }

    public string? Busqueda
    {
        get => _busqueda;
        set => Establecer(ref _busqueda, value);
    }

    public ProveedorFiltro? ProveedorSeleccionado
    {
        get => _proveedorSeleccionado;
        set => Establecer(ref _proveedorSeleccionado, value);
    }

    public AccionTerapeuticaDto? AccionTerapeuticaSeleccionada
    {
        get => _accionTerapeuticaSeleccionada;
        set => Establecer(ref _accionTerapeuticaSeleccionada, value);
    }

    public ProductoInventario? ProductoSeleccionado
    {
        get => _productoSeleccionado;
        set
        {
            if (_recargandoProductos || !Establecer(ref _productoSeleccionado, value))
            {
                return;
            }

            Ficha.Seleccionar(value is not null);
            CargarFicha(value);
            CargaDeCodigos = CargarCodigosAsync(value);
        }
    }

    public int? IdProductoFicha
    {
        get => _idProductoFicha;
        private set
        {
            if (Establecer(ref _idProductoFicha, value))
            {
                Notificar(nameof(CodigoProductoFicha));
            }
        }
    }

    /// <summary>
    /// Código visible del producto de la ficha («PROD-00003», DEC-048, HAL-019), o <c>null</c> si la ficha está en
    /// blanco. Se muestra en INV-LBL-ID-PRODUCTO en lugar del identificador interno.
    /// </summary>
    public string? CodigoProductoFicha => IdProductoFicha is int idProducto ? CodigoVisible.Producto(idProducto) : null;

    public string NombreProducto
    {
        get => _nombreProducto;
        set => Establecer(ref _nombreProducto, value);
    }

    public ProveedorDto? ProveedorFicha
    {
        get => _proveedorFicha;
        set => Establecer(ref _proveedorFicha, value);
    }

    public string StockMinimoTexto
    {
        get => _stockMinimoTexto;
        set => Establecer(ref _stockMinimoTexto, value);
    }

    public bool EnEdicion => Ficha.EnEdicion;

    public string Mensaje
    {
        get => _mensaje;
        private set => Establecer(ref _mensaje, value);
    }

    private async Task InicializarAsync()
    {
        var filtrosCargados = await CargarFiltrosYProveedoresAsync();

        await ConsultarAsync();
        await Acciones.ConsultarAsync();

        if (!filtrosCargados)
        {
            Mensaje =
                $"No se pudieron cargar los filtros del inventario. {Mensaje}";
        }
    }

    private Task BuscarAsync() =>
        _faltanListas ? InicializarAsync() : ConsultarAsync();

    private async Task<bool> CargarFiltrosYProveedoresAsync()
    {
        try
        {
            var proveedoresFiltro = await Task.Run(
                () => _servicio.ObtenerProveedores());

            await CargarAccionesAsync();

            var proveedoresActivos = await Task.Run(
                () => _servicio.ObtenerProveedoresActivos());

            // Se guardan antes de vaciar las listas: el combo pierde su selección al vaciarse (OBS-003).
            var proveedorElegido = ProveedorSeleccionado?.IdProveedor;

            Proveedores.Clear();
            Proveedores.Add(ProveedorFiltro.Todos);

            foreach (var proveedor in proveedoresFiltro)
            {
                Proveedores.Add(proveedor);
            }

            _proveedorAgregado = null;
            ProveedoresActivos.Clear();

            foreach (var proveedor in proveedoresActivos)
            {
                ProveedoresActivos.Add(proveedor);
            }

            // El filtro elegido se repone si sigue en la lista; si no, vuelve a «Todos».
            ProveedorSeleccionado =
                Proveedores.FirstOrDefault(p => p.IdProveedor == proveedorElegido)
                ?? ProveedorFiltro.Todos;

            _faltanListas = false;
            return true;
        }
        catch (Exception ex)
        {
            RegistrarError("Carga de filtros", ex);

            _faltanListas = true;

            Proveedores.Clear();
            Proveedores.Add(ProveedorFiltro.Todos);

            _accionesRegistradas = [];
            MostrarAcciones([]);

            ProveedoresActivos.Clear();

            return false;
        }
    }

    private async Task CargarAccionesAsync()
    {
        var enUso = await Task.Run(
            () => _servicio.ObtenerAccionesTerapeuticas());

        _accionesRegistradas = EsAdministrador
            ? await Task.Run(() => _servicioAcciones.Consultar())
            : [];

        MostrarAcciones(enUso);
    }

    // El filtro elegido se repone por su identificador, porque la acción pudo cambiar de nombre; si ya no está, vuelve a
    // «Todos». Las casillas marcadas en la ficha se conservan.
    private void MostrarAcciones(IReadOnlyList<AccionTerapeuticaDto> enUso)
    {
        var elegida = AccionTerapeuticaSeleccionada?.IdAccion;

        AccionesTerapeuticas.Clear();
        AccionesTerapeuticas.Add(TodasLasAcciones);

        foreach (var accion in enUso)
        {
            AccionesTerapeuticas.Add(accion);
        }

        AccionTerapeuticaSeleccionada =
            AccionesTerapeuticas.FirstOrDefault(accion => accion.IdAccion == elegida)
            ?? TodasLasAcciones;

        MostrarAccionesFicha(IdsMarcados());
    }

    private int[] IdsMarcados() =>
        AccionesFicha.Where(accion => accion.Marcada).Select(accion => accion.IdAccion).ToArray();

    private void MostrarAccionesFicha(IReadOnlyCollection<int> marcadas)
    {
        var delProducto = _accionesDelProducto.Select(accion => accion.IdAccion).ToHashSet();

        // Una marcada que se desactivó desde la otra pestaña sigue a la vista, para que se note que hay que quitarla.
        var ofrecidas = _accionesRegistradas
            .Where(accion => accion.Estado == EstadoRegistro.Activo
                || delProducto.Contains(accion.IdAccion)
                || marcadas.Contains(accion.IdAccion))
            .UnionBy(_accionesDelProducto, accion => accion.IdAccion)
            .Select(accion => new AccionDeFicha(accion, marcadas.Contains(accion.IdAccion)))
            .OrderByDescending(accion => accion.Marcada)
            .ThenBy(accion => accion.Nombre, StringComparer.Create(FormatoVisible.Cultura, ignoreCase: true))
            .ToArray();

        AccionesFicha.Clear();

        foreach (var accion in ofrecidas)
        {
            AccionesFicha.Add(accion);
        }
    }

    /// <summary>
    /// Crear, renombrar o desactivar una acción actualiza el filtro, la tabla y las casillas de «Productos» sin descartar
    /// lo escrito en la ficha ni la edición en curso (DEC-136).
    /// </summary>
    private async Task ActualizarPorCambioDeAccionesAsync()
    {
        try
        {
            await CargarAccionesAsync();
            var resultados = await LeerProductosAsync();

            _recargandoProductos = true;

            try
            {
                MostrarProductos(resultados);
            }
            finally
            {
                _recargandoProductos = false;
            }

            if (ProductoSeleccionado is not { } anterior)
            {
                return;
            }

            var actual = Productos.FirstOrDefault(producto => producto.IdProducto == anterior.IdProducto);

            if (EnEdicion)
            {
                // Misma ficha, con el producto releído: solo cambia la fila que la tabla marca.
                _productoSeleccionado = actual ?? anterior;
                Notificar(nameof(ProductoSeleccionado));
            }
            else
            {
                ProductoSeleccionado = actual;
            }
        }
        catch (Exception ex)
        {
            RegistrarError("Actualización por cambio de acciones", ex);
            Mensaje = "No se pudo actualizar la lista de productos. Pulse «Buscar» para consultarla de nuevo.";
        }
    }

    private async Task ConsultarAsync()
    {
        try
        {
            MostrarProductos(await LeerProductosAsync());

            ProductoSeleccionado = null;
        }
        catch (Exception ex)
        {
            RegistrarError("Consulta de productos", ex);

            Productos.Clear();
            ProductoSeleccionado = null;

            Mensaje =
                "No se pudo consultar el inventario. Inténtelo nuevamente.";
        }
    }

    private Task<IReadOnlyList<ProductoInventario>> LeerProductosAsync()
    {
        var busqueda = Busqueda;
        var proveedor = ProveedorSeleccionado?.IdProveedor;
        var accion = AccionTerapeuticaSeleccionada is { IdAccion: > 0 } elegida ? elegida.IdAccion : (int?)null;

        return Task.Run(() => _servicio.Consultar(busqueda, proveedor, accion));
    }

    private void MostrarProductos(IReadOnlyList<ProductoInventario> resultados)
    {
        Productos.Clear();

        foreach (var producto in resultados)
        {
            Productos.Add(producto);
        }

        Mensaje = Productos.Count == 0
            ? "No se encontraron productos."
            : $"Productos encontrados: {Productos.Count}.";
    }

    private Task CrearAsync() =>
        EjecutarAsync(
            "Creación",
            "No se pudo registrar el producto.",
            async () =>
            {
                var stockMinimo = ObtenerStockMinimo();

                var nombre = NombreProducto;
                var acciones = IdsMarcados();
                var proveedor = ProveedorFicha?.IdProveedor;

                var idProducto = await Task.Run(
                    () => _servicio.Crear(
                        nombre,
                        acciones,
                        proveedor,
                        stockMinimo));

                _mensajes.MostrarExito(
                    "Inventario",
                    "Producto registrado correctamente");

                await RefrescarAsync();

                // ESP-0005: el identificador generado debe mostrarse
                // después de registrar y refrescar el catálogo.
                IdProductoFicha = idProducto;
            });

    private void IniciarEdicion()
    {
        if (ProductoSeleccionado is null)
        {
            return;
        }

        CargarFicha(ProductoSeleccionado);
        Ficha.IniciarEdicion();
    }

    private Task ConfirmarActualizacionAsync() =>
        EjecutarAsync(
            "Actualización",
            "No se pudo actualizar el producto.",
            async () =>
            {
                if (ProductoSeleccionado is not { } producto)
                {
                    return;
                }

                var stockMinimo = ObtenerStockMinimo();

                var nombre = NombreProducto;
                var acciones = IdsMarcados();
                var proveedor = ProveedorFicha?.IdProveedor;

                await Task.Run(
                    () => _servicio.Actualizar(
                        producto.IdProducto,
                        nombre,
                        acciones,
                        proveedor,
                        stockMinimo));

                Ficha.TerminarEdicion();
                _mensajes.MostrarExito(
                    "Inventario",
                    "Producto actualizado correctamente");

                await RefrescarAsync();
            });

    private Task DarDeBajaAsync() =>
        EjecutarAsync(
            "Baja",
            "No se pudo dar de baja el producto.",
            async () =>
            {
                if (ProductoSeleccionado is not { } producto)
                {
                    return;
                }

                if (!_mensajes.Confirmar(
                        "INV",
                        null,
                        "\u00BFEst\u00E1 seguro de dar de baja este producto?"))
                {
                    return;
                }

                await Task.Run(
                    () => _servicio.DarDeBaja(
                        producto.IdProducto));

                _mensajes.MostrarExito(
                    "Inventario",
                    "Producto dado de baja correctamente");

                await RefrescarAsync();
            });

    private async Task RefrescarAsync()
    {
        await CargarFiltrosYProveedoresAsync();
        await ConsultarAsync();
        LimpiarFicha();
    }

    private void CargarFicha(
        ProductoInventario? producto)
    {
        if (producto is null)
        {
            LimpiarFicha();
            return;
        }

        IdProductoFicha = producto.IdProducto;
        NombreProducto = producto.Nombre;
        MostrarAccionesDelProducto(producto.AccionesTerapeuticas);

        StockMinimoTexto =
            producto.StockMinimo.ToString(
                CultureInfo.CurrentCulture);

        QuitarProveedorAgregado();

        ProveedorFicha =
            ProveedoresActivos.FirstOrDefault(
                p => p.IdProveedor == producto.IdProveedor)
            ?? AgregarProveedorDadoDeBaja(producto.IdProveedor);
    }

    private void MostrarAccionesDelProducto(IReadOnlyList<AccionTerapeuticaDto> acciones)
    {
        _accionesDelProducto = acciones;
        MostrarAccionesFicha(acciones.Select(accion => accion.IdAccion).ToArray());
    }

    /// <summary>
    /// El filtro de proveedor ya trae a todos los proveedores con productos, también los dados de baja; de ahí sale el
    /// nombre que muestra la ficha (AUD-PAN-012).
    /// </summary>
    private ProveedorDto? AgregarProveedorDadoDeBaja(int idProveedor)
    {
        var delFiltro = Proveedores.FirstOrDefault(p => p.IdProveedor == idProveedor);

        if (delFiltro is null)
        {
            return null;
        }

        _proveedorAgregado = new ProveedorDto
        {
            IdProveedor = idProveedor,
            RazonSocial = delFiltro.Nombre,
            Estado = EstadoRegistro.Inactivo,
        };
        ProveedoresActivos.Add(_proveedorAgregado);
        return _proveedorAgregado;
    }

    private void QuitarProveedorAgregado()
    {
        if (_proveedorAgregado is null)
        {
            return;
        }

        if (ProveedorFicha == _proveedorAgregado)
        {
            ProveedorFicha = null;
        }

        ProveedoresActivos.Remove(_proveedorAgregado);
        _proveedorAgregado = null;
    }

    private void LimpiarFicha()
    {
        QuitarProveedorAgregado();
        IdProductoFicha = null;
        NombreProducto = string.Empty;
        MostrarAccionesDelProducto([]);
        StockMinimoTexto = string.Empty;
        ProveedorFicha = null;
    }

    /// <summary>
    /// «Limpiar» (DEC-097, OBS-004): quita la selección de la tabla, vacía la ficha y descarta la edición en curso sin
    /// guardar, así que «Crear» vuelve a estar disponible. No pide confirmación ni escribe en la base.
    /// </summary>
    private void Limpiar()
    {
        ProductoSeleccionado = null;
        LimpiarFicha();
        Ficha.Reiniciar();
    }

    private void AlCambiarFicha()
    {
        Notificar(nameof(EnEdicion));
        CrearCommand.NotificarPuedeEjecutar();
        ActualizarCommand.NotificarPuedeEjecutar();
        ConfirmarActualizacionCommand.NotificarPuedeEjecutar();
        EliminarCommand.NotificarPuedeEjecutar();
        NotificarCodigos();
    }

    private void NotificarCodigos()
    {
        Notificar(nameof(PuedeCambiarCodigo));
        ActualizarCodigoCommand.NotificarPuedeEjecutar();
        QuitarCodigoCommand.NotificarPuedeEjecutar();
    }

    private async Task CargarCodigosAsync(ProductoInventario? producto)
    {
        CodigosBarras.Clear();
        CodigoSeleccionado = null;

        if (producto is null)
        {
            return;
        }

        try
        {
            var codigos = await Task.Run(
                () => _servicio.CodigosDe(producto.IdProducto));

            // Mientras se consultaba pudo elegirse otro producto, o este mismo de nuevo.
            if (!ReferenceEquals(producto, ProductoSeleccionado))
            {
                return;
            }

            CodigosBarras.Clear();

            foreach (var codigo in codigos)
            {
                CodigosBarras.Add(codigo);
            }
        }
        catch (Exception ex)
        {
            RegistrarError("Consulta de los códigos de barras", ex);
            Mensaje = "No se pudieron consultar los códigos de barras del producto.";
        }
    }

    private Task ActualizarCodigoAsync() =>
        EjecutarAsync(
            "Actualización del código de barras",
            "No se pudo actualizar el código de barras.",
            async () =>
            {
                if (CodigoSeleccionado is not { } codigo)
                {
                    return;
                }

                var nuevo = CodigoTexto;
                var marca = MarcaCodigo;
                TipoMedicamento? tipo =
                    EtiquetasDominio.TryValor<TipoMedicamento>(TipoCodigo, out var elegido) ? elegido : null;

                await Task.Run(
                    () => _servicio.ActualizarCodigo(codigo.Codigo, nuevo, tipo, marca));

                _mensajes.MostrarExito(
                    "Inventario",
                    "Código de barras actualizado correctamente");

                await RecargarCodigosAsync();
            });

    private Task QuitarCodigoAsync() =>
        EjecutarAsync(
            "Retiro del código de barras",
            "No se pudo quitar el código de barras.",
            async () =>
            {
                if (CodigoSeleccionado is not { } codigo)
                {
                    return;
                }

                if (!_mensajes.Confirmar(
                        "INV",
                        null,
                        $"¿Está seguro de quitar el código de barras {codigo.Codigo}? Las remesas no cambian."))
                {
                    return;
                }

                await Task.Run(
                    () => _servicio.QuitarCodigo(codigo.Codigo));

                _mensajes.MostrarExito(
                    "Inventario",
                    "Código de barras quitado correctamente");

                await RecargarCodigosAsync();
            });

    private Task RecargarCodigosAsync() =>
        CargaDeCodigos = CargarCodigosAsync(ProductoSeleccionado);

    private int ObtenerStockMinimo()
    {
        if (!int.TryParse(
                StockMinimoTexto,
                NumberStyles.Integer,
                CultureInfo.CurrentCulture,
                out var stockMinimo))
        {
            throw new ReglaDeNegocioException(
                "El stock mínimo debe ser un número entero válido.");
        }

        return stockMinimo;
    }

    private async Task EjecutarAsync(
        string operacion,
        string mensajeError,
        Func<Task> accion)
    {
        try
        {
            await accion();
        }
        catch (ReglaDeNegocioException ex)
        {
            _mensajes.MostrarAdvertencia(
                "Inventario",
                ex.Message);
        }
        catch (AccesoDenegadoException ex)
        {
            RegistrarError(operacion, ex);

            _mensajes.MostrarError(
                "Inventario",
                MensajesPermisos.OperacionNoPermitida);
        }
        catch (Exception ex)
        {
            RegistrarError(operacion, ex);

            _mensajes.MostrarError(
                "Inventario",
                mensajeError);
        }
    }

    private static void RegistrarError(
        string operacion,
        Exception excepcion)
    {
        Trace.TraceError(
            "[Inventario] {0}: {1}",
            operacion,
            excepcion);
    }
}
