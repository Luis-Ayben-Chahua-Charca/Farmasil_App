namespace FarmasilApp.Modelo.RES;

public static class MensajesRES
{
    public const string Titulo = "Gestión de restricciones de venta";
    public const string RestriccionRegistrada = "Restricción registrada correctamente";
    public const string RestriccionActualizada = "Restricción actualizada correctamente";
    public const string ConfirmarDesactivacion =
        "¿Está seguro de desactivar esta restricción? El medicamento dejará de mostrar la advertencia durante la venta.";
    public const string RestriccionDesactivada = "Restricción desactivada correctamente";

    public const string MedicamentoInvalido = "El medicamento seleccionado no existe en el inventario.";
    public const string TipoInvalido = "El tipo de restricción debe ser Informativa o Bloqueante.";
    public const string CondicionVacia = "La condición del cliente es obligatoria.";
    public const string CondicionDemasiadoLarga = "La condición del cliente no puede exceder los 50 caracteres.";
    public const string MotivoVacio = "El motivo de advertencia es obligatorio.";
    public const string EstadoInvalido = "El estado debe ser Activo o Inactivo.";
    public const string SeleccioneParaActualizar = "Seleccione una restricción para actualizar.";
    public const string SeleccioneParaDesactivar = "Seleccione una restricción para desactivar.";
    public const string AccesoDenegado = "Su rol no permite gestionar restricciones de venta.";

    public const string SinResultados = "No se encontraron restricciones.";
    public const string ErrorConsulta = "No se pudieron consultar las restricciones. Inténtelo nuevamente.";
    public const string ErrorOperacion = "No se pudo completar la operación. Inténtelo nuevamente.";
}
