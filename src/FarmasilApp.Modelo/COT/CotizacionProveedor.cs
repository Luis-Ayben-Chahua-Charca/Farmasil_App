namespace FarmasilApp.Modelo.COT;

/// <summary>Una fila de <c>TBL_COTIZACIONES_PROVEEDOR</c>.</summary>
public sealed record CotizacionProveedor(
    int IdCotizacion,
    int IdProducto,
    int IdProveedor,
    decimal Precio,
    DateOnly Fecha,
    string? Promocion);

/// <summary>Cotización del historial con los nombres que se muestran (ESP-0050).</summary>
public sealed record CotizacionConsulta(
    int IdCotizacion,
    int IdProducto,
    int IdProveedor,
    string NombreMedicamento,
    string NombreProveedor,
    decimal Precio,
    DateOnly Fecha,
    string? Promocion);
