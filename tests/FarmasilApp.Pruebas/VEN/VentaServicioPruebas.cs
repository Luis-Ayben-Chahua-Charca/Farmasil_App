using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.PAG;
using FarmasilApp.Modelo.RES;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;

namespace FarmasilApp.Pruebas.VEN;

/// <summary>
/// ESP-0001 contra los contratos simulados (plan, sección 10), con los datos de database/002_datos_prueba.sql: remesa 1
/// PAR-001 vendible con 20 unidades, remesa 2 bloqueada, remesa 3 vencida, remesa 4 AMO-PROX-001 de un producto con
/// restricción bloqueante y remesa 5 agotada. El producto 1 tiene una restricción informativa.
/// </summary>
[Trait("Especificacion", "ESP-0001")]
[Trait("Tecnica", "T-002")]
public class VentaServicioPruebas
{
    private static readonly DateOnly Hoy = new(2026, 11, 14);

    private static VentaServicio CrearServicio(Rol rol = Rol.Administrador)
    {
        var reloj = new RelojFijo(Hoy);
        return new VentaServicio(
            new RepositorioVentasFalso(), new LotesSimulado(reloj), new RestriccionesSimulado(), new PagosSimulado(), new UsuariosSimulado(), new SesionSimulada(rol), reloj);
    }

    private static RemesaVendibleDto RemesaDe(int idLote, int idProducto, decimal precio = 2.50m) => new()
    {
        IdLote = idLote,
        IdProducto = idProducto,
        NombreMedicamento = $"Medicamento {idProducto}",
        NumeroLote = $"LOTE-{idLote}",
        Presentaciones = new PreciosRemesa(precio).Presentaciones(),
        FechaVencimiento = Hoy.AddMonths(6),
        StockActual = 20,
    };

    [Fact]
    public void ElCatalogoListaSoloLosMedicamentosVendibles()
    {
        var medicamentos = CrearServicio().MedicamentosVendibles();

        // Ibuprofeno (remesa vencida), Loratadina (agotada), Diclofenaco (bloqueada), Omeprazol (sin remesas) y el descontinuado no aparecen.
        Assert.Equal(new[] { 1, 3 }, medicamentos.Select(m => m.IdProducto));
    }

    [Fact]
    public void LaBusquedaFiltraPorNombreSinDistinguirMayusculas()
    {
        var medicamentos = CrearServicio().MedicamentosVendibles("  AMOXI ");

        Assert.Equal(3, Assert.Single(medicamentos).IdProducto);
    }

    [Fact]
    public void ElFiltroDeAccionTerapeuticaSeAplicaJuntoConLaBusqueda()
    {
        var servicio = CrearServicio();

        Assert.Equal(1, Assert.Single(servicio.MedicamentosVendibles(null, "Antipiretico")).IdProducto);
        Assert.Empty(servicio.MedicamentosVendibles("amoxi", "Antipiretico"));
    }

    /// <summary>DEC-136: un medicamento con varias acciones aparece al elegir cualquiera de ellas.</summary>
    [Theory]
    [InlineData("Analgesico")]
    [InlineData(" antipiretico ")]
    [Trait("Especificacion", "ESP-0001")]
    [Trait("Tecnica", "T-001")]
    public void ElFiltroEncuentraPorCualquieraDeSusAcciones(string accion) =>
        Assert.Equal(1, Assert.Single(CrearServicio().MedicamentosVendibles(null, accion)).IdProducto);

    [Fact]
    public void SinCriteriosNoFiltra()
    {
        Assert.Equal(2, CrearServicio().MedicamentosVendibles("  ", "").Count);
    }

    [Fact]
    public void LaRemesaFefoSugeridaEsLaDeVencimientoMasProximo()
    {
        var remesas = CrearServicio().RemesasSugeridas(1);

        // La remesa 2 (PAR-002) está bloqueada: solo la 1 es vendible.
        Assert.Equal(new[] { 1 }, remesas.Select(r => r.IdLote));
    }

    [Fact]
    public void UnMedicamentoSinRemesasVendiblesNoTieneSugerencia()
    {
        Assert.Empty(CrearServicio().RemesasSugeridas(6));
    }

    [Fact]
    public void LosMetodosDePagoSonLosActivosDeIPagos()
    {
        var metodos = CrearServicio().MetodosPagoActivos();

        Assert.Equal(new[] { "Efectivo", "Yape" }, metodos.Select(m => m.Nombre));
    }

    [Fact]
    public void AgregarUnaLineaValidaLaDejaEnElCarritoConElPrecioDelMedicamento()
    {
        var servicio = CrearServicio();
        var carrito = new CarritoVenta();
        var remesa = servicio.RemesasSugeridas(1).First();

        servicio.AgregarLinea(carrito, remesa, 4);

        var linea = Assert.Single(carrito.Lineas);
        Assert.Equal((1, 4, 2.50m), (linea.IdLote, linea.Cantidad, linea.PrecioUnitario));
        Assert.Equal(10.00m, carrito.MontoTotal);
    }

    [Fact]
    public void AgregarLaMismaRemesaAcumulaYValidaElStockConLaCantidadTotal()
    {
        var servicio = CrearServicio();
        var carrito = new CarritoVenta();
        var remesa = servicio.RemesasSugeridas(1).First();
        servicio.AgregarLinea(carrito, remesa, 15);

        // 15 + 6 = 21 supera las 20 unidades de la remesa, aunque 6 solo no las supere.
        var excepcion = Assert.Throws<ReglaDeNegocioException>(() => servicio.AgregarLinea(carrito, remesa, 6));

        Assert.Equal(string.Format(MensajesVentas.StockInsuficiente, 20), excepcion.Message);
        Assert.Equal(15, carrito.UnidadesDe(1));

        servicio.AgregarLinea(carrito, remesa, 5);
        Assert.Equal(20, Assert.Single(carrito.Lineas).Cantidad);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void UnaCantidadNoPositivaSeRechazaConSuMensaje(int cantidad)
    {
        var servicio = CrearServicio();
        var carrito = new CarritoVenta();

        var excepcion = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.AgregarLinea(carrito, servicio.RemesasSugeridas(1).First(), cantidad));

        Assert.Equal(MensajesVentas.CantidadInvalida, excepcion.Message);
        Assert.Empty(carrito.Lineas);
    }

    [Fact]
    public void SinRemesaElegidaSeRechaza()
    {
        var excepcion = Assert.Throws<ReglaDeNegocioException>(() => CrearServicio().AgregarLinea(new CarritoVenta(), null, 1));

        Assert.Equal(MensajesVentas.SinRemesa, excepcion.Message);
    }

    [Fact]
    public void UnaRemesaVencidaSeRechazaConElMensajeDeLaEspecificacion()
    {
        var carrito = new CarritoVenta();

        var excepcion = Assert.Throws<ReglaDeNegocioException>(() => CrearServicio().AgregarLinea(carrito, RemesaDe(3, 2), 1));

        Assert.Equal(MensajesVentas.RemesaVencida, excepcion.Message);
        Assert.Empty(carrito.Lineas);
    }

    [Fact]
    public void UnaRemesaBloqueadaPorAlertaSeRechazaConElMensajeDeLaEspecificacion()
    {
        var carrito = new CarritoVenta();

        var excepcion = Assert.Throws<ReglaDeNegocioException>(() => CrearServicio().AgregarLinea(carrito, RemesaDe(2, 1), 1));

        Assert.Equal(MensajesVentas.RemesaConAlerta, excepcion.Message);
        Assert.Empty(carrito.Lineas);
    }

    [Fact]
    public void UnaRemesaAgotadaSeRechazaPorStock()
    {
        var excepcion = Assert.Throws<ReglaDeNegocioException>(() => CrearServicio().AgregarLinea(new CarritoVenta(), RemesaDe(5, 4), 1));

        Assert.Equal(string.Format(MensajesVentas.StockInsuficiente, 0), excepcion.Message);
    }

    [Fact]
    public void UnaRemesaQueNoExisteSeRechaza()
    {
        var excepcion = Assert.Throws<ReglaDeNegocioException>(() => CrearServicio().AgregarLinea(new CarritoVenta(), RemesaDe(99, 1), 1));

        Assert.Equal(MensajesVentas.RemesaNoDisponible, excepcion.Message);
    }

    [Fact]
    [Trait("Decision", "DEC-131")]
    public void UnaBloqueanteConfirmadaAgregaLaLineaYPermiteRegistrar()
    {
        var servicio = CrearServicio();
        var carrito = new CarritoVenta();
        var remesa = servicio.RemesasSugeridas(3).First();

        var porConfirmar = servicio.RestriccionesPorConfirmar(carrito, remesa, 1);
        Assert.Equal(2, Assert.Single(porConfirmar).IdRestriccion);
        Assert.Empty(carrito.Lineas);

        servicio.AgregarLinea(carrito, remesa, 1, null, new[] { 2 });

        Assert.Single(carrito.Lineas);
        Assert.True(servicio.RegistrarVenta(carrito, servicio.MetodosPagoActivos()[0]) > 0);
    }

    [Fact]
    [Trait("Decision", "DEC-140")]
    public void UnaBloqueanteYaConfirmadaNoSeVuelveAPedirEnLaMismaVenta()
    {
        var servicio = CrearServicio();
        var carrito = new CarritoVenta();
        var remesa = servicio.RemesasSugeridas(3).First();
        servicio.AgregarLinea(carrito, remesa, 1, null, new[] { 2 });

        Assert.Empty(servicio.RestriccionesPorConfirmar(carrito, remesa, 1));
        servicio.AgregarLinea(carrito, remesa, 1);

        Assert.Equal(2, Assert.Single(carrito.Lineas).Cantidad);
        Assert.True(servicio.RegistrarVenta(carrito, servicio.MetodosPagoActivos()[0]) > 0);
    }

    [Fact]
    [Trait("Decision", "DEC-131")]
    public void AlRegistrarSeRechazaUnaBloqueanteSinConfirmarYElCarritoSeConserva()
    {
        var servicio = CrearServicio();
        var carrito = new CarritoVenta();
        // La línea está en el carrito sin confirmación, como si la restricción se hubiera activado después.
        carrito.Agregar(servicio.RemesasSugeridas(3).First(), 1);

        var excepcion = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.RegistrarVenta(carrito, servicio.MetodosPagoActivos()[0]));

        Assert.Equal(MensajesVentas.RestriccionSinConfirmar("Amoxicilina 500 mg"), excepcion.Message);
        Assert.Single(carrito.Lineas);
    }

    [Fact]
    [Trait("Decision", "DEC-131")]
    public void VaciarElCarritoOlvidaLasConfirmaciones()
    {
        var carrito = new CarritoVenta();
        carrito.Confirmar(new[] { 2 });
        Assert.True(carrito.EstaConfirmada(2));

        carrito.Vaciar();
        Assert.False(carrito.EstaConfirmada(2));

        // Cargar otra venta para corregirla tampoco hereda lo confirmado.
        carrito.Confirmar(new[] { 2 });
        carrito.Cargar(Array.Empty<LineaVenta>());
        Assert.False(carrito.EstaConfirmada(2));
    }

    [Fact]
    [Trait("Decision", "DEC-131")]
    public void UnaBloqueanteSinConfirmarNoAgregaLaLinea()
    {
        var servicio = CrearServicio();
        var carrito = new CarritoVenta();
        var remesa = servicio.RemesasSugeridas(3).First();

        var excepcion = Assert.Throws<ReglaDeNegocioException>(() => servicio.AgregarLinea(carrito, remesa, 1));

        Assert.Equal(MensajesVentas.RestriccionNueva("Amoxicilina 500 mg"), excepcion.Message);
        Assert.Empty(carrito.Lineas);
    }

    [Fact]
    public void UnaRestriccionInformativaAgregaLaLineaYDevuelveSuAviso()
    {
        var servicio = CrearServicio();
        var carrito = new CarritoVenta();

        var avisos = servicio.AgregarLinea(carrito, servicio.RemesasSugeridas(1).First(), 1);

        Assert.Equal(new[] { "Consultar dosis recomendada antes de la venta." }, avisos);
        Assert.Single(carrito.Lineas);
    }

    [Fact]
    public void SinRestriccionesNoHayAvisos()
    {
        var servicio = CrearServicio();
        var carrito = new CarritoVenta();
        var remesaSinRestricciones = RemesaDe(1, 2);

        // La remesa 1 está vendible; el producto 2 no tiene restricciones activas.
        var avisos = servicio.AgregarLinea(carrito, remesaSinRestricciones, 1);

        Assert.Empty(avisos);
    }

    [Fact]
    [Trait("Especificacion", "RNF-0006")]
    [Trait("Tecnica", "T-012")]
    public void LaVentaEsDeLosDosRolesPeroUnaSesionSinSesionSeRechaza()
    {
        foreach (var rol in new[] { Rol.Administrador, Rol.Tecnico })
        {
            Assert.NotEmpty(CrearServicio(rol).MedicamentosVendibles());
        }

        var reloj = new RelojFijo(Hoy);
        var sinSesion = new VentaServicio(
            new RepositorioVentasFalso(), new LotesSimulado(reloj), new RestriccionesSimulado(), new PagosSimulado(), new UsuariosSimulado(), new SinSesionFalsa(), reloj);
        Assert.Throws<AccesoDenegadoException>(() => sinSesion.MedicamentosVendibles());
        Assert.Throws<AccesoDenegadoException>(() => sinSesion.MetodosPagoActivos());
    }

    [Fact]
    public void LaFechaDeLaVentaEsLaDelSistema()
    {
        Assert.Equal(Hoy, DateOnly.FromDateTime(CrearServicio().FechaHoraSistema()));
    }

    [Fact]
    public void ElConstructorRechazaDependenciasNulas()
    {
        var reloj = new RelojFijo(Hoy);
        var lotes = new LotesSimulado(reloj);
        var repositorio = new RepositorioVentasFalso();

        Assert.Throws<ArgumentNullException>(() => new VentaServicio(null!, lotes, new RestriccionesSimulado(), new PagosSimulado(), new UsuariosSimulado(), new SesionSimulada(), reloj));
        Assert.Throws<ArgumentNullException>(() => new VentaServicio(repositorio, null!, new RestriccionesSimulado(), new PagosSimulado(), new UsuariosSimulado(), new SesionSimulada(), reloj));
        Assert.Throws<ArgumentNullException>(() => new VentaServicio(repositorio, lotes, null!, new PagosSimulado(), new UsuariosSimulado(), new SesionSimulada(), reloj));
        Assert.Throws<ArgumentNullException>(() => new VentaServicio(repositorio, lotes, new RestriccionesSimulado(), null!, new UsuariosSimulado(), new SesionSimulada(), reloj));
        Assert.Throws<ArgumentNullException>(() => new VentaServicio(repositorio, lotes, new RestriccionesSimulado(), new PagosSimulado(), null!, new SesionSimulada(), reloj));
        Assert.Throws<ArgumentNullException>(() => new VentaServicio(repositorio, lotes, new RestriccionesSimulado(), new PagosSimulado(), new UsuariosSimulado(), null!, reloj));
        Assert.Throws<ArgumentNullException>(() => new VentaServicio(repositorio, lotes, new RestriccionesSimulado(), new PagosSimulado(), new UsuariosSimulado(), new SesionSimulada(), null!));
    }

    // ---- Registro de la venta (ESP-0001, VP-01, DEC-108) ----

    private static readonly MetodoPagoDto Efectivo = new() { IdMetodoPago = 1, Nombre = "Efectivo" };

    private static (VentaServicio Servicio, RepositorioVentasFalso Repositorio, LotesVentaFalso Lotes) CrearParaRegistrar(
        Rol rol = Rol.Tecnico)
    {
        var reloj = new RelojFijo(Hoy);
        var repositorio = new RepositorioVentasFalso();
        var lotes = new LotesVentaFalso(reloj);
        var servicio = new VentaServicio(
            repositorio, lotes, new RestriccionesSimulado(), new PagosSimulado(), new UsuariosSimulado(), new SesionSimulada(rol), reloj);
        return (servicio, repositorio, lotes);
    }

    // Remesa 1 (Paracetamol, PAR-001) y la remesa vendible de Amoxicilina, tal como las devuelve Lotes, con la restricción
    // 'Bloqueante' de la Amoxicilina ya confirmada.
    private static CarritoVenta CarritoConDosRemesas(LotesVentaFalso lotes)
    {
        var carrito = new CarritoVenta();
        carrito.Agregar(lotes.SugerirFefo(3).First(), 2);
        carrito.Agregar(lotes.SugerirFefo(1).First(), 3);
        carrito.Confirmar(new[] { 2 });
        lotes.ProductosConsultados.Clear();
        return carrito;
    }

    [Fact]
    [Trait("Tecnica", "T-006")]
    public void UnaVentaValidaGrabaCabeceraYDetalleYDescuentaCadaRemesaEnOrdenDeIdentificador()
    {
        var (servicio, repositorio, lotes) = CrearParaRegistrar();
        var carrito = CarritoConDosRemesas(lotes);

        var idVenta = servicio.RegistrarVenta(carrito, Efectivo);

        var (idConfirmado, venta) = Assert.Single(repositorio.Confirmadas);
        Assert.Equal(idConfirmado, idVenta);
        Assert.Equal(Hoy, DateOnly.FromDateTime(venta.FechaHora));
        Assert.Equal(carrito.MontoTotal, venta.MontoTotal);
        Assert.Equal(1, venta.IdMetodoPago);
        Assert.Equal(carrito.Lineas.Select(l => l.IdLote), venta.Lineas.Select(l => l.IdLote));
        var ordenados = carrito.Lineas.OrderBy(l => l.IdLote).Select(l => (l.IdLote, l.Cantidad));
        Assert.Equal(ordenados, lotes.Descuentos);
    }

    [Fact]
    [Trait("Tecnica", "T-012")]
    public void LaVentaRegistraElUsuarioDeLaSesion()
    {
        var (servicio, repositorio, lotes) = CrearParaRegistrar(Rol.Tecnico);

        servicio.RegistrarVenta(CarritoConDosRemesas(lotes), Efectivo);

        Assert.Equal(2, Assert.Single(repositorio.Confirmadas).Venta.IdUsuario);
    }

    [Fact]
    public void LaVendibilidadSeConsultaUnaVezPorMedicamentoAntesDeLaTransaccion()
    {
        var (servicio, _, lotes) = CrearParaRegistrar();
        var carrito = CarritoConDosRemesas(lotes);

        servicio.RegistrarVenta(carrito, Efectivo);

        Assert.Equal(new[] { 3, 1 }, lotes.ProductosConsultados);
    }

    [Fact]
    public void SinLineasSeRechazaSinAbrirLaTransaccion()
    {
        var (servicio, repositorio, _) = CrearParaRegistrar();

        var excepcion = Assert.Throws<ReglaDeNegocioException>(() => servicio.RegistrarVenta(new CarritoVenta(), Efectivo));

        Assert.Equal(MensajesVentas.SinDetalle, excepcion.Message);
        Assert.Equal(0, repositorio.Transacciones);
    }

    [Fact]
    public void SinMetodoDePagoSeRechaza()
    {
        var (servicio, repositorio, lotes) = CrearParaRegistrar();

        var excepcion = Assert.Throws<ReglaDeNegocioException>(() => servicio.RegistrarVenta(CarritoConDosRemesas(lotes), null));

        Assert.Equal(MensajesVentas.SinMetodoPago, excepcion.Message);
        Assert.Equal(0, repositorio.Transacciones);
    }

    [Fact]
    public void UnMetodoDePagoQueYaNoEstaActivoSeRechaza()
    {
        var (servicio, repositorio, lotes) = CrearParaRegistrar();
        var inactivo = new MetodoPagoDto { IdMetodoPago = 99, Nombre = "Tarjeta" };

        var excepcion = Assert.Throws<ReglaDeNegocioException>(() => servicio.RegistrarVenta(CarritoConDosRemesas(lotes), inactivo));

        Assert.Equal(MensajesVentas.MetodoPagoInactivo, excepcion.Message);
        Assert.Equal(0, repositorio.Transacciones);
    }

    [Fact]
    [Trait("Tecnica", "T-006")]
    public void UnaRemesaQueDejoDeSerVendibleSeRechazaSinAbrirLaTransaccion()
    {
        var (servicio, repositorio, lotes) = CrearParaRegistrar();
        var carrito = CarritoConDosRemesas(lotes);
        var linea = carrito.Lineas.Single(l => l.IdLote == 1);

        // Una alerta o el vencimiento la sacan de SugerirFefo (DEC-033).
        lotes.NoVendibles.Add(1);
        var excepcion = Assert.Throws<ReglaDeNegocioException>(() => servicio.RegistrarVenta(carrito, Efectivo));

        Assert.Equal(MensajesVentas.RemesaYaNoDisponible(linea.NumeroLote), excepcion.Message);
        Assert.Equal(0, repositorio.Transacciones);
        Assert.Empty(lotes.Descuentos);
        Assert.Equal(2, carrito.Lineas.Count);
    }

    [Theory]
    [InlineData(14, false)]
    [InlineData(15, true)]
    public void ElStockVigenteSeComparaConLaSumaDeLoPedidoDeLaRemesa(int stockVigente, bool seRegistra)
    {
        var (servicio, repositorio, lotes) = CrearParaRegistrar();
        var remesa = lotes.SugerirFefo(1).First();
        var carrito = new CarritoVenta();
        carrito.Agregar(remesa, 10);
        carrito.Agregar(remesa, 5);

        lotes.StockVigente[1] = stockVigente;

        if (seRegistra)
        {
            servicio.RegistrarVenta(carrito, Efectivo);
            Assert.Single(repositorio.Confirmadas);
        }
        else
        {
            var excepcion = Assert.Throws<ReglaDeNegocioException>(() => servicio.RegistrarVenta(carrito, Efectivo));
            Assert.Equal(MensajesVentas.RemesaYaNoDisponible(remesa.NumeroLote), excepcion.Message);
            Assert.Equal(0, repositorio.Transacciones);
        }
    }

    [Fact]
    [Trait("Tecnica", "T-012")]
    public void SiUnDescuentoFallaPorStockSeRevierteTodaLaVentaConElMensajeDeLaRemesa()
    {
        var (servicio, repositorio, lotes) = CrearParaRegistrar();
        var carrito = CarritoConDosRemesas(lotes);
        var ultima = carrito.Lineas.MaxBy(l => l.IdLote)!;
        lotes.FallaStockEn = ultima.IdLote;

        var excepcion = Assert.Throws<ReglaDeNegocioException>(() => servicio.RegistrarVenta(carrito, Efectivo));

        Assert.Equal(MensajesVentas.RemesaYaNoDisponible(ultima.NumeroLote), excepcion.Message);
        Assert.Empty(repositorio.Confirmadas);
        Assert.Equal(1, repositorio.Revertidas);
        Assert.Equal(2, carrito.Lineas.Count);
    }

    [Fact]
    [Trait("Tecnica", "T-012")]
    public void UnFalloTecnicoAlGrabarSePropagaYRevierteLaVenta()
    {
        var (servicio, repositorio, lotes) = CrearParaRegistrar();
        repositorio.FallarAlRegistrar = true;

        Assert.Throws<InvalidOperationException>(() => servicio.RegistrarVenta(CarritoConDosRemesas(lotes), Efectivo));

        Assert.Empty(repositorio.Confirmadas);
        // El stock se descuenta antes de grabar, en la misma transacción (VP-01): también se revierte.
        Assert.Equal(1, repositorio.Revertidas);
    }

    [Fact]
    [Trait("Especificacion", "RNF-0006")]
    [Trait("Tecnica", "T-012")]
    public void UnaSesionSinRolNoRegistraVentas()
    {
        var reloj = new RelojFijo(Hoy);
        var repositorio = new RepositorioVentasFalso();
        var servicio = new VentaServicio(
            repositorio, new LotesSimulado(reloj), new RestriccionesSimulado(), new PagosSimulado(), new UsuariosSimulado(), new SinSesionFalsa(), reloj);

        Assert.Throws<AccesoDenegadoException>(() => servicio.RegistrarVenta(new CarritoVenta(), Efectivo));
        Assert.Equal(0, repositorio.Transacciones);
    }

    /// <summary>Sesión sin usuario: <see cref="ISesion.UsuarioActual"/> lanza, como la sesión real antes de iniciar sesión.</summary>
    private sealed class SinSesionFalsa : ISesion
    {
        public SesionUsuario UsuarioActual => throw new AccesoDenegadoException(MensajesSesion.SinSesion);

        public void ExigirRol(Rol rol) => throw new AccesoDenegadoException(MensajesSesion.SinSesion);
    }
}
