namespace FarmasilApp.Modelo.DEV;

/// <summary>
/// Datos validados para crear una orden de devolución en estado 'Pendiente' (ESP-0025).
/// </summary>
public sealed class NuevaOrdenDevolucion
{
    public DateOnly FechaCreacion { get; init; }

    public string MotivoDevolucion { get; init; } = string.Empty;

    public int IdProveedor { get; init; }

    public string? Comentario { get; init; }

    public int IdUsuario { get; init; }

    public IReadOnlyList<LineaDevolucionEscritura> Lineas { get; init; } =
        Array.Empty<LineaDevolucionEscritura>();
}
