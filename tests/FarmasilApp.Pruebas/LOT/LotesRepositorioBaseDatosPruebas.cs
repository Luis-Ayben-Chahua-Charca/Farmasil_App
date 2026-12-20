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
        Repositorio.Crear(Remesa(surtido, numero));

        DatosDeRestricciones.Rechaza(
            "UQ_TBL_LOTES_id_producto_numero_lote",
            () => Repositorio.Crear(Remesa(surtido, numero)));
        var idEnOtro = Repositorio.Crear(Remesa(otro, numero));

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
            () => Repositorio.Crear(Remesa(surtido, BaseDatosIntegracion.Unico("LOT"), stock: 0)));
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

        DatosDeRestricciones.Rechaza(restriccion, () => Repositorio.Actualizar(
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

    private static LotesRepositorio Repositorio => new(new OpcionesBaseDatos(BaseDatosIntegracion.Cadena));

    private static NuevaRemesa Remesa(Surtido surtido, string numero, int stock = 5) => new()
    {
        IdProducto = surtido.IdProducto,
        IdProveedor = surtido.IdProveedor,
        NumeroLote = numero,
        FechaVencimiento = DatosIntegracion.Hoy.AddMonths(6),
        StockInicial = stock,
        FechaIngreso = DatosIntegracion.Hoy,
    };
}
