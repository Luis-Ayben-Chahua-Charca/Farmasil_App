namespace FarmasilApp.Modelo.DEV;

/// <summary>
/// Orden de devolución a proveedor consultada con su código visible, proveedor y detalle (ESP-0026).
/// Incluye los literales cerrados del dominio sin tilde según DEC-031.
/// </summary>
public sealed class OrdenDevolucion
{
    public const string MotivoPorVencimiento = "Por Vencimiento";

    public const string MotivoPorDepuracionDeError = "Por Depuracion de Error";

    public const string EstadoPendiente = "Pendiente";

    public const string EstadoCompletada = "Completada";

    public const string EstadoEliminada = "Eliminada";

    public int IdDevolucion { get; init; }

    public string CodigoVisible { get; init; } = string.Empty;

    public DateOnly FechaCreacion { get; init; }

    public string MotivoDevolucion { get; init; } = string.Empty;

    public int IdProveedor { get; init; }

    public string NombreProveedor { get; init; } = string.Empty;

    public string? Comentario { get; init; }

    public string EstadoOrden { get; init; } = EstadoPendiente;

    public int IdUsuario { get; init; }

    public IReadOnlyList<DetalleDevolucion> Detalle { get; init; } = Array.Empty<DetalleDevolucion>();

    public int CantidadLineas => Detalle.Count;

    /// <summary>Formatea el código visible <c>ORD-AAAA-NNN</c> definido en DEC-048.</summary>
    public static string FormatearCodigo(int idDevolucion, DateOnly fechaCreacion) =>
        $"ORD-{fechaCreacion.Year:D4}-{idDevolucion:D3}";
}
