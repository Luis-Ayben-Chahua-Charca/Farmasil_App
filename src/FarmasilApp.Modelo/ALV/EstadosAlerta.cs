namespace FarmasilApp.Modelo.ALV;

/// <summary>Valores de <c>ALV-CMB-FILTRO-ESTADO-VENCIMIENTO</c> (ESP-0013, DEC-138).</summary>
public static class EstadosAlerta
{
    /// <summary>Las remesas por vencer y los retiros abiertos. Es el valor inicial.</summary>
    public const string Vigentes = "Vigentes";

    public const string PorVencer = "Por vencer";

    /// <summary>Solo los retiros abiertos.</summary>
    public const string Retirados = "Retirados";

    /// <summary>Los retiros cerrados, de solo lectura.</summary>
    public const string Cerrados = "Cerrados";

    public static IReadOnlyList<string> Todos { get; } = [Vigentes, PorVencer, Retirados, Cerrados];
}
