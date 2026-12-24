namespace FarmasilApp.Modelo.REA;

/// <summary>Textos de Reabastecimiento. Los de éxito y el de confirmación son los literales de ESP-0045 a ESP-0048.</summary>
public static class MensajesReabastecimiento
{
    public const string Titulo = "Gestión de reabastecimiento";

    public const string ItemAgregado = "Ítem agregado a la lista de reabastecimiento";
    public const string ItemActualizado = "Ítem actualizado correctamente";
    public const string ConfirmarEliminacion = "¿Está seguro de quitar este ítem de la lista de reabastecimiento?";
    public const string ItemEliminado = "Ítem eliminado correctamente";

    public const string SeleccioneMedicamento = "Seleccione un medicamento.";
    public const string MedicamentoNoDisponible = "El medicamento seleccionado ya no está disponible en el inventario.";
    public const string PrioridadInvalida = "La prioridad debe ser Normal o Urgente.";
    public const string YaFigura = "El medicamento ya figura en la lista de reabastecimiento.";
    public const string SeleccioneItem = "Seleccione un ítem de la lista.";
    public const string ItemInexistente = "El ítem ya no está en la lista de reabastecimiento.";
    public const string AccesoDenegado = "Su rol no permite gestionar la lista de reabastecimiento.";

    public const string SinResultados = "No se encontraron medicamentos en la lista de reabastecimiento.";
    public const string ErrorConsulta = "No se pudo consultar la lista de reabastecimiento. Inténtelo nuevamente.";
    public const string ErrorOperacion = "No se pudo completar la operación. Inténtelo nuevamente.";
}
