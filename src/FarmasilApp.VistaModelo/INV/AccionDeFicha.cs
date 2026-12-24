using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.INV;

/// <summary>Casilla de una acción terapéutica en la ficha del producto, <c>INV-CHK-ACCION-PRODUCTO</c> (DEC-136).</summary>
public sealed class AccionDeFicha : ViewModelBase
{
    private bool _marcada;

    public AccionDeFicha(AccionTerapeuticaDto accion, bool marcada)
    {
        ArgumentNullException.ThrowIfNull(accion);

        IdAccion = accion.IdAccion;
        Nombre = accion.Nombre;
        Rotulo = accion.Estado == EstadoRegistro.Activo ? accion.Nombre : $"{accion.Nombre} (inactiva)";
        _marcada = marcada;
    }

    public int IdAccion { get; }

    /// <summary>Nombre sin rótulo: por él se salta en la lista al escribir una letra.</summary>
    public string Nombre { get; }

    public string Rotulo { get; }

    public bool Marcada
    {
        get => _marcada;
        set => Establecer(ref _marcada, value);
    }
}
