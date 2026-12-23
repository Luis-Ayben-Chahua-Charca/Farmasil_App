using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.INV;

/// <summary>
/// Código de barras registrado (TBL_CODIGOS_BARRAS, DEC-137): identifica un solo medicamento, tipo y marca, y no cambia con
/// el lote.
/// </summary>
public sealed class CodigoBarrasDto
{
    public string Codigo { get; init; } = string.Empty;

    public int IdProducto { get; init; }

    public string NombreMedicamento { get; init; } = string.Empty;

    public TipoMedicamento Tipo { get; init; }

    /// <summary>Marca o laboratorio; nula si es un genérico sin marca.</summary>
    public string? Marca { get; init; }
}
