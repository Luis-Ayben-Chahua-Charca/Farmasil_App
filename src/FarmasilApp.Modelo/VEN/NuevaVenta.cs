namespace FarmasilApp.Modelo.VEN;

/// <summary>
/// Venta lista para guardarse (ESP-0001): la cabecera de <c>TBL_REGISTRO_VENTAS</c> y una línea de
/// <c>TBL_DETALLE_VENTAS</c> por remesa (DEC-036). La arma <see cref="VentaServicio.RegistrarVenta"/> ya validada.
/// </summary>
public sealed class NuevaVenta
{
    public DateTime FechaHora { get; init; }

    /// <summary>Suma de cantidad por precio unitario de las líneas.</summary>
    public decimal MontoTotal { get; init; }

    public int IdMetodoPago { get; init; }

    /// <summary>Usuario de la sesión que registra la venta.</summary>
    public int IdUsuario { get; init; }

    /// <summary>Se guardan <c>IdLote</c>, <c>Cantidad</c> y <c>PrecioUnitario</c> de cada línea.</summary>
    public IReadOnlyList<LineaVenta> Lineas { get; init; } = Array.Empty<LineaVenta>();
}
