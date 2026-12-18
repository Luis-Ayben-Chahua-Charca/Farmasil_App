using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DOC;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.DOC;

/// <summary>VistaModelo de consulta, registro, actualización, anulación y previsualización PDF de DOC.</summary>
public sealed class ComprobantesViewModel : ViewModelBase
{
    private readonly ComprobanteServicio _servicio;
    private readonly IPdfServicio _pdfServicio;
    private readonly List<VentaPendienteItem> _todasLasVentas = new();

    private string _tipoComprobanteSeleccionado = "Todos";
    private string _numeroComprobante = string.Empty;
    private DateTime? _fechaEmision;
    private string _fechaEmisionTexto = string.Empty;
    private string _buscarCodigoVenta = string.Empty;
    private DateTime? _fechaFiltroVenta;
    private VentaPendienteItem? _ventaSeleccionada;
    private string _tipoComprobanteRegistro = "Boleta";
    private string _numeroComprobanteRegistro = string.Empty;
    private string _fechaEmisionRegistroTexto = FormatoVisible.Fecha(DateTime.Today);
    private VentaPendienteItem? _ventaPrevisualizada;
    private ComprobanteTributario? _comprobanteSeleccionado;
    private ComprobanteTributario? _comprobanteEnEdicion;
    private bool _previsualizacionVisible;
    private bool _editandoComprobante;
    private bool _anulacionVisible;
    private bool _consultando;
    private bool _registrando;
    private string _mensaje = MensajesComprobantes.IndicacionInicial;
    private string _avisoVentasPendientes = MensajesComprobantes.CargandoVentasPendientes;

    public ComprobantesViewModel(
        ComprobanteServicio servicio,
        IPdfServicio pdfServicio,
        ISesion sesion)
    {
        _servicio = servicio ?? throw new ArgumentNullException(nameof(servicio));
        _pdfServicio = pdfServicio ?? throw new ArgumentNullException(nameof(pdfServicio));
        ArgumentNullException.ThrowIfNull(sesion);
        try
        {
            PuedeAdministrar = sesion.UsuarioActual.Rol == Rol.Administrador;
        }
        catch (AccesoDenegadoException)
        {
            // La pantalla también se construye antes del inicio de sesión durante la composición de dependencias.
            PuedeAdministrar = false;
        }

        TiposComprobante = new ObservableCollection<string> { "Todos", "Boleta", "Factura" };
        TiposComprobanteRegistro = new ObservableCollection<string> { "Boleta", "Factura" };
        Comprobantes = new ObservableCollection<ComprobanteTributario>();
        VentasPendientes = new ObservableCollection<VentaPendienteItem>();

        InicializarCommand = new AsyncRelayCommand(CargarVentasPendientesAsync);
        ConsultarCommand = new AsyncRelayCommand(ConsultarAsync, () => !Ocupado);
        CargarVentasPendientesCommand = new AsyncRelayCommand(CargarVentasPendientesAsync, () => !Ocupado);
        CrearComprobanteCommand = new RelayCommand(
            CrearComprobante,
            () => !Ocupado && !EditandoComprobante && VentaSeleccionada is not null);
        CancelarEmisionCommand = new RelayCommand(
            CancelarEmision,
            () => PrevisualizacionVisible && !Ocupado);
        ConfirmarEmisionCommand = new AsyncRelayCommand(
            ConfirmarEmisionAsync,
            () => PrevisualizacionVisible && VentaPrevisualizada is not null && !Ocupado);
        DescargarPdfCommand = new RelayCommand(
            DescargarPdf,
            () => PrevisualizacionVisible && VentaPrevisualizada is not null && !Ocupado);
        LimpiarFiltrosVentasCommand = new RelayCommand(LimpiarFiltrosVentas);
        SeleccionarVentaCommand = new RelayCommand<VentaPendienteItem>(
            SeleccionarVenta,
            venta => venta is not null && PuedeSeleccionarVenta);

        ActualizarComprobanteCommand = new AsyncRelayCommand(
            IniciarActualizacionAsync,
            () => PuedeAdministrar && EsEmitido(ComprobanteSeleccionado) && !Ocupado && !EditandoComprobante);
        ConfirmarActualizacionCommand = new AsyncRelayCommand(
            ConfirmarActualizacionAsync,
            () => PuedeAdministrar && EditandoComprobante && ComprobanteEnEdicion is not null && !Ocupado);
        AnularComprobanteCommand = new AsyncRelayCommand(
            SolicitarAnulacionAsync,
            () => PuedeAdministrar && EsEmitido(ComprobanteSeleccionado) && !Ocupado && !EditandoComprobante);
        ConfirmarAnulacionCommand = new AsyncRelayCommand(
            ConfirmarAnulacionAsync,
            () => PuedeAdministrar && AnulacionVisible && ComprobanteSeleccionado is not null && !Ocupado);
        CancelarAnulacionCommand = new RelayCommand(
            CancelarAnulacion,
            () => AnulacionVisible && !Ocupado);
    }

    public ObservableCollection<string> TiposComprobante { get; }
    public ObservableCollection<string> TiposComprobanteRegistro { get; }
    public ObservableCollection<ComprobanteTributario> Comprobantes { get; }
    public ObservableCollection<VentaPendienteItem> VentasPendientes { get; }

    /// <summary>Carga las ventas pendientes al abrir la pantalla (la Vista lo ejecuta al cargarse).</summary>
    public AsyncRelayCommand InicializarCommand { get; }
    public AsyncRelayCommand ConsultarCommand { get; }
    public AsyncRelayCommand CargarVentasPendientesCommand { get; }
    public RelayCommand CrearComprobanteCommand { get; }
    public RelayCommand CancelarEmisionCommand { get; }
    public AsyncRelayCommand ConfirmarEmisionCommand { get; }
    public RelayCommand DescargarPdfCommand { get; }
    public RelayCommand LimpiarFiltrosVentasCommand { get; }

    /// <summary>
    /// DOC-BTN-SELECCIONAR-VENTA de cada tarjeta DOC-CRD-VENTA: lleva la venta a la ficha (ESP-0009, HAL-059).
    /// </summary>
    public RelayCommand<VentaPendienteItem> SeleccionarVentaCommand { get; }
    public AsyncRelayCommand ActualizarComprobanteCommand { get; }
    public AsyncRelayCommand ConfirmarActualizacionCommand { get; }
    public AsyncRelayCommand AnularComprobanteCommand { get; }
    public AsyncRelayCommand ConfirmarAnulacionCommand { get; }
    public RelayCommand CancelarAnulacionCommand { get; }

    public bool PuedeAdministrar { get; }
    public string? MotivoAccionesAdministrador =>
        PuedeAdministrar ? null : MensajesComprobantes.SoloAdministrador;
    public bool PuedeSeleccionarVenta => !EditandoComprobante;
    public string VentaIdEnEdicion
    {
        get
        {
            if (ComprobanteEnEdicion is null)
            {
                return string.Empty;
            }

            return string.IsNullOrWhiteSpace(ComprobanteEnEdicion.CodigoVenta)
                ? $"Venta #{ComprobanteEnEdicion.IdVenta}"
                : ComprobanteEnEdicion.CodigoVenta;
        }
    }

    // Filtros de consulta.
    public string TipoComprobanteSeleccionado
    {
        get => _tipoComprobanteSeleccionado;
        set => Establecer(ref _tipoComprobanteSeleccionado, value);
    }

    public string NumeroComprobante
    {
        get => _numeroComprobante;
        set => Establecer(ref _numeroComprobante, value);
    }

    public DateTime? FechaEmision
    {
        get => _fechaEmision;
        set
        {
            if (Establecer(ref _fechaEmision, value))
            {
                FechaEmisionTexto = value is null ? string.Empty : FormatoVisible.Fecha(value.Value);
            }
        }
    }

    public string FechaEmisionTexto
    {
        get => _fechaEmisionTexto;
        set
        {
            if (Establecer(ref _fechaEmisionTexto, value)
                && _fechaEmision is not null
                && value != FormatoVisible.Fecha(_fechaEmision.Value))
            {
                _fechaEmision = null;
                Notificar(nameof(FechaEmision));
            }
        }
    }

    // Filtros de ventas pendientes.
    public string BuscarCodigoVenta
    {
        get => _buscarCodigoVenta;
        set
        {
            if (Establecer(ref _buscarCodigoVenta, value))
            {
                AplicarFiltrosVentas();
            }
        }
    }

    public DateTime? FechaFiltroVenta
    {
        get => _fechaFiltroVenta;
        set
        {
            if (Establecer(ref _fechaFiltroVenta, value))
            {
                AplicarFiltrosVentas();
            }
        }
    }

    public VentaPendienteItem? VentaSeleccionada
    {
        get => _ventaSeleccionada;
        set
        {
            if (Establecer(ref _ventaSeleccionada, value))
            {
                Notificar(nameof(CodigoVentaSeleccionada));
                Notificar(nameof(MontoTotalSeleccionado));
                Notificar(nameof(FechaVentaSeleccionada));
                Notificar(nameof(DetalleVentaSeleccionada));
                CrearComprobanteCommand.NotificarPuedeEjecutar();
            }
        }
    }

    public string CodigoVentaSeleccionada => VentaSeleccionada?.CodigoVenta ?? string.Empty;
    public decimal? MontoTotalSeleccionado => VentaSeleccionada?.MontoTotal;
    public DateTime? FechaVentaSeleccionada => VentaSeleccionada?.FechaHora;
    public IReadOnlyList<DetalleVentaDto> DetalleVentaSeleccionada =>
        VentaSeleccionada?.Venta.Detalle ?? Array.Empty<DetalleVentaDto>();

    // Campos compartidos por emisión y edición.
    public string TipoComprobanteRegistro
    {
        get => _tipoComprobanteRegistro;
        set => Establecer(ref _tipoComprobanteRegistro, value);
    }

    public string NumeroComprobanteRegistro
    {
        get => _numeroComprobanteRegistro;
        set => Establecer(ref _numeroComprobanteRegistro, value);
    }

    public string FechaEmisionRegistroTexto
    {
        get => _fechaEmisionRegistroTexto;
        set => Establecer(ref _fechaEmisionRegistroTexto, value);
    }

    // Previsualización y PDF.
    public VentaPendienteItem? VentaPrevisualizada
    {
        get => _ventaPrevisualizada;
        private set
        {
            if (Establecer(ref _ventaPrevisualizada, value))
            {
                Notificar(nameof(CodigoVentaPrevisualizada));
                Notificar(nameof(MontoTotalPrevisualizado));
                Notificar(nameof(FechaVentaPrevisualizada));
                Notificar(nameof(DetalleVentaPrevisualizada));
                ConfirmarEmisionCommand.NotificarPuedeEjecutar();
                DescargarPdfCommand.NotificarPuedeEjecutar();
            }
        }
    }

    public string CodigoVentaPrevisualizada => VentaPrevisualizada?.CodigoVenta ?? string.Empty;
    public decimal? MontoTotalPrevisualizado => VentaPrevisualizada?.MontoTotal;
    public DateTime? FechaVentaPrevisualizada => VentaPrevisualizada?.FechaHora;
    public IReadOnlyList<DetalleComprobantePdf> DetalleVentaPrevisualizada =>
        VentaPrevisualizada?.Venta.Detalle.Select(linea => new DetalleComprobantePdf
        {
            NombreProducto = linea.NombreProducto,
            NumeroLote = linea.NumeroLote,
            Cantidad = linea.Cantidad,
            PrecioUnitario = linea.PrecioUnitario
        }).ToArray() ?? Array.Empty<DetalleComprobantePdf>();

    public bool PrevisualizacionVisible
    {
        get => _previsualizacionVisible;
        private set
        {
            if (Establecer(ref _previsualizacionVisible, value))
            {
                CancelarEmisionCommand.NotificarPuedeEjecutar();
                ConfirmarEmisionCommand.NotificarPuedeEjecutar();
                DescargarPdfCommand.NotificarPuedeEjecutar();
            }
        }
    }

    // Edición de comprobante existente.
    public ComprobanteTributario? ComprobanteSeleccionado
    {
        get => _comprobanteSeleccionado;
        set
        {
            if (Establecer(ref _comprobanteSeleccionado, value))
            {
                ActualizarComprobanteCommand.NotificarPuedeEjecutar();
                AnularComprobanteCommand.NotificarPuedeEjecutar();
            }
        }
    }

    public ComprobanteTributario? ComprobanteEnEdicion
    {
        get => _comprobanteEnEdicion;
        private set
        {
            if (Establecer(ref _comprobanteEnEdicion, value))
            {
                Notificar(nameof(VentaIdEnEdicion));
            }
        }
    }

    public bool EditandoComprobante
    {
        get => _editandoComprobante;
        private set
        {
            if (Establecer(ref _editandoComprobante, value))
            {
                Notificar(nameof(PuedeSeleccionarVenta));
                SeleccionarVentaCommand.NotificarPuedeEjecutar();
                Notificar(nameof(TituloBloqueRegistro));
                ActualizarComprobanteCommand.NotificarPuedeEjecutar();
                ConfirmarActualizacionCommand.NotificarPuedeEjecutar();
                CrearComprobanteCommand.NotificarPuedeEjecutar();
            }
        }
    }

    /// <summary>
    /// Título del bloque de registro: durante la actualización indica que se está actualizando el comprobante
    /// seleccionado, no registrando uno nuevo (HAL-047).
    /// </summary>
    public string TituloBloqueRegistro => EditandoComprobante ? "Actualizar comprobante" : "Registrar comprobante";

    public bool AnulacionVisible
    {
        get => _anulacionVisible;
        private set
        {
            if (Establecer(ref _anulacionVisible, value))
            {
                ConfirmarAnulacionCommand.NotificarPuedeEjecutar();
                CancelarAnulacionCommand.NotificarPuedeEjecutar();
            }
        }
    }

    // Estado general y mensajes.
    public string Mensaje
    {
        get => _mensaje;
        private set => Establecer(ref _mensaje, value);
    }

    /// <summary>Texto de DOC-CMB-CODIGO-VENTA mientras su lista está vacía: cargando, sin ventas o con error.</summary>
    public string AvisoVentasPendientes
    {
        get => _avisoVentasPendientes;
        private set => Establecer(ref _avisoVentasPendientes, value);
    }

    /// <summary>Hay una consulta o una escritura en curso fuera del hilo de la interfaz (OBS-013).</summary>
    private bool Ocupado => Consultando || Registrando;

    public bool Consultando
    {
        get => _consultando;
        private set
        {
            if (Establecer(ref _consultando, value))
            {
                NotificarComandos();
            }
        }
    }

    public bool Registrando
    {
        get => _registrando;
        private set
        {
            if (Establecer(ref _registrando, value))
            {
                NotificarComandos();
            }
        }
    }

    private void NotificarComandos()
    {
        ConsultarCommand.NotificarPuedeEjecutar();
        CargarVentasPendientesCommand.NotificarPuedeEjecutar();
        CrearComprobanteCommand.NotificarPuedeEjecutar();
        CancelarEmisionCommand.NotificarPuedeEjecutar();
        ConfirmarEmisionCommand.NotificarPuedeEjecutar();
        DescargarPdfCommand.NotificarPuedeEjecutar();
        ActualizarComprobanteCommand.NotificarPuedeEjecutar();
        ConfirmarActualizacionCommand.NotificarPuedeEjecutar();
        AnularComprobanteCommand.NotificarPuedeEjecutar();
        ConfirmarAnulacionCommand.NotificarPuedeEjecutar();
        CancelarAnulacionCommand.NotificarPuedeEjecutar();
    }

    private async Task ConsultarAsync()
    {
        if (Ocupado)
        {
            return;
        }

        Consultando = true;
        try
        {
            await RefrescarComprobantesAsync();
        }
        finally
        {
            Consultando = false;
        }
    }

    private async Task CargarVentasPendientesAsync()
    {
        if (Ocupado)
        {
            return;
        }

        Consultando = true;
        try
        {
            await RefrescarVentasPendientesAsync();
        }
        finally
        {
            Consultando = false;
        }
    }

    /// <summary>Consulta con los filtros y llena DOC-TBL-COMPROBANTES. Devuelve false si la consulta falló.</summary>
    private async Task<bool> RefrescarComprobantesAsync()
    {
        // Los filtros se leen antes de salir del hilo de la interfaz.
        var tipo = TipoComprobanteSeleccionado;
        var numero = NumeroComprobante;
        var fecha = FechaEmisionTexto;

        try
        {
            var resultados = await Task.Run(() => _servicio.ConsultarConFechaTexto(tipo, numero, fecha));

            ComprobanteSeleccionado = null;
            Comprobantes.Clear();
            foreach (var comprobante in resultados)
            {
                Comprobantes.Add(comprobante);
            }

            Mensaje = resultados.Count == 0
                ? MensajesComprobantes.SinResultados
                : string.Format(CultureInfo.CurrentCulture, MensajesComprobantes.CantidadEncontrada, resultados.Count);
            return true;
        }
        catch (ReglaDeNegocioException ex)
        {
            Mensaje = ex.Message;
        }
        catch (Exception ex)
        {
            Trace.TraceError("[DOC] Consulta de comprobantes: {0}", ex);
            Mensaje = MensajesComprobantes.ErrorConsulta;
        }

        Comprobantes.Clear();
        return false;
    }

    /// <summary>Llena DOC-PNL-VENTAS y DOC-CMB-CODIGO-VENTA. Devuelve false si la consulta falló.</summary>
    private async Task<bool> RefrescarVentasPendientesAsync()
    {
        AvisoVentasPendientes = MensajesComprobantes.CargandoVentasPendientes;
        try
        {
            var resultados = await Task.Run(() => _servicio.ConsultarVentasPendientes());
            _todasLasVentas.Clear();
            foreach (var venta in resultados)
            {
                _todasLasVentas.Add(new VentaPendienteItem(venta));
            }

            AplicarFiltrosVentas();
            AvisoVentasPendientes = MensajesComprobantes.SinVentasPendientes;
            Mensaje = resultados.Count == 0
                ? MensajesComprobantes.SinVentasPendientes
                : $"Se encontraron {resultados.Count} venta(s) pendiente(s).";
            return true;
        }
        catch (Exception ex)
        {
            Trace.TraceError("[DOC] Carga de ventas pendientes: {0}", ex);
            Mensaje = MensajesComprobantes.ErrorConsultaVentasPendientes;
            AvisoVentasPendientes = MensajesComprobantes.VentasPendientesNoCargadas;
            _todasLasVentas.Clear();
            VentasPendientes.Clear();
            VentaSeleccionada = null;
            return false;
        }
    }

    /// <remarks>
    /// Al vaciar la lista, DOC-CMB-CODIGO-VENTA deja su selección en null. Por eso se guarda la venta elegida y se
    /// repone si su tarjeta sigue en la lista filtrada; si el filtro la oculta, la ficha queda sin venta.
    /// </remarks>
    private void AplicarFiltrosVentas()
    {
        var seleccion = VentaSeleccionada;
        IEnumerable<VentaPendienteItem> resultados = _todasLasVentas;
        if (!string.IsNullOrWhiteSpace(BuscarCodigoVenta))
        {
            resultados = resultados.Where(venta => venta.CodigoVenta.Contains(
                BuscarCodigoVenta.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        if (FechaFiltroVenta is { } fecha)
        {
            resultados = resultados.Where(venta => venta.FechaHora.Date == fecha.Date);
        }

        var lista = resultados.ToArray();
        VentasPendientes.Clear();
        foreach (var venta in lista)
        {
            VentasPendientes.Add(venta);
        }

        VentaSeleccionada = seleccion is not null && VentasPendientes.Contains(seleccion) ? seleccion : null;
    }

    /// <summary>
    /// ESP-0009: la venta de la tarjeta pasa a DOC-CMB-CODIGO-VENTA y su total a DOC-LBL-MONTO-TOTAL. Solo se aceptan
    /// ventas de la lista filtrada y no durante la actualización de un comprobante, que conserva su venta.
    /// </summary>
    private void SeleccionarVenta(VentaPendienteItem? venta)
    {
        if (venta is null || !PuedeSeleccionarVenta || !VentasPendientes.Contains(venta))
        {
            return;
        }

        VentaSeleccionada = venta;
    }

    private void LimpiarFiltrosVentas()
    {
        BuscarCodigoVenta = string.Empty;
        FechaFiltroVenta = null;
        VentaSeleccionada = null;
        AplicarFiltrosVentas();
    }

    private void CrearComprobante()
    {
        if (Ocupado || EditandoComprobante)
        {
            return;
        }

        if (VentaSeleccionada is null)
        {
            Mensaje = "Seleccione una venta pendiente.";
            return;
        }

        try
        {
            _servicio.ValidarDatosParaPrevisualizacion(
                TipoComprobanteRegistro,
                NumeroComprobanteRegistro,
                FechaEmisionRegistroTexto);
            VentaPrevisualizada = VentaSeleccionada;
            PrevisualizacionVisible = true;
        }
        catch (ReglaDeNegocioException ex)
        {
            Mensaje = ex.Message;
        }
    }

    private void CancelarEmision()
    {
        if (Ocupado)
        {
            return;
        }

        PrevisualizacionVisible = false;
        VentaPrevisualizada = null;
    }

    private void DescargarPdf()
    {
        if (!PrevisualizacionVisible || VentaPrevisualizada is null || Ocupado)
        {
            return;
        }

        try
        {
            var fechaEmision = _servicio.ValidarDatosParaPrevisualizacion(
                TipoComprobanteRegistro,
                NumeroComprobanteRegistro,
                FechaEmisionRegistroTexto);

            var venta = VentaPrevisualizada.Venta;
            var datos = new DatosComprobantePdf
            {
                TipoComprobante = TipoComprobanteRegistro.Trim(),
                NumeroComprobante = NumeroComprobanteRegistro.Trim(),
                FechaEmision = fechaEmision,
                CodigoVenta = VentaPrevisualizada.CodigoVenta,
                FechaVenta = VentaPrevisualizada.FechaHora,
                MontoTotal = venta.MontoTotal,
                Detalle = DetalleVentaPrevisualizada
            };

            var ruta = _pdfServicio.GenerarComprobanteBorrador(datos);
            Mensaje = $"Borrador PDF generado correctamente: {Path.GetFileName(ruta)}. Se guardó en Documentos/FarmasilApp/PDF.";
        }
        catch (ReglaDeNegocioException ex)
        {
            Mensaje = ex.Message;
        }
        catch (Exception ex)
        {
            Trace.TraceError("[DOC] Generación de borrador PDF: {0}", ex);
            Mensaje = MensajesComprobantes.ErrorPdf;
        }
    }

    private async Task ConfirmarEmisionAsync()
    {
        if (Ocupado || VentaPrevisualizada is not { } venta)
        {
            return;
        }

        var tipo = TipoComprobanteRegistro;
        var numero = NumeroComprobanteRegistro;
        var fecha = FechaEmisionRegistroTexto;

        Registrando = true;
        try
        {
            await Task.Run(() => _servicio.Registrar(tipo, numero, fecha, venta.IdVenta));

            PrevisualizacionVisible = false;
            VentaPrevisualizada = null;
            _todasLasVentas.Remove(venta);
            VentaSeleccionada = null;
            NumeroComprobanteRegistro = string.Empty;
            AplicarFiltrosVentas();

            await RefrescarTrasGuardarAsync(MensajesComprobantes.RegistroCorrecto, recargarVentas: false);
        }
        catch (ReglaDeNegocioException ex)
        {
            Mensaje = ex.Message;
        }
        catch (Exception ex)
        {
            Trace.TraceError("[DOC] Registro de comprobante: {0}", ex);
            Mensaje = MensajesComprobantes.ErrorRegistro;
        }
        finally
        {
            Registrando = false;
        }
    }

    private async Task IniciarActualizacionAsync()
    {
        if (!PuedeAdministrar || ComprobanteSeleccionado is not { } seleccionado || Ocupado)
        {
            return;
        }

        Consultando = true;
        try
        {
            var comprobante = await Task.Run(() => _servicio.ObtenerPorIdParaActualizar(seleccionado.IdComprobante));
            ComprobanteEnEdicion = comprobante;
            TipoComprobanteRegistro = comprobante.TipoComprobante;
            NumeroComprobanteRegistro = comprobante.NumeroComprobante;
            FechaEmisionRegistroTexto = FormatoVisible.Fecha(comprobante.FechaEmision);
            EditandoComprobante = true;
            Mensaje = "Modifique el tipo, número o fecha. La venta asociada no se puede cambiar.";
        }
        catch (ReglaDeNegocioException ex)
        {
            Mensaje = ex.Message;
        }
        catch (Exception ex)
        {
            Trace.TraceError("[DOC] Inicio de actualización: {0}", ex);
            Mensaje = MensajesComprobantes.ErrorActualizacion;
        }
        finally
        {
            Consultando = false;
        }
    }

    private async Task ConfirmarActualizacionAsync()
    {
        if (!PuedeAdministrar || !EditandoComprobante || ComprobanteEnEdicion is not { } enEdicion || Ocupado)
        {
            return;
        }

        var tipo = TipoComprobanteRegistro;
        var numero = NumeroComprobanteRegistro;
        var fecha = FechaEmisionRegistroTexto;

        Registrando = true;
        try
        {
            await Task.Run(() => _servicio.Actualizar(enEdicion.IdComprobante, tipo, numero, fecha));
            FinalizarEdicion();
            await RefrescarTrasGuardarAsync(MensajesComprobantes.ActualizacionCorrecta, recargarVentas: false);
        }
        catch (ReglaDeNegocioException ex)
        {
            Mensaje = ex.Message;
        }
        catch (Exception ex)
        {
            Trace.TraceError("[DOC] Actualización de comprobante: {0}", ex);
            Mensaje = MensajesComprobantes.ErrorActualizacion;
        }
        finally
        {
            Registrando = false;
        }
    }

    private void FinalizarEdicion()
    {
        EditandoComprobante = false;
        ComprobanteEnEdicion = null;
        NumeroComprobanteRegistro = string.Empty;
        TipoComprobanteRegistro = "Boleta";
        FechaEmisionRegistroTexto = FormatoVisible.Fecha(DateTime.Today);
    }

    private async Task SolicitarAnulacionAsync()
    {
        if (!PuedeAdministrar || ComprobanteSeleccionado is not { } seleccionado || Ocupado)
        {
            return;
        }

        Consultando = true;
        try
        {
            _ = await Task.Run(() => _servicio.ObtenerPorIdParaActualizar(seleccionado.IdComprobante));

            // La tabla sigue activa durante la lectura: el modal debe confirmar el comprobante que se validó.
            ComprobanteSeleccionado = seleccionado;
            AnulacionVisible = true;
        }
        catch (ReglaDeNegocioException ex)
        {
            Mensaje = ex.Message;
        }
        catch (Exception ex)
        {
            Trace.TraceError("[DOC] Validación de anulación: {0}", ex);
            Mensaje = MensajesComprobantes.ErrorAnulacion;
        }
        finally
        {
            Consultando = false;
        }
    }

    private async Task ConfirmarAnulacionAsync()
    {
        if (!PuedeAdministrar || !AnulacionVisible || ComprobanteSeleccionado is not { } seleccionado || Ocupado)
        {
            return;
        }

        Registrando = true;
        try
        {
            await Task.Run(() => _servicio.Anular(seleccionado.IdComprobante));
            AnulacionVisible = false;
            ComprobanteSeleccionado = null;
            await RefrescarTrasGuardarAsync(MensajesComprobantes.AnulacionCorrecta, recargarVentas: true);
        }
        catch (ReglaDeNegocioException ex)
        {
            Mensaje = ex.Message;
        }
        catch (Exception ex)
        {
            Trace.TraceError("[DOC] Anulación de comprobante: {0}", ex);
            Mensaje = MensajesComprobantes.ErrorAnulacion;
        }
        finally
        {
            Registrando = false;
        }
    }

    private async Task RefrescarTrasGuardarAsync(string mensajeExito, bool recargarVentas)
    {
        var errorRecarga = await RefrescarComprobantesAsync() ? null : Mensaje;
        if (recargarVentas && !await RefrescarVentasPendientesAsync())
        {
            errorRecarga ??= Mensaje;
        }

        // La escritura ya terminó: informar su resultado y conservar cualquier error posterior.
        Mensaje = errorRecarga is null ? mensajeExito : $"{mensajeExito} {errorRecarga}";
    }

    private void CancelarAnulacion()
    {
        if (Ocupado)
        {
            return;
        }

        AnulacionVisible = false;
    }

    private static bool EsEmitido(ComprobanteTributario? comprobante) =>
        comprobante is not null
        && string.Equals(comprobante.EstadoDocumento, "Emitido", StringComparison.OrdinalIgnoreCase);

    public sealed class VentaPendienteItem
    {
        public VentaPendienteItem(VentaDto venta)
        {
            Venta = venta ?? throw new ArgumentNullException(nameof(venta));
        }

        public VentaDto Venta { get; }
        public int IdVenta => Venta.IdVenta;
        public string CodigoVenta => $"VEN-{Venta.FechaHora:yyyy}-{Venta.IdVenta:000}";
        public DateTime FechaHora => Venta.FechaHora;
        public decimal MontoTotal => Venta.MontoTotal;

        /// <summary>Código visible (DEC-048): es el nombre que UI Automation lee en DOC-CMB-CODIGO-VENTA.</summary>
        public override string ToString() => CodigoVenta;
    }
}
