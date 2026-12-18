using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.PRV;

namespace FarmasilApp.Pruebas.BaseDatos;

/// <summary>
/// ESP-0040 y OBS-005, contra SQL Server (DEC-113): la baja condicional de un proveedor (VP-10, DEC-029) vuelve a
/// verificar las órdenes de devolución pendientes dentro de su transacción. Cada prueba crea su propio proveedor,
/// con un RUC único. DEC-117: pasar a 'Inactivo' desde la ficha (ESP-0039) exige lo mismo que la baja.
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

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0039")]
    [Trait("Tecnica", "T-012")]
    public void ConUnaOrdenPendienteLaFichaNoLoPasaAInactivo()
    {
        var id = CrearProveedor();
        CrearOrden(id, "Pendiente");

        var error = Assert.Throws<ReglaDeNegocioException>(() => Editar(id, "Inactivo", "999111222"));

        Assert.Equal(MensajesProveedores.OrdenesPendientes, error.Message);
        Assert.Equal("Activo", Estado(id));
        Assert.Null(Telefono(id));
        Assert.Equal(1, TocarSusOrdenesSinEsperar(id));
    }

    [TheoryBaseDatos]
    [InlineData(null)]
    [InlineData("Completada")]
    [InlineData("Eliminada")]
    [Trait("Especificacion", "ESP-0039")]
    [Trait("Tecnica", "T-001")]
    public void SinOrdenesPendientesLaFichaLoPasaAInactivo(string? orden)
    {
        var id = CrearProveedor();
        if (orden is not null)
        {
            CrearOrden(id, orden);
        }

        Editar(id, "Inactivo", "999111222");

        Assert.Equal("Inactivo", Estado(id));
    }

    [TheoryBaseDatos]
    [InlineData("Activo")]
    [InlineData("Inactivo")]
    [Trait("Especificacion", "ESP-0039")]
    [Trait("Tecnica", "T-001")]
    public void ConUnaOrdenPendienteSePuedeEditarSinCambiarElEstado(string estado)
    {
        var id = CrearProveedor(estado);
        CrearOrden(id, "Pendiente");

        Editar(id, estado, "999111222");

        Assert.Equal(estado, Estado(id));
        Assert.Equal("999111222", Telefono(id));
    }

    private static void Editar(int idProveedor, string estado, string telefono)
    {
        var actual = Repositorio().ObtenerPorId(idProveedor)!;

        Repositorio().Actualizar(
            idProveedor,
            new ProveedorEscritura
            {
                Ruc = actual.Ruc,
                RazonSocial = actual.RazonSocial,
                Telefono = telefono,
                Estado = estado,
            });
    }

    private static ProveedoresRepositorio Repositorio() =>
        new(new OpcionesBaseDatos(BaseDatosIntegracion.Cadena));

    private static int CrearProveedor(string estado = "Activo") =>
        (int)BaseDatosIntegracion.Escalar(
            """
            INSERT INTO dbo.TBL_PROVEEDORES (ruc, razon_social, estado)
            OUTPUT INSERTED.id_proveedor
            VALUES (@ruc, @razon, @estado);
            """,
            ("@ruc", BaseDatosIntegracion.RucUnico()),
            ("@razon", BaseDatosIntegracion.Unico("Proveedor de integracion")),
            ("@estado", estado))!;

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

    private static string? Telefono(int idProveedor) =>
        (string?)BaseDatosIntegracion.Escalar(
            "SELECT telefono FROM dbo.TBL_PROVEEDORES WHERE id_proveedor = @id;", ("@id", idProveedor));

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
