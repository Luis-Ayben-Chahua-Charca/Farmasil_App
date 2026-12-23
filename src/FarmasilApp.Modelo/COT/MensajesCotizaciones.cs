namespace FarmasilApp.Modelo.COT;

public static class MensajesCotizaciones
{
    public const string Titulo = "Cotizaciones";

    public const string CotizacionRegistrada = "Cotización registrada correctamente";
    public const string CotizacionActualizada = "Cotización actualizada correctamente";
    public const string ConfirmarEliminacion =
        "¿Está seguro de eliminar esta cotización? Se perderá del historial de precios de este proveedor.";
    public const string CotizacionEliminada = "Cotización eliminada correctamente";
    public const string ArchivoGenerado = "Archivo generado: {0}. Se guardó en Documentos/FarmasilApp/{1}.";

    public const string SeleccioneMedicamento = "Seleccione un medicamento.";
    public const string MedicamentoInexistente = "El medicamento seleccionado ya no está en el inventario.";
    public const string SeleccioneProveedor = "Seleccione un proveedor.";
    public const string ProveedorNoActivo = "El proveedor seleccionado ya no está activo.";
    public const string PrecioInvalido =
        "El precio debe ser un número mayor o igual que cero, con dos decimales como máximo.";
    public const string SeleccioneFecha = "Indique la fecha de la cotización.";
    public const string FechaFutura = "La fecha de la cotización no puede ser posterior a hoy.";
    public const string SeleccioneCotizacion = "Seleccione una cotización del historial.";
    public const string CotizacionInexistente = "La cotización ya no está registrada.";
    public const string SeleccioneProveedorExportar = "Seleccione el proveedor del archivo.";
    public const string SinItemsParaExportar =
        "No hay medicamentos de la lista de reabastecimiento asignados a ese proveedor en la comparativa.";
    public const string SinItemsDeNingunProveedor =
        "No hay medicamentos de la lista de reabastecimiento con proveedor elegido en la comparativa.";
    public const string AccesoDenegado = "Su rol no permite gestionar las cotizaciones.";

    public const string ErrorConsulta = "No se pudieron consultar las cotizaciones. Inténtelo nuevamente.";
    public const string ErrorOperacion = "No se pudo completar la operación. Inténtelo nuevamente.";
    public const string ErrorExportacion = "No se pudo generar el archivo. Inténtelo nuevamente.";
}
