using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.PAG;
using FarmasilApp.Modelo.VEN;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Pruebas.BaseDatos;

/// <summary>
/// Datos propios de cada prueba de los flujos entre módulos (DEC-113) y lectura directa de las tablas, para comprobar lo
/// que quedó guardado sin pasar por el código que se prueba.
/// </summary>
internal static class DatosIntegracion
{
    public const string Disponible = "Disponible";

    public const string Agotado = "Agotado";

    public const string Bloqueada = "Bloqueado por devolucion";

    public static DateOnly Hoy => DateOnly.FromDateTime(TimeProvider.System.GetLocalNow().DateTime);

    /// <summary>La primera fila de métodos de pago de <c>002_datos_prueba.sql</c>.</summary>
    public static MetodoPagoDto Efectivo => new() { IdMetodoPago = 1, Nombre = "Efectivo" };

    /// <summary>Un proveedor activo con un medicamento suyo a la venta.</summary>
    public static Surtido CrearSurtido()
    {
        var idProveedor = (int)BaseDatosIntegracion.Escalar(
            """
            INSERT INTO dbo.TBL_PROVEEDORES (ruc, razon_social, estado)
            OUTPUT INSERTED.id_proveedor
            VALUES (@ruc, @razon, N'Activo');
            """,
            ("@ruc", BaseDatosIntegracion.RucUnico()),
            ("@razon", BaseDatosIntegracion.Unico("Proveedor")))!;

        var idProducto = (int)BaseDatosIntegracion.Escalar(
            """
            INSERT INTO dbo.TBL_PRODUCTOS
                (nombre, estado_producto, id_proveedor, stock_minimo)
            OUTPUT INSERTED.id_producto
            VALUES (@nombre, N'Disponible', @proveedor, 0);
            """,
            ("@nombre", BaseDatosIntegracion.Unico("Producto")),
            ("@proveedor", idProveedor))!;

        AsignarAccion(idProducto, "Analgesico");

        // El precio casi único permite reconocer por su monto una venta que no debía quedar.
        return new Surtido(idProveedor, idProducto, Random.Shared.Next(100_000, 1_000_000) / 100m);
    }

    /// <summary>Le agrega al medicamento una acción registrada: una de la semilla o la que creó la prueba (DEC-136).</summary>
    public static void AsignarAccion(int idProducto, string accion) =>
        BaseDatosIntegracion.Escalar(
            """
            INSERT INTO dbo.TBL_PRODUCTOS_ACCIONES (id_producto, id_accion)
            SELECT @producto, id_accion FROM dbo.TBL_ACCIONES_TERAPEUTICAS WHERE nombre = @accion;
            """,
            ("@producto", idProducto),
            ("@accion", accion));

    /// <summary>
    /// Una remesa que vence en seis meses, si no se indica otra fecha, y que se vende solo por unidad al precio del
    /// surtido, si no se indican otros precios. Sus existencias entran con un movimiento, como en la aplicación (DEC-138).
    /// </summary>
    public static int CrearRemesa(
        Surtido surtido,
        int stock,
        DateOnly? vencimiento = null,
        string estado = Disponible,
        PreciosRemesa? precios = null,
        decimal? costo = null) =>
        (int)BaseDatosIntegracion.Escalar(
            """
            INSERT INTO dbo.TBL_LOTES
                (id_producto, numero_lote, fecha_vencimiento, stock_actual, estado_lote, fecha_ingreso, id_proveedor,
                 tipo_medicamento, marca, precio_unidad, precio_blister, unidades_blister, precio_caja, unidades_caja,
                 costo_unitario)
            VALUES (@producto, @numero, @vencimiento, @stock, @estado, @ingreso, @proveedor, N'Generico', NULL,
                @precio, @blister, @en_blister, @caja, @en_caja, @costo);
            DECLARE @id INT = SCOPE_IDENTITY();
            INSERT INTO dbo.TBL_MOVIMIENTOS_LOTE (id_lote, fecha_hora, tipo, unidades, stock_resultante, costo_unitario, id_usuario)
            SELECT @id, @ingreso, N'Ingreso', @stock, @stock, @costo, 1 WHERE @stock > 0;
            SELECT @id;
            """,
            ("@producto", surtido.IdProducto),
            ("@numero", BaseDatosIntegracion.Unico("INT")),
            ("@vencimiento", (vencimiento ?? Hoy.AddMonths(6)).ToDateTime(TimeOnly.MinValue)),
            ("@stock", stock),
            ("@estado", estado),
            ("@ingreso", Hoy.AddMonths(-1).ToDateTime(TimeOnly.MinValue)),
            ("@proveedor", surtido.IdProveedor),
            ("@precio", precios?.PrecioUnidad ?? surtido.Precio),
            ("@blister", (object?)precios?.PrecioBlister ?? DBNull.Value),
            ("@en_blister", (object?)precios?.UnidadesBlister ?? DBNull.Value),
            ("@caja", (object?)precios?.PrecioCaja ?? DBNull.Value),
            ("@en_caja", (object?)precios?.UnidadesCaja ?? DBNull.Value),
            ("@costo", (object?)costo ?? DBNull.Value))!;

    /// <summary>Un carrito con esas remesas, leídas con el <see cref="ILotes"/> del puesto.</summary>
    public static CarritoVenta Carrito(PuestoDeTrabajo puesto, Surtido surtido, params (int IdLote, int Cantidad)[] lineas)
    {
        var carrito = new CarritoVenta();
        var remesas = puesto.Lotes.SugerirFefo(surtido.IdProducto).ToDictionary(remesa => remesa.IdLote);
        foreach (var (idLote, cantidad) in lineas)
        {
            carrito.Agregar(remesas[idLote], cantidad);
        }

        return carrito;
    }

    /// <summary>Otra conexión se lleva existencias de la remesa y confirma.</summary>
    public static void DejarStock(int idLote, int stock) =>
        BaseDatosIntegracion.Escalar(
            "UPDATE dbo.TBL_LOTES SET stock_actual = @stock WHERE id_lote = @id;", ("@stock", stock), ("@id", idLote));

    public static (int Stock, string Estado) Remesa(int idLote)
    {
        using var conexion = BaseDatosIntegracion.Abrir();
        using var comando = new SqlCommand(
            "SELECT stock_actual, estado_lote FROM dbo.TBL_LOTES WHERE id_lote = @id;", conexion);
        comando.Parameters.AddWithValue("@id", idLote);

        using var lector = comando.ExecuteReader();
        Assert.True(lector.Read(), $"La remesa {idLote} no existe.");
        return (lector.GetInt32(0), lector.GetString(1));
    }

    public static string NumeroLote(int idLote) =>
        (string)BaseDatosIntegracion.Escalar("SELECT numero_lote FROM dbo.TBL_LOTES WHERE id_lote = @id;", ("@id", idLote))!;

    public static int LineasDeVentaDe(int idLote) =>
        Contar("TBL_DETALLE_VENTAS WHERE id_lote = @id", idLote);

    public static int RetirosAbiertosDe(int idLote) =>
        Contar("TBL_PRODUCTOS_RETIRADOS WHERE fecha_cierre IS NULL AND id_lote = @id", idLote);

    public static int RetirosCerradosDe(int idLote) =>
        Contar("TBL_PRODUCTOS_RETIRADOS WHERE fecha_cierre IS NOT NULL AND id_lote = @id", idLote);

    /// <summary>Tipo, unidades y lo que quedó en cada movimiento de la remesa, del primero al último.</summary>
    public static (TipoMovimientoLote Tipo, int Unidades, int Quedan)[] MovimientosDe(PuestoDeTrabajo puesto, int idLote) =>
        puesto.Servicio<ILotesRepositorio>().Movimientos(idLote)
            .Reverse()
            .Select(movimiento => (movimiento.Tipo, movimiento.Unidades, movimiento.StockResultante))
            .ToArray();

    public static int OrdenesDe(int idProveedor) =>
        Contar("TBL_ORDENES_DEVOLUCION WHERE id_proveedor = @id", idProveedor);

    public static int OrdenesPendientesDe(int idProveedor) =>
        Contar("TBL_ORDENES_DEVOLUCION WHERE estado_orden = N'Pendiente' AND id_proveedor = @id", idProveedor);

    public static string EstadoOrden(int idDevolucion) =>
        (string)BaseDatosIntegracion.Escalar(
            "SELECT estado_orden FROM dbo.TBL_ORDENES_DEVOLUCION WHERE id_devolucion = @id;", ("@id", idDevolucion))!;

    public static string EstadoProveedor(int idProveedor) =>
        (string)BaseDatosIntegracion.Escalar(
            "SELECT estado FROM dbo.TBL_PROVEEDORES WHERE id_proveedor = @id;", ("@id", idProveedor))!;

    public static int VentasPorMonto(decimal monto) =>
        (int)BaseDatosIntegracion.Escalar(
            "SELECT COUNT(*) FROM dbo.TBL_REGISTRO_VENTAS WHERE monto_total = @monto;", ("@monto", monto))!;

    private static int Contar(string desdeDonde, int id) =>
        (int)BaseDatosIntegracion.Escalar($"SELECT COUNT(*) FROM dbo.{desdeDonde};", ("@id", id))!;
}

/// <summary>Un proveedor, su medicamento y el precio por unidad con que se crean sus remesas (DEC-135).</summary>
internal sealed record Surtido(int IdProveedor, int IdProducto, decimal Precio);
