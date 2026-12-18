using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.REA;

/// <summary>
/// Acceso a TBL_LISTA_REABASTECIMIENTO, la única tabla que escribe Reabastecimiento, y a la vista de solo lectura
/// VW_STOCK_VENDIBLE, que es de Lotes (DEC-055, lectura H2; DEC-056).
/// </summary>
public interface IReabastecimientoRepositorio
{
    /// <summary>Todos los ítems de la lista, por identificador de medicamento.</summary>
    IReadOnlyList<ItemReabastecimientoRegistro> Consultar();

    /// <summary>
    /// Stock vendible por identificador de medicamento. El medicamento sin remesas vendibles no figura: quien consulta
    /// lo trata como 0 (DEC-058).
    /// </summary>
    IReadOnlyDictionary<int, int> StockVendible();

    /// <summary>
    /// Agrega un ítem. Devuelve <c>false</c>, sin cambiar nada, si el medicamento ya figura en la lista: lo decide la
    /// restricción de unicidad, porque la pantalla y la generación automática pueden coincidir (DEC-020).
    /// </summary>
    bool Agregar(int idProducto, OrigenReabastecimiento origen, Prioridad prioridad, DateOnly fechaInclusion);

    /// <summary>Cambia solo la prioridad. Devuelve <c>false</c> si el ítem ya no existe.</summary>
    bool ActualizarPrioridad(int idReabastecimiento, Prioridad prioridad);

    /// <summary>Elimina el ítem. Devuelve <c>false</c> si ya no existía.</summary>
    bool Eliminar(int idReabastecimiento);
}
