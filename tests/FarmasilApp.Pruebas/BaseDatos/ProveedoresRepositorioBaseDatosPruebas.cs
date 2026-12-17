using FarmasilApp.Modelo.PRV;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.PRV;

namespace FarmasilApp.Pruebas.BaseDatos;

/// <summary>
/// ESP-0040 y OBS-005, contra SQL Server (DEC-113): la baja condicional de un proveedor (VP-10, DEC-029) vuelve a
/// verificar las órdenes de devolución pendientes dentro de su transacción. Cada prueba crea su propio proveedor,
/// con un RUC único.
/// </summary>
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
public sealed class ProveedoresRepositorioBaseDatosPruebas
{
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0040")]
    [Trait("Tecnica", "T-012")]
    public void ConUnaOrdenPendienteNoLoEliminaNiLoDesactiva()
    {
        var id = CrearProveedor();
        CrearOrden(id, "Pendiente");

        var resultado = Repositorio().DarDeBaja(id);

        Assert.Equal(ResultadoBajaProveedor.TieneOrdenesPendientes, resultado);
        Assert.Equal("Activo", Estado(id));
        Assert.Equal(1, Ordenes(id, "Pendiente"));
        Assert.Equal(1, TocarSusOrdenesSinEsperar(id));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0040")]
    [Trait("Tecnica", "T-012")]
    public void SinReferenciasLoEliminaFisicamente()
    {
        var id = CrearProveedor();

        var resultado = Repositorio().DarDeBaja(id);

        Assert.Equal(ResultadoBajaProveedor.Eliminado, resultado);
        Assert.Null(Estado(id));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0040")]
    [Trait("Tecnica", "T-012")]
    public void ConUnaOrdenCompletadaLoDesactiva()
    {
        var id = CrearProveedor();
        CrearOrden(id, "Completada");

        var resultado = Repositorio().DarDeBaja(id);

        Assert.Equal(ResultadoBajaProveedor.Desactivado, resultado);
        Assert.Equal("Inactivo", Estado(id));
        Assert.Equal(1, Ordenes(id, "Completada"));
    }

    private static ProveedoresRepositorio Repositorio() =>
        new(new OpcionesBaseDatos(BaseDatosIntegracion.Cadena));

    private static int CrearProveedor() =>
        (int)BaseDatosIntegracion.Escalar(
            """
            INSERT INTO dbo.TBL_PROVEEDORES (ruc, razon_social, estado)
            OUTPUT INSERTED.id_proveedor
            VALUES (@ruc, @razon, N'Activo');
            """,
            ("@ruc", BaseDatosIntegracion.RucUnico()),
            ("@razon", BaseDatosIntegracion.Unico("Proveedor de integracion")))!;

    private static void CrearOrden(int idProveedor, string estado) =>
        BaseDatosIntegracion.Escalar(
            """
            INSERT INTO dbo.TBL_ORDENES_DEVOLUCION
                (fecha_creacion, motivo_devolucion, id_proveedor, estado_orden, id_usuario)
            VALUES (CAST(GETDATE() AS DATE), N'Por Vencimiento', @proveedor, @estado, @usuario);
            """,
            ("@proveedor", idProveedor),
            ("@estado", estado),
            ("@usuario", BaseDatosIntegracion.IdUsuarioSemilla));

    private static string? Estado(int idProveedor) =>
        (string?)BaseDatosIntegracion.Escalar(
            "SELECT estado FROM dbo.TBL_PROVEEDORES WHERE id_proveedor = @id;", ("@id", idProveedor));

    private static int Ordenes(int idProveedor, string estado) =>
        (int)BaseDatosIntegracion.Escalar(
            "SELECT COUNT(*) FROM dbo.TBL_ORDENES_DEVOLUCION WHERE id_proveedor = @id AND estado_orden = @estado;",
            ("@id", idProveedor),
            ("@estado", estado))!;

    /// <summary>
    /// La transacción de la baja no quedó a medias: los bloqueos UPDLOCK y HOLDLOCK sobre las órdenes del proveedor
    /// ya se liberaron, así que otra conexión las actualiza sin esperar (falla a los 2 s si siguieran tomados).
    /// </summary>
    private static int TocarSusOrdenesSinEsperar(int idProveedor) =>
        (int)BaseDatosIntegracion.Escalar(
            """
            SET LOCK_TIMEOUT 2000;
            UPDATE dbo.TBL_ORDENES_DEVOLUCION SET comentario = comentario WHERE id_proveedor = @id;
            SELECT @@ROWCOUNT;
            """,
            ("@id", idProveedor))!;
}
