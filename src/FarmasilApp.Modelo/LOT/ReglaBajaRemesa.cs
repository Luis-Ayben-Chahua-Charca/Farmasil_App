using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.LOT;

/// <summary>
/// Motivo de la baja de una remesa (DEC-138): siempre se elige uno y «Otro» exige el detalle. La usan
/// <see cref="LotesServicio"/> y el modal de la baja, que habilita «Sí» cuando los datos están completos.
/// </summary>
public static class ReglaBajaRemesa
{
    /// <summary>NVARCHAR(200) del diccionario de datos.</summary>
    public const int LongitudMaximaDetalle = 200;

    /// <summary>El motivo y el detalle recortado, o nulo si quedó en blanco.</summary>
    /// <exception cref="ReglaDeNegocioException">Falta el motivo, o el detalle falta o no cabe.</exception>
    public static (MotivoBaja Motivo, string? Detalle) Validar(MotivoBaja? motivo, string? detalle)
    {
        if (motivo is not { } elegido || !Enum.IsDefined(elegido))
        {
            throw new ReglaDeNegocioException(MensajesLotes.MotivoObligatorio);
        }

        var recortado = string.IsNullOrWhiteSpace(detalle) ? null : detalle.Trim();

        if (elegido == MotivoBaja.Otro && recortado is null)
        {
            throw new ReglaDeNegocioException(MensajesLotes.DetalleObligatorio);
        }

        return recortado is { Length: > LongitudMaximaDetalle }
            ? throw new ReglaDeNegocioException(MensajesLotes.DetalleLargo)
            : (elegido, recortado);
    }

    /// <summary>Si con esos datos se puede confirmar la baja.</summary>
    public static bool EstaCompleta(MotivoBaja? motivo, string? detalle) =>
        motivo is { } elegido && (elegido != MotivoBaja.Otro || !string.IsNullOrWhiteSpace(detalle));
}
