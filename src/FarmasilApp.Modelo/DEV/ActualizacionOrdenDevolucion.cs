namespace FarmasilApp.Modelo.DEV;

/// <summary>
/// Datos validados para actualizar una orden de devolución existente (ESP-0027).
/// El proveedor no se modifica (DEC-038).
/// </summary>
public sealed class ActualizacionOrdenDevolucion
{
    public string MotivoDevolucion { get; init; } = string.Empty;

    public string? Comentario { get; init; }

    public string EstadoOrden { get; init; } = OrdenDevolucion.EstadoPendiente;

    public IReadOnlyList<LineaDevolucionEscritura> Lineas { get; init; } =
        Array.Empty<LineaDevolucionEscritura>();
}
