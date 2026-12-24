namespace FarmasilApp.Modelo.VEN;

/// <summary>
/// Línea del detalle de la venta en curso: una por remesa (DEC-036). Se guarda en <c>TBL_DETALLE_VENTAS</c> al registrar la venta (<see cref="VentaServicio.RegistrarVenta"/>).
/// </summary>
public sealed class LineaVenta
{
    public int IdLote { get; init; }

    public int IdProducto { get; init; }

    public string NombreMedicamento { get; init; } = string.Empty;

    public string NumeroLote { get; init; } = string.Empty;

    /// <summary>Marca o laboratorio de la remesa; nula si es un genérico sin marca (DEC-137).</summary>
    public string? Marca { get; init; }

    public int Cantidad { get; init; }

    /// <summary><c>precio_venta</c> vigente del medicamento cuando se agregó la línea.</summary>
    public decimal PrecioUnitario { get; init; }

    public decimal Subtotal => Cantidad * PrecioUnitario;
}
