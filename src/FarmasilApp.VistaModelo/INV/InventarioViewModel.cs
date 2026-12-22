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
/// </summary>
/// <remarks>
/// Ficha (DEC-098): con un producto seleccionado es de solo lectura hasta «Actualizar producto», «Crear producto» solo
/// se habilita sin selección (HAL-004) y en edición solo queda «Guardar cambios» (HAL-020). Para la Técnica la ficha es
/// siempre de solo lectura, porque solo consulta (HAL-031). Los estados los decide <see cref="EstadoFicha"/>.
/// </remarks>
public sealed class InventarioViewModel : ViewModelBase
{
    private const string Todos = "Todos";

    private readonly InventarioServicio _servicio;
    private readonly IMensajeServicio _mensajes;
    private readonly ISesion _sesion;

    private string? _busqueda;
    private ProveedorFiltro? _proveedorSeleccionado = ProveedorFiltro.Todos;
    private string _accionTerapeuticaSeleccionada = Todos;
    private ProductoInventario? _productoSeleccionado;

    private int? _idProductoFicha;
    private string _nombreProducto = string.Empty;
    private string _accionTerapeuticaFicha = string.Empty;
    private string _precioVentaTexto = string.Empty;
    private ProveedorDto? _proveedorFicha;
    private string _stockMinimoTexto = string.Empty;
    private string _mensaje = string.Empty;

    public InventarioViewModel(
        InventarioServicio servicio,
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
            rolPuedeCrear: () => EsAdministrador,
            rolPuedeModificar: () => EsAdministrador);
        Ficha.Cambio += (_, _) => AlCambiarFicha();

        InicializarCommand =
            new AsyncRelayCommand(InicializarAsync);

        BuscarCommand =
            new AsyncRelayCommand(ConsultarAsync);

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
    }

    private bool EsAdministrador =>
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

    public ObservableCollection<string> AccionesTerapeuticas { get; } = new();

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

    public string AccionTerapeuticaSeleccionada
    {
        get => _accionTerapeuticaSeleccionada;
        set => Establecer(ref _accionTerapeuticaSeleccionada, value);
    }

    public ProductoInventario? ProductoSeleccionado
    {
        get => _productoSeleccionado;
        set
        {
            if (!Establecer(ref _productoSeleccionado, value))
            {
                return;
            }

            Ficha.Seleccionar(value is not null);
            CargarFicha(value);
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

    public string AccionTerapeuticaFicha
    {
        get => _accionTerapeuticaFicha;
        set => Establecer(ref _accionTerapeuticaFicha, value);
    }

    public string PrecioVentaTexto
    {
        get => _precioVentaTexto;
        set => Establecer(ref _precioVentaTexto, value);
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

        if (!filtrosCargados)
        {
            Mensaje =
                $"No se pudieron cargar los filtros del inventario. {Mensaje}";
        }
    }

    private async Task<bool> CargarFiltrosYProveedoresAsync()
    {
        try
        {
            var proveedoresFiltro = await Task.Run(
                () => _servicio.ObtenerProveedores());

            var acciones = await Task.Run(
                () => _servicio.ObtenerAccionesTerapeuticas());

            var proveedoresActivos = await Task.Run(
                () => _servicio.ObtenerProveedoresActivos());

            // Se guardan antes de vaciar las listas: el combo pierde su selección al vaciarse (OBS-003).
            var proveedorElegido = ProveedorSeleccionado?.IdProveedor;
            var accionElegida = AccionTerapeuticaSeleccionada;

            Proveedores.Clear();
            Proveedores.Add(ProveedorFiltro.Todos);

            foreach (var proveedor in proveedoresFiltro)
            {
                Proveedores.Add(proveedor);
            }

            AccionesTerapeuticas.Clear();
            AccionesTerapeuticas.Add(Todos);

            foreach (var accion in acciones)
            {
                AccionesTerapeuticas.Add(accion);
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
            AccionTerapeuticaSeleccionada =
                AccionesTerapeuticas.Contains(accionElegida) ? accionElegida : Todos;

            return true;
        }
        catch (Exception ex)
        {
            RegistrarError("Carga de filtros", ex);

            Proveedores.Clear();
            Proveedores.Add(ProveedorFiltro.Todos);

            AccionesTerapeuticas.Clear();
            AccionesTerapeuticas.Add(Todos);

            ProveedoresActivos.Clear();

            return false;
        }
    }

    private async Task ConsultarAsync()
    {
        try
        {
            var proveedor =
                ProveedorSeleccionado?.IdProveedor;

            var accion =
                string.IsNullOrWhiteSpace(AccionTerapeuticaSeleccionada)
                || AccionTerapeuticaSeleccionada == Todos
                    ? null
                    : AccionTerapeuticaSeleccionada;

            var resultados = await Task.Run(
                () => _servicio.Consultar(
                    Busqueda,
                    proveedor,
                    accion));

            Productos.Clear();

            foreach (var producto in resultados)
            {
                Productos.Add(producto);
            }

            ProductoSeleccionado = null;

            Mensaje = Productos.Count == 0
                ? "No se encontraron productos."
                : $"Productos encontrados: {Productos.Count}.";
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

    private Task CrearAsync() =>
        EjecutarAsync(
            "Creación",
            "No se pudo registrar el producto.",
            async () =>
            {
                var precio = ObtenerPrecio();
                var stockMinimo = ObtenerStockMinimo();

                var nombre = NombreProducto;
                var accion = AccionTerapeuticaFicha;
                var proveedor = ProveedorFicha?.IdProveedor;

                var idProducto = await Task.Run(
                    () => _servicio.Crear(
                        nombre,
                        accion,
                        precio,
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

                var precio = ObtenerPrecio();
                var stockMinimo = ObtenerStockMinimo();

                var nombre = NombreProducto;
                var accion = AccionTerapeuticaFicha;
                var proveedor = ProveedorFicha?.IdProveedor;

                await Task.Run(
                    () => _servicio.Actualizar(
                        producto.IdProducto,
                        nombre,
                        accion,
                        precio,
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
        AccionTerapeuticaFicha = producto.AccionTerapeutica;
        PrecioVentaTexto = FormatoVisible.Monto(producto.PrecioVenta);

        StockMinimoTexto =
            producto.StockMinimo.ToString(
                CultureInfo.CurrentCulture);

        QuitarProveedorAgregado();

        ProveedorFicha =
            ProveedoresActivos.FirstOrDefault(
                p => p.IdProveedor == producto.IdProveedor)
            ?? AgregarProveedorDadoDeBaja(producto.IdProveedor);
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
        AccionTerapeuticaFicha = string.Empty;
        PrecioVentaTexto = string.Empty;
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
    }

    private decimal ObtenerPrecio()
    {
        // DEC-101: acepta punto o coma decimal, sin separador de miles, con cualquier cultura del equipo.
        if (!FormatoVisible.TryLeerMonto(PrecioVentaTexto, out var precio))
        {
            throw new ReglaDeNegocioException(
                "El precio de venta debe ser un número válido.");
        }

        return precio;
    }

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
