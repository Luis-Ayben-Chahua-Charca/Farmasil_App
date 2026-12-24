using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DOC;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;

namespace FarmasilApp.Pruebas.DOC;

public class ComprobanteServicioPruebas
{
    private static readonly DateOnly Hoy = new(2026, 11, 24);

    // =========================================================
    // PRUEBAS DE CONSULTA - ESP-0010
    // =========================================================

    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-001")]
    public void LosFiltrosVaciosSeConviertenEnNulos()
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var servicio = CrearServicio(repositorio, new VentasFalsas());

        servicio.Consultar("   ", null);

        Assert.NotNull(repositorio.UltimoFiltro);
        Assert.Null(repositorio.UltimoFiltro.NumeroComprobante);
        Assert.Null(repositorio.UltimoFiltro.FechaEmision);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Tecnica", "T-001")]
    public void NumeroMayorAVeinteCaracteresLanzaReglaDeNegocioException()
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var servicio = CrearServicio(repositorio, new VentasFalsas());

        var excepcion = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.Consultar("123456789012345678901", null));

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
                Comprobante(10, 25, "NV-000010", "Anulado"),
                Comprobante(11, 26, "NV-000011", "Emitido")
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
            .Consultar(null, null);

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
                Comprobante(11, 25, "NV-000011", "Emitido"),
                Comprobante(10, 25, "NV-000010", "Anulado")
            }
        };
        var ventas = new VentasFalsas();
        ventas.Agregar(new VentaDto { IdVenta = 25, MontoTotal = 18.50m });

        var resultados = CrearServicio(repositorio, ventas).Consultar(null, null);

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
                Comprobante(1, 999, "NV-000001", "Emitido")
            }
        };

        var resultado = Assert.Single(
            CrearServicio(repositorio, new VentasFalsas())
                .Consultar(null, null));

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
                new SesionSimulada(),
                TimeProvider.System));

        Assert.Throws<ArgumentNullException>(
            () => new ComprobanteServicio(
                new ComprobanteRepositorioFalso(),
                null!,
                new SesionSimulada(),
                TimeProvider.System));

        Assert.Throws<ArgumentNullException>(
            () => new ComprobanteServicio(
                new ComprobanteRepositorioFalso(),
                new VentasFalsas(),
                null!,
                TimeProvider.System));

        Assert.Throws<ArgumentNullException>(
            () => new ComprobanteServicio(
                new ComprobanteRepositorioFalso(),
                new VentasFalsas(),
                new SesionSimulada(),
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
            .Consultar(numero, null);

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
            () => servicio.ConsultarConFechaTexto(null, fecha));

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
            .ConsultarConFechaTexto(null, fecha);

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
            .ConsultarConFechaTexto(null, fecha);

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
            sesion,
            TimeProvider.System);

        servicio.ConsultarConFechaTexto(null, null);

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
            sesion,
            TimeProvider.System);

        Assert.Throws<AccesoDenegadoException>(() =>
        {
            if (fechaTexto)
                servicio.ConsultarConFechaTexto(null, null);
            else
                servicio.Consultar(null, null);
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
            new SesionDeConsulta((Rol)99, repositorio),
            TimeProvider.System);

        Assert.Throws<AccesoDenegadoException>(
            () => servicio.Consultar(null, null));

        Assert.Equal(0, repositorio.Consultas);
    }

    // =========================================================
    // PRUEBAS DE REGISTRO - ESP-0009
    // =========================================================

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Decision", "DEC-139")]
    [Trait("Tecnica", "T-002")]
    public void RegistrarGeneraLaNotaConLaFechaDeHoyYDevuelveSuIdentificador()
    {
        var repositorio = new ComprobanteRepositorioFalso { Resultados = new[] { Comprobante(11, 1, "NV-000011", "Anulado") } };

        var id = CrearServicio(repositorio, CrearVentasConUnaVenta(2, 4.00m)).Registrar(2);

        Assert.Equal(12, id);
        var nota = repositorio.Resultados[1];
        Assert.Equal(
            ("NV-000012", new DateTime(2026, 11, 24), 2, "Emitido"),
            (nota.NumeroComprobante, nota.FechaEmision, nota.IdVenta, nota.EstadoDocumento));
    }

    [Theory]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Decision", "DEC-139")]
    [Trait("Tecnica", "T-012")]
    [InlineData(Rol.Administrador)]
    [InlineData(Rol.Tecnico)]
    public void LosDosRolesObtienenLosDatosDelPdfDeUnaNotaVigente(Rol rol)
    {
        var repositorio = new ComprobanteRepositorioFalso { Resultados = new[] { Comprobante(12, 42, "NV-000012", "Emitido") } };
        var ventas = new VentasFalsas();
        ventas.Agregar(new VentaDto
        {
            IdVenta = 42,
            FechaHora = new DateTime(2026, 11, 16, 10, 30, 0),
            MontoTotal = 24.00m,
            Detalle = new[]
            {
                new DetalleVentaDto
                {
                    NombreProducto = "Paracetamol", NumeroLote = "L-01", Marca = "Marca Andina",
                    Presentacion = Presentacion.Blister, Cantidad = 2, Unidades = 20, PrecioUnitario = 12m,
                }
            }
        });

        var datos = new ComprobanteServicio(repositorio, ventas, new SesionSimulada(rol), new RelojFijo(Hoy)).ObtenerDatosPdf(12);

        Assert.Equal(
            ("NV-000012", new DateTime(2026, 11, 17), "VEN-2026-042", new DateTime(2026, 11, 16, 10, 30, 0), 24.00m),
            (datos.NumeroComprobante, datos.FechaEmision, datos.CodigoVenta, datos.FechaVenta, datos.MontoTotal));
        var linea = Assert.Single(datos.Detalle);
        Assert.Equal(("Paracetamol", "L-01", 2, 12m, 24m),
            (linea.NombreProducto, linea.NumeroLote, linea.Cantidad, linea.PrecioUnitario, linea.Subtotal));
        Assert.Equal(("Marca Andina", Presentacion.Blister, 10), (linea.Marca, linea.Presentacion, linea.UnidadesPorPresentacion));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0010")]
    [Trait("Decision", "DEC-139")]
    [Trait("Tecnica", "T-001")]
    public void UnaNotaAnuladaOInexistenteNoTieneDatosParaElPdf()
    {
        var repositorio = new ComprobanteRepositorioFalso { Resultados = new[] { Comprobante(12, 2, "NV-000012", "Anulado") } };
        var servicio = CrearServicio(repositorio, CrearVentasConUnaVenta(2, 4.00m));

        Assert.Equal(
            MensajesComprobantes.AnuladaNoSeDescarga,
            Assert.Throws<ReglaDeNegocioException>(() => servicio.ObtenerDatosPdf(12)).Message);
        Assert.Equal(
            MensajesComprobantes.ComprobanteNoEncontrado,
            Assert.Throws<ReglaDeNegocioException>(() => servicio.ObtenerDatosPdf(99)).Message);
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
            () => servicio.Registrar(2));

        Assert.Equal(MensajesComprobantes.VentaYaEmitida, error.Message);
        Assert.Null(repositorio.UltimaVentaRegistrada);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0009")]
    [Trait("Tecnica", "T-002")]
    public void RegistrarConVentaInexistenteLanzaReglaDeNegocioException()
    {
        var repositorio = new ComprobanteRepositorioFalso();
        var servicio = CrearServicio(repositorio, new VentasFalsas());

        var error = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.Registrar(999));

        Assert.Equal(MensajesComprobantes.VentaNoEncontrada, error.Message);
        Assert.Null(repositorio.UltimaVentaRegistrada);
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

        var servicio = new ComprobanteServicio(repositorio, ventas, sesion, new RelojFijo(Hoy));

        Assert.Contains(servicio.ConsultarVentasPendientes(), v => v.IdVenta == 2);

        servicio.Registrar(2);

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

        var servicio = new ComprobanteServicio(repositorio, ventas, sesion, new RelojFijo(Hoy));

        Assert.Throws<AccesoDenegadoException>(
            () => servicio.Registrar(2));

        Assert.Null(repositorio.UltimaVentaRegistrada);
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
            NumeroComprobante = "NV-000045",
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
            numeroComprobante: "  NV-000045  ",
            fechaEmision: fechaEmision);

        Assert.Equal(1, repositorio.Consultas);
        Assert.NotNull(repositorio.UltimoFiltro);
        Assert.Equal("NV-000045", repositorio.UltimoFiltro!.NumeroComprobante);
        Assert.Equal(new DateTime(2026, 11, 30), repositorio.UltimoFiltro.FechaEmision);

        var item = Assert.Single(resultado);
        Assert.Equal(5, item.IdComprobante);
        Assert.Equal("NV-000045", item.NumeroComprobante);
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
            new SesionSimulada(),
            new RelojFijo(Hoy));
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
            FechaEmision = new DateTime(2026, 11, 17),
            EstadoDocumento = estado
        };
    }
}
