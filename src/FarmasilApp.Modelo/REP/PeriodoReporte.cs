namespace FarmasilApp.Modelo.REP;

/// <summary>Opciones de <c>REP-CMB-PERIODO</c> (DEC-124).</summary>
public enum PeriodoReporte
{
    Hoy,
    UltimosSieteDias,
    EsteMes,
    MesAnterior,
    EsteAnio,
    Personalizado,
}

public static class IntervalosReporte
{
    /// <summary>
    /// Primer y último día del período. El mes y el año en curso terminan hoy: los días que faltan aún no tienen ventas.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">«Personalizado» no tiene un intervalo propio.</exception>
    public static (DateOnly Desde, DateOnly Hasta) De(PeriodoReporte periodo, DateOnly hoy)
    {
        var inicioDeMes = new DateOnly(hoy.Year, hoy.Month, 1);
        return periodo switch
        {
            PeriodoReporte.Hoy => (hoy, hoy),
            PeriodoReporte.UltimosSieteDias => (hoy.AddDays(-6), hoy),
            PeriodoReporte.EsteMes => (inicioDeMes, hoy),
            PeriodoReporte.MesAnterior => (inicioDeMes.AddMonths(-1), inicioDeMes.AddDays(-1)),
            PeriodoReporte.EsteAnio => (new DateOnly(hoy.Year, 1, 1), hoy),
            _ => throw new ArgumentOutOfRangeException(nameof(periodo), periodo, "El período no tiene un intervalo fijo."),
        };
    }
}
