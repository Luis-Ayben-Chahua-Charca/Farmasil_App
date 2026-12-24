using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.LOT;

/// <summary>
/// Precios de una remesa (DEC-135): el de la unidad siempre, y el del blíster y el de la caja solo si se vende así, cada
/// uno con las unidades que trae. Esas unidades cambian con el medicamento, la marca y el lote.
/// </summary>
public sealed record PreciosRemesa(
    decimal PrecioUnidad,
    decimal? PrecioBlister = null,
    int? UnidadesBlister = null,
    decimal? PrecioCaja = null,
    int? UnidadesCaja = null)
{
    /// <summary>DECIMAL(10,2) del diccionario de datos.</summary>
    public const decimal PrecioMaximo = 99_999_999.99m;

    /// <summary>Presentaciones en que se vende, con la unidad primero.</summary>
    public IReadOnlyList<PresentacionDto> Presentaciones()
    {
        var presentaciones = new List<PresentacionDto> { new(Presentacion.Unidad, 1, PrecioUnidad) };

        if (PrecioBlister is { } blister && UnidadesBlister is { } unidadesBlister)
        {
            presentaciones.Add(new(Presentacion.Blister, unidadesBlister, blister));
        }

        if (PrecioCaja is { } caja && UnidadesCaja is { } unidadesCaja)
        {
            presentaciones.Add(new(Presentacion.Caja, unidadesCaja, caja));
        }

        return presentaciones;
    }

    /// <summary>
    /// Precios de una remesa a la que se le suma otra entrega: los escritos reemplazan a los que había, y la presentación
    /// que se dejó vacía conserva la suya.
    /// </summary>
    public PreciosRemesa ReemplazadosPor(PreciosRemesa escritos)
    {
        ArgumentNullException.ThrowIfNull(escritos);

        return new PreciosRemesa(
            escritos.PrecioUnidad,
            escritos.PrecioBlister ?? PrecioBlister,
            escritos.UnidadesBlister ?? UnidadesBlister,
            escritos.PrecioCaja ?? PrecioCaja,
            escritos.UnidadesCaja ?? UnidadesCaja);
    }

    /// <exception cref="ReglaDeNegocioException">Un precio no es válido, o falta el precio o las unidades de una presentación.</exception>
    public void Validar()
    {
        ValidarPrecio(PrecioUnidad);
        ValidarPresentacion(PrecioBlister, UnidadesBlister, MensajesLotes.BlisterIncompleto, MensajesLotes.UnidadesBlisterInvalidas);
        ValidarPresentacion(PrecioCaja, UnidadesCaja, MensajesLotes.CajaIncompleta, MensajesLotes.UnidadesCajaInvalidas);
    }

    private static void ValidarPresentacion(decimal? precio, int? unidades, string incompleta, string unidadesInvalidas)
    {
        if (precio is null && unidades is null)
        {
            return;
        }

        if (precio is not { } escrito || unidades is not { } cuantas)
        {
            throw new ReglaDeNegocioException(incompleta);
        }

        ValidarPrecio(escrito);

        if (cuantas <= 1)
        {
            throw new ReglaDeNegocioException(unidadesInvalidas);
        }
    }

    private static void ValidarPrecio(decimal precio)
    {
        if (precio is < 0 or > PrecioMaximo || decimal.Round(precio, 2) != precio)
        {
            throw new ReglaDeNegocioException(MensajesLotes.PrecioInvalido);
        }
    }
}
