using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DOC;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;

namespace FarmasilApp.Pruebas.DOC;

public sealed class ComprobanteAnulacionPruebas
{
    [Fact]
    [Trait("Especificacion", "ESP-0012")]
    [Trait("Tecnica", "T-007")]
    public void AnularConservaElComprobanteYLiberaLaVentaParaNuevaDocumentacion()
    {
        var repositorio = new ComprobanteRepositorioFalso
        {
            Resultados = new[] { CrearComprobante(5, 17, "NV-000005", "Emitido") },
            IdsVentasConComprobanteEmitido = new[] { 17 }
        };
        var ventas = new VentasFalsas();
        ventas.Agregar(new VentaDto { IdVenta = 17, FechaHora = new DateTime(2026, 11, 25) });
        var servicio = CrearServicio(repositorio, ventas);

        servicio.Anular(5);

        var conservado = Assert.Single(repositorio.Resultados);
        Assert.Equal(5, repositorio.UltimoIdAnulado);
        Assert.Equal("Anulado", conservado.EstadoDocumento);
        Assert.Equal(17, conservado.IdVenta);
        Assert.Contains(servicio.ConsultarVentasPendientes(), venta => venta.IdVenta == 17);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0012")]
    [Trait("Tecnica", "T-001")]
    public void UnaNotaAnuladaNoSeAnulaOtraVez()
    {
        var repositorio = new ComprobanteRepositorioFalso
        {
            Resultados = new[] { CrearComprobante(5, 17, "NV-000005", "Anulado") }
        };
        var servicio = CrearServicio(repositorio, new VentasFalsas());

        Assert.Equal(
            MensajesComprobantes.ComprobanteNoEmitido,
            Assert.Throws<ReglaDeNegocioException>(() => servicio.VerificarAnulacion(5)).Message);
        Assert.Throws<ReglaDeNegocioException>(() => servicio.Anular(5));
        Assert.Null(repositorio.UltimoIdAnulado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0012")]
    [Trait("Tecnica", "T-012")]
    public void TecnicoNoPuedeAnularComprobantes()
    {
        var repositorio = new ComprobanteRepositorioFalso
        {
            Resultados = new[] { CrearComprobante(5, 17, "NV-000005", "Emitido") }
        };
        var servicio = new ComprobanteServicio(repositorio, new VentasFalsas(), new SesionSimulada(Rol.Tecnico), TimeProvider.System);

        Assert.Throws<AccesoDenegadoException>(() => servicio.VerificarAnulacion(5));
        Assert.Throws<AccesoDenegadoException>(() => servicio.Anular(5));
        Assert.Null(repositorio.UltimoIdAnulado);
    }

    private static ComprobanteServicio CrearServicio(
        ComprobanteRepositorioFalso repositorio,
        VentasFalsas ventas) => new(repositorio, ventas, new SesionSimulada(), TimeProvider.System);

    private static ComprobanteTributario CrearComprobante(
        int idComprobante,
        int idVenta,
        string numero,
        string estado) => new()
    {
        IdComprobante = idComprobante,
        IdVenta = idVenta,
        NumeroComprobante = numero,
        FechaEmision = new DateTime(2026, 11, 20),
        EstadoDocumento = estado
    };
}
