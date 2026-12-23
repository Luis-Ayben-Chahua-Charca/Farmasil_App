using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.REA;

/// <summary>
/// Regla única del reabastecimiento: compara el stock vendible de un medicamento, no el físico, con su stock mínimo
/// (DEC-040). La usan la pantalla, el contrato <see cref="IReabastecimiento"/> y la generación automática.
/// </summary>
public static class ReglaReabastecimiento
{
    /// <summary>RNF-0010, proceso 2: el medicamento entra en la lista si su stock vendible es inferior al mínimo.</summary>
    public static bool EstaBajoElMinimo(int stockMinimo, int stockVendible) => stockVendible < stockMinimo;

    /// <summary>
    /// RNF-0010, proceso 2: prioridad que pone la generación automática, 'Urgente' si no queda nada para vender (DEC-141).
    /// </summary>
    public static Prioridad PrioridadAutomatica(int stockVendible) =>
        stockVendible == 0 ? Prioridad.Urgente : Prioridad.Normal;

    /// <summary>MAX(stock mínimo − stock vendible, 0) (ESP-0045 a ESP-0047, PEN-033).</summary>
    public static int CantidadSugerida(int stockMinimo, int stockVendible) => Math.Max(stockMinimo - stockVendible, 0);
}
