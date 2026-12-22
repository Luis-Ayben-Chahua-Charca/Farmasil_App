using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.PAG;
using FarmasilApp.Modelo.RES;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;

namespace FarmasilApp.Pruebas.VEN;

/// <summary>
/// ESP-0002 y el contrato real <see cref="IVentas"/> (DEC-110) sobre el doble del repositorio de VEN y los lotes de
/// database/002_datos_prueba.sql: remesa 1 PAR-001 (Paracetamol, id 1), remesa 3 IBU-VENC-001 (Ibuprofeno, id 2) y
/// remesa 4 AMO-PROX-001 (Amoxicilina, id 3).
/// </summary>
[Trait("Especificacion", "ESP-0002")]
[Trait("Tecnica", "T-002")]
public class ConsultaVentasPruebas
{
    private static readonly DateOnly Hoy = new(2026, 11, 14);
    private static readonly DateTime Medianoche = Hoy.ToDateTime(TimeOnly.MinValue);

    private static VentaServicio CrearServicio(RepositorioVentasFalso repositorio, LotesVentaFalso lotes, ISesion? sesion = null)
    {
        return new VentaServicio(
            repositorio, lotes, new RestriccionesSimulado(), new PagosSimulado(), new UsuariosSimulado(), sesion ?? new SesionSimulada(), new RelojFijo(Hoy));
    }

    /// <summary>Ventas del día anterior, del día (a la medianoche y un segundo antes de terminar) y del día siguiente.</summary>
    private static RepositorioVentasFalso RepositorioConVentas()
    {
        var repositorio = new RepositorioVentasFalso();
        repositorio.Guardar(1, Medianoche.AddSeconds(-1), (1, 2, 2.50m));
        repositorio.Guardar(2, Medianoche, (1, 1, 2.50m), (4, 2, 6.50m));
        repositorio.Guardar(3, Medianoche.AddDays(1).AddSeconds(-1), (3, 1, 4.00m));
        repositorio.Guardar(4, Medianoche.AddDays(1), (4, 1, 6.50m));
        return repositorio;
    }

    [Fact]
    public void ElFiltroPorDiaEsUnIntervaloSemiabierto()
    {
        var repositorio = RepositorioConVentas();

        var ventas = CrearServicio(repositorio, new LotesVentaFalso(new RelojFijo(Hoy))).ConsultarVentas(Hoy, null);

        // DEC-037: desde las 00:00 del día, hasta antes de las 00:00 del siguiente.
        Assert.Equal(new[] { 2, 3 }, ventas.Select(v => v.IdVenta));
        var (desde, hasta) = Assert.Single(repositorio.Consultas);
        Assert.Equal(Medianoche, desde);
        Assert.Equal(Medianoche.AddDays(1), hasta);
    }

    [Fact]
    public void ElDetalleTraeElMedicamentoYElLoteDeLotesConUnaSolaLlamada()
    {
        var lotes = new LotesVentaFalso(new RelojFijo(Hoy));

        var venta = CrearServicio(RepositorioConVentas(), lotes).ConsultarVentas(Hoy, null).First();

        Assert.Equal(2, venta.IdVenta);
        Assert.Equal(15.50m, venta.MontoTotal);
        Assert.Collection(
            venta.Detalle,
            linea =>
            {
                Assert.Equal(("Paracetamol 500 mg", "PAR-001", 1, 2.50m), (linea.NombreProducto, linea.NumeroLote, linea.Cantidad, linea.PrecioUnitario));
            },
            linea =>
            {
                Assert.Equal(("Amoxicilina 500 mg", "AMO-PROX-001", 2, 6.50m), (linea.NombreProducto, linea.NumeroLote, linea.Cantidad, linea.PrecioUnitario));
            });
        Assert.Equal(new[] { 1, 4, 3 }, Assert.Single(lotes.ConsultasDatosRemesas));
    }

    [Fact]
    public void ConMedicamentoSoloQuedanLasVentasConUnaLineaDeEseMedicamento()
    {
        var lotes = new LotesVentaFalso(new RelojFijo(Hoy));

        var ventas = CrearServicio(RepositorioConVentas(), lotes).ConsultarVentas(Hoy, 3);

        // La venta 2 tiene Amoxicilina (remesa 4); la 3 solo Ibuprofeno. La venta conserva todas sus líneas.
        var venta = Assert.Single(ventas);
        Assert.Equal(2, venta.IdVenta);
        Assert.Equal(2, venta.Detalle.Count);
        Assert.Single(lotes.ConsultasDatosRemesas);
    }

    [Fact]
    public void UnDiaSinVentasDevuelveUnaListaVaciaSinConsultarALotes()
    {
        var lotes = new LotesVentaFalso(new RelojFijo(Hoy));

        var ventas = CrearServicio(RepositorioConVentas(), lotes).ConsultarVentas(Hoy.AddDays(-5), null);

        Assert.Empty(ventas);
        Assert.Empty(lotes.ConsultasDatosRemesas);
    }

    [Fact]
    public void SinFechaSeRechazaSinConsultar()
    {
        var repositorio = RepositorioConVentas();

        var error = Assert.Throws<ReglaDeNegocioException>(
            () => CrearServicio(repositorio, new LotesVentaFalso(new RelojFijo(Hoy))).ConsultarVentas(null, 1));

        Assert.Equal(MensajesVentas.SinFechaConsulta, error.Message);
        Assert.Empty(repositorio.Consultas);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void UnMedicamentoQueNoEsPositivoEsUnErrorDeProgramacion(int idProducto)
    {
        // DEC-107: el combo solo ofrece «Todos» (sin filtro) y medicamentos con ventas.
        Assert.Throws<ArgumentOutOfRangeException>(
            () => CrearServicio(RepositorioConVentas(), new LotesVentaFalso(new RelojFijo(Hoy))).ConsultarVentas(Hoy, idProducto));
    }

    [Fact]
    public void UnaRemesaVendidaSinDatosEnLotesEsUnErrorTecnico()
    {
        var lotes = new LotesVentaFalso(new RelojFijo(Hoy));
        lotes.SinDatos.Add(4);

        Assert.Throws<InvalidOperationException>(() => CrearServicio(RepositorioConVentas(), lotes).ConsultarVentas(Hoy, null));
    }

    [Fact]
    public void LosMedicamentosDelFiltroSonLosQueTienenVentasPorNombre()
    {
        var lotes = new LotesVentaFalso(new RelojFijo(Hoy));

        var medicamentos = CrearServicio(RepositorioConVentas(), lotes).MedicamentosConVentas();

        Assert.Equal(
            new[] { new MedicamentoConVentasDto(3, "Amoxicilina 500 mg"), new MedicamentoConVentasDto(2, "Ibuprofeno 400 mg"), new MedicamentoConVentasDto(1, "Paracetamol 500 mg") },
            medicamentos);
        Assert.Equal(new[] { 1, 3, 4 }, Assert.Single(lotes.ConsultasDatosRemesas));
    }

    [Fact]
    public void SinVentasNoHayMedicamentosEnElFiltroNiSeConsultaALotes()
    {
        var lotes = new LotesVentaFalso(new RelojFijo(Hoy));

        Assert.Empty(CrearServicio(new RepositorioVentasFalso(), lotes).MedicamentosConVentas());
        Assert.Empty(lotes.ConsultasDatosRemesas);
    }

    [Fact]
    [Trait("Tecnica", "T-012")]
    public void LaTecnicaConsultaLasVentas()
    {
        var servicio = CrearServicio(RepositorioConVentas(), new LotesVentaFalso(new RelojFijo(Hoy)), new SesionSimulada(Rol.Tecnico));

        Assert.Equal(2, servicio.ConsultarVentas(Hoy, null).Count);
        Assert.Equal(3, servicio.MedicamentosConVentas().Count);
    }

    [Fact]
    [Trait("Especificacion", "RNF-0006")]
    public void SinSesionNoSeConsulta()
    {
        var repositorio = RepositorioConVentas();
        var servicio = CrearServicio(repositorio, new LotesVentaFalso(new RelojFijo(Hoy)), new SinSesionFalsa());

        Assert.Throws<AccesoDenegadoException>(() => servicio.ConsultarVentas(Hoy, null));
        Assert.Throws<AccesoDenegadoException>(() => servicio.MedicamentosConVentas());
        Assert.Empty(repositorio.Consultas);
    }

    [Fact]
    public void UnaVentaRegistradaApareceEnLaConsultaDelDia()
    {
        var repositorio = new RepositorioVentasFalso();
        var reloj = new RelojFijo(Hoy);
        var lotes = new LotesVentaFalso(reloj);
        var servicio = CrearServicio(repositorio, lotes);
        var carrito = new CarritoVenta();
        servicio.AgregarLinea(carrito, servicio.RemesasSugeridas(1)[0], 3);

        var idVenta = servicio.RegistrarVenta(carrito, servicio.MetodosPagoActivos()[0]);

        var venta = Assert.Single(servicio.ConsultarVentas(Hoy, 1));
        Assert.Equal(idVenta, venta.IdVenta);
        Assert.Equal(7.50m, venta.MontoTotal);
        Assert.Equal("PAR-001", Assert.Single(venta.Detalle).NumeroLote);
    }

    /// <summary>Reportes filtra y agrupa por medicamento con el contrato, sin usar Inventario (DEC-124).</summary>
    [Fact]
    public void ElContratoDaElMedicamentoDeCadaLineaYLosQueTienenVentas()
    {
        var contrato = new VentasContrato(RepositorioConVentas(), new LotesVentaFalso(new RelojFijo(Hoy)));

        Assert.Equal(1, Assert.Single(contrato.ObtenerVenta(1)!.Detalle).IdProducto);
        Assert.Equal(new[] { 3, 2, 1 }, contrato.MedicamentosConVentas().Select(medicamento => medicamento.IdProducto));
    }

    [Fact]
    public void ElContratoFiltraPorIntervaloDeDiasYMedicamento()
    {
        var contrato = new VentasContrato(RepositorioConVentas(), new LotesVentaFalso(new RelojFijo(Hoy)));

        Assert.Equal(new[] { 1, 2, 3, 4 }, contrato.ConsultarVentas(new FiltroVentas()).Select(v => v.IdVenta));
        Assert.Equal(
            new[] { 1, 2, 3, 4 },
            contrato.ConsultarVentas(new FiltroVentas { Desde = Hoy.AddDays(-1), Hasta = Hoy.AddDays(1) }).Select(v => v.IdVenta));
        Assert.Equal(new[] { 2, 4 }, contrato.ConsultarVentas(new FiltroVentas { Desde = Hoy, IdProducto = 3 }).Select(v => v.IdVenta));
        Assert.Equal(new[] { 1 }, contrato.ConsultarVentas(new FiltroVentas { Hasta = Hoy.AddDays(-1), IdProducto = 1 }).Select(v => v.IdVenta));
    }

    /// <summary>DEC-116.</summary>
    [Fact]
    public void ElContratoFiltraPorIdsYLosCombinaConLosDemasCriterios()
    {
        var contrato = new VentasContrato(RepositorioConVentas(), new LotesVentaFalso(new RelojFijo(Hoy)));

        Assert.Equal(new[] { 1, 3 }, Ids(contrato, new FiltroVentas { Ids = new[] { 3, 1, 1, 99 } }));
        Assert.Equal(new[] { 1, 4 }, Ids(contrato, new FiltroVentas { IdsExcluidos = new[] { 2, 3, 99 } }));
        Assert.Equal(new[] { 1 }, Ids(contrato, new FiltroVentas { Ids = new[] { 1, 2 }, IdsExcluidos = new[] { 2 } }));
        Assert.Equal(new[] { 2 }, Ids(contrato, new FiltroVentas { Ids = new[] { 1, 2 }, Desde = Hoy, IdProducto = 3 }));
    }

    /// <summary>DEC-116.</summary>
    [Fact]
    public void UnaListaVaciaDeIdsNoDevuelveVentasNiConsultaYUnaDeExcluidosNoFiltra()
    {
        var repositorio = RepositorioConVentas();
        var contrato = new VentasContrato(repositorio, new LotesVentaFalso(new RelojFijo(Hoy)));

        Assert.Empty(contrato.ConsultarVentas(new FiltroVentas { Ids = Array.Empty<int>() }));
        Assert.Empty(repositorio.Consultas);
        Assert.Equal(new[] { 1, 2, 3, 4 }, Ids(contrato, new FiltroVentas { IdsExcluidos = Array.Empty<int>() }));
    }

    private static IEnumerable<int> Ids(IVentas contrato, FiltroVentas filtro) =>
        contrato.ConsultarVentas(filtro).Select(v => v.IdVenta);

    [Fact]
    public void ElContratoObtieneUnaVentaConSuDetalleONulo()
    {
        var contrato = new VentasContrato(RepositorioConVentas(), new LotesVentaFalso(new RelojFijo(Hoy)));

        var venta = contrato.ObtenerVenta(3);

        Assert.NotNull(venta);
        Assert.Equal("IBU-VENC-001", Assert.Single(venta.Detalle).NumeroLote);
        Assert.Null(contrato.ObtenerVenta(99));
    }

    [Fact]
    public void ElContratoRechazaArgumentosInvalidos()
    {
        var contrato = new VentasContrato(RepositorioConVentas(), new LotesVentaFalso(new RelojFijo(Hoy)));

        Assert.Throws<ArgumentNullException>(() => contrato.ConsultarVentas(null!));
        Assert.Throws<ArgumentException>(() => contrato.ConsultarVentas(new FiltroVentas { Desde = Hoy, Hasta = Hoy.AddDays(-1) }));
        Assert.Throws<ArgumentOutOfRangeException>(() => contrato.ConsultarVentas(new FiltroVentas { IdProducto = 0 }));
        Assert.Throws<ArgumentOutOfRangeException>(() => contrato.ConsultarVentas(new FiltroVentas { Ids = new[] { 1, 0 } }));
        Assert.Throws<ArgumentOutOfRangeException>(() => contrato.ConsultarVentas(new FiltroVentas { IdsExcluidos = new[] { -1 } }));
        Assert.Throws<ArgumentOutOfRangeException>(() => contrato.ObtenerVenta(0));
    }

    [Fact]
    public void ElContratoRechazaDependenciasNulas()
    {
        var lotes = new LotesVentaFalso(new RelojFijo(Hoy));

        Assert.Throws<ArgumentNullException>(() => new VentasContrato(null!, lotes));
        Assert.Throws<ArgumentNullException>(() => new VentasContrato(new RepositorioVentasFalso(), null!));
    }

    /// <summary>Sesión sin usuario: <see cref="ISesion.UsuarioActual"/> lanza, como la sesión real antes de iniciar sesión.</summary>
    private sealed class SinSesionFalsa : ISesion
    {
        public SesionUsuario UsuarioActual => throw new AccesoDenegadoException(MensajesSesion.SinSesion);

        public void ExigirRol(Rol rol) => throw new AccesoDenegadoException(MensajesSesion.SinSesion);
    }
}
