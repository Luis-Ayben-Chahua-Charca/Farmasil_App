namespace FarmasilApp.Modelo.DOC;

/// <summary>
/// Nota de venta, sin validez tributaria (ESP-0010, DEC-139). El nombre de la clase es el de su tabla.
/// El importe total se obtiene mediante IVentas.ObtenerVenta(idVenta), no mediante una lectura directa de la tabla de ventas.
/// </summary>
public sealed class ComprobanteTributario
{
    public int IdComprobante { get; init; }

    /// <summary>«NV-000001»: lo calcula la base a partir del identificador.</summary>
    public string NumeroComprobante { get; init; } = string.Empty;

    public DateTime FechaEmision { get; init; }

    public int IdVenta { get; init; }

    /// <summary>Código visible derivado de la venta, cuando IVentas la proporciona.</summary>
    public string CodigoVenta { get; init; } = string.Empty;

    public decimal MontoTotal { get; init; }

    public string EstadoDocumento { get; init; } = string.Empty;
}
