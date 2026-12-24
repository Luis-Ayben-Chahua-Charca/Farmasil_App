namespace FarmasilApp.Modelo.Comun;

/// <summary>
/// Prioridad de un ítem de la lista de reabastecimiento (VL-03, TBL_LISTA_REABASTECIMIENTO.prioridad).
/// Dos niveles, confirmados por la dueña en la primera visita (PEN-033, DEC-141).
/// </summary>
public enum Prioridad
{
    Normal,
    Urgente,
}
