using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.PAG;
using FarmasilApp.Modelo.VEN;

namespace FarmasilApp.Pruebas.VEN;

/// <summary>
/// Venta y corrección por unidad, blíster y caja (DEC-135), con los datos de database/002_datos_prueba.sql: la remesa 1
/// tiene 20 unidades y se vende por unidad (S/ 2.50), blíster de 10 (S/ 20.00) y caja de 100.
/// </summary>
[Trait("Tecnica", "T-006")]
public class VentaPorPresentacionPruebas
{
    private const int IdVenta = 7;

    private static readonly DateOnly Hoy = new(2026, 11, 14);
    private static readonly MetodoPagoDto Efectivo = new() { IdMetodoPago = 1, Nombre = "Efectivo" };

    private readonly RepositorioVentasFalso _repositorio = new();
    private readonly LotesVentaFalso _lotes = new(new RelojFijo(Hoy));

    private VentaServicio Servicio() => new(
        _repositorio, _lotes, new RestriccionesSimulado(), new PagosSimulado(), new UsuariosSimulado(), new SesionSimulada(),
        new RelojFijo(Hoy));

    // =============================
    // Vender (ESP-0001)
    // =============================

    [Fact]
    [Trait("Especificacion", "ESP-0001")]
    public void LaUnidadYElBlisterDeUnaRemesaSeDescuentanJuntosYLlevanSuCosto()
    {
        _lotes.Costos[1] = 1.4m;
        var servicio = Servicio();
        var carrito = new CarritoVenta();
        var remesa = servicio.RemesasSugeridas(1)[0];
        servicio.AgregarLinea(carrito, remesa, 3);
        servicio.AgregarLinea(carrito, remesa, remesa.En(Presentacion.Blister), 1);

        servicio.RegistrarVenta(carrito, Efectivo);

        Assert.Equal(new[] { (1, 13) }, _lotes.Descuentos);
        var venta = Assert.Single(_repositorio.Guardadas);
        Assert.Equal(27.50m, venta.MontoTotal);
        Assert.Equal(
            new[]
            {
                new LineaGuardada(1, Presentacion.Unidad, 1, 3, 2.50m, 1.4m),
                new LineaGuardada(1, Presentacion.Blister, 10, 1, 20.00m, 1.4m),
            },
            venta.Lineas);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0001")]
    public void ElStockSeComparaConLaSumaEnUnidadesDeTodasLasLineas()
    {
        var servicio = Servicio();
        var carrito = new CarritoVenta();
        var remesa = servicio.RemesasSugeridas(1)[0];
        servicio.AgregarLinea(carrito, remesa, remesa.En(Presentacion.Blister), 1);
        servicio.AgregarLinea(carrito, remesa, 10);

        // Ya están las 20: no cabe ni una unidad más, ni la caja de 100. Una cantidad enorme de cajas tampoco desborda.
        Assert.Throws<ReglaDeNegocioException>(() => servicio.AgregarLinea(carrito, remesa, 1));
        Assert.Throws<ReglaDeNegocioException>(
            () => servicio.AgregarLinea(new CarritoVenta(), remesa, remesa.En(Presentacion.Caja), 1));
        Assert.Throws<ReglaDeNegocioException>(
            () => servicio.AgregarLinea(new CarritoVenta(), remesa, remesa.En(Presentacion.Caja), 999_999_999));
        Assert.Equal(20, carrito.UnidadesDe(1));

        // Lo mismo al registrar, si mientras tanto se vendió una.
        _lotes.StockVigente[1] = 19;
        Assert.Equal(
            MensajesVentas.RemesaYaNoDisponible("PAR-001"),
            Assert.Throws<ReglaDeNegocioException>(() => servicio.RegistrarVenta(carrito, Efectivo)).Message);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0001")]
    public void SinPresentacionNoSeAgrega()
    {
        var servicio = Servicio();

        var error = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.AgregarLinea(new CarritoVenta(), servicio.RemesasSugeridas(1)[0], null, 1));

        Assert.Equal(MensajesVentas.SinPresentacion, error.Message);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0002")]
    public void LaVentaConsultadaTraeLaPresentacionYSusUnidades()
    {
        _repositorio.Guardar(IdVenta, Fecha, new LineaGuardada(1, Presentacion.Blister, 14, 2, 25m, 1.4m));

        var linea = Assert.Single(Servicio().ConsultarVentas(Hoy, null).Single().Detalle);

        Assert.Equal(
            (Presentacion.Blister, 2, 28, 14, 25m),
            (linea.Presentacion, linea.Cantidad, linea.Unidades, linea.UnidadesPorPresentacion, linea.PrecioUnitario));
    }

    // =============================
    // Corregir (ESP-0003)
    // =============================

    /// <summary>De 10 unidades a un blíster de 10: el stock no se mueve y la remesa conserva su costo.</summary>
    [Theory]
    [InlineData("1.25")]
    [InlineData(null)]
    [Trait("Especificacion", "ESP-0003")]
    public void PasarDeUnidadesAUnBlisterNoMueveElStockYConservaElCosto(string? costoOriginal)
    {
        var costo = costoOriginal is null ? (decimal?)null : 1.25m;
        _lotes.Costos[1] = 9m;
        _repositorio.Guardar(IdVenta, Fecha, new LineaGuardada(1, Presentacion.Unidad, 1, 10, 2.50m, costo));
        var (servicio, edicion, carrito) = Editar();
        var remesa = servicio.RemesasParaActualizar(1, edicion).Single();
        carrito.Quitar(1);
        servicio.AgregarLinea(carrito, remesa, remesa.En(Presentacion.Blister), 1, edicion);

        servicio.ActualizarVenta(edicion, carrito, Efectivo);

        Assert.Empty(_lotes.Descuentos);
        Assert.Empty(_lotes.Restituciones);
        Assert.Equal(
            new LineaGuardada(1, Presentacion.Blister, 10, 1, 20.00m, costo),
            Assert.Single(Assert.Single(_repositorio.Guardadas).Lineas));
    }

    /// <summary>Al aumentar, la remesa que ya estaba conserva su costo; la nueva toma el suyo.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public void SoloLaRemesaNuevaTomaElCostoVigente()
    {
        _lotes.Costos[1] = 9m;
        _lotes.Costos[4] = 4.8m;
        _repositorio.Guardar(IdVenta, Fecha, new LineaGuardada(1, Presentacion.Unidad, 1, 2, 2.50m, 1.25m));
        var (servicio, edicion, carrito) = Editar();
        servicio.AgregarLinea(carrito, servicio.RemesasParaActualizar(1, edicion).Single(), 3, edicion);
        var amoxicilina = servicio.RemesasParaActualizar(3, edicion).Single();
        servicio.AgregarLinea(
            carrito, amoxicilina, 1, edicion,
            servicio.RestriccionesPorConfirmar(carrito, amoxicilina, 1, edicion).Select(r => r.IdRestriccion).ToArray());

        servicio.ActualizarVenta(edicion, carrito, Efectivo);

        Assert.Equal(new[] { (1, 3), (4, 1) }, _lotes.Descuentos);
        Assert.Equal(
            new (int, decimal?)[] { (1, 1.25m), (4, 4.8m) },
            Assert.Single(_repositorio.Guardadas).Lineas.Select(l => (l.IdLote, l.CostoUnitario)));
    }

    /// <summary>La remesa cambió su blíster de 10 a 14 después de la venta: la línea vendida sigue siendo de 10.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public void LaLineaOriginalConservaSusUnidadesPorBlister()
    {
        _repositorio.Guardar(IdVenta, Fecha, new LineaGuardada(1, Presentacion.Blister, 10, 1, 18m));
        _lotes.Precios[1] = new PreciosRemesa(2.60m, 30m, 14);
        var (servicio, edicion, carrito) = Editar();

        var remesa = servicio.RemesasParaActualizar(1, edicion).Single();
        Assert.Equal(
            new[] { new PresentacionDto(Presentacion.Unidad, 1, 2.60m), new PresentacionDto(Presentacion.Blister, 10, 18m) },
            remesa.Presentaciones);
        servicio.AgregarLinea(carrito, remesa, remesa.En(Presentacion.Blister), 1, edicion);
        servicio.ActualizarVenta(edicion, carrito, Efectivo);

        Assert.Equal(new[] { (1, 10) }, _lotes.Descuentos);
        Assert.Equal(
            new LineaGuardada(1, Presentacion.Blister, 10, 2, 18m), Assert.Single(Assert.Single(_repositorio.Guardadas).Lineas));
    }

    /// <summary>
    /// Otra remesa del mismo medicamento, tipo y marca toma el precio de la venta solo si la presentación trae las mismas
    /// unidades: un blíster de 14 no cuesta lo que uno de 10.
    /// </summary>
    [Theory]
    [InlineData(10, 18)]
    [InlineData(14, 30)]
    [Trait("Especificacion", "ESP-0003")]
    public void OtraRemesaTomaElPrecioDeLaVentaSoloConLasMismasUnidades(int unidades, int precio)
    {
        // La remesa 2, de otra marca en la base, es aquí del mismo medicamento, tipo y marca que la 1.
        var edicion = Editar(new LineaGuardada(1, Presentacion.Blister, 10, 1, 18m)).Edicion;
        var otra = new RemesaVendibleDto
        {
            IdLote = 2,
            IdProducto = 1,
            Presentaciones = new PreciosRemesa(2.60m, 30m, unidades).Presentaciones(),
        };
        var deOtraMarca = new RemesaVendibleDto
        {
            IdLote = 2,
            IdProducto = 1,
            Marca = "Marca Andina",
            Presentaciones = otra.Presentaciones,
        };

        Assert.Equal(
            new PresentacionDto(Presentacion.Blister, unidades, precio), edicion.Ajustar(otra, otra.En(Presentacion.Blister)));
        Assert.Equal(otra.Unidad(), edicion.Ajustar(otra, otra.Unidad()));
        Assert.Equal(30m, edicion.Ajustar(deOtraMarca, deOtraMarca.En(Presentacion.Blister)).Precio);
    }

    /// <summary>Lo ya vendido cuenta en unidades: 10 vendidas y 20 en stock admiten tres blísteres, no cuatro.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    public void AlCorregirElDisponibleSeCuentaEnUnidades()
    {
        _repositorio.Guardar(IdVenta, Fecha, new LineaGuardada(1, Presentacion.Unidad, 1, 10, 2.50m));
        var (servicio, edicion, carrito) = Editar();
        var remesa = servicio.RemesasParaActualizar(1, edicion).Single();
        Assert.Equal(30, remesa.StockActual);
        carrito.Quitar(1);

        Assert.Throws<ReglaDeNegocioException>(
            () => servicio.AgregarLinea(carrito, remesa, remesa.En(Presentacion.Blister), 4, edicion));
        servicio.AgregarLinea(carrito, remesa, remesa.En(Presentacion.Blister), 3, edicion);
        servicio.ActualizarVenta(edicion, carrito, Efectivo);

        Assert.Equal(new[] { (1, 20) }, _lotes.Descuentos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0003")]
    [Trait("Tecnica", "T-012")]
    public void SiOtraPersonaCambioLaPresentacionLaCorreccionSeRechaza()
    {
        _repositorio.Guardar(IdVenta, Fecha, new LineaGuardada(1, Presentacion.Unidad, 1, 10, 2.50m));
        var (servicio, edicion, carrito) = Editar();
        _repositorio.Guardadas[0] = _repositorio.Guardadas[0] with
        {
            Lineas = new[] { new LineaGuardada(1, Presentacion.Blister, 10, 10, 2.50m) },
        };

        Assert.Equal(
            MensajesVentas.VentaCambiada,
            Assert.Throws<ReglaDeNegocioException>(() => servicio.ActualizarVenta(edicion, carrito, Efectivo)).Message);
    }

    // =============================
    // Eliminar (ESP-0004)
    // =============================

    [Fact]
    [Trait("Especificacion", "ESP-0004")]
    public void EliminarRestituyeLasUnidadesDeTodasLasPresentaciones()
    {
        _repositorio.Guardar(
            IdVenta,
            Fecha,
            new LineaGuardada(1, Presentacion.Unidad, 1, 3, 2.50m, 1.4m),
            new LineaGuardada(1, Presentacion.Blister, 10, 2, 20m, 1.4m));
        var servicio = Servicio();

        servicio.EliminarVenta(servicio.ConsultarVentas(Hoy, null).Single());

        Assert.Equal(new[] { (1, 23) }, _lotes.Restituciones);
        Assert.Empty(_repositorio.Guardadas);
    }

    private static DateTime Fecha => Hoy.ToDateTime(new TimeOnly(9, 30));

    private (VentaServicio Servicio, VentaEnEdicion Edicion, CarritoVenta Carrito) Editar(params LineaGuardada[] lineas)
    {
        if (lineas.Length > 0)
        {
            _repositorio.Guardar(IdVenta, Fecha, lineas);
        }

        var servicio = Servicio();
        var edicion = servicio.IniciarActualizacion(IdVenta);
        var carrito = new CarritoVenta();
        carrito.Cargar(edicion.Lineas);
        return (servicio, edicion, carrito);
    }
}
