namespace FarmasilApp.Modelo.DEV;

/// <summary>
/// Datos crudos de una orden almacenada en <c>TBL_ORDENES_DEVOLUCION</c> y <c>TBL_DETALLE_DEVOLUCION</c>,
/// sin unir tablas de otros módulos (DEC-055, DEC-057).
/// </summary>
public sealed class OrdenDevolucionRegistro
{
    public int IdDevolucion { get; init; }

    public DateOnly FechaCreacion { get; init; }

    public string MotivoDevolucion { get; init; } = string.Empty;

    public int IdProveedor { get; init; }

    public string? Comentario { get; init; }

    public string EstadoOrden { get; init; } = OrdenDevolucion.EstadoPendiente;

    public int IdUsuario { get; init; }

    public IReadOnlyList<DetalleDevolucionRegistro> Detalle { get; init; } =
        Array.Empty<DetalleDevolucionRegistro>();
}

/// <summary>
/// Fila cruda de <c>TBL_DETALLE_DEVOLUCION</c>.
/// </summary>
public sealed class DetalleDevolucionRegistro
{
    public int IdDetalleDevolucion { get; init; }

    public int IdDevolucion { get; init; }

    public int IdLote { get; init; }

    public int CantidadDevolver { get; init; }
}
