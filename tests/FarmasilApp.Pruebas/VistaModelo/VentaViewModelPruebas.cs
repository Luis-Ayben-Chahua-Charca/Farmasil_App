using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.PAG;
using FarmasilApp.Modelo.RES;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.Pruebas.VEN;
using FarmasilApp.VistaModelo.VEN;

namespace FarmasilApp.Pruebas.VistaModelo;

/// <summary>
/// Pantalla de venta (ESP-0001) con el servicio real sobre los contratos simulados. Datos de database/002_datos_prueba.sql:
/// Paracetamol (id 1, remesa 1 con 20 unidades, restricción informativa) y Amoxicilina (id 3, restricción bloqueante).
/// </summary>
[Trait("Especificacion", "ESP-0001")]
[Trait("Tecnica", "T-002")]
public class VentaViewModelPruebas
{
    private static readonly DateOnly Hoy = new(2026, 11, 14);

    private static async Task<VentaViewModel> CrearAsync(
        RepositorioVentasFalso? repositorio = null,
        ILotes? lotes = null,
        MensajeServicioFalso? mensajes = null)
    {
        var reloj = new RelojFijo(Hoy);
        var servicio = new VentaServicio(
            repositorio ?? new RepositorioVentasFalso(),
            lotes ?? new LotesSimulado(reloj),
            new RestriccionesSimulado(),
            new PagosSimulado(),
            new UsuariosSimulado(),
            new SesionSimulada(),
            reloj);
        var vistaModelo = new VentaViewModel(servicio, mensajes ?? new MensajeServicioFalso(), new SesionSimulada());
        await vistaModelo.InicializarCommand.ExecuteAsync();
        return vistaModelo;
    }

    private static MedicamentoVendibleDto Tarjeta(VentaViewModel vm, string nombre) =>
        vm.Medicamentos.Single(m => m.Nombre.StartsWith(nombre, StringComparison.Ordinal));

    [Fact]
    public async Task AlAbrirCargaElCatalogoVendibleLosMetodosDePagoYLaFecha()
    {
        var vm = await CrearAsync();

        Assert.Equal(new[] { 1, 3 }, vm.Medicamentos.Select(m => m.IdProducto));
        Assert.Equal(new[] { "Efectivo", "Yape" }, vm.MetodosPago.Select(m => m.Nombre));
        Assert.Equal("Efectivo", vm.MetodoPagoSeleccionado?.Nombre);
        Assert.Equal(new[] { "Todas", "Analgesico", "Antibiotico", "Antipiretico" }, vm.AccionesTerapeuticas);
        Assert.Equal(Hoy, DateOnly.FromDateTime(vm.FechaVenta));
        Assert.Empty(vm.Lineas);
        Assert.Equal(0m, vm.MontoTotal);
    }

    [Fact]
    public async Task AlRecargarTodasNoSaleDeLaLista()
    {
        var vm = await CrearAsync();
        var salidas = OpcionesQueSalen(vm);

        await vm.InicializarCommand.ExecuteAsync();

        Assert.Empty(salidas);
        Assert.Equal(new[] { "Todas", "Analgesico", "Antibiotico", "Antipiretico" }, vm.AccionesTerapeuticas);
        Assert.Equal(VentaViewModel.TodasLasAcciones, vm.AccionSeleccionada);
    }

    [Fact]
    public async Task AlRecargarSeConservaLaAccionElegida()
    {
        var vm = await CrearAsync();
        vm.AccionSeleccionada = "Antibiotico";
        var salidas = OpcionesQueSalen(vm);

        await vm.InicializarCommand.ExecuteAsync();

        Assert.Empty(salidas);
        Assert.Equal("Antibiotico", vm.AccionSeleccionada);
        Assert.Equal(3, Assert.Single(vm.Medicamentos).IdProducto);
    }

    [Fact]
    public async Task SiLaAccionElegidaYaNoFiguraElFiltroVuelveATodas()
    {
        var vm = await CrearAsync();
        vm.AccionSeleccionada = "Antiinflamatorio";

        await vm.InicializarCommand.ExecuteAsync();

        Assert.Equal(VentaViewModel.TodasLasAcciones, vm.AccionSeleccionada);
        Assert.Equal(2, vm.Medicamentos.Count);
    }

    /// <summary>Opciones que la recarga quita de la lista; vaciarla cuenta como quitarlas todas.</summary>
    private static List<string> OpcionesQueSalen(VentaViewModel vm)
    {
        var salidas = new List<string>();
        vm.AccionesTerapeuticas.CollectionChanged += (_, e) =>
        {
            if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Reset)
            {
                salidas.Add("(todas)");
            }

            salidas.AddRange(e.OldItems?.Cast<string>() ?? Enumerable.Empty<string>());
        };
        return salidas;
    }

    [Fact]
    public async Task ElBuscadorYElFiltroReducenElCatalogo()
    {
        var vm = await CrearAsync();

        vm.Busqueda = "amoxi";
        Assert.Equal(3, Assert.Single(vm.Medicamentos).IdProducto);

        vm.Busqueda = null;
        vm.AccionSeleccionada = "Antipiretico";
        Assert.Equal(1, Assert.Single(vm.Medicamentos).IdProducto);

        vm.AccionSeleccionada = VentaViewModel.TodasLasAcciones;
        Assert.Equal(2, vm.Medicamentos.Count);
    }

    [Fact]
    public async Task SeleccionarUnaTarjetaPreparaLaRemesaFefoConCantidadUno()
    {
        var vm = await CrearAsync();

        vm.SeleccionarProductoCommand.Execute(Tarjeta(vm, "Paracetamol"));

        Assert.Equal("Paracetamol 500 mg", vm.MedicamentoSeleccionado?.Nombre);
        Assert.Equal(1, vm.RemesaSeleccionada?.IdLote);
        Assert.Equal(new[] { 1 }, vm.Remesas.Select(r => r.IdLote));
        Assert.Equal("1", vm.Cantidad);
        Assert.Equal(Hoy.AddMonths(12).ToString("dd/MM/yyyy"), vm.FechaVencimientoRemesa);
        Assert.Equal(string.Empty, vm.Advertencias);
        Assert.Empty(vm.Lineas);
    }

    [Fact]
    public async Task AgregarProductoDejaLaLineaYActualizaElTotal()
    {
        var vm = await CrearAsync();
        vm.SeleccionarProductoCommand.Execute(Tarjeta(vm, "Paracetamol"));
        vm.Cantidad = "3";

        await vm.AgregarProductoCommand.ExecuteAsync();

        var linea = Assert.Single(vm.Lineas);
        Assert.Equal((3, 2.50m), (linea.Cantidad, linea.PrecioUnitario));
        Assert.Equal(7.50m, vm.MontoTotal);
    }

    [Fact]
    public async Task UnaRestriccionInformativaAgregaLaLineaYMuestraElAviso()
    {
        var vm = await CrearAsync();
        vm.SeleccionarProductoCommand.Execute(Tarjeta(vm, "Paracetamol"));

        await vm.AgregarProductoCommand.ExecuteAsync();

        Assert.Single(vm.Lineas);
        Assert.Equal("Consultar dosis recomendada antes de la venta.", vm.Advertencias);
    }

    [Fact]
    [Trait("Decision", "DEC-131")]
    public async Task UnaBloqueanteSeConfirmaEnElDialogoAntesDeAgregarLaLinea()
    {
        var mensajes = new MensajeServicioFalso { RespuestaConfirmacion = false };
        var vm = await CrearAsync(mensajes: mensajes);
        vm.SeleccionarProductoCommand.Execute(Tarjeta(vm, "Amoxicilina"));

        await vm.AgregarProductoCommand.ExecuteAsync();

        Assert.Empty(vm.Lineas);
        var (modulo, titulo, mensaje) = Assert.Single(mensajes.Confirmaciones);
        Assert.Equal(("VEN", "Restricción de venta", "RESTRICCION"), (modulo, titulo, mensajes.Acciones[0]));
        Assert.Contains("Alergia a penicilinas: No completar la venta si el cliente presenta alergia.", mensaje);
        Assert.EndsWith("Agregue el producto solo si el cliente no presenta esta condición.", mensaje);

        mensajes.RespuestaConfirmacion = true;
        await vm.AgregarProductoCommand.ExecuteAsync();
        Assert.Single(vm.Lineas);

        // Lo cancelado se vuelve a pedir; lo confirmado, no (DEC-140).
        await vm.AgregarProductoCommand.ExecuteAsync();
        Assert.Equal(2, Assert.Single(vm.Lineas).Cantidad);
        Assert.Equal(2, mensajes.Confirmaciones.Count);
    }

    [Theory]
    [Trait("Decision", "DEC-140")]
    [InlineData(true)]
    [InlineData(false)]
    public async Task EnLaVentaSiguienteLaBloqueanteSeVuelveAConfirmar(bool registrar)
    {
        var mensajes = new MensajeServicioFalso();
        var vm = await CrearAsync(mensajes: mensajes);
        vm.SeleccionarProductoCommand.Execute(Tarjeta(vm, "Amoxicilina"));
        await vm.AgregarProductoCommand.ExecuteAsync();

        // La venta termina al registrarla o al quitar su última línea.
        if (registrar)
        {
            await vm.CrearVentaCommand.ExecuteAsync();
        }
        else
        {
            vm.LineaSeleccionada = vm.Lineas.Single();
            vm.QuitarProductoCommand.Execute(null);
        }

        Assert.Empty(vm.Lineas);
        vm.SeleccionarProductoCommand.Execute(Tarjeta(vm, "Amoxicilina"));
        await vm.AgregarProductoCommand.ExecuteAsync();

        Assert.Equal(2, mensajes.Confirmaciones.Count);
    }

    [Fact]
    [Trait("Decision", "DEC-131")]
    public async Task UnaLineaInvalidaSeRechazaSinPreguntarPorLaRestriccion()
    {
        var mensajes = new MensajeServicioFalso();
        var vm = await CrearAsync(mensajes: mensajes);
        vm.SeleccionarProductoCommand.Execute(Tarjeta(vm, "Amoxicilina"));
        vm.Cantidad = "100000";

        await vm.AgregarProductoCommand.ExecuteAsync();

        Assert.Empty(vm.Lineas);
        Assert.Empty(mensajes.Confirmaciones);
        Assert.NotEmpty(vm.Advertencias);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-2")]
    [InlineData("abc")]
    [InlineData("")]
    [InlineData("1.5")]
    public async Task UnaCantidadQueNoEsEnteroPositivoSeRechazaConSuMensaje(string cantidad)
    {
        var vm = await CrearAsync();
        vm.SeleccionarProductoCommand.Execute(Tarjeta(vm, "Paracetamol"));
        vm.Cantidad = cantidad;

        await vm.AgregarProductoCommand.ExecuteAsync();

        Assert.Empty(vm.Lineas);
        Assert.Equal(MensajesVentas.CantidadInvalida, vm.Advertencias);
    }

    [Fact]
    public async Task LaCantidadAcumuladaNoPuedeSuperarElStock()
    {
        var vm = await CrearAsync();
        vm.SeleccionarProductoCommand.Execute(Tarjeta(vm, "Paracetamol"));
        vm.Cantidad = "15";
        await vm.AgregarProductoCommand.ExecuteAsync();

        vm.Cantidad = "6";
        await vm.AgregarProductoCommand.ExecuteAsync();

        Assert.Equal(15, Assert.Single(vm.Lineas).Cantidad);
        Assert.Equal(string.Format(MensajesVentas.StockInsuficiente, 20), vm.Advertencias);
    }

    [Fact]
    public async Task AgregarLaMismaRemesaAcumulaEnUnaSolaLinea()
    {
        var vm = await CrearAsync();
        vm.SeleccionarProductoCommand.Execute(Tarjeta(vm, "Paracetamol"));
        vm.Cantidad = "2";
        await vm.AgregarProductoCommand.ExecuteAsync();

        vm.Cantidad = "3";
        await vm.AgregarProductoCommand.ExecuteAsync();

        Assert.Equal(5, Assert.Single(vm.Lineas).Cantidad);
        Assert.Equal(12.50m, vm.MontoTotal);
    }

    [Fact]
    public async Task QuitarProductoRetiraLaLineaSeleccionadaYRecalculaElTotal()
    {
        var vm = await CrearAsync();
        vm.SeleccionarProductoCommand.Execute(Tarjeta(vm, "Paracetamol"));
        await vm.AgregarProductoCommand.ExecuteAsync();
        Assert.False(vm.QuitarProductoCommand.CanExecute(null));

        vm.LineaSeleccionada = vm.Lineas.Single();
        Assert.True(vm.QuitarProductoCommand.CanExecute(null));
        vm.QuitarProductoCommand.Execute(null);

        Assert.Empty(vm.Lineas);
        Assert.Equal(0m, vm.MontoTotal);
        Assert.Null(vm.LineaSeleccionada);
    }

    [Fact]
    [Trait("Decision", "DEC-140")]
    public async Task QuitarUnaUnidadRestaUnoYSeDeshabilitaCuandoQuedaUna()
    {
        var vm = await CrearAsync();
        vm.SeleccionarProductoCommand.Execute(Tarjeta(vm, "Paracetamol"));
        vm.Cantidad = "3";
        await vm.AgregarProductoCommand.ExecuteAsync();
        Assert.False(vm.ReducirCantidadCommand.CanExecute(null));

        vm.LineaSeleccionada = vm.Lineas.Single();
        vm.ReducirCantidadCommand.Execute(null);
        Assert.Equal(2, Assert.Single(vm.Lineas).Cantidad);
        Assert.Equal(5.00m, vm.MontoTotal);

        // La línea sigue elegida: se puede volver a pulsar.
        Assert.Same(vm.Lineas.Single(), vm.LineaSeleccionada);
        Assert.True(vm.ReducirCantidadCommand.CanExecute(null));
        vm.ReducirCantidadCommand.Execute(null);

        Assert.Equal(1, Assert.Single(vm.Lineas).Cantidad);
        Assert.False(vm.ReducirCantidadCommand.CanExecute(null));
        Assert.True(vm.QuitarProductoCommand.CanExecute(null));
    }

    [Fact]
    public async Task SinRemesaElegidaNoSePuedeAgregar()
    {
        var vm = await CrearAsync();

        Assert.False(vm.AgregarProductoCommand.CanExecute(null));
    }

    [Fact]
    public async Task RegistrarVentaGuardaLaVentaVaciaElDetalleYLoInforma()
    {
        var repositorio = new RepositorioVentasFalso();
        var mensajes = new MensajeServicioFalso();
        var vm = await CrearAsync(repositorio, mensajes: mensajes);
        vm.SeleccionarProductoCommand.Execute(Tarjeta(vm, "Paracetamol"));
        vm.Cantidad = "4";
        await vm.AgregarProductoCommand.ExecuteAsync();

        Assert.True(vm.CrearVentaCommand.CanExecute(null));
        await vm.CrearVentaCommand.ExecuteAsync();

        var (_, venta) = Assert.Single(repositorio.Confirmadas);
        Assert.Equal(10.00m, venta.MontoTotal);
        Assert.Equal(1, venta.IdMetodoPago);
        Assert.Equal((MensajesVentas.Titulo, MensajesVentas.VentaRegistrada), Assert.Single(mensajes.Exitos));
        Assert.Equal(string.Empty, vm.Advertencias);
        Assert.Empty(vm.Lineas);
        Assert.Equal(0m, vm.MontoTotal);
        Assert.False(vm.HayMedicamentoSeleccionado);
        Assert.Empty(vm.Remesas);
        Assert.Equal(2, vm.Medicamentos.Count);
    }

    [Fact]
    public async Task RegistrarSinProductosMuestraElDatoFaltante()
    {
        var repositorio = new RepositorioVentasFalso();
        var vm = await CrearAsync(repositorio);

        await vm.CrearVentaCommand.ExecuteAsync();

        Assert.Equal(MensajesVentas.SinDetalle, vm.Advertencias);
        Assert.Equal(0, repositorio.Transacciones);
    }

    [Fact]
    [Trait("Tecnica", "T-012")]
    public async Task UnaVentaRechazadaConservaElDetalleYMuestraElMotivo()
    {
        var reloj = new RelojFijo(Hoy);
        var lotes = new LotesVentaFalso(reloj);
        var vm = await CrearAsync(lotes: lotes);
        vm.SeleccionarProductoCommand.Execute(Tarjeta(vm, "Paracetamol"));
        await vm.AgregarProductoCommand.ExecuteAsync();
        var numeroLote = Assert.Single(vm.Lineas).NumeroLote;

        lotes.NoVendibles.Add(1);
        await vm.CrearVentaCommand.ExecuteAsync();

        Assert.Equal(MensajesVentas.RemesaYaNoDisponible(numeroLote), vm.Advertencias);
        Assert.Single(vm.Lineas);
    }

    [Fact]
    public async Task UnErrorTecnicoAlRegistrarMuestraUnMensajeGenericoYConservaElDetalle()
    {
        var repositorio = new RepositorioVentasFalso { FallarAlRegistrar = true };
        var vm = await CrearAsync(repositorio);
        vm.SeleccionarProductoCommand.Execute(Tarjeta(vm, "Paracetamol"));
        await vm.AgregarProductoCommand.ExecuteAsync();

        await vm.CrearVentaCommand.ExecuteAsync();

        Assert.Equal(MensajesVentas.ErrorRegistro, vm.Advertencias);
        Assert.DoesNotContain("Secreto", vm.Advertencias);
        Assert.Single(vm.Lineas);
        Assert.Equal(1, repositorio.Revertidas);
    }

    /// <summary>DEC-135: se elige cómo se vende, con las unidades y el precio de ese lote; se empieza por unidad.</summary>
    [Fact]
    public async Task ElMedicamentoSeVendeEnLaPresentacionElegida()
    {
        var repositorio = new RepositorioVentasFalso();
        var vm = await CrearAsync(repositorio);
        Assert.Equal(2.50m, Tarjeta(vm, "Paracetamol").PrecioUnidad);

        vm.SeleccionarProductoCommand.Execute(Tarjeta(vm, "Paracetamol"));
        Assert.Equal(
            new[] { "Unidad · S/ 2.50", "Blíster de 10 · S/ 20.00", "Caja de 100 · S/ 180.00" }, vm.Presentaciones.Select(p => p.Texto));
        Assert.Equal("Unidad · S/ 2.50", vm.PresentacionSeleccionada?.ToString());

        vm.PresentacionSeleccionada = vm.Presentaciones[1];
        await vm.AgregarProductoCommand.ExecuteAsync();
        vm.PresentacionSeleccionada = vm.Presentaciones[0];
        vm.Cantidad = "2";
        await vm.AgregarProductoCommand.ExecuteAsync();
        Assert.Equal(new[] { (10, 20.00m), (2, 2.50m) }, vm.Lineas.Select(l => (l.Unidades, l.PrecioUnitario)));

        // «Quitar uno» resta una presentación de la línea elegida y la deja elegida.
        vm.LineaSeleccionada = vm.Lineas[1];
        vm.ReducirCantidadCommand.Execute(null);
        Assert.Equal((Presentacion.Unidad, 1), (vm.LineaSeleccionada!.Presentacion, vm.LineaSeleccionada.Cantidad));
        Assert.False(vm.ReducirCantidadCommand.CanExecute(null));

        await vm.CrearVentaCommand.ExecuteAsync();
        Assert.Equal(22.50m, Assert.Single(repositorio.Guardadas).MontoTotal);
        Assert.Empty(vm.Presentaciones);
        Assert.Null(vm.PresentacionSeleccionada);
        Assert.False(vm.AgregarProductoCommand.CanExecute(null));
    }

    /// <summary>Al cambiar de lote se conserva la presentación si también la tiene; otro medicamento empieza por unidad.</summary>
    [Fact]
    public async Task AlCambiarDeLoteSeConservaLaPresentacionSiLaTiene()
    {
        var vm = await CrearAsync();
        vm.SeleccionarProductoCommand.Execute(Tarjeta(vm, "Paracetamol"));
        vm.PresentacionSeleccionada = vm.Presentaciones[1];

        vm.RemesaSeleccionada = new RemesaVendibleDto { Presentaciones = new PreciosRemesa(3m, 28m, 14).Presentaciones() };
        Assert.Equal("Blíster de 14 · S/ 28.00", vm.PresentacionSeleccionada?.Texto);

        vm.RemesaSeleccionada = new RemesaVendibleDto { Presentaciones = new PreciosRemesa(3m).Presentaciones() };
        Assert.Equal("Unidad · S/ 3.00", vm.PresentacionSeleccionada?.Texto);

        vm.SeleccionarProductoCommand.Execute(Tarjeta(vm, "Paracetamol"));
        vm.PresentacionSeleccionada = vm.Presentaciones[2];
        vm.SeleccionarProductoCommand.Execute(Tarjeta(vm, "Amoxicilina"));
        Assert.Equal("Unidad · S/ 6.50", vm.PresentacionSeleccionada?.Texto);
    }

    [Fact]
    public async Task UnErrorTecnicoMuestraUnMensajeGenericoSinElTextoTecnico()
    {
        var reloj = new RelojFijo(Hoy);
        var servicio = new VentaServicio(
            new RepositorioVentasFalso(), new LotesFalla(), new RestriccionesSimulado(), new PagosSimulado(), new UsuariosSimulado(), new SesionSimulada(), reloj);
        var vm = new VentaViewModel(servicio, new MensajeServicioFalso(), new SesionSimulada());

        await vm.InicializarCommand.ExecuteAsync();

        Assert.Equal(MensajesVentas.ErrorCarga, vm.Advertencias);
        Assert.DoesNotContain("Secreto", vm.Advertencias);
    }

    [Fact]
    public void ElConstructorRechazaDependenciasNulas()
    {
        var reloj = new RelojFijo(Hoy);
        var servicio = new VentaServicio(
            new RepositorioVentasFalso(), new LotesSimulado(reloj), new RestriccionesSimulado(), new PagosSimulado(), new UsuariosSimulado(), new SesionSimulada(), reloj);

        Assert.Throws<ArgumentNullException>(() => new VentaViewModel(null!, new MensajeServicioFalso(), new SesionSimulada()));
        Assert.Throws<ArgumentNullException>(() => new VentaViewModel(servicio, null!, new SesionSimulada()));
        Assert.Throws<ArgumentNullException>(() => new VentaViewModel(servicio, new MensajeServicioFalso(), null!));
    }

    /// <summary>Lotes que falla como una base no disponible, con un texto técnico que no debe llegar a la pantalla.</summary>
    private sealed class LotesFalla : ILotes
    {
        private static Exception Falla() => new InvalidOperationException("Conexión rechazada a Secreto");

        public IReadOnlyList<MedicamentoVendibleDto> MedicamentosVendibles() => throw Falla();

        public IReadOnlyList<RemesaVendibleDto> SugerirFefo(int idProducto) => throw Falla();

        public IReadOnlyList<DatosRemesaDto> DatosRemesas(IReadOnlyCollection<int> idsLote) => throw Falla();

        public IReadOnlyList<DatosRemesaDto> RemesasDevolvibles(int idProveedor) => throw Falla();

        public IReadOnlyList<DatosRemesaDto> RemesasPorVencer(DateOnly fechaLimite) => throw Falla();

        public IReadOnlyList<DatosRemesaDto> RemesasDisponibles() => throw Falla();

        public decimal? Descontar(int idLote, int cantidad, TipoMovimientoLote tipo, int idUsuario) => throw Falla();

        public void Restituir(int idLote, int cantidad, TipoMovimientoLote tipo, int idUsuario) => throw Falla();

        public void Bloquear(int idLote) => throw Falla();

        public RemesaReservadaDto? Reservar(int idLote) => throw Falla();
        public void Liberar(int idLote) => throw Falla();
    }
}
