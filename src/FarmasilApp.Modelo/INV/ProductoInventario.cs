namespace FarmasilApp.Modelo.INV;

/// <summary>
/// Producto mostrado y seleccionado en Inventario.
/// El stock físico se obtiene de VW_STOCK_FISICO.
/// </summary>
public sealed class ProductoInventario
{
    public int IdProducto { get; init; }

    public string Nombre { get; init; } = string.Empty;

    /// <summary>Acciones terapéuticas por nombre, también las inactivas que conserva (DEC-136).</summary>
    public IReadOnlyList<AccionTerapeuticaDto> AccionesTerapeuticas { get; init; } = Array.Empty<AccionTerapeuticaDto>();

    public IReadOnlyList<string> NombresDeAcciones => AccionesTerapeuticas.Select(accion => accion.Nombre).ToArray();

    public string EstadoProducto { get; init; } = string.Empty;

    public int IdProveedor { get; init; }

    public int StockMinimo { get; init; }

    public int StockFisico { get; init; }
}
