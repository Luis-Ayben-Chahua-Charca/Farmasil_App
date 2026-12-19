using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.PRV;
using FarmasilApp.Pruebas.BaseDatos;

namespace FarmasilApp.Pruebas.PRV;

/// <summary>
/// ESP-0037 y ESP-0039 contra SQL Server (DEC-113): unicidad y formato del RUC y dominio del estado. La baja
/// condicional está en <c>BaseDatos/ProveedoresRepositorioBaseDatosPruebas</c>.
/// </summary>
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
public sealed class ProveedoresAltaBaseDatosPruebas
{
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0037")]
    [Trait("Tecnica", "T-001")]
    public void CrearConUnRucRepetidoNoGuardaOtroProveedor()
    {
        var ruc = BaseDatosIntegracion.RucUnico();
        Repositorio.Crear(Proveedor(ruc));

        var error = Assert.Throws<ReglaDeNegocioException>(() => Repositorio.Crear(Proveedor(ruc)));

        Assert.Equal(MensajesProveedores.RucRepetido, error.Message);
        Assert.Equal(1, Contar(ruc));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0039")]
    [Trait("Tecnica", "T-001")]
    public void ActualizarAUnRucRepetidoNoCambiaElProveedor()
    {
        var ocupado = BaseDatosIntegracion.RucUnico();
        var propio = BaseDatosIntegracion.RucUnico();
        Repositorio.Crear(Proveedor(ocupado));
        var id = Repositorio.Crear(Proveedor(propio));

        var error = Assert.Throws<ReglaDeNegocioException>(() => Repositorio.Actualizar(id, Proveedor(ocupado)));

        Assert.Equal(MensajesProveedores.RucRepetido, error.Message);
        Assert.Equal(propio, Repositorio.ObtenerPorId(id)!.Ruc);
    }

    [TheoryBaseDatos]
    [InlineData("2012345678")]
    [InlineData("2012345678A")]
    [InlineData("20-12345678")]
    [Trait("Especificacion", "ESP-0037")]
    [Trait("Tecnica", "T-001")]
    public void LaBaseRechazaUnRucQueNoSonOnceDigitos(string ruc) =>
        DatosDeRestricciones.Rechaza("CK_TBL_PROVEEDORES_ruc", () => Repositorio.Crear(Proveedor(ruc)));

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0037")]
    [Trait("Tecnica", "T-001")]
    public void LaBaseRechazaUnEstadoFueraDeSuDominio() =>
        DatosDeRestricciones.Rechaza(
            "CK_TBL_PROVEEDORES_estado",
            () => Repositorio.Crear(Proveedor(BaseDatosIntegracion.RucUnico(), "Eliminado")));

    private static ProveedoresRepositorio Repositorio => new(new OpcionesBaseDatos(BaseDatosIntegracion.Cadena));

    private static ProveedorEscritura Proveedor(string ruc, string estado = ProveedorEscritura.EstadoActivo) => new()
    {
        Ruc = ruc,
        RazonSocial = BaseDatosIntegracion.Unico("Proveedor"),
        Estado = estado,
    };

    private static int Contar(string ruc) => (int)BaseDatosIntegracion.Escalar(
        "SELECT COUNT(*) FROM dbo.TBL_PROVEEDORES WHERE ruc = @ruc;",
        ("@ruc", ruc))!;
}
