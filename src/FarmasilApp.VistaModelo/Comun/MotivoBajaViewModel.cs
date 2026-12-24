using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;

namespace FarmasilApp.VistaModelo.Comun;

/// <summary>
/// Motivo que pide el modal de confirmación al dar de baja una remesa (DEC-138). Empieza sin motivo elegido y «Sí» se
/// habilita cuando los datos están completos.
/// </summary>
public sealed class MotivoBajaViewModel : ViewModelBase
{
    private string? _opcionElegida;
    private string _detalle = string.Empty;

    /// <summary>Rótulos de <c>LOT-CMB-MOTIVO-BAJA</c>.</summary>
    public IReadOnlyList<string> Opciones { get; } = EtiquetasDominio.Rotulos<MotivoBaja>();

    public string? OpcionElegida
    {
        get => _opcionElegida;
        set
        {
            if (Establecer(ref _opcionElegida, value))
            {
                Notificar(nameof(RotuloDetalle));
                Notificar(nameof(EstaCompleto));
            }
        }
    }

    /// <summary><c>LOT-TXT-DETALLE-BAJA</c>.</summary>
    public string Detalle
    {
        get => _detalle;
        set
        {
            if (Establecer(ref _detalle, value ?? string.Empty))
            {
                Notificar(nameof(EstaCompleto));
            }
        }
    }

    public int LongitudMaximaDetalle => ReglaBajaRemesa.LongitudMaximaDetalle;

    public MotivoBaja? Motivo =>
        EtiquetasDominio.TryValor<MotivoBaja>(OpcionElegida, out var motivo) ? motivo : null;

    public string RotuloDetalle => Motivo == MotivoBaja.Otro ? "Detalle" : "Detalle (opcional)";

    public bool EstaCompleto => ReglaBajaRemesa.EstaCompleta(Motivo, Detalle);
}
