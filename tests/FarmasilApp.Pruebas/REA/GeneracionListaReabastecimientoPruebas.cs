using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.REA;

namespace FarmasilApp.Pruebas.REA;

[Trait("Especificacion", "RNF-0010")]
public sealed class GeneracionListaReabastecimientoPruebas
{
    private static readonly DateOnly Hoy = new(2026, 12, 18);

    private readonly RepositorioReabastecimientoFalso _repositorio = new();
    private readonly InventarioEnMemoria _inventario = new();
    private readonly UltimaGeneracionFalsa _ultima = new();

    [Fact]
    [Trait("Tecnica", "T-001")]
    public void AgregaSoloLosDisponiblesBajoElMinimoQueNoFiguran()
    {
        _inventario.Poner(1, "Sin remesas vendibles", stockMinimo: 5);
        _inventario.Poner(2, "Uno menos que el mínimo", stockMinimo: 5);
        _inventario.Poner(3, "En el mínimo", stockMinimo: 5);
        _inventario.Poner(4, "Descontinuado", stockMinimo: 5, EstadoProducto.Descontinuado);
        _inventario.Poner(5, "Ya figura", stockMinimo: 5);
        _inventario.Poner(6, "Sin mínimo ni remesas", stockMinimo: 0);
        _repositorio.Stock[2] = 4;
        _repositorio.Stock[3] = 5;
        _repositorio.Poner(5, OrigenReabastecimiento.Manual, Prioridad.Urgente);
        var yaFiguraba = _repositorio.Items[0];

        Assert.True(Proceso().GenerarSiCorresponde());

        Assert.Equal(new[] { 1, 2, 5 }, _repositorio.Items.Select(item => item.IdProducto).Order());
        Assert.Contains(yaFiguraba, _repositorio.Items);
        Assert.All(_repositorio.Items.Where(item => item.IdProducto != 5), item => Assert.Equal(
            (OrigenReabastecimiento.Automatico, Hoy),
            (item.Origen, item.FechaInclusion)));
        Assert.Equal(Hoy, _ultima.Fecha);
    }

    [Theory]
    [Trait("Decision", "DEC-141")]
    [Trait("Tecnica", "T-001")]
    [InlineData(null, Prioridad.Urgente)]
    [InlineData(0, Prioridad.Urgente)]
    [InlineData(1, Prioridad.Normal)]
    [InlineData(4, Prioridad.Normal)]
    public void EntraComoUrgenteSoloSiNoQuedaNadaParaVender(int? stockVendible, Prioridad esperada)
    {
        _inventario.Poner(1, "Paracetamol", stockMinimo: 5);
        if (stockVendible is { } stock)
        {
            _repositorio.Stock[1] = stock;
        }

        Assert.True(Proceso().GenerarSiCorresponde());

        Assert.Equal(esperada, Assert.Single(_repositorio.Items).Prioridad);
    }

    [Theory]
    [Trait("Decision", "DEC-141")]
    [Trait("Tecnica", "T-001")]
    [InlineData(5, 0, Prioridad.Normal, Prioridad.Urgente)]
    [InlineData(0, 0, Prioridad.Normal, Prioridad.Urgente)]
    [InlineData(5, 1, Prioridad.Normal, Prioridad.Normal)]
    [InlineData(5, 1, Prioridad.Urgente, Prioridad.Urgente)]
    [InlineData(5, 50, Prioridad.Urgente, Prioridad.Urgente)]
    public void ElQueYaFiguraSubeSiSeAgotaYNuncaBaja(int minimo, int stockVendible, Prioridad anterior, Prioridad esperada)
    {
        _inventario.Poner(1, "Paracetamol", minimo);
        _repositorio.Stock[1] = stockVendible;
        _repositorio.Poner(1, OrigenReabastecimiento.Manual, anterior);

        Assert.True(Proceso().GenerarSiCorresponde());

        var item = Assert.Single(_repositorio.Items);
        Assert.Equal(
            (101, OrigenReabastecimiento.Manual, esperada, new DateOnly(2026, 12, 1)),
            (item.IdReabastecimiento, item.Origen, item.Prioridad, item.FechaInclusion));
    }

    [Fact]
    [Trait("Decision", "DEC-141")]
    [Trait("Tecnica", "T-001")]
    public void NoSubeUnDescontinuadoNiAntesDeLosQuinceDias()
    {
        _inventario.Poner(1, "Paracetamol", stockMinimo: 5);
        _inventario.Poner(2, "Descontinuado", stockMinimo: 5, EstadoProducto.Descontinuado);
        _repositorio.Poner(1);
        _repositorio.Poner(2);
        _ultima.Fecha = Hoy.AddDays(-14);

        Assert.False(Proceso().GenerarSiCorresponde());
        Assert.All(_repositorio.Items, item => Assert.Equal(Prioridad.Normal, item.Prioridad));

        _ultima.Fecha = Hoy.AddDays(-15);
        Assert.True(Proceso().GenerarSiCorresponde());
        Assert.Equal(new[] { Prioridad.Urgente, Prioridad.Normal }, _repositorio.Items.Select(item => item.Prioridad));
    }

    [Theory]
    [Trait("Tecnica", "T-001")]
    [InlineData(0, false)]
    [InlineData(14, false)]
    [InlineData(15, true)]
    [InlineData(16, true)]
    [InlineData(-1, true)]
    public void GeneraALosQuinceDiasOSiLaFechaNoEsValida(int diasDesdeLaUltima, bool genera)
    {
        _inventario.Poner(1, "Paracetamol", stockMinimo: 5);
        var ultima = Hoy.AddDays(-diasDesdeLaUltima);
        _ultima.Fecha = ultima;

        Assert.Equal(genera, Proceso().GenerarSiCorresponde());
        Assert.Equal(genera ? 1 : 0, _repositorio.Items.Count);
        Assert.Equal(genera ? Hoy : ultima, _ultima.Fecha);
    }

    [Fact]
    [Trait("Tecnica", "T-001")]
    public void SinMedicamentosDisponiblesNoRegistraLaFecha()
    {
        _inventario.Poner(1, "Descontinuado", stockMinimo: 5, EstadoProducto.Descontinuado);

        Assert.False(Proceso().GenerarSiCorresponde());
        Assert.Null(_ultima.Fecha);
    }

    [Fact]
    [Trait("Tecnica", "T-001")]
    public void SiNoFaltaNadaTambienRegistraLaFecha()
    {
        _inventario.Poner(1, "Paracetamol", stockMinimo: 5);
        _repositorio.Stock[1] = 50;

        Assert.True(Proceso().GenerarSiCorresponde());
        Assert.Empty(_repositorio.Items);
        Assert.Equal(Hoy, _ultima.Fecha);
    }

    [Fact]
    [Trait("Tecnica", "T-006")]
    public void UnItemAutomaticoEliminadoVuelveSiSigueBajoElMinimo()
    {
        _inventario.Poner(1, "Paracetamol", stockMinimo: 5);
        Assert.True(Proceso().GenerarSiCorresponde());
        Assert.True(((IReabastecimientoRepositorio)_repositorio).Eliminar(Assert.Single(_repositorio.Items).IdReabastecimiento));
        _ultima.Fecha = Hoy.AddDays(-15);

        Assert.True(Proceso().GenerarSiCorresponde());

        var item = Assert.Single(_repositorio.Items);
        Assert.Equal((1, OrigenReabastecimiento.Automatico), (item.IdProducto, item.Origen));
    }

    [Fact]
    [Trait("Decision", "DEC-020")]
    [Trait("Tecnica", "T-012")]
    public void SiLaDuenaSeAdelantaElMedicamentoYaFiguraYSeContinua()
    {
        _inventario.Poner(1, "Paracetamol", stockMinimo: 5);
        _inventario.Poner(2, "Ibuprofeno", stockMinimo: 5);
        _repositorio.AntesDeAgregar = () =>
        {
            _repositorio.AntesDeAgregar = null;
            _repositorio.Poner(1, OrigenReabastecimiento.Manual, Prioridad.Normal);
        };

        Assert.True(Proceso().GenerarSiCorresponde());

        Assert.Equal(
            new[] { (1, OrigenReabastecimiento.Manual), (2, OrigenReabastecimiento.Automatico) },
            _repositorio.Items.Select(item => (item.IdProducto, item.Origen)));
        // No queda nada para vender: también sube el que la dueña acaba de agregar (DEC-141).
        Assert.All(_repositorio.Items, item => Assert.Equal(Prioridad.Urgente, item.Prioridad));
        Assert.Equal(Hoy, _ultima.Fecha);
    }

    [Fact]
    [Trait("Tecnica", "T-002")]
    public async Task UnaGeneracionQueFallaNoRegistraLaFechaYSeReintentaALas24Horas()
    {
        _inventario.Poner(1, "Paracetamol", stockMinimo: 5);
        _repositorio.Falla = true;
        var esperas = new List<TimeSpan>();
        DateOnly? fechaTrasElFallo = Hoy;
        using var cancelacion = new CancellationTokenSource();

        var proceso = new GeneracionListaReabastecimiento(
            _repositorio, _inventario, _ultima, new RelojFijo(Hoy), (intervalo, _) =>
            {
                esperas.Add(intervalo);
                if (esperas.Count == 1)
                {
                    fechaTrasElFallo = _ultima.Fecha;
                    _repositorio.Falla = false;
                }
                else
                {
                    cancelacion.Cancel();
                }

                return Task.CompletedTask;
            });

        await proceso.EjecutarAsync(cancelacion.Token).WaitAsync(TimeSpan.FromSeconds(5));

        Assert.Null(fechaTrasElFallo);
        Assert.Single(_repositorio.Items);
        Assert.Equal(Hoy, _ultima.Fecha);
        Assert.Equal(new[] { TimeSpan.FromHours(24), TimeSpan.FromHours(24) }, esperas);
    }

    private GeneracionListaReabastecimiento Proceso() =>
        new(_repositorio, _inventario, _ultima, new RelojFijo(Hoy));
}
