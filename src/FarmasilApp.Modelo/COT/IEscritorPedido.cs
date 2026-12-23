namespace FarmasilApp.Modelo.COT;

/// <summary>Escribe el PDF del pedido a proveedores (ESP-0050, DEC-142).</summary>
public interface IEscritorPedido
{
    void Escribir(ContenidoPedido contenido, Stream destino);
}

/// <summary>Lo que lleva el PDF; el CSV sale de los mismos ítems.</summary>
/// <param name="Items">Ordenados por proveedor y medicamento.</param>
/// <param name="TodosLosProveedores">
/// Se eligió «Todos»: el documento lleva los precios de todos y se avisa que es de uso interno.
/// </param>
public sealed record ContenidoPedido(
    IReadOnlyList<ItemExportado> Items, bool TodosLosProveedores, DateTime FechaGeneracion);
