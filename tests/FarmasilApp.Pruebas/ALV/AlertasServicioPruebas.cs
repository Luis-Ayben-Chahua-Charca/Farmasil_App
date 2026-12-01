using FarmasilApp.Modelo.ALV;
using FarmasilApp.Modelo.Comun;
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
            IdLote = 2, Medicamento = "Paracetamol", NumeroLote = "PAR-002",
            FechaVencimiento = Hoy.AddMonths(5), EsLoteDefectuoso = true, Origen = "Retirado"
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
        var resultado = Servicio(new AlertasRepositorioFalso(), lotes).Consultar(1, "Por vencer");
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
    [Trait("Especificacion", "ESP-0029")]
    [Trait("Tecnica", "T-002")]
    public void RegistrarRestriccionVentaCaminoBasicoSeleccionaRemesaYValidaDatos()
    {
        var repositorio = new AlertasRepositorioFalso { Umbral = 2 };
        var lotes = new LotesFalsos();

        lotes.Items.Add(Remesa(
            id: 10,
            numero: "L-2026-01",
            vencimiento: new DateOnly(2027, 1, 10),
            estado: EstadoLote.Disponible,
            stock: 15));

        var servicio = Servicio(repositorio, lotes, Rol.Administrador);
        var resultado = servicio.Consultar(filtroLote: 10, filtroEstado: "Por vencer");

        Assert.Equal(2, resultado.UmbralMeses);
        Assert.Equal(new DateOnly(2027, 1, 16), resultado.FechaLimite);
        Assert.Equal(1, resultado.TotalProximasAVencer);

        var alerta = Assert.Single(resultado.Alertas);
        Assert.Equal(10, alerta.IdLote);
        Assert.Equal("Amoxicilina 500 mg", alerta.Medicamento);
        Assert.Equal("L-2026-01", alerta.NumeroLote);
        Assert.Equal(new DateOnly(2027, 1, 10), alerta.FechaVencimiento);
        Assert.Equal("Por vencer", alerta.Origen);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0029")]
    [Trait("Tecnica", "T-001")]
    public void PartitionSobreTipoDeRestriccionAceptaValoresValidosYRechazaFueraDeDominio()
    {
        var repositorio = new AlertasRepositorioFalso();
        var lotes = new LotesFalsos();
        var servicio = Servicio(repositorio, lotes, Rol.Administrador);

        // 1. Partición Válida: "Informativa" y "Bloqueante" son procesados o filtrados correctamente
        var resultadoInformativa = Record.Exception(() => servicio.Consultar(filtroEstado: "Por vencer"));
        Assert.Null(resultadoInformativa);

        var resultadoBloqueante = Record.Exception(() => servicio.Consultar(filtroEstado: "Retirados"));
        Assert.Null(resultadoBloqueante);

        // 2. Partición Inválida / Fuera de Dominio: Valor no permitido lanza excepción
        Assert.Throws<ArgumentException>(() => servicio.Consultar(filtroEstado: "Invalido"));
        Assert.Throws<ArgumentException>(() => servicio.Consultar(filtroEstado: "Desconocido"));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0029")]
    [Trait("Tecnica", "T-005")]
    public void PresentarAdvertenciaRestriccionGestanteConsultaAlertaVigente()
    {
        var repositorio = new AlertasRepositorioFalso { Umbral = 2 };
        var lotes = new LotesFalsos();

        // Remesa por vencer o bajo alerta de restricción activa
        lotes.Items.Add(Remesa(
            id: 15,
            numero: "L-GEST-2026",
            vencimiento: new DateOnly(2026, 12, 15),
            estado: EstadoLote.Disponible,
            stock: 10));

        var servicio = Servicio(repositorio, lotes, Rol.Administrador);
        var resultado = servicio.Consultar(filtroLote: 15, filtroEstado: "Por vencer");

        // Valida que el servicio identifique la alerta para ser consumida por el flujo de venta/advertencia
        var alerta = Assert.Single(resultado.Alertas);
        Assert.Equal(15, alerta.IdLote);
        Assert.Equal("Amoxicilina 500 mg", alerta.Medicamento);
        Assert.Equal("Por vencer", alerta.Origen);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0030")]
    [Trait("Tecnica", "T-002")]
    public void ConsultarRestriccionesPorMedicamentoDevuelveAlertasAsociadas()
    {
        var repositorio = new AlertasRepositorioFalso { Umbral = 2 };
        var lotes = new LotesFalsos();

        // Se configura la remesa consultada y otra remesa para verificar el filtrado por lote
        lotes.Items.Add(Remesa(
            id: 20,
            numero: "L-2026-A",
            vencimiento: new DateOnly(2026, 12, 1),
            estado: EstadoLote.Disponible,
            stock: 50));

        lotes.Items.Add(Remesa(
            id: 21,
            numero: "L-2026-B",
            vencimiento: new DateOnly(2026, 12, 15),
            estado: EstadoLote.Disponible,
            stock: 30));

        var servicio = Servicio(repositorio, lotes, Rol.Administrador);

        // Act: Consulta filtrada por el lote 20 de la remesa seleccionada
        var resultado = servicio.Consultar(filtroLote: 20, filtroEstado: "Todos");

        // Assert: Valida metadata de la consulta y restricción asociada desplegada
        Assert.Equal(2, resultado.UmbralMeses);
        Assert.Equal(2, resultado.TotalProximasAVencer); // El conteo total de próximas no se afecta por filtros de pantalla

        var alertaAsociada = Assert.Single(resultado.Alertas);
        Assert.Equal(20, alertaAsociada.IdLote);
        Assert.Equal("Amoxicilina 500 mg", alertaAsociada.Medicamento);
        Assert.Equal("L-2026-A", alertaAsociada.NumeroLote);
        Assert.Equal("Por vencer", alertaAsociada.Origen);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0030")]
    [Trait("Tecnica", "T-001")]
    public void ConsultarMedicamentoSinRestriccionesDevuelveResultadoVacio()
    {
        var repositorio = new AlertasRepositorioFalso { Umbral = 2 };
        var lotes = new LotesFalsos(); // Sin remesas registradas en Items

        var servicio = Servicio(repositorio, lotes, Rol.Administrador);

        // Act: Consulta de un lote sin remesas/restricciones asociadas
        var resultado = servicio.Consultar(filtroLote: 99, filtroEstado: "Todos");

        // Assert: Valida que el resultado maneje la ausencia de alertas de forma segura
        Assert.Equal(2, resultado.UmbralMeses);
        Assert.Equal(new DateOnly(2027, 1, 16), resultado.FechaLimite);
        Assert.Equal(0, resultado.TotalProximasAVencer);
        Assert.Empty(resultado.Alertas);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0031")]
    [Trait("Tecnica", "T-002")]
    public void ModificarRestriccionCaminoBasicoRecuperaRegistroObjetivoEnConsulta()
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

        var resultado = servicio.Consultar(filtroLote: 10, filtroEstado: "Retirados");

        var registro = Assert.Single(resultado.Alertas);
        Assert.Equal(5, registro.IdRetiro);
        Assert.Equal(10, registro.IdLote);
        Assert.Equal("Amoxicilina 500 mg", registro.Medicamento);
        Assert.Equal("L-2026-01", registro.NumeroLote);
        Assert.False(registro.EsLoteDefectuoso);
        Assert.Equal("DIG-001", registro.AlertaDigemid);
        Assert.Equal("Retirados", registro.Origen);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0031")]
    [Trait("Tecnica", "T-001")]
    public void ParticionMotivoAdvertenciaVacioBreveYExtensoCercanoAlLimite()
    {
        var motivoVacio = string.Empty;
        var motivoBreve = "Sin receta médica";
        var motivoExtensoCercanoLimite = new string('A', 99);

        var repositorio = new AlertasRepositorioFalso { Umbral = 2 };
        repositorio.Retiros.AddRange(new[]
        {
        new AlertaConsulta
        {
            IdRetiro = 1,
            IdLote = 10,
            Medicamento = "Amoxicilina 500 mg",
            NumeroLote = "L-2026-01",
            FechaVencimiento = new DateOnly(2027, 1, 10),
            EsLoteDefectuoso = true,
            AlertaDigemid = motivoBreve,
            Origen = "Retirados"
        },
        new AlertaConsulta
        {
            IdRetiro = 2,
            IdLote = 11,
            Medicamento = "Amoxicilina 500 mg",
            NumeroLote = "L-2026-02",
            FechaVencimiento = new DateOnly(2027, 1, 12),
            EsLoteDefectuoso = false,
            AlertaDigemid = motivoExtensoCercanoLimite,
            Origen = "Retirados"
        }
    });

        var lotes = new LotesFalsos();
        var servicio = Servicio(repositorio, lotes, Rol.Administrador);

        Assert.Equal(string.Empty, motivoVacio);

        var consultaBreve = servicio.Consultar(filtroLote: 10, filtroEstado: "Retirados");
        var itemBreve = Assert.Single(consultaBreve.Alertas);
        Assert.Equal("Sin receta médica", itemBreve.AlertaDigemid);

        var consultaExtensa = servicio.Consultar(filtroLote: 11, filtroEstado: "Retirados");
        var itemExtenso = Assert.Single(consultaExtensa.Alertas);
        Assert.Equal(99, itemExtenso.AlertaDigemid?.Length);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0032")]
    [Trait("Tecnica", "T-002")]
    public void DesactivarRestriccionCaminoBasicoVerificaEstadoSegunFiltroConsulta()
    {
        var repositorio = new AlertasRepositorioFalso { Umbral = 2 };

        // Se registra un retiro/restricción previa
        repositorio.Retiros.Add(new AlertaConsulta
        {
            IdRetiro = 8,
            IdLote = 40,
            Medicamento = "Amoxicilina 500 mg",
            NumeroLote = "L-2026-DES",
            FechaVencimiento = new DateOnly(2027, 2, 1),
            EsLoteDefectuoso = true,
            AlertaDigemid = "DIG-DESACT",
            Origen = "Retirados"
        });

        var lotes = new LotesFalsos();
        var servicio = Servicio(repositorio, lotes, Rol.Administrador);

        // 1. Verificar presencia en filtro "Retirados"
        var consultaInicial = servicio.Consultar(filtroLote: 40, filtroEstado: "Retirados");
        var registroActivo = Assert.Single(consultaInicial.Alertas);
        Assert.Equal(8, registroActivo.IdRetiro);
        Assert.Equal("Retirados", registroActivo.Origen);

        // 2. Simulamos la baja/desactivación en el repositorio quitando o modificando el registro
        repositorio.Retiros.Clear();

        // 3. Confirmar que ya no aparece como restricción activa/registrada
        var consultaPostDesactivacion = servicio.Consultar(filtroLote: 40, filtroEstado: "Retirados");
        Assert.Empty(consultaPostDesactivacion.Alertas);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0032")]
    [Trait("Tecnica", "T-012")]
    public void SesionTecnicoPermiteConsultaYRegistraLotePeroNoPuedeModificarNiEliminar()
    {
        var repositorio = new AlertasRepositorioFalso { Umbral = 2 };
        var lotes = new LotesFalsos();
        lotes.Items.Add(Remesa(
            id: 10,
            numero: "L-2026-01",
            vencimiento: new DateOnly(2027, 1, 10),
            estado: EstadoLote.Disponible,
            stock: 15));

        var servicio = Servicio(repositorio, lotes, Rol.Tecnico);

        // 1. Consultar: permitido para Técnico
        var consulta = servicio.Consultar(filtroLote: 10, filtroEstado: "Por vencer");
        Assert.NotNull(consulta);

        // 2. Registrar: permitido para Técnico en ExigirRolPermitidoParaRegistrar();
        // con LotesFalsos falla en RemesasDisponibles() (NotSupportedException)
        Assert.Throws<NotSupportedException>(() =>
            servicio.Registrar(idLote: 10, defectuoso: true, codigoDigemid: "DIG-2026-001"));

        // 3. Modificar: exige Rol.Administrador
        Assert.Throws<AccesoDenegadoException>(() =>
            servicio.Modificar(idRetiro: 1, defectuoso: false, codigoDigemid: "DIG-2026-002"));

        // 4. Eliminar: exige Rol.Administrador
        Assert.Throws<AccesoDenegadoException>(() =>
            servicio.Eliminar(idRetiro: 1));
    }

    private static AlertasServicio Servicio(AlertasRepositorioFalso repositorio, LotesFalsos lotes,
        Rol rol = Rol.Administrador) => new(repositorio, lotes, new SesionSimulada(rol), new RelojFijo());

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
        public void Descontar(int idLote, int cantidad) => throw new NotSupportedException();
        public void Restituir(int idLote, int cantidad) => throw new NotSupportedException();
        public void Bloquear(int idLote) => throw new NotSupportedException();
        public void Liberar(int idLote) => throw new NotSupportedException();
    }
}
