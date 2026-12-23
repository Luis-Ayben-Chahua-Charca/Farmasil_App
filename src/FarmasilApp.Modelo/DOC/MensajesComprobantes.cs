using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.DOC;

/// <summary>Mensajes compartidos de DOC (ESP-0009, ESP-0010 y ESP-0012; DEC-072, DEC-079, DEC-139).</summary>
public static class MensajesComprobantes
{
    /// <summary>Título de las ventanas de mensaje del módulo.</summary>
    public const string Titulo = "Notas de venta";

    public const string NumeroDemasiadoLargo = "El número de la nota no puede superar 20 caracteres.";
    public const string FechaInvalida = "Ingrese una fecha de emisión válida.";
    /// <summary>Motivo de los botones deshabilitados para la Técnica, el mismo de todos los módulos (DEC-075).</summary>
    public const string SoloAdministrador = MensajesPermisos.SoloAdministrador;
    public const string IndicacionInicial = "Seleccione los filtros y presione Consultar. También puede consultar sin filtros.";
    public const string SinResultados = "No se encontraron notas de venta con los filtros indicados.";
    public const string CantidadEncontrada = "Se encontraron {0} nota(s) de venta.";
    public const string ErrorConsulta = "No se pudo realizar la consulta. Verifique la conexión con DB_FARMASIL.";

    public const string ErrorConsultaVentasPendientes = "No se pudieron cargar las ventas pendientes. Verifique la conexión con DB_FARMASIL.";

    public const string CargandoVentasPendientes = "Cargando ventas pendientes…";
    public const string SinVentasPendientes = "No hay ventas pendientes de nota.";
    public const string VentasPendientesNoCargadas = "No se pudieron cargar las ventas pendientes.";

    /// <summary>Va siempre a la vista en la vista previa y en el PDF (DEC-139).</summary>
    public const string SinValidez = "No es comprobante de pago. Sin validez tributaria.";

    // Generación (ESP-0009).
    public const string SeleccioneVenta = "Seleccione una venta pendiente.";
    public const string VentaYaEmitida = "La venta seleccionada ya tiene una nota de venta vigente.";
    public const string VentaNoEncontrada = "La venta seleccionada no existe.";
    public const string RegistroCorrecto = "Nota de venta generada correctamente";
    public const string ErrorRegistro = "No se pudo generar la nota de venta. Verifique la conexión con DB_FARMASIL.";

    // Anulación (ESP-0012).
    public const string ComprobanteNoEncontrado = "No se encontró la nota de venta seleccionada.";
    public const string ComprobanteNoEmitido = "La nota de venta ya está anulada.";
    public const string AnulacionCorrecta = "Nota de venta anulada correctamente.";
    public const string ConfirmarAnulacion = "¿Está seguro de anular esta nota de venta? Se conservará con estado Anulado.";
    public const string ErrorAnulacion = "No se pudo anular la nota de venta. Verifique la conexión con DB_FARMASIL.";

    // PDF (ESP-0010).
    public const string SeleccioneNota = "Seleccione una nota de venta.";
    public const string AnuladaNoSeDescarga = "La nota de venta está anulada y no se puede descargar.";
    public const string DescargaCorrecta = "Se guardó «{0}» en Documentos/FarmasilApp/PDF.";
    public const string ErrorPdf = "No se pudo guardar la nota en PDF. Si el archivo está abierto, ciérrelo e inténtelo de nuevo.";
    public const string ErrorCarpeta = "No se pudo abrir la carpeta Documentos/FarmasilApp/PDF.";
}
