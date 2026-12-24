using FarmasilApp.Modelo.VEN;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.LOT;
using FarmasilApp.Persistencia.VEN;

namespace FarmasilApp.Pruebas.BaseDatos;

/// <summary>
/// DEC-116, contra SQL Server: los filtros <c>Ids</c> e <c>IdsExcluidos</c> de <see cref="IVentas.ConsultarVentas"/>,
/// también con más identificadores que los 2100 parámetros que admite una consulta. Cada prueba inserta sus ventas.
/// </summary>
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
[Trait("Especificacion", "ESP-0009")]
[Trait("Especificacion", "ESP-0010")]
public sealed class VentasRepositorioBaseDatosPruebas
{
    private const int IdLoteSemilla = 1;

    [FactBaseDatos]
    [Trait("Tecnica", "T-003")]
    public void ConIdsSoloDevuelveEsasVentasConSusLineas()
    {
        var primera = CrearVenta(2);
        var segunda = CrearVenta(1);
        var tercera = CrearVenta(1);

        var ventas = Contrato().ConsultarVentas(new FiltroVentas { Ids = Muchos().Append(tercera).Append(primera).ToArray() });

        Assert.Equal(new[] { primera, tercera }, ventas.Select(v => v.IdVenta));
        Assert.Equal(new[] { 2, 1 }, ventas.Select(v => v.Detalle.Count));
        Assert.DoesNotContain(ventas, v => v.IdVenta == segunda);
    }

    [FactBaseDatos]
    [Trait("Tecnica", "T-003")]
    public void ConIdsExcluidosDevuelveLasDemas()
    {
        var excluida = CrearVenta(1);
        var incluida = CrearVenta(3);

        var ventas = Contrato().ConsultarVentas(new FiltroVentas { IdsExcluidos = Muchos().Append(excluida).ToArray() });

        Assert.DoesNotContain(ventas, v => v.IdVenta == excluida);
        Assert.Equal(3, Assert.Single(ventas, v => v.IdVenta == incluida).Detalle.Count);
    }

    [FactBaseDatos]
    [Trait("Tecnica", "T-001")]
    public void LasListasVaciasYLaCombinacionSeComportanComoElContrato()
    {
        var primera = CrearVenta(1);
        var segunda = CrearVenta(1);
        var contrato = Contrato();

        Assert.Empty(contrato.ConsultarVentas(new FiltroVentas { Ids = Array.Empty<int>() }));
        Assert.Contains(contrato.ConsultarVentas(new FiltroVentas { IdsExcluidos = Array.Empty<int>() }), v => v.IdVenta == primera);
        Assert.Equal(
            segunda,
            Assert.Single(contrato.ConsultarVentas(
                new FiltroVentas { Ids = new[] { primera, segunda }, IdsExcluidos = new[] { primera } })).IdVenta);
    }

    /// <summary>2500 identificadores que no son de ninguna venta.</summary>
    private static IEnumerable<int> Muchos() => Enumerable.Range(int.MaxValue - 2500, 2500);

    private static VentasContrato Contrato()
    {
        var opciones = new OpcionesBaseDatos(BaseDatosIntegracion.Cadena);
        var contexto = new ContextoTransaccionSql();
        return new VentasContrato(
            new VentasRepositorio(opciones, contexto), new LotesSql(opciones, contexto, TimeProvider.System));
    }

    private static int CrearVenta(int lineas)
    {
        const string sqlVenta = """
            INSERT INTO dbo.TBL_REGISTRO_VENTAS (fecha_hora, monto_total, id_metodo_pago, id_usuario)
            OUTPUT INSERTED.id_venta
            VALUES (SYSDATETIME(), 1, 1, @usuario);
            """;
        const string sqlLinea = """
            INSERT INTO dbo.TBL_DETALLE_VENTAS (id_venta, id_lote, cantidad, precio_unitario, presentacion, unidades_por_presentacion)
            VALUES (@venta, @lote, 1, 1, N'Unidad', 1);
            """;

        var idVenta = (int)BaseDatosIntegracion.Escalar(sqlVenta, ("@usuario", BaseDatosIntegracion.IdUsuarioSemilla))!;
        for (var i = 0; i < lineas; i++)
        {
            BaseDatosIntegracion.Escalar(sqlLinea, ("@venta", idVenta), ("@lote", IdLoteSemilla + i));
        }

        return idVenta;
    }
}
