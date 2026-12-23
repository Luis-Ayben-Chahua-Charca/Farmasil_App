using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.PAG;
using FarmasilApp.Modelo.RES;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.Pruebas.VEN;
using FarmasilApp.VistaModelo.VEN;

namespace FarmasilApp.Pruebas.VistaModelo;

/// <summary>
/// Pestaña «Ventas registradas» de la pantalla de venta (ESP-0002, DEC-110), con el servicio real sobre el doble del
/// repositorio de VEN y los lotes de database/002_datos_prueba.sql.
/// </summary>
[Trait("Especificacion", "ESP-0002")]
[Trait("Tecnica", "T-002")]
public class VentasRegistradasViewModelPruebas
{
    private static readonly DateOnly Hoy = new(2026, 11, 14);
    private static readonly DateTime Mediodia = Hoy.ToDateTime(new TimeOnly(12, 0));

    private static async Task<VentaViewModel> CrearAsync(RepositorioVentasFalso repositorio, MensajeServicioFalso? mensajes = null)
    {
        var reloj = new RelojFijo(Hoy);
        var servicio = new VentaServicio(
            repositorio, new LotesVentaFalso(reloj), new RestriccionesSimulado(), new PagosSimulado(), new UsuariosSimulado(), new SesionSimulada(), reloj);
        var vistaModelo = new VentaViewModel(servicio, mensajes ?? new MensajeServicioFalso(), new SesionSimulada());
        await vistaModelo.InicializarCommand.ExecuteAsync();
        return vistaModelo;
    }

    private static RepositorioVentasFalso RepositorioConVentas()
    {
        var repositorio = new RepositorioVentasFalso();
        repositorio.Guardar(7, Mediodia.AddHours(-3), (1, 2, 2.50m), (4, 1, 6.50m));
        repositorio.Guardar(8, Mediodia.AddDays(-1), (3, 1, 4.00m));
        return repositorio;
    }

    [Fact]
    public async Task AlAbrirLaFechaEsHoyYElFiltroOfreceTodosYLosMedicamentosConVentas()
    {
        var vm = await CrearAsync(RepositorioConVentas());

        Assert.Equal(Hoy.ToDateTime(TimeOnly.MinValue), vm.FechaConsulta);
        Assert.Equal(0, vm.IdProductoConsulta);
        Assert.Equal(new[] { "Todos", "Amoxicilina 500 mg", "Ibuprofeno 400 mg", "Paracetamol 500 mg" }, vm.MedicamentosConsulta.Select(m => m.Nombre));
        Assert.Empty(vm.VentasRegistradas);
    }

    [Fact]
    public async Task ConsultarMuestraLasVentasDelDiaConSuCodigoFechaYMonto()
    {
        var vm = await CrearAsync(RepositorioConVentas());

        await vm.LeerVentasCommand.ExecuteAsync();

        var fila = Assert.Single(vm.VentasRegistradas);
        Assert.Equal("VEN-2026-007", fila.Codigo);
        Assert.Equal("14/11/2026 09:00", fila.FechaHora);
        Assert.Equal("S/ 11.50", fila.MontoTotal);
        Assert.Equal("tecnico_prueba", fila.VendidoPor);
        Assert.Equal("Efectivo", fila.MetodoPago);
        Assert.Equal(string.Format(MensajesVentas.VentasEncontradas, 1), vm.MensajeConsulta);
    }

    [Fact]
    [Trait("Decision", "DEC-131")]
    public async Task SinElNombreDelUsuarioSeMuestraSuIdentificador()
    {
        var repositorio = new RepositorioVentasFalso();
        repositorio.Guardar(7, Mediodia, (1, 2, 2.50m));
        repositorio.Guardadas[0] = repositorio.Guardadas[0] with { IdUsuario = 9 };
        var vm = await CrearAsync(repositorio);

        await vm.LeerVentasCommand.ExecuteAsync();

        Assert.Equal("Usuario 9", Assert.Single(vm.VentasRegistradas).VendidoPor);
    }

    [Theory]
    [Trait("Decision", "DEC-140")]
    [InlineData(3, "Plin")]
    [InlineData(9, "Método 9")]
    public async Task ElMetodoDePagoSeMuestraAunqueEsteInactivo(int idMetodoPago, string esperado)
    {
        var repositorio = new RepositorioVentasFalso();
        repositorio.Guardar(7, Mediodia, (1, 2, 2.50m));
        repositorio.Guardadas[0] = repositorio.Guardadas[0] with { IdMetodoPago = idMetodoPago };
        var vm = await CrearAsync(repositorio);

        await vm.LeerVentasCommand.ExecuteAsync();

        Assert.Equal(esperado, Assert.Single(vm.VentasRegistradas).MetodoPago);
    }

    [Fact]
    public async Task ElegirUnaVentaMuestraSuDetalleSinTocarLaVentaEnCurso()
    {
        var vm = await CrearAsync(RepositorioConVentas());
        vm.SeleccionarProductoCommand.Execute(vm.Medicamentos.First(m => m.IdProducto == 1));
        await vm.AgregarProductoCommand.ExecuteAsync();
        await vm.LeerVentasCommand.ExecuteAsync();

        vm.VentaRegistradaSeleccionada = vm.VentasRegistradas[0];

        Assert.Collection(
            vm.DetalleVentaRegistrada,
            linea => Assert.Equal(("Paracetamol 500 mg", "PAR-001", 2, 5.00m), (linea.NombreMedicamento, linea.NumeroLote, linea.Cantidad, linea.Subtotal)),
            linea => Assert.Equal(("Amoxicilina 500 mg", "AMO-PROX-001", 1, 6.50m), (linea.NombreMedicamento, linea.NumeroLote, linea.Cantidad, linea.Subtotal)));
        // La venta en curso conserva su línea (DEC-110).
        Assert.Single(vm.Lineas);
        Assert.Equal(2.50m, vm.MontoTotal);

        vm.VentaRegistradaSeleccionada = null;
        Assert.Empty(vm.DetalleVentaRegistrada);
    }

    [Fact]
    public async Task ElFiltroPorMedicamentoSeAplica()
    {
        var vm = await CrearAsync(RepositorioConVentas());
        vm.FechaConsulta = Mediodia.AddDays(-1);

        vm.IdProductoConsulta = 1;
        await vm.LeerVentasCommand.ExecuteAsync();
        Assert.Empty(vm.VentasRegistradas);
        Assert.Equal(MensajesVentas.SinVentas, vm.MensajeConsulta);

        vm.IdProductoConsulta = 2;
        await vm.LeerVentasCommand.ExecuteAsync();
        Assert.Equal("VEN-2026-008", Assert.Single(vm.VentasRegistradas).Codigo);
    }

    [Fact]
    public async Task AlRecargarElFiltroConservaElMedicamentoElegidoSiSigueEnLaLista()
    {
        var repositorio = new RepositorioVentasFalso();
        repositorio.Guardar(8, Mediodia.AddDays(-1), (3, 1, 4.00m));
        var vm = await CrearAsync(repositorio);
        vm.IdProductoConsulta = 2;

        vm.SeleccionarProductoCommand.Execute(vm.Medicamentos.First(m => m.IdProducto == 1));
        await vm.AgregarProductoCommand.ExecuteAsync();
        await vm.CrearVentaCommand.ExecuteAsync();

        Assert.Equal(2, vm.IdProductoConsulta);
        Assert.Equal(new[] { "Todos", "Ibuprofeno 400 mg", "Paracetamol 500 mg" }, vm.MedicamentosConsulta.Select(m => m.Nombre));
    }

    [Fact]
    public async Task SinFechaSeMuestraElDatoFaltante()
    {
        var repositorio = RepositorioConVentas();
        var vm = await CrearAsync(repositorio);
        vm.FechaConsulta = null;

        await vm.LeerVentasCommand.ExecuteAsync();

        Assert.Equal(MensajesVentas.SinFechaConsulta, vm.MensajeConsulta);
        Assert.Empty(repositorio.Consultas);
    }

    [Fact]
    public async Task UnErrorTecnicoMuestraElMensajeGenericoYVaciaLaTabla()
    {
        var repositorio = RepositorioConVentas();
        var vm = await CrearAsync(repositorio);
        await vm.LeerVentasCommand.ExecuteAsync();
        vm.VentaRegistradaSeleccionada = vm.VentasRegistradas[0];
        repositorio.FallarAlLeer = true;

        await vm.LeerVentasCommand.ExecuteAsync();

        // DEC-072: nunca el texto técnico.
        Assert.Equal(MensajesVentas.ErrorConsulta, vm.MensajeConsulta);
        Assert.DoesNotContain("Secreto", vm.MensajeConsulta, StringComparison.Ordinal);
        Assert.Empty(vm.VentasRegistradas);
        Assert.Empty(vm.DetalleVentaRegistrada);
    }

    [Fact]
    public async Task UnaVentaRegistradaActualizaLaConsultaYElFiltro()
    {
        var repositorio = new RepositorioVentasFalso();
        var vm = await CrearAsync(repositorio);
        await vm.LeerVentasCommand.ExecuteAsync();
        Assert.Empty(vm.VentasRegistradas);
        Assert.Equal(new[] { "Todos" }, vm.MedicamentosConsulta.Select(m => m.Nombre));

        vm.SeleccionarProductoCommand.Execute(vm.Medicamentos.First(m => m.IdProducto == 1));
        await vm.AgregarProductoCommand.ExecuteAsync();
        await vm.CrearVentaCommand.ExecuteAsync();

        // ESP-0001 actualiza VEN-TBL-REGISTRO-VENTAS.
        var fila = Assert.Single(vm.VentasRegistradas);
        Assert.Equal("VEN-2026-1001", fila.Codigo);
        Assert.Equal(new[] { "Todos", "Paracetamol 500 mg" }, vm.MedicamentosConsulta.Select(m => m.Nombre));
    }

    [Fact]
    public async Task SinConsultaPreviaRegistrarNoConsulta()
    {
        var repositorio = new RepositorioVentasFalso();
        var vm = await CrearAsync(repositorio);

        vm.SeleccionarProductoCommand.Execute(vm.Medicamentos.First(m => m.IdProducto == 1));
        await vm.AgregarProductoCommand.ExecuteAsync();
        await vm.CrearVentaCommand.ExecuteAsync();

        Assert.Empty(repositorio.Consultas);
        Assert.Empty(vm.VentasRegistradas);
    }

    [Fact]
    public async Task AlAbrirLaPestanaConsultaSolaConLosFiltrosIniciales()
    {
        var repositorio = RepositorioConVentas();
        var vm = await CrearAsync(repositorio);

        vm.PestanaSeleccionada = VentaViewModel.PestanaVentasRegistradas;
        await vm.ConsultaEnCurso;

        // DEC-128: hoy y «Todos», sin pulsar VEN-BTN-LEER-VENTA; la venta de ayer no entra.
        Assert.Equal("VEN-2026-007", Assert.Single(vm.VentasRegistradas).Codigo);
        Assert.Equal(string.Format(MensajesVentas.VentasEncontradas, 1), vm.MensajeConsulta);
        Assert.Single(repositorio.Consultas);
    }

    [Fact]
    public async Task LaVentaRecienRegistradaSeVeAlAbrirLaPestanaSinConsultar()
    {
        var repositorio = new RepositorioVentasFalso();
        var vm = await CrearAsync(repositorio);
        vm.SeleccionarProductoCommand.Execute(vm.Medicamentos.First(m => m.IdProducto == 1));
        await vm.AgregarProductoCommand.ExecuteAsync();
        await vm.CrearVentaCommand.ExecuteAsync();
        Assert.Empty(vm.VentasRegistradas);

        vm.PestanaSeleccionada = VentaViewModel.PestanaVentasRegistradas;
        await vm.ConsultaEnCurso;

        // HAL-068: antes quedaba vacía hasta la primera consulta a mano.
        Assert.Equal("VEN-2026-1001", Assert.Single(vm.VentasRegistradas).Codigo);
    }

    [Fact]
    public async Task SoloLaPrimeraVezConsultaSolaYLaPestanaConservaLosFiltros()
    {
        var repositorio = RepositorioConVentas();
        var vm = await CrearAsync(repositorio);
        vm.PestanaSeleccionada = VentaViewModel.PestanaVentasRegistradas;
        await vm.ConsultaEnCurso;
        vm.FechaConsulta = Mediodia.AddDays(-1);

        vm.PestanaSeleccionada = 0;
        vm.PestanaSeleccionada = VentaViewModel.PestanaVentasRegistradas;
        await vm.ConsultaEnCurso;

        // Volver a la pestaña no repite la consulta ni pisa lo que la usuaria filtró.
        Assert.Single(repositorio.Consultas);
        Assert.Equal("VEN-2026-007", Assert.Single(vm.VentasRegistradas).Codigo);
    }

    [Fact]
    public async Task LaConsultaAutomaticaYElBotonNoDuplicanFilas()
    {
        var vm = await CrearAsync(RepositorioConVentas());

        vm.PestanaSeleccionada = VentaViewModel.PestanaVentasRegistradas;
        await vm.LeerVentasCommand.ExecuteAsync();
        await vm.ConsultaEnCurso;

        Assert.Single(vm.VentasRegistradas);
    }
}
