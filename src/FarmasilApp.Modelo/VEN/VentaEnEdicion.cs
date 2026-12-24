using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;

namespace FarmasilApp.Modelo.VEN;

/// <summary>
/// Venta registrada tal como se cargó para actualizarla (ESP-0003, DEC-118). No cambia mientras se edita: es la
/// referencia de lo que ya se vendió y a qué precio. Las líneas que se van modificando están en <see cref="CarritoVenta"/>.
/// </summary>
public sealed class VentaEnEdicion
{
    /// <param name="lineas">Las líneas de <paramref name="venta"/>, en el orden en que se guardaron, con los datos de Lotes.</param>
    internal VentaEnEdicion(VentaGuardada venta, IReadOnlyList<LineaVenta> lineas)
    {
        Cargada = venta ?? throw new ArgumentNullException(nameof(venta));
        Lineas = lineas ?? throw new ArgumentNullException(nameof(lineas));
    }

    public int IdVenta => Cargada.IdVenta;

    public DateTime FechaHora => Cargada.FechaHora;

    public int IdMetodoPago => Cargada.IdMetodoPago;

    /// <summary>Líneas originales, una por remesa y presentación (DEC-036, DEC-135).</summary>
    public IReadOnlyList<LineaVenta> Lineas { get; }

    internal VentaGuardada Cargada { get; }

    /// <summary>Unidades que la venta ya tenía de esa remesa, sumando sus presentaciones; 0 si no figuraba.</summary>
    public int UnidadesDe(int idLote) =>
        Lineas.Where(linea => linea.IdLote == idLote).Sum(linea => linea.Unidades);

    /// <summary>Unidades que la venta ya tenía de ese medicamento, sumando sus remesas.</summary>
    public int UnidadesDeProducto(int idProducto) =>
        Lineas.Where(linea => linea.IdProducto == idProducto).Sum(linea => linea.Unidades);

    /// <summary>
    /// Presentaciones en que se ofrece la remesa al corregir (DEC-135). Las que la venta ya tenía conservan sus unidades y
    /// su precio, aunque la remesa haya cambiado; las demás llevan el precio de <see cref="Ajustar"/>.
    /// </summary>
    public IReadOnlyList<PresentacionDto> Presentaciones(RemesaVendibleDto remesa)
    {
        ArgumentNullException.ThrowIfNull(remesa);

        return Lineas
            .Where(linea => linea.IdLote == remesa.IdLote)
            .Select(linea => new PresentacionDto(linea.Presentacion, linea.UnidadesPorPresentacion, linea.PrecioUnitario))
            .UnionBy(remesa.Presentaciones.Select(p => Ajustar(remesa, p)), p => p.Presentacion)
            .OrderBy(p => p.Presentacion)
            .ToArray();
    }

    /// <summary>
    /// La presentación con que entra una línea, para que corregir no cambie lo cobrado (DEC-118, DEC-135): si la remesa ya
    /// se vendió así en esta venta, sus unidades y su precio; si se vendió otra del mismo medicamento, tipo, marca,
    /// presentación y unidades, el precio de esa; en otro caso, el vigente.
    /// </summary>
    public PresentacionDto Ajustar(RemesaVendibleDto remesa, PresentacionDto presentacion)
    {
        ArgumentNullException.ThrowIfNull(remesa);
        ArgumentNullException.ThrowIfNull(presentacion);

        var iguales = Lineas.Where(linea => linea.Presentacion == presentacion.Presentacion).ToArray();

        if (iguales.FirstOrDefault(linea => linea.IdLote == remesa.IdLote) is { } propia)
        {
            return new PresentacionDto(propia.Presentacion, propia.UnidadesPorPresentacion, propia.PrecioUnitario);
        }

        var equivalente = iguales.FirstOrDefault(linea =>
            linea.IdProducto == remesa.IdProducto
            && linea.Tipo == remesa.Tipo
            && ReglaTipoYMarca.EsLaMisma(linea.Marca, remesa.Marca)
            && linea.UnidadesPorPresentacion == presentacion.Unidades);

        return equivalente is null ? presentacion : presentacion with { Precio = equivalente.PrecioUnitario };
    }
}
