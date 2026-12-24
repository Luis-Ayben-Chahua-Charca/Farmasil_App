using FarmasilApp.Modelo.ALV;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using static FarmasilApp.Pruebas.BaseDatos.DatosIntegracion;
using static FarmasilApp.Pruebas.BaseDatos.FlujosEntreModulosBaseDatosPruebas;

namespace FarmasilApp.Pruebas.BaseDatos;

/// <summary>
/// DEC-138 contra SQL Server: el movimiento se guarda en la transacción que cambia el stock, la suma de las unidades es el
/// stock y la baja conserva la remesa.
/// </summary>
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
public sealed class HistorialDeRemesaBaseDatosPruebas
{
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0057")]
    [Trait("Tecnica", "T-006")]
    public void CadaOperacionDejaSuMovimientoYLaSumaEsElStock()
    {
        var surtido = CrearSurtido();
        using var puesto = new PuestoDeTrabajo();
        var lotes = puesto.Servicio<LotesServicio>();
        var numero = BaseDatosIntegracion.Unico("LOT");
        var id = Entrar(lotes, surtido, numero, 20).IdLote;

        var venta = puesto.Ventas.RegistrarVenta(Carrito(puesto, surtido, (id, 4)), Efectivo);
        puesto.Ventas.EliminarVenta(puesto.Ventas.ConsultarVentas(Hoy, surtido.IdProducto).Single(fila => fila.IdVenta == venta));
        Completar(puesto, CrearOrden(puesto, surtido, (id, 5)), (id, 5));
        Corregir(lotes, surtido, id, mostrado: 15, stock: 12);
        Entrar(lotes, surtido, numero, 8, Entrar(lotes, surtido, numero, 8).PorConfirmar);
        lotes.DarDeBaja(id, 20, MotivoBaja.Vencimiento, "Fin de año");

        Assert.Equal(
            new[]
            {
                (TipoMovimientoLote.Ingreso, 20, 20),
                (TipoMovimientoLote.Venta, -4, 16),
                (TipoMovimientoLote.Restitucion, 4, 20),
                (TipoMovimientoLote.Devolucion, -5, 15),
                (TipoMovimientoLote.Ajuste, -3, 12),
                (TipoMovimientoLote.Ingreso, 8, 20),
                (TipoMovimientoLote.Baja, -20, 0),
            },
            MovimientosDe(puesto, id));
        Assert.Equal((0, Agotado), Remesa(id));

        var ultimo = lotes.Historial(id)[0];
        Assert.Equal(
            ("admin_prueba", (MotivoBaja?)MotivoBaja.Vencimiento, "Fin de año"),
            (ultimo.Usuario, ultimo.Movimiento.Motivo, ultimo.Movimiento.Detalle));
    }

    /// <summary>La regla se cumple también en <c>002_datos_prueba.sql</c>.</summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0057")]
    [Trait("Tecnica", "T-007")]
    public void EnLosDatosDePruebaLaSumaDeLosMovimientosEsElStock()
    {
        Assert.Equal(0, BaseDatosIntegracion.Escalar(
            """
            SELECT COUNT(*)
            FROM dbo.TBL_LOTES AS l
            WHERE l.numero_lote IN (N'PAR-001', N'PAR-002', N'IBU-VENC-001', N'AMO-PROX-001', N'LOR-AGOT-001', N'DIC-BLOQ-001',
                N'IBU-002', N'LOR-002')
              AND l.stock_actual <> ISNULL(
                (SELECT SUM(m.unidades) FROM dbo.TBL_MOVIMIENTOS_LOTE AS m WHERE m.id_lote = l.id_lote), 0);
            """));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0001")]
    [Trait("Tecnica", "T-012")]
    public void SiLaVentaSeRevierteNoQuedaSuMovimiento()
    {
        var surtido = CrearSurtido();
        var id = CrearRemesa(surtido, 10);
        using var puesto = new PuestoDeTrabajo(new LotesObservados
        {
            DespuesDeDescontar = _ => throw new IOException("Corte"),
        });

        Assert.Throws<IOException>(() => puesto.Ventas.RegistrarVenta(Carrito(puesto, surtido, (id, 3)), Efectivo));

        Assert.Equal((10, Disponible), Remesa(id));
        Assert.Equal(new[] { (TipoMovimientoLote.Ingreso, 10, 10) }, MovimientosDe(puesto, id));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-006")]
    public void ElCostoDeUnaEntradaSobreUnaRemesaSinCostoQuedaEnSuMovimiento()
    {
        var surtido = CrearSurtido();
        using var puesto = new PuestoDeTrabajo();
        var lotes = puesto.Servicio<LotesServicio>();
        var numero = BaseDatosIntegracion.Unico("LOT");
        var id = Entrar(lotes, surtido, numero, 100).IdLote;

        Entrar(lotes, surtido, numero, 300, Entrar(lotes, surtido, numero, 300, pagado: 90m).PorConfirmar, 90m);

        Assert.Null(lotes.Obtener(id).CostoUnitario);
        Assert.Equal(new decimal?[] { 0.3m, null }, lotes.Historial(id).Select(fila => fila.Movimiento.CostoUnitario));
    }

    /// <summary>
    /// La baja no levanta el bloqueo de la alerta: si después se corrige su stock, la remesa no vuelve a la venta hasta
    /// cerrar la alerta.
    /// </summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Tecnica", "T-006")]
    public void UnaRemesaBloqueadaDadaDeBajaSigueBloqueadaHastaCerrarSuAlerta()
    {
        var surtido = CrearSurtido();
        var id = CrearRemesa(surtido, 5);
        using var puesto = new PuestoDeTrabajo();
        var lotes = puesto.Servicio<LotesServicio>();
        var idRetiro = puesto.Alertas.Registrar(id, true, null);

        lotes.DarDeBaja(id, 5, MotivoBaja.RetiroSanitario, null);
        Assert.Equal((0, Bloqueada), Remesa(id));
        Assert.Equal(1, RetirosAbiertosDe(id));

        Corregir(lotes, surtido, id, mostrado: 0, stock: 2);
        Assert.Equal((2, Bloqueada), Remesa(id));

        Assert.Equal(MensajesAlertas.Cerrada, puesto.Alertas.Cerrar(idRetiro));
        Assert.Equal((2, Disponible), Remesa(id));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Tecnica", "T-003")]
    public void LaAlertaDeUnaVencidaSeCierraDespuesDeSuBaja()
    {
        var id = CrearRemesa(CrearSurtido(), 5, Hoy.AddDays(-1));
        using var puesto = new PuestoDeTrabajo();
        var idRetiro = puesto.Alertas.Registrar(id, false, null);

        var error = Assert.Throws<ReglaDeNegocioException>(() => puesto.Alertas.Cerrar(idRetiro));
        Assert.Equal(MensajesAlertas.RemesaVencida, error.Message);
        Assert.Equal(1, RetirosAbiertosDe(id));

        puesto.Servicio<LotesServicio>().DarDeBaja(id, 5, MotivoBaja.Vencimiento, null);

        Assert.Equal(MensajesAlertas.Cerrada, puesto.Alertas.Cerrar(idRetiro));
        Assert.Equal((0, Agotado), Remesa(id));
    }

    /// <summary>Otra computadora vende entre que se abre la ficha y se guarda: la venta no se pisa.</summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-012")]
    public void UnaVentaDespuesDeAbrirLaFichaImpideActualizarYDarDeBaja()
    {
        var surtido = CrearSurtido();
        var id = CrearRemesa(surtido, 10);
        using var almacen = new PuestoDeTrabajo();
        using var caja = new PuestoDeTrabajo();
        var lotes = almacen.Servicio<LotesServicio>();
        caja.Ventas.RegistrarVenta(Carrito(caja, surtido, (id, 3)), Efectivo);

        foreach (var accion in new Action[]
        {
            () => Corregir(lotes, surtido, id, mostrado: 10, stock: 12),
            () => lotes.DarDeBaja(id, 10, MotivoBaja.Deterioro, null),
        })
        {
            Assert.Equal(MensajesLotes.RemesaCambiada, Assert.Throws<ReglaDeNegocioException>(accion).Message);
        }

        Assert.Equal((7, Disponible), Remesa(id));
    }

    [TheoryBaseDatos]
    [InlineData("N'Venta', 2, 7, NULL, NULL", "CK_TBL_MOVIMIENTOS_LOTE_tipo_unidades")]
    [InlineData("N'Ingreso', -2, 3, NULL, NULL", "CK_TBL_MOVIMIENTOS_LOTE_tipo_unidades")]
    [InlineData("N'Ajuste', 0, 5, NULL, NULL", "CK_TBL_MOVIMIENTOS_LOTE_tipo_unidades")]
    [InlineData("N'Traslado', 1, 6, NULL, NULL", "CK_TBL_MOVIMIENTOS_LOTE_tipo_unidades")]
    [InlineData("N'Venta', -6, -1, NULL, NULL", "CK_TBL_MOVIMIENTOS_LOTE_stock_resultante")]
    [InlineData("N'Baja', -5, 0, NULL, NULL", "CK_TBL_MOVIMIENTOS_LOTE_motivo")]
    [InlineData("N'Baja', -5, 0, N'Robo', NULL", "CK_TBL_MOVIMIENTOS_LOTE_motivo")]
    [InlineData("N'Venta', -5, 0, N'Deterioro', NULL", "CK_TBL_MOVIMIENTOS_LOTE_motivo")]
    [InlineData("N'Baja', -5, 0, N'Otro', NULL", "CK_TBL_MOVIMIENTOS_LOTE_detalle_motivo")]
    [Trait("Especificacion", "ESP-0057")]
    [Trait("Tecnica", "T-001")]
    public void LaBaseRechazaUnMovimientoQueNoCorresponde(string valores, string restriccion)
    {
        var id = CrearRemesa(CrearSurtido(), 5);

        DatosDeRestricciones.Rechaza(restriccion, () => BaseDatosIntegracion.Escalar(
            $"""
            INSERT INTO dbo.TBL_MOVIMIENTOS_LOTE
                (id_lote, fecha_hora, tipo, unidades, stock_resultante, motivo, detalle_motivo, id_usuario)
            VALUES (@id, SYSDATETIME(), {valores}, 1);
            """,
            ("@id", id)));
    }

    [TheoryBaseDatos]
    [InlineData("fecha_cierre = GETDATE()")]
    [InlineData("id_usuario_cierre = 1")]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Tecnica", "T-001")]
    public void LaBaseRechazaUnCierreSinFechaOSinUsuario(string cambio)
    {
        using var puesto = new PuestoDeTrabajo();
        var idRetiro = puesto.Alertas.Registrar(CrearRemesa(CrearSurtido(), 5), true, null);

        DatosDeRestricciones.Rechaza("CK_TBL_PRODUCTOS_RETIRADOS_cierre", () => BaseDatosIntegracion.Escalar(
            $"UPDATE dbo.TBL_PRODUCTOS_RETIRADOS SET {cambio} WHERE id_retiro = @id;", ("@id", idRetiro)));
    }

    private static ResultadoAltaRemesa Entrar(
        LotesServicio lotes, Surtido surtido, string numero, int unidades, SumaRemesa? confirmada = null, decimal? pagado = null) =>
        lotes.Crear(
            surtido.IdProducto, surtido.IdProveedor, numero, Hoy.AddMonths(6), unidades, Hoy, TipoMedicamento.Generico, null,
            null, new PreciosRemesa(surtido.Precio), pagado, pagado is null ? null : unidades, confirmada);

    private static void Corregir(LotesServicio lotes, Surtido surtido, int id, int mostrado, int stock) =>
        lotes.Actualizar(
            id, mostrado, surtido.IdProveedor, NumeroLote(id), Hoy.AddMonths(6), stock, TipoMedicamento.Generico, null, null,
            new PreciosRemesa(surtido.Precio));
}
