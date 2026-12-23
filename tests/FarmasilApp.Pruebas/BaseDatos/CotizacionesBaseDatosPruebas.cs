using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.COT;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.REA;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.COT;

namespace FarmasilApp.Pruebas.BaseDatos;

/// <summary>Cotizaciones de proveedores contra SQL Server (ESP-0049 a ESP-0052).</summary>
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
public sealed class CotizacionesBaseDatosPruebas
{
    private static CotizacionesRepositorio Repositorio => new(new OpcionesBaseDatos(BaseDatosIntegracion.Cadena));

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0049")]
    [Trait("Especificacion", "ESP-0050")]
    [Trait("Especificacion", "ESP-0051")]
    [Trait("Especificacion", "ESP-0052")]
    [Trait("Tecnica", "T-006")]
    public void LaCotizacionSeRegistraSeConsultaSeCorrigeYSeElimina()
    {
        var surtido = DatosIntegracion.CrearSurtido();
        var hoy = DatosIntegracion.Hoy;

        Repositorio.Crear(
            surtido.IdProducto, surtido.IdProveedor, 12.34m, hoy, "2x1 en niños", BaseDatosIntegracion.IdUsuarioSemilla);
        Repositorio.Crear(surtido.IdProducto, surtido.IdProveedor, 0m, hoy, null, BaseDatosIntegracion.IdUsuarioSemilla);

        var propias = Propias(surtido);
        Assert.Equal(new[] { 12.34m, 0m }, propias.Select(c => c.Precio));
        Assert.Equal(new[] { "2x1 en niños", null }, propias.Select(c => c.Promocion));

        var primera = propias[0].IdCotizacion;
        Assert.True(Repositorio.Actualizar(primera, 99_999_999.99m, hoy.AddDays(-1), null));
        Assert.Equal(
            new CotizacionProveedor(
                primera, surtido.IdProducto, surtido.IdProveedor, 99_999_999.99m, hoy.AddDays(-1), null),
            Propias(surtido)[0]);

        Assert.True(Repositorio.Eliminar(primera));
        Assert.False(Repositorio.Eliminar(primera));
        Assert.False(Repositorio.Actualizar(primera, 1m, hoy, null));
        Assert.Single(Propias(surtido));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0050")]
    [Trait("Tecnica", "T-006")]
    public void ExportarElCsvNoEscribeEnLaBase()
    {
        var carpeta = Path.Combine(Path.GetTempPath(), $"farmasil-{Guid.NewGuid():N}");
        using var puesto = new PuestoDeTrabajo();
        var surtido = DatosIntegracion.CrearSurtido();
        Repositorio.Crear(
            surtido.IdProducto, surtido.IdProveedor, 2.50m, DatosIntegracion.Hoy, null, BaseDatosIntegracion.IdUsuarioSemilla);
        // 'Urgente': la generación automática, que otra prueba ejecuta a la vez, sube a ese valor lo que no tiene stock.
        puesto.Servicio<IReabastecimientoRepositorio>().Agregar(
            surtido.IdProducto, OrigenReabastecimiento.Manual, Prioridad.Urgente, DatosIntegracion.Hoy);
        var servicio = new CotizacionesServicio(
            Repositorio,
            puesto.Servicio<IInventario>(),
            puesto.Servicio<IProveedores>(),
            puesto.Servicio<IReabastecimiento>(),
            new ArchivoCotizaciones(carpeta, carpeta),
            new FarmasilApp.Pruebas.COT.EscenarioCotizaciones(),
            new SesionSimulada(),
            TimeProvider.System);
        var antes = Huellas(surtido);

        try
        {
            var ruta = servicio.Exportar(
                surtido.IdProveedor, new Dictionary<int, int> { [surtido.IdProducto] = surtido.IdProveedor });

            Assert.Contains("2.50", File.ReadAllText(ruta));
            Assert.Equal(antes, Huellas(surtido));
        }
        finally
        {
            if (Directory.Exists(carpeta))
            {
                Directory.Delete(carpeta, recursive: true);
            }
        }
    }

    // Cantidad de filas y suma de control de lo que hay del medicamento o del proveedor, que son propios de la prueba.
    private static string Huellas(Surtido surtido) => (string)BaseDatosIntegracion.Escalar(
        """
        SELECT CONCAT(
            (SELECT CONCAT(COUNT(*), ':', CHECKSUM_AGG(BINARY_CHECKSUM(*)))
             FROM dbo.TBL_COTIZACIONES_PROVEEDOR WHERE id_producto = @id OR id_proveedor = @proveedor),
            '|',
            (SELECT CONCAT(COUNT(*), ':', CHECKSUM_AGG(BINARY_CHECKSUM(*)))
             FROM dbo.TBL_LISTA_REABASTECIMIENTO WHERE id_producto = @id));
        """,
        ("@id", surtido.IdProducto),
        ("@proveedor", surtido.IdProveedor))!;

    private static CotizacionProveedor[] Propias(Surtido surtido) =>
        Repositorio.Consultar().Where(c => c.IdProducto == surtido.IdProducto).ToArray();
}
