using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DEV;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.VEN;
using static FarmasilApp.Pruebas.BaseDatos.DatosIntegracion;
using static FarmasilApp.Pruebas.BaseDatos.FlujosEntreModulosBaseDatosPruebas;

namespace FarmasilApp.Pruebas.BaseDatos;

/// <summary>
/// #263, T-012 contra SQL Server: dos operaciones a la vez, cada una desde su <see cref="PuestoDeTrabajo"/>, con su
/// conexión y su transacción. El cruce se fuerza en un punto concreto, para que el resultado no dependa de la suerte.
/// </summary>
[Collection(CrucesForzados.Nombre)]
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
[Trait("Tecnica", "T-012")]
public sealed class ConcurrenciaBaseDatosPruebas
{
    private static readonly TimeSpan Limite = TimeSpan.FromSeconds(20);

    // =============================
    // Venta contra devolución
    // =============================

    /// <summary>Hay 5 unidades y se piden 3 y 4: solo una operación puede quedarse con ellas.</summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0001")]
    [Trait("Especificacion", "ESP-0027")]
    public void LaVentaYLaDevolucionDeLaMismaRemesaNoSeLlevanMasQueElStock()
    {
        var surtido = CrearSurtido();
        var remesa = CrearRemesa(surtido, 5);
        using var cruce = new Barrier(2);
        using var caja = PuestoCruzado(cruce);
        using var oficina = PuestoCruzado(cruce);
        var carrito = Carrito(caja, surtido, (remesa, 3));
        var idOrden = CrearOrden(oficina, surtido, (remesa, 4));

        var (venta, devolucion) = ALaVez(
            () => caja.Ventas.RegistrarVenta(carrito, Efectivo),
            () => Completar(oficina, idOrden, (remesa, 4)));

        if (venta is null)
        {
            Assert.Equal(
                MensajesDevolucion.StockInsuficienteParaCompletar(NumeroLote(remesa)),
                Assert.IsType<ReglaDeNegocioException>(devolucion).Message);
            Assert.Equal((2, Disponible), Remesa(remesa));
            Assert.Equal("Pendiente", EstadoOrden(idOrden));
            Assert.Equal(1, LineasDeVentaDe(remesa));
        }
        else
        {
            Assert.Null(devolucion);
            Assert.Equal(
                MensajesVentas.RemesaYaNoDisponible(NumeroLote(remesa)),
                Assert.IsType<ReglaDeNegocioException>(venta).Message);
            Assert.Equal((1, Disponible), Remesa(remesa));
            Assert.Equal("Completada", EstadoOrden(idOrden));
            Assert.Equal(0, LineasDeVentaDe(remesa));
        }
    }

    /// <summary>Con stock para ambas, el orden de las líneas no importa: si no se descontara por id_lote, habría un 1205.</summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0001")]
    [Trait("Especificacion", "ESP-0027")]
    public void LaVentaYLaDevolucionDeDosRemesasEnOrdenInversoNoSeBloqueanEntreSi()
    {
        var surtido = CrearSurtido();
        var primera = CrearRemesa(surtido, 50);
        var segunda = CrearRemesa(surtido, 50);
        using var cruce = new Barrier(2);
        using var caja = PuestoCruzado(cruce);
        using var oficina = PuestoCruzado(cruce);
        var carrito = Carrito(caja, surtido, (primera, 3), (segunda, 3));
        var idOrden = CrearOrden(oficina, surtido, (segunda, 4), (primera, 4));

        var (venta, devolucion) = ALaVez(
            () => caja.Ventas.RegistrarVenta(carrito, Efectivo),
            () => Completar(oficina, idOrden, (segunda, 4), (primera, 4)));

        Assert.Null(venta);
        Assert.Null(devolucion);
        Assert.Equal((43, Disponible), Remesa(primera));
        Assert.Equal((43, Disponible), Remesa(segunda));
        Assert.Equal("Completada", EstadoOrden(idOrden));
    }

    // =============================
    // Orden nueva contra proveedor que deja de estar activo (DEC-117)
    // =============================

    /// <summary>El proveedor se desactiva entre la validación previa y la inserción de la orden.</summary>
    [TheoryBaseDatos]
    [InlineData(true)]
    [InlineData(false)]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Especificacion", "ESP-0040")]
    public void SiElProveedorSeDesactivaAntesDeInsertarNoQuedaLaOrden(bool porBaja)
    {
        var surtido = CrearSurtido();
        var remesa = CrearRemesa(surtido, 5);
        using var administracion = new PuestoDeTrabajo();
        using var oficina = new PuestoDeTrabajo(proveedores: new ProveedoresObservados
        {
            DespuesDeObtener = lectura =>
            {
                if (lectura == 1)
                {
                    Desactivar(administracion, surtido, porBaja);
                }
            },
        });

        var error = Assert.Throws<ReglaDeNegocioException>(() => CrearOrden(oficina, surtido, (remesa, 1)));

        Assert.Equal(MensajesDevolucion.ProveedorNoExiste, error.Message);
        Assert.Equal("Inactivo", EstadoProveedor(surtido.IdProveedor));
        Assert.Equal(0, OrdenesDe(surtido.IdProveedor));
    }

    /// <summary>La desactivación empieza con la orden insertada y sin confirmar: espera a la orden y la ve.</summary>
    [TheoryBaseDatos]
    [InlineData(true)]
    [InlineData(false)]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Especificacion", "ESP-0040")]
    public void SiLaOrdenYaEstaInsertadaLaDesactivacionEsperaYSeRechaza(bool porBaja)
    {
        var surtido = CrearSurtido();
        var remesa = CrearRemesa(surtido, 5);
        using var administracion = new PuestoDeTrabajo();
        Task<Exception?>? desactivacion = null;
        var espero = false;
        using var oficina = new PuestoDeTrabajo(proveedores: new ProveedoresObservados
        {
            AntesDeObtener = lectura =>
            {
                if (lectura == 2)
                {
                    desactivacion = EnOtroHilo(() => Desactivar(administracion, surtido, porBaja));
                    espero = !desactivacion.Wait(TimeSpan.FromMilliseconds(500));
                }
            },
        });

        CrearOrden(oficina, surtido, (remesa, 1));

        Assert.NotNull(desactivacion);
        Assert.True(desactivacion.Wait(Limite), "La desactivación no terminó.");
        Assert.True(espero, "La desactivación no esperó a la orden sin confirmar.");
        Assert.Equal(
            MensajesProveedores.OrdenesPendientes,
            Assert.IsType<ReglaDeNegocioException>(desactivacion.Result).Message);
        Assert.Equal("Activo", EstadoProveedor(surtido.IdProveedor));
        Assert.Equal(1, OrdenesPendientesDe(surtido.IdProveedor));
    }

    /// <summary>Sin forzar el cruce: gane quien gane, nunca queda una orden pendiente de un proveedor inactivo.</summary>
    [TheoryBaseDatos]
    [InlineData(true)]
    [InlineData(false)]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Especificacion", "ESP-0040")]
    public void AlCompetirNuncaQuedaUnaOrdenSinDestinatario(bool porBaja)
    {
        using var administracion = new PuestoDeTrabajo();
        using var oficina = new PuestoDeTrabajo();

        for (var intento = 0; intento < 20; intento++)
        {
            var surtido = CrearSurtido();
            var remesa = CrearRemesa(surtido, 5);

            var (orden, desactivacion) = ALaVez(
                () => CrearOrden(oficina, surtido, (remesa, 1)),
                () => Desactivar(administracion, surtido, porBaja));

            // Gana exactamente una, y la otra recibe su mensaje.
            Assert.True(orden is null ^ desactivacion is null, $"Orden: {orden}; desactivación: {desactivacion}");
            Assert.IsType<ReglaDeNegocioException>(orden ?? desactivacion);
            Assert.Equal(
                orden is null ? ("Activo", 1) : ("Inactivo", 0),
                (EstadoProveedor(surtido.IdProveedor), OrdenesDe(surtido.IdProveedor)));
        }
    }

    /// <summary>
    /// Un puesto que, en su primer descuento, espera a que el otro también tenga insertado su detalle, y después retiene
    /// la remesa un momento para que el otro la pida mientras tanto.
    /// </summary>
    private static PuestoDeTrabajo PuestoCruzado(Barrier cruce)
    {
        var descuentos = 0;
        return new PuestoDeTrabajo(new LotesObservados
        {
            AntesDeDescontar = _ =>
            {
                if (++descuentos == 1 && !cruce.SignalAndWait(Limite))
                {
                    throw new TimeoutException("Las dos transacciones no se cruzaron.");
                }
            },
            DespuesDeDescontar = _ =>
            {
                if (descuentos == 1)
                {
                    Thread.Sleep(150);
                }
            },
        });
    }

    /// <summary>Por la baja (ESP-0040) o cambiando el estado en la ficha (ESP-0039).</summary>
    private static void Desactivar(PuestoDeTrabajo puesto, Surtido surtido, bool porBaja)
    {
        if (porBaja)
        {
            puesto.Proveedores.DarDeBaja(surtido.IdProveedor);
            return;
        }

        var ficha = puesto.Proveedores.Consultar(null, null).Single(p => p.IdProveedor == surtido.IdProveedor);
        puesto.Proveedores.Actualizar(ficha.IdProveedor, ficha.Ruc, ficha.RazonSocial, ficha.Telefono, "Inactivo");
    }

    private static (Exception? Primera, Exception? Segunda) ALaVez(Action primera, Action segunda)
    {
        using var salida = new Barrier(2);
        var a = EnOtroHilo(() => { salida.SignalAndWait(Limite); primera(); });
        var b = EnOtroHilo(() => { salida.SignalAndWait(Limite); segunda(); });

        Assert.True(Task.WaitAll(new Task[] { a, b }, Limite + Limite), "Las operaciones no terminaron.");
        return (a.Result, b.Result);
    }

    /// <summary>Ejecuta la acción en un hilo propio y devuelve su error, o nulo si terminó bien.</summary>
    internal static Task<Exception?> EnOtroHilo(Action accion) =>
        Task.Factory.StartNew<Exception?>(
            () => Record.Exception(accion),
            CancellationToken.None,
            TaskCreationOptions.LongRunning,
            TaskScheduler.Default);
}
