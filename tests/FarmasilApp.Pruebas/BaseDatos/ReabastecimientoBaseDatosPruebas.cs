using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.REA;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.INV;
using FarmasilApp.Persistencia.REA;
using FarmasilApp.Pruebas.REA;

namespace FarmasilApp.Pruebas.BaseDatos;

/// <summary>Lista de reabastecimiento y su generación automática contra SQL Server (ESP-0045 a ESP-0048, RNF-0010).</summary>
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
public sealed class ReabastecimientoBaseDatosPruebas : IDisposable
{
    private readonly string _carpeta = Path.Combine(Path.GetTempPath(), $"farmasil-{Guid.NewGuid():N}");

    private static OpcionesBaseDatos Opciones => new(BaseDatosIntegracion.Cadena);

    private static ReabastecimientoRepositorio Repositorio => new(Opciones);

    private static InventarioContrato Inventario => new(new InventarioRepositorio(Opciones, new ContextoTransaccionSql()));

    private static ReabastecimientoServicio Servicio =>
        new(Repositorio, Inventario, new SesionSimulada(), TimeProvider.System);

    private string Archivo => Path.Combine(_carpeta, "FARMASIL", "procesos.json");

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0045")]
    [Trait("Especificacion", "ESP-0046")]
    [Trait("Especificacion", "ESP-0047")]
    [Trait("Especificacion", "ESP-0048")]
    [Trait("Tecnica", "T-006")]
    [Trait("Tecnica", "T-007")]
    public void ElItemSeAgregaSeConsultaSeActualizaYSeElimina()
    {
        var surtido = CrearBajoElMinimo(minimo: 10);
        DatosIntegracion.CrearRemesa(surtido, stock: 4);
        var cotizacion = CrearCotizacion(surtido);

        Servicio.Agregar(surtido.IdProducto, Prioridad.Normal);
        Assert.Equal(
            MensajesReabastecimiento.YaFigura,
            Assert.Throws<ReglaDeNegocioException>(() => Servicio.Agregar(surtido.IdProducto, Prioridad.Urgente)).Message);

        var item = Item(surtido)!;
        Assert.Equal(
            (OrigenReabastecimiento.Manual, Prioridad.Normal, DatosIntegracion.Hoy, 4, 10, 6),
            (item.Origen, item.Prioridad, item.FechaInclusion, item.StockVendible, item.StockMinimo, item.CantidadSugerida));

        Servicio.ActualizarPrioridad(item.IdReabastecimiento, Prioridad.Urgente);
        Assert.Equal(Prioridad.Urgente, Item(surtido)!.Prioridad);

        Servicio.Eliminar(item.IdReabastecimiento);
        Assert.Null(Item(surtido));
        Assert.Equal(1, BaseDatosIntegracion.Escalar(
            "SELECT COUNT(*) FROM dbo.TBL_COTIZACIONES_PROVEEDOR WHERE id_cotizacion = @id;", ("@id", cotizacion)));

        // La baja no impide que el medicamento vuelva a la lista (DEC-020).
        Servicio.Agregar(surtido.IdProducto, Prioridad.Normal);
        Assert.NotNull(Item(surtido));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "RNF-0010")]
    [Trait("Decision", "DEC-040")]
    [Trait("Tecnica", "T-006")]
    public void LaGeneracionUsaElStockVendibleYNoElFisico()
    {
        // 50 unidades físicas, ninguna vendible: 30 vencidas y 20 bloqueadas.
        var sinVendible = CrearBajoElMinimo(minimo: 5);
        var vencida = DatosIntegracion.CrearRemesa(sinVendible, stock: 30);
        var bloqueada = DatosIntegracion.CrearRemesa(sinVendible, stock: 20);
        BaseDatosIntegracion.Escalar(
            "UPDATE dbo.TBL_LOTES SET fecha_vencimiento = DATEADD(DAY, -1, fecha_ingreso) WHERE id_lote = @id;",
            ("@id", vencida));
        BaseDatosIntegracion.Escalar(
            "UPDATE dbo.TBL_LOTES SET estado_lote = N'Bloqueado por devolucion' WHERE id_lote = @id;", ("@id", bloqueada));
        var abastecido = CrearBajoElMinimo(minimo: 5);
        DatosIntegracion.CrearRemesa(abastecido, stock: 5);

        Assert.True(Generacion(Repositorio, new UltimaGeneracionFalsa()).GenerarSiCorresponde());

        var item = Item(sinVendible)!;
        Assert.Equal(
            (OrigenReabastecimiento.Automatico, Prioridad.Urgente, DatosIntegracion.Hoy, 0),
            (item.Origen, item.Prioridad, item.FechaInclusion, item.StockVendible));
        Assert.Null(Item(abastecido));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "RNF-0010")]
    [Trait("Decision", "DEC-141")]
    [Trait("Tecnica", "T-006")]
    public void LaGeneracionPoneUrgenteLoAgotadoYNuncaBajaUnaPrioridad()
    {
        var escaso = CrearBajoElMinimo(minimo: 5);
        DatosIntegracion.CrearRemesa(escaso, stock: 1);
        var seAgota = CrearBajoElMinimo(minimo: 5);
        var remesa = DatosIntegracion.CrearRemesa(seAgota, stock: 2);
        var repuesto = CrearBajoElMinimo(minimo: 5);
        DatosIntegracion.CrearRemesa(repuesto, stock: 50);
        Servicio.Agregar(repuesto.IdProducto, Prioridad.Urgente);

        Assert.True(Generacion(Repositorio, new UltimaGeneracionFalsa()).GenerarSiCorresponde());
        Assert.Equal((Prioridad.Normal, 1), (Item(escaso)!.Prioridad, Item(escaso)!.StockVendible));
        var antes = Item(seAgota)!;
        Assert.Equal(Prioridad.Normal, antes.Prioridad);

        BaseDatosIntegracion.Escalar(
            "UPDATE dbo.TBL_LOTES SET stock_actual = 0, estado_lote = N'Agotado' WHERE id_lote = @id;", ("@id", remesa));
        Assert.True(Generacion(Repositorio, new UltimaGeneracionFalsa()).GenerarSiCorresponde());

        var despues = Item(seAgota)!;
        Assert.Equal(
            (antes.IdReabastecimiento, OrigenReabastecimiento.Automatico, Prioridad.Urgente, antes.FechaInclusion),
            (despues.IdReabastecimiento, despues.Origen, despues.Prioridad, despues.FechaInclusion));
        Assert.Equal(Prioridad.Normal, Item(escaso)!.Prioridad);
        Assert.Equal(Prioridad.Urgente, Item(repuesto)!.Prioridad);
    }

    [FactBaseDatos]
    [Trait("Especificacion", "RNF-0010")]
    [Trait("Decision", "DEC-020")]
    [Trait("Tecnica", "T-012")]
    public void SiLaDuenaAgregaElMedicamentoDuranteLaGeneracionQuedaUnSoloItem()
    {
        var disputado = CrearBajoElMinimo(minimo: 5);
        var siguiente = CrearBajoElMinimo(minimo: 5);
        var ultima = new UltimaGeneracionFalsa();

        // La dueña lo agrega después de que el proceso leyó la lista y antes de que inserte.
        var repositorio = new RepositorioConAdelanto(
            Repositorio, () => Servicio.Agregar(disputado.IdProducto, Prioridad.Urgente));

        Assert.True(Generacion(repositorio, ultima).GenerarSiCorresponde());

        Assert.Equal(
            (OrigenReabastecimiento.Manual, Prioridad.Urgente),
            (Item(disputado)!.Origen, Item(disputado)!.Prioridad));
        Assert.Equal(OrigenReabastecimiento.Automatico, Item(siguiente)!.Origen);
        Assert.Equal(DatosIntegracion.Hoy, ultima.Fecha);
    }

    [FactBaseDatos]
    [Trait("Especificacion", "RNF-0010")]
    [Trait("Decision", "DEC-120")]
    [Trait("Tecnica", "T-018")]
    public void LaFechaSeGuardaPorBaseYSinDatosDeConexion()
    {
        var fecha = new DateOnly(2026, 12, 18);
        Assert.Null(new UltimaGeneracionArchivo(Opciones, Archivo).Leer());

        new UltimaGeneracionArchivo(Opciones, Archivo).Registrar(fecha);

        Assert.Equal(fecha, new UltimaGeneracionArchivo(Opciones, Archivo).Leer());
        var contenido = File.ReadAllText(Archivo);
        Assert.Contains("_INTEGRACION", contenido, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Server", contenido, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Source", contenido, StringComparison.OrdinalIgnoreCase);

        // Registrar en otra base conserva la fecha de esta.
        var master = new OpcionesBaseDatos(new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(Opciones.CadenaConexion)
        {
            InitialCatalog = "master",
        }.ConnectionString);
        Assert.Null(new UltimaGeneracionArchivo(master, Archivo).Leer());
        new UltimaGeneracionArchivo(master, Archivo).Registrar(fecha.AddDays(1));
        Assert.Equal(fecha, new UltimaGeneracionArchivo(Opciones, Archivo).Leer());
    }

    [FactBaseDatos]
    [Trait("Especificacion", "RNF-0010")]
    [Trait("Decision", "DEC-120")]
    [Trait("Tecnica", "T-018")]
    public void UnaBaseRecreadaNoHeredaLaFecha()
    {
        var ultima = new UltimaGeneracionArchivo(Opciones, Archivo);
        ultima.Registrar(new DateOnly(2026, 12, 18));
        var creada = (DateTime)BaseDatosIntegracion.Escalar(
            "SELECT create_date FROM sys.databases WHERE database_id = DB_ID();")!;

        // El mismo nombre con otra fecha de creación.
        var contenido = File.ReadAllText(Archivo);
        var anio = $"\"{creada.Year}-";
        Assert.Contains($"\"BaseCreada\": {anio}", contenido);
        File.WriteAllText(Archivo, contenido.Replace($"\"BaseCreada\": {anio}", "\"BaseCreada\": \"2020-"));

        Assert.Null(ultima.Leer());
    }

    [TheoryBaseDatos]
    [Trait("Especificacion", "RNF-0010")]
    [Trait("Decision", "DEC-120")]
    [Trait("Tecnica", "T-018")]
    [InlineData("")]
    [InlineData("null")]
    [InlineData("{ esto no es JSON")]
    [InlineData("{\"ListaReabastecimiento\": null}")]
    [InlineData("[]")]
    public void UnArchivoIlegibleEquivaleANuncaYSeVuelveAEscribir(string contenido)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Archivo)!);
        File.WriteAllText(Archivo, contenido);
        var ultima = new UltimaGeneracionArchivo(Opciones, Archivo);

        Assert.Null(ultima.Leer());

        ultima.Registrar(new DateOnly(2026, 12, 18));
        Assert.Equal(new DateOnly(2026, 12, 18), ultima.Leer());
    }

    public void Dispose()
    {
        if (Directory.Exists(_carpeta))
        {
            Directory.Delete(_carpeta, recursive: true);
        }
    }

    private static GeneracionListaReabastecimiento Generacion(
        IReabastecimientoRepositorio repositorio, IUltimaGeneracion ultima) =>
        new(repositorio, Inventario, ultima, TimeProvider.System);

    private static Surtido CrearBajoElMinimo(int minimo)
    {
        var surtido = DatosIntegracion.CrearSurtido();
        BaseDatosIntegracion.Escalar(
            "UPDATE dbo.TBL_PRODUCTOS SET stock_minimo = @minimo WHERE id_producto = @id;",
            ("@minimo", minimo),
            ("@id", surtido.IdProducto));
        return surtido;
    }

    private static int CrearCotizacion(Surtido surtido) =>
        (int)BaseDatosIntegracion.Escalar(
            """
            INSERT INTO dbo.TBL_COTIZACIONES_PROVEEDOR
                (id_producto, id_proveedor, precio_cotizado, fecha_cotizacion, id_usuario)
            OUTPUT INSERTED.id_cotizacion
            VALUES (@producto, @proveedor, 1.50, SYSDATETIME(), @usuario);
            """,
            ("@producto", surtido.IdProducto),
            ("@proveedor", surtido.IdProveedor),
            ("@usuario", BaseDatosIntegracion.IdUsuarioSemilla))!;

    private static ItemReabastecimientoConsulta? Item(Surtido surtido) =>
        Servicio.Consultar().SingleOrDefault(item => item.IdProducto == surtido.IdProducto);

    /// <summary>El repositorio real; justo después de leer la lista la primera vez, otra conexión se adelanta.</summary>
    private sealed class RepositorioConAdelanto(IReabastecimientoRepositorio real, Action adelanto)
        : IReabastecimientoRepositorio
    {
        private Action? _adelanto = adelanto;

        public IReadOnlyList<ItemReabastecimientoRegistro> Consultar()
        {
            var items = real.Consultar();
            Interlocked.Exchange(ref _adelanto, null)?.Invoke();
            return items;
        }

        public IReadOnlyDictionary<int, int> StockVendible() => real.StockVendible();

        public bool Agregar(int idProducto, OrigenReabastecimiento origen, Prioridad prioridad, DateOnly fechaInclusion) =>
            real.Agregar(idProducto, origen, prioridad, fechaInclusion);

        public bool ActualizarPrioridad(int idReabastecimiento, Prioridad prioridad) =>
            real.ActualizarPrioridad(idReabastecimiento, prioridad);

        public bool Eliminar(int idReabastecimiento) => real.Eliminar(idReabastecimiento);
    }
}
