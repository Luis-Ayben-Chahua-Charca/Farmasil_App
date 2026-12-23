using FarmasilApp.Modelo.VEN;

namespace FarmasilApp.Modelo.DOC;

/// <summary>
/// Datos de la nota de venta que DOC entrega al servicio PDF. No es un comprobante de pago ni tiene validez
/// tributaria (DEC-139).
/// </summary>
public sealed class DatosComprobantePdf
{
    public string NumeroComprobante { get; init; } = string.Empty;

    public DateTime FechaEmision { get; init; }

    public string CodigoVenta { get; init; } = string.Empty;

    public DateTime FechaVenta { get; init; }

    public decimal MontoTotal { get; init; }

    public IReadOnlyList<DetalleComprobantePdf> Detalle { get; init; }
        = Array.Empty<DetalleComprobantePdf>();
}

/// <summary>Una línea del detalle, en la vista previa y en el PDF.</summary>
public sealed class DetalleComprobantePdf
{
    public string NombreProducto { get; init; } = string.Empty;

    public string NumeroLote { get; init; } = string.Empty;

    public int Cantidad { get; init; }

    public decimal PrecioUnitario { get; init; }

    public decimal Subtotal => Cantidad * PrecioUnitario;

    public static DetalleComprobantePdf Desde(DetalleVentaDto linea)
    {
        ArgumentNullException.ThrowIfNull(linea);
        return new DetalleComprobantePdf
        {
            NombreProducto = linea.NombreProducto,
            NumeroLote = linea.NumeroLote,
            Cantidad = linea.Cantidad,
            PrecioUnitario = linea.PrecioUnitario
        };
    }
}
