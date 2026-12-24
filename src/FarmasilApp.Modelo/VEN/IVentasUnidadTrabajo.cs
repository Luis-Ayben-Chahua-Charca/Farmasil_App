namespace FarmasilApp.Modelo.VEN;

/// <summary>
/// Operaciones de VEN que comparten una única transacción SQL con <c>ILotes.Descontar</c> y <c>ILotes.Restituir</c>
/// (ESP-0001, VP-01; ESP-0003, ESP-0004).
/// </summary>
public interface IVentasUnidadTrabajo
{
    /// <summary>Graba la cabecera y sus líneas, y devuelve el <c>id_venta</c> generado.</summary>
    int Registrar(NuevaVenta venta);

    /// <summary>
    /// Lee la venta y la reserva hasta el final de la transacción, para que no cambie entre esta lectura y la escritura.
    /// Devuelve <c>null</c> si ya no existe. Se llama antes que <see cref="Comprobantes"/> (DEC-118).
    /// </summary>
    VentaGuardada? LeerParaCambiar(int idVenta);

    /// <summary>
    /// Comprobantes de la venta (H1). Hasta que termine la transacción no se le puede emitir uno nuevo, y si hay uno a
    /// medio emitir, espera a que se confirme o se revierta (DEC-118).
    /// </summary>
    ComprobantesDeVenta Comprobantes(int idVenta);

    /// <summary>
    /// Guarda el monto y el método de pago, y deja en el detalle exactamente estas líneas. La línea de una remesa y
    /// presentación que sigue en la venta conserva su precio, sus unidades por presentación y su costo. La fecha y el usuario de la venta no cambian.
    /// </summary>
    void Actualizar(int idVenta, decimal montoTotal, int idMetodoPago, IReadOnlyList<LineaVenta> lineas);

    /// <summary>Elimina el detalle y después la cabecera: las claves foráneas son NO ACTION (ESP-0004).</summary>
    void Eliminar(int idVenta);
}
