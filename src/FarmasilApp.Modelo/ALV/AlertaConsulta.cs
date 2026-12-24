namespace FarmasilApp.Modelo.ALV;

/// <summary>Fila consolidada de ESP-0013: remesa próxima a vencer, retiro abierto o retiro cerrado.</summary>
public sealed record AlertaConsulta
{
    public int IdLote { get; init; }
    public int? IdRetiro { get; init; }
    public string? AlertaDigemid { get; init; }
    public string Medicamento { get; init; } = string.Empty;
    public string NumeroLote { get; init; } = string.Empty;

    /// <summary>Marca o laboratorio de la remesa; nula si es un genérico sin marca (DEC-137).</summary>
    public string? Marca { get; init; }
    public DateOnly FechaVencimiento { get; init; }
    public bool? EsLoteDefectuoso { get; init; }
    public string Origen { get; init; } = string.Empty;

    /// <summary>Cuándo se cerró la alerta; nula si sigue abierta (DEC-138).</summary>
    public DateOnly? FechaCierre { get; init; }

    public int? IdUsuarioCierre { get; init; }

    /// <summary>Nombre de quien la cerró; vacío si sigue abierta.</summary>
    public string CerradaPor { get; init; } = string.Empty;
}
