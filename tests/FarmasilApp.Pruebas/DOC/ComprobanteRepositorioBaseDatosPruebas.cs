using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DOC;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.DOC;
using FarmasilApp.Pruebas.BaseDatos;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Pruebas.DOC;

/// <summary>
/// ESP-0009, ESP-0010 y ESP-0012 contra SQL Server (DEC-113): el número que calcula la base, una sola nota vigente por
/// venta y dominios.
/// </summary>
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
public sealed class ComprobanteRepositorioBaseDatosPruebas
{
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Decision", "DEC-139")]
    [Trait("Tecnica", "T-006")]
    public void LaBaseNumeraLaNotaYNadiePuedeCambiarElNumero()
    {
        var venta = CrearVenta();

        var id = Registrar(venta);

        var nota = Repositorio.ObtenerPorId(id)!;
        Assert.Equal(
            ($"NV-{id:000000}", DateTime.Today, venta, "Emitido"),
            (nota.NumeroComprobante, nota.FechaEmision, nota.IdVenta, nota.EstadoDocumento));
        Assert.Equal(id, Assert.Single(Repositorio.Consultar(
            new FiltroConsultaComprobantes { NumeroComprobante = nota.NumeroComprobante, FechaEmision = DateTime.Today })).IdComprobante);
        Assert.Throws<SqlException>(() => BaseDatosIntegracion.Escalar(
            "UPDATE dbo.TBL_COMPROBANTES_TRIBUTARIOS SET numero_comprobante = N'NV-0' WHERE id_comprobante = @id;", ("@id", id)));
    }

    /// <summary>Con el valor por defecto, un apagado brusco de SQL Server puede saltar unos mil números.</summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Decision", "DEC-139")]
    [Trait("Tecnica", "T-006")]
    public void LaBaseNoReservaNumerosPorAdelantado() => Assert.Equal(0, BaseDatosIntegracion.Escalar(
        "SELECT CONVERT(INT, value) FROM sys.database_scoped_configurations WHERE name = N'IDENTITY_CACHE';"));

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-012")]
    public void UnaVentaNoAdmiteDosComprobantesEmitidos()
    {
        var venta = CrearVenta();
        Registrar(venta);

        var error = Assert.Throws<ReglaDeNegocioException>(() => Registrar(venta));

        Assert.Equal(MensajesComprobantes.VentaYaEmitida, error.Message);
        Assert.Equal(1, DatosDeRestricciones.Filas("TBL_COMPROBANTES_TRIBUTARIOS", "id_venta", venta));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0012")]
    [Trait("Tecnica", "T-007")]
    public void AnuladoElComprobanteLaVentaAdmiteOtro()
    {
        var venta = CrearVenta();
        var id = Registrar(venta);

        Assert.True(Repositorio.Anular(id));
        Assert.False(Repositorio.Anular(id));
        Registrar(venta);

        Assert.Equal(2, DatosDeRestricciones.Filas("TBL_COMPROBANTES_TRIBUTARIOS", "id_venta", venta));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0012")]
    [Trait("Tecnica", "T-001")]
    public void LaBaseRechazaUnEstadoFueraDeSuDominio()
    {
        // El repositorio solo escribe 'Emitido', por defecto, y 'Anulado'.
        var id = Registrar(CrearVenta());

        DatosDeRestricciones.Rechaza("CK_TBL_COMPROBANTES_TRIBUTARIOS_estado_documento", () => BaseDatosIntegracion.Escalar(
            "UPDATE dbo.TBL_COMPROBANTES_TRIBUTARIOS SET estado_documento = N'Borrado' WHERE id_comprobante = @id;",
            ("@id", id)));
    }

    private static ComprobanteRepositorio Repositorio => new(new OpcionesBaseDatos(BaseDatosIntegracion.Cadena));

    private static int CrearVenta() => DatosDeRestricciones.CrearVenta(
        DatosIntegracion.CrearRemesa(DatosIntegracion.CrearSurtido(), 5));

    private static int Registrar(int idVenta) => Repositorio.Registrar(DateTime.Today, idVenta);
}
