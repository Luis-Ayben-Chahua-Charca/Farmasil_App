using FarmasilApp.Modelo.VEN;

namespace FarmasilApp.Modelo.REP;

/// <summary>Calcula el <see cref="ResumenVentas"/> a partir de las ventas leídas. No lee ni escribe nada.</summary>
public static class ConsolidadorVentas
{
    /// <summary>Hasta estos días, el gráfico de líneas va por día; con más, por mes (DEC-124).</summary>
    public const int MaximoDiasPorDia = 62;

    private const int MasVendidosPorPersona = 3;

    /// <param name="ventas">Las del intervalo; con <paramref name="idProducto"/>, solo las que lo incluyen.</param>
    /// <param name="nombres">Nombre de usuario de cada cuenta que vendió (DEC-123).</param>
    public static ResumenVentas Consolidar(
        IReadOnlyList<VentaDto> ventas,
        IReadOnlyDictionary<int, string> nombres,
        DateOnly desde,
        DateOnly hasta,
        int? idProducto,
        string? nombreMedicamento)
    {
        ArgumentNullException.ThrowIfNull(ventas);
        ArgumentNullException.ThrowIfNull(nombres);

        var consideradas = ventas.Select(venta => Considerar(venta, idProducto)).ToArray();
        var total = consideradas.Sum(venta => venta.Total);
        var porMes = hasta.DayNumber - desde.DayNumber + 1 > MaximoDiasPorDia;

        return new ResumenVentas(
            desde,
            hasta,
            nombreMedicamento,
            consideradas.Length,
            consideradas.SelectMany(venta => venta.Lineas).Sum(linea => linea.Unidades),
            total,
            porMes,
            PorPeriodo(consideradas, desde, hasta, porMes),
            PorPersonal(consideradas, nombres, total, desde, hasta, porMes),
            PorMedicamento(consideradas));
    }

    private static VentaConsiderada Considerar(VentaDto venta, int? idProducto)
    {
        if (idProducto is null)
        {
            return new VentaConsiderada(venta, venta.Detalle, venta.MontoTotal);
        }

        var lineas = venta.Detalle.Where(linea => linea.IdProducto == idProducto).ToArray();
        return new VentaConsiderada(venta, lineas, lineas.Sum(Importe));
    }

    // Un día o un mes sin ventas aparece con cero: si faltara, la línea uniría los dos vecinos y parecería que hubo ventas.
    private static PuntoPeriodo[] PorPeriodo(
        IEnumerable<VentaConsiderada> ventas, DateOnly desde, DateOnly hasta, bool porMes)
    {
        DateOnly Clave(DateOnly dia) => porMes ? new DateOnly(dia.Year, dia.Month, 1) : dia;

        var grupos = ventas.ToLookup(venta => Clave(DateOnly.FromDateTime(venta.Venta.FechaHora)));
        var puntos = new List<PuntoPeriodo>();
        for (var fecha = Clave(desde); fecha <= hasta; fecha = porMes ? fecha.AddMonths(1) : fecha.AddDays(1))
        {
            puntos.Add(new PuntoPeriodo(fecha, grupos[fecha].Count(), grupos[fecha].Sum(venta => venta.Total)));
        }

        return puntos.ToArray();
    }

    private static VentasPersonal[] PorPersonal(
        IEnumerable<VentaConsiderada> ventas,
        IReadOnlyDictionary<int, string> nombres,
        decimal total,
        DateOnly desde,
        DateOnly hasta,
        bool porMes)
    {
        return ventas
            .GroupBy(venta => venta.Venta.IdUsuario)
            .Select(grupo =>
            {
                var propias = grupo.ToArray();
                var vendido = propias.Sum(venta => venta.Total);
                return new VentasPersonal(
                    grupo.Key,
                    nombres.GetValueOrDefault(grupo.Key, $"Usuario {grupo.Key}"),
                    propias.Length,
                    vendido,
                    total == 0 ? 0 : vendido / total,
                    PorMedicamento(propias).Take(MasVendidosPorPersona).ToArray(),
                    PorPeriodo(propias, desde, hasta, porMes));
            })
            .OrderByDescending(persona => persona.Total)
            .ThenBy(persona => persona.Nombre, StringComparer.CurrentCultureIgnoreCase)
            .ToArray();
    }

    private static MedicamentoVendido[] PorMedicamento(IEnumerable<VentaConsiderada> ventas)
    {
        return ventas
            .SelectMany(venta => venta.Lineas)
            .GroupBy(linea => linea.IdProducto)
            .Select(grupo => new MedicamentoVendido(
                grupo.Key, grupo.First().NombreProducto, grupo.Sum(linea => linea.Unidades), grupo.Sum(Importe)))
            .OrderByDescending(medicamento => medicamento.Unidades)
            .ThenByDescending(medicamento => medicamento.Total)
            .ThenBy(medicamento => medicamento.Nombre, StringComparer.CurrentCultureIgnoreCase)
            .ToArray();
    }

    private static decimal Importe(DetalleVentaDto linea) => linea.Cantidad * linea.PrecioUnitario;

    private sealed record VentaConsiderada(VentaDto Venta, IReadOnlyList<DetalleVentaDto> Lineas, decimal Total);
}
