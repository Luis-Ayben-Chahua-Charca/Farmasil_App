namespace FarmasilApp.Modelo.VEN;

/// <summary>
/// Textos de la pantalla de venta (ESP-0001) y de su consulta (ESP-0002). Son constantes públicas para que la VistaModelo y las pruebas usen
/// exactamente el mismo texto (DEC-072).
/// </summary>
/// <remarks>
/// Los textos con referencia a la ESP son literales de la especificación y no se cambian sin cambiarla. Los demás no los
/// fija ninguna especificación y se listan en la descripción del PR del #89 para su aprobación.
/// </remarks>
public static class MensajesVentas
{
    public const string Titulo = "Venta";

    /// <summary>ESP-0001, remesa con <c>fecha_vencimiento</c> hasta la fecha de la venta.</summary>
    public const string RemesaVencida = "La remesa está vencida y no puede venderse";

    /// <summary>ESP-0001, remesa con <c>estado_lote</c> distinto de 'Disponible'.</summary>
    public const string RemesaConAlerta = "La remesa tiene una alerta activa y no puede venderse";

    /// <summary>La remesa dejó de existir entre que se mostró y se agregó. Texto no fijado por la ESP.</summary>
    public const string RemesaNoDisponible = "La remesa ya no está disponible para la venta.";

    /// <summary>ESP-0001: <c>VALIDAR cantidad = ENTERO &gt; 0</c>. Texto no fijado por la ESP.</summary>
    public const string CantidadInvalida = "Ingrese una cantidad entera mayor que cero.";

    /// <summary>ESP-0001: <c>VALIDAR cantidadTotal &lt;= lote.stock_actual</c>. Texto no fijado; {0} es el stock de la remesa.</summary>
    public const string StockInsuficiente = "La cantidad supera el stock de la remesa ({0} unidades).";

    /// <summary>Se intentó agregar sin elegir un medicamento. Texto no fijado por la ESP.</summary>
    public const string SinMedicamento = "Seleccione un medicamento del catálogo.";

    /// <summary>Se intentó agregar sin remesa. Texto no fijado por la ESP.</summary>
    public const string SinRemesa = "No hay una remesa vendible para este medicamento.";

    /// <summary>Sesión sin rol de venta (RNF-0006, condición 3). Texto no fijado por la ESP.</summary>
    public const string AccesoDenegado = "Su sesión no permite registrar ventas.";

    /// <summary>ESP-0001, venta guardada.</summary>
    public const string VentaRegistrada = "Venta registrada correctamente";

    /// <summary>ESP-0001: <c>VALIDAR detalle &lt;&gt; VACIA</c>. Texto no fijado por la ESP.</summary>
    public const string SinDetalle = "Agregue al menos un producto a la venta.";

    /// <summary>ESP-0001: <c>VALIDAR metodoPago</c>. Texto no fijado por la ESP.</summary>
    public const string SinMetodoPago = "Seleccione un método de pago.";

    /// <summary>El método elegido se desactivó mientras se armaba la venta. Texto no fijado por la ESP.</summary>
    public const string MetodoPagoInactivo = "El método de pago ya no está activo. Seleccione otro.";

    /// <summary>Error técnico al registrar la venta: no se guardó nada y el detalle se conserva (VP-01). Texto no fijado por la ESP.</summary>
    public const string ErrorRegistro = "No se pudo registrar la venta. Inténtelo nuevamente.";

    /// <summary>ESP-0001, remesa que dejó de ser vendible o sin stock suficiente al confirmar (DEC-108).</summary>
    public static string RemesaYaNoDisponible(string numeroLote) =>
        $"La remesa {numeroLote} ya no está disponible para la venta. Retire la línea";

    /// <summary>Error técnico al cargar el catálogo o las remesas. Texto no fijado por la ESP.</summary>
    public const string ErrorCarga = "No se pudo cargar la información de venta. Inténtelo nuevamente.";

    /// <summary>Error técnico al agregar una línea. Texto no fijado por la ESP.</summary>
    public const string ErrorOperacion = "No se pudo completar la operación. Inténtelo nuevamente.";

    /// <summary>ESP-0002: <c>VALIDAR fecha</c>. Texto no fijado por la ESP.</summary>
    public const string SinFechaConsulta = "Seleccione la fecha de las ventas que desea consultar.";

    /// <summary>ESP-0002, consulta sin resultados. Texto no fijado por la ESP.</summary>
    public const string SinVentas = "No se encontraron ventas con los filtros indicados.";

    /// <summary>ESP-0002, consulta con resultados. Texto no fijado; {0} es la cantidad de ventas.</summary>
    public const string VentasEncontradas = "Se encontraron {0} venta(s).";

    /// <summary>Error técnico al consultar las ventas registradas. Texto no fijado por la ESP.</summary>
    public const string ErrorConsulta = "No se pudo consultar las ventas. Inténtelo nuevamente.";
}
