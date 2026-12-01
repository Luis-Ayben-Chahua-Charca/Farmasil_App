using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DOC;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.PAG;
using FarmasilApp.Modelo.RES;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.Pruebas.DOC;
using Xunit;

namespace FarmasilApp.Pruebas.VEN;

public class VentaCompletaFlujoPruebas
{
    private static readonly DateOnly Hoy = new(2026, 11, 14);

    [Fact]
    [Trait("Issue", "104")]
    [Trait("Flujo", "VentaCompleta")]
    public void FlujoCompleto_DeCarritoYRemesaFefoHastaEmisionDeComprobante_Exitoso()
    {
        // 1. Arrange: simuladores con datos de prueba (Hoy = 2026-11-14)
        var reloj = new RelojFijo(Hoy);
        var sesion = new SesionSimulada(Rol.Administrador);
        var lotes = new LotesSimulado(reloj);
        var restricciones = new RestriccionesSimulado();
        var pagos = new PagosSimulado();
        var ventas = new VentasFalsas();
        var repositorioComprobantes = new ComprobanteRepositorioFalso();

        var servicioVentas = new VentaServicio(lotes, restricciones, pagos, sesion, reloj);
        var servicioDoc = new ComprobanteServicio(repositorioComprobantes, ventas, sesion);

        // 2. Act - Fase 1: Seleccionar remesa FEFO, método de pago y armar carrito
        var remesaFefo = servicioVentas.RemesasSugeridas(idProducto: 1).First();
        var metodoPago = servicioVentas.MetodosPagoActivos().First(m => m.Nombre == "Efectivo");
        var carrito = new CarritoVenta();

        var avisos = servicioVentas.AgregarLinea(carrito, remesaFefo, cantidad: 4);

        Assert.Equal(new[] { "Consultar dosis recomendada antes de la venta." }, avisos);
        Assert.Equal(10.00m, carrito.MontoTotal);

        // 3. Act - Fase 2: Registrar venta con datos de prueba en IVentas
        const int idVenta = 5001;
        var detalle = carrito.Lineas
            .Select(l => new DetalleVentaDto
            {
                IdLote = l.IdLote,
                NombreProducto = l.NombreMedicamento,
                NumeroLote = l.NumeroLote,
                Cantidad = l.Cantidad,
                PrecioUnitario = l.PrecioUnitario
            })
            .ToArray();

        ventas.Agregar(new VentaDto
        {
            IdVenta = idVenta,
            FechaHora = servicioVentas.FechaHoraSistema(),
            MontoTotal = carrito.MontoTotal,
            IdMetodoPago = metodoPago.IdMetodoPago,
            IdUsuario = sesion.UsuarioActual.IdUsuario,
            Detalle = detalle
        });

        // 4. Act - Fase 3: Consultar venta pendiente y emitir comprobante en DOC
        Assert.Contains(servicioDoc.ConsultarVentasPendientes(), v => v.IdVenta == idVenta);

        const string numeroBoleta = "B001-000501";
        const string fechaEmisionTexto = "14/11/2026";

        servicioDoc.Registrar(
            tipoComprobante: "Boleta",
            numeroComprobante: numeroBoleta,
            fechaEmisionTexto: fechaEmisionTexto,
            idVenta: idVenta);

        // 5. Assert - Fase 4: Verificar comprobante emitido, consistencia y salida de pendientes
        var comprobante = Assert.Single(repositorioComprobantes.Resultados);
        Assert.Equal(idVenta, comprobante.IdVenta);
        Assert.Equal("Boleta", comprobante.TipoComprobante);
        Assert.Equal(numeroBoleta, comprobante.NumeroComprobante);
        Assert.Equal(new DateTime(2026, 11, 14), comprobante.FechaEmision);
        Assert.Equal("Emitido", comprobante.EstadoDocumento);
        Assert.Contains(idVenta, repositorioComprobantes.IdsVentasConComprobanteEmitido);
        Assert.DoesNotContain(servicioDoc.ConsultarVentasPendientes(), v => v.IdVenta == idVenta);
    }
}