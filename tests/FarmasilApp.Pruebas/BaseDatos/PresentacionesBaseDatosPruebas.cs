using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.VEN;
using Microsoft.Data.SqlClient;
using static FarmasilApp.Pruebas.BaseDatos.DatosIntegracion;

namespace FarmasilApp.Pruebas.BaseDatos;

/// <summary>DEC-135 contra SQL Server: vender por presentación, corregir la venta y sumar una entrega a su remesa.</summary>
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
public sealed class PresentacionesBaseDatosPruebas
{
    private static readonly PreciosRemesa Precios = new(0.30m, 2.50m, 10, 22m, 100);

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0001")]
    [Trait("Tecnica", "T-006")]
    public void VenderPorUnidadBlisterYCajaBajaElStockEnUnidadesYGuardaElCosto()
    {
        using var puesto = new PuestoDeTrabajo();
        var surtido = CrearSurtido();
        var id = CrearRemesa(surtido, 250, precios: Precios, costo: 0.1567m);
        var sinCosto = CrearRemesa(surtido, 5, Hoy.AddMonths(8), precios: new PreciosRemesa(0.40m));

        // El catálogo lleva el precio de la remesa que propone FEFO.
        var medicamento = puesto.Ventas.MedicamentosVendibles().Single(m => m.IdProducto == surtido.IdProducto);
        Assert.Equal((0.30m, 255), (medicamento.PrecioUnidad, medicamento.StockVendible));

        var idVenta = Vender(
            puesto, surtido, (id, Presentacion.Unidad, 5), (id, Presentacion.Blister, 2), (id, Presentacion.Caja, 1), (sinCosto, Presentacion.Unidad, 1));

        Assert.Equal((125, Disponible), Remesa(id));
        Assert.Equal(
            new[]
            {
                $"{id}|Blister|10|2|2.50|0.1567", $"{id}|Caja|100|1|22.00|0.1567", $"{id}|Unidad|1|5|0.30|0.1567",
                $"{sinCosto}|Unidad|1|1|0.40|",
            },
            Detalle(idVenta));
        var venta = puesto.Ventas.ConsultarVentas(Hoy, surtido.IdProducto).Single();
        Assert.Equal((28.90m, 126), (venta.MontoTotal, venta.Detalle.Sum(l => l.Unidades)));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0003")]
    [Trait("Tecnica", "T-006")]
    public void CorregirDeUnidadesAUnBlisterNoMueveElStockNiCambiaElCosto()
    {
        using var puesto = new PuestoDeTrabajo();
        var surtido = CrearSurtido();
        var id = CrearRemesa(surtido, 50, precios: Precios, costo: 0.15m);
        var idVenta = Vender(puesto, surtido, (id, Presentacion.Unidad, 10), (id, Presentacion.Caja, 0));
        BaseDatosIntegracion.Escalar(
            "UPDATE dbo.TBL_LOTES SET costo_unitario = 9, unidades_blister = 14 WHERE id_lote = @id;", ("@id", id));

        // El blíster no estaba en la venta: entra como se vende hoy, de 14, y el stock baja la diferencia.
        Corregir(puesto, surtido, idVenta, id, Presentacion.Unidad, Presentacion.Blister, 1);
        Assert.Equal(new[] { $"{id}|Blister|14|1|2.50|0.1500" }, Detalle(idVenta));
        Assert.Equal((36, Disponible), Remesa(id));

        // De vuelta a 14 unidades no se mueve.
        Corregir(puesto, surtido, idVenta, id, Presentacion.Blister, Presentacion.Unidad, 14);
        Assert.Equal(new[] { $"{id}|Unidad|1|14|0.30|0.1500" }, Detalle(idVenta));
        Assert.Equal((36, Disponible), Remesa(id));

        puesto.Ventas.EliminarVenta(puesto.Ventas.ConsultarVentas(Hoy, surtido.IdProducto).Single());
        Assert.Equal((50, Disponible), Remesa(id));
    }

    [TheoryBaseDatos]
    [InlineData("Unidad", 10, "CK_TBL_DETALLE_VENTAS_unidades_por_presentacion")]
    [InlineData("Caja", 1, "CK_TBL_DETALLE_VENTAS_unidades_por_presentacion")]
    [InlineData("Frasco", 2, "CK_TBL_DETALLE_VENTAS_presentacion")]
    [Trait("Especificacion", "ESP-0001")]
    [Trait("Tecnica", "T-001")]
    public void LaBaseRechazaUnaPresentacionQueNoCorresponde(string presentacion, int unidades, string restriccion)
    {
        var surtido = CrearSurtido();
        var id = CrearRemesa(surtido, 5);
        var otra = CrearRemesa(surtido, 5);
        var idVenta = DatosDeRestricciones.CrearVenta(id);

        DatosDeRestricciones.Rechaza(restriccion, () => Insertar(idVenta, otra, presentacion, unidades));
        DatosDeRestricciones.Rechaza(
            "UQ_TBL_DETALLE_VENTAS_id_venta_id_lote_presentacion", () => Insertar(idVenta, id, "Unidad", 1));
        Insertar(idVenta, id, "Blister", 10);
    }

    // =============================
    // Remesa repetida (ESP-0041)
    // =============================

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-006")]
    public void UnaEntregaRepetidaSeSumaALaMismaFilaSoloAlConfirmarla()
    {
        using var puesto = new PuestoDeTrabajo();
        var surtido = CrearSurtido();
        var numero = BaseDatosIntegracion.Unico("LOT");
        var id = Entregar(puesto, surtido, numero, 100, 0.30m, pagado: 20m).IdLote;

        var suma = Entregar(puesto, surtido, numero, 300, 0.35m, pagado: 90m).PorConfirmar;
        Assert.Equal((100, Disponible), Remesa(id));

        Assert.Null(Entregar(puesto, surtido, numero, 300, 0.35m, pagado: 90m, suma).PorConfirmar);

        var leida = puesto.Servicio<LotesServicio>().Obtener(id);
        Assert.Equal((400, 0.35m, 0.275m), (leida.StockActual, leida.Precios.PrecioUnidad, leida.CostoUnitario));
        Assert.Equal(1, DatosDeRestricciones.Filas("TBL_LOTES", "id_producto", surtido.IdProducto));
    }

    /// <summary>El mismo número de lote en otro medicamento, o de otra marca, es otra remesa: no se ofrece sumar.</summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    public void ElMismoLoteEnOtroMedicamentoOMarcaRegistraOtraRemesa()
    {
        using var puesto = new PuestoDeTrabajo();
        var surtido = CrearSurtido();
        var numero = BaseDatosIntegracion.Unico("LOT");

        var ids = new[]
        {
            Entregar(puesto, surtido, numero, 5, 1m),
            Entregar(puesto, CrearSurtido(), numero, 5, 1m),
            Entregar(puesto, surtido, numero, 5, 1m, marca: "Marca Sur"),
            Entregar(puesto, surtido, numero, 5, 1m, marca: "Marca Norte"),
        };

        Assert.All(ids, resultado => Assert.Null(resultado.PorConfirmar));
        Assert.Equal(4, ids.Select(resultado => resultado.IdLote).Distinct().Count());
    }

    /// <summary>Dos computadoras registran a la vez la misma remesa nueva: una la crea y a la otra se le ofrece sumar.</summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-012")]
    public async Task DosRegistrosALaVezDeLaMismaRemesaNoFallanPorRepetida()
    {
        for (var vuelta = 0; vuelta < 5; vuelta++)
        {
            using var uno = new PuestoDeTrabajo();
            using var dos = new PuestoDeTrabajo();
            using var salida = new Barrier(2);
            var surtido = CrearSurtido();
            var numero = BaseDatosIntegracion.Unico("LOT");

            var resultados = await Task.WhenAll(new[] { uno, dos }.Select(puesto => Task.Run(() =>
            {
                salida.SignalAndWait(TimeSpan.FromSeconds(20));
                return Entregar(puesto, surtido, numero, 5, 1m);
            })));

            Assert.Single(resultados, resultado => resultado.PorConfirmar is null);
            Assert.Equal(resultados[0].IdLote, resultados[1].IdLote);
            Assert.Equal((5, Disponible), Remesa(resultados[0].IdLote));
        }
    }

    /// <summary>
    /// Dos computadoras ponen a la vez el mismo número a dos remesas: la segunda recibe el aviso de repetida, no el error
    /// de la base (OBS-061).
    /// </summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public async Task DosCorreccionesALaVezAlMismoNumeroAvisanQueLaRemesaYaExiste()
    {
        for (var vuelta = 0; vuelta < 5; vuelta++)
        {
            using var uno = new PuestoDeTrabajo();
            using var dos = new PuestoDeTrabajo();
            using var salida = new Barrier(2);
            var surtido = CrearSurtido();
            var numero = BaseDatosIntegracion.Unico("LOT");
            var remesas = new[] { uno, dos }
                .Select(puesto => (puesto, Id: Entregar(puesto, surtido, BaseDatosIntegracion.Unico("LOT"), 5, 1m).IdLote))
                .ToArray();

            var errores = await Task.WhenAll(remesas.Select(remesa => Task.Run(() =>
            {
                salida.SignalAndWait(TimeSpan.FromSeconds(20));
                return Record.Exception(() => remesa.puesto.Servicio<LotesServicio>().Actualizar(
                    remesa.Id, 5, surtido.IdProveedor, numero, Hoy.AddMonths(6), 5, TipoMedicamento.Generico, null, null,
                    new PreciosRemesa(1m)));
            })));

            Assert.Single(errores, error => error is null);
            var rechazo = Assert.IsType<ReglaDeNegocioException>(Assert.Single(errores, error => error is not null));
            Assert.Equal(MensajesLotes.NumeroLoteDuplicado, rechazo.Message);
        }
    }

    private static ResultadoAltaRemesa Entregar(
        PuestoDeTrabajo puesto,
        Surtido surtido,
        string numero,
        int unidades,
        decimal precio,
        decimal? pagado = null,
        SumaRemesa? confirmada = null,
        string? marca = null) =>
        puesto.Servicio<LotesServicio>().Crear(
            surtido.IdProducto, surtido.IdProveedor, numero, Hoy.AddMonths(6), unidades, Hoy, TipoMedicamento.Generico, marca, null,
            new PreciosRemesa(precio), pagado, pagado is null ? null : unidades, confirmada);

    private static int Vender(
        PuestoDeTrabajo puesto, Surtido surtido, params (int IdLote, Presentacion Presentacion, int Cantidad)[] lineas)
    {
        var carrito = new CarritoVenta();
        var remesas = puesto.Ventas.RemesasSugeridas(surtido.IdProducto).ToDictionary(remesa => remesa.IdLote);
        foreach (var (idLote, presentacion, cantidad) in lineas.Where(linea => linea.Cantidad > 0))
        {
            puesto.Ventas.AgregarLinea(carrito, remesas[idLote], remesas[idLote].En(presentacion), cantidad);
        }

        return puesto.Ventas.RegistrarVenta(carrito, Efectivo);
    }

    private static void Corregir(
        PuestoDeTrabajo puesto, Surtido surtido, int idVenta, int idLote, Presentacion sale, Presentacion entra, int cantidad)
    {
        var edicion = puesto.Ventas.IniciarActualizacion(idVenta);
        var carrito = new CarritoVenta();
        carrito.Cargar(edicion.Lineas);
        Assert.True(carrito.Quitar(idLote, sale));
        var remesa = puesto.Ventas.RemesasParaActualizar(surtido.IdProducto, edicion).Single(r => r.IdLote == idLote);
        puesto.Ventas.AgregarLinea(carrito, remesa, remesa.En(entra), cantidad, edicion);
        puesto.Ventas.ActualizarVenta(edicion, carrito, Efectivo);
    }

    private static void Insertar(int idVenta, int idLote, string presentacion, int unidades) =>
        BaseDatosIntegracion.Escalar(
            """
            INSERT INTO dbo.TBL_DETALLE_VENTAS (id_venta, id_lote, cantidad, precio_unitario, presentacion, unidades_por_presentacion)
            VALUES (@venta, @lote, 1, 1, @presentacion, @unidades);
            """,
            ("@venta", idVenta),
            ("@lote", idLote),
            ("@presentacion", presentacion),
            ("@unidades", unidades));

    private static List<string> Detalle(int idVenta)
    {
        using var conexion = BaseDatosIntegracion.Abrir();
        using var comando = new SqlCommand(
            """
            SELECT CONCAT_WS('|', id_lote, presentacion, unidades_por_presentacion, cantidad, precio_unitario,
                ISNULL(CAST(costo_unitario AS NVARCHAR(12)), ''))
            FROM dbo.TBL_DETALLE_VENTAS WHERE id_venta = @id ORDER BY id_lote, presentacion;
            """,
            conexion);
        comando.Parameters.AddWithValue("@id", idVenta);

        var lineas = new List<string>();
        using var lector = comando.ExecuteReader();
        while (lector.Read())
        {
            lineas.Add(lector.GetString(0));
        }

        return lineas;
    }
}
