using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;

namespace FarmasilApp.Pruebas.LOT;

/// <summary>Una entrega de una remesa ya registrada se suma a su fila, tras confirmarla (ESP-0041, DEC-135).</summary>
[Trait("Especificacion", "ESP-0041")]
[Trait("Tecnica", "T-006")]
public class SumaDeRemesaPruebas
{
    private static readonly DateOnly Hoy = new(2026, 11, 25);
    private static readonly PreciosRemesa Anteriores = new(2m, 18m, 10);

    private readonly LotesServicioPruebas.RepositorioLotesFalso _repositorio = new() { Repetida = Registrada() };
    private readonly LotesServicioPruebas.InventarioFalso _inventario = new();

    [Fact]
    public void SinConfirmarSoloDiceQueCambiaria()
    {
        var resultado = Entregar(new PreciosRemesa(2.5m, PrecioCaja: 60m, UnidadesCaja: 30), codigo: "111");

        Assert.Equal(10, resultado.IdLote);
        Assert.Equal(
            new SumaRemesa(10, 100, 300, Anteriores, new PreciosRemesa(2.5m, 18m, 10, 60m, 30), null, false),
            resultado.PorConfirmar);
        Assert.Null(_repositorio.UltimaSuma);
        Assert.Null(_repositorio.UltimaCreacion);
        Assert.Null(_inventario.UltimoCodigo);
    }

    [Fact]
    public void ConfirmadaSumaLasUnidadesElCostoYLosPreciosYRegistraElCodigo()
    {
        var suma = Entregar(new PreciosRemesa(2.5m)).PorConfirmar;

        var resultado = Entregar(new PreciosRemesa(2.5m), pagado: 90m, compradas: 300, codigo: "111", confirmada: suma);

        Assert.Equal(new ResultadoAltaRemesa(10), resultado);
        Assert.Equal((10, 400, EstadoLote.Disponible, new PreciosRemesa(2.5m, 18m, 10), 0.275m), _repositorio.UltimaSuma);
        Assert.Equal("111", _inventario.UltimoCodigo?.Codigo);
        Assert.Null(_repositorio.UltimaCreacion);
    }

    /// <summary>Mientras se confirmaba, otra computadora vendió: se vuelve a preguntar con lo que hay ahora.</summary>
    [Fact]
    [Trait("Tecnica", "T-012")]
    public void SiLaRemesaCambioSePreguntaDeNuevo()
    {
        var suma = Entregar(new PreciosRemesa(2.5m)).PorConfirmar;
        _repositorio.Repetida = Registrada(stock: 90);

        var resultado = Entregar(new PreciosRemesa(2.5m), confirmada: suma);

        Assert.Equal(90, resultado.PorConfirmar?.StockActual);
        Assert.Null(_repositorio.UltimaSuma);
    }

    [Theory]
    [InlineData(EstadoLote.Agotado, 0, EstadoLote.Disponible)]
    [InlineData(EstadoLote.BloqueadoPorDevolucion, 100, EstadoLote.BloqueadoPorDevolucion)]
    public void ElEstadoSaleDeLaReglaYUnaBloqueadaSigueBloqueada(EstadoLote estado, int stock, EstadoLote esperado)
    {
        _repositorio.Repetida = Registrada(estado, stock);
        var suma = Entregar(new PreciosRemesa(2m)).PorConfirmar!;
        Assert.Equal(estado == EstadoLote.BloqueadoPorDevolucion, suma.Bloqueada);

        Entregar(new PreciosRemesa(2m), confirmada: suma);

        Assert.Equal((stock + 300, esperado), (_repositorio.UltimaSuma!.Value.Stock, _repositorio.UltimaSuma.Value.Estado));
    }

    [Fact]
    public void AvisaSiElProveedorEscritoNoEsElDeLaRemesa()
    {
        Assert.Equal(1, Entregar(new PreciosRemesa(2m), idProveedor: 2).PorConfirmar?.IdProveedorConservado);
    }

    [Fact]
    [Trait("Tecnica", "T-001")]
    public void ConOtroVencimientoUOtroTipoSeRechaza()
    {
        _repositorio.Repetida = Registrada(vencimiento: Hoy.AddMonths(7));
        Assert.Equal(
            MensajesLotes.RepetidaConOtroVencimiento,
            Assert.Throws<ReglaDeNegocioException>(() => Entregar(new PreciosRemesa(2m))).Message);

        _repositorio.Repetida = Registrada(tipo: TipoMedicamento.Comercial);
        Assert.Equal(
            MensajesLotes.RepetidaConOtroTipo,
            Assert.Throws<ReglaDeNegocioException>(() => Entregar(new PreciosRemesa(2m))).Message);
    }

    [Theory]
    [InlineData(null, null, "0.20")]
    [InlineData(45, 100, "0.45")]
    [Trait("Especificacion", "ESP-0043")]
    public void AlActualizarElCostoVacioSeConservaYElEscritoLoReemplazaSinPromediar(int? pagado, int? compradas, string esperado)
    {
        _repositorio.RemesaActual = Registrada();

        Servicio().Actualizar(
            10, 100, 1, "PAR-001", Hoy.AddMonths(6), 100, TipoMedicamento.Generico, null, null, new PreciosRemesa(3m), pagado, compradas);

        var guardada = _repositorio.UltimaActualizacion!.Value.Remesa;
        Assert.Equal(decimal.Parse(esperado, System.Globalization.CultureInfo.InvariantCulture), guardada.CostoUnitario);
        Assert.Equal(new PreciosRemesa(3m), guardada.Precios);
    }

    private LotesServicio Servicio() =>
        new(_repositorio, _inventario, new LotesServicioPruebas.ProveedoresFalso(), new UsuariosSimulado(), new SesionSimulada(), new RelojFijo(Hoy));

    private ResultadoAltaRemesa Entregar(
        PreciosRemesa precios,
        decimal? pagado = null,
        int? compradas = null,
        int idProveedor = 1,
        string? codigo = null,
        SumaRemesa? confirmada = null) =>
        Servicio().Crear(
            1, idProveedor, "PAR-001", Hoy.AddMonths(6), 300, Hoy, TipoMedicamento.Generico, null, codigo, precios, pagado,
            compradas, confirmada);

    private static RemesaConsulta Registrada(
        EstadoLote estado = EstadoLote.Disponible,
        int stock = 100,
        DateOnly? vencimiento = null,
        TipoMedicamento tipo = TipoMedicamento.Generico) => new()
    {
        IdLote = 10,
        IdProducto = 1,
        NumeroLote = "PAR-001",
        FechaVencimiento = vencimiento ?? Hoy.AddMonths(6),
        StockActual = stock,
        Estado = estado,
        FechaIngreso = Hoy.AddMonths(-2),
        IdProveedor = 1,
        Tipo = tipo,
        Precios = Anteriores,
        CostoUnitario = 0.20m,
    };
}
