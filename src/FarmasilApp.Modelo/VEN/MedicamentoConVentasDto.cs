namespace FarmasilApp.Modelo.VEN;

/// <summary>
/// Opción de <c>VEN-CMB-PRODUCTO-VENTA</c>: un medicamento que tiene alguna venta registrada (ESP-0002, DEC-110).
/// </summary>
public sealed record MedicamentoConVentasDto(
    int IdProducto,
    string Nombre);
