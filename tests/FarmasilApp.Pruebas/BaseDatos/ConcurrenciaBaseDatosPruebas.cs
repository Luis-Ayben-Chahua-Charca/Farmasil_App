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

    /// <summary>
    /// La baja ya tiene la remesa y todavía no llegó al retiro. Si Alertas reservara antes el retiro, cada una esperaría a
    /// la otra. Al terminar la baja, el retiro quedó sin remesa y se elimina igual.
    /// </summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Especificacion", "ESP-0044")]
    public void EliminarUnaAlertaDuranteLaBajaDeSuRemesaEsperaYTermina()
    {
        var remesa = CrearRemesa(CrearSurtido(), 5);
        using var puesto = new PuestoDeTrabajo();
        var idRetiro = puesto.Alertas.Registrar(remesa, true, null);
        string? mensaje = null;

        bool espero;
        Task<Exception?> eliminacion;

        using (var baja = new BajaEnCurso(remesa))
        {
            eliminacion = EnOtroHilo(() => mensaje = puesto.Alertas.Eliminar(idRetiro));
            espero = !eliminacion.Wait(Pausa);
            baja.Terminar();
        }

        Assert.True(eliminacion.Wait(Limite), "La eliminación no terminó.");
        Assert.Null(eliminacion.Result);
        Assert.True(espero, "La eliminación no esperó a la baja en curso.");
        Assert.Equal(MensajesAlertas.Eliminada, mensaje);
        Assert.False(ExisteRetiro(idRetiro));
    }

    /// <summary>
    /// La baja toma la remesa cuando Alertas ya la leyó para validarla. Insertando antes el retiro, las dos se cancelarían
    /// entre sí (1205).
    /// </summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0014")]
    [Trait("Especificacion", "ESP-0044")]
    public void RegistrarUnaAlertaDuranteLaBajaDeSuRemesaNoDejaNada()
    {
        var remesa = CrearRemesa(CrearSurtido(), 5);
        var numero = NumeroLote(remesa);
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
        Assert.Equal("La remesa indicada no existe.", Assert.IsType<InvalidOperationException>(registro.Result).Message);
        Assert.True(espero, "El registro no esperó a la baja en curso.");
        Assert.Equal(0, RetirosConNumero(numero));
    }

    /// <summary>
    /// Alertas ya contó los retiros de su remesa y no confirmó. Sin índice por remesa, la baja de otra recorrería toda la
    /// tabla y esperaría aquí. Entre las dos remesas hay una tercera con retiro: la baja reserva también la clave siguiente.
    /// </summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Especificacion", "ESP-0044")]
    public void LaBajaDeOtraRemesaNoEsperaALaAlertaQueSeElimina()
    {
        var surtido = CrearSurtido();
        var otra = CrearRemesa(surtido, 5);
        var intermedia = CrearRemesa(surtido, 5);
        var remesa = CrearRemesa(surtido, 5);
        using var almacen = new PuestoDeTrabajo();
        Task<Exception?>? baja = null;
        var termino = false;
        using var mostrador = new PuestoDeTrabajo(new LotesObservados
        {
            DespuesDeLiberar = _ =>
            {
                baja = EnOtroHilo(() => almacen.Servicio<LotesServicio>().DarDeBaja(otra));
                termino = baja.Wait(Limite / 4);
            },
        });
        mostrador.Alertas.Registrar(otra, true, null);
        mostrador.Alertas.Registrar(intermedia, true, null);
        var idRetiro = mostrador.Alertas.Registrar(remesa, true, null);

        mostrador.Alertas.Eliminar(idRetiro);

        Assert.NotNull(baja);
        Assert.True(baja.Wait(Limite), "La baja no terminó.");
        Assert.Null(baja.Result);
        Assert.True(termino, "La baja esperó a una alerta de otra remesa.");
    }

    /// <summary>
    /// La baja ya reservó los retiros de su remesa y la clave siguiente del índice, y se detiene en una fila ocupada. Si
    /// Alertas contara reservando el rango, esperaría a la baja de la remesa siguiente, y la baja a Alertas (1205).
    /// </summary>
    [TheoryBaseDatos]
    [InlineData(true)]
    [InlineData(false)]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Especificacion", "ESP-0044")]
    public void EliminarUnaAlertaJuntoALaRemesaQueSeDaDeBajaNoCancelaNinguna(bool bajaDeLaSiguiente)
    {
        var surtido = CrearSurtido();
        var primera = CrearRemesa(surtido, 5);
        var segunda = CrearRemesa(surtido, 5);
        var (remesa, vecina) = bajaDeLaSiguiente ? (primera, segunda) : (segunda, primera);
        using var mostrador = new PuestoDeTrabajo();
        using var almacen = new PuestoDeTrabajo();
        var idRetiro = mostrador.Alertas.Registrar(remesa, true, null);
        var retiroDeLaVecina = mostrador.Alertas.Registrar(vecina, true, null);
        Task<Exception?> baja;
        Task<Exception?> eliminacion;
        bool bajaDetenida;
        bool termino;

        using (var conexion = BaseDatosIntegracion.Abrir())
        using (var ocupada = conexion.BeginTransaction())
        {
            // Reserva la fila, no su entrada en el índice por remesa.
            BaseDatosIntegracion.Escalar(
                conexion,
                ocupada,
                "SELECT nombre_producto FROM dbo.TBL_PRODUCTOS_RETIRADOS WITH (UPDLOCK, ROWLOCK) WHERE id_retiro = @id;",
                ("@id", retiroDeLaVecina));
            baja = EnOtroHilo(() => almacen.Servicio<LotesServicio>().DarDeBaja(vecina));
            bajaDetenida = !baja.Wait(Pausa);
            eliminacion = EnOtroHilo(() => mostrador.Alertas.Eliminar(idRetiro));
            termino = eliminacion.Wait(Pausa);
        }

        Assert.True(Task.WaitAll(new Task[] { baja, eliminacion }, Limite), "Las operaciones no terminaron.");
        Assert.Null(baja.Result);
        Assert.Null(eliminacion.Result);
        Assert.True(bajaDetenida, "La baja no llegó al retiro de su remesa.");

        // En el otro sentido, la clave siguiente que reserva la baja es la de esta alerta: espera, pero no se cancela.
        Assert.True(termino || !bajaDeLaSiguiente, "La eliminación esperó a la baja de la remesa siguiente.");
        Assert.False(ExisteRetiro(idRetiro));
    }

    /// <summary>
    /// La orden ya está escrita y sin confirmar. Si Alertas leyera las órdenes con la remesa reservada, esperaría a la
    /// devolución mientras la devolución espera la remesa, y SQL Server no lo detectaría: son dos conexiones suyas.
    /// </summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Especificacion", "ESP-0027")]
    public void EliminarUnaAlertaMientrasSeCompletaLaOrdenDeSuRemesaEsperaYTermina()
    {
        var surtido = CrearSurtido();
        var remesa = CrearRemesa(surtido, 5);
        using var mostrador = new PuestoDeTrabajo();
        Task<Exception?>? eliminacion = null;
        var espero = false;
        var idRetiro = 0;
        using var oficina = new PuestoDeTrabajo(new LotesObservados
        {
            AntesDeDescontar = _ =>
            {
                eliminacion = EnOtroHilo(() => mostrador.Alertas.Eliminar(idRetiro));
                espero = !eliminacion.Wait(Pausa);
            },
        });
        idRetiro = mostrador.Alertas.Registrar(remesa, true, null);
        var idOrden = CrearOrden(oficina, surtido, (remesa, 2));

        Completar(oficina, idOrden, (remesa, 2));

        Assert.NotNull(eliminacion);
        Assert.True(eliminacion.Wait(Limite), "La eliminación no terminó.");
        Assert.Null(eliminacion.Result);
        Assert.True(espero, "La eliminación no esperó a la orden sin confirmar.");
        Assert.Equal("Completada", EstadoOrden(idOrden));
        Assert.Equal((3, Disponible), Remesa(remesa));
        Assert.False(ExisteRetiro(idRetiro));
    }

    /// <summary>Sin forzar el cruce, con la baja real: las dos terminan, con la misma remesa y con remesas distintas.</summary>
    [TheoryBaseDatos]
    [InlineData(true)]
    [InlineData(false)]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Especificacion", "ESP-0044")]
    public void AlCompetirLaEliminacionDeUnaAlertaYUnaBajaTerminanLasDos(bool mismaRemesa)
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

            var (eliminacion, baja) = ALaVez(
                () => mostrador.Alertas.Eliminar(idRetiro),
                () => almacen.Servicio<LotesServicio>().DarDeBaja(mismaRemesa ? remesa : otra));

            Assert.Null(eliminacion);
            Assert.Null(baja);
            Assert.False(ExisteRetiro(idRetiro));
            Assert.Equal(mismaRemesa ? 1 : 0, RetirosDe(otra));
        }
    }

    /// <summary>Gane quien gane, la baja termina y no queda ninguna alerta que señale la remesa.</summary>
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
            var numero = NumeroLote(remesa);

            var (registro, baja) = ALaVez(
                () => mostrador.Alertas.Registrar(remesa, true, null),
                () => almacen.Servicio<LotesServicio>().DarDeBaja(remesa));

            Assert.Null(baja);
            Assert.True(registro is null or InvalidOperationException or ReglaDeNegocioException, $"{registro}");
            Assert.Equal(registro is null ? 1 : 0, RetirosConNumero(numero));
            Assert.Equal(0, RetirosDe(remesa));
        }
    }

    private static bool ExisteRetiro(int idRetiro) =>
        BaseDatosIntegracion.Escalar(
            "SELECT COUNT(*) FROM dbo.TBL_PRODUCTOS_RETIRADOS WHERE id_retiro = @id;", ("@id", idRetiro)) is 1;

    /// <summary>También cuenta los retiros que se quedaron sin remesa: conservan su número de lote.</summary>
    private static int RetirosConNumero(string numeroLote) =>
        (int)BaseDatosIntegracion.Escalar(
            "SELECT COUNT(*) FROM dbo.TBL_PRODUCTOS_RETIRADOS WHERE numero_lote = @numero;", ("@numero", numeroLote))!;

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
            BaseDatosIntegracion.Unico("B")[..20], "Boleta", Hoy.ToDateTime(TimeOnly.MinValue), idVenta);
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
                _conexion, _transaccion, "DELETE FROM dbo.TBL_LOTES WHERE id_lote = @id;", ("@id", _remesa));
            _transaccion.Commit();
        }

        public void Dispose()
        {
            _transaccion.Dispose();
            _conexion.Dispose();
        }
    }
}
