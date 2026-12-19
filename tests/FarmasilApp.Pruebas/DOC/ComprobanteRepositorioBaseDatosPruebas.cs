using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DOC;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.DOC;
using FarmasilApp.Pruebas.BaseDatos;

namespace FarmasilApp.Pruebas.DOC;

/// <summary>
/// ESP-0009, ESP-0011 y ESP-0012 contra SQL Server (DEC-113): número único, un solo comprobante emitido por venta y
/// dominios.
/// </summary>
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
public sealed class ComprobanteRepositorioBaseDatosPruebas
{
    private const string Boleta = "Boleta";

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-001")]
    public void RegistrarConUnNumeroRepetidoNoGuardaOtroComprobante()
    {
        var numero = Numero();
        var venta = CrearVenta();
        Registrar(numero, CrearVenta());

        var error = Assert.Throws<ReglaDeNegocioException>(() => Registrar(numero, venta));

        Assert.Equal(MensajesComprobantes.NumeroDuplicado, error.Message);
        Assert.Equal(0, DatosDeRestricciones.Filas("TBL_COMPROBANTES_TRIBUTARIOS", "id_venta", venta));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-012")]
    public void UnaVentaNoAdmiteDosComprobantesEmitidos()
    {
        var venta = CrearVenta();
        Registrar(Numero(), venta);

        var error = Assert.Throws<ReglaDeNegocioException>(() => Registrar(Numero(), venta));

        Assert.Equal(MensajesComprobantes.VentaYaEmitida, error.Message);
        Assert.Equal(1, DatosDeRestricciones.Filas("TBL_COMPROBANTES_TRIBUTARIOS", "id_venta", venta));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0012")]
    [Trait("Tecnica", "T-007")]
    public void AnuladoElComprobanteLaVentaAdmiteOtro()
    {
        var venta = CrearVenta();
        var id = Registrar(Numero(), venta);

        Assert.True(Repositorio.Anular(id));
        Assert.False(Repositorio.Anular(id));
        Registrar(Numero(), venta);

        Assert.Equal(2, DatosDeRestricciones.Filas("TBL_COMPROBANTES_TRIBUTARIOS", "id_venta", venta));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0011")]
    [Trait("Tecnica", "T-001")]
    public void ActualizarAUnNumeroRepetidoNoCambiaElComprobante()
    {
        var ocupado = Numero();
        var propio = Numero();
        Registrar(ocupado, CrearVenta());
        var id = Registrar(propio, CrearVenta());

        var error = Assert.Throws<ReglaDeNegocioException>(
            () => Repositorio.Actualizar(id, ocupado, Boleta, DateTime.Today));

        Assert.Equal(MensajesComprobantes.NumeroDuplicado, error.Message);
        Assert.Equal(propio, Repositorio.ObtenerPorId(id)!.NumeroComprobante);
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-001")]
    public void LaBaseRechazaUnTipoFueraDeSuDominio()
    {
        var venta = CrearVenta();

        DatosDeRestricciones.Rechaza(
            "CK_TBL_COMPROBANTES_TRIBUTARIOS_tipo_comprobante",
            () => Repositorio.Registrar(Numero(), "Ticket", DateTime.Today, venta));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0012")]
    [Trait("Tecnica", "T-001")]
    public void LaBaseRechazaUnEstadoFueraDeSuDominio()
    {
        // El repositorio solo escribe 'Emitido', por defecto, y 'Anulado'.
        var id = Registrar(Numero(), CrearVenta());

        DatosDeRestricciones.Rechaza("CK_TBL_COMPROBANTES_TRIBUTARIOS_estado_documento", () => BaseDatosIntegracion.Escalar(
            "UPDATE dbo.TBL_COMPROBANTES_TRIBUTARIOS SET estado_documento = N'Borrado' WHERE id_comprobante = @id;",
            ("@id", id)));
    }

    private static ComprobanteRepositorio Repositorio => new(new OpcionesBaseDatos(BaseDatosIntegracion.Cadena));

    private static string Numero() => Guid.NewGuid().ToString("N")[..20];

    private static int CrearVenta() => DatosDeRestricciones.CrearVenta(
        DatosIntegracion.CrearRemesa(DatosIntegracion.CrearSurtido(), 5));

    private static int Registrar(string numero, int idVenta)
    {
        Repositorio.Registrar(numero, Boleta, DateTime.Today, idVenta);

        return (int)BaseDatosIntegracion.Escalar(
            "SELECT id_comprobante FROM dbo.TBL_COMPROBANTES_TRIBUTARIOS WHERE numero_comprobante = @numero;",
            ("@numero", numero))!;
    }
}
