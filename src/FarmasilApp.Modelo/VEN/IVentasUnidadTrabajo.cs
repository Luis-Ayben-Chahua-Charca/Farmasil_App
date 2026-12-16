namespace FarmasilApp.Modelo.VEN;

/// <summary>
/// Escrituras de VEN que comparten una única transacción SQL con <c>ILotes.Descontar</c> (ESP-0001, VP-01).
/// </summary>
public interface IVentasUnidadTrabajo
{
    /// <summary>Graba la cabecera y sus líneas, y devuelve el <c>id_venta</c> generado.</summary>
    int Registrar(NuevaVenta venta);
}
