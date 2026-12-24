using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.REP;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.Modelo.Seguridad;
using static FarmasilApp.Pruebas.REP.EscenarioReportes;

namespace FarmasilApp.Pruebas.REP;

/// <summary>Reportes de ventas sin base de datos (ESP-0021 a ESP-0024, DEC-124).</summary>
public class ReportesServicioPruebas
{
    private static readonly DateOnly Inicio = new(2026, 12, 1);

    private readonly EscenarioReportes _datos = new EscenarioReportes().ConVentas();

    private ReportesServicio Servicio => _datos.Servicio();

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-001")]
    public void ElResumenIncluyeElPrimerYElUltimoDiaCompletos()
    {
        var resumen = Servicio.Consultar(Inicio, Hoy);

        Assert.Equal(3, resumen.CantidadVentas);
        Assert.Equal(11, resumen.Unidades);
        Assert.Equal(40m, resumen.Total);
        Assert.Equal(new[] { 10m, 0m, 10m }, resumen.Periodo.Take(3).Select(punto => punto.Total));
        Assert.Equal(new PuntoPeriodo(Hoy, 1, 20m), resumen.Periodo[^1]);
        Assert.Empty(_datos.Pasos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-006")]
    public void CadaPersonaTieneSuParteYSusMedicamentosMasVendidos()
    {
        _datos.Vender(Beto, new DateTime(2026, 12, 5), (30, "Amoxicilina", 1, 5m), (40, "Loratadina", 2, 5m), (50, "Suero", 3, 5m));

        var personal = Servicio.Consultar(Inicio, Hoy).Personal;

        Assert.Equal(new[] { "beto", "ana" }, personal.Select(persona => persona.Nombre));
        Assert.Equal((2, 50m), (personal[0].CantidadVentas, personal[0].Total));
        Assert.Equal((2, 20m), (personal[1].CantidadVentas, personal[1].Total));
        Assert.Equal(1m, personal.Sum(persona => persona.Proporcion), 10);
        Assert.Equal(new[] { "Ibuprofeno", "Suero", "Loratadina" }, personal[0].MasVendidos.Select(m => m.Nombre));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-001")]
    public void CadaPersonaTieneSuSerieEnLosMismosPuntosQueElTotal()
    {
        _datos.Vender(Beto, new DateTime(2026, 12, 5), (30, "Amoxicilina", 1, 5m));

        var resumen = Servicio.Consultar(Inicio, Hoy);

        Assert.All(
            resumen.Personal,
            persona => Assert.Equal(resumen.Periodo.Select(p => p.Fecha), persona.Periodo.Select(p => p.Fecha)));
        for (var i = 0; i < resumen.Periodo.Count; i++)
        {
            Assert.Equal(resumen.Periodo[i].Total, resumen.Personal.Sum(persona => persona.Periodo[i].Total));
        }

        var beto = resumen.Personal.Single(persona => persona.Nombre == "beto");
        Assert.Equal(5m, beto.Periodo[4].Total);
        Assert.Equal(0m, resumen.Personal.Single(persona => persona.Nombre == "ana").Periodo[4].Total);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-002")]
    public void ElPdfSoloLlevaLasLineasDeQuienVendioEnElPeriodo()
    {
        Servicio.Exportar(Inicio, Hoy, Paracetamol, incluirPersonal: true, new[] { Ana, Beto, 99 });

        // Con Paracetamol solo vendió ana; beto y una cuenta que no existe se omiten.
        Assert.Equal(new[] { Ana }, Assert.Single(_datos.Escritos).UsuariosEnGrafico);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-001")]
    public void ConUnMedicamentoSoloCuentanSusLineas()
    {
        var resumen = Servicio.Consultar(Inicio, Hoy, Paracetamol);

        Assert.Equal((2, 6, 15m), (resumen.CantidadVentas, resumen.Unidades, resumen.Total));
        Assert.Equal("Paracetamol", resumen.NombreMedicamento);
        Assert.Equal("Paracetamol", Assert.Single(resumen.Medicamentos).Nombre);
        Assert.Equal(1m, Assert.Single(resumen.Personal).Proporcion);
        Assert.Equal(5m, resumen.Periodo[2].Total);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-001")]
    public void LosMedicamentosVanPorUnidadesYDespuesPorDinero()
    {
        _datos.Vender(Ana, new DateTime(2026, 12, 6), (30, "Barato", 5, 1m), (40, "Caro", 5, 9m));

        Assert.Equal(
            new[] { "Paracetamol", "Caro", "Ibuprofeno", "Barato" },
            Servicio.Consultar(Inicio, Hoy).Medicamentos.Select(medicamento => medicamento.Nombre));
    }

    /// <summary>DEC-135: dos blísteres de 10 son 20 unidades; el dinero sigue siendo cantidad por precio.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-001")]
    public void LosBlisteresYLasCajasSeCuentanEnUnidades()
    {
        _datos.Ventas.Add(new VentaDto
        {
            IdVenta = 99,
            IdUsuario = Ana,
            FechaHora = new DateTime(2026, 12, 6),
            MontoTotal = 41m,
            Detalle = new[]
            {
                new DetalleVentaDto { IdProducto = 50, NombreProducto = "Por blíster", Presentacion = Presentacion.Blister, Cantidad = 2, Unidades = 20, PrecioUnitario = 20m },
                new DetalleVentaDto { IdProducto = 50, NombreProducto = "Por blíster", Cantidad = 1, Unidades = 1, PrecioUnitario = 1m },
            },
        });

        var medicamento = Servicio.Consultar(Inicio, Hoy).Medicamentos[0];

        Assert.Equal(("Por blíster", 21, 41m), (medicamento.Nombre, medicamento.Unidades, medicamento.Total));
        Assert.Equal(21, Servicio.Consultar(Inicio, Hoy, 50).Unidades);
    }

    [Theory]
    [InlineData(61, false, 62)]
    [InlineData(62, true, 3)]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-001")]
    public void ElGraficoVaPorDiaHasta62DiasYPorMesConMas(int diasDespues, bool porMes, int puntos)
    {
        var resumen = Servicio.Consultar(Inicio, Inicio.AddDays(diasDespues));

        Assert.Equal(porMes, resumen.PorMes);
        Assert.Equal(puntos, resumen.Periodo.Count);
        Assert.Equal(40m, resumen.Periodo.Sum(punto => punto.Total));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-001")]
    public void EnUnAnioHayUnPuntoPorMesAunqueElIntervaloEmpieceAMitad()
    {
        var resumen = Servicio.Consultar(new DateOnly(2026, 1, 15), Hoy);

        Assert.Equal(12, resumen.Periodo.Count);
        Assert.Equal(new PuntoPeriodo(new DateOnly(2026, 11, 1), 1, 50m), resumen.Periodo[10]);
        Assert.Equal(40m, resumen.Periodo[11].Total);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-001")]
    public void UnPeriodoSinVentasDaCeroYNoFalla()
    {
        var resumen = Servicio.Consultar(new DateOnly(2025, 1, 1), new DateOnly(2025, 1, 1));

        Assert.Equal((0, 0, 0m), (resumen.CantidadVentas, resumen.Unidades, resumen.Total));
        Assert.Equal(0m, Assert.Single(resumen.Periodo).Total);
        Assert.Empty(resumen.Personal);
        Assert.Empty(resumen.Medicamentos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-001")]
    public void UnaVentaDeImporteCeroNoDivideEntreCero()
    {
        _datos.Ventas.Clear();
        _datos.Vender(Ana, new DateTime(2026, 12, 5), (Paracetamol, "Paracetamol", 1, 0m));

        Assert.Equal(0m, Assert.Single(Servicio.Consultar(Inicio, Hoy).Personal).Proporcion);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-001")]
    public void ElIntervaloInvalidoSeRechazaSinLeerVentas()
    {
        Assert.Equal(
            MensajesReportes.IntervaloInvalido,
            Assert.Throws<ReglaDeNegocioException>(() => Servicio.Exportar(Hoy, Hoy.AddDays(-1), null, true)).Message);
        Assert.Equal(
            MensajesReportes.IndiqueFechas,
            Assert.Throws<ReglaDeNegocioException>(() => Servicio.Consultar(null, Hoy)).Message);
        Assert.Empty(_datos.Filtros);
        Assert.Empty(_datos.Pasos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-002")]
    public void ExportarCreaElArchivoYDespuesLoRegistra()
    {
        var generado = Servicio.Exportar(Inicio, Hoy, null, incluirPersonal: true);

        Assert.Equal(new[] { "guardar", "registrar" }, _datos.Pasos);
        var reporte = Assert.Single(_datos.Reportes);
        Assert.Equal(generado.IdReporte, reporte.IdReporte);
        Assert.Equal(generado.RutaArchivo, reporte.RutaArchivo);
        Assert.Equal((TiposReporte.ConsolidadoGeneral, "PDF", null), (reporte.Tipo, reporte.Formato, reporte.IdProducto));
        Assert.Equal((Inicio, Hoy, 40m), (reporte.FechaInicio, reporte.FechaFin, reporte.TotalRecaudado));
        Assert.Equal(Hoy.ToDateTime(new TimeOnly(12, 0)), reporte.FechaGeneracion);
        Assert.True(Assert.Single(_datos.Escritos).IncluirPersonal);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-002")]
    public void ExportarConUnMedicamentoGuardaSuTipoYSuIdentificador()
    {
        Servicio.Exportar(Inicio, Hoy, Paracetamol, incluirPersonal: false);

        var reporte = Assert.Single(_datos.Reportes);
        Assert.Equal((TiposReporte.VentasPorMedicamento, Paracetamol, 15m), (reporte.Tipo, reporte.IdProducto, reporte.TotalRecaudado));
        Assert.False(Assert.Single(_datos.Escritos).IncluirPersonal);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-012")]
    public void SiElRegistroFallaNoQuedaElArchivo()
    {
        _datos.FallarAlRegistrar = true;

        Assert.Throws<InvalidOperationException>(() => Servicio.Exportar(Inicio, Hoy, null, true));

        Assert.Empty(_datos.Archivos);
        Assert.Empty(_datos.Reportes);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-001")]
    public void UnaRutaQueNoCabeSeRechazaAntesDeGenerar()
    {
        _datos.Carpeta = "C:/" + new string('a', 250) + "/";

        Assert.Equal(
            MensajesReportes.RutaDemasiadoLarga,
            Assert.Throws<ReglaDeNegocioException>(() => Servicio.Exportar(Inicio, Hoy, null, true)).Message);
        Assert.Empty(_datos.Escritos);
    }

    [Theory]
    [InlineData(null, 2)]
    [InlineData("  ", 2)]
    [InlineData("2", 1)]
    [InlineData("POR MEDICAMÉNTO", 1)]
    [InlineData("general", 1)]
    [InlineData("99", 0)]
    [Trait("Especificacion", "ESP-0022")]
    [Trait("Tecnica", "T-001")]
    public void LosReportesSeBuscanPorNumeroOPorTipo(string? criterio, int encontrados)
    {
        Servicio.Exportar(Inicio, Hoy, null, true);
        Servicio.Exportar(Inicio, Hoy, Paracetamol, true);

        Assert.Equal(encontrados, Servicio.ConsultarReportes(criterio).Count);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0022")]
    [Trait("Tecnica", "T-002")]
    public void ElReporteDeUnMedicamentoMuestraSuNombreAunqueYaNoTengaVentas()
    {
        Servicio.Exportar(Inicio, Hoy, Paracetamol, true);
        Assert.Equal("Paracetamol", Assert.Single(Servicio.ConsultarReportes()).NombreMedicamento);

        _datos.Ventas.Clear();

        Assert.Equal("Medicamento 10 (sin ventas)", Assert.Single(Servicio.ConsultarReportes()).NombreMedicamento);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0022")]
    [Trait("Tecnica", "T-001")]
    public void AbrirNoRegeneraYAvisaSiElArchivoYaNoEsta()
    {
        var generado = Servicio.Exportar(Inicio, Hoy, null, true);

        Assert.Equal(generado.RutaArchivo, Servicio.RutaParaAbrir(generado.IdReporte));
        Assert.Single(_datos.Escritos);

        _datos.Archivos.Clear();
        Assert.Equal(
            MensajesReportes.ArchivoNoEncontrado,
            Assert.Throws<ReglaDeNegocioException>(() => Servicio.RutaParaAbrir(generado.IdReporte)).Message);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0023")]
    [Trait("Tecnica", "T-002")]
    public void ActualizarRegeneraYBorraElAnteriorAlFinal()
    {
        var generado = Servicio.Exportar(Inicio, Hoy, Ibuprofeno, true);
        _datos.Pasos.Clear();

        Servicio.Actualizar(generado.IdReporte, new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 30), false);

        Assert.Equal(new[] { "guardar", "actualizar", "borrar" }, _datos.Pasos);
        var reporte = Assert.Single(_datos.Reportes);
        Assert.Equal((Ibuprofeno, 50m), (reporte.IdProducto, reporte.TotalRecaudado));
        Assert.Equal(TiposReporte.VentasPorMedicamento, reporte.Tipo);
        Assert.Equal(reporte.RutaArchivo, Assert.Single(_datos.Archivos));
        Assert.NotEqual(generado.RutaArchivo, reporte.RutaArchivo);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0023")]
    [Trait("Tecnica", "T-012")]
    public void SiLaActualizacionFallaSeConservaLaVersionAnterior()
    {
        var generado = Servicio.Exportar(Inicio, Hoy, null, true);
        _datos.FallarAlRegistrar = true;

        Assert.Throws<InvalidOperationException>(() => Servicio.Actualizar(generado.IdReporte, Hoy, Hoy, true));

        Assert.Equal(generado.RutaArchivo, Assert.Single(_datos.Archivos));
        Assert.Equal(Inicio, Assert.Single(_datos.Reportes).FechaInicio);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0023")]
    [Trait("Tecnica", "T-001")]
    public void ElArchivoAnteriorAbiertoNoImpideActualizar()
    {
        var generado = Servicio.Exportar(Inicio, Hoy, null, true);
        _datos.ArchivoAbierto = generado.RutaArchivo;

        Servicio.Actualizar(generado.IdReporte, Hoy, Hoy, true);

        Assert.Equal(20m, Assert.Single(_datos.Reportes).TotalRecaudado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0024")]
    [Trait("Tecnica", "T-002")]
    public void EliminarBorraElReporteYSuArchivoPeroNoLasVentas()
    {
        var generado = Servicio.Exportar(Inicio, Hoy, null, true);

        Servicio.Eliminar(generado.IdReporte);

        Assert.Empty(_datos.Reportes);
        Assert.Empty(_datos.Archivos);
        Assert.Equal(4, _datos.Ventas.Count);
        Assert.Equal(
            MensajesReportes.ReporteInexistente,
            Assert.Throws<ReglaDeNegocioException>(() => Servicio.Eliminar(generado.IdReporte)).Message);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0024")]
    [Trait("Tecnica", "T-006")]
    public void UnReporteSinArchivoSeEliminaDelIndice()
    {
        var generado = Servicio.Exportar(Inicio, Hoy, null, true);
        _datos.Archivos.Clear();

        Servicio.Eliminar(generado.IdReporte);

        Assert.Empty(_datos.Reportes);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0024")]
    [Trait("Tecnica", "T-006")]
    public void SiElArchivoEstaAbiertoNoSeEliminaNada()
    {
        var generado = Servicio.Exportar(Inicio, Hoy, null, true);
        _datos.ArchivoAbierto = generado.RutaArchivo;

        Assert.Equal(
            MensajesReportes.ArchivoEnUso,
            Assert.Throws<ReglaDeNegocioException>(() => Servicio.Eliminar(generado.IdReporte)).Message);
        Assert.Single(_datos.Reportes);
        Assert.Single(_datos.Archivos);
    }

    [Fact]
    [Trait("Especificacion", "RNF-0006")]
    [Trait("Tecnica", "T-012")]
    public void ElTecnicoNoPuedeUsarNingunaOperacion()
    {
        var servicio = _datos.Servicio(new SesionSimulada(Rol.Tecnico));

        Assert.All(
            new Action[]
            {
                () => servicio.MedicamentosConVentas(),
                () => servicio.Consultar(Inicio, Hoy),
                () => servicio.Exportar(Inicio, Hoy, null, true),
                () => servicio.ConsultarReportes(),
                () => servicio.RutaParaAbrir(1),
                () => servicio.Actualizar(1, Inicio, Hoy, true),
                () => servicio.Eliminar(1),
            },
            operacion => Assert.Throws<AccesoDenegadoException>(operacion));
        Assert.Empty(_datos.Filtros);
        Assert.Empty(_datos.Pasos);
    }

    [Theory]
    [InlineData(PeriodoReporte.Hoy, "2026-03-05", "2026-03-05")]
    [InlineData(PeriodoReporte.UltimosSieteDias, "2026-02-27", "2026-03-05")]
    [InlineData(PeriodoReporte.EsteMes, "2026-03-01", "2026-03-05")]
    [InlineData(PeriodoReporte.MesAnterior, "2026-02-01", "2026-02-28")]
    [InlineData(PeriodoReporte.EsteAnio, "2026-01-01", "2026-03-05")]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-001")]
    public void CadaPeriodoTieneSuIntervalo(PeriodoReporte periodo, string desde, string hasta)
    {
        Assert.Equal(
            (DateOnly.Parse(desde), DateOnly.Parse(hasta)),
            IntervalosReporte.De(periodo, new DateOnly(2026, 3, 5)));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-001")]
    public void EnEneroElMesAnteriorEsDiciembre()
    {
        Assert.Equal(
            (new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 31)),
            IntervalosReporte.De(PeriodoReporte.MesAnterior, new DateOnly(2027, 1, 31)));
    }
}
