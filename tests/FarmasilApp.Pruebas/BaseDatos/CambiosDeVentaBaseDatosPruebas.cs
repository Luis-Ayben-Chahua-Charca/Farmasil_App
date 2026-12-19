using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.PAG;
using FarmasilApp.Modelo.VEN;
using Microsoft.Data.SqlClient;
using static FarmasilApp.Pruebas.BaseDatos.ConcurrenciaBaseDatosPruebas;
using static FarmasilApp.Pruebas.BaseDatos.DatosIntegracion;

namespace FarmasilApp.Pruebas.BaseDatos;

/// <summary>
/// #111, contra SQL Server: actualizar (ESP-0003) y eliminar (ESP-0004) una venta cambian a la vez la venta y sus remesas,
/// o no cambian nada, y no se cruzan con la emisión de un comprobante (DEC-118).
/// </summary>
[Collection(CrucesForzados.Nombre)]
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
public sealed class CambiosDeVentaBaseDatosPruebas
{
    private const string Corte = "Se cortó la conexión a mitad de la operación.";

    private static readonly TimeSpan Limite = TimeSpan.FromSeconds(20);

    // =============================
    // Actualizar
    // =============================

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0003")]
    [Trait("Tecnica", "T-006")]
    public void ActualizarSincronizaElDetalleYAjustaElStockPorLaDiferencia()
    {
        var surtido = CrearSurtido();
        var aumenta = CrearRemesa(surtido, 10);
        var quitada = CrearRemesa(surtido, 2);
        var nueva = CrearRemesa(surtido, 5);
        using var puesto = new PuestoDeTrabajo();
        var idVenta = puesto.Ventas.RegistrarVenta(Carrito(puesto, surtido, (aumenta, 3), (quitada, 2)), Efectivo);
        Assert.Equal((0, Agotado), Remesa(quitada));
        var antes = Cabecera(idVenta);
        var idDetalle = IdDetalle(idVenta, aumenta);
        BaseDatosIntegracion.Escalar(
            "UPDATE dbo.TBL_PRODUCTOS SET precio_venta = precio_venta + 1 WHERE id_producto = @id;", ("@id", surtido.IdProducto));

        var (edicion, carrito) = Editar(puesto, idVenta);
        carrito.Quitar(quitada);
        Agregar(puesto, edicion, carrito, surtido, aumenta, 7);
        Agregar(puesto, edicion, carrito, surtido, nueva, 1);
        puesto.Ventas.ActualizarVenta(edicion, carrito, new MetodoPagoDto { IdMetodoPago = 2, Nombre = "Yape" });

        Assert.Equal((0, Agotado), Remesa(aumenta));
        Assert.Equal((2, Disponible), Remesa(quitada));
        Assert.Equal((4, Disponible), Remesa(nueva));
        // El precio del medicamento subió después de la venta: la corrección no lo cobra.
        Assert.Equal(
            new[] { (aumenta, 10, surtido.Precio), (nueva, 1, surtido.Precio) }, Detalle(idVenta));
        Assert.Equal(idDetalle, IdDetalle(idVenta, aumenta));
        Assert.Equal((antes.Fecha, antes.Usuario, surtido.Precio * 11, 2), Cabecera(idVenta));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0003")]
    [Trait("Tecnica", "T-012")]
    public void SiUnaRemesaSeQuedaSinStockLaVentaQuedaComoEstaba()
    {
        var surtido = CrearSurtido();
        var quitada = CrearRemesa(surtido, 10);
        var aumenta = CrearRemesa(surtido, 10);
        using var puesto = new PuestoDeTrabajo(new LotesObservados
        {
            // La primera ya está restituida en la transacción cuando otra conexión vacía la segunda.
            DespuesDeRestituir = _ => DejarStock(aumenta, 1),
        });
        var idVenta = puesto.Ventas.RegistrarVenta(Carrito(puesto, surtido, (quitada, 3), (aumenta, 4)), Efectivo);
        var antes = Cabecera(idVenta);
        var (edicion, carrito) = Editar(puesto, idVenta);
        carrito.Quitar(quitada);
        Agregar(puesto, edicion, carrito, surtido, aumenta, 2);

        var error = Assert.Throws<ReglaDeNegocioException>(() => puesto.Ventas.ActualizarVenta(edicion, carrito, Efectivo));

        Assert.Equal(MensajesVentas.RemesaYaNoDisponible(NumeroLote(aumenta)), error.Message);
        Assert.Equal((7, Disponible), Remesa(quitada));
        Assert.Equal((1, Disponible), Remesa(aumenta));
        Assert.Equal(antes, Cabecera(idVenta));
        Assert.Equal(new[] { (quitada, 3, surtido.Precio), (aumenta, 4, surtido.Precio) }, Detalle(idVenta));
    }

    /// <summary>Dos puestos corrigen la misma venta: el segundo no pisa lo que guardó el primero.</summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0003")]
    [Trait("Tecnica", "T-012")]
    public void LaSegundaCorreccionDeLaMismaVentaSeRechaza()
    {
        var surtido = CrearSurtido();
        var remesa = CrearRemesa(surtido, 10);
        using var caja = new PuestoDeTrabajo();
        using var oficina = new PuestoDeTrabajo();
        var idVenta = caja.Ventas.RegistrarVenta(Carrito(caja, surtido, (remesa, 3)), Efectivo);
        var (edicionCaja, carritoCaja) = Editar(caja, idVenta);
        var (edicionOficina, carritoOficina) = Editar(oficina, idVenta);
        Agregar(caja, edicionCaja, carritoCaja, surtido, remesa, 1);
        Agregar(oficina, edicionOficina, carritoOficina, surtido, remesa, 2);

        caja.Ventas.ActualizarVenta(edicionCaja, carritoCaja, Efectivo);
        var error = Assert.Throws<ReglaDeNegocioException>(
            () => oficina.Ventas.ActualizarVenta(edicionOficina, carritoOficina, Efectivo));

        Assert.Equal(MensajesVentas.VentaCambiada, error.Message);
        Assert.Equal((6, Disponible), Remesa(remesa));
        Assert.Equal(new[] { (remesa, 4, surtido.Precio) }, Detalle(idVenta));
    }

    // =============================
    // Eliminar
    // =============================

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0004")]
    [Trait("Tecnica", "T-006")]
    public void EliminarRestituyeElStockYNoDejaFilas()
    {
        var surtido = CrearSurtido();
        var parcial = CrearRemesa(surtido, 10);
        var agotada = CrearRemesa(surtido, 2);
        using var puesto = new PuestoDeTrabajo();
        var idVenta = puesto.Ventas.RegistrarVenta(Carrito(puesto, surtido, (agotada, 2), (parcial, 3)), Efectivo);

        puesto.Ventas.VerificarEliminacion(idVenta);
        puesto.Ventas.EliminarVenta(Mostrada(puesto, surtido, idVenta));

        Assert.Equal((10, Disponible), Remesa(parcial));
        Assert.Equal((2, Disponible), Remesa(agotada));
        Assert.Contains(puesto.Ventas.RemesasSugeridas(surtido.IdProducto), remesa => remesa.IdLote == agotada);
        Assert.False(Existe(idVenta));
        Assert.Empty(Detalle(idVenta));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0004")]
    [Trait("Tecnica", "T-012")]
    public void SiFallaAlRestituirLaVentaNoSeElimina()
    {
        var surtido = CrearSurtido();
        var remesa = CrearRemesa(surtido, 5);
        using var puesto = new PuestoDeTrabajo(new LotesObservados
        {
            DespuesDeRestituir = _ => throw new InvalidOperationException(Corte),
        });
        var idVenta = puesto.Ventas.RegistrarVenta(Carrito(puesto, surtido, (remesa, 2)), Efectivo);

        var error = Assert.Throws<InvalidOperationException>(
            () => puesto.Ventas.EliminarVenta(Mostrada(puesto, surtido, idVenta)));

        Assert.Equal(Corte, error.Message);
        Assert.Equal((3, Disponible), Remesa(remesa));
        Assert.Equal(new[] { (remesa, 2, surtido.Precio) }, Detalle(idVenta));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0003")]
    [Trait("Especificacion", "ESP-0004")]
    [Trait("Tecnica", "T-006")]
    public void UnComprobanteEmitidoImpideLasDosOperacionesYUnoAnuladoSoloEliminar()
    {
        var surtido = CrearSurtido();
        var remesa = CrearRemesa(surtido, 5);
        using var puesto = new PuestoDeTrabajo();
        var idVenta = puesto.Ventas.RegistrarVenta(Carrito(puesto, surtido, (remesa, 2)), Efectivo);
        Emitir(puesto, idVenta);

        Assert.Equal(MensajesVentas.ComprobanteEmitido, Rechazo(() => puesto.Ventas.IniciarActualizacion(idVenta)));
        Assert.Equal(MensajesVentas.ComprobanteAsociado, Rechazo(() => puesto.Ventas.VerificarEliminacion(idVenta)));

        puesto.Comprobantes.Anular((int)BaseDatosIntegracion.Escalar(
            "SELECT id_comprobante FROM dbo.TBL_COMPROBANTES_TRIBUTARIOS WHERE id_venta = @id;", ("@id", idVenta))!);

        var (edicion, carrito) = Editar(puesto, idVenta);
        Agregar(puesto, edicion, carrito, surtido, remesa, 1);
        puesto.Ventas.ActualizarVenta(edicion, carrito, Efectivo);
        Assert.Equal((2, Disponible), Remesa(remesa));
        Assert.Equal(
            MensajesVentas.ComprobanteAsociado,
            Rechazo(() => puesto.Ventas.EliminarVenta(Mostrada(puesto, surtido, idVenta))));
    }

    // =============================
    // Contra la emisión de un comprobante, desde otra conexión (DEC-118)
    // =============================

    /// <summary>El comprobante está insertado y sin confirmar: el cambio de la venta lo espera y se rechaza.</summary>
    [TheoryBaseDatos]
    [InlineData(true)]
    [InlineData(false)]
    [Trait("Especificacion", "ESP-0003")]
    [Trait("Especificacion", "ESP-0004")]
    [Trait("Tecnica", "T-012")]
    public void SiElComprobanteSeEstaEmitiendoElCambioEsperaYSeRechaza(bool eliminar)
    {
        var surtido = CrearSurtido();
        var remesa = CrearRemesa(surtido, 5);
        using var oficina = new PuestoDeTrabajo();
        var idVenta = oficina.Ventas.RegistrarVenta(Carrito(oficina, surtido, (remesa, 2)), Efectivo);
        var cambio = Cambio(oficina, surtido, remesa, idVenta, eliminar);

        Task<Exception?> enCurso;
        using (var conexion = BaseDatosIntegracion.Abrir())
        using (var emision = conexion.BeginTransaction())
        {
            BaseDatosIntegracion.Escalar(
                conexion,
                emision,
                """
                INSERT INTO dbo.TBL_COMPROBANTES_TRIBUTARIOS (numero_comprobante, tipo_comprobante, fecha_emision, id_venta)
                VALUES (@numero, N'Boleta', SYSDATETIME(), @venta);
                """,
                ("@numero", BaseDatosIntegracion.Unico("B")[..20]),
                ("@venta", idVenta));
            enCurso = EnOtroHilo(cambio);
            Assert.False(enCurso.Wait(TimeSpan.FromMilliseconds(500)), "El cambio no esperó al comprobante sin confirmar.");
            emision.Commit();
        }

        Assert.True(enCurso.Wait(Limite), "El cambio no terminó.");
        Assert.Equal(
            eliminar ? MensajesVentas.ComprobanteAsociado : MensajesVentas.ComprobanteEmitido,
            Assert.IsType<ReglaDeNegocioException>(enCurso.Result).Message);
        Assert.Equal((3, Disponible), Remesa(remesa));
        Assert.Equal(new[] { (remesa, 2, surtido.Precio) }, Detalle(idVenta));
    }

    /// <summary>
    /// El cambio ya revisó los comprobantes y está sin confirmar: la emisión lo espera. Después se emite sobre la venta
    /// corregida, o falla porque la venta ya no existe.
    /// </summary>
    [TheoryBaseDatos]
    [InlineData(true)]
    [InlineData(false)]
    [Trait("Especificacion", "ESP-0003")]
    [Trait("Especificacion", "ESP-0004")]
    [Trait("Tecnica", "T-012")]
    public void SiLaVentaSeEstaCambiandoLaEmisionEspera(bool eliminar)
    {
        var surtido = CrearSurtido();
        var remesa = CrearRemesa(surtido, 5);
        using var caja = new PuestoDeTrabajo();
        var idVenta = caja.Ventas.RegistrarVenta(Carrito(caja, surtido, (remesa, 2)), Efectivo);
        Task<Exception?>? emision = null;
        var espero = false;
        using var oficina = new PuestoDeTrabajo(new LotesObservados
        {
            DespuesDeRestituir = _ =>
            {
                emision = EnOtroHilo(() => caja.RepositorioComprobantes.Registrar(
                    BaseDatosIntegracion.Unico("B")[..20], "Boleta", Hoy.ToDateTime(TimeOnly.MinValue), idVenta));
                espero = !emision.Wait(TimeSpan.FromMilliseconds(500));
            },
        });

        Cambio(oficina, surtido, remesa, idVenta, eliminar)();

        Assert.NotNull(emision);
        Assert.True(emision.Wait(Limite), "La emisión no terminó.");
        Assert.True(espero, "La emisión no esperó al cambio sin confirmar.");
        if (eliminar)
        {
            Assert.IsType<SqlException>(emision.Result);
            Assert.False(Existe(idVenta));
            Assert.Equal((5, Disponible), Remesa(remesa));
        }
        else
        {
            Assert.Null(emision.Result);
            Assert.Equal(new[] { (remesa, 1, surtido.Precio) }, Detalle(idVenta));
            Assert.Equal((4, Disponible), Remesa(remesa));
        }
    }

    /// <summary>Eliminar la venta, o reducirla a una unidad, ya cargada: solo falta guardar.</summary>
    private static Action Cambio(PuestoDeTrabajo puesto, Surtido surtido, int remesa, int idVenta, bool eliminar)
    {
        if (eliminar)
        {
            var venta = Mostrada(puesto, surtido, idVenta);
            return () => puesto.Ventas.EliminarVenta(venta);
        }

        var (edicion, carrito) = Editar(puesto, idVenta);
        carrito.Quitar(remesa);
        Agregar(puesto, edicion, carrito, surtido, remesa, 1);
        return () => puesto.Ventas.ActualizarVenta(edicion, carrito, Efectivo);
    }

    private static (VentaEnEdicion Edicion, CarritoVenta Carrito) Editar(PuestoDeTrabajo puesto, int idVenta)
    {
        var edicion = puesto.Ventas.IniciarActualizacion(idVenta);
        var carrito = new CarritoVenta();
        carrito.Cargar(edicion.Lineas);
        return (edicion, carrito);
    }

    private static void Agregar(
        PuestoDeTrabajo puesto, VentaEnEdicion edicion, CarritoVenta carrito, Surtido surtido, int idLote, int cantidad) =>
        puesto.Ventas.AgregarLinea(
            carrito,
            puesto.Ventas.RemesasParaActualizar(surtido.IdProducto, edicion).Single(remesa => remesa.IdLote == idLote),
            cantidad,
            edicion);

    private static VentaDto Mostrada(PuestoDeTrabajo puesto, Surtido surtido, int idVenta) =>
        puesto.Ventas.ConsultarVentas(Hoy, surtido.IdProducto).Single(venta => venta.IdVenta == idVenta);

    private static void Emitir(PuestoDeTrabajo puesto, int idVenta) =>
        puesto.Comprobantes.Registrar("Boleta", BaseDatosIntegracion.Unico("B")[..20], Hoy.ToString("dd/MM/yyyy"), idVenta);

    private static string Rechazo(Action accion) => Assert.Throws<ReglaDeNegocioException>(accion).Message;

    private static bool Existe(int idVenta) =>
        BaseDatosIntegracion.Escalar("SELECT COUNT(*) FROM dbo.TBL_REGISTRO_VENTAS WHERE id_venta = @id;", ("@id", idVenta)) is 1;

    private static int IdDetalle(int idVenta, int idLote) =>
        (int)BaseDatosIntegracion.Escalar(
            "SELECT id_detalle_venta FROM dbo.TBL_DETALLE_VENTAS WHERE id_venta = @venta AND id_lote = @lote;",
            ("@venta", idVenta),
            ("@lote", idLote))!;

    private static (DateTime Fecha, int Usuario, decimal Monto, int Metodo) Cabecera(int idVenta)
    {
        using var conexion = BaseDatosIntegracion.Abrir();
        using var comando = new SqlCommand(
            "SELECT fecha_hora, id_usuario, monto_total, id_metodo_pago FROM dbo.TBL_REGISTRO_VENTAS WHERE id_venta = @id;",
            conexion);
        comando.Parameters.AddWithValue("@id", idVenta);

        using var lector = comando.ExecuteReader();
        Assert.True(lector.Read(), $"La venta {idVenta} no existe.");
        return (lector.GetDateTime(0), lector.GetInt32(1), lector.GetDecimal(2), lector.GetInt32(3));
    }

    private static List<(int IdLote, int Cantidad, decimal Precio)> Detalle(int idVenta)
    {
        using var conexion = BaseDatosIntegracion.Abrir();
        using var comando = new SqlCommand(
            "SELECT id_lote, cantidad, precio_unitario FROM dbo.TBL_DETALLE_VENTAS WHERE id_venta = @id ORDER BY id_lote;",
            conexion);
        comando.Parameters.AddWithValue("@id", idVenta);

        var lineas = new List<(int, int, decimal)>();
        using var lector = comando.ExecuteReader();
        while (lector.Read())
        {
            lineas.Add((lector.GetInt32(0), lector.GetInt32(1), lector.GetDecimal(2)));
        }

        return lineas;
    }
}
