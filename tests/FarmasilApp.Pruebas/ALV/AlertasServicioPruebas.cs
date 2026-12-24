using FarmasilApp.Modelo.ALV;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DEV;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.Seguridad;

namespace FarmasilApp.Pruebas.ALV;

public sealed class AlertasServicioPruebas
{
    private static readonly DateOnly Hoy = new(2026, 11, 16);

    [Fact]
    [Trait("Especificacion", "ESP-0013")]
    [Trait("Tecnica", "T-002")]
    public void LaConsultaConsolidaRemesasPorVencerYRetirosRegistrados()
    {
        var lotes = new LotesFalsos();
        lotes.Items.Add(Remesa(1, "AMO-PROX", Hoy.AddMonths(1)));
        var repositorio = new AlertasRepositorioFalso();
        repositorio.Retiros.Add(new AlertaConsulta
        {
            IdLote = 2,
            Medicamento = "Paracetamol",
            NumeroLote = "PAR-002",
            FechaVencimiento = Hoy.AddMonths(5),
            EsLoteDefectuoso = true,
            Origen = "Retirado"
        });
        var resultado = Servicio(repositorio, lotes).Consultar();
        Assert.Equal(2, resultado.Alertas.Count);
        Assert.Equal(1, resultado.TotalProximasAVencer);
        Assert.Contains(resultado.Alertas, a => a.Origen == "Por vencer" && a.NumeroLote == "AMO-PROX");
        Assert.Contains(resultado.Alertas, a => a.Origen == "Retirado" && a.EsLoteDefectuoso == true);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0013")]
    [Trait("Tecnica", "T-001")]
    public void ElLimiteIncluyeElDiaExactoYExcluyeElDiaSiguiente()
    {
        var lotes = new LotesFalsos();
        lotes.Items.Add(Remesa(1, "ANTES", Hoy.AddMonths(2).AddDays(-1)));
        lotes.Items.Add(Remesa(2, "JUSTO", Hoy.AddMonths(2)));
        lotes.Items.Add(Remesa(3, "DESPUES", Hoy.AddMonths(2).AddDays(1)));
        var resultado = Servicio(new AlertasRepositorioFalso(), lotes).Consultar();
        Assert.Equal(2, resultado.TotalProximasAVencer);
        Assert.DoesNotContain(resultado.Alertas, a => a.NumeroLote == "DESPUES");
        Assert.Contains(resultado.Alertas, a => a.NumeroLote == "JUSTO");
    }

    [Fact]
    [Trait("Especificacion", "ESP-0013")]
    [Trait("Tecnica", "T-006")]
    public void NoCuentaLotesBloqueadosNiAgotados()
    {
        var lotes = new LotesFalsos();
        lotes.Items.Add(Remesa(1, "DISPONIBLE", Hoy.AddDays(20)));
        lotes.Items.Add(Remesa(2, "BLOQUEADO", Hoy.AddDays(20), EstadoLote.BloqueadoPorDevolucion));
        lotes.Items.Add(Remesa(3, "AGOTADO", Hoy.AddDays(20), EstadoLote.Agotado, 0));
        var resultado = Servicio(new AlertasRepositorioFalso(), lotes).Consultar();
        Assert.Equal(1, resultado.TotalProximasAVencer);
        Assert.Single(resultado.Alertas);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0013")]
    [Trait("Tecnica", "T-018")]
    public void UnCambioDelUmbralSeReflejaEnLaConsultaSinModificarCodigo()
    {
        var lotes = new LotesFalsos();
        lotes.Items.Add(Remesa(1, "UNO", Hoy.AddMonths(1)));
        lotes.Items.Add(Remesa(2, "TRES", Hoy.AddMonths(3)));
        var repositorio = new AlertasRepositorioFalso { Umbral = 2 };
        var servicio = Servicio(repositorio, lotes);
        Assert.Single(servicio.Consultar().Alertas);
        repositorio.Umbral = 3;
        Assert.Equal(2, servicio.Consultar().Alertas.Count);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0013")]
    [Trait("Tecnica", "T-006")]
    public void CadaResultadoConservaElNombreYElNumeroDeRemesa()
    {
        var lotes = new LotesFalsos();
        lotes.Items.Add(Remesa(17, "LOTE-17", Hoy.AddMonths(1)));
        var fila = Assert.Single(Servicio(new AlertasRepositorioFalso(), lotes).Consultar().Alertas);
        Assert.Equal("Amoxicilina 500 mg", fila.Medicamento);
        Assert.Equal("LOTE-17", fila.NumeroLote);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0013")]
    [Trait("Tecnica", "T-002")]
    public void LosFiltrosDeLaTarea86SeAplicanSoloALaVista()
    {
        var lotes = new LotesFalsos();
        lotes.Items.Add(Remesa(1, "UNO", Hoy.AddMonths(1)));
        lotes.Items.Add(Remesa(2, "DOS", Hoy.AddMonths(1)));
        var resultado = Servicio(new AlertasRepositorioFalso(), lotes).Consultar(new FiltroLoteAlerta("UNO", null, "Amoxicilina 500 mg"), "Por vencer");
        Assert.Single(resultado.Alertas);
        Assert.Equal(1, resultado.Alertas[0].IdLote);
        Assert.Equal(2, resultado.TotalProximasAVencer);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0013")]
    [Trait("Tecnica", "T-012")]
    public void ElTecnicoPuedeConsultarAlertas()
    {
        var servicio = Servicio(new AlertasRepositorioFalso(), new LotesFalsos(), Rol.Tecnico);
        Assert.Empty(servicio.Consultar().Alertas);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0013")]
    [Trait("Tecnica", "T-001")]
    public void ElFiltroDeEstadoAceptaLosValoresDelComboYRechazaLosDemas()
    {
        var repositorio = new AlertasRepositorioFalso();
        var lotes = new LotesFalsos();
        var servicio = Servicio(repositorio, lotes, Rol.Administrador);

        // Valores del combo de estado: se aceptan.
        Assert.Equal(["Vigentes", "Por vencer", "Retirados", "Cerrados"], EstadosAlerta.Todos);
        Assert.All(EstadosAlerta.Todos, estado => Assert.Null(Record.Exception(() => servicio.Consultar(filtroEstado: estado))));

        // Un estado fuera del combo cerrado es un error de programación (DEC-107, OBS-012).
        Assert.Throws<ArgumentException>(() => servicio.Consultar(filtroEstado: "Invalido"));
        Assert.Throws<ArgumentException>(() => servicio.Consultar(filtroEstado: "Desconocido"));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0013")]
    [Trait("Tecnica", "T-001")]
    public void SinRemesasPorVencerNiRetirosLaConsultaDevuelveListaVacia()
    {
        var repositorio = new AlertasRepositorioFalso { Umbral = 2 };
        var lotes = new LotesFalsos(); // Sin remesas registradas en Items

        var servicio = Servicio(repositorio, lotes, Rol.Administrador);

        // Act: consulta de una remesa sin alertas ni retiros
        var resultado = servicio.Consultar(filtroLote: new FiltroLoteAlerta("SIN-ALERTAS", null, "Ninguno"), filtroEstado: "Vigentes");

        // Assert: Valida que el resultado maneje la ausencia de alertas de forma segura
        Assert.Equal(2, resultado.UmbralMeses);
        Assert.Equal(new DateOnly(2027, 1, 16), resultado.FechaLimite);
        Assert.Equal(0, resultado.TotalProximasAVencer);
        Assert.Empty(resultado.Alertas);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0013")]
    [Trait("Tecnica", "T-002")]
    public void UnRetiroSeMuestraConSuCodigoDigemidYSiLaRemesaEsDefectuosa()
    {
        var repositorio = new AlertasRepositorioFalso { Umbral = 2 };
        repositorio.Retiros.Add(new AlertaConsulta
        {
            IdRetiro = 5,
            IdLote = 10,
            Medicamento = "Amoxicilina 500 mg",
            NumeroLote = "L-2026-01",
            FechaVencimiento = new DateOnly(2027, 1, 10),
            EsLoteDefectuoso = false,
            AlertaDigemid = "DIG-001",
            Origen = "Retirados"
        });

        var lotes = new LotesFalsos();
        var servicio = Servicio(repositorio, lotes, Rol.Administrador);

        var resultado = servicio.Consultar(
            filtroLote: new FiltroLoteAlerta("L-2026-01", null, "Amoxicilina 500 mg"), filtroEstado: "Retirados");

        var registro = Assert.Single(resultado.Alertas);
        Assert.Equal(5, registro.IdRetiro);
        Assert.Equal(10, registro.IdLote);
        Assert.Equal("Amoxicilina 500 mg", registro.Medicamento);
        Assert.Equal("L-2026-01", registro.NumeroLote);
        Assert.False(registro.EsLoteDefectuoso);
        Assert.Equal("DIG-001", registro.AlertaDigemid);
        Assert.Equal("Retirados", registro.Origen);
    }

    /// <summary>
    /// DEC-106 y DEC-138: el filtro de lote compara el número de lote, la marca y el medicamento que se muestran. No mezcla
    /// dos lotes que difieren solo en uno de ellos y, nulo, no filtra.
    /// </summary>
    [Fact]
    [Trait("Especificacion", "ESP-0013")]
    [Trait("Tecnica", "T-001")]
    public void ElFiltroDeLoteUsaElNumeroLaMarcaYElMedicamentoQueSeMuestran()
    {
        var repositorio = new AlertasRepositorioFalso();
        repositorio.Retiros.Add(Retiro(1, "Ibuprofeno 400 mg", "Marca Sur"));
        repositorio.Retiros.Add(Retiro(2, "Ibuprofeno 400 mg", null));
        repositorio.Retiros.Add(Retiro(3, "Paracetamol 500 mg", null));
        var servicio = Servicio(repositorio, new LotesFalsos());

        Assert.Equal(1, Assert.Single(servicio.Consultar(new("L-01", "Marca Sur", "Ibuprofeno 400 mg")).Alertas).IdRetiro);
        Assert.Equal(2, Assert.Single(servicio.Consultar(new("L-01", null, "Ibuprofeno 400 mg")).Alertas).IdRetiro);
        Assert.Empty(servicio.Consultar(new("L-0", null, "Ibuprofeno 400 mg")).Alertas);
        Assert.Equal(3, servicio.Consultar().Alertas.Count);
    }

    /// <summary>
    /// DEC-138: las cerradas solo se ven con su filtro, con quien las cerró; las vigentes son las remesas por vencer y los
    /// retiros abiertos. El combo de lotes ofrece siempre todos (HAL-043).
    /// </summary>
    [Theory]
    [InlineData(null, new[] { "Por vencer", "Retirado" })]
    [InlineData("Vigentes", new[] { "Por vencer", "Retirado" })]
    [InlineData("Por vencer", new[] { "Por vencer" })]
    [InlineData("Retirados", new[] { "Retirado" })]
    [InlineData("Cerrados", new[] { "Cerrado" })]
    [Trait("Especificacion", "ESP-0013")]
    [Trait("Tecnica", "T-001")]
    public void CadaEstadoMuestraSusAlertasYTodosLosLotes(string? estado, string[] origenes)
    {
        var lotes = new LotesFalsos();
        lotes.Items.Add(Remesa(9, "PROXIMA", Hoy.AddMonths(1)));
        var repositorio = new AlertasRepositorioFalso();
        repositorio.Retiros.Add(Retiro(1, "Ibuprofeno 400 mg", "Marca Sur"));
        repositorio.Retiros.Add(Retiro(2, "Paracetamol 500 mg", null) with
        {
            Origen = "Cerrado", FechaCierre = Hoy, IdUsuarioCierre = 1,
        });

        var resultado = Servicio(repositorio, lotes).Consultar(filtroEstado: estado);

        Assert.Equal(origenes, resultado.Alertas.Select(a => a.Origen).Order());
        Assert.All(resultado.Alertas, a => Assert.Equal(a.FechaCierre is null ? "" : "admin_prueba", a.CerradaPor));
        Assert.Equal(3, resultado.Lotes.Count);
    }

    private static AlertaConsulta Retiro(int id, string medicamento, string? marca) => new()
    {
        IdRetiro = id, IdLote = id, Medicamento = medicamento, NumeroLote = "L-01", Marca = marca,
        FechaVencimiento = new DateOnly(2027, 1, id), EsLoteDefectuoso = false, Origen = "Retirado",
    };

    [Fact]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Tecnica", "T-001")]
    public void ElServicioTieneUnSoloConstructorPublicoQueExigeDevoluciones()
    {
        var constructores = typeof(AlertasServicio).GetConstructors();

        var unico = Assert.Single(constructores);
        Assert.Contains(unico.GetParameters(), p => p.ParameterType == typeof(IDevoluciones));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Tecnica", "T-001")]
    public void SinDevolucionesElErrorSaleAlConstruirElServicio()
    {
        var error = Assert.Throws<ArgumentNullException>(() => new AlertasServicio(
            new AlertasRepositorioFalso(), new LotesFalsos(), new SesionSimulada(Rol.Administrador),
            new RelojFijo(), null!, new UsuariosSimulado()));

        Assert.Equal("devoluciones", error.ParamName);
    }

    private static AlertasServicio Servicio(AlertasRepositorioFalso repositorio, LotesFalsos lotes,
        Rol rol = Rol.Administrador)
    {
        var reloj = new RelojFijo();
        return new(repositorio, lotes, new SesionSimulada(rol), reloj, new DevolucionesSimulado(reloj), new UsuariosSimulado());
    }

    private static DatosRemesaDto Remesa(int id, string numero, DateOnly vencimiento,
        EstadoLote estado = EstadoLote.Disponible, int stock = 10) => new()
        {
            IdLote = id,
            NumeroLote = numero,
            FechaVencimiento = vencimiento,
            EstadoLote = estado,
            StockActual = stock,
            NombreMedicamento = "Amoxicilina 500 mg"
        };

    private sealed class RelojFijo : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 11, 16, 12, 0, 0, TimeSpan.Zero);
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }

    private sealed class LotesFalsos : ILotes
    {
        public List<DatosRemesaDto> Items { get; } = new();
        public IReadOnlyList<DatosRemesaDto> RemesasPorVencer(DateOnly fechaLimite) =>
            Items.Where(r => r.EstadoLote == EstadoLote.Disponible && r.StockActual > 0
                && r.FechaVencimiento <= fechaLimite).ToArray();
        public IReadOnlyList<MedicamentoVendibleDto> MedicamentosVendibles() => throw new NotSupportedException();
        public IReadOnlyList<RemesaVendibleDto> SugerirFefo(int idProducto) => throw new NotSupportedException();
        public IReadOnlyList<DatosRemesaDto> DatosRemesas(IReadOnlyCollection<int> idsLote) => throw new NotSupportedException();
        public IReadOnlyList<DatosRemesaDto> RemesasDevolvibles(int idProveedor) => throw new NotSupportedException();
        public IReadOnlyList<DatosRemesaDto> RemesasDisponibles() => throw new NotSupportedException();
        public decimal? Descontar(int idLote, int cantidad, TipoMovimientoLote tipo, int idUsuario) => throw new NotSupportedException();
        public void Restituir(int idLote, int cantidad, TipoMovimientoLote tipo, int idUsuario) => throw new NotSupportedException();
        public void Bloquear(int idLote) => throw new NotSupportedException();
        public RemesaReservadaDto? Reservar(int idLote) => throw new NotSupportedException();
        public void Liberar(int idLote) => throw new NotSupportedException();
    }
}
