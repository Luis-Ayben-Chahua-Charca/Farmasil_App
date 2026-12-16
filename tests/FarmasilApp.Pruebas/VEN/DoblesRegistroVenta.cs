using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.VEN;

namespace FarmasilApp.Pruebas.VEN;

/// <summary>
/// Doble de <see cref="IVentasRepositorio"/> que imita la transacción: la venta queda en <see cref="Confirmadas"/> solo si
/// la operación termina sin excepción; si lanza, se cuenta en <see cref="Revertidas"/> y no queda nada.
/// </summary>
internal sealed class RepositorioVentasFalso : IVentasRepositorio
{
    private int _siguienteId = 1000;

    public List<(int IdVenta, NuevaVenta Venta)> Confirmadas { get; } = new();

    public int Transacciones { get; private set; }

    public int Revertidas { get; private set; }

    /// <summary>Si es verdadero, <c>Registrar</c> falla como una base caída.</summary>
    public bool FallarAlRegistrar { get; set; }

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

    public IReadOnlyList<DatosRemesaDto> DatosRemesas(IReadOnlyCollection<int> idsLote) => _base.DatosRemesas(idsLote);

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
