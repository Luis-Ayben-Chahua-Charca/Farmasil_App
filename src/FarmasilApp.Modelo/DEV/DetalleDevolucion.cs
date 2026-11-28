namespace FarmasilApp.Modelo.DEV;

/// <summary>
/// Línea del detalle de una orden de devolución resuelta con los datos de la remesa desde <c>ILotes</c> (ESP-0026).
/// </summary>
public sealed class DetalleDevolucion
{
    public int IdDetalleDevolucion { get; init; }

    public int IdDevolucion { get; init; }

    public int IdLote { get; init; }

    public string NombreMedicamento { get; init; } = string.Empty;

    public string NumeroLote { get; init; } = string.Empty;

    public int CantidadDevolver { get; init; }
}
