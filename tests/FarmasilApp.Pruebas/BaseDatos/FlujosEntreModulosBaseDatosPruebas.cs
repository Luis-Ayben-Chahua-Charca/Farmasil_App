using FarmasilApp.Modelo.ALV;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DEV;
using FarmasilApp.Modelo.DOC;
using FarmasilApp.Modelo.VEN;
using Microsoft.Data.SqlClient;
using static FarmasilApp.Pruebas.BaseDatos.DatosIntegracion;

namespace FarmasilApp.Pruebas.BaseDatos;

/// <summary>
/// #263, contra SQL Server: las operaciones que escriben en las tablas de dos módulos se guardan enteras o no se guardan
/// (DEC-094). Cada flujo tiene un caso de éxito y al menos uno que falla a mitad de la transacción. Cierra PEN-039 para
/// Alertas con Lotes y Devoluciones con Lotes.
/// </summary>
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
public sealed class FlujosEntreModulosBaseDatosPruebas
{
    private const string Corte = "Se cortó la conexión a mitad de la operación.";

    // =============================
    // Ventas con Lotes
    // =============================

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0001")]
    [Trait("Tecnica", "T-006")]
    public void RegistrarLaVentaGuardaCabeceraDetalleYDescuentaCadaRemesa()
    {
        var surtido = CrearSurtido();
        var parcial = CrearRemesa(surtido, 10);
        var total = CrearRemesa(surtido, 2);
        using var puesto = new PuestoDeTrabajo();

        var idVenta = puesto.Ventas.RegistrarVenta(Carrito(puesto, surtido, (total, 2), (parcial, 3)), Efectivo);

        Assert.Equal((7, Disponible), Remesa(parcial));
        Assert.Equal((0, Agotado), Remesa(total));
        Assert.Equal(
            surtido.Precio * 5,
            BaseDatosIntegracion.Escalar(
                "SELECT monto_total FROM dbo.TBL_REGISTRO_VENTAS WHERE id_venta = @id;", ("@id", idVenta)));
        Assert.Equal(
            2,
            BaseDatosIntegracion.Escalar(
                "SELECT COUNT(*) FROM dbo.TBL_DETALLE_VENTAS WHERE id_venta = @id AND id_lote IN (@a, @b);",
                ("@id", idVenta), ("@a", parcial), ("@b", total)));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0001")]
    [Trait("Tecnica", "T-012")]
    public void SiLaSegundaRemesaSeQuedaSinStockNoQuedaNadaDeLaVenta()
    {
        var surtido = CrearSurtido();
        var primera = CrearRemesa(surtido, 10);
        var segunda = CrearRemesa(surtido, 10);
        using var puesto = new PuestoDeTrabajo(new LotesObservados
        {
            // La primera ya está descontada en la transacción cuando otra conexión vacía la segunda.
            DespuesDeDescontar = _ => DejarStock(segunda, 1),
        });

        var error = Assert.Throws<ReglaDeNegocioException>(() =>
            puesto.Ventas.RegistrarVenta(Carrito(puesto, surtido, (primera, 3), (segunda, 4)), Efectivo));

        Assert.Equal(MensajesVentas.RemesaYaNoDisponible(NumeroLote(segunda)), error.Message);
        Assert.Equal((10, Disponible), Remesa(primera));
        Assert.Equal((1, Disponible), Remesa(segunda));
        SinVenta(surtido.Precio * 7, primera, segunda);
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0001")]
    [Trait("Tecnica", "T-012")]
    public void SiUnaRemesaYaNoExisteNoQuedaNadaDeLaVenta()
    {
        var surtido = CrearSurtido();
        var primera = CrearRemesa(surtido, 10);
        var borrada = CrearRemesa(surtido, 10);
        var borrar = false;
        using var puesto = new PuestoDeTrabajo(new LotesObservados
        {
            // Entre la verificación y la transacción se borra la remesa de la segunda línea.
            DespuesDeSugerirFefo = () =>
            {
                if (borrar)
                {
                    BaseDatosIntegracion.Escalar(
                        "DELETE FROM dbo.TBL_MOVIMIENTOS_LOTE WHERE id_lote = @id; DELETE FROM dbo.TBL_LOTES WHERE id_lote = @id;",
                        ("@id", borrada));
                }
            },
        });
        var carrito = Carrito(puesto, surtido, (primera, 3), (borrada, 4));
        var numero = NumeroLote(borrada);
        borrar = true;

        // La primera ya está descontada en la transacción cuando falta la segunda.
        var error = Assert.Throws<ReglaDeNegocioException>(() => puesto.Ventas.RegistrarVenta(carrito, Efectivo));

        Assert.Equal(MensajesVentas.RemesaYaNoDisponible(numero), error.Message);
        Assert.Equal((10, Disponible), Remesa(primera));
        SinVenta(surtido.Precio * 7, primera);
    }

    // =============================
    // Alertas con Lotes (PEN-039)
    // =============================

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0014")]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Tecnica", "T-006")]
    public void ElRetiroBloqueaLaRemesaYAlCerrarElUltimoSeLibera()
    {
        var remesa = CrearRemesa(CrearSurtido(), 5);
        using var puesto = new PuestoDeTrabajo();

        var primero = puesto.Alertas.Registrar(remesa, true, null);
        var segundo = puesto.Alertas.Registrar(remesa, false, "DIGEMID-263");

        Assert.Equal((5, Bloqueada), Remesa(remesa));
        Assert.Equal(2, RetirosAbiertosDe(remesa));

        Assert.Equal(MensajesAlertas.CerradaConOtrosRetiros, puesto.Alertas.Cerrar(primero));
        Assert.Equal((5, Bloqueada), Remesa(remesa));

        Assert.Equal(MensajesAlertas.Cerrada, puesto.Alertas.Cerrar(segundo));
        Assert.Equal((5, Disponible), Remesa(remesa));
        Assert.Equal((0, 2), (RetirosAbiertosDe(remesa), RetirosCerradosDe(remesa)));

        var cerradas = puesto.Alertas.Consultar(filtroEstado: EstadosAlerta.Cerrados).Alertas
            .Where(alerta => alerta.IdLote == remesa)
            .ToArray();
        Assert.Equal(new int?[] { primero, segundo }, cerradas.Select(alerta => alerta.IdRetiro).Order());
        Assert.All(cerradas, alerta => Assert.Equal(((DateOnly?)Hoy, "admin_prueba"), (alerta.FechaCierre, alerta.CerradaPor)));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0014")]
    [Trait("Tecnica", "T-012")]
    public void SiFallaDespuesDeBloquearNoQuedaElRetiroNiElBloqueo()
    {
        var remesa = CrearRemesa(CrearSurtido(), 5);
        var bloqueadaDentro = false;
        using var puesto = new PuestoDeTrabajo(new LotesObservados
        {
            DespuesDeBloquear = _ =>
            {
                bloqueadaDentro = true;
                throw new IOException(Corte);
            },
        });

        Assert.Throws<IOException>(() => puesto.Alertas.Registrar(remesa, true, null));

        Assert.True(bloqueadaDentro);
        Assert.Equal((5, Disponible), Remesa(remesa));
        Assert.Equal(0, RetirosAbiertosDe(remesa));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Tecnica", "T-012")]
    public void SiFallaDespuesDeLiberarSigueElRetiroYElBloqueo()
    {
        var remesa = CrearRemesa(CrearSurtido(), 5);
        var liberadaDentro = false;
        using var puesto = new PuestoDeTrabajo(new LotesObservados
        {
            DespuesDeLiberar = _ =>
            {
                liberadaDentro = true;
                throw new IOException(Corte);
            },
        });
        var idRetiro = puesto.Alertas.Registrar(remesa, true, null);

        Assert.Throws<IOException>(() => puesto.Alertas.Cerrar(idRetiro));

        Assert.True(liberadaDentro);
        Assert.Equal((5, Bloqueada), Remesa(remesa));
        Assert.Equal(1, RetirosAbiertosDe(remesa));
    }

    // =============================
    // Devoluciones con Lotes (PEN-039)
    // =============================

    /// <summary>Devoluciones nunca bloquea: el bloqueo lo pone la alerta (ESP-0014) y se conserva al despachar (DEC-034).</summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-006")]
    public void LaRemesaBloqueadaPorUnaAlertaSePideYSeDescuentaAlCompletarLaOrden()
    {
        var surtido = CrearSurtido();
        var remesa = CrearRemesa(surtido, 5);
        using var puesto = new PuestoDeTrabajo();
        puesto.Alertas.Registrar(remesa, true, null);

        var idOrden = CrearOrden(puesto, surtido, (remesa, 5));

        Assert.Equal("Pendiente", EstadoOrden(idOrden));
        Assert.Equal((5, Bloqueada), Remesa(remesa));
        var pendiente = Assert.Single(puesto.Servicio<IDevoluciones>().OrdenesPendientesDeRemesa(remesa));
        Assert.Equal((idOrden, Hoy, 5), (pendiente.IdDevolucion, pendiente.FechaCreacion, pendiente.CantidadDevolver));

        Completar(puesto, idOrden, (remesa, 5));

        Assert.Equal("Completada", EstadoOrden(idOrden));
        Assert.Equal((0, Bloqueada), Remesa(remesa));
        Assert.Empty(puesto.Servicio<IDevoluciones>().OrdenesPendientesDeRemesa(remesa));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-012")]
    public void SiLaSegundaRemesaSeQuedaSinStockLaOrdenSigueIgual()
    {
        var surtido = CrearSurtido();
        var primera = CrearRemesa(surtido, 10);
        var segunda = CrearRemesa(surtido, 10);
        using var puesto = new PuestoDeTrabajo(new LotesObservados
        {
            DespuesDeDescontar = _ => DejarStock(segunda, 1),
        });
        var idOrden = CrearOrden(puesto, surtido, (primera, 1), (segunda, 1));

        var error = Assert.Throws<ReglaDeNegocioException>(
            () => Completar(puesto, idOrden, (primera, 3), (segunda, 4)));

        Assert.Equal(MensajesDevolucion.StockInsuficienteParaCompletar(NumeroLote(segunda)), error.Message);
        Assert.Equal((10, Disponible), Remesa(primera));
        Assert.Equal((1, Disponible), Remesa(segunda));
        Assert.Equal("Pendiente", EstadoOrden(idOrden));
        Assert.Equal(
            new[] { 1, 1 },
            puesto.Devoluciones.Obtener(idOrden).Detalle.Select(linea => linea.CantidadDevolver));
    }

    // =============================
    // Comprobantes con Ventas
    // =============================

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-006")]
    public void ElComprobanteMuestraElMontoDeLaVenta()
    {
        var (puesto, idVenta, monto) = VentaRegistrada();
        using (puesto)
        {
            var id = puesto.Comprobantes.Registrar(idVenta);

            var comprobante = Assert.Single(puesto.Comprobantes.Consultar($"NV-{id:000000}", null));
            Assert.Equal((idVenta, monto, "Emitido"), (comprobante.IdVenta, comprobante.MontoTotal, comprobante.EstadoDocumento));
            Assert.DoesNotContain(puesto.Comprobantes.ConsultarVentasPendientes(), venta => venta.IdVenta == idVenta);
        }
    }

    /// <summary>La validación del servicio puede llegar tarde: el segundo comprobante lo rechaza el índice de la base.</summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-012")]
    public void LaBaseRechazaUnSegundoComprobanteEmitidoDeLaMismaVenta()
    {
        var (puesto, idVenta, _) = VentaRegistrada();
        using (puesto)
        {
            var primero = puesto.Comprobantes.Registrar(idVenta);

            var error = Assert.Throws<ReglaDeNegocioException>(() => puesto.RepositorioComprobantes.Registrar(
                Hoy.ToDateTime(TimeOnly.MinValue), idVenta));

            Assert.Equal(MensajesComprobantes.VentaYaEmitida, error.Message);
            Assert.Equal(
                $"NV-{primero:000000}",
                BaseDatosIntegracion.Escalar(
                    "SELECT STRING_AGG(numero_comprobante, ',') FROM dbo.TBL_COMPROBANTES_TRIBUTARIOS WHERE id_venta = @id;",
                    ("@id", idVenta)));
        }
    }

    private static void SinVenta(decimal monto, params int[] remesas)
    {
        Assert.All(remesas, idLote => Assert.Equal(0, LineasDeVentaDe(idLote)));
        Assert.Equal(0, VentasPorMonto(monto));
    }

    private static (PuestoDeTrabajo Puesto, int IdVenta, decimal Monto) VentaRegistrada()
    {
        var surtido = CrearSurtido();
        var remesa = CrearRemesa(surtido, 5);
        var puesto = new PuestoDeTrabajo();
        return (puesto, puesto.Ventas.RegistrarVenta(Carrito(puesto, surtido, (remesa, 2)), Efectivo), surtido.Precio * 2);
    }

    internal static int CrearOrden(PuestoDeTrabajo puesto, Surtido surtido, params (int IdLote, int Cantidad)[] lineas) =>
        puesto.Devoluciones.Crear(
            surtido.IdProveedor, Hoy, OrdenDevolucion.MotivoPorVencimiento, null, Lineas(lineas));

    internal static void Completar(PuestoDeTrabajo puesto, int idOrden, params (int IdLote, int Cantidad)[] lineas) =>
        puesto.Devoluciones.Actualizar(
            idOrden, OrdenDevolucion.MotivoPorVencimiento, null, OrdenDevolucion.EstadoCompletada, Lineas(lineas));

    private static LineaDevolucionEscritura[] Lineas((int IdLote, int Cantidad)[] lineas) =>
        lineas.Select(l => new LineaDevolucionEscritura { IdLote = l.IdLote, CantidadDevolver = l.Cantidad }).ToArray();
}
