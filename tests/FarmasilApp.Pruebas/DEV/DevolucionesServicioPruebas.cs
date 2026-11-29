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

    internal sealed class RepositorioDevolucionesFalso : IDevolucionesRepositorio
    {
        private int _siguienteId = 1;
        public Dictionary<int, OrdenDevolucionRegistro> Ordenes { get; } = new();

        public Action<int>? AntesDeObtener { get; set; }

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

        public T EjecutarTransaccion<T>(Func<IDevolucionesUnidadTrabajo, T> operacion) =>
            operacion(new UnidadFalsa(this));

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

        public IReadOnlyList<ProveedorDto> ProveedoresActivos() => _proveedores;

        public ProveedorDto? ObtenerProveedor(int idProveedor) =>
            _proveedores.FirstOrDefault(p => p.IdProveedor == idProveedor);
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

        public void Descontar(int idLote, int cantidad) => Descuentos.Add((idLote, cantidad));

        public void Restituir(int idLote, int cantidad) { }

        public void Bloquear(int idLote) { }

        public void Liberar(int idLote) { }
    }
}
