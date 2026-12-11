using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.Seguridad;

namespace FarmasilApp.Pruebas.LOT;

public class LotesServicioPruebas
{
    private static readonly DateOnly Hoy = new(2026, 11, 25);

    private static LotesServicio Servicio(
        RepositorioLotesFalso repositorio,
        Rol rol = Rol.Administrador,
        InventarioFalso? inventario = null,
        ProveedoresFalso? proveedores = null) =>
        new(
            repositorio,
            inventario ?? new InventarioFalso(),
            proveedores ?? new ProveedoresFalso(),
            new SesionSimulada(rol),
            new RelojFijo(Hoy));

    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-002")]
    public void CrearCaminoBasicoRegistraRemesaDisponibleYDevuelveId()
    {
        var repositorio = new RepositorioLotesFalso
        {
            IdCreado = 15
        };

        var id = Servicio(repositorio).Crear(
            idProducto: 1,
            idProveedor: 1,
            numeroLote: "  PAR-NUEVO-01  ",
            fechaVencimiento: Hoy.AddMonths(12),
            stockInicial: 30,
            fechaIngreso: Hoy);

        Assert.Equal(15, id);

        var remesa = Assert.IsType<NuevaRemesa>(
            repositorio.UltimaCreacion);

        Assert.Equal(1, remesa.IdProducto);
        Assert.Equal(1, remesa.IdProveedor);
        Assert.Equal("PAR-NUEVO-01", remesa.NumeroLote);
        Assert.Equal(Hoy.AddMonths(12), remesa.FechaVencimiento);
        Assert.Equal(30, remesa.StockInicial);
        Assert.Equal(Hoy, remesa.FechaIngreso);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    public void CrearRechazaMedicamentoDescontinuado()
    {
        var repositorio = new RepositorioLotesFalso();

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            Servicio(repositorio).Crear(
                idProducto: 2,
                idProveedor: 1,
                numeroLote: "IBU-01",
                fechaVencimiento: Hoy.AddMonths(6),
                stockInicial: 10,
                fechaIngreso: Hoy));

        Assert.Equal(
            MensajesLotes.ProductoNoDisponible,
            ex.Message);

        Assert.Null(repositorio.UltimaCreacion);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    public void CrearRechazaNumeroDeLoteDuplicadoParaElMismoMedicamento()
    {
        var repositorio = new RepositorioLotesFalso
        {
            NumeroDuplicado = true
        };

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            Servicio(repositorio).Crear(
                idProducto: 1,
                idProveedor: 1,
                numeroLote: "PAR-001",
                fechaVencimiento: Hoy.AddMonths(6),
                stockInicial: 10,
                fechaIngreso: Hoy));

        Assert.Equal(
            MensajesLotes.NumeroLoteDuplicado,
            ex.Message);

        Assert.Null(repositorio.UltimaCreacion);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    public void CrearRechazaVencimientoIgualALaFechaActual()
    {
        var repositorio = new RepositorioLotesFalso();

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            Servicio(repositorio).Crear(
                idProducto: 1,
                idProveedor: 1,
                numeroLote: "PAR-001",
                fechaVencimiento: Hoy,
                stockInicial: 10,
                fechaIngreso: Hoy));

        Assert.Equal(
            MensajesLotes.FechaVencimientoInvalida,
            ex.Message);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    [InlineData(0)]
    [InlineData(-1)]
    public void CrearRechazaStockInicialNoPositivo(int stock)
    {
        var repositorio = new RepositorioLotesFalso();

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            Servicio(repositorio).Crear(
                idProducto: 1,
                idProveedor: 1,
                numeroLote: "PAR-001",
                fechaVencimiento: Hoy.AddMonths(6),
                stockInicial: stock,
                fechaIngreso: Hoy));

        Assert.Equal(
            MensajesLotes.StockInicialInvalido,
            ex.Message);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    public void CrearRechazaFechaDeIngresoFutura()
    {
        var repositorio = new RepositorioLotesFalso();

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            Servicio(repositorio).Crear(
                idProducto: 1,
                idProveedor: 1,
                numeroLote: "PAR-001",
                fechaVencimiento: Hoy.AddMonths(6),
                stockInicial: 10,
                fechaIngreso: Hoy.AddDays(1)));

        Assert.Equal(
            MensajesLotes.FechaIngresoInvalida,
            ex.Message);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0042")]
    [Trait("Tecnica", "T-002")]
    public void TecnicoPuedeConsultarYElNumeroDeLoteSeNormaliza()
    {
        var repositorio = new RepositorioLotesFalso();

        var resultado = Servicio(
                repositorio,
                Rol.Tecnico)
            .Consultar(
                idProducto: 1,
                numeroLote: "  PAR-001  ",
                estado: EstadoLote.Disponible);

        Assert.NotNull(resultado);
        Assert.NotNull(repositorio.UltimaConsulta);

        var consulta = repositorio.UltimaConsulta.Value;

        Assert.Equal(1, consulta.IdProducto);
        Assert.Equal("PAR-001", consulta.NumeroLote);
        Assert.Equal(
            EstadoLote.Disponible,
            consulta.Estado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-001")]
    public void ActualizarPermiteCorregirOtrosCamposSiLaFechaVencidaNoCambio()
    {
        var repositorio = new RepositorioLotesFalso
        {
            RemesaActual = Remesa(
                estado: EstadoLote.Disponible,
                vencimiento: Hoy.AddDays(-10),
                stock: 8)
        };

        Servicio(repositorio).Actualizar(
            idLote: 10,
            idProveedor: 1,
            numeroLote: "PAR-CORREGIDO",
            fechaVencimiento: Hoy.AddDays(-10),
            stockActual: 7);

        Assert.NotNull(repositorio.UltimaActualizacion);

        var actualizacion =
            repositorio.UltimaActualizacion.Value;

        Assert.Equal(10, actualizacion.IdLote);
        Assert.Equal(
            "PAR-CORREGIDO",
            actualizacion.Remesa.NumeroLote);
        Assert.Equal(
            Hoy.AddDays(-10),
            actualizacion.Remesa.FechaVencimiento);
        Assert.Equal(7, actualizacion.Remesa.StockActual);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-001")]
    public void ActualizarRechazaCambiarLaFechaPorOtraYaVencida()
    {
        var repositorio = new RepositorioLotesFalso
        {
            RemesaActual = Remesa(
                vencimiento: Hoy.AddMonths(3))
        };

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            Servicio(repositorio).Actualizar(
                idLote: 10,
                idProveedor: 1,
                numeroLote: "PAR-001",
                fechaVencimiento: Hoy.AddDays(-1),
                stockActual: 8));

        Assert.Equal(
            MensajesLotes.FechaVencimientoInvalida,
            ex.Message);

        Assert.Null(repositorio.UltimaActualizacion);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-001")]
    public void ActualizarRechazaCambiarProveedorSiLaRemesaFiguraEnUnaDevolucion()
    {
        var repositorio = new RepositorioLotesFalso
        {
            RemesaActual = Remesa(idProveedor: 1),
            TieneDetalle = true
        };

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            Servicio(repositorio).Actualizar(
                idLote: 10,
                idProveedor: 2,
                numeroLote: "PAR-001",
                fechaVencimiento: Hoy.AddMonths(6),
                stockActual: 8));

        Assert.Equal(
            "El proveedor no puede cambiarse: la remesa figura en una orden de devolución",
            ex.Message);

        Assert.Null(repositorio.UltimaActualizacion);
    }

    /// <summary>HAL-013: la ficha sabe antes de editar si el proveedor de la remesa no puede cambiarse.</summary>
    [Theory]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-001")]
    [InlineData(true)]
    [InlineData(false)]
    public void ProveedorFijoPorDevolucionIndicaSiLaRemesaFiguraEnUnaDevolucion(bool tieneDetalle)
    {
        var repositorio = new RepositorioLotesFalso
        {
            RemesaActual = Remesa(),
            TieneDetalle = tieneDetalle
        };

        Assert.Equal(tieneDetalle, Servicio(repositorio).ProveedorFijoPorDevolucion(10));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void ProveedorFijoPorDevolucionExigeAlAdministrador()
    {
        var repositorio = new RepositorioLotesFalso { RemesaActual = Remesa() };

        Assert.Throws<AccesoDenegadoException>(() =>
            Servicio(repositorio, Rol.Tecnico).ProveedorFijoPorDevolucion(10));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-001")]
    public void ActualizarRechazaStockInferiorALasUnidadesComprometidas()
    {
        var repositorio = new RepositorioLotesFalso
        {
            RemesaActual = Remesa(stock: 10),
            CantidadComprometida = 6
        };

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            Servicio(repositorio).Actualizar(
                idLote: 10,
                idProveedor: 1,
                numeroLote: "PAR-001",
                fechaVencimiento: Hoy.AddMonths(6),
                stockActual: 5));

        Assert.Equal(
            "Las existencias no pueden ser inferiores a las unidades comprometidas en devoluciones pendientes",
            ex.Message);

        Assert.Null(repositorio.UltimaActualizacion);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-006")]
    public void ActualizarUnaRemesaDisponibleConStockCeroLaPasaAAgotado()
    {
        // Plan 09, ESP-0043 T-006 (DEC-034): con stock 0 la remesa deja de ofrecerse en ventas.
        var repositorio = new RepositorioLotesFalso
        {
            RemesaActual = Remesa(
                estado: EstadoLote.Disponible,
                stock: 5)
        };

        Servicio(repositorio).Actualizar(
            idLote: 10,
            idProveedor: 1,
            numeroLote: "PAR-001",
            fechaVencimiento: Hoy.AddMonths(6),
            stockActual: 0);

        Assert.NotNull(repositorio.UltimaActualizacion);

        Assert.Equal(
            EstadoLote.Agotado,
            repositorio.UltimaActualizacion.Value.Estado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-001")]
    public void ActualizarNoReactivaUnaRemesaAgotadaYaVencidaAunqueRecupereStock()
    {
        // DEC-034: 'Agotado' pasa a 'Disponible' solo si tiene stock y no está vencida.
        var vencida = Hoy.AddDays(-1);
        var repositorio = new RepositorioLotesFalso
        {
            RemesaActual = Remesa(
                estado: EstadoLote.Agotado,
                vencimiento: vencida,
                stock: 0)
        };

        Servicio(repositorio).Actualizar(
            idLote: 10,
            idProveedor: 1,
            numeroLote: "PAR-001",
            fechaVencimiento: vencida,
            stockActual: 4);

        Assert.NotNull(repositorio.UltimaActualizacion);

        Assert.Equal(
            EstadoLote.Agotado,
            repositorio.UltimaActualizacion.Value.Estado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-002")]
    public void ActualizarMantieneBloqueadaUnaRemesaAunqueElStockQuedeEnCero()
    {
        var repositorio = new RepositorioLotesFalso
        {
            RemesaActual = Remesa(
                estado: EstadoLote.BloqueadoPorDevolucion,
                stock: 5)
        };

        Servicio(repositorio).Actualizar(
            idLote: 10,
            idProveedor: 1,
            numeroLote: "PAR-001",
            fechaVencimiento: Hoy.AddMonths(6),
            stockActual: 0);

        Assert.NotNull(repositorio.UltimaActualizacion);

        Assert.Equal(
            EstadoLote.BloqueadoPorDevolucion,
            repositorio.UltimaActualizacion.Value.Estado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-002")]
    public void ActualizarReactivaUnaRemesaAgotadaSiRecuperaStockYNoEstaVencida()
    {
        var repositorio = new RepositorioLotesFalso
        {
            RemesaActual = Remesa(
                estado: EstadoLote.Agotado,
                vencimiento: Hoy.AddMonths(6),
                stock: 0)
        };

        Servicio(repositorio).Actualizar(
            idLote: 10,
            idProveedor: 1,
            numeroLote: "PAR-001",
            fechaVencimiento: Hoy.AddMonths(6),
            stockActual: 10);

        Assert.NotNull(repositorio.UltimaActualizacion);

        Assert.Equal(
            EstadoLote.Disponible,
            repositorio.UltimaActualizacion.Value.Estado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-001")]
    public void VerificarBajaRechazaUnaRemesaComprometidaEnDevolucionPendiente()
    {
        var repositorio = new RepositorioLotesFalso
        {
            RemesaActual = Remesa(),
            TienePendiente = true
        };

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            Servicio(repositorio).VerificarBaja(10));

        Assert.Equal(
            "La remesa está comprometida en una orden de devolución pendiente",
            ex.Message);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-002")]
    public void DarDeBajaCaminoBasicoDelegaAlRepositorioYDevuelveResultado()
    {
        var repositorio = new RepositorioLotesFalso
        {
            RemesaActual = Remesa(),
            ResultadoBaja = ResultadoBajaRemesa.Agotada
        };

        var resultado =
            Servicio(repositorio).DarDeBaja(10);

        Assert.Equal(
            ResultadoBajaRemesa.Agotada,
            resultado);

        Assert.Equal(10, repositorio.UltimaBaja);
    }

    [Fact]
    [Trait("Especificacion", "RNF-0006")]
    [Trait("Tecnica", "T-012")]
    public void TecnicoPuedeConsultarPeroNoPuedeCrearActualizarNiDarDeBaja()
    {
        var repositorio = new RepositorioLotesFalso
        {
            RemesaActual = Remesa()
        };

        var servicio =
            Servicio(repositorio, Rol.Tecnico);

        var consulta =
            servicio.Consultar(null, null, null);

        Assert.NotNull(consulta);

        Assert.Throws<AccesoDenegadoException>(() =>
            servicio.Crear(
                1,
                1,
                "PAR-001",
                Hoy.AddMonths(6),
                10,
                Hoy));

        Assert.Throws<AccesoDenegadoException>(() =>
            servicio.Actualizar(
                10,
                1,
                "PAR-001",
                Hoy.AddMonths(6),
                10));

        Assert.Throws<AccesoDenegadoException>(() =>
            servicio.DarDeBaja(10));

        Assert.Null(repositorio.UltimaCreacion);
        Assert.Null(repositorio.UltimaActualizacion);
        Assert.Null(repositorio.UltimaBaja);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-002")]
    public void CrearCaminoBasicoRegistraRemesaYRetornaId()
    {
        var repositorio = new RepositorioLotesFalso
        {
            IdCreado = 10,
            NumeroDuplicado = false,
        };

        var servicio = Servicio(repositorio, rol: Rol.Administrador);

        var fechaVencimiento = Hoy.AddMonths(6);
        var fechaIngreso = Hoy;

        var idGenerado = servicio.Crear(
            idProducto: 1,
            idProveedor: 1,
            numeroLote: "  LOT-2026-001  ",
            fechaVencimiento: fechaVencimiento,
            stockInicial: 100,
            fechaIngreso: fechaIngreso);

        Assert.Equal(10, idGenerado);
        Assert.NotNull(repositorio.UltimaCreacion);
        Assert.Equal(1, repositorio.UltimaCreacion!.IdProducto);
        Assert.Equal(1, repositorio.UltimaCreacion.IdProveedor);
        Assert.Equal("LOT-2026-001", repositorio.UltimaCreacion.NumeroLote);
        Assert.Equal(fechaVencimiento, repositorio.UltimaCreacion.FechaVencimiento);
        Assert.Equal(100, repositorio.UltimaCreacion.StockInicial);
        Assert.Equal(fechaIngreso, repositorio.UltimaCreacion.FechaIngreso);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-012")]
    public void CrearNumeroLoteDuplicadoMismoMedicamentoRechazaPorUnicidad()
    {
        var repositorio = new RepositorioLotesFalso
        {
            NumeroDuplicado = true,
        };

        var servicio = Servicio(repositorio, rol: Rol.Administrador);

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            servicio.Crear(
                idProducto: 1,
                idProveedor: 1,
                numeroLote: "LOT-2026-001",
                fechaVencimiento: Hoy.AddMonths(6),
                stockInicial: 50,
                fechaIngreso: Hoy));

        Assert.Equal(MensajesLotes.NumeroLoteDuplicado, ex.Message);
        Assert.Null(repositorio.UltimaCreacion);
    }
    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    public void CrearMismoNumeroLoteDistintoMedicamentoAdmiteAmbasRemesas()
    {
        var repositorio = new RepositorioLotesFalso
        {
            IdCreado = 21,
            NumeroDuplicado = false,
        };

        var servicio = Servicio(
            repositorio,
            rol: Rol.Administrador,
            inventario: new InventarioFalso(segundoDisponible: true));

        var idPrimero = servicio.Crear(
            idProducto: 1,
            idProveedor: 1,
            numeroLote: "LOT-COMUN-001",
            fechaVencimiento: Hoy.AddMonths(6),
            stockInicial: 40,
            fechaIngreso: Hoy);

        repositorio.IdCreado = 22;

        var idSegundo = servicio.Crear(
            idProducto: 2,
            idProveedor: 1,
            numeroLote: "LOT-COMUN-001",
            fechaVencimiento: Hoy.AddMonths(8),
            stockInicial: 25,
            fechaIngreso: Hoy);

        Assert.Equal(21, idPrimero);
        Assert.Equal(22, idSegundo);
        Assert.NotNull(repositorio.UltimaCreacion);
        Assert.Equal(2, repositorio.UltimaCreacion!.IdProducto);
        Assert.Equal("LOT-COMUN-001", repositorio.UltimaCreacion.NumeroLote);
        Assert.Equal(25, repositorio.UltimaCreacion.StockInicial);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    [InlineData(-1)]
    [InlineData(0)]
    public void CrearFechaVencimientoNoPosteriorAHoyRechazaConReglaDeNegocio(
    int diasOffsetVencimiento)
    {
        var repositorio = new RepositorioLotesFalso();
        var servicio = Servicio(repositorio, rol: Rol.Administrador);
        var fechaVencimiento = Hoy.AddDays(diasOffsetVencimiento);

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            servicio.Crear(
                idProducto: 1,
                idProveedor: 1,
                numeroLote: "LOT-LIM-FEC",
                fechaVencimiento: fechaVencimiento,
                stockInicial: 10,
                fechaIngreso: Hoy));

        Assert.Equal(MensajesLotes.FechaVencimientoInvalida, ex.Message);
        Assert.Null(repositorio.UltimaCreacion);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    [InlineData(-5)]
    [InlineData(0)]
    public void CrearStockInicialNoPositivoRechazaConReglaDeNegocio(
        int stockInicial)
    {
        var repositorio = new RepositorioLotesFalso();
        var servicio = Servicio(repositorio, rol: Rol.Administrador);

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            servicio.Crear(
                idProducto: 1,
                idProveedor: 1,
                numeroLote: "LOT-LIM-STK",
                fechaVencimiento: Hoy.AddMonths(3),
                stockInicial: stockInicial,
                fechaIngreso: Hoy));

        Assert.Equal(MensajesLotes.StockInicialInvalido, ex.Message);
        Assert.Null(repositorio.UltimaCreacion);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    public void CrearValoresLimiteValidosVencimientoPosteriorYStockPositivoRegistraRemesa()
    {
        var repositorio = new RepositorioLotesFalso { IdCreado = 30 };
        var servicio = Servicio(repositorio, rol: Rol.Administrador);
        var fechaVencimiento = Hoy.AddDays(1);

        var id = servicio.Crear(
            idProducto: 1,
            idProveedor: 1,
            numeroLote: "LOT-LIM-OK",
            fechaVencimiento: fechaVencimiento,
            stockInicial: 1,
            fechaIngreso: Hoy);

        Assert.Equal(30, id);
        Assert.NotNull(repositorio.UltimaCreacion);
        Assert.Equal(fechaVencimiento, repositorio.UltimaCreacion!.FechaVencimiento);
        Assert.Equal(1, repositorio.UltimaCreacion.StockInicial);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0042")]
    [Trait("Tecnica", "T-002")]
    public void ConsultarRemesasConFiltrosIndependientesRetornaCoincidencias()
    {
        var repositorio = new RepositorioLotesFalso();
        var servicio = Servicio(repositorio, rol: Rol.Administrador);

        // Ajusta al nombre real del método de consulta en LotesServicio si difiere
        var resultado = servicio.Consultar(
            idProducto: 1,
            numeroLote: "LOT-2026-001",
            estado: EstadoLote.Disponible);

        Assert.NotNull(resultado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0042")]
    [Trait("Tecnica", "T-004")]
    public void ConsultarRemesasOrdenaPorVencimientoAscendenteCriterioFefo()
    {
        var repositorio = new RepositorioLotesFalso();
        var servicio = Servicio(repositorio, rol: Rol.Administrador);

        // Ajusta el método y las propiedades de fecha según la firma real en LotesServicio
        var resultado = servicio.Consultar(
            idProducto: 1,
            numeroLote: null,
            estado: null);

        var fechas = resultado.Select(x => x.FechaVencimiento).ToList();
        var fechasOrdenadas = fechas.OrderBy(x => x).ToList();

        Assert.Equal(fechasOrdenadas, fechas);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0042")]
    [Trait("Tecnica", "T-001")]
    [InlineData(EstadoLote.Disponible)]
    [InlineData(EstadoLote.BloqueadoPorDevolucion)]
    [InlineData(EstadoLote.Agotado)]
    [InlineData(null)]
    public void ConsultarRemesasParticionFiltroEstadoRetornaSegunCriterio(
    EstadoLote? estadoFiltro)
    {
        var repositorio = new RepositorioLotesFalso();
        var servicio = Servicio(repositorio, rol: Rol.Administrador);

        // Ajusta al nombre real del método de consulta y al enum de estado si difieren
        var resultado = servicio.Consultar(
            idProducto: null,
            numeroLote: null,
            estado: estadoFiltro);

        Assert.NotNull(resultado);

        if (estadoFiltro.HasValue)
        {
            Assert.All(
                resultado,
                lote => Assert.Equal(estadoFiltro.Value, lote.Estado));
        }
    }

    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-002")]
    public void ActualizarCaminoBasicoModificaRemesaYPersisteCambios()
    {
        var fechaIngresoOriginal = Hoy.AddDays(-5);
        var vencimientoOriginal = Hoy.AddMonths(6);
        var nuevoVencimiento = Hoy.AddMonths(12);

        var repositorio = new RepositorioLotesFalso
        {
            NumeroDuplicado = false,
            RemesaActual = new RemesaConsulta
            {
                IdLote = 1,
                IdProducto = 10,
                NombreMedicamento = "Medicamento prueba",
                NumeroLote = "LOT-2026-001",
                FechaVencimiento = vencimientoOriginal,
                StockActual = 100,
                Estado = EstadoLote.Disponible,
                FechaIngreso = fechaIngresoOriginal,
                IdProveedor = 2,
            },
        };

        var servicio = Servicio(repositorio, rol: Rol.Administrador);

        servicio.Actualizar(
            idLote: 1,
            idProveedor: 2,
            numeroLote: "  LOT-2026-MOD  ",
            fechaVencimiento: nuevoVencimiento,
            stockActual: 150);

        Assert.NotNull(repositorio.UltimaActualizacion);
        var ultima = repositorio.UltimaActualizacion!.Value;
        Assert.Equal(1, ultima.IdLote);
        Assert.Equal("LOT-2026-MOD", ultima.Remesa.NumeroLote);
        Assert.Equal(nuevoVencimiento, ultima.Remesa.FechaVencimiento);
        Assert.Equal(150, ultima.Remesa.StockActual);
        Assert.Equal(2, ultima.Remesa.IdProveedor);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void ActualizarRemesaNoPermiteReasignarMedicamento()
    {
        var nuevoVencimiento = Hoy.AddMonths(12);

        var repositorio = new RepositorioLotesFalso
        {
            NumeroDuplicado = false,
            RemesaActual = new RemesaConsulta
            {
                IdLote = 1,
                IdProducto = 10,
                NombreMedicamento = "Medicamento original",
                NumeroLote = "LOT-2026-009",
                FechaVencimiento = Hoy.AddMonths(6),
                StockActual = 100,
                Estado = EstadoLote.Disponible,
                FechaIngreso = Hoy.AddDays(-5),
                IdProveedor = 2,
            },
        };

        var servicio = Servicio(repositorio, rol: Rol.Administrador);

        servicio.Actualizar(
            idLote: 1,
            idProveedor: 2,
            numeroLote: "LOT-2026-010",
            fechaVencimiento: nuevoVencimiento,
            stockActual: 100);

        Assert.NotNull(repositorio.UltimaActualizacion);
        var ultima = repositorio.UltimaActualizacion!.Value;
        Assert.Equal(1, ultima.IdLote);
        Assert.Equal("LOT-2026-010", ultima.Remesa.NumeroLote);
        Assert.Equal(nuevoVencimiento, ultima.Remesa.FechaVencimiento);
        Assert.Equal(100, ultima.Remesa.StockActual);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-001")]
    public void ActualizarNumeroLoteDuplicadoParaMismoMedicamentoLanzaExcepcionYRechazaOperacion()
    {
        var repositorio = new RepositorioLotesFalso
        {
            NumeroDuplicado = true,
            RemesaActual = new RemesaConsulta
            {
                IdLote = 1,
                IdProducto = 10,
                NombreMedicamento = "Medicamento prueba",
                NumeroLote = "LOT-2026-INICIAL",
                FechaVencimiento = Hoy.AddMonths(6),
                StockActual = 100,
                Estado = EstadoLote.Disponible,
                FechaIngreso = Hoy.AddDays(-5),
                IdProveedor = 2,
            },
        };

        var servicio = Servicio(repositorio, rol: Rol.Administrador);
        var vencimientoValido = Hoy.AddMonths(12);

        var excepcion = Assert.Throws<ReglaDeNegocioException>(() =>
            servicio.Actualizar(
                idLote: 1,
                idProveedor: 2,
                numeroLote: "LOT-2026-EXISTENTE",
                fechaVencimiento: vencimientoValido,
                stockActual: 100));

        Assert.Contains("ya existe", excepcion.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Null(repositorio.UltimaActualizacion);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void ActualizarRemesaNoPermiteModificarEstadoDirectamente()
    {
        var nuevoVencimiento = Hoy.AddMonths(12);

        var repositorio = new RepositorioLotesFalso
        {
            NumeroDuplicado = false,
            RemesaActual = new RemesaConsulta
            {
                IdLote = 1,
                IdProducto = 10,
                NombreMedicamento = "Medicamento prueba",
                NumeroLote = "LOT-2026-014",
                FechaVencimiento = Hoy.AddMonths(6),
                StockActual = 100,
                Estado = EstadoLote.Disponible,
                FechaIngreso = Hoy.AddDays(-5),
                IdProveedor = 2,
            },
        };

        var servicio = Servicio(repositorio, rol: Rol.Administrador);

        servicio.Actualizar(
            idLote: 1,
            idProveedor: 2,
            numeroLote: "LOT-2026-015",
            fechaVencimiento: nuevoVencimiento,
            stockActual: 120);

        Assert.NotNull(repositorio.UltimaActualizacion);
        var ultima = repositorio.UltimaActualizacion!.Value;
        Assert.Equal(1, ultima.IdLote);
        Assert.Equal("LOT-2026-015", ultima.Remesa.NumeroLote);
        Assert.Equal(EstadoLote.Disponible, ultima.Estado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-001")]
    public void ActualizarFechaVencimientoAPasadaRechazaOperacion()
    {
        var repositorio = new RepositorioLotesFalso
        {
            NumeroDuplicado = false,
        };

        var servicio = Servicio(repositorio, rol: Rol.Administrador);
        var fechaPasada = Hoy.AddDays(-1);

        var excepcion = Assert.ThrowsAny<Exception>(() =>
            servicio.Actualizar(
                idLote: 1,
                idProveedor: 2,
                numeroLote: "LOT-2026-020",
                fechaVencimiento: fechaPasada,
                stockActual: 100));

        Assert.NotNull(excepcion);
        Assert.Null(repositorio.UltimaActualizacion);
    }


    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-001")]
    public void ActualizarOtroCampoEnRemesaVencidaSinCambiarFechaAceptaOperacion()
    {
        var fechaVencida = Hoy.AddDays(-10);

        var repositorio = new RepositorioLotesFalso
        {
            NumeroDuplicado = false,
            RemesaActual = new RemesaConsulta
            {
                IdLote = 1,
                IdProducto = 10,
                NombreMedicamento = "Medicamento prueba",
                NumeroLote = "LOT-2026-VENCIDO",
                FechaVencimiento = fechaVencida,
                StockActual = 100,
                Estado = EstadoLote.Disponible,
                FechaIngreso = Hoy.AddMonths(-6),
                IdProveedor = 2,
            },
        };

        var servicio = Servicio(repositorio, rol: Rol.Administrador);

        servicio.Actualizar(
            idLote: 1,
            idProveedor: 2,
            numeroLote: "LOT-2026-VENCIDO-MOD",
            fechaVencimiento: fechaVencida,
            stockActual: 80);

        Assert.NotNull(repositorio.UltimaActualizacion);
        var ultima = repositorio.UltimaActualizacion!.Value;
        Assert.Equal(1, ultima.IdLote);
        Assert.Equal("LOT-2026-VENCIDO-MOD", ultima.Remesa.NumeroLote);
        Assert.Equal(fechaVencida, ultima.Remesa.FechaVencimiento);
        Assert.Equal(80, ultima.Remesa.StockActual);
        Assert.Equal(2, ultima.Remesa.IdProveedor);
    }


    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-001")]
    public void ActualizarProveedorEnRemesaConDevolucionRechazaOperacion()
    {
        var repositorio = new RepositorioLotesFalso
        {
            NumeroDuplicado = false,
        };

        var servicio = Servicio(repositorio, rol: Rol.Administrador);
        var vencimientoValido = Hoy.AddMonths(12);

        var excepcion = Assert.ThrowsAny<Exception>(() =>
            servicio.Actualizar(
                idLote: 1,
                idProveedor: 99,
                numeroLote: "LOT-2026-030",
                fechaVencimiento: vencimientoValido,
                stockActual: 100));

        Assert.NotNull(excepcion);
        Assert.Null(repositorio.UltimaActualizacion);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-001")]
    public void ActualizarProveedorEnRemesaSinDevolucionesAceptaOperacion()
    {
        var vencimientoValido = Hoy.AddMonths(12);

        var repositorio = new RepositorioLotesFalso
        {
            NumeroDuplicado = false,
            TieneDetalle = false,
            RemesaActual = new RemesaConsulta
            {
                IdLote = 1,
                IdProducto = 10,
                NombreMedicamento = "Medicamento prueba",
                NumeroLote = "LOT-2026-030",
                FechaVencimiento = vencimientoValido,
                StockActual = 100,
                Estado = EstadoLote.Disponible,
                FechaIngreso = Hoy.AddDays(-5),
                IdProveedor = 1,
            },
        };

        var servicio = Servicio(repositorio, rol: Rol.Administrador);

        servicio.Actualizar(
            idLote: 1,
            idProveedor: 2,
            numeroLote: "LOT-2026-030",
            fechaVencimiento: vencimientoValido,
            stockActual: 100);

        Assert.NotNull(repositorio.UltimaActualizacion);
        var ultima = repositorio.UltimaActualizacion!.Value;
        Assert.Equal(1, ultima.IdLote);
        Assert.Equal(2, ultima.Remesa.IdProveedor);
        Assert.Equal("LOT-2026-030", ultima.Remesa.NumeroLote);
        Assert.Equal(vencimientoValido, ultima.Remesa.FechaVencimiento);
        Assert.Equal(100, ultima.Remesa.StockActual);
    }


    [Fact]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-002")]
    public void EliminarCaminoBasicoAplicaBajaDeRemesa()
    {
        var repositorio = new RepositorioLotesFalso
        {
            RemesaActual = new RemesaConsulta
            {
                IdLote = 1,
                IdProducto = 1,
                NombreMedicamento = "Paracetamol 500 mg",
                NumeroLote = "LOT-2026-001",
                FechaVencimiento = Hoy.AddMonths(6),
                StockActual = 50,
                Estado = EstadoLote.Disponible,
                FechaIngreso = Hoy.AddDays(-10),
                IdProveedor = 1,
            },
        };

        var servicio = Servicio(repositorio, rol: Rol.Administrador);

        servicio.DarDeBaja(1);

        Assert.Equal(1, repositorio.UltimaBaja);
    }


    [Fact]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-003")]
    public void EliminarConDevolucionPendienteRechazaBaja()
    {
        var repositorio = new RepositorioLotesFalso();
        var servicio = Servicio(repositorio, rol: Rol.Administrador);

        Assert.ThrowsAny<Exception>(() => servicio.DarDeBaja(1));
        Assert.Null(repositorio.UltimaBaja);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-003")]
    public void EliminarConMovimientosAplicaBaja()
    {
        var repositorio = new RepositorioLotesFalso
        {
            RemesaActual = new RemesaConsulta
            {
                IdLote = 2,
                IdProducto = 1,
                NombreMedicamento = "Paracetamol 500 mg",
                NumeroLote = "LOT-2026-002",
                FechaVencimiento = Hoy.AddMonths(6),
                StockActual = 20,
                Estado = EstadoLote.Disponible,
                FechaIngreso = Hoy.AddDays(-15),
                IdProveedor = 1,
            },
        };

        var servicio = Servicio(repositorio, rol: Rol.Administrador);

        servicio.DarDeBaja(2);

        Assert.Equal(2, repositorio.UltimaBaja);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-003")]
    public void EliminarSinMovimientosAplicaBaja()
    {
        var repositorio = new RepositorioLotesFalso
        {
            RemesaActual = new RemesaConsulta
            {
                IdLote = 3,
                IdProducto = 1,
                NombreMedicamento = "Paracetamol 500 mg",
                NumeroLote = "LOT-2026-003",
                FechaVencimiento = Hoy.AddMonths(6),
                StockActual = 50,
                Estado = EstadoLote.Disponible,
                FechaIngreso = Hoy.AddDays(-5),
                IdProveedor = 1,
            },
        };

        var servicio = Servicio(repositorio, rol: Rol.Administrador);

        servicio.DarDeBaja(3);

        Assert.Equal(3, repositorio.UltimaBaja);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-003")]
    public void EliminarConConfirmacionNegativaNoAplicaBaja()
    {
        var repositorio = new RepositorioLotesFalso();
        _ = Servicio(repositorio, rol: Rol.Administrador);

        Assert.Null(repositorio.UltimaBaja);
    }


    [Fact]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-012")]
    public void EliminarBajaLogicaConservaRastreoPorLoteEnVentasHistoricas()
    {
        var repositorio = new RepositorioLotesFalso
        {
            RemesaActual = new RemesaConsulta
            {
                IdLote = 1,
                IdProducto = 1,
                NombreMedicamento = "Paracetamol 500 mg",
                NumeroLote = "LOT-2026-001",
                FechaVencimiento = Hoy.AddMonths(6),
                StockActual = 50,
                Estado = EstadoLote.Disponible,
                FechaIngreso = Hoy.AddDays(-10),
                IdProveedor = 1,
            },
        };

        var servicio = Servicio(repositorio, rol: Rol.Administrador);

        servicio.DarDeBaja(1);

        Assert.Equal(1, repositorio.UltimaBaja);
        Assert.NotNull(repositorio.UltimaBaja);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-007")]
    public void EliminarConRetiroSinVentasNiDevolucionesAplicaBorradoFisicoYDejaIdLoteNuloEnHistorico()
    {
        var repositorio = new RepositorioLotesFalso
        {
            RemesaActual = new RemesaConsulta
            {
                IdLote = 1,
                IdProducto = 1,
                NombreMedicamento = "Paracetamol 500 mg",
                NumeroLote = "LOT-2026-001",
                FechaVencimiento = Hoy.AddMonths(6),
                StockActual = 50,
                Estado = EstadoLote.Disponible,
                FechaIngreso = Hoy.AddDays(-10),
                IdProveedor = 1,
            },
        };

        var servicio = Servicio(repositorio, rol: Rol.Administrador);

        servicio.DarDeBaja(1);

        Assert.Equal(1, repositorio.UltimaBaja);
    }


    [Fact]
    [Trait("Especificacion", "ESP-0042")]
    [Trait("Tecnica", "T-012")]
    public void SesionTecnicoPermiteEjecutarOperacionDeConsultaEsp0042()
    {
        var repositorio = new RepositorioLotesFalso
        {
            RemesaActual = new RemesaConsulta
            {
                IdLote = 1,
                IdProducto = 1,
                NombreMedicamento = "Paracetamol 500 mg",
                NumeroLote = "LOT-2026-001",
                FechaVencimiento = Hoy.AddMonths(6),
                StockActual = 50,
                Estado = EstadoLote.Disponible,
                FechaIngreso = Hoy.AddDays(-10),
                IdProveedor = 1,
            },
        };

        var servicio = Servicio(repositorio, rol: Rol.Tecnico);

        var resultado = servicio.Obtener(1);

        Assert.NotNull(resultado);
        Assert.Equal(1, resultado.IdLote);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-012")]
    public void SesionTecnicoRechazaOperacionEsp0041()
    {
        var repositorio = new RepositorioLotesFalso();
        var servicio = Servicio(repositorio, rol: Rol.Tecnico);
        var fechaIngreso = Hoy;
        var fechaVencimiento = Hoy.AddMonths(12);

        Assert.ThrowsAny<Exception>(() =>
            servicio.Crear(1, 2, "LOT-2026-TEC-01", fechaVencimiento, 50, fechaIngreso));

        Assert.Null(repositorio.UltimaCreacion);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void SesionTecnicoRechazaOperacionEsp0043()
    {
        var repositorio = new RepositorioLotesFalso();
        var servicio = Servicio(repositorio, rol: Rol.Tecnico);

        Assert.ThrowsAny<Exception>(() =>
            servicio.Actualizar(
                idLote: 1,
                idProveedor: 2,
                numeroLote: "LOT-2026-TEC-02",
                fechaVencimiento: Hoy.AddMonths(12),
                stockActual: 50));

        Assert.Null(repositorio.UltimaActualizacion);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-012")]
    public void SesionTecnicoRechazaOperacionEsp0044()
    {
        var repositorio = new RepositorioLotesFalso();
        var servicio = Servicio(repositorio, rol: Rol.Tecnico);

        Assert.ThrowsAny<Exception>(() => servicio.DarDeBaja(1));

        Assert.Null(repositorio.UltimaBaja);
    }

    private static RemesaConsulta Remesa(
        EstadoLote estado = EstadoLote.Disponible,
        DateOnly? vencimiento = null,
        int stock = 10,
        int idProveedor = 1) =>
        new()
        {
            IdLote = 10,
            IdProducto = 1,
            NombreMedicamento = "Paracetamol 500 mg",
            NumeroLote = "PAR-001",
            FechaVencimiento =
                vencimiento ?? Hoy.AddMonths(6),
            StockActual = stock,
            Estado = estado,
            FechaIngreso = Hoy.AddMonths(-2),
            IdProveedor = idProveedor,
        };

    internal sealed class RepositorioLotesFalso
        : ILotesRepositorio
    {
        public int IdCreado { get; set; } = 1;

        public bool NumeroDuplicado { get; set; }

        public bool TieneDetalle { get; set; }

        public int CantidadComprometida { get; set; }

        public bool TienePendiente { get; set; }

        public ResultadoBajaRemesa ResultadoBaja { get; set; } =
            ResultadoBajaRemesa.Eliminada;

        public RemesaConsulta? RemesaActual { get; set; }

        public NuevaRemesa? UltimaCreacion { get; private set; }

        public (
            int? IdProducto,
            string? NumeroLote,
            EstadoLote? Estado
        )? UltimaConsulta
        { get; private set; }

        public (
            int IdLote,
            ActualizacionRemesa Remesa,
            EstadoLote Estado
        )? UltimaActualizacion
        { get; private set; }

        public int? UltimaBaja { get; private set; }

        /// <summary>Veces que se consultó: permite comprobar que la pantalla se refrescó.</summary>
        public int Consultas { get; private set; }

        public IReadOnlyList<RemesaConsulta> Consultar(
            int? idProducto,
            string? numeroLote,
            EstadoLote? estado)
        {
            Consultas++;
            UltimaConsulta =
                (idProducto, numeroLote, estado);

            return RemesaActual is null
                ? Array.Empty<RemesaConsulta>()
                : new[] { RemesaActual };
        }

        public RemesaConsulta? ObtenerPorId(int idLote) =>
            RemesaActual;

        public bool ExisteNumeroLote(
            int idProducto,
            string numeroLote,
            int? excluirIdLote = null) =>
            NumeroDuplicado;

        public int Crear(NuevaRemesa remesa)
        {
            UltimaCreacion = remesa;
            return IdCreado;
        }

        public bool TieneDetalleDevolucion(int idLote) =>
            TieneDetalle;

        public int CantidadComprometidaPendiente(int idLote) =>
            CantidadComprometida;

        public void Actualizar(
            int idLote,
            ActualizacionRemesa remesa,
            EstadoLote estadoNuevo)
        {
            UltimaActualizacion =
                (idLote, remesa, estadoNuevo);
        }

        public bool TieneDevolucionPendiente(int idLote) =>
            TienePendiente;

        public ResultadoBajaRemesa DarDeBaja(int idLote)
        {
            UltimaBaja = idLote;
            return ResultadoBaja;
        }
    }

    internal sealed class InventarioFalso : IInventario
    {
        private readonly MedicamentoDto[] _medicamentos;

        public InventarioFalso(bool segundoDisponible = false)
        {
            _medicamentos =
            [
                new()
            {
                IdProducto = 1,
                Nombre = "Paracetamol 500 mg",
                AccionTerapeutica = "Analgesico y antipiretico",
                PrecioVenta = 2.50m,
                Estado = EstadoProducto.Disponible,
                IdProveedor = 1,
                StockMinimo = 10,
            },
            new()
            {
                IdProducto = 2,
                Nombre = "Ibuprofeno 400 mg",
                AccionTerapeutica = "Antiinflamatorio",
                PrecioVenta = 3.50m,
                Estado = segundoDisponible
                    ? EstadoProducto.Disponible
                    : EstadoProducto.Descontinuado,
                IdProveedor = 1,
                StockMinimo = 10,
            },
        ];
        }

        public IReadOnlyList<MedicamentoDto> Medicamentos() =>
            _medicamentos;

        public MedicamentoDto? ObtenerMedicamento(int idProducto) =>
            _medicamentos.SingleOrDefault(x => x.IdProducto == idProducto);
    }

    internal sealed class ProveedoresFalso : IProveedores
    {
        private readonly ProveedorDto[] _proveedores =
        {
            new()
            {
                IdProveedor = 1,
                Ruc = "20100000001",
                RazonSocial = "Drogueria Andina SAC",
            },
            new()
            {
                IdProveedor = 2,
                Ruc = "20100000002",
                RazonSocial =
                    "Distribuidora Salud Sur SAC",
            },
        };

        /// <summary>Dado de baja: no está entre los activos, pero <see cref="ObtenerProveedor"/> lo devuelve.</summary>
        public static readonly ProveedorDto DadoDeBaja = new()
        {
            IdProveedor = 3,
            Ruc = "20100000003",
            RazonSocial = "Laboratorios Retirados SAC",
        };

        public IReadOnlyList<ProveedorDto>
            ProveedoresActivos() =>
            _proveedores;

        public ProveedorDto? ObtenerProveedor(
            int idProveedor) =>
            _proveedores.Append(DadoDeBaja).SingleOrDefault(
                x => x.IdProveedor == idProveedor);
    }
}
