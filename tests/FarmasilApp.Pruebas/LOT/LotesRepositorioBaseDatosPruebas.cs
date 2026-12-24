using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.LOT;
using FarmasilApp.Pruebas.BaseDatos;

namespace FarmasilApp.Pruebas.LOT;

/// <summary>
/// ESP-0041, ESP-0043 y ESP-0044 contra SQL Server (DEC-113): unicidad del lote, stock, estado y baja condicional.
/// </summary>
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
public sealed class LotesRepositorioBaseDatosPruebas
{
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    public void ElNumeroDeLoteNoSeRepiteEnElMismoProductoPeroSiEnOtro()
    {
        var surtido = DatosIntegracion.CrearSurtido();
        var otro = DatosIntegracion.CrearSurtido();
        var numero = BaseDatosIntegracion.Unico("LOT");
        Crear(Remesa(surtido, numero));

        DatosDeRestricciones.Rechaza(
            "UQ_TBL_LOTES_id_producto_numero_lote_marca",
            () => Crear(Remesa(surtido, numero)));
        var idEnOtro = Crear(Remesa(otro, numero));

        Assert.Equal(1, DatosDeRestricciones.Filas("TBL_LOTES", "id_producto", surtido.IdProducto));
        Assert.Equal(numero, Repositorio.ObtenerPorId(idEnOtro)!.NumeroLote);
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    public void LaBaseRechazaUnaRemesaNuevaSinStock()
    {
        // Nace 'Disponible', y una remesa disponible tiene stock.
        var surtido = DatosIntegracion.CrearSurtido();

        DatosDeRestricciones.Rechaza(
            "CK_TBL_LOTES_estado_stock",
            () => Crear(Remesa(surtido, BaseDatosIntegracion.Unico("LOT"), stock: 0)));
    }

    [TheoryBaseDatos]
    [InlineData(-1, EstadoLote.Agotado, "CK_TBL_LOTES_stock_actual")]
    [InlineData(0, EstadoLote.Disponible, "CK_TBL_LOTES_estado_stock")]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-001")]
    public void LaBaseRechazaUnStockQueNoCorresponde(int stock, EstadoLote estado, string restriccion)
    {
        var surtido = DatosIntegracion.CrearSurtido();
        var id = DatosIntegracion.CrearRemesa(surtido, 5);

        DatosDeRestricciones.Rechaza(restriccion, () => Actualizar(
            id,
            new ActualizacionRemesa
            {
                IdProveedor = surtido.IdProveedor,
                NumeroLote = BaseDatosIntegracion.Unico("LOT"),
                FechaVencimiento = DatosIntegracion.Hoy.AddMonths(6),
                StockActual = stock,
            },
            estado));

        Assert.Equal((5, DatosIntegracion.Disponible), DatosIntegracion.Remesa(id));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-001")]
    public void LaBaseRechazaUnEstadoFueraDeSuDominio()
    {
        var id = DatosIntegracion.CrearRemesa(DatosIntegracion.CrearSurtido(), 5);

        DatosDeRestricciones.Rechaza("CK_TBL_LOTES_estado_lote", () => BaseDatosIntegracion.Escalar(
            "UPDATE dbo.TBL_LOTES SET estado_lote = N'Vencido' WHERE id_lote = @id;",
            ("@id", id)));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-012")]
    public void UnaRemesaSinReferenciasSeElimina()
    {
        var id = DatosIntegracion.CrearRemesa(DatosIntegracion.CrearSurtido(), 5);

        Assert.Equal(ResultadoBajaRemesa.Eliminada, Repositorio.DarDeBaja(id));
        Assert.Null(Repositorio.ObtenerPorId(id));
    }

    [TheoryBaseDatos]
    [InlineData("venta")]
    [InlineData("devolucion")]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-007")]
    public void UnaRemesaReferenciadaQuedaAgotada(string referencia)
    {
        var surtido = DatosIntegracion.CrearSurtido();
        var id = DatosIntegracion.CrearRemesa(surtido, 5);
        if (referencia == "venta")
        {
            DatosDeRestricciones.CrearVenta(id);
        }
        else
        {
            BaseDatosIntegracion.Escalar(
                """
                INSERT INTO dbo.TBL_DETALLE_DEVOLUCION (id_devolucion, id_lote, cantidad_devolver)
                VALUES (@orden, @lote, 1);
                """,
                ("@orden", DatosDeRestricciones.CrearOrdenDeDevolucion(surtido.IdProveedor)),
                ("@lote", id));
        }

        Assert.Equal(ResultadoBajaRemesa.Agotada, Repositorio.DarDeBaja(id));
        Assert.Equal((0, DatosIntegracion.Agotado), DatosIntegracion.Remesa(id));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-007")]
    public void UnaRemesaSoloRetiradaSeEliminaYElRetiroSeConserva()
    {
        var id = DatosIntegracion.CrearRemesa(DatosIntegracion.CrearSurtido(), 5);
        var numero = BaseDatosIntegracion.Unico("RET");
        BaseDatosIntegracion.Escalar(
            """
            INSERT INTO dbo.TBL_PRODUCTOS_RETIRADOS
                (id_lote, nombre_producto, numero_lote, fecha_vencimiento, fecha_registro)
            VALUES (@lote, N'Prueba', @numero, GETDATE(), GETDATE());
            """,
            ("@lote", id),
            ("@numero", numero));

        Assert.Equal(ResultadoBajaRemesa.Eliminada, Repositorio.DarDeBaja(id));

        Assert.Equal(1, BaseDatosIntegracion.Escalar(
            "SELECT COUNT(*) FROM dbo.TBL_PRODUCTOS_RETIRADOS WHERE numero_lote = @numero AND id_lote IS NULL;",
            ("@numero", numero)));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0042")]
    [Trait("Tecnica", "T-001")]
    [Trait("Tecnica", "T-002")]
    [Trait("Tecnica", "T-004")]
    public void ConsultarCombinaLosFiltrosYOrdenaPorVencimiento()
    {
        var surtido = DatosIntegracion.CrearSurtido();
        var tardia = DatosIntegracion.CrearRemesa(surtido, 5, DatosIntegracion.Hoy.AddMonths(9));
        var proxima = DatosIntegracion.CrearRemesa(surtido, 5, DatosIntegracion.Hoy.AddMonths(3));
        var agotada = DatosIntegracion.CrearRemesa(surtido, 0, DatosIntegracion.Hoy.AddMonths(6), "Agotado");

        var todas = Repositorio.Consultar(surtido.IdProducto, null, null);
        var disponibles = Repositorio.Consultar(surtido.IdProducto, null, EstadoLote.Disponible);
        var porNumero = Repositorio.Consultar(surtido.IdProducto, todas[0].NumeroLote, null);

        Assert.Equal(new[] { proxima, agotada, tardia }, todas.Select(remesa => remesa.IdLote));
        Assert.Equal(new[] { proxima, tardia }, disponibles.Select(remesa => remesa.IdLote));
        Assert.Equal(proxima, Assert.Single(porNumero).IdLote);
    }

    /// <summary>DEC-137: la marca forma parte de la unicidad, y no tener marca cuenta como una más.</summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    public void ElMismoLoteSeAdmiteConOtraMarca()
    {
        var surtido = DatosIntegracion.CrearSurtido();
        var numero = BaseDatosIntegracion.Unico("LOT");
        var sinMarca = Crear(Remesa(surtido, numero));
        var id = Crear(Remesa(surtido, numero, tipo: TipoMedicamento.Comercial, marca: "Marca Andina"));

        DatosDeRestricciones.Rechaza(
            "UQ_TBL_LOTES_id_producto_numero_lote_marca",
            () => Crear(Remesa(surtido, numero, tipo: TipoMedicamento.Generico, marca: "MARCA ANDINA")));

        Assert.True(Repositorio.ExisteNumeroLote(surtido.IdProducto, numero, null));
        Assert.False(Repositorio.ExisteNumeroLote(surtido.IdProducto, numero, null, sinMarca));
        Assert.True(Repositorio.ExisteNumeroLote(surtido.IdProducto, numero, "marca andina"));
        Assert.False(Repositorio.ExisteNumeroLote(surtido.IdProducto, numero, "Marca Andina", id));
        Assert.False(Repositorio.ExisteNumeroLote(surtido.IdProducto, numero, "Marca Sur"));
        var leida = Repositorio.ObtenerPorId(id)!;
        Assert.Equal((TipoMedicamento.Comercial, "Marca Andina"), (leida.Tipo, leida.Marca));
        Assert.Equal(new[] { "Marca Andina" }, Repositorio.MarcasPorMedicamento()[surtido.IdProducto]);
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-002")]
    public void ActualizarGuardaElTipoYLaMarca()
    {
        var surtido = DatosIntegracion.CrearSurtido();
        var id = DatosIntegracion.CrearRemesa(surtido, 5);

        Actualizar(
            id,
            new ActualizacionRemesa
            {
                IdProveedor = surtido.IdProveedor,
                NumeroLote = BaseDatosIntegracion.Unico("LOT"),
                FechaVencimiento = DatosIntegracion.Hoy.AddMonths(6),
                StockActual = 4,
                Tipo = TipoMedicamento.Comercial,
                Marca = "Marca Sur",
            },
            EstadoLote.Disponible);

        var leida = Repositorio.ObtenerPorId(id)!;
        Assert.Equal((4, TipoMedicamento.Comercial, "Marca Sur"), (leida.StockActual, leida.Tipo, leida.Marca));
    }

    [TheoryBaseDatos]
    [InlineData("Comercial", "CK_TBL_LOTES_marca")]
    [InlineData("Marca propia", "CK_TBL_LOTES_tipo_medicamento")]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    public void LaBaseRechazaUnTipoDesconocidoYUnComercialSinMarca(string tipo, string restriccion)
    {
        var id = DatosIntegracion.CrearRemesa(DatosIntegracion.CrearSurtido(), 5);

        DatosDeRestricciones.Rechaza(restriccion, () => BaseDatosIntegracion.Escalar(
            "UPDATE dbo.TBL_LOTES SET tipo_medicamento = @tipo, marca = IIF(@tipo = N'Comercial', NULL, N'X') WHERE id_lote = @id;",
            ("@tipo", tipo),
            ("@id", id)));
    }

    /// <summary>DEC-135: cada precio va con sus unidades, que son más de una; un costo no es negativo.</summary>
    [TheoryBaseDatos]
    [InlineData("precio_unidad = -0.01", "CK_TBL_LOTES_precio_unidad")]
    [InlineData("precio_blister = 5", "CK_TBL_LOTES_blister")]
    [InlineData("unidades_blister = 10", "CK_TBL_LOTES_blister")]
    [InlineData("precio_blister = 5, unidades_blister = 1", "CK_TBL_LOTES_blister")]
    [InlineData("precio_blister = -1, unidades_blister = 10", "CK_TBL_LOTES_blister")]
    [InlineData("precio_caja = 5", "CK_TBL_LOTES_caja")]
    [InlineData("precio_caja = 5, unidades_caja = 0", "CK_TBL_LOTES_caja")]
    [InlineData("costo_unitario = -0.0001", "CK_TBL_LOTES_costo_unitario")]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    public void LaBaseRechazaPreciosYCostosQueNoCorresponden(string cambio, string restriccion)
    {
        var id = DatosIntegracion.CrearRemesa(DatosIntegracion.CrearSurtido(), 5);

        DatosDeRestricciones.Rechaza(
            restriccion, () => BaseDatosIntegracion.Escalar($"UPDATE dbo.TBL_LOTES SET {cambio} WHERE id_lote = @id;", ("@id", id)));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Especificacion", "ESP-0042")]
    [Trait("Tecnica", "T-002")]
    public void LosPreciosYElCostoSeGuardanYSeProponenLosDeLaUltimaRemesaDeEsaMarca()
    {
        var surtido = DatosIntegracion.CrearSurtido();
        var completos = new PreciosRemesa(0.30m, 2.50m, 14, 4.50m, 28);
        var primera = Crear(Remesa(
            surtido, "A", tipo: TipoMedicamento.Comercial, marca: "Marca Sur", precios: completos, costo: 0.1567m));
        var segunda = Crear(Remesa(surtido, "B", precios: new PreciosRemesa(0.20m)));

        var leida = Repositorio.ObtenerPorId(primera)!;
        Assert.Equal((completos, 0.1567m), (leida.Precios, leida.CostoUnitario));
        var otra = Repositorio.Consultar(surtido.IdProducto, "B", null).Single();
        Assert.Equal((segunda, new PreciosRemesa(0.20m), null), (otra.IdLote, otra.Precios, otra.CostoUnitario));

        // También si ya está agotada.
        Repositorio.EjecutarTransaccion(unidad =>
        {
            unidad.Sumar(primera, 0, EstadoLote.Agotado, completos with { PrecioUnidad = 0.35m }, null);
            return true;
        });
        Assert.Equal(0.35m, Repositorio.UltimosPrecios(surtido.IdProducto, TipoMedicamento.Comercial, "Marca Sur")?.PrecioUnidad);
        Assert.Equal(0.20m, Repositorio.UltimosPrecios(surtido.IdProducto, TipoMedicamento.Generico, null)?.PrecioUnidad);
        Assert.Null(Repositorio.UltimosPrecios(surtido.IdProducto, TipoMedicamento.Comercial, "Otra marca"));
        Assert.Null(Repositorio.ObtenerPorId(primera)!.CostoUnitario);
    }

    private static LotesRepositorio Repositorio =>
        new(new OpcionesBaseDatos(BaseDatosIntegracion.Cadena), new ContextoTransaccionSql());

    private static int Crear(NuevaRemesa remesa) => Repositorio.EjecutarTransaccion(unidad => unidad.Crear(remesa));

    private static void Actualizar(int idLote, ActualizacionRemesa remesa, EstadoLote estado) =>
        Repositorio.EjecutarTransaccion(unidad =>
        {
            unidad.Actualizar(idLote, remesa, estado);
            return true;
        });

    private static NuevaRemesa Remesa(
        Surtido surtido,
        string numero,
        int stock = 5,
        TipoMedicamento tipo = TipoMedicamento.Generico,
        string? marca = null,
        PreciosRemesa? precios = null,
        decimal? costo = null) => new()
    {
        IdProducto = surtido.IdProducto,
        IdProveedor = surtido.IdProveedor,
        NumeroLote = numero,
        FechaVencimiento = DatosIntegracion.Hoy.AddMonths(6),
        StockInicial = stock,
        FechaIngreso = DatosIntegracion.Hoy,
        Tipo = tipo,
        Marca = marca,
        Precios = precios ?? new PreciosRemesa(surtido.Precio),
        CostoUnitario = costo,
    };
}
