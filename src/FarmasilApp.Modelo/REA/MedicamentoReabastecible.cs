namespace FarmasilApp.Modelo.REA;

/// <summary>Medicamento 'Disponible' que ofrece <c>REA-CMB-PRODUCTO</c>, con la cantidad que se sugiere pedir (ESP-0045).</summary>
public sealed class MedicamentoReabastecible
{
    public int IdProducto { get; init; }

    public string Nombre { get; init; } = string.Empty;

    public int CantidadSugerida { get; init; }
}
