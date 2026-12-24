using Microsoft.Data.SqlClient;

namespace FarmasilApp.Pruebas.BaseDatos;

/// <summary>
/// Apoyo de las pruebas de repositorio de cada módulo (DEC-113): comprueba qué restricción rechazó una escritura y crea
/// las filas que hacen que un registro esté en uso.
/// </summary>
internal static class DatosDeRestricciones
{
    // 547: CHECK y clave foránea. 2601 y 2627: índice único y restricción UNIQUE.
    private const int Conflicto = 547;

    /// <summary>La escritura falla por esa restricción y no por otra.</summary>
    public static void Rechaza(string restriccion, Action escritura)
    {
        var error = Assert.Throws<SqlException>(escritura);

        Assert.Contains(error.Number, new[] { Conflicto, 2601, 2627 });
        Assert.Contains(restriccion, error.Message);
    }

    /// <summary>Cantidad de filas de una tabla propia de la prueba; la tabla y la columna son literales del código.</summary>
    public static int Filas(string tabla, string columna, int id) => (int)BaseDatosIntegracion.Escalar(
        $"SELECT COUNT(*) FROM dbo.{tabla} WHERE {columna} = @id;",
        ("@id", id))!;

    /// <summary>Una venta de una línea sobre esa remesa.</summary>
    public static int CrearVenta(int idLote, int idUsuario = BaseDatosIntegracion.IdUsuarioSemilla, int idMetodoPago = 1) =>
        (int)BaseDatosIntegracion.Escalar(
            """
            DECLARE @venta TABLE (id INT);

            INSERT INTO dbo.TBL_REGISTRO_VENTAS (fecha_hora, monto_total, id_metodo_pago, id_usuario)
            OUTPUT INSERTED.id_venta INTO @venta
            VALUES (SYSDATETIME(), 1.00, @metodo, @usuario);

            INSERT INTO dbo.TBL_DETALLE_VENTAS (id_venta, id_lote, cantidad, precio_unitario, presentacion, unidades_por_presentacion)
            SELECT id, @lote, 1, 1.00, N'Unidad', 1 FROM @venta;

            SELECT id FROM @venta;
            """,
            ("@metodo", idMetodoPago),
            ("@usuario", idUsuario),
            ("@lote", idLote))!;

    public static int CrearOrdenDeDevolucion(int idProveedor, int idUsuario = BaseDatosIntegracion.IdUsuarioSemilla) =>
        (int)BaseDatosIntegracion.Escalar(
            """
            INSERT INTO dbo.TBL_ORDENES_DEVOLUCION
                (fecha_creacion, motivo_devolucion, id_proveedor, estado_orden, id_usuario)
            OUTPUT INSERTED.id_devolucion
            VALUES (CAST(GETDATE() AS DATE), N'Por Vencimiento', @proveedor, N'Completada', @usuario);
            """,
            ("@proveedor", idProveedor),
            ("@usuario", idUsuario))!;

    public static void CrearCotizacion(Surtido surtido, int idUsuario = BaseDatosIntegracion.IdUsuarioSemilla) =>
        BaseDatosIntegracion.Escalar(
            """
            INSERT INTO dbo.TBL_COTIZACIONES_PROVEEDOR
                (id_producto, id_proveedor, precio_cotizado, fecha_cotizacion, id_usuario)
            VALUES (@producto, @proveedor, 1.00, CAST(GETDATE() AS DATE), @usuario);
            """,
            ("@producto", surtido.IdProducto),
            ("@proveedor", surtido.IdProveedor),
            ("@usuario", idUsuario));
}
