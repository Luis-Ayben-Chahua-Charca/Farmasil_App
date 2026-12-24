using System.Globalization;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.INV;
using FarmasilApp.Pruebas.BaseDatos;

namespace FarmasilApp.Pruebas.INV;

/// <summary>ESP-0005 a ESP-0008 contra SQL Server (DEC-113): consulta, actualización, dominios y baja condicional.</summary>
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

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0006")]
    [Trait("Tecnica", "T-006")]
    public void ConsultarDevuelveLosDatosDelProductoConSuStockFisico()
    {
        var surtido = DatosIntegracion.CrearSurtido();
        DatosIntegracion.CrearRemesa(surtido, 5);
        DatosIntegracion.CrearRemesa(surtido, 3, DatosIntegracion.Hoy.AddDays(-1));
        var sinRemesas = DatosIntegracion.CrearSurtido();

        var producto = Assert.Single(Repositorio.Consultar(null, surtido.IdProveedor, null));

        Assert.Equal(surtido.IdProducto, producto.IdProducto);
        Assert.Equal(surtido.Precio, producto.PrecioVenta);
        Assert.Equal("Disponible", producto.EstadoProducto);
        // El stock físico cuenta también la remesa vencida (DEC-056).
        Assert.Equal(8, producto.StockFisico);
        Assert.Equal(0, Assert.Single(Repositorio.Consultar(null, sinRemesas.IdProveedor, null)).StockFisico);
    }

    [TheoryBaseDatos]
    [InlineData("50%", "50 mg")]
    [InlineData("a_b", "acb")]
    [InlineData("[x]", "x")]
    [Trait("Especificacion", "ESP-0006")]
    [Trait("Tecnica", "T-001")]
    public void LaBusquedaPorNombreTomaLosComodinesComoTexto(string fragmento, string senuelo)
    {
        var proveedor = DatosIntegracion.CrearSurtido().IdProveedor;
        var marca = BaseDatosIntegracion.Unico("m");
        var buscado = Repositorio.Crear(Producto(proveedor, nombre: $"{marca} {fragmento} fin"));
        // Coincidiría si '%', '_' o '[x]' actuaran como comodines.
        Repositorio.Crear(Producto(proveedor, nombre: $"{marca} {senuelo} fin"));

        var resultado = Repositorio.Consultar($"{marca} {fragmento}", null, null);

        Assert.Equal(buscado, Assert.Single(resultado).IdProducto);
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0006")]
    [Trait("Tecnica", "T-001")]
    public void LaBusquedaAdmiteElCodigoYSeCombinaConLosFiltros()
    {
        var surtido = DatosIntegracion.CrearSurtido();
        var accion = BaseDatosIntegracion.Unico("accion");
        var conAccion = Repositorio.Crear(Producto(surtido.IdProveedor, nombre: "Producto sin cifras", accion: accion));
        var codigo = surtido.IdProducto.ToString(CultureInfo.InvariantCulture);

        Assert.Contains(Repositorio.Consultar(codigo, null, null), p => p.IdProducto == surtido.IdProducto);
        Assert.Equal(conAccion, Assert.Single(Repositorio.Consultar(null, null, accion)).IdProducto);
        Assert.Equal(2, Repositorio.Consultar(null, surtido.IdProveedor, null).Count);
        Assert.Empty(Repositorio.Consultar(codigo, null, accion));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0006")]
    [Trait("Tecnica", "T-006")]
    public void LasListasDelFiltroNoRepitenValoresNiOfrecenAccionesEnBlanco()
    {
        var proveedor = DatosIntegracion.CrearSurtido().IdProveedor;
        var accion = BaseDatosIntegracion.Unico("accion");
        Repositorio.Crear(Producto(proveedor, accion: accion));
        Repositorio.Crear(Producto(proveedor, accion: accion));
        Repositorio.Crear(Producto(proveedor, accion: "   "));

        var acciones = Repositorio.ObtenerAccionesTerapeuticas();

        Assert.Single(acciones, a => a == accion);
        Assert.DoesNotContain(acciones, string.IsNullOrWhiteSpace);
        Assert.Single(Repositorio.ObtenerProveedores(), p => p == proveedor);
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0007")]
    [Trait("Tecnica", "T-002")]
    public void ActualizarCambiaLaFichaSinTocarElCodigoNiElEstado()
    {
        var surtido = DatosIntegracion.CrearSurtido();
        var otroProveedor = DatosIntegracion.CrearSurtido().IdProveedor;
        var cambios = Producto(otroProveedor, precio: 7.25m, stockMinimo: 4);

        Repositorio.Actualizar(surtido.IdProducto, cambios);

        var producto = Assert.Single(
            Repositorio.Consultar(null, otroProveedor, null), p => p.IdProducto == surtido.IdProducto);
        Assert.Equal(cambios.Nombre, producto.Nombre);
        Assert.Equal(cambios.AccionTerapeutica, producto.AccionTerapeutica);
        Assert.Equal(7.25m, producto.PrecioVenta);
        Assert.Equal(4, producto.StockMinimo);
        Assert.Equal("Disponible", producto.EstadoProducto);
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0007")]
    [Trait("Tecnica", "T-002")]
    public void ActualizarUnProductoQueNoExisteFalla()
    {
        var proveedor = DatosIntegracion.CrearSurtido().IdProveedor;

        Assert.Throws<InvalidOperationException>(() => Repositorio.Actualizar(int.MaxValue, Producto(proveedor)));
    }

    private static InventarioRepositorio Repositorio =>
        new(new OpcionesBaseDatos(BaseDatosIntegracion.Cadena), new ContextoTransaccionSql());

    private static ProductoEscritura Producto(
        int idProveedor,
        decimal precio = 1m,
        int stockMinimo = 0,
        string? nombre = null,
        string accion = "Prueba") => new()
    {
        Nombre = nombre ?? BaseDatosIntegracion.Unico("Producto"),
        AccionTerapeutica = accion,
        PrecioVenta = precio,
        IdProveedor = idProveedor,
        StockMinimo = stockMinimo,
    };
}
