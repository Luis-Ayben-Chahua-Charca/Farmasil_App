using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.Seguridad;

namespace FarmasilApp.Pruebas.LOT;

public class LotesServicioPruebas
{
    private static readonly DateOnly Hoy = new(2026, 11, 25);

    private static readonly PreciosRemesa Precios = new(2.50m);

    private static LotesServicio Servicio(
        RepositorioLotesFalso repositorio,
        Rol rol = Rol.Administrador,
        InventarioFalso? inventario = null,
        ProveedoresFalso? proveedores = null) =>
        new(
            repositorio,
            inventario ?? new InventarioFalso(),
            proveedores ?? new ProveedoresFalso(),
            new UsuariosSimulado(),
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
            fechaIngreso: Hoy,
            tipo: TipoMedicamento.Generico,
            marca: null,
            codigoBarras: null,
            precios: Precios);

        Assert.Equal(15, id.IdLote);
        Assert.Null(id.PorConfirmar);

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
                fechaIngreso: Hoy,
                tipo: TipoMedicamento.Generico,
                marca: null,
                codigoBarras: null,
                precios: Precios));

        Assert.Equal(
            MensajesLotes.ProductoNoDisponible,
            ex.Message);

        Assert.Null(repositorio.UltimaCreacion);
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
                fechaIngreso: Hoy,
                tipo: TipoMedicamento.Generico,
                marca: null,
                codigoBarras: null,
                precios: Precios));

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
                fechaIngreso: Hoy.AddDays(1),
                tipo: TipoMedicamento.Generico,
                marca: null,
                codigoBarras: null,
                precios: Precios));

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
            stockMostrado: repositorio.RemesaActual!.StockActual,
            idProveedor: 1,
            numeroLote: "PAR-CORREGIDO",
            fechaVencimiento: Hoy.AddDays(-10),
            stockActual: 7,
            tipo: TipoMedicamento.Generico,
            marca: null,
            codigoBarras: null,
            precios: Precios);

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
                stockMostrado: repositorio.RemesaActual!.StockActual,
                idProveedor: 1,
                numeroLote: "PAR-001",
                fechaVencimiento: Hoy.AddDays(-1),
                stockActual: 8,
                tipo: TipoMedicamento.Generico,
                marca: null,
                codigoBarras: null,
                precios: Precios));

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
                stockMostrado: repositorio.RemesaActual!.StockActual,
                idProveedor: 2,
                numeroLote: "PAR-001",
                fechaVencimiento: Hoy.AddMonths(6),
                stockActual: 8,
                tipo: TipoMedicamento.Generico,
                marca: null,
                codigoBarras: null,
                precios: Precios));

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
    public void ElTecnicoTambienSabeSiElProveedorQuedaFijo()
    {
        var repositorio = new RepositorioLotesFalso { RemesaActual = Remesa(), TieneDetalle = true };

        Assert.True(Servicio(repositorio, Rol.Tecnico).ProveedorFijoPorDevolucion(10));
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
                stockMostrado: repositorio.RemesaActual!.StockActual,
                idProveedor: 1,
                numeroLote: "PAR-001",
                fechaVencimiento: Hoy.AddMonths(6),
                stockActual: 5,
                tipo: TipoMedicamento.Generico,
                marca: null,
                codigoBarras: null,
                precios: Precios));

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
            stockMostrado: repositorio.RemesaActual!.StockActual,
            idProveedor: 1,
            numeroLote: "PAR-001",
            fechaVencimiento: Hoy.AddMonths(6),
            stockActual: 0,
            tipo: TipoMedicamento.Generico,
            marca: null,
            codigoBarras: null,
            precios: Precios);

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
            stockMostrado: repositorio.RemesaActual!.StockActual,
            idProveedor: 1,
            numeroLote: "PAR-001",
            fechaVencimiento: vencida,
            stockActual: 4,
            tipo: TipoMedicamento.Generico,
            marca: null,
            codigoBarras: null,
            precios: Precios);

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
            stockMostrado: repositorio.RemesaActual!.StockActual,
            idProveedor: 1,
            numeroLote: "PAR-001",
            fechaVencimiento: Hoy.AddMonths(6),
            stockActual: 0,
            tipo: TipoMedicamento.Generico,
            marca: null,
            codigoBarras: null,
            precios: Precios);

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
            stockMostrado: repositorio.RemesaActual!.StockActual,
            idProveedor: 1,
            numeroLote: "PAR-001",
            fechaVencimiento: Hoy.AddMonths(6),
            stockActual: 10,
            tipo: TipoMedicamento.Generico,
            marca: null,
            codigoBarras: null,
            precios: Precios);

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
    [Trait("Especificacion", "RNF-0006")]
    [Trait("Tecnica", "T-012")]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Especificacion", "ESP-0042")]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Especificacion", "ESP-0057")]
    public void ElTecnicoRegistraYActualizaPeroNoDaDeBajaNiVeElHistorial()
    {
        var repositorio = new RepositorioLotesFalso { RemesaActual = Remesa() };
        var servicio = Servicio(repositorio, Rol.Tecnico);

        Assert.Single(servicio.Consultar(null, null, null));
        Assert.Equal(10, servicio.Obtener(10).IdLote);

        servicio.Crear(
            1, 1, "PAR-002", Hoy.AddMonths(6), 10, Hoy, TipoMedicamento.Generico, null, null, Precios, 12m, 10);
        Assert.Equal(1.2m, repositorio.UltimaCreacion?.CostoUnitario);

        servicio.Actualizar(
            10, 10, 1, "PAR-001", Hoy.AddMonths(6), 0, TipoMedicamento.Generico, null, null, Precios, 5m, 10);
        Assert.Equal(0.5m, repositorio.UltimaActualizacion?.Remesa.CostoUnitario);
        Assert.Equal(TipoMovimientoLote.Ajuste, repositorio.UltimoMovimiento?.Tipo);

        Assert.Throws<AccesoDenegadoException>(() => servicio.VerificarBaja(10));
        Assert.Throws<AccesoDenegadoException>(() => servicio.DarDeBaja(10, 10, MotivoBaja.Deterioro, null));
        Assert.Throws<AccesoDenegadoException>(() => servicio.Historial(10));
        Assert.Null(repositorio.UltimaBaja);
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
            fechaIngreso: Hoy,
            tipo: TipoMedicamento.Generico,
            marca: null,
            codigoBarras: null,
            precios: Precios);

        repositorio.IdCreado = 22;

        var idSegundo = servicio.Crear(
            idProducto: 2,
            idProveedor: 1,
            numeroLote: "LOT-COMUN-001",
            fechaVencimiento: Hoy.AddMonths(8),
            stockInicial: 25,
            fechaIngreso: Hoy,
            tipo: TipoMedicamento.Generico,
            marca: null,
            codigoBarras: null,
            precios: Precios);

        Assert.Equal(21, idPrimero.IdLote);
        Assert.Equal(22, idSegundo.IdLote);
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
                fechaIngreso: Hoy,
                tipo: TipoMedicamento.Generico,
                marca: null,
                codigoBarras: null,
                precios: Precios));

        Assert.Equal(MensajesLotes.FechaVencimientoInvalida, ex.Message);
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
            fechaIngreso: Hoy,
            tipo: TipoMedicamento.Generico,
            marca: null,
            codigoBarras: null,
            precios: Precios);

        Assert.Equal(30, id.IdLote);
        Assert.NotNull(repositorio.UltimaCreacion);
        Assert.Equal(fechaVencimiento, repositorio.UltimaCreacion!.FechaVencimiento);
        Assert.Equal(1, repositorio.UltimaCreacion.StockInicial);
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
            stockMostrado: repositorio.RemesaActual!.StockActual,
            idProveedor: 2,
            numeroLote: "  LOT-2026-MOD  ",
            fechaVencimiento: nuevoVencimiento,
            stockActual: 150,
            tipo: TipoMedicamento.Generico,
            marca: null,
            codigoBarras: null,
            precios: Precios);

        Assert.NotNull(repositorio.UltimaActualizacion);
        var ultima = repositorio.UltimaActualizacion!.Value;
        Assert.Equal(1, ultima.IdLote);
        Assert.Equal(EstadoLote.Disponible, ultima.Estado);
        Assert.Equal("LOT-2026-MOD", ultima.Remesa.NumeroLote);
        Assert.Equal(nuevoVencimiento, ultima.Remesa.FechaVencimiento);
        Assert.Equal(150, ultima.Remesa.StockActual);
        Assert.Equal(2, ultima.Remesa.IdProveedor);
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
                stockMostrado: repositorio.RemesaActual!.StockActual,
                idProveedor: 2,
                numeroLote: "LOT-2026-EXISTENTE",
                fechaVencimiento: vencimientoValido,
                stockActual: 100,
                tipo: TipoMedicamento.Generico,
                marca: null,
                codigoBarras: null,
                precios: Precios));

        Assert.Contains("ya existe", excepcion.Message, StringComparison.OrdinalIgnoreCase);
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
            stockMostrado: repositorio.RemesaActual!.StockActual,
            idProveedor: 2,
            numeroLote: "LOT-2026-030",
            fechaVencimiento: vencimientoValido,
            stockActual: 100,
            tipo: TipoMedicamento.Generico,
            marca: null,
            codigoBarras: null,
            precios: Precios);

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
    [Trait("Tecnica", "T-003")]
    public void EliminarConDevolucionPendienteRechazaBaja()
    {
        var repositorio = new RepositorioLotesFalso
        {
            RemesaActual = Remesa(),
            TienePendiente = true,
        };
        var servicio = Servicio(repositorio, rol: Rol.Administrador);

        var excepcion = Assert.Throws<ReglaDeNegocioException>(() => servicio.DarDeBaja(10, 10, MotivoBaja.Deterioro, null));

        Assert.Equal(MensajesLotes.DevolucionPendiente, excepcion.Message);
        Assert.Null(repositorio.UltimaBaja);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-002")]
    public void CrearGuardaElTipoYLaMarcaYRegistraElCodigoDeBarras()
    {
        var repositorio = new RepositorioLotesFalso();
        var inventario = new InventarioFalso();

        CrearConMarca(repositorio, inventario, TipoMedicamento.Comercial, "  Marca Andina ", "7750000000011");

        Assert.Equal(TipoMedicamento.Comercial, repositorio.UltimaCreacion!.Tipo);
        Assert.Equal("Marca Andina", repositorio.UltimaCreacion.Marca);
        Assert.Equal("Marca Andina", repositorio.UltimaMarcaComprobada);
        Assert.Equal(("7750000000011", 1, TipoMedicamento.Comercial, "Marca Andina"), inventario.UltimoCodigo);
    }

    /// <summary>DEC-137: el código es opcional y un genérico puede no tener marca.</summary>
    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    public void CrearUnGenericoSinMarcaNiCodigoNoRegistraNingunCodigo(string? vacio)
    {
        var repositorio = new RepositorioLotesFalso();
        var inventario = new InventarioFalso();

        CrearConMarca(repositorio, inventario, TipoMedicamento.Generico, vacio, vacio);

        Assert.Equal(TipoMedicamento.Generico, repositorio.UltimaCreacion!.Tipo);
        Assert.Null(repositorio.UltimaCreacion.Marca);
        Assert.Null(inventario.UltimoCodigo);
    }

    [Theory]
    [InlineData(null, "Marca Andina", ReglaTipoYMarca.TipoObligatorio)]
    [InlineData(TipoMedicamento.Comercial, null, ReglaTipoYMarca.MarcaObligatoria)]
    [InlineData(TipoMedicamento.Comercial, "  ", ReglaTipoYMarca.MarcaObligatoria)]
    [InlineData(TipoMedicamento.Generico, "1234567890123456789012345678901234567890123456789012345678901", ReglaTipoYMarca.MarcaDemasiadoLarga)]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    public void CrearRechazaUnTipoOUnaMarcaQueNoCorresponden(TipoMedicamento? tipo, string? marca, string mensaje)
    {
        var repositorio = new RepositorioLotesFalso();

        var ex = Assert.Throws<ReglaDeNegocioException>(
            () => CrearConMarca(repositorio, new InventarioFalso(), tipo, marca, null));

        Assert.Equal(mensaje, ex.Message);
        Assert.Null(repositorio.UltimaCreacion);
    }

    /// <summary>DEC-137: al actualizar se corrigen el tipo y la marca, y se puede agregar un código.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-002")]
    public void ActualizarCambiaElTipoYLaMarcaYRegistraElCodigo()
    {
        var repositorio = new RepositorioLotesFalso { RemesaActual = Remesa() };
        var inventario = new InventarioFalso();

        Servicio(repositorio, inventario: inventario).Actualizar(
            idLote: 10,
            stockMostrado: repositorio.RemesaActual!.StockActual,
            idProveedor: 1,
            numeroLote: "PAR-001",
            fechaVencimiento: Hoy.AddMonths(6),
            stockActual: 10,
            tipo: TipoMedicamento.Comercial,
            marca: "Marca Sur",
            codigoBarras: "7750000000028",
            precios: Precios);

        var remesa = repositorio.UltimaActualizacion!.Value.Remesa;
        Assert.Equal(TipoMedicamento.Comercial, remesa.Tipo);
        Assert.Equal("Marca Sur", remesa.Marca);
        Assert.Equal("Marca Sur", repositorio.UltimaMarcaComprobada);
        Assert.Equal(("7750000000028", 1, TipoMedicamento.Comercial, "Marca Sur"), inventario.UltimoCodigo);
    }

    /// <summary>DEC-137: un código conocido se devuelve, uno nuevo no existe y el de un descontinuado se avisa.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    public void BuscarCodigoDistingueElConocidoElNuevoYElDeUnDescontinuado()
    {
        var inventario = new InventarioFalso();
        inventario.Codigos.Add(new() { Codigo = "111", IdProducto = 1, NombreMedicamento = "Paracetamol 500 mg" });
        inventario.Codigos.Add(new() { Codigo = "222", IdProducto = 2, NombreMedicamento = "Ibuprofeno 400 mg" });
        var servicio = Servicio(new RepositorioLotesFalso(), inventario: inventario);

        Assert.Equal(1, servicio.BuscarCodigo("111")!.Codigo.IdProducto);
        Assert.Null(servicio.BuscarCodigo("333"));
        var ex = Assert.Throws<ReglaDeNegocioException>(() => servicio.BuscarCodigo("222"));
        Assert.Equal("El código pertenece a «Ibuprofeno 400 mg», que está descontinuado.", ex.Message);
    }

    private static int CrearConMarca(
        RepositorioLotesFalso repositorio,
        InventarioFalso inventario,
        TipoMedicamento? tipo,
        string? marca,
        string? codigo) =>
        Servicio(repositorio, inventario: inventario).Crear(
            idProducto: 1,
            idProveedor: 1,
            numeroLote: "PAR-137",
            fechaVencimiento: Hoy.AddMonths(6),
            stockInicial: 10,
            fechaIngreso: Hoy,
            tipo: tipo,
            marca: marca,
            codigoBarras: codigo,
            precios: Precios).IdLote;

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
        : ILotesRepositorio, ILotesUnidadTrabajo
    {
        public int IdCreado { get; set; } = 1;

        public bool NumeroDuplicado { get; set; }

        public bool TieneDetalle { get; set; }

        public int CantidadComprometida { get; set; }

        public bool TienePendiente { get; set; }

        public RemesaConsulta? RemesaActual { get; set; }

        /// <summary>Remesas de la consulta, que sí aplica sus filtros; vacía usa <see cref="RemesaActual"/>.</summary>
        public List<RemesaConsulta> Registradas { get; } = [];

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

        public (int IdLote, EstadoLote Estado)? UltimaBaja { get; private set; }

        /// <summary>Lo que encuentra la reserva, si otra persona cambió la remesa después de leerla (DEC-138).</summary>
        public RemesaConsulta? RemesaAlReservar { get; set; }

        /// <summary>El movimiento que acompañó a la última escritura; nulo si no cambió el stock.</summary>
        public MovimientoRemesa? UltimoMovimiento { get; private set; }

        public List<MovimientoRemesa> Historial { get; } = new();

        public IReadOnlyList<MovimientoRemesa> Movimientos(int idLote) => Historial;

        public RemesaConsulta? Reservar(int idLote) => RemesaAlReservar ?? RemesaActual;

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

            if (Registradas.Count > 0)
            {
                return Registradas
                    .Where(x => idProducto is null || x.IdProducto == idProducto)
                    .Where(x => numeroLote is null || x.NumeroLote.Contains(numeroLote, StringComparison.OrdinalIgnoreCase))
                    .Where(x => estado is null || x.Estado == estado)
                    .ToArray();
            }

            return RemesaActual is null
                ? Array.Empty<RemesaConsulta>()
                : new[] { RemesaActual };
        }

        public RemesaConsulta? ObtenerPorId(int idLote) =>
            RemesaActual;

        public bool ExisteNumeroLote(
            int idProducto,
            string numeroLote,
            string? marca,
            int? excluirIdLote = null)
        {
            UltimaMarcaComprobada = marca;
            return NumeroDuplicado;
        }

        /// <summary>Marca con la que se comprobó la unicidad de la remesa (DEC-137).</summary>
        public string? UltimaMarcaComprobada { get; private set; }

        /// <summary>Remesa ya registrada con ese medicamento, lote y marca, o nula si no hay (DEC-135).</summary>
        public RemesaConsulta? Repetida { get; set; }

        public (int IdLote, int Stock, EstadoLote Estado, PreciosRemesa Precios, decimal? Costo)? UltimaSuma { get; private set; }

        public PreciosRemesa? UltimosPreciosRegistrados { get; set; }

        public (int IdProducto, TipoMedicamento Tipo, string? Marca)? PreciosPedidos { get; private set; }

        public PreciosRemesa? UltimosPrecios(int idProducto, TipoMedicamento tipo, string? marca)
        {
            PreciosPedidos = (idProducto, tipo, marca);
            return UltimosPreciosRegistrados;
        }

        public RemesaConsulta? ReservarRepetida(int idProducto, string numeroLote, string? marca)
        {
            UltimaMarcaComprobada = marca;
            return Repetida;
        }

        public void Sumar(
            int idLote, EstadoLote estadoNuevo, PreciosRemesa precios, decimal? costoUnitario, MovimientoRemesa ingreso)
        {
            UltimaSuma = (idLote, ingreso.StockResultante, estadoNuevo, precios, costoUnitario);
            UltimoMovimiento = ingreso;
        }

        public Dictionary<int, IReadOnlyList<string>> Marcas { get; } = new();

        public IReadOnlyDictionary<int, IReadOnlyList<string>> MarcasPorMedicamento() => Marcas;

        /// <summary>Sin base no hay qué revertir: la atomicidad se prueba en LotesRepositorioBaseDatosPruebas.</summary>
        public T EjecutarTransaccion<T>(Func<ILotesUnidadTrabajo, T> operacion) => operacion(this);

        public int Crear(NuevaRemesa remesa, MovimientoRemesa ingreso)
        {
            UltimaCreacion = remesa;
            UltimoMovimiento = ingreso;
            return IdCreado;
        }

        public bool TieneDetalleDevolucion(int idLote) =>
            TieneDetalle;

        public int CantidadComprometidaPendiente(int idLote) =>
            CantidadComprometida;

        public void Actualizar(
            int idLote,
            ActualizacionRemesa remesa,
            EstadoLote estadoNuevo,
            MovimientoRemesa? ajuste)
        {
            UltimaActualizacion =
                (idLote, remesa, estadoNuevo);
            UltimoMovimiento = ajuste;
        }

        public bool TieneDevolucionPendiente(int idLote) =>
            TienePendiente;

        public void DarDeBaja(int idLote, EstadoLote estadoNuevo, MovimientoRemesa baja)
        {
            UltimaBaja = (idLote, estadoNuevo);
            UltimoMovimiento = baja;
        }
    }

    internal sealed class InventarioFalso : IInventario
    {
        private readonly MedicamentoDto[] _medicamentos;

        public InventarioFalso(
            bool segundoDisponible = false, int idProveedorPrimero = 1, int idProveedorSegundo = 1)
        {
            _medicamentos =
            [
                new()
            {
                IdProducto = 1,
                Nombre = "Paracetamol 500 mg",
                AccionesTerapeuticas = ["Analgesico", "Antipiretico"],
                Estado = EstadoProducto.Disponible,
                IdProveedor = idProveedorPrimero,
                StockMinimo = 10,
            },
            new()
            {
                IdProducto = 2,
                Nombre = "Ibuprofeno 400 mg",
                AccionesTerapeuticas = ["Antiinflamatorio"],
                Estado = segundoDisponible
                    ? EstadoProducto.Disponible
                    : EstadoProducto.Descontinuado,
                IdProveedor = idProveedorSegundo,
                StockMinimo = 10,
            },
        ];
        }

        public IReadOnlyList<MedicamentoDto> Medicamentos() =>
            _medicamentos;

        public MedicamentoDto? ObtenerMedicamento(int idProducto) =>
            _medicamentos.SingleOrDefault(x => x.IdProducto == idProducto);

        public List<CodigoBarrasDto> Codigos { get; } = new();

        public (string Codigo, int IdProducto, TipoMedicamento Tipo, string? Marca)? UltimoCodigo { get; private set; }

        public CodigoBarrasDto? BuscarCodigo(string codigo) =>
            Codigos.SingleOrDefault(x => x.Codigo == codigo);

        public void RegistrarCodigo(string codigo, int idProducto, TipoMedicamento tipo, string? marca) =>
            UltimoCodigo = (codigo, idProducto, tipo, marca);
    }

    internal sealed class ProveedoresFalso : IProveedores
    {
        /// <summary>Simula que la base no responde.</summary>
        public bool Falla { get; set; }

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
            Falla ? throw new InvalidOperationException("Falla simulada de la base de datos.") : _proveedores;

        public ProveedorDto? ObtenerProveedor(
            int idProveedor) =>
            _proveedores.Append(DadoDeBaja).SingleOrDefault(
                x => x.IdProveedor == idProveedor);
    }
}
