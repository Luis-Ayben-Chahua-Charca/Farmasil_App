using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.REP;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Pruebas.VistaModelo;
using FarmasilApp.VistaModelo.REP;
using static FarmasilApp.Pruebas.REP.EscenarioReportes;

namespace FarmasilApp.Pruebas.REP;

/// <summary>Pantalla de reportes: filtros, exportación y reportes guardados (DEC-124).</summary>
[Trait("Tecnica", "T-002")]
public class ReportesViewModelPruebas
{
    private readonly EscenarioReportes _datos = new EscenarioReportes().ConVentas();
    private readonly MensajeServicioFalso _mensajes = new();
    private readonly AperturaArchivosFalsa _apertura = new();

    private async Task<ReportesViewModel> AbrirAsync(Rol rol = Rol.Administrador)
    {
        var vm = new ReportesViewModel(_datos.Servicio(new SesionSimulada(rol)), _mensajes, _apertura);
        await vm.InicializarCommand.ExecuteAsync();
        return vm;
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    public async Task AlAbrirMuestraEsteMesDeTodosLosMedicamentosSinGuardarNada()
    {
        var vm = await AbrirAsync();

        Assert.Equal(PeriodoReporte.EsteMes, vm.Periodo);
        Assert.Equal((new DateTime(2026, 12, 1), new DateTime(2026, 12, 19)), (vm.FechaInicio, vm.FechaFin));
        Assert.False(vm.FechasEditables);
        Assert.Equal(new[] { "Todos", "Ibuprofeno", "Paracetamol" }, vm.MedicamentosFiltro.Select(m => m.Nombre));
        Assert.Equal(("3", "11", "S/ 40.00"), (vm.CantidadVentas, vm.UnidadesVendidas, vm.TotalVendido));
        Assert.Equal(19, vm.Puntos.Count);
        Assert.Equal(("19/12/2026", "1 venta · S/ 20.00", "19/12"), (vm.Puntos[^1].Titulo, vm.Puntos[^1].Detalle, vm.Puntos[^1].Etiqueta));
        Assert.Equal(new[] { "50.0 %", "50.0 %" }, vm.Sectores.Select(sector => sector.Porcentaje));
        Assert.True(vm.IncluirPersonal);
        Assert.Empty(_datos.Pasos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    public async Task CambiarUnFiltroActualizaElResumen()
    {
        var vm = await AbrirAsync();

        vm.IdMedicamento = Paracetamol;
        await vm.ConsultaEnCurso;
        Assert.Equal(("2", "6", "S/ 15.00"), (vm.CantidadVentas, vm.UnidadesVendidas, vm.TotalVendido));

        vm.Periodo = PeriodoReporte.EsteAnio;
        await vm.ConsultaEnCurso;
        Assert.Equal(new DateTime(2026, 1, 1), vm.FechaInicio);
        Assert.Equal("12/2026", vm.Puntos[^1].Etiqueta);
        Assert.Equal("diciembre 2026", vm.Puntos[^1].Titulo, ignoreCase: true);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-001")]
    public async Task ConPersonalizadoSeEligenLasFechasYUnIntervaloInvalidoVaciaElResumen()
    {
        var vm = await AbrirAsync();

        vm.Periodo = PeriodoReporte.Personalizado;
        Assert.True(vm.FechasEditables);
        Assert.Equal(new DateTime(2026, 12, 1), vm.FechaInicio);

        vm.FechaInicio = new DateTime(2026, 12, 20);
        await vm.ConsultaEnCurso;
        Assert.Equal(MensajesReportes.IntervaloInvalido, vm.Mensaje);
        Assert.Equal("—", vm.TotalVendido);
        Assert.Empty(vm.Puntos);

        vm.FechaInicio = null;
        await vm.ConsultaEnCurso;
        Assert.Equal(MensajesReportes.IndiqueFechas, vm.Mensaje);

        vm.FechaInicio = new DateTime(2026, 12, 19);
        await vm.ConsultaEnCurso;
        Assert.Equal((string.Empty, "S/ 20.00"), (vm.Mensaje, vm.TotalVendido));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-006")]
    public async Task UnaConsultaAnteriorQueTerminaTardeSeDescarta()
    {
        var vm = await AbrirAsync();
        using var seguir = new ManualResetEventSlim();
        _datos.AlConsultarVentas = filtro =>
        {
            if (filtro.IdProducto == Paracetamol)
            {
                seguir.Wait(TimeSpan.FromSeconds(10));
            }
        };

        vm.IdMedicamento = Paracetamol;
        var lenta = vm.ConsultaEnCurso;
        vm.IdMedicamento = Ibuprofeno;
        await vm.ConsultaEnCurso;
        seguir.Set();
        await lenta;

        Assert.Equal("S/ 25.00", vm.TotalVendido);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    public async Task CadaPersonaConservaSuColorAlFiltrar()
    {
        var vm = await AbrirAsync();
        var colores = vm.Sectores.ToDictionary(sector => sector.Nombre, sector => sector.Color);
        Assert.Equal(2, colores.Values.Distinct().Count());

        vm.Periodo = PeriodoReporte.Hoy;
        await vm.ConsultaEnCurso;

        var beto = Assert.Single(vm.Sectores);
        Assert.Equal(("beto", colores["beto"], 1d), (beto.Nombre, beto.Color, beto.Proporcion));
        Assert.Equal(new[] { "Ibuprofeno: 4 unidades" }, beto.MasVendidos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    public async Task ExportarAbreElPdfYLoAgregaALosGuardados()
    {
        var vm = await AbrirAsync();
        vm.IncluirPersonal = false;

        await vm.ExportarCommand.ExecuteAsync();

        Assert.Equal(_datos.Reportes.Single().RutaArchivo, Assert.Single(_apertura.Abiertos));
        Assert.False(_datos.Escritos.Single().IncluirPersonal);
        Assert.Equal("Reporte 1 exportado. Se guardó en Documentos/FarmasilApp/Reportes.", vm.Mensaje);
        Assert.Single(vm.Reportes);
        Assert.Empty(_mensajes.Advertencias);
        Assert.Empty(_mensajes.Errores);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0023")]
    public async Task ElAvisoDeExportacionDesapareceAlModificar()
    {
        var vm = await AbrirAsync();
        await vm.ExportarCommand.ExecuteAsync();
        vm.Seleccionado = vm.Reportes.Single();

        await vm.ModificarCommand.ExecuteAsync();

        Assert.Equal(string.Empty, vm.Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    public async Task SinUnProgramaParaPdfElReporteSeGuardaYSeAvisa()
    {
        _apertura.HayPrograma = false;
        var vm = await AbrirAsync();

        await vm.ExportarCommand.ExecuteAsync();

        Assert.Single(_datos.Reportes);
        Assert.Equal(MensajesReportes.SinProgramaParaAbrir, Assert.Single(_mensajes.Advertencias).Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    public async Task SiFallaLaExportacionSeInformaSinElTextoTecnico()
    {
        var vm = await AbrirAsync();
        _datos.FallarAlRegistrar = true;

        await vm.ExportarCommand.ExecuteAsync();

        Assert.Equal(MensajesReportes.ErrorGeneracion, Assert.Single(_mensajes.Errores).Mensaje);
        Assert.Empty(_apertura.Abiertos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-002")]
    public async Task HayUnaCasillaPorUsuarioYAlAbrirNingunaEstaMarcada()
    {
        var vm = await AbrirAsync();

        Assert.Equal(new[] { "ana", "beto" }, vm.Lineas.Select(linea => linea.Nombre));
        Assert.All(vm.Lineas, linea => Assert.False(linea.Marcada));
        Assert.Equal(vm.Sectores.Select(sector => sector.Color), vm.Lineas.Select(linea => linea.Color));
        Assert.Empty(vm.Series);
        Assert.Equal(PaletaGraficos.Principal, vm.ColorTotal);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-002")]
    public async Task MarcarMuestraSuLineaYDesmarcarLaQuita()
    {
        var vm = await AbrirAsync();
        var beto = vm.Lineas.Single(linea => linea.Nombre == "beto");

        beto.Marcada = true;

        var serie = Assert.Single(vm.Series);
        Assert.Equal((beto.Nombre, beto.Color), (serie.Nombre, serie.Color));
        Assert.Equal(vm.Puntos.Count, serie.Valores.Count);
        Assert.Equal(20d, serie.Valores[^1]);
        Assert.Equal(0d, serie.Valores[0]);
        Assert.Equal("beto: S/ 20.00", serie.Textos[^1]);
        Assert.Equal(PaletaGraficos.Total, vm.ColorTotal);

        beto.Marcada = false;

        Assert.Empty(vm.Series);
        Assert.Equal(PaletaGraficos.Principal, vm.ColorTotal);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-006")]
    public async Task AlCambiarDeFiltroSeConservaLaMarcaDeQuienSigaApareciendo()
    {
        var vm = await AbrirAsync();
        foreach (var linea in vm.Lineas)
        {
            linea.Marcada = true;
        }

        // Paracetamol solo lo vendió ana.
        vm.IdMedicamento = Paracetamol;
        await vm.ConsultaEnCurso;
        Assert.True(Assert.Single(vm.Lineas).Marcada);
        Assert.Equal("ana", Assert.Single(vm.Series).Nombre);

        vm.IdMedicamento = 0;
        await vm.ConsultaEnCurso;
        Assert.Equal(new[] { ("ana", true), ("beto", false) }, vm.Lineas.Select(linea => (linea.Nombre, linea.Marcada)));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-002")]
    public async Task ElPdfLlevaLasLineasMarcadas()
    {
        var vm = await AbrirAsync();
        await vm.ExportarCommand.ExecuteAsync();
        Assert.Empty(_datos.Escritos[^1].UsuariosEnGrafico);

        vm.Lineas.Single(linea => linea.Nombre == "beto").Marcada = true;
        await vm.ExportarCommand.ExecuteAsync();

        Assert.Equal(new[] { Beto }, _datos.Escritos[^1].UsuariosEnGrafico);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0023")]
    [Trait("Tecnica", "T-002")]
    public async Task AlModificarUnReporteLasCasillasQuedanDesmarcadasYDeshabilitadas()
    {
        _datos.Servicio().Exportar(Hoy, Hoy, null, true);
        var vm = await AbrirAsync();
        vm.Lineas.Single(linea => linea.Nombre == "beto").Marcada = true;
        vm.Seleccionado = vm.Reportes.Single();

        await vm.ModificarCommand.ExecuteAsync();

        Assert.False(vm.LineasEditables);
        Assert.NotNull(vm.MotivoLineas);
        Assert.All(vm.Lineas, linea => Assert.False(linea.Marcada));
        Assert.Empty(vm.Series);

        await vm.GuardarCambiosCommand.ExecuteAsync();

        Assert.Empty(_datos.Escritos[^1].UsuariosEnGrafico);
        Assert.True(vm.LineasEditables);
        Assert.Null(vm.MotivoLineas);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0022")]
    public async Task AbrirUnReporteGuardadoNoTocaElResumen()
    {
        _datos.Servicio().Exportar(Hoy, Hoy, Ibuprofeno, true);
        var vm = await AbrirAsync();
        vm.PestanaSeleccionada = 1;
        Assert.False(vm.AbrirCommand.CanExecute(null));

        vm.Seleccionado = vm.Reportes.Single();
        await vm.AbrirCommand.ExecuteAsync();

        Assert.Single(_apertura.Abiertos);
        Assert.Equal((1, PeriodoReporte.EsteMes, 0, "S/ 40.00"), (vm.PestanaSeleccionada, vm.Periodo, vm.IdMedicamento, vm.TotalVendido));

        _datos.Archivos.Clear();
        await vm.AbrirCommand.ExecuteAsync();
        Assert.Equal(MensajesReportes.ArchivoNoEncontrado, Assert.Single(_mensajes.Advertencias).Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0022")]
    public async Task LaBusquedaSinResultadosSeInforma()
    {
        _datos.Servicio().Exportar(Hoy, Hoy, null, true);
        var vm = await AbrirAsync();

        vm.Busqueda = "por medicamento";
        await vm.LeerReportesCommand.ExecuteAsync();

        Assert.Empty(vm.Reportes);
        Assert.Equal(MensajesReportes.SinReportes, vm.MensajeReportes);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0023")]
    public async Task ModificarCargaElIntervaloConElMedicamentoFijoYGuardaElReporteEnEdicion()
    {
        _datos.Servicio().Exportar(Hoy, Hoy, Ibuprofeno, true);
        _datos.Servicio().Exportar(Hoy, Hoy, null, true);
        var vm = await AbrirAsync();
        vm.PestanaSeleccionada = 1;
        vm.Seleccionado = vm.Reportes.Single(reporte => reporte.IdReporte == 1);

        await vm.ModificarCommand.ExecuteAsync();

        Assert.Equal((0, PeriodoReporte.Personalizado, Ibuprofeno), (vm.PestanaSeleccionada, vm.Periodo, vm.IdMedicamento));
        Assert.Equal((true, false, "Ibuprofeno"), (vm.Editando, vm.MedicamentoEditable, vm.MedicamentosFiltro.Single().Nombre));
        Assert.Equal("S/ 20.00", vm.TotalVendido);

        // La fila elegida cambia durante la edición, y se guarda el que se estaba modificando (DEC-122).
        vm.Seleccionado = vm.Reportes.Single(reporte => reporte.IdReporte == 2);
        Assert.False(vm.ExportarCommand.CanExecute(null));
        Assert.False(vm.ModificarCommand.CanExecute(null));
        Assert.False(vm.EliminarCommand.CanExecute(null));
        Assert.NotNull(vm.MotivoCambiarReporte);

        vm.FechaInicio = new DateTime(2026, 11, 30);
        await vm.GuardarCambiosCommand.ExecuteAsync();

        Assert.Equal((new DateOnly(2026, 11, 30), 75m), (_datos.Reportes[0].FechaInicio, _datos.Reportes[0].TotalRecaudado));
        Assert.Equal(Hoy, _datos.Reportes[1].FechaInicio);
        Assert.Equal(MensajesReportes.ReporteActualizado, Assert.Single(_mensajes.Exitos).Mensaje);
        Assert.Equal((false, 1, 1), (vm.Editando, vm.PestanaSeleccionada, vm.Seleccionado?.IdReporte));
        Assert.Equal(3, vm.MedicamentosFiltro.Count);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0023")]
    public async Task UnIntervaloInvalidoNoTerminaLaEdicion()
    {
        _datos.Servicio().Exportar(Hoy, Hoy, null, true);
        var vm = await AbrirAsync();
        vm.Seleccionado = vm.Reportes.Single();
        await vm.ModificarCommand.ExecuteAsync();

        vm.FechaFin = new DateTime(2026, 12, 1);
        await vm.GuardarCambiosCommand.ExecuteAsync();

        Assert.Equal(MensajesReportes.IntervaloInvalido, Assert.Single(_mensajes.Advertencias).Mensaje);
        Assert.True(vm.Editando);
        Assert.Equal(Hoy, _datos.Reportes.Single().FechaFin);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0023")]
    public async Task LimpiarSaleDeLaEdicionSinGuardar()
    {
        _datos.Servicio().Exportar(Hoy, Hoy, Ibuprofeno, true);
        var vm = await AbrirAsync();
        Assert.False(vm.LimpiarCommand.CanExecute(null));
        vm.Seleccionado = vm.Reportes.Single();
        await vm.ModificarCommand.ExecuteAsync();

        await vm.LimpiarCommand.ExecuteAsync();

        Assert.Equal((false, PeriodoReporte.EsteMes, 0), (vm.Editando, vm.Periodo, vm.IdMedicamento));
        Assert.Equal("S/ 40.00", vm.TotalVendido);
        Assert.True(vm.ExportarCommand.CanExecute(null));
        Assert.Single(_datos.Escritos);
    }

    [Theory]
    [InlineData(true, 0)]
    [InlineData(false, 1)]
    [Trait("Especificacion", "ESP-0024")]
    public async Task EliminarPideConfirmacion(bool respuesta, int quedan)
    {
        _datos.Servicio().Exportar(Hoy, Hoy, null, true);
        _mensajes.RespuestaConfirmacion = respuesta;
        var vm = await AbrirAsync();
        vm.Seleccionado = vm.Reportes.Single();

        await vm.EliminarCommand.ExecuteAsync();

        Assert.Equal(("REP", MensajesReportes.ConfirmarEliminacion), (_mensajes.Confirmaciones.Single().Modulo, _mensajes.Confirmaciones.Single().Mensaje));
        Assert.Equal(quedan, _datos.Reportes.Count);
        Assert.Equal(quedan, vm.Reportes.Count);
    }

    [Fact]
    [Trait("Especificacion", "RNF-0006")]
    [Trait("Tecnica", "T-012")]
    public async Task ConOtroRolLaPantallaNoMuestraDatos()
    {
        var vm = await AbrirAsync(Rol.Tecnico);

        Assert.Equal((MensajesReportes.AccesoDenegado, MensajesReportes.AccesoDenegado), (vm.Mensaje, vm.MensajeReportes));
        Assert.Equal("—", vm.TotalVendido);
        Assert.Empty(vm.Sectores);
    }
}

/// <summary>Ejes y colores de los gráficos.</summary>
[Trait("Especificacion", "ESP-0021")]
[Trait("Tecnica", "T-001")]
public class EscalaGraficoPruebas
{
    [Theory]
    [InlineData(0, 5, 1)]
    [InlineData(0.4, 0.4, 0.1)]
    [InlineData(5, 5, 1)]
    [InlineData(5.01, 6, 2)]
    [InlineData(42, 50, 10)]
    [InlineData(100, 100, 20)]
    [InlineData(1234.5, 1500, 500)]
    public void ElEjeCubreElMaximoConUnPasoRedondo(double valor, double maximo, double paso)
    {
        var escala = EscalaGrafico.Para(valor);

        Assert.Equal(maximo, escala.Maximo, 6);
        Assert.Equal(paso, escala.Paso, 6);
        Assert.True(escala.Maximo >= valor);
    }

    [Theory]
    [InlineData(7, 12, 1)]
    [InlineData(12, 12, 1)]
    [InlineData(13, 12, 2)]
    [InlineData(62, 12, 6)]
    [InlineData(5, 0, 5)]
    public void LosRotulosQueNoCabenSeSaltan(int puntos, int maximo, int salto)
    {
        Assert.Equal(salto, EscalaGrafico.SaltoDeRotulos(puntos, maximo));
    }

    [Fact]
    public void NoSeRepiteNingunColorYDesdeLaNovenaPersonaEsGris()
    {
        var colores = Enumerable.Range(0, 8).Select(PaletaGraficos.Color).ToArray();

        Assert.Equal(8, colores.Distinct().Count());
        Assert.DoesNotContain(PaletaGraficos.Color(8), colores);
        Assert.Equal(PaletaGraficos.Color(8), PaletaGraficos.Color(50));
    }
}
