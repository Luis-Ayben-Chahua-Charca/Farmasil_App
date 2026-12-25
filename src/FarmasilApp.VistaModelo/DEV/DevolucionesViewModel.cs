using System.Collections.ObjectModel;
using System.Diagnostics;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DEV;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.DEV;

/// <summary>
/// Elemento de filtro para <c>DEV-CMB-FILTRO-PROVEEDOR</c>.
/// </summary>
public sealed record ProveedorFiltroDevolucion(int? IdProveedor, string RazonSocial);

/// <summary>
/// VistaModelo del módulo Devoluciones a proveedores:
/// ESP-0025 registro, ESP-0026 consulta, ESP-0027 actualización y ESP-0028 eliminación.
/// </summary>
/// <remarks>
/// Ficha (DEC-098): con una orden seleccionada es de solo lectura, líneas incluidas, hasta «Actualizar»; «Crear orden»
/// solo se habilita sin selección (HAL-045) y en edición solo queda «Guardar cambios» (HAL-046). Propio de DEV: la
/// edición empieza cuando termina de cargarse la orden vigente, y en ella el proveedor y la fecha quedan fijos
/// (DEC-038).
/// </remarks>
public sealed class DevolucionesViewModel : ViewModelBase
{
    private const string Todos = "Todos";

    private readonly DevolucionesServicio _servicio;
    private readonly IMensajeServicio _mensajes;
    private readonly ISesion _sesion;

    private bool _cargandoFicha;

    // La última carga de las listas falló: «Buscar» vuelve a intentarla, para no obligar a salir y entrar (OBS-066).
    private bool _faltanListas;
    private int _versionSeleccion;
    private int _versionCargaRemesas;
    private int? _idDevolucionEnEdicion;
    private ProveedorFiltroDevolucion? _proveedorFiltro;
    private string? _busqueda;
    private OrdenDevolucion? _ordenSeleccionada;
    private DetalleDevolucion? _lineaSeleccionada;

    private int? _idDevolucionFicha;
    private ProveedorDto? _proveedorFicha;
    private DateTime? _fechaCreacion;
    private string _motivoFicha = OrdenDevolucion.MotivoPorVencimiento;
    private DatosRemesaDto? _remesaFicha;
    private string _cantidadDevolver = "1";
    private string _estadoFicha = OrdenDevolucion.EstadoPendiente;
    private string _comentario = string.Empty;
    private string _mensaje = string.Empty;

    public DevolucionesViewModel(
        DevolucionesServicio servicio,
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
            NotificarComandosAccion();
        };

        InicializarCommand = new AsyncRelayCommand(InicializarAsync);
        BuscarCommand = new AsyncRelayCommand(BuscarAsync);
        SeleccionarOrdenCommand = new RelayCommand<OrdenDevolucion>(SeleccionarOrden, orden => orden is not null);
        AgregarLineaCommand = new AsyncRelayCommand(AgregarLineaAsync, () => Ficha.Editable);
        QuitarLineaCommand = new RelayCommand(QuitarLinea, () => Ficha.Editable && LineaSeleccionada is not null);
        CrearCommand = new AsyncRelayCommand(CrearAsync, () => Ficha.PuedeCrear);
        ActualizarCommand = new AsyncRelayCommand(IniciarEdicionAsync, () => Ficha.PuedeIniciarEdicion);
        ConfirmarActualizacionCommand = new AsyncRelayCommand(
            ConfirmarActualizacionAsync,
            PuedeConfirmarActualizacion);
        EliminarCommand = new AsyncRelayCommand(EliminarAsync, () => Ficha.PuedeDarDeBaja);
        LimpiarCommand = new AsyncRelayCommand(LimpiarAsync);
    }

    /// <summary>Estado común de la ficha (DEC-098). La Vista enlaza <c>Ficha.Editable</c> a los campos.</summary>
    public EstadoFicha Ficha { get; }

    private bool EsAdministrador => _sesion.UsuarioActual.Rol == Rol.Administrador;

    public string? MotivoAccionesAdministrador =>
        EsAdministrador ? null : MensajesPermisos.SoloAdministrador;

    public ObservableCollection<OrdenDevolucion> Ordenes { get; } = new();

    public ObservableCollection<ProveedorFiltroDevolucion> ProveedoresFiltro { get; } = new();

    public ObservableCollection<ProveedorDto> Proveedores { get; } = new();

    public ObservableCollection<DatosRemesaDto> RemesasDisponibles { get; } = new();

    public ObservableCollection<DetalleDevolucion> LineasDetalle { get; } = new();

    public IReadOnlyList<string> Motivos { get; } =
    [
        OrdenDevolucion.MotivoPorVencimiento,
        OrdenDevolucion.MotivoPorDepuracionDeError,
    ];

    public IReadOnlyList<string> EstadosOrden { get; } =
    [
        OrdenDevolucion.EstadoPendiente,
        OrdenDevolucion.EstadoCompletada,
    ];

    public AsyncRelayCommand InicializarCommand { get; }

    public AsyncRelayCommand BuscarCommand { get; }

    public RelayCommand<OrdenDevolucion> SeleccionarOrdenCommand { get; }

    public AsyncRelayCommand AgregarLineaCommand { get; }

    public RelayCommand QuitarLineaCommand { get; }

    public AsyncRelayCommand CrearCommand { get; }

    public AsyncRelayCommand ActualizarCommand { get; }

    public AsyncRelayCommand ConfirmarActualizacionCommand { get; }

    public AsyncRelayCommand EliminarCommand { get; }

    /// <summary>DEV-BTN-LIMPIAR-DEVOLUCION: vuelve a la ficha en blanco (DEC-097).</summary>
    public AsyncRelayCommand LimpiarCommand { get; }

    public ProveedorFiltroDevolucion? ProveedorFiltro
    {
        get => _proveedorFiltro;
        set => Establecer(ref _proveedorFiltro, value);
    }

    public string? Busqueda
    {
        get => _busqueda;
        set => Establecer(ref _busqueda, value);
    }

    public OrdenDevolucion? OrdenSeleccionada
    {
        get => _ordenSeleccionada;
        set
        {
            if (!Establecer(ref _ordenSeleccionada, value))
            {
                return;
            }

            _versionSeleccion++;
            _versionCargaRemesas++;
            _idDevolucionEnEdicion = null;
            Ficha.Seleccionar(value is not null);
            if (value is not null)
            {
                _ = CargarFichaAsync(value);
            }

            NotificarComandosAccion();
        }
    }

    public DetalleDevolucion? LineaSeleccionada
    {
        get => _lineaSeleccionada;
        set
        {
            if (Establecer(ref _lineaSeleccionada, value))
            {
                QuitarLineaCommand.NotificarPuedeEjecutar();
            }
        }
    }

    public int? IdDevolucionFicha
    {
        get => _idDevolucionFicha;
        private set
        {
            if (Establecer(ref _idDevolucionFicha, value))
            {
                EstablecerCambioCodigoVisible();
            }
        }
    }

    public string CodigoVisibleFicha =>
        IdDevolucionFicha is int id && FechaCreacion is DateTime fecha
            ? OrdenDevolucion.FormatearCodigo(id, DateOnly.FromDateTime(fecha))
            : "Nueva";

    public ProveedorDto? ProveedorFicha
    {
        get => _proveedorFicha;
        set
        {
            if (!Establecer(ref _proveedorFicha, value))
            {
                return;
            }

            if (!_cargandoFicha)
            {
                LineasDetalle.Clear();
                LineaSeleccionada = null;
                _ = CargarRemesasDeProveedorAsync(value?.IdProveedor);
            }
        }
    }

    public DateTime? FechaCreacion
    {
        get => _fechaCreacion;
        set
        {
            if (Establecer(ref _fechaCreacion, value))
            {
                EstablecerCambioCodigoVisible();
            }
        }
    }

    public string MotivoFicha
    {
        get => _motivoFicha;
        set => Establecer(ref _motivoFicha, value);
    }

    public DatosRemesaDto? RemesaFicha
    {
        get => _remesaFicha;
        set => Establecer(ref _remesaFicha, value);
    }

    public string CantidadDevolver
    {
        get => _cantidadDevolver;
        set => Establecer(ref _cantidadDevolver, value);
    }

    public string EstadoFicha
    {
        get => _estadoFicha;
        set => Establecer(ref _estadoFicha, value);
    }

    public string Comentario
    {
        get => _comentario;
        set => Establecer(ref _comentario, value);
    }

    public bool EnEdicion => Ficha.EnEdicion;

    public string Mensaje
    {
        get => _mensaje;
        private set => Establecer(ref _mensaje, value);
    }

    private async Task InicializarAsync()
    {
        if (!EsAdministrador)
        {
            Mensaje = MensajesPermisos.SoloAdministrador;
            return;
        }

        await CargarCatalogosAsync();
        await PrepararNuevaAsync();
        await ConsultarAsync();
    }

    private Task BuscarAsync() =>
        _faltanListas ? InicializarAsync() : ConsultarAsync();

    private async Task CargarCatalogosAsync()
    {
        try
        {
            var proveedores = await Task.Run(() => _servicio.ProveedoresActivos());
            var proveedoresFiltro = await Task.Run(() => _servicio.ProveedoresParaFiltro());

            var idFiltroPrevio = ProveedorFiltro?.IdProveedor;

            Proveedores.Clear();
            ProveedoresFiltro.Clear();
            ProveedoresFiltro.Add(new ProveedorFiltroDevolucion(null, Todos));

            foreach (var proveedor in proveedores)
            {
                Proveedores.Add(proveedor);
            }

            // El filtro también ofrece a los proveedores dados de baja que tienen órdenes (AUD-PAN-037).
            foreach (var proveedor in proveedoresFiltro)
            {
                ProveedoresFiltro.Add(new ProveedorFiltroDevolucion(proveedor.IdProveedor, proveedor.RazonSocial));
            }

            ProveedorFiltro = ProveedoresFiltro.FirstOrDefault(p => p.IdProveedor == idFiltroPrevio)
                ?? ProveedoresFiltro.FirstOrDefault();
            _faltanListas = false;
        }
        catch (Exception ex)
        {
            RegistrarError("Carga de proveedores", ex);
            _faltanListas = true;
            Mensaje = MensajesDevolucion.ErrorConsulta;
        }
    }

    private async Task ConsultarAsync()
    {
        try
        {
            var idProveedor = ProveedorFiltro?.IdProveedor;
            var busqueda = Busqueda;

            var resultados = await Task.Run(() => _servicio.Consultar(idProveedor, busqueda));

            Ordenes.Clear();
            foreach (var orden in resultados)
            {
                Ordenes.Add(orden);
            }

            OrdenSeleccionada = null;

            Mensaje = Ordenes.Count == 0
                ? "No se encontraron órdenes de devolución."
                : $"Órdenes encontradas: {Ordenes.Count}.";
        }
        catch (Exception ex)
        {
            RegistrarError("Consulta de órdenes", ex);
            Ordenes.Clear();
            OrdenSeleccionada = null;
            Mensaje = MensajesDevolucion.ErrorConsulta;
        }
    }

    private Task AgregarLineaAsync() =>
        EjecutarAsync(
            "Agregar línea",
            async () =>
            {
                var idProveedor = ProveedorFicha?.IdProveedor;
                var idLote = RemesaFicha?.IdLote;
                if (!int.TryParse(CantidadDevolver, out var cantidad))
                {
                    throw new ReglaDeNegocioException(MensajesDevolucion.CantidadInvalida);
                }

                var versionSeleccion = _versionSeleccion;
                var versionRemesas = _versionCargaRemesas;
                var detalleActual = LineasDetalle.ToArray();
                var linea = await Task.Run(() => _servicio.PrepararLinea(idProveedor, idLote, cantidad, detalleActual));
                if (versionSeleccion != _versionSeleccion || versionRemesas != _versionCargaRemesas)
                {
                    return;
                }

                var indiceExistente = -1;
                for (var i = 0; i < LineasDetalle.Count; i++)
                {
                    if (LineasDetalle[i].IdLote == linea.IdLote)
                    {
                        indiceExistente = i;
                        break;
                    }
                }

                if (indiceExistente >= 0)
                {
                    LineasDetalle[indiceExistente] = linea;
                }
                else
                {
                    LineasDetalle.Add(linea);
                }

                CantidadDevolver = "1";
                QuitarLineaCommand.NotificarPuedeEjecutar();
            });

    private void QuitarLinea()
    {
        if (LineaSeleccionada is null)
        {
            return;
        }

        LineasDetalle.Remove(LineaSeleccionada);
        LineaSeleccionada = null;
        QuitarLineaCommand.NotificarPuedeEjecutar();
    }

    private Task CrearAsync() =>
        EjecutarAsync(
            "Registro de orden",
            async () =>
            {
                var idProveedor = ProveedorFicha?.IdProveedor;
                var fecha = FechaCreacion.HasValue
                    ? DateOnly.FromDateTime(FechaCreacion.Value)
                    : _servicio.FechaActual();
                var motivo = MotivoFicha;
                var comentario = Comentario;
                var lineas = ObtenerLineasEscritura();

                await Task.Run(() => _servicio.Crear(idProveedor, fecha, motivo, comentario, lineas));

                _mensajes.MostrarExito(MensajesDevolucion.Titulo, MensajesDevolucion.OrdenRegistrada);
                await RefrescarAsync();
            });

    private Task IniciarEdicionAsync() =>
        EjecutarAsync(
            "Iniciar edición",
            async () =>
            {
                if (OrdenSeleccionada is not { } seleccionada)
                {
                    return;
                }

                var versionSeleccion = _versionSeleccion;
                _idDevolucionEnEdicion = null;
                Ficha.TerminarEdicion();
                var orden = await Task.Run(() => _servicio.VerificarEdicion(seleccionada.IdDevolucion));
                if (versionSeleccion != _versionSeleccion)
                {
                    return;
                }

                await CargarFichaAsync(orden);
                if (versionSeleccion != _versionSeleccion)
                {
                    return;
                }

                // DEC-098: la edición empieza cuando la orden vigente terminó de cargarse.
                _idDevolucionEnEdicion = orden.IdDevolucion;
                Ficha.IniciarEdicion();
            });

    private Task ConfirmarActualizacionAsync() =>
        EjecutarAsync(
            "Actualización de orden",
            async () =>
            {
                if (!PuedeConfirmarActualizacion() || _idDevolucionEnEdicion is not int idDevolucion)
                {
                    return;
                }

                var motivo = MotivoFicha;
                var comentario = Comentario;
                var estadoNuevo = EstadoFicha;
                var lineas = ObtenerLineasEscritura();

                await Task.Run(() => _servicio.Actualizar(
                    idDevolucion,
                    motivo,
                    comentario,
                    estadoNuevo,
                    lineas));

                Ficha.TerminarEdicion();
                _mensajes.MostrarExito(MensajesDevolucion.Titulo, MensajesDevolucion.OrdenActualizada);
                await RefrescarAsync();
            });

    private Task EliminarAsync() =>
        EjecutarAsync(
            "Eliminación de orden",
            async () =>
            {
                if (OrdenSeleccionada is not { } seleccionada)
                {
                    return;
                }

                await Task.Run(() => _servicio.VerificarEliminacion(seleccionada.IdDevolucion));

                if (!_mensajes.Confirmar("DEV", null, MensajesDevolucion.ConfirmarEliminacion))
                {
                    return;
                }

                await Task.Run(() => _servicio.Eliminar(seleccionada.IdDevolucion));

                _mensajes.MostrarExito(MensajesDevolucion.Titulo, MensajesDevolucion.OrdenEliminada);
                await RefrescarAsync();
            });

    private void SeleccionarOrden(OrdenDevolucion? orden)
    {
        if (orden is not null)
        {
            OrdenSeleccionada = orden;
        }
    }

    private async Task CargarFichaAsync(OrdenDevolucion orden)
    {
        _cargandoFicha = true;
        try
        {
            IdDevolucionFicha = orden.IdDevolucion;
            FechaCreacion = orden.FechaCreacion.ToDateTime(TimeOnly.MinValue);

            var proveedor = Proveedores.FirstOrDefault(p => p.IdProveedor == orden.IdProveedor);
            if (proveedor is null)
            {
                proveedor = new ProveedorDto
                {
                    IdProveedor = orden.IdProveedor,
                    RazonSocial = orden.NombreProveedor,
                    Estado = EstadoRegistro.Inactivo,
                };
                Proveedores.Add(proveedor);
            }

            ProveedorFicha = proveedor;
            MotivoFicha = orden.MotivoDevolucion;
            EstadoFicha = orden.EstadoOrden;
            Comentario = orden.Comentario ?? string.Empty;

            LineasDetalle.Clear();
            foreach (var linea in orden.Detalle)
            {
                LineasDetalle.Add(linea);
            }

            LineaSeleccionada = null;
            CantidadDevolver = "1";
        }
        finally
        {
            _cargandoFicha = false;
        }

        await CargarRemesasDeProveedorAsync(orden.IdProveedor);
    }

    private async Task PrepararNuevaAsync()
    {
        _cargandoFicha = true;
        try
        {
            OrdenSeleccionada = null;
            IdDevolucionFicha = null;
            FechaCreacion = _servicio.FechaActual().ToDateTime(TimeOnly.MinValue);
            ProveedorFicha = Proveedores.FirstOrDefault();
            MotivoFicha = OrdenDevolucion.MotivoPorVencimiento;
            EstadoFicha = OrdenDevolucion.EstadoPendiente;
            Comentario = string.Empty;
            LineasDetalle.Clear();
            LineaSeleccionada = null;
            CantidadDevolver = "1";
        }
        finally
        {
            _cargandoFicha = false;
        }

        await CargarRemesasDeProveedorAsync(ProveedorFicha?.IdProveedor);
        NotificarComandosAccion();
    }

    private async Task CargarRemesasDeProveedorAsync(int? idProveedor)
    {
        var version = ++_versionCargaRemesas;
        RemesasDisponibles.Clear();
        RemesaFicha = null;
        if (idProveedor is null || idProveedor <= 0)
        {
            return;
        }

        try
        {
            var remesas = await Task.Run(() => _servicio.RemesasDevolvibles(idProveedor.Value));
            if (version != _versionCargaRemesas)
            {
                return;
            }

            RemesasDisponibles.Clear();
            foreach (var remesa in remesas)
            {
                RemesasDisponibles.Add(remesa);
            }

            RemesaFicha = RemesasDisponibles.FirstOrDefault();
        }
        catch (Exception ex)
        {
            RegistrarError("Carga de remesas devolvibles", ex);
            if (version != _versionCargaRemesas)
            {
                return;
            }

            RemesasDisponibles.Clear();
            RemesaFicha = null;
        }
    }

    private async Task RefrescarAsync()
    {
        await CargarCatalogosAsync();
        await ConsultarAsync();
        await PrepararNuevaAsync();
    }

    private IReadOnlyList<LineaDevolucionEscritura> ObtenerLineasEscritura() =>
        LineasDetalle
            .Select(l => new LineaDevolucionEscritura
            {
                IdLote = l.IdLote,
                CantidadDevolver = l.CantidadDevolver,
            })
            .ToArray();

    private void EstablecerCambioCodigoVisible() =>
        Notificar(nameof(CodigoVisibleFicha));

    private bool PuedeConfirmarActualizacion() =>
        Ficha.PuedeGuardarCambios
        && _idDevolucionEnEdicion is int idDevolucion
        && OrdenSeleccionada?.IdDevolucion == idDevolucion
        && IdDevolucionFicha == idDevolucion;

    /// <summary>
    /// «Limpiar» (DEC-097, HAL-052): quita la selección de la tabla, vacía la ficha y descarta la edición en curso sin
    /// guardar, así que «Crear» vuelve a estar disponible. No pide confirmación ni escribe en la base.
    /// </summary>
    /// <remarks>Cambiar la selección invalida una carga de la edición que siga en curso.</remarks>
    private Task LimpiarAsync() =>
        EjecutarAsync(
            "Limpiar la ficha",
            async () =>
            {
                await PrepararNuevaAsync();
                Ficha.Reiniciar();
            });

    private void NotificarComandosAccion()
    {
        CrearCommand.NotificarPuedeEjecutar();
        ActualizarCommand.NotificarPuedeEjecutar();
        ConfirmarActualizacionCommand.NotificarPuedeEjecutar();
        EliminarCommand.NotificarPuedeEjecutar();
        AgregarLineaCommand.NotificarPuedeEjecutar();
        QuitarLineaCommand.NotificarPuedeEjecutar();
    }

    private async Task EjecutarAsync(string operacion, Func<Task> accion)
    {
        try
        {
            await accion();
        }
        catch (ReglaDeNegocioException ex)
        {
            _mensajes.MostrarAdvertencia(MensajesDevolucion.Titulo, ex.Message);
        }
        catch (AccesoDenegadoException ex)
        {
            RegistrarError(operacion, ex);
            _mensajes.MostrarError(
                MensajesDevolucion.Titulo,
                MensajesPermisos.OperacionNoPermitida);
        }
        catch (Exception ex)
        {
            RegistrarError(operacion, ex);
            _mensajes.MostrarError(MensajesDevolucion.Titulo, MensajesDevolucion.ErrorOperacion);
        }
    }

    private static void RegistrarError(string operacion, Exception excepcion) =>
        Trace.TraceError("[Devoluciones] {0}: {1}", operacion, excepcion);
}
