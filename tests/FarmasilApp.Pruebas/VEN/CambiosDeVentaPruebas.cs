using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.PAG;
using FarmasilApp.Modelo.RES;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;

namespace FarmasilApp.Pruebas.VEN;

/// <summary>
/// Actualización (ESP-0003, DEC-118) y eliminación (ESP-0004) de una venta registrada, con los datos de
/// database/002_datos_prueba.sql. La venta 7 tiene 2 unidades de la remesa 1 (vendible), 1 de la remesa 3 (vencida) y 1 de
/// la remesa 4 (medicamento con restricción bloqueante), con precios distintos de los vigentes.
/// </summary>
[Trait("Tecnica", "T-006")]
public class CambiosDeVentaPruebas
{
    private const int IdVenta = 7;
    private const decimal PrecioParacetamol = 2.00m;
    private const decimal PrecioIbuprofeno = 3.80m;
    private const decimal PrecioAmoxicilina = 6.00m;
    private const decimal PrecioVigenteParacetamol = 2.50m;

    private static readonly DateOnly Hoy = new(2026, 11, 14);
    private static readonly DateTime FechaVenta = new(2026, 11, 10, 9, 30, 0);
    private static readonly MetodoPagoDto Efectivo = new() { IdMetodoPago = 1, Nombre = "Efectivo" };
    private static readonly MetodoPagoDto Yape = new() { IdMetodoPago = 2, Nombre = "Yape" };

    private readonly RepositorioVentasFalso _repositorio = new();
    private readonly LotesVentaFalso _lotes = new(new RelojFijo(Hoy));

    public CambiosDeVentaPruebas()
    {
        _repositorio.Guardar(
            IdVenta, FechaVenta, (1, 2, PrecioParacetamol), (3, 1, PrecioIbuprofeno), (4, 1, PrecioAmoxicilina));
    }

    private VentaServicio Servicio(Rol rol = Rol.Administrador) => new(
        _repositorio, _lotes, new RestriccionesSimulado(), new PagosSimulado(), new UsuariosSimulado(),
        new SesionSimulada(rol), new RelojFijo(Hoy));

    private (VentaServicio Servicio, VentaEnEdicion Edicion, CarritoVenta Carrito) Editar(int idVenta = IdVenta)
    {
        var servicio = Servicio();
        var edicion = servicio.IniciarActualizacion(idVenta);
        var carrito = new CarritoVenta();
        carrito.Cargar(edicion.Lineas);
        return (servicio, edicion, carrito);
    }

    private static RemesaVendibleDto Remesa(VentaServicio servicio, VentaEnEdicion edicion, int idProducto, int idLote) =>
        servicio.RemesasParaActualizar(idProducto, edicion).Single(r => r.IdLote == idLote);

    private static VentaDto Mostrada(VentaServicio servicio) =>
        servicio.ConsultarVentas(DateOnly.FromDateTime(FechaVenta), null).Single();

    private static string Rechazo(Action accion) => Assert.Throws<ReglaDeNegocioException>(accion).Message;

    private VentaGuardada Guardada(int idVenta = IdVenta) => _repositorio.Guardadas.Single(v => v.IdVenta == idVenta);

    // =============================
    // Cargar la venta
    // =============================

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public void CargarLaVentaTraeSusLineasConElPrecioCobrado()
    {
        var edicion = Servicio().IniciarActualizacion(IdVenta);

        Assert.Equal((IdVenta, FechaVenta, 1), (edicion.IdVenta, edicion.FechaHora, edicion.IdMetodoPago));
        Assert.Equal(new[] { (1, 1, 2, PrecioParacetamol), (3, 2, 1, PrecioIbuprofeno), (4, 3, 1, PrecioAmoxicilina) },
            edicion.Lineas.Select(l => (l.IdLote, l.IdProducto, l.Cantidad, l.PrecioUnitario)));
        Assert.Equal("Paracetamol 500 mg", edicion.Lineas[0].NombreMedicamento);
        Assert.Equal("PAR-001", edicion.Lineas[0].NumeroLote);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public void ConUnComprobanteEmitidoNoSeCargaYConUnoAnuladoSi()
    {
        _repositorio.ComprobantesPorVenta[IdVenta] = ComprobantesDeVenta.Emitido;
        Assert.Equal(
            "La venta tiene una nota de venta vigente. Anule la nota antes de modificar la venta",
            Rechazo(() => Servicio().IniciarActualizacion(IdVenta)));

        _repositorio.ComprobantesPorVenta[IdVenta] = ComprobantesDeVenta.SoloAnulados;
        Assert.Equal(IdVenta, Servicio().IniciarActualizacion(IdVenta).IdVenta);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public void UnaVentaQueYaNoExisteNoSeCarga()
    {
        Assert.Equal(MensajesVentas.VentaCambiada, Rechazo(() => Servicio().IniciarActualizacion(99)));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    [Trait("Especificacion", "ESP-0004")]
    public void ElTecnicoNoActualizaNiElimina()
    {
        var (_, edicion, carrito) = Editar();
        var venta = Mostrada(Servicio());
        var tecnico = Servicio(Rol.Tecnico);

        Assert.Throws<AccesoDenegadoException>(() => tecnico.IniciarActualizacion(IdVenta));
        Assert.Throws<AccesoDenegadoException>(() => tecnico.ActualizarVenta(edicion, carrito, Efectivo));
        Assert.Throws<AccesoDenegadoException>(() => tecnico.VerificarEliminacion(IdVenta));
        Assert.Throws<AccesoDenegadoException>(() => tecnico.EliminarVenta(venta));
        Assert.Equal(0, _repositorio.Transacciones);
    }

    // =============================
    // Lo que se ofrece al editar (DEC-118)
    // =============================

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public void ElCatalogoIncluyeLosMedicamentosDeLaVentaConElPrecioVigenteYSusUnidades()
    {
        var (servicio, edicion, _) = Editar();

        Assert.Equal(
            new[] { (1, 2.50m, 22), (2, 4.00m, 1), (3, 6.50m, 13) },
            servicio.MedicamentosParaActualizar(edicion).Select(m => (m.IdProducto, m.PrecioUnidad, m.StockVendible)));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public void LasRemesasDeLaVentaSeOfrecenConSuStockMasLoQueYaTenian()
    {
        var (servicio, edicion, _) = Editar();

        var vendible = Assert.Single(servicio.RemesasParaActualizar(1, edicion));
        var vencida = Assert.Single(servicio.RemesasParaActualizar(2, edicion));

        Assert.Equal((1, 22, PrecioParacetamol), (vendible.IdLote, vendible.StockActual, vendible.Unidad().Precio));
        // La vencida tiene 8 unidades en el almacén, pero solo se ofrece la que ya se había vendido.
        Assert.Equal((3, 1, PrecioIbuprofeno), (vencida.IdLote, vencida.StockActual, vencida.Unidad().Precio));
        Assert.Equal("IBU-VENC-001", vencida.NumeroLote);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public void ElMetodoDePagoOriginalSeOfreceAunqueEsteInactivo()
    {
        var servicio = Servicio();
        Assert.Equal(new[] { 1, 2 }, servicio.MetodosPagoParaActualizar(servicio.IniciarActualizacion(IdVenta)).Select(m => m.IdMetodoPago));

        _repositorio.Guardadas[0] = Guardada() with { IdMetodoPago = 9 };

        var metodos = servicio.MetodosPagoParaActualizar(servicio.IniciarActualizacion(IdVenta));
        Assert.Equal(new[] { 1, 2, 9 }, metodos.Select(m => m.IdMetodoPago));
        Assert.Equal("Método actual (inactivo)", metodos[^1].Nombre);
    }

    // =============================
    // Agregar líneas al editar (DEC-118)
    // =============================

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public void UnaRemesaDeLaVentaQuitadaYVueltaAAgregarConservaSuPrecio()
    {
        var (servicio, edicion, carrito) = Editar();
        carrito.Quitar(1);

        var avisos = servicio.AgregarLinea(carrito, Remesa(servicio, edicion, 1, 1), 3, edicion);

        var linea = carrito.Lineas.Single(l => l.IdLote == 1);
        Assert.Equal((3, PrecioParacetamol), (linea.Cantidad, linea.PrecioUnitario));
        Assert.Equal("Consultar dosis recomendada antes de la venta.", Assert.Single(avisos));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public void UnaRemesaQueYaFiguraSeAcumulaEnSuLinea()
    {
        var (servicio, edicion, carrito) = Editar();

        servicio.AgregarLinea(carrito, Remesa(servicio, edicion, 1, 1), 3, edicion);

        Assert.Equal(3, carrito.Lineas.Count);
        Assert.Equal(5, carrito.UnidadesDe(1));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public void OtraRemesaDelMismoMedicamentoTomaElPrecioQueTeniaEnLaVenta()
    {
        // La remesa 2 es del mismo medicamento que la 1: es la corrección de lote de DEC-109.
        _repositorio.Guardar(8, FechaVenta, (2, 4, 1.90m));
        var (servicio, edicion, carrito) = Editar(8);
        carrito.Quitar(2);

        servicio.AgregarLinea(carrito, Remesa(servicio, edicion, 1, 1), 4, edicion);

        Assert.Equal((1, 1.90m), (carrito.Lineas[0].IdLote, carrito.Lineas[0].PrecioUnitario));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public void UnMedicamentoNuevoTomaElPrecioVigente()
    {
        _repositorio.Guardar(8, FechaVenta, (3, 1, PrecioIbuprofeno));
        var (servicio, edicion, carrito) = Editar(8);

        servicio.AgregarLinea(carrito, Remesa(servicio, edicion, 1, 1), 1, edicion);

        Assert.Equal(PrecioVigenteParacetamol, carrito.Lineas[1].PrecioUnitario);
    }

    [Theory]
    [InlineData(3, 2, "La remesa está vencida y no puede venderse")]
    [InlineData(2, 1, "La remesa tiene una alerta activa y no puede venderse")]
    [Trait("Especificacion", "ESP-0003")]
    public void UnaRemesaNoVendibleSeCorrigeHastaSuCantidadOriginalYNoMas(int idLote, int idProducto, string motivo)
    {
        _repositorio.Guardar(8, FechaVenta, (idLote, 3, 1m));
        var (servicio, edicion, carrito) = Editar(8);
        carrito.Quitar(idLote);
        var remesa = Remesa(servicio, edicion, idProducto, idLote);

        servicio.AgregarLinea(carrito, remesa, 3, edicion);
        Assert.Equal(3, carrito.UnidadesDe(idLote));

        Assert.Equal(motivo, Rechazo(() => servicio.AgregarLinea(carrito, remesa, 1, edicion)));
        Assert.Equal(3, carrito.UnidadesDe(idLote));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public void UnMedicamentoDescontinuadoSeCorrigeHastaSuCantidadOriginalYNoMas()
    {
        // ILotes deja de ofrecerlo aunque su remesa siga disponible y vigente.
        _lotes.NoVendibles.Add(1);
        var (servicio, edicion, carrito) = Editar();
        carrito.Quitar(1);
        var remesa = Remesa(servicio, edicion, 1, 1);

        servicio.AgregarLinea(carrito, remesa, 2, edicion);

        Assert.Equal(
            "El medicamento está descontinuado",
            Rechazo(() => servicio.AgregarLinea(carrito, remesa, 1, edicion)));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    [Trait("Tecnica", "T-004")]
    public void LoDisponibleEsElStockMasLaCantidadOriginal()
    {
        var (servicio, edicion, carrito) = Editar();
        var remesa = Remesa(servicio, edicion, 1, 1);

        servicio.AgregarLinea(carrito, remesa, 20, edicion);
        Assert.Equal(22, carrito.UnidadesDe(1));

        Assert.Equal(
            string.Format(MensajesVentas.StockInsuficiente, 22),
            Rechazo(() => servicio.AgregarLinea(carrito, remesa, 1, edicion)));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    [Trait("Decision", "DEC-131")]
    public void LaRestriccionBloqueanteSoloSeConfirmaAlAumentarElMedicamento()
    {
        var (servicio, edicion, carrito) = Editar();
        var remesa = Remesa(servicio, edicion, 3, 4);
        carrito.Quitar(4);

        Assert.Empty(servicio.RestriccionesPorConfirmar(carrito, remesa, 1, edicion));
        servicio.AgregarLinea(carrito, remesa, 1, edicion);

        Assert.Equal(2, Assert.Single(servicio.RestriccionesPorConfirmar(carrito, remesa, 1, edicion)).IdRestriccion);
        Assert.Equal(
            MensajesVentas.RestriccionNueva("Amoxicilina 500 mg"),
            Rechazo(() => servicio.AgregarLinea(carrito, remesa, 1, edicion)));
        Assert.Equal(1, carrito.UnidadesDe(4));

        servicio.AgregarLinea(carrito, remesa, 1, edicion, new[] { 2 });
        servicio.ActualizarVenta(edicion, carrito, Efectivo);
        Assert.Equal(2, Guardada().Lineas.Single(linea => linea.IdLote == 4).Cantidad);
    }

    // =============================
    // Guardar los cambios
    // =============================

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public void GuardarAjustaCadaRemesaPorLaDiferenciaYConservaFechaYUsuario()
    {
        var (servicio, edicion, carrito) = Editar();
        servicio.AgregarLinea(carrito, Remesa(servicio, edicion, 1, 1), 3, edicion);
        carrito.Quitar(3);

        servicio.ActualizarVenta(edicion, carrito, Yape);

        Assert.Equal((1, 3), Assert.Single(_lotes.Descuentos));
        Assert.Equal((3, 1), Assert.Single(_lotes.Restituciones));
        Assert.Equal(
            new[] { (TipoMovimientoLote.Restitucion, 1), (TipoMovimientoLote.Venta, 1) },
            _lotes.Movimientos.OrderByDescending(movimiento => movimiento.Tipo));
        var venta = Guardada();
        Assert.Equal((FechaVenta, 2, 2), (venta.FechaHora, venta.IdUsuario, venta.IdMetodoPago));
        Assert.Equal(5 * PrecioParacetamol + PrecioAmoxicilina, venta.MontoTotal);
        Assert.Equal(
            new[] { new LineaGuardada(1, Presentacion.Unidad, 1, 5, PrecioParacetamol), new LineaGuardada(4, Presentacion.Unidad, 1, 1, PrecioAmoxicilina) }, venta.Lineas);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public void ReducirUnaCantidadRestituyeSoloLaDiferencia()
    {
        var (servicio, edicion, carrito) = Editar();
        carrito.Quitar(1);
        servicio.AgregarLinea(carrito, Remesa(servicio, edicion, 1, 1), 1, edicion);

        servicio.ActualizarVenta(edicion, carrito, Efectivo);

        Assert.Equal((1, 1), Assert.Single(_lotes.Restituciones));
        Assert.Empty(_lotes.Descuentos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public void GuardarSinDetalleOSinMetodoDePagoSeRechaza()
    {
        var (servicio, edicion, carrito) = Editar();

        Assert.Equal(MensajesVentas.SinMetodoPago, Rechazo(() => servicio.ActualizarVenta(edicion, carrito, null)));

        carrito.Vaciar();
        Assert.Equal(MensajesVentas.SinDetalleActualizacion, Rechazo(() => servicio.ActualizarVenta(edicion, carrito, Efectivo)));
        Assert.Equal(0, _repositorio.Transacciones);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public void ElMetodoInactivoSeConservaPeroNoSePuedeElegirOtroInactivo()
    {
        _repositorio.Guardadas[0] = Guardada() with { IdMetodoPago = 9 };
        var (servicio, edicion, carrito) = Editar();

        Assert.Equal(
            MensajesVentas.MetodoPagoInactivo,
            Rechazo(() => servicio.ActualizarVenta(edicion, carrito, new MetodoPagoDto { IdMetodoPago = 8, Nombre = "Otro" })));

        servicio.ActualizarVenta(edicion, carrito, servicio.MetodosPagoParaActualizar(edicion)[^1]);
        Assert.Equal(9, Guardada().IdMetodoPago);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public void AlGuardarSoloSeVerificaLoQueSuperaALaVentaOriginal()
    {
        var (servicio, edicion, carrito) = Editar();
        servicio.AgregarLinea(carrito, Remesa(servicio, edicion, 1, 1), 3, edicion);

        // Después de agregar la línea, otra venta deja solo 2 de las 3 unidades adicionales.
        _lotes.StockVigente[1] = 2;
        Assert.Equal(
            MensajesVentas.RemesaYaNoDisponible("PAR-001"), Rechazo(() => servicio.ActualizarVenta(edicion, carrito, Efectivo)));
        Assert.Equal(0, _repositorio.Transacciones);

        // Con las cantidades originales no importa que ninguna remesa siga siendo vendible.
        carrito.Cargar(edicion.Lineas);
        _lotes.NoVendibles.UnionWith(new[] { 1, 4 });
        servicio.ActualizarVenta(edicion, carrito, Yape);
        Assert.Equal(2, Guardada().IdMetodoPago);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    [Trait("Decision", "DEC-131")]
    public void AlGuardarSeRechazaUnaBloqueanteSinConfirmar()
    {
        var (servicio, edicion, carrito) = Editar();

        // La línea entró antes de que existiera la restricción.
        carrito.Agregar(Remesa(servicio, edicion, 3, 4), 1);

        Assert.Equal(
            MensajesVentas.RestriccionSinConfirmar("Amoxicilina 500 mg"),
            Rechazo(() => servicio.ActualizarVenta(edicion, carrito, Efectivo)));
        Assert.Equal(0, _repositorio.Transacciones);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    [Trait("Tecnica", "T-012")]
    public void SiSeEmiteUnComprobanteMientrasSeEditaNoSeGuarda()
    {
        var (servicio, edicion, carrito) = Editar();
        carrito.Quitar(3);
        var antes = Guardada();
        _repositorio.AlAbrirTransaccion = () => _repositorio.ComprobantesPorVenta[IdVenta] = ComprobantesDeVenta.Emitido;

        Assert.Equal(MensajesVentas.ComprobanteEmitido, Rechazo(() => servicio.ActualizarVenta(edicion, carrito, Efectivo)));

        Assert.Same(antes, Guardada());
        Assert.Empty(_lotes.Restituciones);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [Trait("Especificacion", "ESP-0003")]
    [Trait("Tecnica", "T-012")]
    public void SiLaVentaCambioOSeEliminoMientrasSeEditabaNoSeGuarda(bool eliminada)
    {
        var (servicio, edicion, carrito) = Editar();
        carrito.Quitar(3);
        _repositorio.AlAbrirTransaccion = () => CambiarVenta(eliminada);

        Assert.Equal(MensajesVentas.VentaCambiada, Rechazo(() => servicio.ActualizarVenta(edicion, carrito, Efectivo)));
        Assert.Empty(_lotes.Restituciones);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    [Trait("Tecnica", "T-012")]
    public void SiElStockNoAlcanzaDentroDeLaTransaccionSeRevierteTodo()
    {
        var (servicio, edicion, carrito) = Editar();
        servicio.AgregarLinea(carrito, Remesa(servicio, edicion, 1, 1), 3, edicion);
        var antes = Guardada();
        _lotes.FallaStockEn = 1;

        Assert.Equal(
            MensajesVentas.RemesaYaNoDisponible("PAR-001"), Rechazo(() => servicio.ActualizarVenta(edicion, carrito, Efectivo)));

        Assert.Same(antes, Guardada());
        Assert.Equal(1, _repositorio.Revertidas);
    }

    // =============================
    // Eliminar (ESP-0004)
    // =============================

    [Fact]
    [Trait("Especificacion", "ESP-0004")]
    public void EliminarRestituyeCadaRemesaYQuitaLaVenta()
    {
        var servicio = Servicio();
        var venta = Mostrada(servicio);

        servicio.VerificarEliminacion(IdVenta);
        servicio.EliminarVenta(venta);

        Assert.Equal(new[] { (1, 2), (3, 1), (4, 1) }, _lotes.Restituciones);
        Assert.All(_lotes.Movimientos, movimiento => Assert.Equal((TipoMovimientoLote.Restitucion, 1), movimiento));
        Assert.Empty(_repositorio.Guardadas);
    }

    [Theory]
    [InlineData(ComprobantesDeVenta.Emitido)]
    [InlineData(ComprobantesDeVenta.SoloAnulados)]
    [Trait("Especificacion", "ESP-0004")]
    public void ConCualquierComprobanteNoSeElimina(ComprobantesDeVenta comprobantes)
    {
        const string motivo = "La venta tiene una nota de venta asociada, vigente o anulada, y no puede eliminarse. "
            + "Si requiere corrección, anule la nota y actualice la venta";
        var servicio = Servicio();
        var venta = Mostrada(servicio);

        // El comprobante aparece después de la comprobación previa: decide la transacción.
        servicio.VerificarEliminacion(IdVenta);
        _repositorio.ComprobantesPorVenta[IdVenta] = comprobantes;

        Assert.Equal(motivo, Rechazo(() => servicio.EliminarVenta(venta)));
        Assert.Equal(motivo, Rechazo(() => servicio.VerificarEliminacion(IdVenta)));
        Assert.Single(_repositorio.Guardadas);
        Assert.Empty(_lotes.Restituciones);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [Trait("Especificacion", "ESP-0004")]
    [Trait("Tecnica", "T-012")]
    public void SiLaVentaCambioDesdeQueSeMostroNoSeElimina(bool eliminada)
    {
        var servicio = Servicio();
        var venta = Mostrada(servicio);
        CambiarVenta(eliminada);

        Assert.Equal(MensajesVentas.VentaCambiada, Rechazo(() => servicio.EliminarVenta(venta)));
        Assert.Empty(_lotes.Restituciones);
    }

    private void CambiarVenta(bool eliminada)
    {
        if (eliminada)
        {
            _repositorio.Guardadas.Clear();
        }
        else
        {
            _repositorio.Guardadas[0] = Guardada() with { Lineas = Guardada().Lineas.Skip(1).ToArray() };
        }
    }
}
