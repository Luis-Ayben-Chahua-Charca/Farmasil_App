using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.INV;

/// <summary>
/// Acción terapéutica que administra Inventario (TBL_ACCIONES_TERAPEUTICAS, DEC-136). No sale del módulo: los contratos
/// llevan solo los nombres.
/// </summary>
public sealed class AccionTerapeuticaDto
{
    public int IdAccion { get; init; }

    public string Nombre { get; init; } = string.Empty;

    public EstadoRegistro Estado { get; init; }

    /// <summary>Cuántos medicamentos la tienen. Solo lo informa la consulta de acciones (ESP-0054).</summary>
    public int Medicamentos { get; init; }
}
