using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;
using static FarmasilApp.Pruebas.BaseDatos.DatosIntegracion;

namespace FarmasilApp.Pruebas.BaseDatos;

/// <summary>
/// #112: la venta completa contra SQL Server, con los mismos servicios que la aplicación y sin ningún doble, tampoco el de
/// la sesión. Recorre Usuarios, Lotes, Restricciones, Métodos de pago, Ventas y Documentación Tributaria.
/// </summary>
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
public sealed class VentaDePuntaAPuntaBaseDatosPruebas
{
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0001")]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Especificacion", "RNF-0006")]
    [Trait("Tecnica", "T-006")]
    public void DelInicioDeSesionAlComprobanteEmitido()
    {
        const string motivo = "Consultar la dosis antes de la venta.";
        var surtido = CrearSurtido();
        var lejana = CrearRemesa(surtido, 10, Hoy.AddMonths(8));
        var proxima = CrearRemesa(surtido, 3, Hoy.AddMonths(2));
        CrearRemesa(surtido, 50, Hoy.AddDays(-1));
        BaseDatosIntegracion.Escalar(
            """
            INSERT INTO dbo.TBL_RESTRICCIONES_VENTA
                (id_producto, condicion_cliente, tipo_restriccion, motivo_advertencia, estado_alerta)
            VALUES (@producto, N'Gestante', N'Informativa', @motivo, N'Activo');
            """,
            ("@producto", surtido.IdProducto),
            ("@motivo", motivo));
        using var puesto = new PuestoDeTrabajo(sesionReal: true);

        // Sin sesión no se puede ni consultar lo vendible.
        Assert.Throws<AccesoDenegadoException>(() => puesto.Ventas.MedicamentosVendibles());

        // La cuenta y la contraseña de 002_datos_prueba.sql, verificadas con el hash real.
        var sesion = puesto.Servicio<IAutenticacion>();
        sesion.IniciarSesion("tecnico_prueba", "Farmasil2026!");
        var idUsuario = puesto.Servicio<ISesion>().UsuarioActual.IdUsuario;

        // El stock vendible no cuenta la remesa vencida, y las remesas van de la primera en vencer a la última.
        var medicamento = Assert.Single(
            puesto.Ventas.MedicamentosVendibles(), m => m.IdProducto == surtido.IdProducto);
        Assert.Equal((13, surtido.Precio), (medicamento.StockVendible, medicamento.PrecioVenta));
        var remesas = puesto.Ventas.RemesasSugeridas(surtido.IdProducto);
        Assert.Equal(new[] { proxima, lejana }, remesas.Select(remesa => remesa.IdLote));

        var carrito = new CarritoVenta();
        Assert.Equal(new[] { motivo }, puesto.Ventas.AgregarLinea(carrito, remesas[0], 3));
        puesto.Ventas.AgregarLinea(carrito, remesas[1], 2);
        var yape = Assert.Single(puesto.Ventas.MetodosPagoActivos(), metodo => metodo.Nombre == "Yape");

        var idVenta = puesto.Ventas.RegistrarVenta(carrito, yape);

        Assert.Equal((0, Agotado), Remesa(proxima));
        Assert.Equal((8, Disponible), Remesa(lejana));

        // Documentación la lee por IVentas, con el medicamento y el número de lote de cada línea.
        var pendiente = Assert.Single(
            puesto.Comprobantes.ConsultarVentasPendientes(), venta => venta.IdVenta == idVenta);
        Assert.Equal(
            (surtido.Precio * 5, yape.IdMetodoPago, idUsuario),
            (pendiente.MontoTotal, pendiente.IdMetodoPago, pendiente.IdUsuario));
        Assert.Equal(
            new[] { (NumeroLote(proxima), medicamento.Nombre, 3), (NumeroLote(lejana), medicamento.Nombre, 2) },
            pendiente.Detalle.OrderBy(linea => linea.Cantidad == 2).Select(linea => (linea.NumeroLote, linea.NombreProducto, linea.Cantidad)));

        var numero = BaseDatosIntegracion.Unico("B")[..20];
        puesto.Comprobantes.Registrar("Boleta", numero, Hoy.ToString("dd/MM/yyyy"), idVenta);

        var comprobante = Assert.Single(puesto.Comprobantes.Consultar(null, numero, null));
        Assert.Equal(
            (idVenta, surtido.Precio * 5, "Emitido"),
            (comprobante.IdVenta, comprobante.MontoTotal, comprobante.EstadoDocumento));
        Assert.DoesNotContain(puesto.Comprobantes.ConsultarVentasPendientes(), venta => venta.IdVenta == idVenta);

        // El Técnico no corrige ventas, y con el comprobante emitido tampoco el Administrador.
        Assert.Throws<AccesoDenegadoException>(() => puesto.Ventas.IniciarActualizacion(idVenta));
        sesion.IniciarSesion("admin_prueba", "Farmasil2026!");
        Assert.Equal(
            MensajesVentas.ComprobanteEmitido,
            Assert.Throws<ReglaDeNegocioException>(() => puesto.Ventas.IniciarActualizacion(idVenta)).Message);

        sesion.CerrarSesion();
        Assert.Throws<AccesoDenegadoException>(() => puesto.Comprobantes.ConsultarVentasPendientes());
    }

    /// <summary>La restricción se activa con la línea ya en el carrito: hay que retirarla y confirmarla para registrar.</summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0001")]
    [Trait("Especificacion", "ESP-0029")]
    [Trait("Decision", "DEC-131")]
    [Trait("Tecnica", "T-006")]
    public void UnaBloqueanteActivadaDespuesSeConfirmaAntesDeRegistrar()
    {
        var surtido = CrearSurtido();
        var lote = CrearRemesa(surtido, 5, Hoy.AddMonths(8));
        using var puesto = new PuestoDeTrabajo();
        var remesa = Assert.Single(puesto.Ventas.RemesasSugeridas(surtido.IdProducto));
        var efectivo = Assert.Single(puesto.Ventas.MetodosPagoActivos(), metodo => metodo.Nombre == "Efectivo");
        var carrito = new CarritoVenta();
        puesto.Ventas.AgregarLinea(carrito, remesa, 2);

        var idRestriccion = (int)BaseDatosIntegracion.Escalar(
            """
            INSERT INTO dbo.TBL_RESTRICCIONES_VENTA
                (id_producto, condicion_cliente, tipo_restriccion, motivo_advertencia, estado_alerta)
            OUTPUT INSERTED.id_restriccion
            VALUES (@producto, N'Alérgico', N'Bloqueante', N'No vender si presenta alergia.', N'Activo');
            """,
            ("@producto", surtido.IdProducto))!;

        Assert.Equal(
            MensajesVentas.RestriccionSinConfirmar(remesa.NombreMedicamento),
            Assert.Throws<ReglaDeNegocioException>(() => puesto.Ventas.RegistrarVenta(carrito, efectivo)).Message);
        Assert.Equal((5, Disponible), Remesa(lote));

        carrito.Quitar(lote);
        var porConfirmar = Assert.Single(puesto.Ventas.RestriccionesPorConfirmar(carrito, remesa, 2));
        Assert.Equal((idRestriccion, "Alérgico"), (porConfirmar.IdRestriccion, porConfirmar.CondicionCliente));
        puesto.Ventas.AgregarLinea(carrito, remesa, 2, null, new[] { idRestriccion });
        var idVenta = puesto.Ventas.RegistrarVenta(carrito, efectivo);

        Assert.Equal((3, Disponible), Remesa(lote));
        var venta = Assert.Single(puesto.Ventas.ConsultarVentas(Hoy, surtido.IdProducto), v => v.IdVenta == idVenta);
        Assert.Equal("admin_prueba", puesto.Ventas.Vendedores(new[] { venta })[venta.IdUsuario]);
        Assert.Equal("Efectivo", puesto.Ventas.NombresDeMetodosPago(new[] { venta })[venta.IdMetodoPago]);
    }
}
