using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DEV;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.Seguridad;

namespace FarmasilApp.Pruebas.DEV;

public sealed class DevolucionesServicioPruebas
{
    private static readonly DateOnly Hoy = new(2026, 11, 28);

    private static DevolucionesServicio Servicio(
        RepositorioDevolucionesFalso repositorio,
        LotesFalso? lotes = null,
        ProveedoresFalso? proveedores = null,
        Rol rol = Rol.Administrador) =>
        new(
            repositorio,
            lotes ?? new LotesFalso(),
            proveedores ?? new ProveedoresFalso(),
            new SesionSimulada(rol),
            new RelojFijo(Hoy));

    // =============================
    // ESP-0025: Registro de orden
    // =============================

    [Fact]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-002")]
    public void CrearRegistraOrdenPendienteSinDescontarStockYUsaUsuarioDeSesion()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();
        var servicio = Servicio(repositorio, lotes);

        var id = servicio.Crear(
            idProveedor: 1,
            fechaCreacion: Hoy,
            motivo: OrdenDevolucion.MotivoPorVencimiento,
            comentario: "  Lote proximo a vencer  ",
            lineas: new[] { new LineaDevolucionEscritura { IdLote = 1, CantidadDevolver = 3 } });

        Assert.Equal(1, id);
        var creada = Assert.IsType<OrdenDevolucionRegistro>(repositorio.ObtenerPorId(id));
        Assert.Equal(OrdenDevolucion.EstadoPendiente, creada.EstadoOrden);
        Assert.Equal("Lote proximo a vencer", creada.Comentario);
        Assert.Equal(new SesionSimulada(Rol.Administrador).UsuarioActual.IdUsuario, creada.IdUsuario);
        Assert.Empty(lotes.Descuentos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-012")]
    public void CrearNoDejaLaOrdenSiElProveedorSeDaDeBajaMientrasSeRegistra()
    {
        var proveedores = new ProveedoresFalso();
        var repositorio = new RepositorioDevolucionesFalso { DespuesDeCrear = () => proveedores.Inactivos.Add(1) };

        var error = Assert.Throws<ReglaDeNegocioException>(() => Servicio(repositorio, proveedores: proveedores).Crear(
            idProveedor: 1,
            fechaCreacion: Hoy,
            motivo: OrdenDevolucion.MotivoPorVencimiento,
            comentario: null,
            lineas: new[] { new LineaDevolucionEscritura { IdLote = 1, CantidadDevolver = 3 } }));

        Assert.Equal(MensajesDevolucion.ProveedorNoExiste, error.Message);
        Assert.Empty(repositorio.Ordenes);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-002")]
    public void PrepararLineaAcumulaCantidadSiLaRemesaYaExisteEnElDetalle()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var servicio = Servicio(repositorio);
        var detalleActual = new[]
        {
            new DetalleDevolucion
            {
                IdLote = 1,
                NombreMedicamento = "Paracetamol 500 mg",
                NumeroLote = "PAR-001",
                CantidadDevolver = 2,
            },
        };

        var linea = servicio.PrepararLinea(1, 1, 3, detalleActual);

        Assert.Equal(1, linea.IdLote);
        Assert.Equal(5, linea.CantidadDevolver);
        Assert.Equal("PAR-001", linea.NumeroLote);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-001")]
    public void PrepararLineaRechazaCantidadAcumuladaMayorAlStock()
    {
        var servicio = Servicio(new RepositorioDevolucionesFalso());
        var detalleActual = new[]
        {
            new DetalleDevolucion
            {
                IdLote = 2,
                NombreMedicamento = "Paracetamol 500 mg",
                NumeroLote = "PAR-002",
                CantidadDevolver = 4,
            },
        };

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            servicio.PrepararLinea(1, 2, 2, detalleActual));

        Assert.Contains("PAR-002", ex.Message);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-001")]
    public void PrepararLineaRechazaRemesaDeOtroProveedor()
    {
        var servicio = Servicio(new RepositorioDevolucionesFalso());

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            servicio.PrepararLinea(1, 3, 1, Array.Empty<DetalleDevolucion>()));

        Assert.Equal(MensajesDevolucion.RemesaDeOtroProveedor, ex.Message);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-001")]
    public void PrepararLineaRechazaRemesaAgotada()
    {
        var servicio = Servicio(new RepositorioDevolucionesFalso());

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            servicio.PrepararLinea(1, 4, 1, Array.Empty<DetalleDevolucion>()));

        Assert.Equal(MensajesDevolucion.EstadoRemesaNoAdmitido, ex.Message);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-001")]
    public void CrearRechazaDetalleVacio()
    {
        var repositorio = new RepositorioDevolucionesFalso();

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            Servicio(repositorio).Crear(1, Hoy, OrdenDevolucion.MotivoPorVencimiento, null, Array.Empty<LineaDevolucionEscritura>()));

        Assert.Equal(MensajesDevolucion.DetalleObligatorio, ex.Message);
        Assert.Empty(repositorio.Ordenes);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-001")]
    public void CrearRechazaMotivoPorDepuracionDeErrorSinComentario()
    {
        var repositorio = new RepositorioDevolucionesFalso();

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            Servicio(repositorio).Crear(
                1,
                Hoy,
                OrdenDevolucion.MotivoPorDepuracionDeError,
                "   ",
                new[] { new LineaDevolucionEscritura { IdLote = 1, CantidadDevolver = 1 } }));

        Assert.Equal(MensajesDevolucion.ComentarioObligatorio, ex.Message);
        Assert.Empty(repositorio.Ordenes);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-001")]
    public void CrearRechazaLineasDuplicadasDeLaMismaRemesa()
    {
        var repositorio = new RepositorioDevolucionesFalso();

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            Servicio(repositorio).Crear(
                1,
                Hoy,
                OrdenDevolucion.MotivoPorVencimiento,
                null,
                new[]
                {
                    new LineaDevolucionEscritura { IdLote = 1, CantidadDevolver = 1 },
                    new LineaDevolucionEscritura { IdLote = 1, CantidadDevolver = 2 },
                }));

        Assert.Equal(MensajesDevolucion.RemesaDuplicada, ex.Message);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-001")]
    [InlineData(0)]
    [InlineData(-1)]
    public void PrepararLineaRechazaCantidadesNoPositivas(int cantidad)
    {
        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            Servicio(new RepositorioDevolucionesFalso()).PrepararLinea(
                1, 1, cantidad, Array.Empty<DetalleDevolucion>()));

        Assert.Equal(MensajesDevolucion.CantidadInvalida, ex.Message);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-001")]
    public void PrepararLineaAceptaLaCantidadAcumuladaIgualAlStock()
    {
        var detalle = new[] { new DetalleDevolucion { IdLote = 1, CantidadDevolver = 17 } };

        var linea = Servicio(new RepositorioDevolucionesFalso()).PrepararLinea(1, 1, 3, detalle);

        Assert.Equal(20, linea.CantidadDevolver);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-001")]
    [InlineData(0)]
    [InlineData(-1)]
    public void CrearRechazaCantidadesNoPositivasSinRegistrarLaOrden(int cantidad)
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            Servicio(repositorio, lotes).Crear(1, Hoy, OrdenDevolucion.MotivoPorVencimiento, null,
                new[] { new LineaDevolucionEscritura { IdLote = 1, CantidadDevolver = cantidad } }));

        Assert.Equal(MensajesDevolucion.CantidadInvalida, ex.Message);
        Assert.Empty(repositorio.Ordenes);
        Assert.Empty(lotes.Descuentos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-001")]
    public void CrearAceptaUnaCantidadIgualAlStockSinDescontarlo()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();

        var id = Servicio(repositorio, lotes).Crear(1, Hoy, OrdenDevolucion.MotivoPorVencimiento, null,
            new[] { new LineaDevolucionEscritura { IdLote = 1, CantidadDevolver = 20 } });

        Assert.Equal(20, Assert.Single(repositorio.ObtenerPorId(id)!.Detalle).CantidadDevolver);
        Assert.Empty(lotes.Descuentos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-001")]
    public void CrearRechazaUnaCantidadMayorAlStockSinRegistrarLaOrden()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            Servicio(repositorio, lotes).Crear(1, Hoy, OrdenDevolucion.MotivoPorVencimiento, null,
                new[] { new LineaDevolucionEscritura { IdLote = 1, CantidadDevolver = 21 } }));

        Assert.Equal(MensajesDevolucion.StockInsuficienteParaLinea("PAR-001", 20), ex.Message);
        Assert.Empty(repositorio.Ordenes);
        Assert.Empty(lotes.Descuentos);
    }

    // =============================
    // ESP-0026: Consulta de orden
    // =============================

    [Fact]
    [Trait("Especificacion", "ESP-0026")]
    [Trait("Tecnica", "T-002")]
    public void ConsultarHidrataProveedorRemesasYCodigoVisible()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        repositorio.SembrarOrden(1, 1, OrdenDevolucion.EstadoPendiente, Hoy, (2, 2));

        var ordenes = Servicio(repositorio).Consultar(null, null);

        var orden = Assert.Single(ordenes);
        Assert.Equal("ORD-2026-001", orden.CodigoVisible);
        Assert.Equal("Drogueria Andina SAC", orden.NombreProveedor);
        Assert.Equal(1, orden.CantidadLineas);
        var detalle = Assert.Single(orden.Detalle);
        Assert.Equal("PAR-002", detalle.NumeroLote);
        Assert.Equal("Paracetamol 500 mg", detalle.NombreMedicamento);
        Assert.Equal(2, detalle.CantidadDevolver);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0026")]
    [Trait("Tecnica", "T-001")]
    [InlineData("ORD-2026-001", 1)]
    [InlineData("PAR-002", 1)]
    [InlineData("DIC-BLOQ", 2)]
    public void ConsultarFiltraPorCodigoVisibleONumeroDeLote(string busqueda, int idEsperado)
    {
        var repositorio = new RepositorioDevolucionesFalso();
        repositorio.SembrarOrden(1, 1, OrdenDevolucion.EstadoPendiente, Hoy, (2, 2));
        repositorio.SembrarOrden(2, 3, OrdenDevolucion.EstadoCompletada, Hoy.AddDays(-1), (3, 1));

        var ordenes = Servicio(repositorio).Consultar(null, busqueda);

        var orden = Assert.Single(ordenes);
        Assert.Equal(idEsperado, orden.IdDevolucion);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0026")]
    [Trait("Tecnica", "T-001")]
    public void ObtenerRechazaOrdenEliminada()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        repositorio.SembrarOrden(1, 1, OrdenDevolucion.EstadoEliminada, Hoy);

        var ex = Assert.Throws<ReglaDeNegocioException>(() => Servicio(repositorio).Obtener(1));

        Assert.Equal(MensajesDevolucion.OrdenObligatoria, ex.Message);
    }

    // =============================
    // ESP-0027: Actualización
    // =============================

    [Fact]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-001")]
    public void VerificarEdicionRechazaOrdenCompletada()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        repositorio.SembrarOrden(1, 1, OrdenDevolucion.EstadoCompletada, Hoy, (2, 2));

        var ex = Assert.Throws<ReglaDeNegocioException>(() => Servicio(repositorio).VerificarEdicion(1));

        Assert.Equal(MensajesDevolucion.OrdenYaDespachada, ex.Message);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-002")]
    public void ActualizarComoPendienteModificaDetalleSinDescontarStock()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        repositorio.SembrarOrden(1, 1, OrdenDevolucion.EstadoPendiente, Hoy, (2, 2));
        var lotes = new LotesFalso();

        Servicio(repositorio, lotes).Actualizar(
            1,
            OrdenDevolucion.MotivoPorDepuracionDeError,
            "Ajuste de cantidades",
            OrdenDevolucion.EstadoPendiente,
            new[] { new LineaDevolucionEscritura { IdLote = 1, CantidadDevolver = 4 } });

        var orden = repositorio.ObtenerPorId(1)!;
        Assert.Equal(OrdenDevolucion.EstadoPendiente, orden.EstadoOrden);
        Assert.Equal(OrdenDevolucion.MotivoPorDepuracionDeError, orden.MotivoDevolucion);
        Assert.Single(orden.Detalle);
        Assert.Equal(1, orden.Detalle[0].IdLote);
        Assert.Equal(4, orden.Detalle[0].CantidadDevolver);
        Assert.Empty(lotes.Descuentos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-002")]
    public void ActualizarComoCompletadaDescuentaStockDeCadaLinea()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        repositorio.SembrarOrden(1, 1, OrdenDevolucion.EstadoPendiente, Hoy, (2, 2));
        var lotes = new LotesFalso();

        Servicio(repositorio, lotes).Actualizar(
            1,
            OrdenDevolucion.MotivoPorVencimiento,
            null,
            OrdenDevolucion.EstadoCompletada,
            new[]
            {
                new LineaDevolucionEscritura { IdLote = 1, CantidadDevolver = 3 },
                new LineaDevolucionEscritura { IdLote = 2, CantidadDevolver = 2 },
            });

        Assert.Equal(OrdenDevolucion.EstadoCompletada, repositorio.ObtenerPorId(1)!.EstadoOrden);
        Assert.Equal(new[] { (1, 3), (2, 2) }, lotes.Descuentos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-012")]
    public void CompletarConElStockYaVendidoPorOtraOperacionMuestraElMensajeDeLaRemesaYDejaLaOrdenPendiente()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        repositorio.SembrarOrden(1, 1, OrdenDevolucion.EstadoPendiente, Hoy, (2, 2));
        var lotes = new LotesFalso { SinStockAlDescontar = 2 };

        var error = Assert.Throws<ReglaDeNegocioException>(() => Servicio(repositorio, lotes).Actualizar(
            1,
            OrdenDevolucion.MotivoPorVencimiento,
            null,
            OrdenDevolucion.EstadoCompletada,
            new[] { new LineaDevolucionEscritura { IdLote = 2, CantidadDevolver = 2 } }));

        Assert.Equal(MensajesDevolucion.StockInsuficienteParaCompletar("PAR-002"), error.Message);
        Assert.Equal(OrdenDevolucion.EstadoPendiente, repositorio.ObtenerPorId(1)!.EstadoOrden);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-001")]
    public void ActualizarComoCompletadaRechazaSiStockYaNoAlcanza()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        repositorio.SembrarOrden(1, 1, OrdenDevolucion.EstadoPendiente, Hoy, (2, 10));
        var lotes = new LotesFalso();

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            Servicio(repositorio, lotes).Actualizar(
                1,
                OrdenDevolucion.MotivoPorVencimiento,
                null,
                OrdenDevolucion.EstadoCompletada,
                new[] { new LineaDevolucionEscritura { IdLote = 2, CantidadDevolver = 10 } }));

        Assert.Equal(MensajesDevolucion.StockInsuficienteParaCompletar("PAR-002"), ex.Message);
        Assert.Equal(OrdenDevolucion.EstadoPendiente, repositorio.ObtenerPorId(1)!.EstadoOrden);
        Assert.Empty(lotes.Descuentos);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-001")]
    [InlineData(0)]
    [InlineData(-1)]
    public void ActualizarRechazaCantidadesNoPositivasSinCambiarLaOrden(int cantidad)
    {
        var repositorio = new RepositorioDevolucionesFalso();
        repositorio.SembrarOrden(1, 1, OrdenDevolucion.EstadoPendiente, Hoy, (1, 3));
        var anterior = repositorio.ObtenerPorId(1);
        var lotes = new LotesFalso();

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            Servicio(repositorio, lotes).Actualizar(
                1, OrdenDevolucion.MotivoPorVencimiento, null, OrdenDevolucion.EstadoPendiente,
                new[] { new LineaDevolucionEscritura { IdLote = 1, CantidadDevolver = cantidad } }));

        Assert.Equal(MensajesDevolucion.CantidadInvalida, ex.Message);
        Assert.Same(anterior, repositorio.ObtenerPorId(1));
        Assert.Empty(lotes.Descuentos);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-001")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ActualizarRechazaLaDepuracionSinComentarioSinCambiarLaOrden(string? comentario)
    {
        var repositorio = new RepositorioDevolucionesFalso();
        repositorio.SembrarOrden(1, 1, OrdenDevolucion.EstadoPendiente, Hoy, (1, 3));
        var anterior = repositorio.ObtenerPorId(1);
        var lotes = new LotesFalso();

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            Servicio(repositorio, lotes).Actualizar(
                1, OrdenDevolucion.MotivoPorDepuracionDeError, comentario, OrdenDevolucion.EstadoPendiente,
                new[] { new LineaDevolucionEscritura { IdLote = 1, CantidadDevolver = 3 } }));

        Assert.Equal(MensajesDevolucion.ComentarioObligatorio, ex.Message);
        Assert.Same(anterior, repositorio.ObtenerPorId(1));
        Assert.Empty(lotes.Descuentos);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-001")]
    [InlineData(OrdenDevolucion.EstadoPendiente)]
    [InlineData(OrdenDevolucion.EstadoCompletada)]
    public void ActualizarRechazaUnaRemesaDeOtroProveedorSinCambiarLaOrden(string estado)
    {
        var repositorio = new RepositorioDevolucionesFalso();
        repositorio.SembrarOrden(1, 1, OrdenDevolucion.EstadoPendiente, Hoy, (1, 3));
        var anterior = repositorio.ObtenerPorId(1);
        var lotes = new LotesFalso();

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            Servicio(repositorio, lotes).Actualizar(
                1, OrdenDevolucion.MotivoPorVencimiento, null, estado,
                new[] { new LineaDevolucionEscritura { IdLote = 3, CantidadDevolver = 1 } }));

        Assert.Equal(MensajesDevolucion.RemesaDeOtroProveedor, ex.Message);
        Assert.Same(anterior, repositorio.ObtenerPorId(1));
        Assert.Empty(lotes.Descuentos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-001")]
    public void ActualizarRechazaLaOrdenCompletadaAunqueSeOmitaLaVerificacionPrevia()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        repositorio.SembrarOrden(1, 1, OrdenDevolucion.EstadoCompletada, Hoy, (1, 3));
        var anterior = repositorio.ObtenerPorId(1);
        var lotes = new LotesFalso();

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            Servicio(repositorio, lotes).Actualizar(
                1, OrdenDevolucion.MotivoPorVencimiento, null, OrdenDevolucion.EstadoPendiente,
                new[] { new LineaDevolucionEscritura { IdLote = 1, CantidadDevolver = 2 } }));

        Assert.Equal(MensajesDevolucion.OrdenYaDespachada, ex.Message);
        Assert.Same(anterior, repositorio.ObtenerPorId(1));
        Assert.Empty(lotes.Descuentos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-001")]
    public void CompletarNoDescuentaNingunaRemesaSiLaUltimaNoTieneStockSuficiente()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        repositorio.SembrarOrden(1, 1, OrdenDevolucion.EstadoPendiente, Hoy, (1, 3), (2, 8));
        var anterior = repositorio.ObtenerPorId(1);
        var lotes = new LotesFalso();

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            Servicio(repositorio, lotes).Actualizar(
                1, OrdenDevolucion.MotivoPorVencimiento, null, OrdenDevolucion.EstadoCompletada,
                new[]
                {
                    new LineaDevolucionEscritura { IdLote = 1, CantidadDevolver = 3 },
                    new LineaDevolucionEscritura { IdLote = 2, CantidadDevolver = 8 },
                }));

        Assert.Equal(MensajesDevolucion.StockInsuficienteParaCompletar("PAR-002"), ex.Message);
        Assert.Same(anterior, repositorio.ObtenerPorId(1));
        Assert.Empty(lotes.Descuentos);
    }

    // =============================
    // ESP-0028: Eliminación
    // =============================

    [Fact]
    [Trait("Especificacion", "ESP-0028")]
    [Trait("Tecnica", "T-001")]
    public void VerificarEliminacionRechazaOrdenCompletada()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        repositorio.SembrarOrden(1, 1, OrdenDevolucion.EstadoCompletada, Hoy, (2, 2));

        var ex = Assert.Throws<ReglaDeNegocioException>(() => Servicio(repositorio).VerificarEliminacion(1));

        Assert.Equal(MensajesDevolucion.OrdenCompletadaNoEliminable, ex.Message);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0028")]
    [Trait("Tecnica", "T-002")]
    public void EliminarAplicaBajaLogicaSinModificarStock()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        repositorio.SembrarOrden(1, 1, OrdenDevolucion.EstadoPendiente, Hoy, (2, 2));
        var lotes = new LotesFalso();

        Servicio(repositorio, lotes).Eliminar(1);

        var orden = repositorio.ObtenerPorId(1)!;
        Assert.Equal(OrdenDevolucion.EstadoEliminada, orden.EstadoOrden);
        Assert.Empty(orden.Detalle);
        Assert.Empty(lotes.Descuentos);
        Assert.Empty(Servicio(repositorio).Consultar(null, null));
    }

    /// <summary>AUD-PAN-037: el filtro ofrece al proveedor dado de baja que tiene órdenes, después de los activos.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0026")]
    [Trait("Tecnica", "T-002")]
    public void ElFiltroOfreceLosProveedoresDadosDeBajaConOrdenes()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var servicio = Servicio(repositorio);
        Assert.Equal(new[] { 1, 3 }, servicio.ProveedoresParaFiltro().Select(p => p.IdProveedor));

        repositorio.SembrarOrden(1, ProveedoresFalso.DadoDeBaja.IdProveedor, OrdenDevolucion.EstadoCompletada, Hoy, (3, 1));

        Assert.Equal(new[] { 1, 3, 5 }, servicio.ProveedoresParaFiltro().Select(p => p.IdProveedor));
        Assert.Equal(new[] { 1, 3 }, servicio.ProveedoresActivos().Select(p => p.IdProveedor));
        Assert.Equal(5, Assert.Single(servicio.Consultar(5, null)).IdProveedor);
    }

    // =============================
    // RNF-0006: Solo Administrador
    // =============================

    [Fact]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-001")]
    public void TecnicoRecibeAccesoDenegadoEnTodasLasOperaciones()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var servicio = Servicio(repositorio, rol: Rol.Tecnico);

        Assert.Throws<AccesoDenegadoException>(() => servicio.ProveedoresActivos());
        Assert.Throws<AccesoDenegadoException>(() => servicio.ProveedoresParaFiltro());
        Assert.Throws<AccesoDenegadoException>(() => servicio.RemesasDevolvibles(1));
        Assert.Throws<AccesoDenegadoException>(() => servicio.Consultar(null, null));
        Assert.Throws<AccesoDenegadoException>(() => servicio.Obtener(1));
        Assert.Throws<AccesoDenegadoException>(() => servicio.PrepararLinea(1, 1, 1, Array.Empty<DetalleDevolucion>()));
        Assert.Throws<AccesoDenegadoException>(() => servicio.Crear(1, Hoy, OrdenDevolucion.MotivoPorVencimiento, null, Array.Empty<LineaDevolucionEscritura>()));
        Assert.Throws<AccesoDenegadoException>(() => servicio.VerificarEdicion(1));
        Assert.Throws<AccesoDenegadoException>(() => servicio.Actualizar(1, OrdenDevolucion.MotivoPorVencimiento, null, OrdenDevolucion.EstadoPendiente, Array.Empty<LineaDevolucionEscritura>()));
        Assert.Throws<AccesoDenegadoException>(() => servicio.VerificarEliminacion(1));
        Assert.Throws<AccesoDenegadoException>(() => servicio.Eliminar(1));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-002")]
    public void CrearOrdenDevolucionCaminoBasicoRegistraOrdenPendienteSinDescontarStock()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();
        var proveedores = new ProveedoresFalso();
        var servicio = Servicio(repositorio, lotes, proveedores, Rol.Administrador);

        var fecha = servicio.FechaActual();
        var lineaPreparada = servicio.PrepararLinea(
            idProveedor: 1,
            idLote: 1,
            cantidad: 5,
            detalleActual: Array.Empty<DetalleDevolucion>());

        var idOrden = servicio.Crear(
            idProveedor: 1,
            fechaCreacion: fecha,
            motivo: OrdenDevolucion.MotivoPorVencimiento,
            comentario: "Lote próximo a vencer.",
            lineas: new[]
            {
            new LineaDevolucionEscritura
            {
                IdLote = lineaPreparada.IdLote,
                CantidadDevolver = lineaPreparada.CantidadDevolver,
            },
            });

        Assert.True(idOrden > 0);
        var registro = Assert.Contains(idOrden, repositorio.Ordenes);
        Assert.Equal(Hoy, registro.FechaCreacion);
        Assert.Equal(1, registro.IdProveedor);
        Assert.Equal(OrdenDevolucion.MotivoPorVencimiento, registro.MotivoDevolucion);
        Assert.Equal("Lote próximo a vencer.", registro.Comentario);
        Assert.Equal(OrdenDevolucion.EstadoPendiente, registro.EstadoOrden);

        var lineaGuardada = Assert.Single(registro.Detalle);
        Assert.Equal(1, lineaGuardada.IdLote);
        Assert.Equal(5, lineaGuardada.CantidadDevolver);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-004")]
    public void RemesasDevolviblesFiltraPorProveedorEstadoConExistenciasYOrdenaPorVencimiento()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();
        var servicio = Servicio(repositorio, lotes, rol: Rol.Administrador);

        var resultado = servicio.RemesasDevolvibles(idProveedor: 1);

        Assert.Collection(
            resultado,
            primera =>
            {
                Assert.Equal(2, primera.IdLote);
                Assert.Equal("PAR-002", primera.NumeroLote);
                Assert.Equal(EstadoLote.BloqueadoPorDevolucion, primera.EstadoLote);
                Assert.Equal(5, primera.StockActual);
            },
            segunda =>
            {
                Assert.Equal(1, segunda.IdLote);
                Assert.Equal("PAR-001", segunda.NumeroLote);
                Assert.Equal(EstadoLote.Disponible, segunda.EstadoLote);
                Assert.Equal(20, segunda.StockActual);
            });
    }


    [Theory]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-001")]
    [InlineData(1)]
    [InlineData(4)]
    [InlineData(5)]
    public void PrepararLineaYCrearConCantidadMenorOIgualAlStockAceptanCantidad(int cantidad)
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();
        var servicio = Servicio(repositorio, lotes, rol: Rol.Administrador);

        var linea = servicio.PrepararLinea(
            idProveedor: 1,
            idLote: 2,
            cantidad: cantidad,
            detalleActual: Array.Empty<DetalleDevolucion>());

        Assert.Equal(2, linea.IdLote);
        Assert.Equal(cantidad, linea.CantidadDevolver);

        var idOrden = servicio.Crear(
            idProveedor: 1,
            fechaCreacion: servicio.FechaActual(),
            motivo: OrdenDevolucion.MotivoPorVencimiento,
            comentario: null,
            lineas: new[]
            {
            new LineaDevolucionEscritura
            {
                IdLote = linea.IdLote,
                CantidadDevolver = linea.CantidadDevolver,
            },
            });

        var guardada = Assert.Single(repositorio.Ordenes[idOrden].Detalle);
        Assert.Equal(cantidad, guardada.CantidadDevolver);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-001")]
    [InlineData(0)]
    [InlineData(-1)]
    public void PrepararLineaYCrearConCantidadCeroONegativaLanzanReglaDeNegocioException(int cantidadInvalida)
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();
        var servicio = Servicio(repositorio, lotes, rol: Rol.Administrador);

        var exPreparar = Assert.Throws<ReglaDeNegocioException>(() => servicio.PrepararLinea(
            idProveedor: 1,
            idLote: 2,
            cantidad: cantidadInvalida,
            detalleActual: Array.Empty<DetalleDevolucion>()));
        Assert.Equal(MensajesDevolucion.CantidadInvalida, exPreparar.Message);

        var exCrear = Assert.Throws<ReglaDeNegocioException>(() => servicio.Crear(
            idProveedor: 1,
            fechaCreacion: servicio.FechaActual(),
            motivo: OrdenDevolucion.MotivoPorVencimiento,
            comentario: null,
            lineas: new[]
            {
            new LineaDevolucionEscritura
            {
                IdLote = 2,
                CantidadDevolver = cantidadInvalida,
            },
            }));
        Assert.Equal(MensajesDevolucion.CantidadInvalida, exCrear.Message);
        Assert.Empty(repositorio.Ordenes);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-001")]
    public void PrepararLineaYCrearConCantidadMayorAlStockLanzanReglaDeNegocioException()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();
        var servicio = Servicio(repositorio, lotes, rol: Rol.Administrador);

        var mensajeEsperado = MensajesDevolucion.StockInsuficienteParaLinea("PAR-002", 5);

        var exPreparar = Assert.Throws<ReglaDeNegocioException>(() => servicio.PrepararLinea(
            idProveedor: 1,
            idLote: 2,
            cantidad: 6,
            detalleActual: Array.Empty<DetalleDevolucion>()));
        Assert.Equal(mensajeEsperado, exPreparar.Message);

        var exCrear = Assert.Throws<ReglaDeNegocioException>(() => servicio.Crear(
            idProveedor: 1,
            fechaCreacion: servicio.FechaActual(),
            motivo: OrdenDevolucion.MotivoPorVencimiento,
            comentario: null,
            lineas: new[]
            {
            new LineaDevolucionEscritura
            {
                IdLote = 2,
                CantidadDevolver = 6,
            },
            }));
        Assert.Equal(mensajeEsperado, exCrear.Message);
        Assert.Empty(repositorio.Ordenes);
    }


    [Theory]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-001")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CrearConMotivoPorDepuracionDeErrorYComentarioVacioLanzaReglaDeNegocioException(string? comentarioInvalido)
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();
        var servicio = Servicio(repositorio, lotes, rol: Rol.Administrador);

        var lineas = new[]
        {
        new LineaDevolucionEscritura
        {
            IdLote = 1,
            CantidadDevolver = 2,
        },
    };

        var excepcion = Assert.Throws<ReglaDeNegocioException>(() => servicio.Crear(
            idProveedor: 1,
            fechaCreacion: servicio.FechaActual(),
            motivo: OrdenDevolucion.MotivoPorDepuracionDeError,
            comentario: comentarioInvalido,
            lineas: lineas));

        Assert.Equal(MensajesDevolucion.ComentarioObligatorio, excepcion.Message);
        Assert.Empty(repositorio.Ordenes);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0026")]
    [Trait("Tecnica", "T-002")]
    public void ConsultarYObtenerOrdenRetornanCabeceraYDetalleHidratados()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();
        var proveedores = new ProveedoresFalso();
        var servicio = Servicio(repositorio, lotes, proveedores, Rol.Administrador);

        repositorio.SembrarOrden(
            idDevolucion: 10,
            idProveedor: 1,
            estado: OrdenDevolucion.EstadoPendiente,
            fecha: Hoy,
            (IdLote: 1, Cantidad: 4),
            (IdLote: 2, Cantidad: 2));

        var listado = servicio.Consultar(idProveedor: null, busqueda: null);
        var resumen = Assert.Single(listado);
        Assert.Equal(10, resumen.IdDevolucion);

        var orden = servicio.Obtener(resumen.IdDevolucion);
        Assert.Equal(10, orden.IdDevolucion);
        Assert.Equal(1, orden.IdProveedor);
        Assert.Equal(Hoy, orden.FechaCreacion);
        Assert.Equal(OrdenDevolucion.MotivoPorVencimiento, orden.MotivoDevolucion);
        Assert.Equal(OrdenDevolucion.EstadoPendiente, orden.EstadoOrden);
        Assert.Equal(1, orden.IdUsuario);
        Assert.False(string.IsNullOrWhiteSpace(orden.CodigoVisible));

        Assert.Collection(
            orden.Detalle,
            linea1 =>
            {
                Assert.Equal(1, linea1.IdLote);
                Assert.Equal("PAR-001", linea1.NumeroLote);
                Assert.Equal("Paracetamol 500 mg", linea1.NombreMedicamento);
                Assert.Equal(4, linea1.CantidadDevolver);
            },
            linea2 =>
            {
                Assert.Equal(2, linea2.IdLote);
                Assert.Equal("PAR-002", linea2.NumeroLote);
                Assert.Equal("Paracetamol 500 mg", linea2.NombreMedicamento);
                Assert.Equal(2, linea2.CantidadDevolver);
            });
    }

    [Fact]
    [Trait("Especificacion", "ESP-0026")]
    [Trait("Tecnica", "T-001")]
    public void ConsultarYObtenerFiltranOrdenEliminadaYRetornanPendienteYCompletada()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();
        var servicio = Servicio(repositorio, lotes, rol: Rol.Administrador);

        repositorio.SembrarOrden(
            idDevolucion: 1,
            idProveedor: 1,
            estado: OrdenDevolucion.EstadoPendiente,
            fecha: Hoy.AddDays(-2),
            (IdLote: 1, Cantidad: 2));

        repositorio.SembrarOrden(
            idDevolucion: 2,
            idProveedor: 1,
            estado: OrdenDevolucion.EstadoCompletada,
            fecha: Hoy.AddDays(-1),
            (IdLote: 2, Cantidad: 3));

        repositorio.SembrarOrden(
            idDevolucion: 3,
            idProveedor: 1,
            estado: OrdenDevolucion.EstadoEliminada,
            fecha: Hoy,
            (IdLote: 1, Cantidad: 1));

        var listado = servicio.Consultar(idProveedor: null, busqueda: null);

        var idsVisibles = listado.Select(o => o.IdDevolucion).ToArray();
        Assert.DoesNotContain(3, idsVisibles);
        Assert.Equal(2, listado.Count);
        Assert.Contains(listado, o => o.IdDevolucion == 1 && o.EstadoOrden == OrdenDevolucion.EstadoPendiente);
        Assert.Contains(listado, o => o.IdDevolucion == 2 && o.EstadoOrden == OrdenDevolucion.EstadoCompletada);

        var ordenPendiente = servicio.Obtener(1);
        Assert.Equal(OrdenDevolucion.EstadoPendiente, ordenPendiente.EstadoOrden);

        var ordenCompletada = servicio.Obtener(2);
        Assert.Equal(OrdenDevolucion.EstadoCompletada, ordenCompletada.EstadoOrden);

        var exEliminada = Assert.Throws<ReglaDeNegocioException>(() => servicio.Obtener(3));
        Assert.Equal(MensajesDevolucion.OrdenObligatoria, exEliminada.Message);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-002")]
    public void ActualizarOrdenPendienteModificaCabeceraYLineasSinDescontarStock()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();
        var servicio = Servicio(repositorio, lotes, rol: Rol.Administrador);

        repositorio.SembrarOrden(
            idDevolucion: 5,
            idProveedor: 1,
            estado: OrdenDevolucion.EstadoPendiente,
            fecha: Hoy.AddDays(-1),
            (IdLote: 1, Cantidad: 2));

        var ordenAntes = servicio.VerificarEdicion(5);
        Assert.Equal(OrdenDevolucion.EstadoPendiente, ordenAntes.EstadoOrden);

        var nuevasLineas = new[]
        {
        new LineaDevolucionEscritura { IdLote = 1, CantidadDevolver = 4 },
        new LineaDevolucionEscritura { IdLote = 2, CantidadDevolver = 3 },
    };

        servicio.Actualizar(
            idDevolucion: 5,
            motivo: OrdenDevolucion.MotivoPorDepuracionDeError,
            comentario: "Corrección de cantidades y lote adicional.",
            estadoNuevo: OrdenDevolucion.EstadoPendiente,
            lineas: nuevasLineas);

        var registro = Assert.Contains(5, repositorio.Ordenes);
        Assert.Equal(OrdenDevolucion.MotivoPorDepuracionDeError, registro.MotivoDevolucion);
        Assert.Equal("Corrección de cantidades y lote adicional.", registro.Comentario);
        Assert.Equal(OrdenDevolucion.EstadoPendiente, registro.EstadoOrden);
        Assert.Collection(
            registro.Detalle,
            l1 =>
            {
                Assert.Equal(1, l1.IdLote);
                Assert.Equal(4, l1.CantidadDevolver);
            },
            l2 =>
            {
                Assert.Equal(2, l2.IdLote);
                Assert.Equal(3, l2.CantidadDevolver);
            });
        Assert.Empty(lotes.Descuentos);
    }


    [Fact]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-003")]
    public void VerificarEdicionYActualizarConOrdenCompletadaLanzanReglaDeNegocioException()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();
        var servicio = Servicio(repositorio, lotes, rol: Rol.Administrador);

        repositorio.SembrarOrden(
            idDevolucion: 20,
            idProveedor: 1,
            estado: OrdenDevolucion.EstadoCompletada,
            fecha: Hoy.AddDays(-3),
            (IdLote: 1, Cantidad: 2));

        var exEdicion = Assert.Throws<ReglaDeNegocioException>(() => servicio.VerificarEdicion(20));
        Assert.Equal(MensajesDevolucion.OrdenYaDespachada, exEdicion.Message);

        var exActualizar = Assert.Throws<ReglaDeNegocioException>(() => servicio.Actualizar(
            idDevolucion: 20,
            motivo: OrdenDevolucion.MotivoPorVencimiento,
            comentario: null,
            estadoNuevo: OrdenDevolucion.EstadoCompletada,
            lineas: new[] { new LineaDevolucionEscritura { IdLote = 1, CantidadDevolver = 2 } }));
        Assert.Equal(MensajesDevolucion.OrdenYaDespachada, exActualizar.Message);
        Assert.Empty(lotes.Descuentos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-003")]
    public void ActualizarCambiandoEstadoACompletadaDescuentaStockDeCadaLinea()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();
        var servicio = Servicio(repositorio, lotes, rol: Rol.Administrador);

        repositorio.SembrarOrden(
            idDevolucion: 21,
            idProveedor: 1,
            estado: OrdenDevolucion.EstadoPendiente,
            fecha: Hoy.AddDays(-1),
            (IdLote: 2, Cantidad: 3),
            (IdLote: 1, Cantidad: 4));

        servicio.Actualizar(
            idDevolucion: 21,
            motivo: OrdenDevolucion.MotivoPorVencimiento,
            comentario: "Despachada al proveedor.",
            estadoNuevo: OrdenDevolucion.EstadoCompletada,
            lineas: new[]
            {
            new LineaDevolucionEscritura { IdLote = 2, CantidadDevolver = 3 },
            new LineaDevolucionEscritura { IdLote = 1, CantidadDevolver = 4 },
            });

        var registro = Assert.Contains(21, repositorio.Ordenes);
        Assert.Equal(OrdenDevolucion.EstadoCompletada, registro.EstadoOrden);
        // En orden de identificador, no en el de las líneas: es el orden de Ventas (VP-01).
        Assert.Equal(
            new[] { (IdLote: 1, Cantidad: 4), (IdLote: 2, Cantidad: 3) },
            lotes.Descuentos.ToArray());
    }

    [Fact]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-003")]
    public void ActualizarSinCambiarEstadoPendienteConservaEstadoYNoDescuentaStock()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();
        var servicio = Servicio(repositorio, lotes, rol: Rol.Administrador);

        repositorio.SembrarOrden(
            idDevolucion: 22,
            idProveedor: 1,
            estado: OrdenDevolucion.EstadoPendiente,
            fecha: Hoy.AddDays(-1),
            (IdLote: 1, Cantidad: 2));

        servicio.Actualizar(
            idDevolucion: 22,
            motivo: OrdenDevolucion.MotivoPorVencimiento,
            comentario: "Ajuste menor en borrador.",
            estadoNuevo: OrdenDevolucion.EstadoPendiente,
            lineas: new[] { new LineaDevolucionEscritura { IdLote = 1, CantidadDevolver = 5 } });

        var registro = Assert.Contains(22, repositorio.Ordenes);
        Assert.Equal(OrdenDevolucion.EstadoPendiente, registro.EstadoOrden);
        Assert.Equal("Ajuste menor en borrador.", registro.Comentario);
        Assert.Equal(5, Assert.Single(registro.Detalle).CantidadDevolver);
        Assert.Empty(lotes.Descuentos);
    }


    [Fact]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-001")]
    public void IntentarModificarOrdenCompletadaCancelaOperacionYLanzaReglaDeNegocioException()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();
        var servicio = Servicio(repositorio, lotes, rol: Rol.Administrador);

        repositorio.SembrarOrden(
            idDevolucion: 30,
            idProveedor: 1,
            estado: OrdenDevolucion.EstadoCompletada,
            fecha: Hoy.AddDays(-2),
            (IdLote: 1, Cantidad: 2));

        var exVerificar = Assert.Throws<ReglaDeNegocioException>(() => servicio.VerificarEdicion(30));
        Assert.Equal(MensajesDevolucion.OrdenYaDespachada, exVerificar.Message);

        var exActualizar = Assert.Throws<ReglaDeNegocioException>(() => servicio.Actualizar(
            idDevolucion: 30,
            motivo: OrdenDevolucion.MotivoPorDepuracionDeError,
            comentario: "Intento de modificación tardía.",
            estadoNuevo: OrdenDevolucion.EstadoCompletada,
            lineas: new[]
            {
            new LineaDevolucionEscritura { IdLote = 1, CantidadDevolver = 4 },
            }));
        Assert.Equal(MensajesDevolucion.OrdenYaDespachada, exActualizar.Message);

        var registro = Assert.Contains(30, repositorio.Ordenes);
        Assert.Equal(OrdenDevolucion.EstadoCompletada, registro.EstadoOrden);
        Assert.Equal(OrdenDevolucion.MotivoPorVencimiento, registro.MotivoDevolucion);
        Assert.Null(registro.Comentario);
        Assert.Equal(2, Assert.Single(registro.Detalle).CantidadDevolver);
        Assert.Empty(lotes.Descuentos);
    }


    [Fact]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-001")]
    public void ActualizarConservaProveedorOriginalDeLaOrdenEnSoloLectura()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();
        var servicio = Servicio(repositorio, lotes, rol: Rol.Administrador);

        repositorio.SembrarOrden(
            idDevolucion: 50,
            idProveedor: 1,
            estado: OrdenDevolucion.EstadoPendiente,
            fecha: Hoy.AddDays(-1),
            (IdLote: 1, Cantidad: 2));

        servicio.Actualizar(
            idDevolucion: 50,
            motivo: OrdenDevolucion.MotivoPorVencimiento,
            comentario: "Modificación de detalle.",
            estadoNuevo: OrdenDevolucion.EstadoPendiente,
            lineas: new[]
            {
            new LineaDevolucionEscritura { IdLote = 1, CantidadDevolver = 3 },
            });

        var ordenActualizada = repositorio.Ordenes[50];
        Assert.Equal(1, ordenActualizada.IdProveedor);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-001")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ActualizarConMotivoPorDepuracionYComentarioVacioLanzaReglaDeNegocioException(string? comentarioInvalido)
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();
        var servicio = Servicio(repositorio, lotes, rol: Rol.Administrador);

        repositorio.SembrarOrden(
            idDevolucion: 51,
            idProveedor: 1,
            estado: OrdenDevolucion.EstadoPendiente,
            fecha: Hoy.AddDays(-1),
            (IdLote: 1, Cantidad: 2));

        var ex = Assert.Throws<ReglaDeNegocioException>(() => servicio.Actualizar(
            idDevolucion: 51,
            motivo: OrdenDevolucion.MotivoPorDepuracionDeError,
            comentario: comentarioInvalido,
            estadoNuevo: OrdenDevolucion.EstadoPendiente,
            lineas: new[]
            {
            new LineaDevolucionEscritura { IdLote = 1, CantidadDevolver = 2 },
            }));

        Assert.Equal(MensajesDevolucion.ComentarioObligatorio, ex.Message);
        Assert.Equal(OrdenDevolucion.MotivoPorVencimiento, repositorio.Ordenes[51].MotivoDevolucion);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-001")]
    public void ActualizarConLineaDeOtroProveedorLanzaReglaDeNegocioException()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();
        var servicio = Servicio(repositorio, lotes, rol: Rol.Administrador);

        repositorio.SembrarOrden(
            idDevolucion: 52,
            idProveedor: 1,
            estado: OrdenDevolucion.EstadoPendiente,
            fecha: Hoy.AddDays(-1),
            (IdLote: 1, Cantidad: 2));

        // Lote 3 en LotesFalso pertenece a IdProveedor = 3 (Diclofenaco 50 mg)
        var ex = Assert.Throws<ReglaDeNegocioException>(() => servicio.Actualizar(
            idDevolucion: 52,
            motivo: OrdenDevolucion.MotivoPorVencimiento,
            comentario: null,
            estadoNuevo: OrdenDevolucion.EstadoPendiente,
            lineas: new[]
            {
            new LineaDevolucionEscritura { IdLote = 3, CantidadDevolver = 1 },
            }));

        Assert.Equal(MensajesDevolucion.RemesaDeOtroProveedor, ex.Message);
        Assert.Equal(1, Assert.Single(repositorio.Ordenes[52].Detalle).IdLote);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0027")]
    [Trait("Tecnica", "T-001")]
    [InlineData(0)]
    [InlineData(-2)]
    public void ActualizarConLineaDeCantidadCeroONegativaLanzaReglaDeNegocioException(int cantidadInvalida)
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();
        var servicio = Servicio(repositorio, lotes, rol: Rol.Administrador);

        repositorio.SembrarOrden(
            idDevolucion: 53,
            idProveedor: 1,
            estado: OrdenDevolucion.EstadoPendiente,
            fecha: Hoy.AddDays(-1),
            (IdLote: 1, Cantidad: 2));

        var ex = Assert.Throws<ReglaDeNegocioException>(() => servicio.Actualizar(
            idDevolucion: 53,
            motivo: OrdenDevolucion.MotivoPorVencimiento,
            comentario: null,
            estadoNuevo: OrdenDevolucion.EstadoPendiente,
            lineas: new[]
            {
            new LineaDevolucionEscritura { IdLote = 1, CantidadDevolver = cantidadInvalida },
            }));

        Assert.Equal(MensajesDevolucion.CantidadInvalida, ex.Message);
        Assert.Equal(2, Assert.Single(repositorio.Ordenes[53].Detalle).CantidadDevolver);
    }


    [Fact]
    [Trait("Especificacion", "ESP-0028")]
    [Trait("Tecnica", "T-002")]
    public void EliminarOrdenPendienteCambiaEstadoAEliminada()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();
        var servicio = Servicio(repositorio, lotes, rol: Rol.Administrador);

        repositorio.SembrarOrden(
            idDevolucion: 60,
            idProveedor: 1,
            estado: OrdenDevolucion.EstadoPendiente,
            fecha: Hoy.AddDays(-1),
            (IdLote: 1, Cantidad: 2));

        Assert.Equal(OrdenDevolucion.EstadoPendiente, repositorio.Ordenes[60].EstadoOrden);
        servicio.VerificarEliminacion(60);

        servicio.Eliminar(60);

        var ordenDespues = Assert.Contains(60, repositorio.Ordenes);
        Assert.Equal(OrdenDevolucion.EstadoEliminada, ordenDespues.EstadoOrden);
        Assert.Empty(lotes.Descuentos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0028")]
    [Trait("Tecnica", "T-001")]
    public void IntentarEliminarOrdenCompletadaRechazaOperacionYLanzaReglaDeNegocioException()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();
        var servicio = Servicio(repositorio, lotes, rol: Rol.Administrador);

        repositorio.SembrarOrden(
            idDevolucion: 61,
            idProveedor: 1,
            estado: OrdenDevolucion.EstadoCompletada,
            fecha: Hoy.AddDays(-2),
            (IdLote: 1, Cantidad: 3));

        var exVerificar = Assert.Throws<ReglaDeNegocioException>(() => servicio.VerificarEliminacion(61));
        Assert.Equal(MensajesDevolucion.OrdenCompletadaNoEliminable, exVerificar.Message);

        var exEliminar = Assert.Throws<ReglaDeNegocioException>(() => servicio.Eliminar(61));
        Assert.Equal(MensajesDevolucion.OrdenCompletadaNoEliminable, exEliminar.Message);

        var ordenConservada = Assert.Contains(61, repositorio.Ordenes);
        Assert.Equal(OrdenDevolucion.EstadoCompletada, ordenConservada.EstadoOrden);
        Assert.Empty(lotes.Descuentos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0028")]
    [Trait("Tecnica", "T-007")]
    public void EliminarOrdenConservaCabeceraParaAuditoriaYRemueveLineasDeDetalle()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();
        var servicio = Servicio(repositorio, lotes, rol: Rol.Administrador);

        repositorio.SembrarOrden(
            idDevolucion: 62,
            idProveedor: 1,
            estado: OrdenDevolucion.EstadoPendiente,
            fecha: Hoy.AddDays(-1),
            (IdLote: 1, Cantidad: 2),
            (IdLote: 2, Cantidad: 4));

        servicio.Eliminar(62);

        var cabeceraAuditada = Assert.Contains(62, repositorio.Ordenes);
        Assert.Equal(62, cabeceraAuditada.IdDevolucion);
        Assert.Equal(1, cabeceraAuditada.IdProveedor);
        Assert.Equal(Hoy.AddDays(-1), cabeceraAuditada.FechaCreacion);
        Assert.Equal(OrdenDevolucion.EstadoEliminada, cabeceraAuditada.EstadoOrden);
        Assert.Empty(cabeceraAuditada.Detalle);
        Assert.DoesNotContain(repositorio.Ordenes.Values.SelectMany(o => o.Detalle), d => d.IdDevolucion == 62);
        Assert.Empty(lotes.Descuentos);
    }

    [Fact]
    [Trait("Especificacion", "RNF-0006")]
    [Trait("Tecnica", "T-012")]
    public void SesionTecnicoRechazaLasCuatroOperacionesDelModuloDEV()
    {
        var repositorio = new RepositorioDevolucionesFalso();
        var lotes = new LotesFalso();
        var servicio = Servicio(repositorio, lotes, rol: Rol.Tecnico);

        repositorio.SembrarOrden(
            idDevolucion: 70,
            idProveedor: 1,
            estado: OrdenDevolucion.EstadoPendiente,
            fecha: Hoy.AddDays(-1),
            (IdLote: 1, Cantidad: 2));

        var nuevasLineas = new[]
        {
        new LineaDevolucionEscritura { IdLote = 1, CantidadDevolver = 2 }
    };

        // 1. Crear
        Assert.ThrowsAny<Exception>(() => servicio.Crear(
            idProveedor: 1,
            fechaCreacion: Hoy,
            motivo: OrdenDevolucion.MotivoPorVencimiento,
            comentario: null,
            lineas: nuevasLineas));

        // 2. Consultar / Leer
        Assert.ThrowsAny<Exception>(() => servicio.Consultar(idProveedor: null, busqueda: null));
        Assert.ThrowsAny<Exception>(() => servicio.Obtener(70));

        // 3. Actualizar
        Assert.ThrowsAny<Exception>(() => servicio.Actualizar(
            idDevolucion: 70,
            motivo: OrdenDevolucion.MotivoPorVencimiento,
            comentario: "Intento por técnico",
            estadoNuevo: OrdenDevolucion.EstadoPendiente,
            lineas: nuevasLineas));

        // 4. Eliminar
        Assert.ThrowsAny<Exception>(() => servicio.Eliminar(70));

        // Verificación de estado inalterado
        var ordenInalterada = Assert.Contains(70, repositorio.Ordenes);
        Assert.Equal(OrdenDevolucion.EstadoPendiente, ordenInalterada.EstadoOrden);
        Assert.Empty(lotes.Descuentos);
    }

    internal sealed class RepositorioDevolucionesFalso : IDevolucionesRepositorio
    {
        private int _siguienteId = 1;
        public Dictionary<int, OrdenDevolucionRegistro> Ordenes { get; } = new();

        public Action<int>? AntesDeObtener { get; set; }

        public Action? DespuesDeCrear { get; set; }

        public void SembrarOrden(
            int idDevolucion,
            int idProveedor,
            string estado,
            DateOnly fecha,
            params (int IdLote, int Cantidad)[] lineas)
        {
            Ordenes[idDevolucion] = new OrdenDevolucionRegistro
            {
                IdDevolucion = idDevolucion,
                IdProveedor = idProveedor,
                EstadoOrden = estado,
                FechaCreacion = fecha,
                MotivoDevolucion = OrdenDevolucion.MotivoPorVencimiento,
                IdUsuario = 1,
                Detalle = lineas.Select((l, idx) => new DetalleDevolucionRegistro
                {
                    IdDetalleDevolucion = idx + 1,
                    IdDevolucion = idDevolucion,
                    IdLote = l.IdLote,
                    CantidadDevolver = l.Cantidad,
                }).ToArray(),
            };

            if (idDevolucion >= _siguienteId)
            {
                _siguienteId = idDevolucion + 1;
            }
        }

        public IReadOnlyList<OrdenDevolucionRegistro> Consultar(int? idProveedor) =>
            Ordenes.Values
                .Where(o => o.EstadoOrden != OrdenDevolucion.EstadoEliminada)
                .Where(o => idProveedor is null || o.IdProveedor == idProveedor.Value)
                .OrderByDescending(o => o.FechaCreacion)
                .ThenByDescending(o => o.IdDevolucion)
                .ToArray();

        public OrdenDevolucionRegistro? ObtenerPorId(int idDevolucion)
        {
            AntesDeObtener?.Invoke(idDevolucion);
            return Ordenes.TryGetValue(idDevolucion, out var orden) ? orden : null;
        }

        /// <summary>Como la transacción real: si la operación falla, las órdenes quedan como estaban.</summary>
        public T EjecutarTransaccion<T>(Func<IDevolucionesUnidadTrabajo, T> operacion)
        {
            var anteriores = Ordenes.ToArray();
            try
            {
                return operacion(new UnidadFalsa(this));
            }
            catch
            {
                Ordenes.Clear();
                foreach (var (id, orden) in anteriores)
                {
                    Ordenes.Add(id, orden);
                }

                throw;
            }
        }

        private sealed class UnidadFalsa : IDevolucionesUnidadTrabajo
        {
            private readonly RepositorioDevolucionesFalso _repo;

            public UnidadFalsa(RepositorioDevolucionesFalso repo) => _repo = repo;

            public OrdenDevolucionRegistro? ObtenerPorId(int idDevolucion) =>
                _repo.ObtenerPorId(idDevolucion);

            public int Crear(NuevaOrdenDevolucion orden)
            {
                var id = _repo._siguienteId++;
                _repo.Ordenes[id] = new OrdenDevolucionRegistro
                {
                    IdDevolucion = id,
                    FechaCreacion = orden.FechaCreacion,
                    MotivoDevolucion = orden.MotivoDevolucion,
                    IdProveedor = orden.IdProveedor,
                    Comentario = orden.Comentario,
                    EstadoOrden = OrdenDevolucion.EstadoPendiente,
                    IdUsuario = orden.IdUsuario,
                    Detalle = orden.Lineas.Select((l, idx) => new DetalleDevolucionRegistro
                    {
                        IdDetalleDevolucion = idx + 1,
                        IdDevolucion = id,
                        IdLote = l.IdLote,
                        CantidadDevolver = l.CantidadDevolver,
                    }).ToArray(),
                };
                _repo.DespuesDeCrear?.Invoke();
                return id;
            }

            public void Actualizar(int idDevolucion, ActualizacionOrdenDevolucion actualizacion)
            {
                var anterior = _repo.Ordenes[idDevolucion];
                _repo.Ordenes[idDevolucion] = new OrdenDevolucionRegistro
                {
                    IdDevolucion = anterior.IdDevolucion,
                    FechaCreacion = anterior.FechaCreacion,
                    MotivoDevolucion = actualizacion.MotivoDevolucion,
                    IdProveedor = anterior.IdProveedor,
                    Comentario = actualizacion.Comentario,
                    EstadoOrden = actualizacion.EstadoOrden,
                    IdUsuario = anterior.IdUsuario,
                    Detalle = actualizacion.Lineas.Select((l, idx) => new DetalleDevolucionRegistro
                    {
                        IdDetalleDevolucion = idx + 1,
                        IdDevolucion = idDevolucion,
                        IdLote = l.IdLote,
                        CantidadDevolver = l.CantidadDevolver,
                    }).ToArray(),
                };
            }

            public void EliminarLogicamente(int idDevolucion)
            {
                var anterior = _repo.Ordenes[idDevolucion];
                _repo.Ordenes[idDevolucion] = new OrdenDevolucionRegistro
                {
                    IdDevolucion = anterior.IdDevolucion,
                    FechaCreacion = anterior.FechaCreacion,
                    MotivoDevolucion = anterior.MotivoDevolucion,
                    IdProveedor = anterior.IdProveedor,
                    Comentario = anterior.Comentario,
                    EstadoOrden = OrdenDevolucion.EstadoEliminada,
                    IdUsuario = anterior.IdUsuario,
                    Detalle = Array.Empty<DetalleDevolucionRegistro>(),
                };
            }
        }
    }

    internal sealed class ProveedoresFalso : IProveedores
    {
        private readonly ProveedorDto[] _proveedores =
        [
            new() { IdProveedor = 1, Ruc = "20100070970", RazonSocial = "Drogueria Andina SAC", Estado = EstadoRegistro.Activo },
            new() { IdProveedor = 3, Ruc = "20555555555", RazonSocial = "Laboratorios Norte SRL", Estado = EstadoRegistro.Activo },
        ];

        /// <summary>Dado de baja: no está entre los activos, pero <see cref="ObtenerProveedor"/> lo devuelve.</summary>
        public static readonly ProveedorDto DadoDeBaja =
            new() { IdProveedor = 5, Ruc = "20666666666", RazonSocial = "Farmacorp Retirada SAC", Estado = EstadoRegistro.Inactivo };

        /// <summary>Proveedores que se dan de baja durante la prueba.</summary>
        public HashSet<int> Inactivos { get; } = new();

        public IReadOnlyList<ProveedorDto> ProveedoresActivos() => _proveedores;

        public ProveedorDto? ObtenerProveedor(int idProveedor)
        {
            var proveedor = _proveedores.Append(DadoDeBaja).FirstOrDefault(p => p.IdProveedor == idProveedor);

            return proveedor is null || !Inactivos.Contains(idProveedor)
                ? proveedor
                : new ProveedorDto
                {
                    IdProveedor = proveedor.IdProveedor,
                    Ruc = proveedor.Ruc,
                    RazonSocial = proveedor.RazonSocial,
                    Estado = EstadoRegistro.Inactivo,
                };
        }
    }

    internal sealed class LotesFalso : ILotes
    {
        private readonly DatosRemesaDto[] _remesas =
        [
            new() { IdLote = 1, NumeroLote = "PAR-001", NombreMedicamento = "Paracetamol 500 mg", IdProveedor = 1, EstadoLote = EstadoLote.Disponible, StockActual = 20, FechaVencimiento = Hoy.AddMonths(12) },
            new() { IdLote = 2, NumeroLote = "PAR-002", NombreMedicamento = "Paracetamol 500 mg", IdProveedor = 1, EstadoLote = EstadoLote.BloqueadoPorDevolucion, StockActual = 5, FechaVencimiento = Hoy.AddMonths(10) },
            new() { IdLote = 3, NumeroLote = "DIC-BLOQ-001", NombreMedicamento = "Diclofenaco 50 mg", IdProveedor = 3, EstadoLote = EstadoLote.BloqueadoPorDevolucion, StockActual = 6, FechaVencimiento = Hoy.AddMonths(8) },
            new() { IdLote = 4, NumeroLote = "LOR-AGOT-001", NombreMedicamento = "Loratadina 10 mg", IdProveedor = 1, EstadoLote = EstadoLote.Agotado, StockActual = 0, FechaVencimiento = Hoy.AddMonths(6) },
        ];

        public List<(int IdLote, int Cantidad)> Descuentos { get; } = new();

        public Action<int>? AntesDeConsultarRemesas { get; set; }

        public Action? AntesDeObtenerDatosRemesas { get; set; }

        public IReadOnlyList<MedicamentoVendibleDto> MedicamentosVendibles() => Array.Empty<MedicamentoVendibleDto>();

        public IReadOnlyList<RemesaVendibleDto> SugerirFefo(int idProducto) => Array.Empty<RemesaVendibleDto>();

        public IReadOnlyList<DatosRemesaDto> DatosRemesas(IReadOnlyCollection<int> idsLote)
        {
            AntesDeObtenerDatosRemesas?.Invoke();
            return _remesas.Where(r => idsLote.Contains(r.IdLote)).ToArray();
        }

        public IReadOnlyList<DatosRemesaDto> RemesasDevolvibles(int idProveedor)
        {
            AntesDeConsultarRemesas?.Invoke(idProveedor);
            return _remesas
                .Where(r => r.IdProveedor == idProveedor
                    && r.StockActual > 0
                    && r.EstadoLote is EstadoLote.Disponible or EstadoLote.BloqueadoPorDevolucion)
                .OrderBy(r => r.FechaVencimiento)
                .ToArray();
        }

        public IReadOnlyList<DatosRemesaDto> RemesasPorVencer(DateOnly fechaLimite) => Array.Empty<DatosRemesaDto>();

        public IReadOnlyList<DatosRemesaDto> RemesasDisponibles() => Array.Empty<DatosRemesaDto>();

        /// <summary>Remesa cuyo stock se lleva otra operación después de validarla: <see cref="Descontar"/> falla.</summary>
        public int? SinStockAlDescontar { get; init; }

        public void Descontar(int idLote, int cantidad)
        {
            if (idLote == SinStockAlDescontar)
            {
                throw new InvalidOperationException("La remesa no existe o no tiene existencias suficientes.");
            }

            Descuentos.Add((idLote, cantidad));
        }

        public void Restituir(int idLote, int cantidad) { }

        public void Bloquear(int idLote) { }

        public DateOnly? Reservar(int idLote) => throw new NotSupportedException();
        public void Liberar(int idLote) { }
    }
}
