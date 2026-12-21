namespace FarmasilApp.Modelo.RES;

/// <summary>
/// Interfaz provista por Restricciones de Venta. La usa Ventas al agregar una línea (ESP-0001).
/// Firma formal: matriz de interfaces, sección 5 bis (DEC-069).
/// </summary>
public interface IRestricciones
{
    /// <summary>
    /// Todas las restricciones con estado 'Activo' del medicamento, con su tipo y su motivo.
    /// Ventas decide: pide confirmar las bloqueantes y solo muestra las informativas (DEC-131).
    /// La lista está vacía si el medicamento no tiene restricciones activas.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">El identificador no es positivo.</exception>
    IReadOnlyList<RestriccionDto> RestriccionesActivas(int idProducto);
}
