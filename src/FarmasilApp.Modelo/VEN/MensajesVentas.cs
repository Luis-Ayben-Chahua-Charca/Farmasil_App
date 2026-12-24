using FarmasilApp.Modelo.RES;

namespace FarmasilApp.Modelo.VEN;

/// <summary>
/// Textos de la pantalla de venta (ESP-0001), de la consulta (ESP-0002), la actualización (ESP-0003) y la eliminación (ESP-0004) de las ventas registradas. Son constantes públicas para que la VistaModelo y las pruebas usen
/// exactamente el mismo texto (DEC-072).
/// </summary>
/// <remarks>
/// Los textos con referencia a la ESP son literales de la especificación y no se cambian sin cambiarla. Los demás no los
/// fija ninguna especificación y se listan, para su aprobación, en la descripción del PR que los agrega (#89, #111).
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

    /// <summary>Se intentó agregar sin presentación (DEC-135). Texto no fijado por la ESP.</summary>
    public const string SinPresentacion = "Seleccione si se vende por unidad, blíster o caja.";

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

    /// <summary>ESP-0001, título de <c>VEN-MDL-CONFIRMAR-RESTRICCION</c> (DEC-131).</summary>
    public const string TituloRestriccion = "Restricción de venta";

    /// <summary>ESP-0001, <c>VEN-TXT-MSJ</c> de <c>VEN-MDL-CONFIRMAR-RESTRICCION</c>: la condición y el motivo de cada
    /// restricción 'Bloqueante' activa del medicamento (DEC-131).</summary>
    public static string ConfirmarRestricciones(string medicamento, IEnumerable<RestriccionDto> restricciones)
    {
        ArgumentNullException.ThrowIfNull(restricciones);

        return string.Join(
            Environment.NewLine + Environment.NewLine,
            restricciones
                .Select(r => $"{r.CondicionCliente}: {r.MotivoAdvertencia}")
                .Prepend(medicamento)
                .Append("Agregue el producto solo si el cliente no presenta esta condición."));
    }

    /// <summary>ESP-0001, se activó otra restricción 'Bloqueante' mientras se confirmaba la línea (DEC-131).</summary>
    public static string RestriccionNueva(string medicamento) =>
        $"{medicamento} tiene una restricción de venta sin confirmar. Presione de nuevo «Agregar producto»";

    /// <summary>ESP-0001 y ESP-0003, restricción 'Bloqueante' no confirmada al guardar la venta (DEC-131).</summary>
    public static string RestriccionSinConfirmar(string medicamento) =>
        $"{medicamento} tiene una restricción de venta sin confirmar. Retire la línea y agréguela de nuevo para confirmarla";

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

    /// <summary>ESP-0001, medicamento descontinuado. En el alta no se llega a ofrecer; al actualizar, sí (DEC-118).</summary>
    public const string MedicamentoDescontinuado = "El medicamento está descontinuado";

    /// <summary>ESP-0003, venta con una nota de venta vigente ('Emitido').</summary>
    public const string ComprobanteEmitido =
        "La venta tiene una nota de venta vigente. Anule la nota antes de modificar la venta";

    /// <summary>ESP-0003, venta actualizada.</summary>
    public const string VentaActualizada = "Venta actualizada correctamente";

    /// <summary>ESP-0003: no se empieza a actualizar si la venta en curso tiene líneas (DEC-118).</summary>
    public const string VentaEnCursoConLineas =
        "Hay una venta en curso con productos. Regístrela o quite sus líneas antes de actualizar otra venta.";

    /// <summary>ESP-0003: <c>VALIDAR detalleNuevo &lt;&gt; VACIA</c>. Texto no fijado por la ESP.</summary>
    public const string SinDetalleActualizacion =
        "La venta debe conservar al menos un producto. Si desea quitarla completa, use «Eliminar venta».";

    /// <summary>Otra operación cambió o eliminó la venta después de cargarla: no se guarda nada (DEC-118).</summary>
    public const string VentaCambiada = "La venta cambió o ya no existe. Consúltela nuevamente.";

    /// <summary>Opción de <c>VEN-CMB-METODO-PAGO</c> cuando el método de la venta ya está 'Inactivo' (DEC-118).</summary>
    public const string MetodoPagoOriginalInactivo = "Método actual (inactivo)";

    /// <summary><c>VEN-LBL-VENTA-EN-EDICION</c>; {0} es el código visible de la venta (DEC-118).</summary>
    public const string VentaEnEdicion = "Actualizando la venta {0}";

    /// <summary>Por qué no se puede actualizar ni eliminar otra venta mientras se edita una (DEC-118).</summary>
    public const string EdicionEnCurso = "Guarde o descarte primero la actualización en curso.";

    /// <summary>Error técnico al cargar o guardar la actualización. Texto no fijado por la ESP.</summary>
    public const string ErrorActualizacion = "No se pudo actualizar la venta. Inténtelo nuevamente.";

    /// <summary>ESP-0004, venta con alguna nota de venta, aunque esté 'Anulado' (DEC-013).</summary>
    public const string ComprobanteAsociado =
        "La venta tiene una nota de venta asociada, vigente o anulada, y no puede eliminarse. Si requiere corrección, anule la nota y actualice la venta";

    /// <summary>ESP-0004, <c>VEN-TXT-MSJ</c>.</summary>
    public const string ConfirmarEliminacion =
        "¿Está seguro de eliminar este registro de venta? El stock de los productos será restituido.";

    /// <summary>ESP-0004, venta eliminada.</summary>
    public const string VentaEliminada = "Venta eliminada correctamente";

    /// <summary>Error técnico al eliminar. Texto no fijado por la ESP.</summary>
    public const string ErrorEliminacion = "No se pudo eliminar la venta. Inténtelo nuevamente.";
}
