namespace FarmasilApp.Modelo.INV;

/// <summary>
/// Datos editables de un producto para ESP-0005 y ESP-0007.
/// El identificador y el estado no se capturan manualmente.
/// </summary>
public sealed class ProductoEscritura
{
    public string Nombre { get; init; } = string.Empty;

    /// <summary>Acciones terapéuticas del producto, al menos una y sin repetir (DEC-136).</summary>
    public IReadOnlyCollection<int> IdsAcciones { get; init; } = Array.Empty<int>();

    public int IdProveedor { get; init; }

    public int StockMinimo { get; init; }
}
