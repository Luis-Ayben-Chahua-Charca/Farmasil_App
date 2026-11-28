using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.RES;

public sealed class RestriccionConsulta
{
    public int IdRestriccion { get; init; }

    public int IdProducto { get; init; }

    public string NombreMedicamento { get; init; } = string.Empty;

    public string CondicionCliente { get; init; } = string.Empty;

    public TipoRestriccion Tipo { get; init; }

    public string MotivoAdvertencia { get; init; } = string.Empty;

    public string Estado { get; init; } = string.Empty;
}
