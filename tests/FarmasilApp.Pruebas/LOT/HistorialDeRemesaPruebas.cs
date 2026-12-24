using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Pruebas.VistaModelo;
using FarmasilApp.VistaModelo.LOT;

namespace FarmasilApp.Pruebas.LOT;

/// <summary>DEC-138: cada cambio del stock deja un movimiento, y la baja exige motivo y conserva la remesa.</summary>
public sealed class HistorialDeRemesaPruebas
{
    private static readonly DateOnly Hoy = new(2026, 11, 25);
    private static readonly PreciosRemesa Precios = new(2m);

    private readonly LotesServicioPruebas.RepositorioLotesFalso _repositorio = new() { RemesaActual = Remesa() };

    // =============================
    // Movimientos de la ficha
    // =============================

    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-002")]
    public void UnaRemesaNuevaEntraConSuCostoYQuienLaRegistro()
    {
        Crear(pagado: 90m, compradas: 300);

        var ingreso = _repositorio.UltimoMovimiento!;
        Assert.Equal(
            (TipoMovimientoLote.Ingreso, 300, 300, (decimal?)0.3m, 1),
            (ingreso.Tipo, ingreso.Unidades, ingreso.StockResultante, ingreso.CostoUnitario, ingreso.IdUsuario));
        Assert.Equal(Hoy, DateOnly.FromDateTime(ingreso.FechaHora));
        Assert.Null(ingreso.Motivo);
    }

    /// <summary>La remesa sigue sin costo, porque no se puede promediar, y el de la entrada queda en su movimiento.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-006")]
    public void ElCostoDeUnaEntradaSobreUnaRemesaSinCostoQuedaEnSuMovimiento()
    {
        _repositorio.Repetida = Remesa();
        var suma = Crear(pagado: 90m, compradas: 300).PorConfirmar;
        Assert.Null(_repositorio.UltimoMovimiento);

        Crear(pagado: 90m, compradas: 300, confirmada: suma);

        Assert.Null(_repositorio.UltimaSuma?.Costo);
        Assert.Equal(
            (300, 310, (decimal?)0.3m),
            (_repositorio.UltimoMovimiento!.Unidades, _repositorio.UltimoMovimiento.StockResultante,
                _repositorio.UltimoMovimiento.CostoUnitario));
    }

    [Theory]
    [InlineData(4, -6)]
    [InlineData(0, -10)]
    [InlineData(15, 5)]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-001")]
    public void CorregirLasExistenciasDejaUnAjusteConElCostoQueQueda(int stock, int unidades)
    {
        Actualizar(stock, pagado: 5m, compradas: 10);

        var ajuste = _repositorio.UltimoMovimiento!;
        Assert.Equal(
            (TipoMovimientoLote.Ajuste, unidades, stock, (decimal?)0.5m),
            (ajuste.Tipo, ajuste.Unidades, ajuste.StockResultante, ajuste.CostoUnitario));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-001")]
    public void ActualizarSinCambiarLasExistenciasNoDejaMovimiento()
    {
        Actualizar(stock: 10);

        Assert.NotNull(_repositorio.UltimaActualizacion);
        Assert.Null(_repositorio.UltimoMovimiento);
    }

    /// <summary>Mientras la ficha estaba abierta otra computadora vendió: guardar pisaría esa venta.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-012")]
    public void SiElStockCambioDesdeQueSeAbrioNoSeActualizaNiSeDaDeBaja()
    {
        _repositorio.RemesaAlReservar = Remesa(stock: 7);

        foreach (var accion in new Action[] { () => Actualizar(stock: 12), () => DarDeBaja(MotivoBaja.Deterioro) })
        {
            Assert.Equal(MensajesLotes.RemesaCambiada, Assert.Throws<ReglaDeNegocioException>(accion).Message);
        }

        Assert.Null(_repositorio.UltimaActualizacion);
        Assert.Null(_repositorio.UltimaBaja);
    }

    // =============================
    // Baja con motivo
    // =============================

    [Theory]
    [InlineData(EstadoLote.Disponible, EstadoLote.Agotado)]
    [InlineData(EstadoLote.BloqueadoPorDevolucion, EstadoLote.BloqueadoPorDevolucion)]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-002")]
    public void LaBajaDejaLaRemesaSinExistenciasConElMotivoYElDetalle(EstadoLote antes, EstadoLote despues)
    {
        _repositorio.RemesaActual = Remesa(estado: antes);

        DarDeBaja(MotivoBaja.Otro, "  Se mojó la caja  ");

        Assert.Equal((10, despues), _repositorio.UltimaBaja);
        var baja = _repositorio.UltimoMovimiento!;
        Assert.Equal(
            (TipoMovimientoLote.Baja, -10, 0, (MotivoBaja?)MotivoBaja.Otro, "Se mojó la caja"),
            (baja.Tipo, baja.Unidades, baja.StockResultante, baja.Motivo, baja.Detalle));
    }

    [Theory]
    [InlineData(null, "algo", MensajesLotes.MotivoObligatorio)]
    [InlineData(MotivoBaja.Otro, null, MensajesLotes.DetalleObligatorio)]
    [InlineData(MotivoBaja.Otro, "   ", MensajesLotes.DetalleObligatorio)]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-001")]
    public void LaBajaExigeElMotivoYElDetalleSiEsOtro(MotivoBaja? motivo, string? detalle, string mensaje)
    {
        Assert.False(ReglaBajaRemesa.EstaCompleta(motivo, detalle));
        Assert.Equal(mensaje, Assert.Throws<ReglaDeNegocioException>(() => DarDeBaja(motivo, detalle)).Message);
        Assert.Null(_repositorio.UltimaBaja);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-001")]
    public void ElDetalleAdmiteDoscientosCaracteresYEnBlancoNoSeGuarda()
    {
        Assert.Equal(
            MensajesLotes.DetalleLargo,
            Assert.Throws<ReglaDeNegocioException>(() => DarDeBaja(MotivoBaja.Vencimiento, new string('x', 201))).Message);

        DarDeBaja(MotivoBaja.Vencimiento, new string('x', 200));
        Assert.Equal(200, _repositorio.UltimoMovimiento?.Detalle?.Length);

        DarDeBaja(MotivoBaja.Vencimiento, "  ");
        Assert.Null(_repositorio.UltimoMovimiento?.Detalle);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-003")]
    public void UnaRemesaSinExistenciasNoSeDaDeBaja()
    {
        _repositorio.RemesaActual = Remesa(EstadoLote.Agotado, 0);

        Assert.Equal(
            MensajesLotes.SinExistencias, Assert.Throws<ReglaDeNegocioException>(() => Servicio().VerificarBaja(10)).Message);
        Assert.Throws<ReglaDeNegocioException>(() => DarDeBaja(MotivoBaja.Deterioro));
        Assert.Null(_repositorio.UltimaBaja);
    }

    // =============================
    // Pestaña «Historial»
    // =============================

    [Fact]
    [Trait("Especificacion", "ESP-0057")]
    [Trait("Tecnica", "T-002")]
    public async Task ElHistorialMuestraLosMovimientosDeLaRemesaSeleccionadaAlAbrirLaPestana()
    {
        var hora = new DateTime(2026, 11, 25, 9, 30, 0);
        _repositorio.Historial.Add(new(
            TipoMovimientoLote.Baja, -8, 0, null, hora, 1, MotivoBaja.RetiroSanitario, "Alerta 12"));
        _repositorio.Historial.Add(new(TipoMovimientoLote.Restitucion, 2, 8, 0.275m, hora, 2));
        var historial = new HistorialRemesaViewModel(Servicio());

        historial.Abierto = true;
        await historial.Lectura;
        Assert.Empty(historial.Movimientos);
        Assert.StartsWith("Seleccione una remesa", historial.Titulo, StringComparison.Ordinal);

        historial.Abierto = false;
        historial.Mostrar(Remesa());
        await historial.Lectura;
        Assert.Empty(historial.Movimientos);

        historial.Abierto = true;
        await historial.Lectura;

        Assert.Equal("Paracetamol 500 mg — PAR-001 · Marca Sur", historial.Titulo);
        Assert.Equal(2, historial.Movimientos.Count);
        var baja = historial.Movimientos[0];
        Assert.Equal(
            ("Baja", "-8", "0", "", "Retiro sanitario: Alerta 12", "admin_prueba"),
            (baja.Movimiento, baja.Unidades, baja.Quedan, baja.Costo, baja.Motivo, baja.Usuario));
        var restitucion = historial.Movimientos[1];
        Assert.Equal(
            ("Restitución", "+2", "8", "", "tecnico_prueba"),
            (restitucion.Movimiento, restitucion.Unidades, restitucion.Quedan, restitucion.Motivo, restitucion.Usuario));
        Assert.Contains("0.275", restitucion.Costo, StringComparison.Ordinal);

        historial.Mostrar(null);
        await historial.Lectura;
        Assert.Empty(historial.Movimientos);
    }

    /// <summary>Si la remesa cambió, se avisa y la tabla se vuelve a leer: al seleccionarla otra vez se ve lo que tiene.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-012")]
    public async Task SiLaRemesaCambioLaPantallaAvisaYVuelveAConsultar()
    {
        var mensajes = new MensajeServicioFalso();
        var vistaModelo = new LotesViewModel(Servicio(), mensajes, new SesionSimulada());
        await vistaModelo.InicializarCommand.ExecuteAsync();
        vistaModelo.RemesaSeleccionada = vistaModelo.Remesas[0];
        _repositorio.RemesaAlReservar = Remesa(stock: 7);
        var consultas = _repositorio.Consultas;

        await vistaModelo.EliminarCommand.ExecuteAsync();

        Assert.Equal(MensajesLotes.RemesaCambiada, Assert.Single(mensajes.Advertencias).Mensaje);
        Assert.Empty(mensajes.Exitos);
        Assert.True(_repositorio.Consultas > consultas);
    }

    private LotesServicio Servicio() => new(
        _repositorio,
        new LotesServicioPruebas.InventarioFalso(),
        new LotesServicioPruebas.ProveedoresFalso(),
        new UsuariosSimulado(),
        new SesionSimulada(),
        new RelojFijo(Hoy));

    private ResultadoAltaRemesa Crear(decimal? pagado = null, int? compradas = null, SumaRemesa? confirmada = null) =>
        Servicio().Crear(
            1, 1, "PAR-001", Hoy.AddMonths(6), 300, Hoy, TipoMedicamento.Generico, "Marca Sur", null, Precios, pagado,
            compradas, confirmada);

    private void Actualizar(int stock, decimal? pagado = null, int? compradas = null) =>
        Servicio().Actualizar(
            10, 10, 1, "PAR-001", Hoy.AddMonths(6), stock, TipoMedicamento.Generico, "Marca Sur", null, Precios, pagado,
            compradas);

    private void DarDeBaja(MotivoBaja? motivo, string? detalle = null) => Servicio().DarDeBaja(10, 10, motivo, detalle);

    private static RemesaConsulta Remesa(EstadoLote estado = EstadoLote.Disponible, int stock = 10) => new()
    {
        IdLote = 10,
        IdProducto = 1,
        NombreMedicamento = "Paracetamol 500 mg",
        NumeroLote = "PAR-001",
        FechaVencimiento = Hoy.AddMonths(6),
        StockActual = stock,
        Estado = estado,
        FechaIngreso = Hoy.AddMonths(-2),
        IdProveedor = 1,
        Tipo = TipoMedicamento.Generico,
        Marca = "Marca Sur",
        Precios = Precios,
    };
}
