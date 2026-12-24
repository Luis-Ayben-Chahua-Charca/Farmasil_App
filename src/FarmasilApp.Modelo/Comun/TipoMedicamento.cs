namespace FarmasilApp.Modelo.Comun;

/// <summary>
/// Si el producto de una remesa o de un código de barras es genérico o comercial (DEC-137, <c>tipo_medicamento</c>). El
/// nombre de cada valor es el literal que guarda la base, sin tilde (DEC-031).
/// </summary>
public enum TipoMedicamento
{
    Generico,
    Comercial,
}
