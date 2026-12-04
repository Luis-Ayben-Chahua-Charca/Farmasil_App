namespace FarmasilApp.Modelo.DEV;

/// <summary>
/// Línea validada para registrar o actualizar el detalle de una orden de devolución (ESP-0025, ESP-0027).
/// </summary>
public sealed class LineaDevolucionEscritura
{
    public int IdLote { get; init; }

    public int CantidadDevolver { get; init; }
}
