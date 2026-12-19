using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.VEN;

/// <summary>
/// Implementación simulada de <see cref="IVentas"/>. Desde el #100 la aplicación registra <see cref="VentasContrato"/>; esta
/// queda solo para las pruebas.
/// Devuelve siempre las tres ventas históricas de database/002_datos_prueba.sql, con los mismos ids, hechas 10, 40 y 5 días
/// antes de hoy. No tiene estado: no registra ventas.
/// </summary>
public sealed class VentasSimulado : IVentas
{
    private readonly TimeProvider _reloj;

    public VentasSimulado(TimeProvider reloj)
    {
        _reloj = reloj ?? throw new ArgumentNullException(nameof(reloj));
    }

    public IReadOnlyList<VentaDto> ConsultarVentas(FiltroVentas filtro)
    {
        ArgumentNullException.ThrowIfNull(filtro);
        filtro.Validar();

        var ahora = Ahora();
        var lotes = DatosDePrueba.Lotes(DateOnly.FromDateTime(ahora));

        return Ventas(ahora)
            .Where(venta => filtro.Desde is null || DateOnly.FromDateTime(venta.FechaHora) >= filtro.Desde)
            .Where(venta => filtro.Hasta is null || DateOnly.FromDateTime(venta.FechaHora) <= filtro.Hasta)
            .Where(venta => filtro.IdProducto is null
                || venta.Detalle.Any(linea => lotes.Single(lote => lote.IdLote == linea.IdLote).IdProducto == filtro.IdProducto))
            .Where(venta => filtro.Ids is null || filtro.Ids.Contains(venta.IdVenta))
            .Where(venta => filtro.IdsExcluidos is null || !filtro.IdsExcluidos.Contains(venta.IdVenta))
            .OrderBy(venta => venta.IdVenta)
            .ToArray();
    }

    public VentaDto? ObtenerVenta(int idVenta)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idVenta);

        return Ventas(Ahora()).FirstOrDefault(venta => venta.IdVenta == idVenta);
    }

    public IReadOnlyList<MedicamentoConVentasDto> MedicamentosConVentas()
    {
        return Ventas(Ahora())
            .SelectMany(venta => venta.Detalle)
            .Select(linea => new MedicamentoConVentasDto(linea.IdProducto, linea.NombreProducto))
            .Distinct()
            .OrderBy(medicamento => medicamento.Nombre, StringComparer.CurrentCultureIgnoreCase)
            .ToArray();
    }

    /// <summary>Ahora, sin fracciones de segundo, como DATETIME2(0) en el script.</summary>
    private DateTime Ahora()
    {
        var ahora = _reloj.GetLocalNow().DateTime;
        return ahora.AddTicks(-(ahora.Ticks % TimeSpan.TicksPerSecond));
    }

    private static VentaDto[] Ventas(DateTime ahora)
    {
        var lotes = DatosDePrueba.Lotes(
            DateOnly.FromDateTime(ahora));

        return new[]
        {
        new VentaDto
        {
            IdVenta = 1,
            FechaHora = ahora.AddDays(-10),
            MontoTotal = 5.00m,
            IdMetodoPago = 1,
            IdUsuario = 2,
            Detalle = new[]
            {
                CrearDetalleVenta(1, 2, 2.50m, lotes)
            },
        },
        new VentaDto
        {
            IdVenta = 2,
            FechaHora = ahora.AddDays(-40),
            MontoTotal = 4.00m,
            IdMetodoPago = 1,
            IdUsuario = 2,
            Detalle = new[]
            {
                CrearDetalleVenta(3, 1, 4.00m, lotes)
            },
        },
        new VentaDto
        {
            IdVenta = 3,
            FechaHora = ahora.AddDays(-5),
            MontoTotal = 2.50m,
            IdMetodoPago = 2,
            IdUsuario = 1,
            Detalle = new[]
            {
                CrearDetalleVenta(1, 1, 2.50m, lotes)
            },
        },
    };
    }

    private static DetalleVentaDto CrearDetalleVenta(
        int idLote,
        int cantidad,
        decimal precioUnitario,
        IReadOnlyList<LoteDePrueba> lotes)
    {
        var lote = lotes.Single(x => x.IdLote == idLote);

        var producto = DatosDePrueba.Productos.Single(
            x => x.IdProducto == lote.IdProducto);

        return new DetalleVentaDto
        {
            IdLote = idLote,
            IdProducto = producto.IdProducto,
            NombreProducto = producto.Nombre,
            NumeroLote = lote.NumeroLote,
            Cantidad = cantidad,
            PrecioUnitario = precioUnitario
        };
    }
}
