using FarmasilApp.Modelo.COT;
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

    private static CotizacionProveedor[] Propias(Surtido surtido) =>
        Repositorio.Consultar().Where(c => c.IdProducto == surtido.IdProducto).ToArray();
}
