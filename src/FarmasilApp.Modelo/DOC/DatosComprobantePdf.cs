using FarmasilApp.Modelo.Comun;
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
public sealed class DetalleComprobantePdf : IVendidoPorPresentacion
{
    public string NombreProducto { get; init; } = string.Empty;

    public string NumeroLote { get; init; } = string.Empty;

    /// <summary>Marca o laboratorio de la remesa; nula si es un genérico sin marca (DEC-137).</summary>
    public string? Marca { get; init; }

    public Presentacion Presentacion { get; init; }

    public int UnidadesPorPresentacion { get; init; } = 1;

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
            Marca = linea.Marca,
            Presentacion = linea.Presentacion,
            UnidadesPorPresentacion = linea.UnidadesPorPresentacion,
            Cantidad = linea.Cantidad,
            PrecioUnitario = linea.PrecioUnitario
        };
    }
}
