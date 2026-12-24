namespace FarmasilApp.Modelo.Comun;

/// <summary>
/// Por qué cambió el stock de una remesa (DEC-138, <c>TBL_MOVIMIENTOS_LOTE.tipo</c>). El nombre de cada valor es el literal
/// que guarda la base, sin tilde (DEC-031).
/// </summary>
public enum TipoMovimientoLote
{
    /// <summary>Entra mercadería: la remesa se registra o se le suma una entrega.</summary>
    Ingreso,
    Venta,

    /// <summary>Vuelven unidades al corregir o eliminar una venta.</summary>
    Restitucion,

    /// <summary>Salen al completar una orden de devolución al proveedor.</summary>
    Devolucion,

    /// <summary>Alguien corrige las existencias en la ficha de la remesa.</summary>
    Ajuste,
    Baja,
}
