using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.COT;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.REA;
using FarmasilApp.Modelo.Seguridad;

namespace FarmasilApp.Pruebas.COT;

/// <summary>
/// Datos en memoria de las pruebas de COT: tres medicamentos (el 3, descontinuado), dos proveedores activos (1 y 2) y
/// uno de baja (3).
/// </summary>
internal sealed class EscenarioCotizaciones : ICotizacionesRepositorio, IInventario, IProveedores, IReabastecimiento,
    IArchivoCotizaciones, IEscritorPedido
{
    public static readonly DateOnly Hoy = new(2026, 12, 18);

    private int _siguiente = 1;

    public List<CotizacionProveedor> Cotizaciones { get; } = new();

    public List<ItemReabastecimientoDto> PorReponer { get; } = new();

    public List<(string Nombre, string Contenido)> Archivos { get; } = new();

    /// <summary>Lo que se mandó escribir en cada PDF.</summary>
    public List<ContenidoPedido> Pedidos { get; } = new();

    public HashSet<int> ProveedoresDeBaja { get; } = new() { 3 };

    public CotizacionesServicio Servicio(Rol rol = Rol.Administrador) =>
        new(this, this, this, this, this, this, new SesionSimulada(rol), new RelojFijo(Hoy));

    public int Cotizar(int idProducto, int idProveedor, decimal precio, DateOnly? fecha = null)
    {
        var id = _siguiente++;
        Cotizaciones.Add(new CotizacionProveedor(id, idProducto, idProveedor, precio, fecha ?? Hoy, null));
        return id;
    }

    public void Reponer(int idProducto, int cantidad) =>
        PorReponer.Add(new ItemReabastecimientoDto { IdProducto = idProducto, CantidadSugerida = cantidad });

    IReadOnlyList<CotizacionProveedor> ICotizacionesRepositorio.Consultar() => Cotizaciones.ToArray();

    public void Crear(int idProducto, int idProveedor, decimal precio, DateOnly fecha, string? promocion, int idUsuario) =>
        Cotizaciones.Add(new CotizacionProveedor(_siguiente++, idProducto, idProveedor, precio, fecha, promocion));

    public bool Actualizar(int idCotizacion, decimal precio, DateOnly fecha, string? promocion)
    {
        var i = Cotizaciones.FindIndex(c => c.IdCotizacion == idCotizacion);
        if (i < 0)
        {
            return false;
        }

        Cotizaciones[i] = Cotizaciones[i] with { Precio = precio, Fecha = fecha, Promocion = promocion };
        return true;
    }

    public bool Eliminar(int idCotizacion) => Cotizaciones.RemoveAll(c => c.IdCotizacion == idCotizacion) == 1;

    public IReadOnlyList<MedicamentoDto> Medicamentos() => new[]
    {
        Medicamento(1, "Paracetamol", EstadoProducto.Disponible),
        Medicamento(2, "Amoxicilina", EstadoProducto.Disponible),
        Medicamento(3, "Loratadina", EstadoProducto.Descontinuado),
    };

    public MedicamentoDto? ObtenerMedicamento(int idProducto) =>
        Medicamentos().SingleOrDefault(m => m.IdProducto == idProducto);

    public CodigoBarrasDto? BuscarCodigo(string codigo) => throw new NotSupportedException();

    public void RegistrarCodigo(string codigo, int idProducto, TipoMedicamento tipo, string? marca) =>
        throw new NotSupportedException();

    public IReadOnlyList<ProveedorDto> ProveedoresActivos() =>
        new[] { 1, 2, 3 }.Where(id => !ProveedoresDeBaja.Contains(id)).Select(id => ObtenerProveedor(id)!).ToArray();

    public ProveedorDto? ObtenerProveedor(int idProveedor) => idProveedor is < 1 or > 3
        ? null
        : new ProveedorDto
        {
            IdProveedor = idProveedor,
            RazonSocial = new[] { "Bayer", "Genfar", "Portugal" }[idProveedor - 1],
            Estado = ProveedoresDeBaja.Contains(idProveedor) ? EstadoRegistro.Inactivo : EstadoRegistro.Activo,
        };

    public IReadOnlyList<ItemReabastecimientoDto> ListaReabastecimiento() => PorReponer;

    public string Guardar(string nombreArchivo, string contenido)
    {
        Archivos.Add((nombreArchivo, contenido));
        return nombreArchivo;
    }

    public string GuardarPdf(string nombreArchivo, Action<Stream> escribir)
    {
        using var destino = new MemoryStream();
        escribir(destino);
        Archivos.Add((nombreArchivo, "PDF"));
        return nombreArchivo;
    }

    public void Escribir(ContenidoPedido contenido, Stream destino) => Pedidos.Add(contenido);

    private static MedicamentoDto Medicamento(int id, string nombre, EstadoProducto estado) =>
        new() { IdProducto = id, Nombre = nombre, Estado = estado };
}
