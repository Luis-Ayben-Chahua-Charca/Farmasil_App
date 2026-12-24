namespace FarmasilApp.VistaModelo.Comun;

/// <summary>Datos y comandos del modal común de confirmación: el de baja de cada módulo, el de las restricciones de venta y el de la suma a una remesa.</summary>
public sealed class ConfirmacionDialogViewModel
{
    /// <summary>Título del mockup ART-MKP-CONFIRM-0001, que se usa cuando la especificación no fija otro.</summary>
    public const string TituloPredeterminado = "Confirmación de Acción Crítica";

    /// <summary>Acción del modal de baja, <c>[MODULO]-MDL-CONFIRMAR-ELIMINACION</c>.</summary>
    public const string AccionEliminacion = "ELIMINACION";

    /// <summary>Acción de <c>VEN-MDL-CONFIRMAR-RESTRICCION</c> (DEC-131).</summary>
    public const string AccionRestriccion = "RESTRICCION";

    /// <summary>Acción de <c>LOT-MDL-CONFIRMAR-SUMA</c> (DEC-135).</summary>
    public const string AccionSuma = "SUMA";

    public ConfirmacionDialogViewModel(
        string modulo, string? titulo, string mensaje, string accion = AccionEliminacion, MotivoBajaViewModel? motivo = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(modulo);
        ArgumentException.ThrowIfNullOrWhiteSpace(mensaje);
        ArgumentException.ThrowIfNullOrWhiteSpace(accion);

        if (modulo.Length != 3 || modulo.Any(caracter => caracter is < 'A' or > 'Z'))
        {
            throw new ArgumentException("El prefijo del módulo debe tener tres letras mayúsculas.", nameof(modulo));
        }

        Titulo = string.IsNullOrWhiteSpace(titulo) ? TituloPredeterminado : titulo;
        Mensaje = mensaje;
        AutomationIdModal = $"{modulo}-MDL-CONFIRMAR-{accion}";
        AutomationIdMensaje = $"{modulo}-TXT-MSJ";
        AutomationIdConfirmar = $"{modulo}-BTN-CONFIRMAR-SI";
        AutomationIdCancelar = $"{modulo}-BTN-CONFIRMAR-NO";

        Motivo = motivo;
        ConfirmarCommand = new RelayCommand(
            () => ResultadoSolicitado?.Invoke(true), () => Motivo?.EstaCompleto ?? true);

        if (motivo is not null)
        {
            motivo.PropertyChanged += (_, _) => ConfirmarCommand.NotificarPuedeEjecutar();
        }

        CancelarCommand = new RelayCommand(() => ResultadoSolicitado?.Invoke(false));
    }

    public string Titulo { get; }

    public string Mensaje { get; }

    /// <summary>El motivo que se pide además de confirmar, solo en la baja de una remesa (DEC-138); nulo en los demás.</summary>
    public MotivoBajaViewModel? Motivo { get; }

    public bool PideMotivo => Motivo is not null;

    public string AutomationIdModal { get; }

    public string AutomationIdMensaje { get; }

    public string AutomationIdConfirmar { get; }

    public string AutomationIdCancelar { get; }

    public RelayCommand ConfirmarCommand { get; }

    public RelayCommand CancelarCommand { get; }

    public event Action<bool>? ResultadoSolicitado;
}
