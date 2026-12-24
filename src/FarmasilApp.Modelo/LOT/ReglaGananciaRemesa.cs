namespace FarmasilApp.Modelo.LOT;

/// <summary>
/// Regla de la etiqueta «Mayor ganancia» de Lotes (DEC-144). Solo informa: la remesa que se propone al vender la decide el
/// vencimiento (FEFO, DEC-109).
/// </summary>
public static class ReglaGananciaRemesa
{
    /// <summary>
    /// Identificadores de las remesas con mayor ganancia por unidad de cada medicamento. Compiten las vendibles que tienen
    /// costo. No se marca ninguna si compite una sola, si todas empatan o si la mayor ganancia no es mayor que cero; si
    /// empatan algunas en el máximo, se marcan todas ellas.
    /// </summary>
    /// <param name="remesas">Todas las remesas de cada medicamento, no solo las que deja ver un filtro.</param>
    public static IReadOnlySet<int> ConMayorGanancia(IEnumerable<RemesaConsulta> remesas, DateOnly hoy)
    {
        ArgumentNullException.ThrowIfNull(remesas);

        var marcadas = new HashSet<int>();

        foreach (var medicamento in remesas
            .Where(remesa => remesa.GananciaPorUnidad is not null && remesa.EsVendible(hoy))
            .GroupBy(remesa => remesa.IdProducto))
        {
            var compiten = medicamento.ToArray();
            var mayor = compiten.Max(remesa => remesa.GananciaPorUnidad);
            var mejores = compiten.Where(remesa => remesa.GananciaPorUnidad == mayor).ToArray();

            // Con una sola que compite, también es «todas empatan».
            if (mayor > 0 && mejores.Length < compiten.Length)
            {
                marcadas.UnionWith(mejores.Select(remesa => remesa.IdLote));
            }
        }

        return marcadas;
    }
}
