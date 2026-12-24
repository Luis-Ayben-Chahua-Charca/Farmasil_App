using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.LOT;
using FarmasilApp.Pruebas.BaseDatos;

namespace FarmasilApp.Pruebas.LOT;

/// <summary>ESP-0042: ganancia por unidad y etiqueta «Mayor ganancia» de la consulta de remesas (DEC-144).</summary>
[Trait("Especificacion", "ESP-0042")]
public sealed class GananciaDeRemesaPruebas
{
    private static readonly DateOnly Hoy = new(2026, 12, 24);

    private readonly LotesServicioPruebas.RepositorioLotesFalso _repositorio = new();

    [Theory]
    [Trait("Tecnica", "T-002")]
    [InlineData(Rol.Administrador)]
    [InlineData(Rol.Tecnico)]
    public void MarcaLaDeMayorGananciaDeCadaMedicamentoParaLosDosRoles(Rol rol)
    {
        Registrar(1, "A", precio: 5m, costo: 4m);
        Registrar(2, "B", precio: 3m, costo: 1m);
        Registrar(3, "C", precio: 2m, costo: 0.5m);
        Registrar(4, "D", precio: 9m, costo: 1m, idProducto: 2);
        Registrar(5, "E", precio: 9m, costo: 2m, idProducto: 2);

        var remesas = Servicio(rol).Consultar(null, null, null);

        Assert.Equal(new decimal?[] { 1m, 2m, 1.5m, 8m, 7m }, remesas.Select(x => x.GananciaPorUnidad));
        Assert.Equal([2, 4], Marcadas(remesas));
    }

    [Fact]
    [Trait("Tecnica", "T-004")]
    public void SinCostoNoHayGananciaNiCompite()
    {
        Registrar(1, "A", precio: 90m, costo: null);
        Registrar(2, "B", precio: 3m, costo: 1m);

        var remesas = Servicio().Consultar(null, null, null);

        Assert.Null(remesas[0].GananciaPorUnidad);
        Assert.Empty(Marcadas(remesas));

        // El costo cero sí es un costo: es mercadería que no se pagó (DEC-135).
        Registrar(3, "C", precio: 4m, costo: 0m);
        Assert.Equal([3], Marcadas(Servicio().Consultar(null, null, null)));
    }

    [Fact]
    [Trait("Tecnica", "T-004")]
    public void SiEmpatanAlgunasSeMarcanYSiEmpatanTodasNinguna()
    {
        Registrar(1, "A", precio: 3m, costo: 1m);
        Registrar(2, "B", precio: 5m, costo: 3m);

        Assert.Empty(Marcadas(Servicio().Consultar(null, null, null)));

        Registrar(3, "C", precio: 2m, costo: 1m);
        Assert.Equal([1, 2], Marcadas(Servicio().Consultar(null, null, null)));
    }

    /// <summary>Las dos se ven como 0.38 con dos decimales; la diferencia está en el tercero.</summary>
    [Fact]
    [Trait("Tecnica", "T-001")]
    public void ComparaLosValoresSinRedondear()
    {
        Registrar(1, "A", precio: 0.5m, costo: 0.1234m);
        Registrar(2, "B", precio: 0.5m, costo: 0.1199m);

        Assert.Equal([2], Marcadas(Servicio().Consultar(null, null, null)));
    }

    [Theory]
    [Trait("Tecnica", "T-001")]
    [InlineData(1.00, false)]
    [InlineData(1.50, false)]
    [InlineData(0.99, true)]
    public void NoMarcaSiLaMayorGananciaNoEsMayorQueCero(double costo, bool marca)
    {
        Registrar(1, "A", precio: 1m, costo: (decimal)costo);
        Registrar(2, "B", precio: 1m, costo: 2m);

        var remesas = Servicio().Consultar(null, null, null);

        Assert.Equal(marca, remesas[0].TieneMayorGanancia);
        Assert.Equal(marca, ReglaGananciaRemesa.ConMayorGanancia(remesas, Hoy).Contains(1));
        Assert.Equal(-1m, remesas[1].GananciaPorUnidad);
        Assert.False(remesas[1].TieneMayorGanancia);
    }

    [Theory]
    [Trait("Tecnica", "T-002")]
    [InlineData(EstadoLote.BloqueadoPorDevolucion, 5, 30, EstadoProducto.Disponible)]
    [InlineData(EstadoLote.Agotado, 0, 30, EstadoProducto.Disponible)]
    [InlineData(EstadoLote.Disponible, 5, 0, EstadoProducto.Disponible)]
    [InlineData(EstadoLote.Disponible, 5, 30, EstadoProducto.Descontinuado)]
    public void LaQueNoSePuedeVenderMuestraSuGananciaPeroNoCompite(
        EstadoLote estado, int stock, int diasParaVencer, EstadoProducto medicamento)
    {
        Registrar(1, "A", 9m, 1m, estado: estado, stock: stock, vencimiento: Hoy.AddDays(diasParaVencer), medicamento: medicamento);
        Registrar(2, "B", precio: 3m, costo: 1m);
        Registrar(3, "C", precio: 2m, costo: 1m);

        var remesas = Servicio().Consultar(null, null, null);

        Assert.Equal(8m, remesas[0].GananciaPorUnidad);
        Assert.Equal([2], Marcadas(remesas));
    }

    [Fact]
    [Trait("Tecnica", "T-004")]
    public void LaEtiquetaNoCambiaAlFiltrar()
    {
        Registrar(1, "A-MEJOR", precio: 5m, costo: 1m);
        Registrar(2, "B-SEGUNDA", precio: 4m, costo: 1m);
        Registrar(3, "B-TERCERA", precio: 3m, costo: 1m);
        Registrar(4, "B-CERRADA", precio: 3m, costo: 1m, estado: EstadoLote.BloqueadoPorDevolucion);
        var servicio = Servicio();

        Assert.Empty(Marcadas(servicio.Consultar(1, "B-", null)));
        Assert.Empty(Marcadas(servicio.Consultar(null, "SEGUNDA", EstadoLote.Disponible)));
        Assert.Equal([1], Marcadas(servicio.Consultar(1, "MEJOR", null)));
        Assert.Equal([1], Marcadas(servicio.Consultar(null, null, EstadoLote.Disponible)));
    }

    [Fact]
    [Trait("Tecnica", "T-002")]
    public void ConFiltrosHaceUnaSolaLecturaMas()
    {
        Registrar(1, "A-1", precio: 5m, costo: 1m);
        Registrar(2, "A-2", precio: 4m, costo: 1m);
        Registrar(3, "A-3", precio: 3m, costo: 1m);
        var servicio = Servicio();

        servicio.Consultar(1, null, null);
        Assert.Equal(1, _repositorio.Consultas);

        servicio.Consultar(1, "A-", null);
        Assert.Equal(3, _repositorio.Consultas);
        Assert.Equal((1, null, null), _repositorio.UltimaConsulta);
    }

    private void Registrar(
        int idLote,
        string numeroLote,
        decimal precio,
        decimal? costo,
        int idProducto = 1,
        EstadoLote estado = EstadoLote.Disponible,
        int stock = 5,
        DateOnly? vencimiento = null,
        EstadoProducto medicamento = EstadoProducto.Disponible) =>
        _repositorio.Registradas.Add(new RemesaConsulta
        {
            IdLote = idLote,
            IdProducto = idProducto,
            NombreMedicamento = "Paracetamol 500 mg",
            EstadoMedicamento = medicamento,
            NumeroLote = numeroLote,
            FechaVencimiento = vencimiento ?? Hoy.AddMonths(6),
            StockActual = stock,
            Estado = estado,
            FechaIngreso = Hoy.AddMonths(-1),
            IdProveedor = 1,
            Precios = new PreciosRemesa(precio),
            CostoUnitario = costo,
        });

    private LotesServicio Servicio(Rol rol = Rol.Administrador) => new(
        _repositorio,
        new LotesServicioPruebas.InventarioFalso(),
        new LotesServicioPruebas.ProveedoresFalso(),
        new UsuariosSimulado(),
        new SesionSimulada(rol),
        new RelojFijo(Hoy));

    private static IEnumerable<int> Marcadas(IEnumerable<RemesaConsulta> remesas) =>
        remesas.Where(remesa => remesa.TieneMayorGanancia).Select(remesa => remesa.IdLote);
}

/// <summary>DEC-144 contra SQL Server (DEC-113): lo que decide la etiqueta se lee de la base.</summary>
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
[Trait("Especificacion", "ESP-0042")]
public sealed class GananciaDeRemesaBaseDatosPruebas
{
    [FactBaseDatos]
    [Trait("Tecnica", "T-002")]
    public void MarcaLaMismaRemesaConFiltrosYNingunaSiElMedicamentoSeDescontinua()
    {
        var surtido = DatosIntegracion.CrearSurtido();
        var segunda = DatosIntegracion.CrearRemesa(surtido, 5, precios: new PreciosRemesa(4m), costo: 1.5m);
        var mejor = DatosIntegracion.CrearRemesa(surtido, 5, precios: new PreciosRemesa(3m), costo: 0.1234m);
        var bloqueada = DatosIntegracion.CrearRemesa(
            surtido, 5, estado: "Bloqueado por devolucion", precios: new PreciosRemesa(9m), costo: 1m);
        var servicio = Servicio();

        var todas = servicio.Consultar(surtido.IdProducto, null, null);
        Assert.Equal(3, todas.Count);
        Assert.Equal(2.8766m, todas.Single(x => x.IdLote == mejor).GananciaPorUnidad);
        Assert.Equal(8m, todas.Single(x => x.IdLote == bloqueada).GananciaPorUnidad);
        Assert.Equal(mejor, Assert.Single(todas, x => x.TieneMayorGanancia).IdLote);

        var numero = todas.Single(x => x.IdLote == segunda).NumeroLote;
        var filtrada = Assert.Single(servicio.Consultar(surtido.IdProducto, numero, null));
        Assert.False(filtrada.TieneMayorGanancia);

        BaseDatosIntegracion.Escalar(
            "UPDATE dbo.TBL_PRODUCTOS SET estado_producto = N'Descontinuado' WHERE id_producto = @id;",
            ("@id", surtido.IdProducto));
        Assert.DoesNotContain(servicio.Consultar(surtido.IdProducto, null, null), x => x.TieneMayorGanancia);
    }

    private static LotesServicio Servicio() => new(
        new LotesRepositorio(new OpcionesBaseDatos(BaseDatosIntegracion.Cadena), new ContextoTransaccionSql()),
        new LotesServicioPruebas.InventarioFalso(),
        new LotesServicioPruebas.ProveedoresFalso(),
        new UsuariosSimulado(),
        new SesionSimulada(Rol.Tecnico),
        TimeProvider.System);
}
