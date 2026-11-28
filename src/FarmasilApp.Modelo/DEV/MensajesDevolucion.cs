namespace FarmasilApp.Modelo.DEV;

/// <summary>
/// Mensajes funcionales del módulo DEV (ESP-0025 a ESP-0028).
/// Los textos definidos explícitamente por las especificaciones se conservan literales (DEC-072).
/// </summary>
public static class MensajesDevolucion
{
    public const string Titulo = "Gestión de Devoluciones";

    /// <summary>ESP-0025.</summary>
    public const string OrdenRegistrada = "Orden de devolución registrada correctamente";

    /// <summary>ESP-0027.</summary>
    public const string OrdenActualizada = "Orden de devolución actualizada correctamente";

    /// <summary>ESP-0028.</summary>
    public const string OrdenEliminada = "Orden de devolución eliminada correctamente";

    /// <summary>ESP-0028 (DEV-TXT-MSJ).</summary>
    public const string ConfirmarEliminacion = "¿Está seguro de que desea eliminar la orden?";

    /// <summary>ESP-0027.</summary>
    public const string OrdenYaDespachada = "La orden ya fue despachada y no admite modificación";

    /// <summary>ESP-0028.</summary>
    public const string OrdenCompletadaNoEliminable = "La mercancía fue despachada. La orden debe conservarse";

    public const string OrdenObligatoria = "Seleccione una orden de devolución.";

    public const string ProveedorObligatorio = "Seleccione un proveedor.";

    public const string ProveedorNoExiste = "El proveedor seleccionado no existe o está inactivo.";

    public const string RemesaObligatoria = "Seleccione una remesa.";

    public const string RemesaDeOtroProveedor = "La remesa seleccionada no pertenece al proveedor de la orden.";

    public const string EstadoRemesaNoAdmitido =
        "La remesa debe estar en estado Disponible o Bloqueado por devolucion.";

    public const string CantidadInvalida = "La cantidad a devolver debe ser un entero mayor que cero.";

    public const string RemesaDuplicada = "Cada remesa solo puede figurar una vez en el detalle de la orden.";

    public const string DetalleObligatorio = "Debe agregar al menos una línea al detalle de la orden.";

    public const string MotivoInvalido =
        "El motivo de devolución debe ser 'Por Vencimiento' o 'Por Depuracion de Error'.";

    public const string ComentarioObligatorio =
        "El comentario es obligatorio cuando el motivo es Por Depuracion de Error.";

    public const string EstadoOrdenInvalido =
        "El estado de la orden debe ser Pendiente o Completada.";

    public const string ErrorConsulta = "No se pudo consultar las órdenes de devolución. Inténtelo nuevamente.";

    public const string ErrorOperacion = "No se pudo completar la operación. Inténtelo nuevamente.";

    /// <summary>ESP-0027: validación de stock antes de descontar al completar.</summary>
    public static string StockInsuficienteParaCompletar(string numeroLote) =>
        $"La remesa {numeroLote} ya no tiene stock suficiente para completar la orden. Ajuste el detalle";

    public static string StockInsuficienteParaLinea(string numeroLote, int stockDisponible) =>
        $"La cantidad acumulada para la remesa {numeroLote} supera las existencias disponibles ({stockDisponible}).";
}
