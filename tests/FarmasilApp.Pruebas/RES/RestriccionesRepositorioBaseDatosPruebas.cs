using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.RES;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.RES;
using FarmasilApp.Pruebas.BaseDatos;

namespace FarmasilApp.Pruebas.RES;

/// <summary>ESP-0029, ESP-0031 y ESP-0032 contra SQL Server (DEC-113): dominios, producto y desactivación.</summary>
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
public sealed class RestriccionesRepositorioBaseDatosPruebas
{
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0029")]
    [Trait("Tecnica", "T-007")]
    public void LaBaseRechazaUnProductoQueNoExiste() =>
        DatosDeRestricciones.Rechaza(
            "FK_TBL_RESTRICCIONES_VENTA_TBL_PRODUCTOS",
            () => Repositorio.Crear(Restriccion(int.MaxValue)));

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0029")]
    [Trait("Tecnica", "T-001")]
    public void LaBaseRechazaUnEstadoFueraDeSuDominio()
    {
        var idProducto = DatosIntegracion.CrearSurtido().IdProducto;

        DatosDeRestricciones.Rechaza(
            "CK_TBL_RESTRICCIONES_VENTA_estado_alerta",
            () => Repositorio.Crear(Restriccion(idProducto, "Eliminado")));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0031")]
    [Trait("Tecnica", "T-001")]
    public void LaBaseRechazaUnTipoFueraDeSuDominio()
    {
        // El repositorio recibe un enumerado, así que este valor solo puede llegar por fuera de él.
        var id = Repositorio.Crear(Restriccion(DatosIntegracion.CrearSurtido().IdProducto));

        DatosDeRestricciones.Rechaza("CK_TBL_RESTRICCIONES_VENTA_tipo_restriccion", () => BaseDatosIntegracion.Escalar(
            "UPDATE dbo.TBL_RESTRICCIONES_VENTA SET tipo_restriccion = N'Advertencia' WHERE id_restriccion = @id;",
            ("@id", id)));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0032")]
    [Trait("Tecnica", "T-007")]
    public void DesactivarConservaLaFilaYDejaDeAplicarla()
    {
        var idProducto = DatosIntegracion.CrearSurtido().IdProducto;
        var id = Repositorio.Crear(Restriccion(idProducto));

        Repositorio.Desactivar(id);

        Assert.Empty(Repositorio.RestriccionesActivas(idProducto));
        Assert.Equal(1, DatosDeRestricciones.Filas("TBL_RESTRICCIONES_VENTA", "id_restriccion", id));
    }

    private static RestriccionesRepositorio Repositorio => new(new OpcionesBaseDatos(BaseDatosIntegracion.Cadena));

    private static RestriccionEscritura Restriccion(int idProducto, string estado = "Activo") => new()
    {
        IdProducto = idProducto,
        CondicionCliente = "Prueba",
        Tipo = TipoRestriccion.Informativa,
        MotivoAdvertencia = "Prueba",
        Estado = estado,
    };
}
