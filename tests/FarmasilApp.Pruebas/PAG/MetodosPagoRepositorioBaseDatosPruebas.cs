using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.PAG;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.PAG;
using FarmasilApp.Pruebas.BaseDatos;

namespace FarmasilApp.Pruebas.PAG;

/// <summary>ESP-0017, ESP-0019 y ESP-0020 contra SQL Server (DEC-113): unicidad, estado y baja condicional.</summary>
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
public sealed class MetodosPagoRepositorioBaseDatosPruebas
{
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0017")]
    [Trait("Tecnica", "T-001")]
    public void CrearConUnNombreRepetidoNoGuardaOtroMetodo()
    {
        var nombre = BaseDatosIntegracion.Unico("pag");
        Crear(nombre);

        var error = Assert.Throws<ReglaDeNegocioException>(() => Crear(nombre.ToUpperInvariant()));

        Assert.Equal(MensajesMetodosPago.NombreRepetido, error.Message);
        Assert.Single(Repositorio.Consultar(nombre, null));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0019")]
    [Trait("Tecnica", "T-001")]
    public void ActualizarAUnNombreRepetidoNoCambiaElMetodo()
    {
        var ocupado = BaseDatosIntegracion.Unico("pag");
        var propio = BaseDatosIntegracion.Unico("pag");
        Crear(ocupado);
        var id = Crear(propio);

        var error = Assert.Throws<ReglaDeNegocioException>(() => Repositorio.Actualizar(id, ocupado, "Activo"));

        Assert.Equal(MensajesMetodosPago.NombreRepetido, error.Message);
        Assert.Equal(id, Assert.Single(Repositorio.Consultar(propio, null)).IdMetodoPago);
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0017")]
    [Trait("Tecnica", "T-001")]
    public void LaBaseRechazaUnEstadoFueraDeSuDominio() =>
        DatosDeRestricciones.Rechaza(
            "CK_TBL_METODOS_PAGO_estado",
            () => Repositorio.Crear(BaseDatosIntegracion.Unico("pag"), "Eliminado"));

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0020")]
    [Trait("Tecnica", "T-012")]
    public void UnMetodoSinVentasSeElimina()
    {
        var id = Crear(BaseDatosIntegracion.Unico("pag"));

        Assert.Equal(ResultadoBajaMetodoPago.Eliminado, Repositorio.DarDeBaja(id));
        Assert.Equal(0, DatosDeRestricciones.Filas("TBL_METODOS_PAGO", "id_metodo_pago", id));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0020")]
    [Trait("Tecnica", "T-007")]
    public void UnMetodoConVentasSeDesactiva()
    {
        var nombre = BaseDatosIntegracion.Unico("pag");
        var id = Crear(nombre);
        var idLote = DatosIntegracion.CrearRemesa(DatosIntegracion.CrearSurtido(), 5);
        DatosDeRestricciones.CrearVenta(idLote, idMetodoPago: id);

        Assert.Equal(ResultadoBajaMetodoPago.Desactivado, Repositorio.DarDeBaja(id));
        Assert.Equal("Inactivo", Assert.Single(Repositorio.Consultar(nombre, null)).Estado);
    }

    private static MetodosPagoRepositorio Repositorio => new(new OpcionesBaseDatos(BaseDatosIntegracion.Cadena));

    private static int Crear(string nombre) => Repositorio.Crear(nombre, "Activo");
}
