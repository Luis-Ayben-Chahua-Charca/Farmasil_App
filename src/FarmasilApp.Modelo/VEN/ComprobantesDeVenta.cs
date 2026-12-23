namespace FarmasilApp.Modelo.VEN;

/// <summary>
/// Notas de venta de una venta (TBL_COMPROBANTES_TRIBUTARIOS), lo único que Ventas lee de ellos (lectura H1, DEC-055): con una 'Emitido' la
/// venta no se actualiza (ESP-0003) y con cualquiera no se elimina (ESP-0004, DEC-013).
/// </summary>
public enum ComprobantesDeVenta
{
    Ninguno,
    SoloAnulados,
    Emitido,
}
