using System.Diagnostics;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.Configuracion;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.Configuracion;

/// <summary>
/// VistaModelo de Configuración (DEC-147): el estilo y el modo oscuro de toda la aplicación. Elegir solo cambia las tarjetas;
/// «Guardar cambios» y «Restablecer» guardan y aplican al momento.
/// </summary>
public sealed class ConfiguracionViewModel : ViewModelBase
{
    private readonly ConfiguracionServicio _servicio;
    private readonly AspectoDeLaAplicacion _aplicacion;
    private readonly IMensajeServicio _mensajes;

    private TarjetaEstilo _estiloElegido;
    private bool _modoOscuro;
    private string _mensaje = string.Empty;
    private bool _puedeCambiar = true;

    public ConfiguracionViewModel(
        ConfiguracionServicio servicio, AspectoDeLaAplicacion aplicacion, IMensajeServicio mensajes)
    {
        _servicio = servicio ?? throw new ArgumentNullException(nameof(servicio));
        _aplicacion = aplicacion ?? throw new ArgumentNullException(nameof(aplicacion));
        _mensajes = mensajes ?? throw new ArgumentNullException(nameof(mensajes));

        Estilos = new[]
        {
            new TarjetaEstilo(EstiloAspecto.Gris, "Solo grises, sin otro color: el más sobrio."),
            new TarjetaEstilo(EstiloAspecto.Azul, "Menú y botones azules."),
            new TarjetaEstilo(EstiloAspecto.Violeta, "Menú violeta, como el letrero de la botica."),
            new TarjetaEstilo(EstiloAspecto.Turquesa, "Menú verde azulado, de aspecto más médico."),
            new TarjetaEstilo(EstiloAspecto.Marron, "Tonos marrones: el más cálido."),
        };
        _estiloElegido = Estilos[0];
        Mostrar(Aspecto.Predeterminado);

        InicializarCommand = new AsyncRelayCommand(LeerAsync);
        GuardarCommand = new AsyncRelayCommand(
            () => GuardarAsync(new Aspecto(EstiloElegido.Estilo, ModoOscuro), MensajesConfiguracion.Guardada),
            () => PuedeCambiar);
        RestablecerCommand = new AsyncRelayCommand(
            () => GuardarAsync(Aspecto.Predeterminado, MensajesConfiguracion.Restablecida),
            () => PuedeCambiar);
    }

    /// <summary>CFG-CRD-ESTILO: una tarjeta por estilo.</summary>
    public IReadOnlyList<TarjetaEstilo> Estilos { get; }

    public TarjetaEstilo EstiloElegido
    {
        get => _estiloElegido;
        set
        {
            // La lista queda un momento sin elemento elegido al cargarse: siempre hay un estilo.
            if (value is not null)
            {
                Establecer(ref _estiloElegido, value);
            }
        }
    }

    /// <summary>CFG-CHK-MODO-OSCURO. Las tarjetas muestran los cinco estilos en ese modo.</summary>
    public bool ModoOscuro
    {
        get => _modoOscuro;
        set
        {
            if (!Establecer(ref _modoOscuro, value))
            {
                return;
            }

            foreach (var tarjeta in Estilos)
            {
                tarjeta.Mostrar(value);
            }
        }
    }

    /// <summary>Motivo por el que no se ve el aspecto guardado; vacío si se leyó.</summary>
    public string Mensaje
    {
        get => _mensaje;
        private set => Establecer(ref _mensaje, value);
    }

    /// <summary>Falso si la base es anterior a la aplicación: no hay dónde guardar (DEC-148).</summary>
    public bool PuedeCambiar
    {
        get => _puedeCambiar;
        private set
        {
            if (Establecer(ref _puedeCambiar, value))
            {
                GuardarCommand.NotificarPuedeEjecutar();
                RestablecerCommand.NotificarPuedeEjecutar();
            }
        }
    }

    public AsyncRelayCommand InicializarCommand { get; }

    /// <summary>CFG-BTN-GUARDAR.</summary>
    public AsyncRelayCommand GuardarCommand { get; }

    /// <summary>CFG-BTN-RESTABLECER: vuelve al aspecto predeterminado.</summary>
    public AsyncRelayCommand RestablecerCommand { get; }

    private async Task LeerAsync()
    {
        try
        {
            Mostrar(await Task.Run(_servicio.LeerAspecto));
            Mensaje = string.Empty;
            PuedeCambiar = true;
        }
        catch (Exception ex)
        {
            Trace.TraceError("[Configuración] Lectura: {0}", ex);
            PuedeCambiar = ex is not ConfiguracionNoDisponibleException;
            Mensaje = PuedeCambiar ? MensajesConfiguracion.ErrorLectura : MensajesConfiguracion.BaseSinActualizar;
        }
    }

    private async Task GuardarAsync(Aspecto aspecto, string exito)
    {
        try
        {
            await _aplicacion.GuardarAsync(aspecto);
        }
        catch (AccesoDenegadoException ex)
        {
            Trace.TraceError("[Configuración] Guardado: {0}", ex);
            _mensajes.MostrarError(MensajesConfiguracion.Titulo, MensajesPermisos.OperacionNoPermitida);
            return;
        }
        catch (ConfiguracionNoDisponibleException ex)
        {
            // Solo si la lectura falló antes por otro motivo.
            Trace.TraceError("[Configuración] Guardado: {0}", ex);
            PuedeCambiar = false;
            Mensaje = MensajesConfiguracion.BaseSinActualizar;
            return;
        }
        catch (Exception ex)
        {
            Trace.TraceError("[Configuración] Guardado: {0}", ex);
            _mensajes.MostrarError(MensajesConfiguracion.Titulo, MensajesConfiguracion.ErrorGuardado);
            return;
        }

        Mostrar(aspecto);
        Mensaje = string.Empty;
        _mensajes.MostrarExito(MensajesConfiguracion.Titulo, exito);
    }

    private void Mostrar(Aspecto aspecto)
    {
        EstiloElegido = Estilos.Single(tarjeta => tarjeta.Estilo == aspecto.Estilo);
        ModoOscuro = aspecto.ModoOscuro;
    }
}

/// <summary>Tarjeta de un estilo, con su muestra en el modo marcado en la pantalla.</summary>
public sealed class TarjetaEstilo(EstiloAspecto estilo, string descripcion) : ViewModelBase
{
    private Aspecto _muestra = new(estilo, ModoOscuro: false);

    public EstiloAspecto Estilo { get; } = estilo;

    public string Nombre { get; } = EtiquetasDominio.Rotulo(estilo);

    public string Descripcion { get; } = descripcion;

    /// <summary>Aspecto con el que la Vista pinta la miniatura.</summary>
    public Aspecto Muestra
    {
        get => _muestra;
        private set => Establecer(ref _muestra, value);
    }

    internal void Mostrar(bool modoOscuro) => Muestra = Muestra with { ModoOscuro = modoOscuro };
}
