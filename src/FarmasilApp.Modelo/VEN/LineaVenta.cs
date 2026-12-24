using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.VEN;

/// <summary>
/// Línea del detalle de la venta en curso: una por remesa y presentación (DEC-036, DEC-135). Se guarda en
/// <c>TBL_DETALLE_VENTAS</c> al registrar la venta (<see cref="VentaServicio.RegistrarVenta"/>).
/// </summary>
public sealed record LineaVenta : IVendidoPorPresentacion
{
    public int IdLote { get; init; }

    public int IdProducto { get; init; }

    public string NombreMedicamento { get; init; } = string.Empty;

    public string NumeroLote { get; init; } = string.Empty;

    /// <summary>Si es genérico o comercial (DEC-137).</summary>
    public TipoMedicamento Tipo { get; init; }

    /// <summary>Marca o laboratorio de la remesa; nula si es un genérico sin marca (DEC-137).</summary>
    public string? Marca { get; init; }

    public Presentacion Presentacion { get; init; }

    /// <summary>Las que trae cada presentación, copiadas de la remesa al vender.</summary>
    public int UnidadesPorPresentacion { get; init; } = 1;

    /// <summary>Cuántas presentaciones se venden: unidades, blísteres o cajas.</summary>
    public int Cantidad { get; init; }

    /// <summary>Lo que baja del stock de la remesa.</summary>
    public int Unidades => Cantidad * UnidadesPorPresentacion;

    /// <summary>Precio de una presentación, vigente en la remesa cuando se agregó la línea.</summary>
    public decimal PrecioUnitario { get; init; }

    /// <summary>
    /// Costo por unidad de la remesa, que da <c>ILotes.Descontar</c> al guardar la venta; nulo si no se conoce (DEC-135).
    /// </summary>
    public decimal? CostoUnitario { get; init; }

    public decimal Subtotal => Cantidad * PrecioUnitario;
}
