using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DEV;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.ALV;
using FarmasilApp.Persistencia.DEV;
using FarmasilApp.Persistencia.VEN;
using Microsoft.Data.SqlClient;
using static FarmasilApp.Pruebas.BaseDatos.ConcurrenciaBaseDatosPruebas;
using static FarmasilApp.Pruebas.BaseDatos.DatosIntegracion;
using static FarmasilApp.Pruebas.BaseDatos.FlujosEntreModulosBaseDatosPruebas;

namespace FarmasilApp.Pruebas.BaseDatos;

/// <summary>
/// #274, DEC-119, contra SQL Server: leer no se interbloquea con una escritura en curso ni mezcla lo de antes con lo de
/// después, y ninguna operación deja su nivel de aislamiento en la conexión del pool. Los cruces se fuerzan.
/// </summary>
[Collection(CrucesForzados.Nombre)]
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
[Trait("Tecnica", "T-012")]
public sealed class AislamientoBaseDatosPruebas
{
    private const int ReadCommitted = 2;

    private static readonly TimeSpan Limite = TimeSpan.FromSeconds(20);

    /// <summary>Lo que se espera a que una lectura que se bloquea llegue hasta la fila ocupada.</summary>
    private static readonly TimeSpan Cruce = TimeSpan.FromSeconds(1);

    private static OpcionesBaseDatos Opciones => new(BaseDatosIntegracion.Cadena);

    private static VentasRepositorio Ventas => new(Opciones, new ContextoTransaccionSql());

    private static DevolucionesRepositorio Devoluciones => new(Opciones, new ContextoTransaccionSql());

    // =============================
    // La conexión vuelve al pool en READ COMMITTED
    // =============================

    [TheoryBaseDatos]
    [InlineData("VEN: transacción")]
    [InlineData("VEN: transacción que falla")]
    [InlineData("VEN: Consultar")]
    [InlineData("VEN: Obtener")]
    [InlineData("DEV: transacción")]
    [InlineData("DEV: transacción que falla")]
    [InlineData("DEV: Consultar")]
    [InlineData("DEV: ObtenerPorId")]
    [InlineData("ALV: transacción")]
    [InlineData("ALV: transacción que falla")]
    public void LaConexionVuelveAlPoolEnReadCommitted(string operacion)
    {
        // Un pool propio de una sola conexión: la que se abre después es la misma que usó la operación.
        var cadena = new SqlConnectionStringBuilder(BaseDatosIntegracion.Cadena)
        {
            ApplicationName = BaseDatosIntegracion.Unico("pool"),
            MaxPoolSize = 1,
        }.ConnectionString;
        var opciones = new OpcionesBaseDatos(cadena);
        var ventas = new VentasRepositorio(opciones, new ContextoTransaccionSql());
        var devoluciones = new DevolucionesRepositorio(opciones, new ContextoTransaccionSql());
        var alertas = new AlertasRepositorio(opciones, new ContextoTransaccionSql());
        var antes = Sesion(cadena);

        switch (operacion)
        {
            case "VEN: transacción": ventas.EjecutarTransaccion(_ => 0); break;
            case "VEN: transacción que falla": Falla(() => ventas.EjecutarTransaccion<int>(_ => throw new TimeoutException())); break;
            case "VEN: Consultar": ventas.Consultar(null, null, new[] { 1 }, null); break;
            case "VEN: Obtener": ventas.Obtener(1); break;
            case "DEV: transacción": devoluciones.EjecutarTransaccion(_ => 0); break;
            case "DEV: transacción que falla": Falla(() => devoluciones.EjecutarTransaccion<int>(_ => throw new TimeoutException())); break;
            case "DEV: Consultar": devoluciones.Consultar(null); break;
            case "DEV: ObtenerPorId": devoluciones.ObtenerPorId(1); break;
            case "ALV: transacción": alertas.EjecutarTransaccion(_ => 0); break;
            case "ALV: transacción que falla": Falla(() => alertas.EjecutarTransaccion<int>(_ => throw new TimeoutException())); break;
            default: throw new ArgumentOutOfRangeException(nameof(operacion), operacion, null);
        }

        Assert.Equal((antes.Id, ReadCommitted), Sesion(cadena));
    }

    // =============================
    // Leer una venta mientras se cambia
    // =============================

    /// <summary>La eliminación borró el detalle y todavía no la cabecera: es el cruce de OBS-056.</summary>
    [TheoryBaseDatos]
    [InlineData(true)]
    [InlineData(false)]
    [Trait("Especificacion", "ESP-0002")]
    [Trait("Especificacion", "ESP-0009")]
    public void LeerVentasNoEsperaNiCancelaLaEliminacionEnCurso(bool todas)
    {
        var (idVenta, remesa, precio) = VentaDeDosUnidades();
        Task<(VentaGuardada? Venta, Exception? Error)> lectura;
        bool termino;

        using (var conexion = BaseDatosIntegracion.Abrir())
        using (var eliminacion = conexion.BeginTransaction())
        {
            BaseDatosIntegracion.Escalar(
                conexion, eliminacion, "DELETE FROM dbo.TBL_DETALLE_VENTAS WHERE id_venta = @id;", ("@id", idVenta));
            lectura = Leyendo(() => LeerVenta(idVenta, todas));
            termino = lectura.Wait(Cruce);
            BaseDatosIntegracion.Escalar(
                conexion, eliminacion, "DELETE FROM dbo.TBL_REGISTRO_VENTAS WHERE id_venta = @id;", ("@id", idVenta));
            eliminacion.Commit();
        }

        Assert.True(lectura.Wait(Limite), "La lectura no terminó.");
        Assert.Null(lectura.Result.Error);
        Assert.True(termino, "La lectura esperó a la eliminación sin confirmar.");
        Assert.Equal(new[] { new LineaGuardada(remesa, Presentacion.Unidad, 1, 2, precio) }, lectura.Result.Venta!.Lineas);
        Assert.Null(LeerVenta(idVenta, todas));
    }

    /// <summary>El cambio se confirma entre las dos consultas de la lectura: cabecera y líneas siguen correspondiendo.</summary>
    [TheoryBaseDatos]
    [InlineData(true)]
    [InlineData(false)]
    [Trait("Especificacion", "ESP-0002")]
    [Trait("Especificacion", "ESP-0003")]
    public void LaVentaLeidaNoMezclaLaCabeceraDeAntesConLasLineasDeDespues(bool todas)
    {
        var (idVenta, remesa, precio) = VentaDeDosUnidades();
        Task<(VentaGuardada? Venta, Exception? Error)> lectura;

        using (var conexion = BaseDatosIntegracion.Abrir())
        using (var cambio = conexion.BeginTransaction())
        {
            BaseDatosIntegracion.Escalar(
                conexion, cambio, "UPDATE dbo.TBL_DETALLE_VENTAS SET cantidad = 1 WHERE id_venta = @id;", ("@id", idVenta));
            lectura = Leyendo(() => LeerVenta(idVenta, todas));
            lectura.Wait(Cruce);
            BaseDatosIntegracion.Escalar(
                conexion,
                cambio,
                "UPDATE dbo.TBL_REGISTRO_VENTAS SET monto_total = @monto WHERE id_venta = @id;",
                ("@monto", precio),
                ("@id", idVenta));
            cambio.Commit();
        }

        Assert.True(lectura.Wait(Limite), "La lectura no terminó.");
        Assert.Null(lectura.Result.Error);
        Corresponde(lectura.Result.Venta!);

        var despues = LeerVenta(idVenta, todas)!;
        Corresponde(despues);
        Assert.Equal(new[] { new LineaGuardada(remesa, Presentacion.Unidad, 1, 1, precio) }, despues.Lineas);
    }

    /// <summary>Dos ventas distintas no comparten nada: con SERIALIZABLE, una de las dos se cancelaba (1205).</summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0004")]
    public void EliminarDosVentasDistintasALaVezNoCancelaNinguna()
    {
        using var cruce = new Barrier(2);
        using var caja = new PuestoDeTrabajo(new LotesObservados { DespuesDeRestituir = _ => cruce.SignalAndWait(Limite) });
        using var oficina = new PuestoDeTrabajo(new LotesObservados { DespuesDeRestituir = _ => cruce.SignalAndWait(Limite) });
        var (deCaja, deOficina) = (VentaDeDosUnidades().IdVenta, VentaDeDosUnidades().IdVenta);
        var ventas = caja.Ventas.ConsultarVentas(Hoy, null);

        var primera = EnOtroHilo(() => caja.Ventas.EliminarVenta(ventas.Single(venta => venta.IdVenta == deCaja)));
        var segunda = EnOtroHilo(() => oficina.Ventas.EliminarVenta(ventas.Single(venta => venta.IdVenta == deOficina)));

        Assert.True(Task.WaitAll(new Task[] { primera, segunda }, Limite + Limite), "Las eliminaciones no terminaron.");
        Assert.Null(primera.Result);
        Assert.Null(segunda.Result);
        Assert.Null(Ventas.Obtener(deCaja));
        Assert.Null(Ventas.Obtener(deOficina));
    }

    // =============================
    // Leer una orden de devolución mientras se cambia
    // =============================

    /// <summary>La eliminación borró el detalle y todavía no marcó la orden.</summary>
    [TheoryBaseDatos]
    [InlineData(true)]
    [InlineData(false)]
    [Trait("Especificacion", "ESP-0026")]
    [Trait("Especificacion", "ESP-0028")]
    public void LeerOrdenesNoEsperaNiCancelaLaEliminacionEnCurso(bool todas)
    {
        using var puesto = new PuestoDeTrabajo();
        var (idOrden, remesa) = OrdenPendiente(puesto);
        Task<(OrdenDevolucionRegistro? Orden, Exception? Error)> lectura;
        bool termino;

        using (var conexion = BaseDatosIntegracion.Abrir())
        using (var eliminacion = conexion.BeginTransaction())
        {
            BaseDatosIntegracion.Escalar(
                conexion, eliminacion, "DELETE FROM dbo.TBL_DETALLE_DEVOLUCION WHERE id_devolucion = @id;", ("@id", idOrden));
            lectura = Leyendo(() => LeerOrden(idOrden, todas));
            termino = lectura.Wait(Cruce);
            BaseDatosIntegracion.Escalar(
                conexion,
                eliminacion,
                "UPDATE dbo.TBL_ORDENES_DEVOLUCION SET estado_orden = N'Eliminada' WHERE id_devolucion = @id;",
                ("@id", idOrden));
            eliminacion.Commit();
        }

        Assert.True(lectura.Wait(Limite), "La lectura no terminó.");
        Assert.Null(lectura.Result.Error);
        Assert.True(termino, "La lectura esperó a la eliminación sin confirmar.");
        Assert.Equal("Pendiente", lectura.Result.Orden!.EstadoOrden);
        Assert.Equal(new[] { (remesa, 2) }, lectura.Result.Orden.Detalle.Select(linea => (linea.IdLote, linea.CantidadDevolver)));
    }

    /// <summary>
    /// Con el detalle ocupado por otra conexión, la edición espera sin haber tocado la orden: quien busca órdenes
    /// pendientes de la remesa puede terminar. Si tocara antes la orden, la búsqueda y la edición se esperarían entre sí.
    /// </summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0027")]
    public void LaEdicionDeUnaOrdenEscribeElDetalleAntesQueLaOrden()
    {
        using var puesto = new PuestoDeTrabajo();
        var (idOrden, remesa) = OrdenPendiente(puesto);
        Task<Exception?> edicion;
        Task<Exception?> busqueda;
        bool termino;

        using (var conexion = BaseDatosIntegracion.Abrir())
        using (var ocupada = conexion.BeginTransaction())
        {
            BaseDatosIntegracion.Escalar(
                conexion,
                ocupada,
                "SELECT COUNT(*) FROM dbo.TBL_DETALLE_DEVOLUCION WITH (UPDLOCK, ROWLOCK) WHERE id_devolucion = @id;",
                ("@id", idOrden));
            edicion = EnOtroHilo(() => Completar(puesto, idOrden, (remesa, 2)));
            Assert.False(edicion.Wait(Cruce), "La edición no esperó al detalle ocupado.");
            busqueda = EnOtroHilo(() => Assert.Single(new DevolucionesContrato(Opciones).OrdenesPendientesDeRemesa(remesa)));
            termino = busqueda.Wait(Cruce + Cruce);
            ocupada.Commit();
        }

        Assert.True(Task.WaitAll(new Task[] { edicion, busqueda }, Limite), "Las operaciones no terminaron.");
        Assert.Null(edicion.Result);
        Assert.Null(busqueda.Result);
        Assert.True(termino, "La búsqueda esperó a una orden que la edición todavía no debía tocar.");
        Assert.Equal("Completada", EstadoOrden(idOrden));
    }

    private static (int IdVenta, int Remesa, decimal Precio) VentaDeDosUnidades()
    {
        var surtido = CrearSurtido();
        var remesa = CrearRemesa(surtido, 5);
        using var puesto = new PuestoDeTrabajo();
        return (puesto.Ventas.RegistrarVenta(Carrito(puesto, surtido, (remesa, 2)), Efectivo), remesa, surtido.Precio);
    }

    private static (int IdOrden, int Remesa) OrdenPendiente(PuestoDeTrabajo puesto)
    {
        var surtido = CrearSurtido();
        var remesa = CrearRemesa(surtido, 5);
        return (CrearOrden(puesto, surtido, (remesa, 2)), remesa);
    }

    /// <summary>Como <c>IVentas.ConsultarVentas</c>, que usa Comprobantes, o como la ficha de una sola venta.</summary>
    private static VentaGuardada? LeerVenta(int idVenta, bool todas) => todas
        ? Ventas.Consultar(null, null, null, null).SingleOrDefault(venta => venta.IdVenta == idVenta)
        : Ventas.Obtener(idVenta);

    private static OrdenDevolucionRegistro? LeerOrden(int idOrden, bool todas) => todas
        ? Devoluciones.Consultar(null).SingleOrDefault(orden => orden.IdDevolucion == idOrden)
        : Devoluciones.ObtenerPorId(idOrden);

    private static void Corresponde(VentaGuardada venta) =>
        Assert.Equal(venta.MontoTotal, venta.Lineas.Sum(linea => linea.Cantidad * linea.PrecioUnitario));

    private static Task<(T? Valor, Exception? Error)> Leyendo<T>(Func<T?> lectura)
        where T : class =>
        Task.Factory.StartNew<(T?, Exception?)>(
            () =>
            {
                T? valor = null;
                var error = Record.Exception(() => { valor = lectura(); });
                return (valor, error);
            },
            CancellationToken.None,
            TaskCreationOptions.LongRunning,
            TaskScheduler.Default);

    private static void Falla(Action accion) => Assert.Throws<TimeoutException>(accion);

    private static (int Id, int Nivel) Sesion(string cadena)
    {
        using var conexion = new SqlConnection(cadena);
        conexion.Open();
        using var comando = new SqlCommand(
            "SELECT CAST(@@SPID AS INT), CAST(transaction_isolation_level AS INT) FROM sys.dm_exec_sessions WHERE session_id = @@SPID;",
            conexion);
        using var lector = comando.ExecuteReader();
        Assert.True(lector.Read());
        return (lector.GetInt32(0), lector.GetInt32(1));
    }
}
