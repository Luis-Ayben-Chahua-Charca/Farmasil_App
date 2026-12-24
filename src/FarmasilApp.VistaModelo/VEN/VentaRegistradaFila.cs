using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.VEN;

/// <summary>
/// Fila de <c>VEN-TBL-REGISTRO-VENTAS</c> (ESP-0002, DEC-110): el N.º de venta con su código visible (DEC-048), la fecha
/// y hora, quién la vendió (DEC-131), con qué se pagó (DEC-140) y el monto total, con los formatos de
/// <see cref="FormatoVisible"/> (DEC-101).
/// </summary>
public sealed class VentaRegistradaFila
{
    /// <param name="vendidoPor">Nombre del usuario que registró la venta, de Usuarios.</param>
    /// <param name="metodoPago">Nombre del método de pago, de Métodos de Pago.</param>
    public VentaRegistradaFila(VentaDto venta, string vendidoPor, string metodoPago)
    {
        Venta = venta ?? throw new ArgumentNullException(nameof(venta));
        Codigo = CodigoVisible.Venta(venta.IdVenta, venta.FechaHora);
        FechaHora = FormatoVisible.FechaHora(venta.FechaHora);
        VendidoPor = vendidoPor;
        MetodoPago = metodoPago;
        MontoTotal = FormatoVisible.Moneda(venta.MontoTotal);
        Detalle = venta.Detalle.Select(linea => new LineaVentaRegistradaFila(linea)).ToArray();
    }

    public VentaDto Venta { get; }

    public string Codigo { get; }

    public string FechaHora { get; }

    public string VendidoPor { get; }

    public string MetodoPago { get; }

    public string MontoTotal { get; }

    /// <summary>Filas de <c>VEN-TBL-DETALLE-VENTA-REGISTRADA</c> cuando se elige esta venta.</summary>
    public IReadOnlyList<LineaVentaRegistradaFila> Detalle { get; }
}

/// <summary>
/// Fila de <c>VEN-TBL-DETALLE-VENTA-REGISTRADA</c>, con las columnas de DEC-051, DEC-137 y DEC-135: Medicamento, Lote,
/// Marca, Presentación, Cantidad, Precio unitario y Subtotal.
/// </summary>
public sealed class LineaVentaRegistradaFila : IVendidoPorPresentacion
{
    public LineaVentaRegistradaFila(DetalleVentaDto linea)
    {
        ArgumentNullException.ThrowIfNull(linea);
        NombreMedicamento = linea.NombreProducto;
        NumeroLote = linea.NumeroLote;
        Marca = linea.Marca;
        Presentacion = linea.Presentacion;
        UnidadesPorPresentacion = linea.UnidadesPorPresentacion;
        Cantidad = linea.Cantidad;
        PrecioUnitario = linea.PrecioUnitario;
    }

    public string NombreMedicamento { get; }

    public string NumeroLote { get; }

    public string? Marca { get; }

    public Presentacion Presentacion { get; }

    public int UnidadesPorPresentacion { get; }

    public int Cantidad { get; }

    public decimal PrecioUnitario { get; }

    public decimal Subtotal => Cantidad * PrecioUnitario;
}
