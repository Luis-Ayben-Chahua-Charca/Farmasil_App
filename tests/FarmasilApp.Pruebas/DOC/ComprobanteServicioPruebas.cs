using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DOC;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;

namespace FarmasilApp.Pruebas.DOC;

public class ComprobanteServicioPruebas
{
    // =========================================================
    // PRUEBAS DE CONSULTA - ESP-0010
    // =========================================================

    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-002")]
    public void ConsultarNormalizaFiltrosYReduceLaFechaADia()
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var servicio = CrearServicio(repositorio, new VentasFalsas());

        var fecha = new DateTime(2026, 11, 17, 15, 42, 10);

        servicio.Consultar(" Boleta ", " B001-000123 ", fecha);

        Assert.NotNull(repositorio.UltimoFiltro);
        Assert.Equal("Boleta", repositorio.UltimoFiltro.TipoComprobante);
        Assert.Equal("B001-000123", repositorio.UltimoFiltro.NumeroComprobante);
        Assert.Equal(fecha.Date, repositorio.UltimoFiltro.FechaEmision);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-001")]
    public void TodosYLosFiltrosVaciosSeConviertenEnNulos()
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var servicio = CrearServicio(repositorio, new VentasFalsas());

        servicio.Consultar("Todos", "   ", null);

        Assert.NotNull(repositorio.UltimoFiltro);
        Assert.Null(repositorio.UltimoFiltro.TipoComprobante);
        Assert.Null(repositorio.UltimoFiltro.NumeroComprobante);
        Assert.Null(repositorio.UltimoFiltro.FechaEmision);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-001")]
    [InlineData("Nota de crédito")]
    [InlineData("boleta electrónica")]
    public void TipoNoPermitidoLanzaReglaDeNegocioException(string tipo)
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var servicio = CrearServicio(repositorio, new VentasFalsas());

        var excepcion = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.Consultar(tipo, null, null));

        Assert.Equal(MensajesComprobantes.TipoInvalido, excepcion.Message);
        Assert.Null(repositorio.UltimoFiltro);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-001")]
    public void NumeroMayorAVeinteCaracteresLanzaReglaDeNegocioException()
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var servicio = CrearServicio(repositorio, new VentasFalsas());

        var excepcion = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.Consultar(null, "123456789012345678901", null));

        Assert.Equal(
            MensajesComprobantes.NumeroDemasiadoLargo,
            excepcion.Message);

        Assert.Null(repositorio.UltimoFiltro);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-006")]
    public void ConsultaObtieneElImporteMedianteIVentasYConservaComprobantesAnulados()
    {
        var repositorio = new ComprobanteRepositorioFalso
        {
            Resultados = new[]
            {
                Comprobante(10, 25, "B001-000010", "Anulado"),
                Comprobante(11, 26, "F001-000011", "Emitido")
            }
        };

        var ventas = new VentasFalsas();

        ventas.Agregar(new VentaDto
        {
            IdVenta = 25,
            MontoTotal = 18.50m
        });

        ventas.Agregar(new VentaDto
        {
            IdVenta = 26,
            MontoTotal = 42.00m
        });

        var resultados = CrearServicio(repositorio, ventas)
            .Consultar(null, null, null);

        // DEC-116: una sola consulta a Ventas con todas las ventas, no una por comprobante.
        Assert.Equal(new[] { 25, 26 }, Assert.Single(ventas.Filtros).Ids);
        Assert.Empty(ventas.IdsConsultados);

        Assert.Equal(
            new[] { 18.50m, 42.00m },
            resultados.Select(item => item.MontoTotal));

        Assert.Equal("Anulado", resultados[0].EstadoDocumento);
        Assert.Equal("Emitido", resultados[1].EstadoDocumento);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-004")]
    public void UnaVentaConUnComprobanteAnuladoYOtroEmitidoSePideUnaSolaVez()
    {
        var repositorio = new ComprobanteRepositorioFalso
        {
            Resultados = new[]
            {
                Comprobante(11, 25, "B001-000011", "Emitido"),
                Comprobante(10, 25, "B001-000010", "Anulado")
            }
        };
        var ventas = new VentasFalsas();
        ventas.Agregar(new VentaDto { IdVenta = 25, MontoTotal = 18.50m });

        var resultados = CrearServicio(repositorio, ventas).Consultar(null, null, null);

        Assert.Equal(new[] { 25 }, Assert.Single(ventas.Filtros).Ids);
        Assert.Equal(new[] { 11, 10 }, resultados.Select(item => item.IdComprobante));
        Assert.All(resultados, item => Assert.Equal(18.50m, item.MontoTotal));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-002")]
    public void SiIVentasNoEncuentraLaVentaElImporteQuedaEnCero()
    {
        var repositorio = new ComprobanteRepositorioFalso
        {
            Resultados = new[]
            {
                Comprobante(1, 999, "B001-000001", "Emitido")
            }
        };

        var resultado = Assert.Single(
            CrearServicio(repositorio, new VentasFalsas())
                .Consultar(null, null, null));

        Assert.Equal(0m, resultado.MontoTotal);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-001")]
    public void RepositorioYVentasSonObligatorios()
    {
        Assert.Throws<ArgumentNullException>(
            () => new ComprobanteServicio(
                null!,
                new VentasFalsas(),
                new SesionSimulada()));

        Assert.Throws<ArgumentNullException>(
            () => new ComprobanteServicio(
                new ComprobanteRepositorioFalso(),
                null!,
                new SesionSimulada()));

        Assert.Throws<ArgumentNullException>(
            () => new ComprobanteServicio(
                new ComprobanteRepositorioFalso(),
                new VentasFalsas(),
                null!));
    }

    [Theory]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-001")]
    [InlineData("Todos")]
    [InlineData("todos")]
    [InlineData("12345678901234567890")]
    public void NumeroConservaElTextoInclusoSiEsTodosOAlcanzaElLimite(string numero)
    {
        var repositorio = new ComprobanteRepositorioFalso();

        CrearServicio(repositorio, new VentasFalsas())
            .Consultar("Todos", numero, null);

        Assert.Equal(numero, repositorio.UltimoFiltro!.NumeroComprobante);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-001")]
    [InlineData("31/02/2026")]
    [InlineData("29/02/2025")]
    [InlineData("fecha")]
    public void FechaInvalidaSeRechazaAntesDeConsultarElRepositorio(string fecha)
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var servicio = CrearServicio(repositorio, new VentasFalsas());

        var error = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.ConsultarConFechaTexto("Todos", null, fecha));

        Assert.Equal(MensajesComprobantes.FechaInvalida, error.Message);
        Assert.Equal(0, repositorio.Consultas);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-001")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void FechaTextoVaciaNoAplicaFiltro(string? fecha)
    {
        var repositorio = new ComprobanteRepositorioFalso();

        CrearServicio(repositorio, new VentasFalsas())
            .ConsultarConFechaTexto("Todos", null, fecha);

        Assert.Null(repositorio.UltimoFiltro!.FechaEmision);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-001")]
    [InlineData("17/11/2026")]
    [InlineData(" 17/11/2026 15:42:10 ")]
    public void FechaTextoValidaSeInterpretaPorDiaYMesYSeReduceAlDia(string fecha)
    {
        var repositorio = new ComprobanteRepositorioFalso();

        CrearServicio(repositorio, new VentasFalsas())
            .ConsultarConFechaTexto("Todos", null, fecha);

        Assert.Equal(
            new DateTime(2026, 11, 17),
            repositorio.UltimoFiltro!.FechaEmision);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-012")]
    [InlineData(Rol.Administrador)]
    [InlineData(Rol.Tecnico)]
    public void AmbosRolesConsultanYSeExigeLaSesionAntesDelRepositorio(Rol rol)
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var sesion = new SesionDeConsulta(rol, repositorio);
        var servicio = new ComprobanteServicio(
            repositorio,
            new VentasFalsas(),
            sesion);

        servicio.ConsultarConFechaTexto("Todos", null, null);

        Assert.Equal(rol, sesion.RolExigido);
        Assert.Equal(0, sesion.ConsultasAlExigirRol);
        Assert.Equal(1, repositorio.Consultas);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-012")]
    [InlineData(false)]
    [InlineData(true)]
    public void UnaSesionQueDeniegaElAccesoImpideConsultarEnAmbasEntradas(bool fechaTexto)
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var sesion = new SesionDeConsulta(Rol.Administrador, repositorio)
        {
            Denegar = true
        };

        var servicio = new ComprobanteServicio(
            repositorio,
            new VentasFalsas(),
            sesion);

        Assert.Throws<AccesoDenegadoException>(() =>
        {
            if (fechaTexto)
                servicio.ConsultarConFechaTexto("Todos", null, null);
            else
                servicio.Consultar("Todos", null, null);
        });

        Assert.Equal(0, repositorio.Consultas);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-012")]
    public void RolFueraDeLaMatrizSeRechazaAntesDelRepositorio()
    {
        var repositorio = new ComprobanteRepositorioFalso();

        var servicio = new ComprobanteServicio(
            repositorio,
            new VentasFalsas(),
            new SesionDeConsulta((Rol)99, repositorio));

        Assert.Throws<AccesoDenegadoException>(
            () => servicio.Consultar("Todos", null, null));

        Assert.Equal(0, repositorio.Consultas);
    }

    // =========================================================
    // PRUEBAS DE REGISTRO - ESP-0009
    // =========================================================

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-002")]
    public void RegistrarConDatosValidosGuardaElComprobante()
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var ventas = CrearVentasConUnaVenta(2, 4.00m);

        var servicio = CrearServicio(repositorio, ventas);

        servicio.Registrar(
            " Boleta ",
            " B001-000002 ",
            "24/11/2026",
            2);

        Assert.Equal(
            "B001-000002",
            repositorio.UltimoNumeroComprobanteRegistrado);

        Assert.Equal(
            "Boleta",
            repositorio.UltimoTipoComprobanteRegistrado);

        Assert.Equal(
            new DateTime(2026, 11, 24),
            repositorio.UltimaFechaEmisionRegistrada);

        Assert.Equal(2, repositorio.UltimaVentaRegistrada);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-002")]
    public void RegistrarConNumeroDuplicadoLanzaReglaDeNegocioException()
    {
        var repositorio = new ComprobanteRepositorioFalso
        {
            Resultados = new[]
            {
                Comprobante(10, 1, "B001-000002", "Emitido")
            }
        };

        var ventas = CrearVentasConUnaVenta(2, 4.00m);
        var servicio = CrearServicio(repositorio, ventas);

        var error = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.Registrar(
                "Boleta",
                "B001-000002",
                "24/11/2026",
                2));

        Assert.Equal(MensajesComprobantes.NumeroDuplicado, error.Message);
        Assert.Null(repositorio.UltimoNumeroComprobanteRegistrado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-002")]
    public void RegistrarConVentaYaEmitidaLanzaReglaDeNegocioException()
    {
        var repositorio = new ComprobanteRepositorioFalso
        {
            IdsVentasConComprobanteEmitido = new[] { 2 }
        };

        var ventas = CrearVentasConUnaVenta(2, 4.00m);
        var servicio = CrearServicio(repositorio, ventas);

        var error = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.Registrar(
                "Boleta",
                "B001-000003",
                "24/11/2026",
                2));

        Assert.Equal(MensajesComprobantes.VentaYaEmitida, error.Message);
        Assert.Null(repositorio.UltimoNumeroComprobanteRegistrado);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-001")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void RegistrarSinNumeroLanzaReglaDeNegocioException(string? numero)
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var servicio = CrearServicio(repositorio, new VentasFalsas());

        var error = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.Registrar(
                "Boleta",
                numero,
                "24/11/2026",
                2));

        Assert.Equal(MensajesComprobantes.NumeroObligatorio, error.Message);
        Assert.Null(repositorio.UltimoNumeroComprobanteRegistrado);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-001")]
    [InlineData("31/02/2026")]
    [InlineData("29/02/2025")]
    [InlineData("fecha")]
    public void RegistrarConFechaInvalidaLanzaReglaDeNegocioException(string fecha)
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var servicio = CrearServicio(repositorio, new VentasFalsas());

        var error = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.Registrar(
                "Boleta",
                "B001-000004",
                fecha,
                2));

        Assert.Equal(MensajesComprobantes.FechaInvalida, error.Message);
        Assert.Null(repositorio.UltimoNumeroComprobanteRegistrado);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-001")]
    [InlineData("Nota de crédito")]
    [InlineData("Boleta electrónica")]
    public void RegistrarConTipoInvalidoLanzaReglaDeNegocioException(string tipo)
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var servicio = CrearServicio(repositorio, new VentasFalsas());

        var error = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.Registrar(
                tipo,
                "B001-000005",
                "24/11/2026",
                2));

        Assert.Equal(MensajesComprobantes.TipoInvalido, error.Message);
        Assert.Null(repositorio.UltimoNumeroComprobanteRegistrado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-001")]
    public void RegistrarConNumeroMayorAVeinteCaracteresLanzaReglaDeNegocioException()
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var servicio = CrearServicio(repositorio, new VentasFalsas());

        var error = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.Registrar(
                "Boleta",
                "123456789012345678901",
                "24/11/2026",
                2));

        Assert.Equal(MensajesComprobantes.NumeroDemasiadoLargo, error.Message);
        Assert.Null(repositorio.UltimoNumeroComprobanteRegistrado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-002")]
    public void RegistrarConVentaInexistenteLanzaReglaDeNegocioException()
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var servicio = CrearServicio(repositorio, new VentasFalsas());

        var error = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.Registrar(
                "Boleta",
                "B001-000006",
                "24/11/2026",
                999));

        Assert.Equal(MensajesComprobantes.VentaNoEncontrada, error.Message);
        Assert.Null(repositorio.UltimoNumeroComprobanteRegistrado);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-012")]
    [InlineData(Rol.Administrador)]
    [InlineData(Rol.Tecnico)]
    public void AdministradorYTecnicoPuedenRegistrar(Rol rol)
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var ventas = CrearVentasConUnaVenta(2, 4.00m);
        var sesion = new SesionDeRegistro(rol);

        var servicio = new ComprobanteServicio(repositorio, ventas, sesion);

        servicio.Registrar(
            "Boleta",
            "B001-000007",
            "24/11/2026",
            2);

        Assert.Equal(rol, sesion.RolExigido);
        Assert.Equal(2, repositorio.UltimaVentaRegistrada);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-012")]
    public void RolNoAutorizadoNoPuedeRegistrar()
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var ventas = CrearVentasConUnaVenta(2, 4.00m);
        var sesion = new SesionDeRegistro((Rol)99);

        var servicio = new ComprobanteServicio(repositorio, ventas, sesion);

        Assert.Throws<AccesoDenegadoException>(
            () => servicio.Registrar(
                "Boleta",
                "B001-000008",
                "24/11/2026",
                2));

        Assert.Null(repositorio.UltimoNumeroComprobanteRegistrado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-002")]
    public void RegistrarComprobanteCaminoBasicoPrevisualizaSinRegistrarYConfirmaEmitido()
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var ventas = CrearVentasConUnaVenta(idVenta: 101, monto: 120.50m);
        var servicio = CrearServicio(repositorio, ventas);

        // 1. Previsualización: valida formato y fecha sin registrar en el repositorio
        var fechaValidada = servicio.ValidarDatosParaPrevisualizacion(
            tipoComprobante: "Boleta",
            numeroComprobante: "B001-000012",
            fechaEmisionTexto: "17/11/2026");

        Assert.Equal(new DateTime(2026, 11, 17), fechaValidada);
        Assert.Null(repositorio.UltimoNumeroComprobanteRegistrado);
        Assert.Empty(repositorio.Resultados);

        // 2. Confirmación / Registro: persiste con estado "Emitido" y asocia la venta
        servicio.Registrar(
            tipoComprobante: "Boleta",
            numeroComprobante: "B001-000012",
            fechaEmisionTexto: "17/11/2026",
            idVenta: 101);

        Assert.Equal("B001-000012", repositorio.UltimoNumeroComprobanteRegistrado);
        Assert.Equal("Boleta", repositorio.UltimoTipoComprobanteRegistrado);
        Assert.Equal(new DateTime(2026, 11, 17), repositorio.UltimaFechaEmisionRegistrada);
        Assert.Equal(101, repositorio.UltimaVentaRegistrada);

        var registrado = Assert.Single(repositorio.Resultados);
        Assert.Equal("Emitido", registrado.EstadoDocumento);
        Assert.Contains(101, repositorio.IdsVentasConComprobanteEmitido);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-004")]
    public void ConsultarVentasPendientesExcluyeVentasConComprobanteEmitido()
    {
        var repositorio = new ComprobanteRepositorioFalso
        {
            IdsVentasConComprobanteEmitido = new[] { 10, 20 }
        };

        var ventas = new VentasFalsas();
        ventas.Agregar(new VentaDto { IdVenta = 10, MontoTotal = 45.00m });
        ventas.Agregar(new VentaDto { IdVenta = 15, MontoTotal = 80.00m });
        ventas.Agregar(new VentaDto { IdVenta = 20, MontoTotal = 110.00m });
        ventas.Agregar(new VentaDto { IdVenta = 25, MontoTotal = 32.50m });

        var servicio = CrearServicio(repositorio, ventas);

        var pendientes = servicio.ConsultarVentasPendientes();

        var ids = pendientes.Select(v => v.IdVenta).ToArray();
        Assert.Equal(new[] { 15, 25 }, ids);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-001")]
    public void RegistrarComprobanteConNumeroDuplicadoLanzaReglaDeNegocioException()
    {
        var existente = Comprobante(
            idComprobante: 1,
            idVenta: 50,
            numero: "B001-000010",
            estado: "Emitido");

        var repositorio = new ComprobanteRepositorioFalso
        {
            Resultados = new[] { existente },
            IdsVentasConComprobanteEmitido = new[] { 50 }
        };

        var ventas = CrearVentasConUnaVenta(idVenta: 51, monto: 75.00m);
        var servicio = CrearServicio(repositorio, ventas);

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            servicio.Registrar(
                tipoComprobante: "Boleta",
                numeroComprobante: "  b001-000010  ",
                fechaEmisionTexto: "30/11/2026",
                idVenta: 51));

        Assert.Equal(MensajesComprobantes.NumeroDuplicado, ex.Message);
        Assert.Single(repositorio.Resultados);
        Assert.Null(repositorio.UltimoNumeroComprobanteRegistrado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-001")]
    public void RegistrarPrimerComprobanteConRepositorioVacioCreaRegistroConIdUno()
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var ventas = CrearVentasConUnaVenta(idVenta: 200, monto: 95.00m);
        var servicio = CrearServicio(repositorio, ventas);

        var ex = Record.Exception(() =>
            servicio.Registrar(
                tipoComprobante: "Factura",
                numeroComprobante: "F001-000001",
                fechaEmisionTexto: "30/11/2026",
                idVenta: 200));

        Assert.Null(ex);
        var creado = Assert.Single(repositorio.Resultados);
        Assert.Equal(1, creado.IdComprobante);
        Assert.Equal("Factura", creado.TipoComprobante);
        Assert.Equal("F001-000001", creado.NumeroComprobante);
        Assert.Equal(new DateTime(2026, 11, 30), creado.FechaEmision);
        Assert.Equal(200, creado.IdVenta);
        Assert.Equal("Emitido", creado.EstadoDocumento);
        Assert.Contains(200, repositorio.IdsVentasConComprobanteEmitido);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-001")]
    public void RegistrarComprobantePermiteEmitirBoletaYFacturaEnVentasDistintas()
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var ventas = new VentasFalsas();
        ventas.Agregar(new VentaDto { IdVenta = 301, MontoTotal = 45.00m });
        ventas.Agregar(new VentaDto { IdVenta = 302, MontoTotal = 280.00m });

        var servicio = CrearServicio(repositorio, ventas);

        servicio.Registrar(
            tipoComprobante: "Boleta",
            numeroComprobante: "B001-000021",
            fechaEmisionTexto: "30/11/2026",
            idVenta: 301);

        servicio.Registrar(
            tipoComprobante: "Factura",
            numeroComprobante: "F001-000015",
            fechaEmisionTexto: "30/11/2026",
            idVenta: 302);

        Assert.Equal(2, repositorio.Resultados.Count);

        var boleta = repositorio.Resultados.Single(c => c.IdVenta == 301);
        Assert.Equal("Boleta", boleta.TipoComprobante);
        Assert.Equal("B001-000021", boleta.NumeroComprobante);
        Assert.Equal("Emitido", boleta.EstadoDocumento);

        var factura = repositorio.Resultados.Single(c => c.IdVenta == 302);
        Assert.Equal("Factura", factura.TipoComprobante);
        Assert.Equal("F001-000015", factura.NumeroComprobante);
        Assert.Equal("Emitido", factura.EstadoDocumento);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-002")]
    public void ConsultarComprobantesCaminoBasicoAplicaFiltrosYEnriqueceConVenta()
    {
        var fechaEmision = new DateTime(2026, 11, 30, 14, 25, 0);
        var comprobante = new ComprobanteTributario
        {
            IdComprobante = 5,
            IdVenta = 410,
            TipoComprobante = "Factura",
            NumeroComprobante = "F001-000045",
            FechaEmision = fechaEmision.Date,
            EstadoDocumento = "Emitido"
        };

        var repositorio = new ComprobanteRepositorioFalso
        {
            Resultados = new[] { comprobante }
        };

        var ventas = new VentasFalsas();
        ventas.Agregar(new VentaDto
        {
            IdVenta = 410,
            FechaHora = new DateTime(2026, 11, 30, 10, 15, 0),
            MontoTotal = 195.00m
        });

        var servicio = CrearServicio(repositorio, ventas);

        var resultado = servicio.Consultar(
            tipoComprobante: "  Factura  ",
            numeroComprobante: "  F001-000045  ",
            fechaEmision: fechaEmision);

        Assert.Equal(1, repositorio.Consultas);
        Assert.NotNull(repositorio.UltimoFiltro);
        Assert.Equal("Factura", repositorio.UltimoFiltro!.TipoComprobante);
        Assert.Equal("F001-000045", repositorio.UltimoFiltro.NumeroComprobante);
        Assert.Equal(new DateTime(2026, 11, 30), repositorio.UltimoFiltro.FechaEmision);

        var item = Assert.Single(resultado);
        Assert.Equal(5, item.IdComprobante);
        Assert.Equal("F001-000045", item.NumeroComprobante);
        Assert.Equal("VEN-2026-410", item.CodigoVenta);
        Assert.Equal(195.00m, item.MontoTotal);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-001")]
    public void ConsultarComprobantesCubreParticionesDeFiltrosYBusquedaSinResultados()
    {
        var repositorio = new ComprobanteRepositorioFalso
        {
            Resultados = Array.Empty<ComprobanteTributario>()
        };
        var ventas = new VentasFalsas();
        var servicio = CrearServicio(repositorio, ventas);

        // 1. Filtro "Todos" se normaliza a null y devuelve vacío cuando no hay coincidencias
        var sinResultados = servicio.Consultar(
            tipoComprobante: "Todos",
            numeroComprobante: "B999-999999",
            fechaEmision: new DateTime(2026, 11, 30));

        Assert.Empty(sinResultados);
        Assert.NotNull(repositorio.UltimoFiltro);
        Assert.Null(repositorio.UltimoFiltro!.TipoComprobante);
        Assert.Equal("B999-999999", repositorio.UltimoFiltro.NumeroComprobante);

        // 2. Tipo inválido lanza ReglaDeNegocioException
        var exTipo = Assert.Throws<ReglaDeNegocioException>(() =>
            servicio.Consultar("Ticket", null, null));
        Assert.Equal(MensajesComprobantes.TipoInvalido, exTipo.Message);

        // 3. Número mayor a 20 caracteres lanza ReglaDeNegocioException
        var numeroLargo = new string('A', 21);
        var exNumero = Assert.Throws<ReglaDeNegocioException>(() =>
            servicio.Consultar("Boleta", numeroLargo, null));
        Assert.Equal(MensajesComprobantes.NumeroDemasiadoLargo, exNumero.Message);

        // 4. Texto de fecha inválido lanza ReglaDeNegocioException
        var exFecha = Assert.Throws<ReglaDeNegocioException>(() =>
            servicio.ConsultarConFechaTexto("Boleta", null, "31/02/2026"));
        Assert.Equal(MensajesComprobantes.FechaInvalida, exFecha.Message);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0011")]
    [Trait("Tecnica", "T-002")]
    public void ActualizarComprobanteCaminoBasicoModificaDatosYConservaFallaDeLecturaPosterior()
    {
        var emitido = Comprobante(
            idComprobante: 10,
            idVenta: 100,
            numero: "B001-000005",
            estado: "Emitido");

        var repositorio = new ComprobanteRepositorioFalso
        {
            Resultados = new[] { emitido }
        };
        var ventas = CrearVentasConUnaVenta(idVenta: 100, monto: 150.00m);
        var servicio = CrearServicio(repositorio, ventas);

        // 1. Camino básico de actualización
        servicio.Actualizar(
            idComprobante: 10,
            tipoComprobante: "Factura",
            numeroComprobante: "F001-000005",
            fechaEmisionTexto: "30/11/2026");

        Assert.Equal(10, repositorio.UltimoIdActualizado);
        var actualizado = repositorio.ObtenerPorId(10);
        Assert.NotNull(actualizado);
        Assert.Equal("Factura", actualizado!.TipoComprobante);
        Assert.Equal("F001-000005", actualizado.NumeroComprobante);
        Assert.Equal(new DateTime(2026, 11, 30), actualizado.FechaEmision);

        // 2. Si la recarga posterior en UI/repositorio falla, la actualización ya fue realizada en el origen
        repositorio.FallarAlConsultar = true;
        var exConsulta = Assert.Throws<InvalidOperationException>(() =>
            servicio.Consultar(tipoComprobante: "Todos", numeroComprobante: null, fechaEmision: null));

        Assert.Equal("Falla simulada del repositorio DOC.", exConsulta.Message);
        Assert.Equal("F001-000005", repositorio.ObtenerPorId(10)!.NumeroComprobante);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0011")]
    [Trait("Tecnica", "T-001")]
    public void ActualizarComprobanteAnuladoLanzaReglaDeNegocioExceptionYNoModifica()
    {
        var anulado = Comprobante(
            idComprobante: 12,
            idVenta: 105,
            numero: "B001-000012",
            estado: "Anulado");

        var repositorio = new ComprobanteRepositorioFalso
        {
            Resultados = new[] { anulado }
        };
        var ventas = CrearVentasConUnaVenta(idVenta: 105, monto: 85.00m);
        var servicio = CrearServicio(repositorio, ventas);

        var ex = Assert.Throws<ReglaDeNegocioException>(() =>
            servicio.Actualizar(
                idComprobante: 12,
                tipoComprobante: "Factura",
                numeroComprobante: "F001-000012",
                fechaEmisionTexto: "30/11/2026"));

        Assert.Equal(MensajesComprobantes.ComprobanteAnuladoNoEditable, ex.Message);
        Assert.Null(repositorio.UltimoIdActualizado);
        Assert.Equal("Anulado", repositorio.ObtenerPorId(12)!.EstadoDocumento);
        Assert.Equal("B001-000012", repositorio.ObtenerPorId(12)!.NumeroComprobante);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0011")]
    [Trait("Tecnica", "T-004")]
    public void ActualizarComprobanteConservaVentaSinAlterarYConUnSoloEmitido()
    {
        var emitido = Comprobante(
            idComprobante: 20,
            idVenta: 500,
            numero: "B001-000020",
            estado: "Emitido");

        var repositorio = new ComprobanteRepositorioFalso
        {
            Resultados = new[] { emitido },
            IdsVentasConComprobanteEmitido = new[] { 500 }
        };

        var ventas = CrearVentasConUnaVenta(idVenta: 500, monto: 240.00m);
        var servicio = CrearServicio(repositorio, ventas);

        servicio.Actualizar(
            idComprobante: 20,
            tipoComprobante: "Factura",
            numeroComprobante: "F001-000020",
            fechaEmisionTexto: "30/11/2026");

        var comprobanteActualizado = Assert.Single(repositorio.Resultados);
        Assert.Equal(500, comprobanteActualizado.IdVenta);
        Assert.Equal("Emitido", comprobanteActualizado.EstadoDocumento);

        var emitidosParaVenta = repositorio.Resultados.Count(
            c => c.IdVenta == 500 && c.EstadoDocumento == "Emitido");
        Assert.Equal(1, emitidosParaVenta);
        Assert.Equal(1, repositorio.IdsVentasConComprobanteEmitido.Count(id => id == 500));

        var venta = ventas.ObtenerVenta(500);
        Assert.NotNull(venta);
        Assert.Equal(240.00m, venta!.MontoTotal);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0011")]
    [Trait("Tecnica", "T-004")]
    public void ActualizarComprobanteMantieneVentaSinCambiosYConUnSoloEmitido()
    {
        var emitido = Comprobante(
            idComprobante: 22,
            idVenta: 510,
            numero: "B001-000022",
            estado: "Emitido");

        var repositorio = new ComprobanteRepositorioFalso
        {
            Resultados = new[] { emitido },
            IdsVentasConComprobanteEmitido = new[] { 510 }
        };

        var ventas = CrearVentasConUnaVenta(idVenta: 510, monto: 310.00m);
        var servicio = CrearServicio(repositorio, ventas);

        servicio.Actualizar(
            idComprobante: 22,
            tipoComprobante: "Factura",
            numeroComprobante: "F001-000022",
            fechaEmisionTexto: "30/11/2026");

        var comprobanteActualizado = Assert.Single(repositorio.Resultados);
        Assert.Equal(510, comprobanteActualizado.IdVenta);
        Assert.Equal("Emitido", comprobanteActualizado.EstadoDocumento);

        var cantidadEmitidos = repositorio.Resultados.Count(
            c => c.IdVenta == 510 && c.EstadoDocumento == "Emitido");
        Assert.Equal(1, cantidadEmitidos);
        Assert.Equal(1, repositorio.IdsVentasConComprobanteEmitido.Count(id => id == 510));

        var venta = ventas.ObtenerVenta(510);
        Assert.NotNull(venta);
        Assert.Equal(310.00m, venta!.MontoTotal);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0012")]
    [Trait("Tecnica", "T-002")]
    public void AnularComprobanteCaminoBasicoCambiaEstadoAAnuladoYConservaCambioAnteFallaDeRecarga()
    {
        var emitido = Comprobante(
            idComprobante: 30,
            idVenta: 600,
            numero: "B001-000030",
            estado: "Emitido");

        var repositorio = new ComprobanteRepositorioFalso
        {
            Resultados = new[] { emitido },
            IdsVentasConComprobanteEmitido = new[] { 600 }
        };

        var ventas = CrearVentasConUnaVenta(idVenta: 600, monto: 175.00m);
        var servicio = CrearServicio(repositorio, ventas);

        // 1. Camino básico de anulación
        servicio.Anular(idComprobante: 30);

        Assert.Equal(30, repositorio.UltimoIdAnulado);
        var anulado = repositorio.ObtenerPorId(30);
        Assert.NotNull(anulado);
        Assert.Equal("Anulado", anulado!.EstadoDocumento);
        Assert.DoesNotContain(600, repositorio.IdsVentasConComprobanteEmitido);

        // 2. Falla la recarga de comprobantes (Consultar): se conserva la anulación
        repositorio.FallarAlConsultar = true;
        var exConsulta = Assert.Throws<InvalidOperationException>(() =>
            servicio.Consultar(tipoComprobante: null, numeroComprobante: null, fechaEmision: null));
        Assert.Equal("Falla simulada del repositorio DOC.", exConsulta.Message);
        Assert.Equal("Anulado", repositorio.ObtenerPorId(30)!.EstadoDocumento);

        // 3. Si ConsultarVentasPendientes se ejecuta con el repositorio operativo, la venta 600 vuelve a estar pendiente
        repositorio.FallarAlConsultar = false;
        var pendientes = servicio.ConsultarVentasPendientes();
        Assert.Contains(pendientes, v => v.IdVenta == 600);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0011")]
    [Trait("Tecnica", "T-007")]
    public void AnularComprobanteHabilitaNuevamenteVentaAsociadaEnPendientes()
    {
        var emitido = Comprobante(
            idComprobante: 40,
            idVenta: 700,
            numero: "B001-000040",
            estado: "Emitido");

        var repositorio = new ComprobanteRepositorioFalso
        {
            Resultados = new[] { emitido },
            IdsVentasConComprobanteEmitido = new[] { 700 }
        };

        var ventas = CrearVentasConUnaVenta(idVenta: 700, monto: 210.00m);
        var servicio = CrearServicio(repositorio, ventas);

        // Antes de anular, la venta 700 ya tiene comprobante Emitido y no figura como pendiente
        Assert.DoesNotContain(servicio.ConsultarVentasPendientes(), v => v.IdVenta == 700);

        // Al anular el comprobante, se libera la venta y vuelve a estar pendiente
        servicio.Anular(idComprobante: 40);

        var comprobante = repositorio.ObtenerPorId(40);
        Assert.NotNull(comprobante);
        Assert.Equal("Anulado", comprobante!.EstadoDocumento);
        Assert.DoesNotContain(700, repositorio.IdsVentasConComprobanteEmitido);

        var pendientes = servicio.ConsultarVentasPendientes();
        Assert.Contains(pendientes, v => v.IdVenta == 700);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0012")]
    [Trait("Tecnica", "T-002")]
    public void AnularComprobanteNoEliminaFisicamenteElRegistroDelRepositorio()
    {
        var emitido = Comprobante(
            idComprobante: 50,
            idVenta: 800,
            numero: "B001-000050",
            estado: "Emitido");

        var repositorio = new ComprobanteRepositorioFalso
        {
            Resultados = new[] { emitido },
            IdsVentasConComprobanteEmitido = new[] { 800 }
        };

        var ventas = CrearVentasConUnaVenta(idVenta: 800, monto: 120.00m);
        var servicio = CrearServicio(repositorio, ventas);

        servicio.Anular(idComprobante: 50);

        var registro = Assert.Single(repositorio.Resultados);
        Assert.Equal(50, registro.IdComprobante);
        Assert.Equal("B001-000050", registro.NumeroComprobante);
        Assert.Equal("Anulado", registro.EstadoDocumento);
        Assert.NotNull(repositorio.ObtenerPorId(50));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0011")]
    [Trait("Tecnica", "T-012")]
    public void SesionTecnicoPermiteEsp0009YEsp0010YRechazaEsp0011YEsp0012()
    {
        var comprobanteEmitido = Comprobante(
            idComprobante: 60,
            idVenta: 900,
            numero: "B001-000060",
            estado: "Emitido");

        var repositorio = new ComprobanteRepositorioFalso
        {
            Resultados = new[] { comprobanteEmitido },
            IdsVentasConComprobanteEmitido = new[] { 900 }
        };

        var ventas = new VentasFalsas();
        ventas.Agregar(new VentaDto { IdVenta = 900, MontoTotal = 140.00m });
        ventas.Agregar(new VentaDto { IdVenta = 901, MontoTotal = 90.00m });

        var sesion = new SesionDeRegistro(Rol.Tecnico);
        var servicio = new ComprobanteServicio(repositorio, ventas, sesion);

        // ESP-0009: Consultar pendientes y registrar comprobante permitido
        var pendientes = servicio.ConsultarVentasPendientes();
        Assert.Contains(pendientes, v => v.IdVenta == 901);

        var exRegistro = Record.Exception(() =>
            servicio.Registrar(
                tipoComprobante: "Boleta",
                numeroComprobante: "B001-000061",
                fechaEmisionTexto: "30/11/2026",
                idVenta: 901));
        Assert.Null(exRegistro);
        Assert.Equal(2, repositorio.Resultados.Count);

        // ESP-0010: Consultar comprobantes permitido
        var exConsulta = Record.Exception(() =>
            servicio.Consultar(tipoComprobante: null, numeroComprobante: null, fechaEmision: null));
        Assert.Null(exConsulta);

        // ESP-0011: Actualizar rechazado con AccesoDenegadoException
        var exActualizar = Assert.Throws<AccesoDenegadoException>(() =>
            servicio.Actualizar(
                idComprobante: 60,
                tipoComprobante: "Factura",
                numeroComprobante: "F001-000060",
                fechaEmisionTexto: "30/11/2026"));
        Assert.False(string.IsNullOrWhiteSpace(exActualizar.Message));
        Assert.Null(repositorio.UltimoIdActualizado);

        // ESP-0012: Anular rechazado con AccesoDenegadoException
        var exAnular = Assert.Throws<AccesoDenegadoException>(() =>
            servicio.Anular(idComprobante: 60));
        Assert.False(string.IsNullOrWhiteSpace(exAnular.Message));
        Assert.Null(repositorio.UltimoIdAnulado);
        Assert.Equal("Emitido", repositorio.ObtenerPorId(60)!.EstadoDocumento);
    }

    // =========================================================
    // MÉTODOS AUXILIARES
    // =========================================================

    private sealed class SesionDeConsulta(
        Rol rol,
        ComprobanteRepositorioFalso repositorio) : ISesion
    {
        public SesionUsuario UsuarioActual { get; } =
            new() { IdUsuario = 1, Rol = rol };

        public Rol? RolExigido { get; private set; }

        public int ConsultasAlExigirRol { get; private set; }

        public bool Denegar { get; init; }

        public void ExigirRol(Rol exigido)
        {
            RolExigido = exigido;
            ConsultasAlExigirRol = repositorio.Consultas;

            if (Denegar || exigido != rol)
            {
                throw new AccesoDenegadoException(
                    "La sesión de prueba deniega el acceso.");
            }
        }
    }

    private sealed class SesionDeRegistro(Rol rol) : ISesion
    {
        public SesionUsuario UsuarioActual { get; } =
            new() { IdUsuario = 1, Rol = rol };

        public Rol? RolExigido { get; private set; }

        public void ExigirRol(Rol exigido)
        {
            RolExigido = exigido;

            if (exigido != rol)
            {
                throw new AccesoDenegadoException(
                    "La sesión de prueba deniega el acceso.");
            }
        }
    }

    private static ComprobanteServicio CrearServicio(
        ComprobanteRepositorioFalso repositorio,
        VentasFalsas ventas)
    {
        return new ComprobanteServicio(
            repositorio,
            ventas,
            new SesionSimulada());
    }

    private static VentasFalsas CrearVentasConUnaVenta(
        int idVenta,
        decimal monto)
    {
        var ventas = new VentasFalsas();

        ventas.Agregar(new VentaDto
        {
            IdVenta = idVenta,
            MontoTotal = monto
        });

        return ventas;
    }

    private static ComprobanteTributario Comprobante(
        int idComprobante,
        int idVenta,
        string numero,
        string estado)
    {
        return new ComprobanteTributario
        {
            IdComprobante = idComprobante,
            IdVenta = idVenta,
            NumeroComprobante = numero,
            TipoComprobante = numero.StartsWith(
                "F",
                StringComparison.Ordinal) ? "Factura" : "Boleta",
            FechaEmision = new DateTime(2026, 11, 17),
            EstadoDocumento = estado
        };
    }
}
