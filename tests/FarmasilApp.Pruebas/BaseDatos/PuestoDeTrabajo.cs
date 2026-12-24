using FarmasilApp.Modelo.ALV;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DEV;
using FarmasilApp.Modelo.DOC;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.Persistencia;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FarmasilApp.Pruebas.BaseDatos;

/// <summary>
/// Los servicios reales contra SQL Server, con el mismo registro de dependencias que <c>App.xaml.cs</c>; solo la sesión es
/// simulada (la cuenta 1 de <c>002_datos_prueba.sql</c>), salvo que se pida la real. Cada instancia tiene su propio
/// <see cref="ContextoTransaccionSql"/> y sus conexiones: dos instancias son dos computadoras usando el sistema.
/// </summary>
/// <remarks>
/// <paramref name="lotes"/> y <paramref name="proveedores"/> envuelven la implementación real, nunca la sustituyen: sirven
/// para actuar en un punto exacto de la operación. Un doble de <see cref="ILotes"/> no demostraría la atomicidad.
/// </remarks>
internal sealed class PuestoDeTrabajo : IDisposable
{
    private readonly ServiceProvider _proveedor;

    public PuestoDeTrabajo(LotesObservados? lotes = null, ProveedoresObservados? proveedores = null, bool sesionReal = false)
    {
        var configuracion = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"ConnectionStrings:{OpcionesBaseDatos.NombreCadena}"] = BaseDatosIntegracion.Cadena,
            })
            .Build();

        var servicios = new ServiceCollection();
        servicios.AgregarPersistencia(configuracion);
        servicios.AgregarModelo();
        if (!sesionReal)
        {
            servicios.AddSingleton<ISesion>(new SesionSimulada());
        }

        if (lotes is not null)
        {
            Envolver<ILotes>(servicios, lotes.Sobre);
        }

        if (proveedores is not null)
        {
            Envolver<IProveedores>(servicios, proveedores.Sobre);
        }

        _proveedor = servicios.BuildServiceProvider();
    }

    public VentaServicio Ventas => _proveedor.GetRequiredService<VentaServicio>();

    public DevolucionesServicio Devoluciones => _proveedor.GetRequiredService<DevolucionesServicio>();

    public AlertasServicio Alertas => _proveedor.GetRequiredService<AlertasServicio>();

    public ComprobanteServicio Comprobantes => _proveedor.GetRequiredService<ComprobanteServicio>();

    public IComprobanteRepositorio RepositorioComprobantes => _proveedor.GetRequiredService<IComprobanteRepositorio>();

    public ProveedoresServicio Proveedores => _proveedor.GetRequiredService<ProveedoresServicio>();

    public ILotes Lotes => _proveedor.GetRequiredService<ILotes>();

    /// <summary>Cualquier otro servicio o contrato del registro real.</summary>
    public T Servicio<T>()
        where T : notnull => _proveedor.GetRequiredService<T>();

    public void Dispose() => _proveedor.Dispose();

    private static void Envolver<T>(ServiceCollection servicios, Func<T, T> envoltura)
        where T : class
    {
        var real = servicios.Last(servicio => servicio.ServiceType == typeof(T));
        servicios.AddSingleton(proveedor => envoltura((T)(real.ImplementationFactory?.Invoke(proveedor)
            ?? ActivatorUtilities.CreateInstance(proveedor, real.ImplementationType!))));
    }
}

/// <summary>El <see cref="ILotes"/> real con acciones de la prueba antes o después de cada operación.</summary>
internal sealed class LotesObservados : ILotes
{
    private ILotes _real = null!;

    public Action? DespuesDeSugerirFefo { get; init; }

    public Action? DespuesDeRemesasDisponibles { get; init; }

    public Action<int>? AntesDeDescontar { get; init; }

    public Action<int>? DespuesDeDescontar { get; init; }

    public Action<int>? DespuesDeRestituir { get; init; }

    public Action<int>? DespuesDeBloquear { get; init; }

    public Action<int>? DespuesDeLiberar { get; init; }

    public LotesObservados Sobre(ILotes real)
    {
        _real = real;
        return this;
    }

    public IReadOnlyList<MedicamentoVendibleDto> MedicamentosVendibles() => _real.MedicamentosVendibles();

    public IReadOnlyList<RemesaVendibleDto> SugerirFefo(int idProducto)
    {
        var remesas = _real.SugerirFefo(idProducto);
        DespuesDeSugerirFefo?.Invoke();
        return remesas;
    }

    public IReadOnlyList<DatosRemesaDto> DatosRemesas(IReadOnlyCollection<int> idsLote) => _real.DatosRemesas(idsLote);

    public IReadOnlyList<DatosRemesaDto> RemesasDevolvibles(int idProveedor) => _real.RemesasDevolvibles(idProveedor);

    public IReadOnlyList<DatosRemesaDto> RemesasPorVencer(DateOnly fechaLimite) => _real.RemesasPorVencer(fechaLimite);

    public IReadOnlyList<DatosRemesaDto> RemesasDisponibles()
    {
        var remesas = _real.RemesasDisponibles();
        DespuesDeRemesasDisponibles?.Invoke();
        return remesas;
    }

    public decimal? Descontar(int idLote, int cantidad, TipoMovimientoLote tipo, int idUsuario)
    {
        AntesDeDescontar?.Invoke(idLote);
        var costo = _real.Descontar(idLote, cantidad, tipo, idUsuario);
        DespuesDeDescontar?.Invoke(idLote);
        return costo;
    }

    public void Restituir(int idLote, int cantidad, TipoMovimientoLote tipo, int idUsuario)
    {
        _real.Restituir(idLote, cantidad, tipo, idUsuario);
        DespuesDeRestituir?.Invoke(idLote);
    }

    public RemesaReservadaDto? Reservar(int idLote) => _real.Reservar(idLote);

    public void Bloquear(int idLote)
    {
        _real.Bloquear(idLote);
        DespuesDeBloquear?.Invoke(idLote);
    }

    public void Liberar(int idLote)
    {
        _real.Liberar(idLote);
        DespuesDeLiberar?.Invoke(idLote);
    }
}

/// <summary>El <see cref="IProveedores"/> real con una acción de la prueba alrededor de cada lectura.</summary>
internal sealed class ProveedoresObservados : IProveedores
{
    private IProveedores _real = null!;
    private int _lecturas;

    /// <summary>Recibe el número de lectura: 1 es la validación previa; 2, la que se hace con la orden insertada.</summary>
    public Action<int>? AntesDeObtener { get; init; }

    public Action<int>? DespuesDeObtener { get; init; }

    public ProveedoresObservados Sobre(IProveedores real)
    {
        _real = real;
        return this;
    }

    public IReadOnlyList<ProveedorDto> ProveedoresActivos() => _real.ProveedoresActivos();

    public ProveedorDto? ObtenerProveedor(int idProveedor)
    {
        var lectura = ++_lecturas;
        AntesDeObtener?.Invoke(lectura);
        var proveedor = _real.ObtenerProveedor(idProveedor);
        DespuesDeObtener?.Invoke(lectura);
        return proveedor;
    }
}
