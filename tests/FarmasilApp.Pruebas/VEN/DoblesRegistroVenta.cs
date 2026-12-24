using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.VEN;

namespace FarmasilApp.Pruebas.VEN;

/// <summary>
/// Doble de <see cref="IVentasRepositorio"/> que imita la transacción: la venta queda en <see cref="Confirmadas"/> solo si
/// la operación termina sin excepción; si lanza, se cuenta en <see cref="Revertidas"/> y no queda nada. Lo mismo con los
/// cambios y las eliminaciones de una venta de <see cref="Guardadas"/> (ESP-0003, ESP-0004). Para la lectura (ESP-0002, <see cref="IVentas"/>) devuelve <see cref="Guardadas"/>, a las que se suman las ventas confirmadas.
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

    /// <summary>Comprobantes de cada venta; la que no figura no tiene ninguno (H1).</summary>
    public Dictionary<int, ComprobantesDeVenta> ComprobantesPorVenta { get; } = new();

    /// <summary>
    /// Se ejecuta al empezar la transacción, antes que la operación: lo que otra persona cambió mientras se editaba.
    /// </summary>
    public Action? AlAbrirTransaccion { get; set; }

    public ComprobantesDeVenta Comprobantes(int idVenta)
    {
        ExigirLectura();
        return ComprobantesPorVenta.GetValueOrDefault(idVenta);
    }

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

    /// <summary>Agrega una venta guardada con una línea por remesa, vendida por unidad: (id_lote, cantidad, precio).</summary>
    public VentaGuardada Guardar(int idVenta, DateTime fechaHora, params (int IdLote, int Cantidad, decimal Precio)[] lineas) =>
        Guardar(
            idVenta,
            fechaHora,
            lineas.Select(l => new LineaGuardada(l.IdLote, Presentacion.Unidad, 1, l.Cantidad, l.Precio)).ToArray());

    /// <summary>Agrega una venta guardada con esas líneas.</summary>
    public VentaGuardada Guardar(int idVenta, DateTime fechaHora, params LineaGuardada[] lineas)
    {
        var venta = new VentaGuardada(
            idVenta,
            fechaHora,
            lineas.Sum(linea => linea.Cantidad * linea.PrecioUnitario),
            1,
            2,
            lineas);
        Guardadas.Add(venta);
        return venta;
    }

    private static LineaGuardada Guardada(LineaVenta l) =>
        new(l.IdLote, l.Presentacion, l.UnidadesPorPresentacion, l.Cantidad, l.PrecioUnitario, l.CostoUnitario);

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

        AlAbrirTransaccion?.Invoke();
        var unidad = new Unidad(this);
        try
        {
            var resultado = operacion(unidad);
            unidad.Cambios?.Invoke();
            if (unidad.Registrada is { } registrada)
            {
                Confirmadas.Add(registrada);
                Guardadas.Add(new VentaGuardada(
                    registrada.Item1,
                    registrada.Item2.FechaHora,
                    registrada.Item2.MontoTotal,
                    registrada.Item2.IdMetodoPago,
                    registrada.Item2.IdUsuario,
                    registrada.Item2.Lineas.Select(Guardada).ToArray()));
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

        /// <summary>Lo que la transacción deja hecho al confirmarse.</summary>
        public Action? Cambios { get; private set; }

        public VentaGuardada? LeerParaCambiar(int idVenta) => _dueno.Obtener(idVenta);

        public ComprobantesDeVenta Comprobantes(int idVenta) => _dueno.Comprobantes(idVenta);

        public void Actualizar(int idVenta, decimal montoTotal, int idMetodoPago, IReadOnlyList<LineaVenta> lineas) =>
            Cambios = () =>
            {
                var indice = _dueno.Guardadas.FindIndex(venta => venta.IdVenta == idVenta);
                _dueno.Guardadas[indice] = _dueno.Guardadas[indice] with
                {
                    MontoTotal = montoTotal,
                    IdMetodoPago = idMetodoPago,
                    Lineas = lineas.Select(Guardada).ToArray(),
                };
            };

        public void Eliminar(int idVenta) => Cambios = () => _dueno.Guardadas.RemoveAll(venta => venta.IdVenta == idVenta);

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

    /// <summary>Precios y presentaciones de esas remesas, en lugar de los de los datos de prueba (DEC-135).</summary>
    public Dictionary<int, PreciosRemesa> Precios { get; } = new();

    /// <summary>Costo por unidad que devuelve <see cref="Descontar"/>; sin dato, <c>null</c>.</summary>
    public Dictionary<int, decimal> Costos { get; } = new();

    public List<int> ProductosConsultados { get; } = new();

    public List<(int IdLote, int Cantidad)> Descuentos { get; } = new();

    public List<(int IdLote, int Cantidad)> Restituciones { get; } = new();

    /// <summary>Tipo y usuario de cada descuento y cada restitución, en orden (DEC-138).</summary>
    public List<(TipoMovimientoLote Tipo, int IdUsuario)> Movimientos { get; } = new();

    public IReadOnlyList<MedicamentoVendibleDto> MedicamentosVendibles() => _base.MedicamentosVendibles();

    public IReadOnlyList<RemesaVendibleDto> SugerirFefo(int idProducto)
    {
        ProductosConsultados.Add(idProducto);
        return _base.SugerirFefo(idProducto)
            .Where(r => !NoVendibles.Contains(r.IdLote))
            .Select(r => new RemesaVendibleDto
            {
                IdLote = r.IdLote,
                IdProducto = r.IdProducto,
                NombreMedicamento = r.NombreMedicamento,
                Presentaciones = Presentaciones(r.IdLote, r.Presentaciones),
                NumeroLote = r.NumeroLote,
                FechaVencimiento = r.FechaVencimiento,
                StockActual = StockVigente.GetValueOrDefault(r.IdLote, r.StockActual),
                Tipo = r.Tipo,
                Marca = r.Marca,
            })
            .ToArray();
    }

    /// <summary>Cada llamada a <see cref="DatosRemesas"/>, con los identificadores pedidos.</summary>
    public List<int[]> ConsultasDatosRemesas { get; } = new();

    /// <summary>Remesas que <see cref="DatosRemesas"/> no devuelve, como si se hubieran borrado.</summary>
    public HashSet<int> SinDatos { get; } = new();

    public IReadOnlyList<DatosRemesaDto> DatosRemesas(IReadOnlyCollection<int> idsLote)
    {
        ConsultasDatosRemesas.Add(idsLote.ToArray());
        return _base.DatosRemesas(idsLote)
            .Where(r => !SinDatos.Contains(r.IdLote))
            .Select(r => new DatosRemesaDto
            {
                IdLote = r.IdLote,
                NumeroLote = r.NumeroLote,
                FechaVencimiento = r.FechaVencimiento,
                NombreMedicamento = r.NombreMedicamento,
                IdProveedor = r.IdProveedor,
                EstadoLote = r.EstadoLote,
                StockActual = r.StockActual,
                IdProducto = r.IdProducto,
                Tipo = r.Tipo,
                Marca = r.Marca,
                Presentaciones = Presentaciones(r.IdLote, r.Presentaciones),
            })
            .ToArray();
    }

    private IReadOnlyList<PresentacionDto> Presentaciones(int idLote, IReadOnlyList<PresentacionDto> propias) =>
        Precios.TryGetValue(idLote, out var precios) ? precios.Presentaciones() : propias;

    public IReadOnlyList<DatosRemesaDto> RemesasDevolvibles(int idProveedor) => _base.RemesasDevolvibles(idProveedor);

    public IReadOnlyList<DatosRemesaDto> RemesasPorVencer(DateOnly fechaLimite) => _base.RemesasPorVencer(fechaLimite);

    public IReadOnlyList<DatosRemesaDto> RemesasDisponibles() => _base.RemesasDisponibles();

    public decimal? Descontar(int idLote, int cantidad, TipoMovimientoLote tipo, int idUsuario)
    {
        if (FallaStockEn == idLote)
        {
            throw new InvalidOperationException("La remesa no existe o no tiene existencias suficientes.");
        }

        Descuentos.Add((idLote, cantidad));
        Movimientos.Add((tipo, idUsuario));
        return Costos.TryGetValue(idLote, out var costo) ? costo : null;
    }

    public void Restituir(int idLote, int cantidad, TipoMovimientoLote tipo, int idUsuario)
    {
        Restituciones.Add((idLote, cantidad));
        Movimientos.Add((tipo, idUsuario));
    }

    public void Bloquear(int idLote) => _base.Bloquear(idLote);

    public RemesaReservadaDto? Reservar(int idLote) => _base.Reservar(idLote);
    public void Liberar(int idLote) => _base.Liberar(idLote);
}
