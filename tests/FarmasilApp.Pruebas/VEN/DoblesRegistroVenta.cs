using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.VEN;

namespace FarmasilApp.Pruebas.VEN;

/// <summary>
/// Doble de <see cref="IVentasRepositorio"/> que imita la transacción: la venta queda en <see cref="Confirmadas"/> solo si
/// la operación termina sin excepción; si lanza, se cuenta en <see cref="Revertidas"/> y no queda nada. Para la lectura
/// (ESP-0002, <see cref="IVentas"/>) devuelve <see cref="Guardadas"/>, a las que se suman las ventas confirmadas.
/// </summary>
internal sealed class RepositorioVentasFalso : IVentasRepositorio
{
    private int _siguienteId = 1000;

    public List<(int IdVenta, NuevaVenta Venta)> Confirmadas { get; } = new();

    public int Transacciones { get; private set; }

    public int Revertidas { get; private set; }

    /// <summary>Si es verdadero, <c>Registrar</c> falla como una base caída.</summary>
    public bool FallarAlRegistrar { get; set; }

    /// <summary>Ventas que ya están en la base, como las de <c>database/002_datos_prueba.sql</c>.</summary>
    public List<VentaGuardada> Guardadas { get; } = new();

    /// <summary>Intervalos pedidos a <see cref="Consultar"/>.</summary>
    public List<(DateTime? Desde, DateTime? Hasta)> Consultas { get; } = new();

    /// <summary>Si es verdadero, la lectura falla como una base caída.</summary>
    public bool FallarAlLeer { get; set; }

    public IReadOnlyList<VentaGuardada> Consultar(
        DateTime? desde,
        DateTime? hasta,
        IReadOnlyCollection<int>? ids,
        IReadOnlyCollection<int>? idsExcluidos)
    {
        Consultas.Add((desde, hasta));
        ExigirLectura();
        return Guardadas
            .Where(venta => (desde is null || venta.FechaHora >= desde) && (hasta is null || venta.FechaHora < hasta))
            .Where(venta => (ids is null || ids.Contains(venta.IdVenta)) && idsExcluidos?.Contains(venta.IdVenta) != true)
            .OrderBy(venta => venta.IdVenta)
            .ToArray();
    }

    public VentaGuardada? Obtener(int idVenta)
    {
        ExigirLectura();
        return Guardadas.SingleOrDefault(venta => venta.IdVenta == idVenta);
    }

    public IReadOnlyList<int> LotesVendidos()
    {
        ExigirLectura();
        return Guardadas.SelectMany(venta => venta.Lineas).Select(linea => linea.IdLote).Distinct().Order().ToArray();
    }

    /// <summary>Agrega una venta guardada con una línea por remesa: (id_lote, cantidad, precio).</summary>
    public VentaGuardada Guardar(int idVenta, DateTime fechaHora, params (int IdLote, int Cantidad, decimal Precio)[] lineas)
    {
        var venta = new VentaGuardada(
            idVenta,
            fechaHora,
            lineas.Sum(linea => linea.Cantidad * linea.Precio),
            1,
            2,
            lineas.Select(linea => new LineaGuardada(linea.IdLote, linea.Cantidad, linea.Precio)).ToArray());
        Guardadas.Add(venta);
        return venta;
    }

    private void ExigirLectura()
    {
        if (FallarAlLeer)
        {
            throw new InvalidOperationException("Falla simulada de la base: Secreto");
        }
    }

    public T EjecutarTransaccion<T>(Func<IVentasUnidadTrabajo, T> operacion)
    {
        ArgumentNullException.ThrowIfNull(operacion);
        Transacciones++;

        var unidad = new Unidad(this);
        try
        {
            var resultado = operacion(unidad);
            if (unidad.Registrada is { } registrada)
            {
                Confirmadas.Add(registrada);
                Guardadas.Add(new VentaGuardada(
                    registrada.Item1,
                    registrada.Item2.FechaHora,
                    registrada.Item2.MontoTotal,
                    registrada.Item2.IdMetodoPago,
                    registrada.Item2.IdUsuario,
                    registrada.Item2.Lineas.Select(l => new LineaGuardada(l.IdLote, l.Cantidad, l.PrecioUnitario)).ToArray()));
            }

            return resultado;
        }
        catch
        {
            Revertidas++;
            throw;
        }
    }

    private sealed class Unidad : IVentasUnidadTrabajo
    {
        private readonly RepositorioVentasFalso _dueno;

        public Unidad(RepositorioVentasFalso dueno) => _dueno = dueno;

        public (int, NuevaVenta)? Registrada { get; private set; }

        public int Registrar(NuevaVenta venta)
        {
            if (_dueno.FallarAlRegistrar)
            {
                throw new InvalidOperationException("Falla simulada de la base: Secreto");
            }

            var id = ++_dueno._siguienteId;
            Registrada = (id, venta);
            return id;
        }
    }
}

/// <summary>
/// <see cref="LotesSimulado"/> con lo que el registro de la venta necesita controlar: remesas que dejan de ser vendibles,
/// stock vigente distinto, un descuento que falla por stock y el registro de los descuentos hechos.
/// </summary>
internal sealed class LotesVentaFalso : ILotes
{
    private readonly LotesSimulado _base;

    public LotesVentaFalso(TimeProvider reloj) => _base = new LotesSimulado(reloj);

    /// <summary>Remesas que <see cref="SugerirFefo"/> ya no devuelve, como si se hubieran bloqueado o vencido.</summary>
    public HashSet<int> NoVendibles { get; } = new();

    /// <summary>Stock vigente que <see cref="SugerirFefo"/> devuelve para esas remesas.</summary>
    public Dictionary<int, int> StockVigente { get; } = new();

    /// <summary>Remesa cuyo <see cref="Descontar"/> falla por stock, como LotesSql cuando no actualiza ninguna fila.</summary>
    public int? FallaStockEn { get; set; }

    public List<int> ProductosConsultados { get; } = new();

    public List<(int IdLote, int Cantidad)> Descuentos { get; } = new();

    public IReadOnlyList<MedicamentoVendibleDto> MedicamentosVendibles() => _base.MedicamentosVendibles();

    public IReadOnlyList<RemesaVendibleDto> SugerirFefo(int idProducto)
    {
        ProductosConsultados.Add(idProducto);
        return _base.SugerirFefo(idProducto)
            .Where(r => !NoVendibles.Contains(r.IdLote))
            .Select(r => StockVigente.TryGetValue(r.IdLote, out var stock)
                ? new RemesaVendibleDto
                {
                    IdLote = r.IdLote,
                    IdProducto = r.IdProducto,
                    NombreMedicamento = r.NombreMedicamento,
                    PrecioVenta = r.PrecioVenta,
                    NumeroLote = r.NumeroLote,
                    FechaVencimiento = r.FechaVencimiento,
                    StockActual = stock,
                }
                : r)
            .ToArray();
    }

    /// <summary>Cada llamada a <see cref="DatosRemesas"/>, con los identificadores pedidos.</summary>
    public List<int[]> ConsultasDatosRemesas { get; } = new();

    /// <summary>Remesas que <see cref="DatosRemesas"/> no devuelve, como si se hubieran borrado.</summary>
    public HashSet<int> SinDatos { get; } = new();

    public IReadOnlyList<DatosRemesaDto> DatosRemesas(IReadOnlyCollection<int> idsLote)
    {
        ConsultasDatosRemesas.Add(idsLote.ToArray());
        return _base.DatosRemesas(idsLote).Where(r => !SinDatos.Contains(r.IdLote)).ToArray();
    }

    public IReadOnlyList<DatosRemesaDto> RemesasDevolvibles(int idProveedor) => _base.RemesasDevolvibles(idProveedor);

    public IReadOnlyList<DatosRemesaDto> RemesasPorVencer(DateOnly fechaLimite) => _base.RemesasPorVencer(fechaLimite);

    public IReadOnlyList<DatosRemesaDto> RemesasDisponibles() => _base.RemesasDisponibles();

    public void Descontar(int idLote, int cantidad)
    {
        if (FallaStockEn == idLote)
        {
            throw new InvalidOperationException("La remesa no existe o no tiene existencias suficientes.");
        }

        Descuentos.Add((idLote, cantidad));
    }

    public void Restituir(int idLote, int cantidad) => _base.Restituir(idLote, cantidad);

    public void Bloquear(int idLote) => _base.Bloquear(idLote);

    public void Liberar(int idLote) => _base.Liberar(idLote);
}
