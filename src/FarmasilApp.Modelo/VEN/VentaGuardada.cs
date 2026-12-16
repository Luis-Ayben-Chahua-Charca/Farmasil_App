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
    IReadOnlyList<LineaGuardada> Lineas);

/// <summary>Línea guardada de una venta: una por remesa (DEC-036).</summary>
public sealed record LineaGuardada(
    int IdLote,
    int Cantidad,
    decimal PrecioUnitario);
