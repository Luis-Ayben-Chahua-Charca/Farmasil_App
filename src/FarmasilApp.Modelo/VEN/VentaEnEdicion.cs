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

    /// <summary>Líneas originales, una por remesa (DEC-036).</summary>
    public IReadOnlyList<LineaVenta> Lineas { get; }

    internal VentaGuardada Cargada { get; }

    /// <summary>Cantidad que la venta ya tenía de esa remesa; 0 si no figuraba.</summary>
    public int CantidadDe(int idLote) => Lineas.FirstOrDefault(linea => linea.IdLote == idLote)?.Cantidad ?? 0;

    /// <summary>Cantidad que la venta ya tenía de ese medicamento, sumando sus remesas.</summary>
    public int CantidadDeProducto(int idProducto) =>
        Lineas.Where(linea => linea.IdProducto == idProducto).Sum(linea => linea.Cantidad);

    /// <summary>
    /// Precio con el que entra una línea: el que la remesa tenía en la venta; si la remesa es otra pero el medicamento ya
    /// estaba, el de su primera línea; si el medicamento es nuevo, el vigente. Así corregir no cambia lo cobrado (DEC-118).
    /// </summary>
    public decimal PrecioDe(int idProducto, int idLote, decimal precioVigente) =>
        (Lineas.FirstOrDefault(linea => linea.IdLote == idLote)
            ?? Lineas.FirstOrDefault(linea => linea.IdProducto == idProducto))?.PrecioUnitario ?? precioVigente;
}
