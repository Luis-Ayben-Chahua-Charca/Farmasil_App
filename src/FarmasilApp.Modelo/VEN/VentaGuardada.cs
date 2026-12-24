using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.VEN;

/// <summary>
/// Venta tal como está guardada en las tablas propias de VEN (TBL_REGISTRO_VENTAS y TBL_DETALLE_VENTAS), sin el nombre
/// del medicamento ni el número de lote: esos datos son de Lotes y se piden con <c>ILotes.DatosRemesas</c> (DEC-110).
/// </summary>
public sealed record VentaGuardada(
    int IdVenta,
    DateTime FechaHora,
    decimal MontoTotal,
    int IdMetodoPago,
    int IdUsuario,
    IReadOnlyList<LineaGuardada> Lineas)
{
    /// <summary>
    /// Si sigue teniendo ese método de pago y esas mismas líneas, en cualquier orden (DEC-118). No compara el costo, que
    /// Ventas no muestra.
    /// </summary>
    public bool Coincide(int idMetodoPago, IEnumerable<LineaGuardada> lineas) =>
        IdMetodoPago == idMetodoPago
        && EnOrden(Lineas).SequenceEqual(EnOrden(lineas));

    private static IEnumerable<LineaGuardada> EnOrden(IEnumerable<LineaGuardada> lineas) =>
        lineas
            .OrderBy(linea => linea.IdLote)
            .ThenBy(linea => linea.Presentacion)
            .Select(linea => linea with { CostoUnitario = null });
}

/// <summary>Línea guardada de una venta: una por remesa y presentación (DEC-036, DEC-135).</summary>
public sealed record LineaGuardada(
    int IdLote,
    Presentacion Presentacion,
    int UnidadesPorPresentacion,
    int Cantidad,
    decimal PrecioUnitario,
    decimal? CostoUnitario = null)
{
    public int Unidades => Cantidad * UnidadesPorPresentacion;
}
