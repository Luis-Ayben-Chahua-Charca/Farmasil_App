using FarmasilApp.Modelo.ALV;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DEV;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.VEN;
using Microsoft.Data.SqlClient;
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

    /// <summary>Lo que se espera a que la otra operación llegue hasta la fila ocupada.</summary>
    private static readonly TimeSpan Pausa = TimeSpan.FromSeconds(1);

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

    // =============================
    // Alertas contra la baja de la remesa (DEC-125)
    // =============================

    /// <summary>La baja ya tiene la remesa: el cierre la espera y libera lo que la baja dejó, sin existencias.</summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Especificacion", "ESP-0044")]
    public void CerrarUnaAlertaDuranteLaBajaDeSuRemesaEsperaYTermina()
    {
        var remesa = CrearRemesa(CrearSurtido(), 5);
        using var puesto = new PuestoDeTrabajo();
        var idRetiro = puesto.Alertas.Registrar(remesa, true, null);
        string? mensaje = null;

        bool espero;
        Task<Exception?> cierre;

        using (var baja = new BajaEnCurso(remesa))
        {
            cierre = EnOtroHilo(() => mensaje = puesto.Alertas.Cerrar(idRetiro));
            espero = !cierre.Wait(Pausa);
            baja.Terminar();
        }

        Assert.True(cierre.Wait(Limite), "El cierre no terminó.");
        Assert.Null(cierre.Result);
        Assert.True(espero, "El cierre no esperó a la baja en curso.");
        Assert.Equal(MensajesAlertas.Cerrada, mensaje);
        Assert.Equal((0, 1), (RetirosAbiertosDe(remesa), RetirosCerradosDe(remesa)));
        Assert.Equal((0, Agotado), Remesa(remesa));
    }

    /// <summary>
    /// La baja toma la remesa cuando Alertas ya la leyó para validarla. Insertando antes el retiro, las dos se cancelarían
    /// entre sí (1205).
    /// </summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0014")]
    [Trait("Especificacion", "ESP-0044")]
    public void RegistrarUnaAlertaDuranteLaBajaDeSuRemesaEsperaYTermina()
    {
        var remesa = CrearRemesa(CrearSurtido(), 5);
        BajaEnCurso? baja = null;
        using var puesto = new PuestoDeTrabajo(new LotesObservados
        {
            DespuesDeRemesasDisponibles = () => baja = new BajaEnCurso(remesa),
        });

        var registro = EnOtroHilo(() => puesto.Alertas.Registrar(remesa, true, null));
        var espero = !registro.Wait(Pausa);
        Assert.NotNull(baja);
        using (baja)
        {
            baja.Terminar();
        }

        Assert.True(registro.Wait(Limite), "El registro no terminó.");
        Assert.Null(registro.Result);
        Assert.True(espero, "El registro no esperó a la baja en curso.");
        Assert.Equal(1, RetirosAbiertosDe(remesa));
        Assert.Equal((0, Bloqueada), Remesa(remesa));
    }

    /// <summary>
    /// Alertas ya contó los retiros de su remesa y no confirmó: la baja de otra remesa no espera, aunque también tenga una
    /// alerta.
    /// </summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Especificacion", "ESP-0044")]
    public void LaBajaDeOtraRemesaNoEsperaALaAlertaQueSeCierra()
    {
        var surtido = CrearSurtido();
        var otra = CrearRemesa(surtido, 5);
        var remesa = CrearRemesa(surtido, 5);
        using var almacen = new PuestoDeTrabajo();
        Task<Exception?>? baja = null;
        var termino = false;
        using var mostrador = new PuestoDeTrabajo(new LotesObservados
        {
            DespuesDeLiberar = _ =>
            {
                baja = EnOtroHilo(() => almacen.Servicio<LotesServicio>().DarDeBaja(otra, 5, MotivoBaja.Deterioro, null));
                termino = baja.Wait(Limite / 4);
            },
        });
        mostrador.Alertas.Registrar(otra, true, null);
        var idRetiro = mostrador.Alertas.Registrar(remesa, true, null);

        mostrador.Alertas.Cerrar(idRetiro);

        Assert.NotNull(baja);
        Assert.True(baja.Wait(Limite), "La baja no terminó.");
        Assert.Null(baja.Result);
        Assert.True(termino, "La baja esperó a una alerta de otra remesa.");
    }

    /// <summary>
    /// La orden ya está escrita y sin confirmar. Si Alertas leyera las órdenes con la remesa reservada, esperaría a la
    /// devolución mientras la devolución espera la remesa, y SQL Server no lo detectaría: son dos conexiones suyas.
    /// </summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Especificacion", "ESP-0027")]
    public void CerrarUnaAlertaMientrasSeCompletaLaOrdenDeSuRemesaEsperaYTermina()
    {
        var surtido = CrearSurtido();
        var remesa = CrearRemesa(surtido, 5);
        using var mostrador = new PuestoDeTrabajo();
        Task<Exception?>? cierre = null;
        var espero = false;
        var idRetiro = 0;
        using var oficina = new PuestoDeTrabajo(new LotesObservados
        {
            AntesDeDescontar = _ =>
            {
                cierre = EnOtroHilo(() => mostrador.Alertas.Cerrar(idRetiro));
                espero = !cierre.Wait(Pausa);
            },
        });
        idRetiro = mostrador.Alertas.Registrar(remesa, true, null);
        var idOrden = CrearOrden(oficina, surtido, (remesa, 2));

        Completar(oficina, idOrden, (remesa, 2));

        Assert.NotNull(cierre);
        Assert.True(cierre.Wait(Limite), "El cierre no terminó.");
        Assert.Null(cierre.Result);
        Assert.True(espero, "El cierre no esperó a la orden sin confirmar.");
        Assert.Equal("Completada", EstadoOrden(idOrden));
        Assert.Equal((3, Disponible), Remesa(remesa));
        Assert.Equal(1, RetirosCerradosDe(remesa));
    }

    /// <summary>Sin forzar el cruce, con la baja real: las dos terminan, con la misma remesa y con remesas distintas.</summary>
    [TheoryBaseDatos]
    [InlineData(true)]
    [InlineData(false)]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Especificacion", "ESP-0044")]
    public void AlCompetirElCierreDeUnaAlertaYUnaBajaTerminanLasDos(bool mismaRemesa)
    {
        using var mostrador = new PuestoDeTrabajo();
        using var almacen = new PuestoDeTrabajo();

        for (var intento = 0; intento < 20; intento++)
        {
            var surtido = CrearSurtido();
            var otra = CrearRemesa(surtido, 5);
            var remesa = CrearRemesa(surtido, 5);
            mostrador.Alertas.Registrar(otra, true, null);
            var idRetiro = mostrador.Alertas.Registrar(remesa, true, null);

            var (cierre, baja) = ALaVez(
                () => mostrador.Alertas.Cerrar(idRetiro),
                () => almacen.Servicio<LotesServicio>().DarDeBaja(mismaRemesa ? remesa : otra, 5, MotivoBaja.Deterioro, null));

            Assert.Null(cierre);
            Assert.Null(baja);
            Assert.Equal((0, 1), (RetirosAbiertosDe(remesa), RetirosAbiertosDe(otra)));
            Assert.Equal(mismaRemesa ? (0, Agotado) : (5, Disponible), Remesa(remesa));
            Assert.Equal((mismaRemesa ? 5 : 0, Bloqueada), Remesa(otra));
        }
    }

    /// <summary>Gane quien gane, la baja termina y la remesa queda sin existencias; bloqueada, si la alerta se registró.</summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0014")]
    [Trait("Especificacion", "ESP-0044")]
    public void AlCompetirElRegistroDeUnaAlertaYLaBajaDeSuRemesaNingunaSeCancela()
    {
        using var mostrador = new PuestoDeTrabajo();
        using var almacen = new PuestoDeTrabajo();

        for (var intento = 0; intento < 20; intento++)
        {
            var remesa = CrearRemesa(CrearSurtido(), 5);

            var (registro, baja) = ALaVez(
                () => mostrador.Alertas.Registrar(remesa, true, null),
                () => almacen.Servicio<LotesServicio>().DarDeBaja(remesa, 5, MotivoBaja.Deterioro, null));

            Assert.Null(baja);
            Assert.True(registro is null or ReglaDeNegocioException, $"{registro}");
            Assert.Equal(registro is null ? 1 : 0, RetirosAbiertosDe(remesa));
            Assert.Equal((0, registro is null ? Bloqueada : Agotado), Remesa(remesa));
        }
    }

    // =============================
    // Comprobante de una venta contra el cambio de otra (DEC-126)
    // =============================

    /// <summary>
    /// La eliminación ya leyó los comprobantes de su venta y no confirmó. Sin índice por venta, habría reservado toda la
    /// tabla. Entre las dos ventas hay una tercera con comprobante: la lectura reserva también la clave siguiente.
    /// </summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0004")]
    [Trait("Especificacion", "ESP-0009")]
    public void EmitirUnComprobanteNoEsperaALaEliminacionDeOtraVenta()
    {
        var surtido = CrearSurtido();
        var remesa = CrearRemesa(surtido, 6);
        using var caja = new PuestoDeTrabajo();
        var eliminada = Vender();
        var intermedia = Vender();
        var otra = Vender();
        Emitir(intermedia);
        Task<Exception?>? emision = null;
        var termino = false;
        using var oficina = new PuestoDeTrabajo(new LotesObservados
        {
            DespuesDeRestituir = _ =>
            {
                emision = EnOtroHilo(() => Emitir(otra));
                termino = emision.Wait(Limite / 4);
            },
        });

        oficina.Ventas.EliminarVenta(
            oficina.Ventas.ConsultarVentas(Hoy, surtido.IdProducto).Single(venta => venta.IdVenta == eliminada));

        Assert.NotNull(emision);
        Assert.True(emision.Wait(Limite), "La emisión no terminó.");
        Assert.Null(emision.Result);
        Assert.True(termino, "La emisión esperó a la eliminación de otra venta.");

        int Vender() => caja.Ventas.RegistrarVenta(Carrito(caja, surtido, (remesa, 2)), Efectivo);

        void Emitir(int idVenta) => caja.RepositorioComprobantes.Registrar(
            Hoy.ToDateTime(TimeOnly.MinValue), idVenta);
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

    /// <summary>La baja de una remesa en dos pasos: al crearla ya tiene la remesa, y al terminar la borra y confirma.</summary>
    private sealed class BajaEnCurso : IDisposable
    {
        private readonly SqlConnection _conexion = BaseDatosIntegracion.Abrir();
        private readonly SqlTransaction _transaccion;
        private readonly int _remesa;

        public BajaEnCurso(int remesa)
        {
            _remesa = remesa;
            _transaccion = _conexion.BeginTransaction();
            BaseDatosIntegracion.Escalar(
                _conexion,
                _transaccion,
                "UPDATE dbo.TBL_LOTES SET stock_actual = stock_actual WHERE id_lote = @id;",
                ("@id", _remesa));
        }

        public void Terminar()
        {
            BaseDatosIntegracion.Escalar(
                _conexion,
                _transaccion,
                """
                UPDATE dbo.TBL_LOTES
                SET stock_actual = 0, estado_lote = IIF(estado_lote = N'Disponible', N'Agotado', estado_lote)
                WHERE id_lote = @id;
                """,
                ("@id", _remesa));
            _transaccion.Commit();
        }

        public void Dispose()
        {
            _transaccion.Dispose();
            _conexion.Dispose();
        }
    }
}
