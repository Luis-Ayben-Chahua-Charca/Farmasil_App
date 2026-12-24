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
        var resultado = Servicio(new AlertasRepositorioFalso(), lotes).Consultar(new FiltroLoteAlerta("UNO", "Amoxicilina 500 mg"), "Por vencer");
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
        var resultadoPorVencer = Record.Exception(() => servicio.Consultar(filtroEstado: "Por vencer"));
        Assert.Null(resultadoPorVencer);

        var resultadoRetirados = Record.Exception(() => servicio.Consultar(filtroEstado: "Retirados"));
        Assert.Null(resultadoRetirados);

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
        var resultado = servicio.Consultar(filtroLote: new FiltroLoteAlerta("SIN-ALERTAS", "Ninguno"), filtroEstado: "Todos");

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
            filtroLote: new FiltroLoteAlerta("L-2026-01", "Amoxicilina 500 mg"), filtroEstado: "Retirados");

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
    /// DEC-106: el filtro de lote compara el número de lote y el medicamento que se muestran. Encuentra un retiro sin
    /// remesa (id_lote nulo), no mezcla dos lotes con el mismo número de distinto medicamento y, nulo, no filtra.
    /// </summary>
    [Fact]
    [Trait("Especificacion", "ESP-0013")]
    [Trait("Tecnica", "T-001")]
    public void ElFiltroDeLoteUsaElNumeroYElMedicamentoQueSeMuestran()
    {
        var repositorio = new AlertasRepositorioFalso { Umbral = 2 };
        repositorio.Retiros.Add(new AlertaConsulta
        {
            IdRetiro = 1, IdLote = null, Medicamento = "Medicamento historico retirado", NumeroLote = "HIST-001",
            FechaVencimiento = new DateOnly(2026, 8, 16), EsLoteDefectuoso = true, Origen = "Retirado"
        });
        repositorio.Retiros.Add(new AlertaConsulta
        {
            IdRetiro = 2, IdLote = 20, Medicamento = "Ibuprofeno 400 mg", NumeroLote = "L-01",
            FechaVencimiento = new DateOnly(2027, 1, 1), EsLoteDefectuoso = false, Origen = "Retirado"
        });
        repositorio.Retiros.Add(new AlertaConsulta
        {
            IdRetiro = 3, IdLote = 21, Medicamento = "Paracetamol 500 mg", NumeroLote = "L-01",
            FechaVencimiento = new DateOnly(2027, 1, 2), EsLoteDefectuoso = false, Origen = "Retirado"
        });
        var servicio = Servicio(repositorio, new LotesFalsos(), Rol.Administrador);

        var historico = Assert.Single(
            servicio.Consultar(new FiltroLoteAlerta("HIST-001", "Medicamento historico retirado")).Alertas);
        Assert.Null(historico.IdLote);
        Assert.Equal(1, historico.IdRetiro);

        var ibuprofeno = Assert.Single(servicio.Consultar(new FiltroLoteAlerta("L-01", "Ibuprofeno 400 mg")).Alertas);
        Assert.Equal(2, ibuprofeno.IdRetiro);
        Assert.Empty(servicio.Consultar(new FiltroLoteAlerta("L-0", "Ibuprofeno 400 mg")).Alertas);

        Assert.Equal(3, servicio.Consultar(null).Alertas.Count);
    }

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
            new RelojFijo(), null!));

        Assert.Equal("devoluciones", error.ParamName);
    }

    private static AlertasServicio Servicio(AlertasRepositorioFalso repositorio, LotesFalsos lotes,
        Rol rol = Rol.Administrador)
    {
        var reloj = new RelojFijo();
        return new(repositorio, lotes, new SesionSimulada(rol), reloj, new DevolucionesSimulado(reloj));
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
        public decimal? Descontar(int idLote, int cantidad) => throw new NotSupportedException();
        public void Restituir(int idLote, int cantidad) => throw new NotSupportedException();
        public void Bloquear(int idLote) => throw new NotSupportedException();
        public DateOnly? Reservar(int idLote) => throw new NotSupportedException();
        public void Liberar(int idLote) => throw new NotSupportedException();
    }
}
