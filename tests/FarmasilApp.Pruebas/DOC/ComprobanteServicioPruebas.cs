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

        Assert.Equal(
            new DateTime(2026, 11, 24),
            servicio.ValidarDatosParaPrevisualizacion("Boleta", "B001-000002", "24/11/2026"));
        Assert.Null(repositorio.UltimoNumeroComprobanteRegistrado);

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
        Assert.Equal("Emitido", Assert.Single(repositorio.Resultados).EstadoDocumento);
        Assert.Contains(2, repositorio.IdsVentasConComprobanteEmitido);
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
                "  b001-000002  ",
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

        Assert.Contains(servicio.ConsultarVentasPendientes(), v => v.IdVenta == 2);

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
