using FarmasilApp.Modelo.LOT;

namespace FarmasilApp.Modelo.VEN;

/// <summary>
/// Lectura de las ventas registradas, compartida por la consulta de la pantalla (<see cref="VentaServicio"/>, ESP-0002)
/// y por el contrato <see cref="IVentas"/> que usan Documentación Tributaria y Reportes (<see cref="VentasContrato"/>).
/// </summary>
/// <remarks>
/// VEN lee solo sus tablas. El medicamento y el número de lote de cada línea los da <see cref="ILotes.DatosRemesas"/>,
/// con una sola llamada por consulta; con ellos se filtra también por medicamento (DEC-110). VEN no lee TBL_LOTES ni
/// Inventario (DEC-044, DEC-055).
/// </remarks>
internal sealed class LecturaVentas
{
    private readonly IVentasRepositorio _repositorio;
    private readonly ILotes _lotes;

    public LecturaVentas(IVentasRepositorio repositorio, ILotes lotes)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        _lotes = lotes ?? throw new ArgumentNullException(nameof(lotes));
    }

    /// <summary>
    /// Ventas que cumplen el filtro, por identificador ascendente y con su detalle. El intervalo de días es semiabierto:
    /// desde las 00:00 de <see cref="FiltroVentas.Desde"/> hasta antes de las 00:00 del día siguiente a
    /// <see cref="FiltroVentas.Hasta"/> (DEC-037).
    /// </summary>
    public IReadOnlyList<VentaDto> Consultar(FiltroVentas filtro)
    {
        ArgumentNullException.ThrowIfNull(filtro);
        filtro.Validar();

        // Pedir cero ventas no es pedirlas todas: se responde sin ir a la base (DEC-116).
        if (filtro.Ids is { Count: 0 })
        {
            return Array.Empty<VentaDto>();
        }

        var desde = filtro.Desde?.ToDateTime(TimeOnly.MinValue);
        var hasta = filtro.Hasta?.AddDays(1).ToDateTime(TimeOnly.MinValue);
        var ventas = _repositorio.Consultar(desde, hasta, filtro.Ids, filtro.IdsExcluidos);
        var remesas = Remesas(ventas);

        return ventas
            .Where(venta => filtro.IdProducto is null
                || venta.Lineas.Any(linea => remesas[linea.IdLote].IdProducto == filtro.IdProducto))
            .OrderBy(venta => venta.IdVenta)
            .Select(venta => Convertir(venta, remesas))
            .ToArray();
    }

    /// <summary>Venta con ese identificador, con su detalle, o <c>null</c> si no existe.</summary>
    public VentaDto? Obtener(int idVenta)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idVenta);

        var venta = _repositorio.Obtener(idVenta);
        return venta is null ? null : Convertir(venta, Remesas(new[] { venta }));
    }

    /// <summary>Venta con ese identificador lista para actualizarse (ESP-0003), o <c>null</c> si no existe.</summary>
    public VentaEnEdicion? ObtenerParaEditar(int idVenta)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idVenta);

        if (_repositorio.Obtener(idVenta) is not { } venta)
        {
            return null;
        }

        var remesas = Remesas(new[] { venta });
        return new VentaEnEdicion(venta, venta.Lineas
            .Select(linea => new LineaVenta
            {
                IdLote = linea.IdLote,
                IdProducto = remesas[linea.IdLote].IdProducto,
                NombreMedicamento = remesas[linea.IdLote].NombreMedicamento,
                NumeroLote = remesas[linea.IdLote].NumeroLote,
                Tipo = remesas[linea.IdLote].Tipo,
                Marca = remesas[linea.IdLote].Marca,
                Presentacion = linea.Presentacion,
                UnidadesPorPresentacion = linea.UnidadesPorPresentacion,
                Cantidad = linea.Cantidad,
                PrecioUnitario = linea.PrecioUnitario,
                CostoUnitario = linea.CostoUnitario,
            })
            .ToArray());
    }

    /// <summary>Medicamentos con alguna venta registrada, por nombre (opciones de <c>VEN-CMB-PRODUCTO-VENTA</c> y de
    /// <c>REP-CMB-FILTRO-MEDICAMENTO</c>).</summary>
    public IReadOnlyList<MedicamentoConVentasDto> MedicamentosConVentas()
    {
        var lotes = _repositorio.LotesVendidos();
        if (lotes.Count == 0)
        {
            return Array.Empty<MedicamentoConVentasDto>();
        }

        return _lotes.DatosRemesas(lotes)
            .GroupBy(remesa => remesa.IdProducto)
            .Select(grupo => new MedicamentoConVentasDto(grupo.Key, grupo.First().NombreMedicamento))
            .OrderBy(medicamento => medicamento.Nombre, StringComparer.CurrentCultureIgnoreCase)
            .ThenBy(medicamento => medicamento.IdProducto)
            .ToArray();
    }

    /// <summary>Datos de Lotes de todas las remesas vendidas en estas ventas, en una sola llamada.</summary>
    /// <exception cref="InvalidOperationException">
    /// Una remesa vendida no tiene datos en Lotes. No debería ocurrir: una remesa con ventas no se borra (FK NO ACTION).
    /// </exception>
    private Dictionary<int, DatosRemesaDto> Remesas(IReadOnlyCollection<VentaGuardada> ventas)
    {
        var ids = ventas.SelectMany(venta => venta.Lineas).Select(linea => linea.IdLote).Distinct().ToArray();
        if (ids.Length == 0)
        {
            return new Dictionary<int, DatosRemesaDto>();
        }

        var remesas = _lotes.DatosRemesas(ids).ToDictionary(remesa => remesa.IdLote);
        var faltante = ids.FirstOrDefault(id => !remesas.ContainsKey(id));
        if (faltante != 0)
        {
            throw new InvalidOperationException($"La remesa {faltante} tiene ventas y Lotes no devolvió sus datos.");
        }

        return remesas;
    }

    private static VentaDto Convertir(VentaGuardada venta, IReadOnlyDictionary<int, DatosRemesaDto> remesas)
    {
        return new VentaDto
        {
            IdVenta = venta.IdVenta,
            FechaHora = venta.FechaHora,
            MontoTotal = venta.MontoTotal,
            IdMetodoPago = venta.IdMetodoPago,
            IdUsuario = venta.IdUsuario,
            Detalle = venta.Lineas
                .Select(linea => new DetalleVentaDto
                {
                    IdLote = linea.IdLote,
                    IdProducto = remesas[linea.IdLote].IdProducto,
                    NombreProducto = remesas[linea.IdLote].NombreMedicamento,
                    NumeroLote = remesas[linea.IdLote].NumeroLote,
                    Marca = remesas[linea.IdLote].Marca,
                    Presentacion = linea.Presentacion,
                    Cantidad = linea.Cantidad,
                    Unidades = linea.Unidades,
                    PrecioUnitario = linea.PrecioUnitario,
                })
                .ToArray(),
        };
    }
}
