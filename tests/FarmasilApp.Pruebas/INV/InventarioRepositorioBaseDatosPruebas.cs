using FarmasilApp.Modelo.INV;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.INV;
using FarmasilApp.Pruebas.BaseDatos;

namespace FarmasilApp.Pruebas.INV;

/// <summary>ESP-0005, ESP-0007 y ESP-0008 contra SQL Server (DEC-113): dominios y baja condicional.</summary>
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
public sealed class InventarioRepositorioBaseDatosPruebas
{
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0005")]
    [Trait("Tecnica", "T-001")]
    public void AdmiteElPrecioYElStockMinimoEnCero()
    {
        var surtido = DatosIntegracion.CrearSurtido();

        var id = Repositorio.Crear(Producto(surtido.IdProveedor, precio: 0m, stockMinimo: 0));

        Assert.Equal(1, DatosDeRestricciones.Filas("TBL_PRODUCTOS", "id_producto", id));
    }

    [TheoryBaseDatos]
    [InlineData(-0.01, 0, "CK_TBL_PRODUCTOS_precio_venta")]
    [InlineData(1, -1, "CK_TBL_PRODUCTOS_stock_minimo")]
    [Trait("Especificacion", "ESP-0005")]
    [Trait("Tecnica", "T-001")]
    public void LaBaseRechazaUnPrecioOUnStockMinimoNegativo(double precio, int stockMinimo, string restriccion)
    {
        var surtido = DatosIntegracion.CrearSurtido();

        DatosDeRestricciones.Rechaza(
            restriccion,
            () => Repositorio.Crear(Producto(surtido.IdProveedor, (decimal)precio, stockMinimo)));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0005")]
    [Trait("Tecnica", "T-007")]
    public void LaBaseRechazaUnProveedorQueNoExiste() =>
        DatosDeRestricciones.Rechaza(
            "FK_TBL_PRODUCTOS_TBL_PROVEEDORES",
            () => Repositorio.Crear(Producto(int.MaxValue)));

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0007")]
    [Trait("Tecnica", "T-001")]
    public void LaBaseRechazaUnEstadoFueraDeSuDominio()
    {
        // El repositorio no recibe el estado: solo lo escriben el alta por defecto y la baja.
        var surtido = DatosIntegracion.CrearSurtido();

        DatosDeRestricciones.Rechaza("CK_TBL_PRODUCTOS_estado_producto", () => BaseDatosIntegracion.Escalar(
            "UPDATE dbo.TBL_PRODUCTOS SET estado_producto = N'Retirado' WHERE id_producto = @id;",
            ("@id", surtido.IdProducto)));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0008")]
    [Trait("Tecnica", "T-012")]
    public void UnProductoSinReferenciasSeElimina()
    {
        var surtido = DatosIntegracion.CrearSurtido();

        Assert.Equal(ResultadoBajaProducto.Eliminado, Repositorio.DarDeBaja(surtido.IdProducto));
        Assert.Equal(0, DatosDeRestricciones.Filas("TBL_PRODUCTOS", "id_producto", surtido.IdProducto));
    }

    [TheoryBaseDatos]
    [InlineData("remesa")]
    [InlineData("restriccion")]
    [InlineData("lista")]
    [InlineData("cotizacion")]
    [Trait("Especificacion", "ESP-0008")]
    [Trait("Tecnica", "T-007")]
    public void UnProductoReferenciadoSeDescontinua(string referencia)
    {
        var surtido = DatosIntegracion.CrearSurtido();
        switch (referencia)
        {
            case "remesa":
                DatosIntegracion.CrearRemesa(surtido, 5);
                break;
            case "restriccion":
                BaseDatosIntegracion.Escalar(
                    """
                    INSERT INTO dbo.TBL_RESTRICCIONES_VENTA
                        (id_producto, condicion_cliente, tipo_restriccion, motivo_advertencia)
                    VALUES (@id, N'Prueba', N'Informativa', N'Prueba');
                    """,
                    ("@id", surtido.IdProducto));
                break;
            case "lista":
                BaseDatosIntegracion.Escalar(
                    "INSERT INTO dbo.TBL_LISTA_REABASTECIMIENTO (id_producto, fecha_inclusion) VALUES (@id, GETDATE());",
                    ("@id", surtido.IdProducto));
                break;
            default:
                DatosDeRestricciones.CrearCotizacion(surtido);
                break;
        }

        Assert.Equal(ResultadoBajaProducto.Descontinuado, Repositorio.DarDeBaja(surtido.IdProducto));
        Assert.Equal("Descontinuado", BaseDatosIntegracion.Escalar(
            "SELECT estado_producto FROM dbo.TBL_PRODUCTOS WHERE id_producto = @id;",
            ("@id", surtido.IdProducto)));
    }

    private static InventarioRepositorio Repositorio => new(new OpcionesBaseDatos(BaseDatosIntegracion.Cadena));

    private static ProductoEscritura Producto(int idProveedor, decimal precio = 1m, int stockMinimo = 0) => new()
    {
        Nombre = BaseDatosIntegracion.Unico("Producto"),
        AccionTerapeutica = "Prueba",
        PrecioVenta = precio,
        IdProveedor = idProveedor,
        StockMinimo = stockMinimo,
    };
}
