using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;

namespace FarmasilApp.Pruebas.INV;

/// <summary>
/// Repositorio de Inventario de prueba.
/// Guarda las operaciones recibidas para verificar al servicio sin usar SQL Server.
/// </summary>
internal sealed class RepositorioDeInventarioFalso : IInventarioRepositorio
{
    public List<int> IdsDeProveedor { get; } = new();

    /// <summary>Acciones que tiene algún producto, para el filtro.</summary>
    public List<AccionTerapeuticaDto> Acciones { get; } = new();

    /// <summary>Lo que devuelve la consulta, sin aplicar los criterios.</summary>
    public List<ProductoInventario> Productos { get; } = new();

    public bool FallaAlObtenerProveedores { get; set; }

    public (string? Busqueda, int? IdProveedor, int? IdAccion)?
        UltimaConsulta { get; private set; }

    public ProductoEscritura? UltimoProductoCreado { get; private set; }

    public int IdProductoCreado { get; set; } = 100;

    public (int IdProducto, ProductoEscritura Producto)?
        UltimaActualizacion { get; private set; }

    public int? UltimaBaja { get; private set; }

    public ResultadoBajaProducto ResultadoBajaADevolver { get; set; } =
        ResultadoBajaProducto.Descontinuado;

    public IReadOnlyList<ProductoInventario> Consultar(
        string? busqueda,
        int? idProveedor,
        int? idAccion)
    {
        UltimaConsulta = (
            busqueda,
            idProveedor,
            idAccion);

        return Productos.ToArray();
    }

    public IReadOnlyList<int> ObtenerProveedores()
    {
        if (FallaAlObtenerProveedores)
        {
            throw new InvalidOperationException(
                "Falla simulada de la base de datos.");
        }

        return IdsDeProveedor;
    }

    public IReadOnlyList<AccionTerapeuticaDto> ObtenerAccionesTerapeuticas() =>
        Acciones;

    public int Crear(ProductoEscritura producto)
    {
        UltimoProductoCreado = producto;
        return IdProductoCreado;
    }

    public void Actualizar(
        int idProducto,
        ProductoEscritura producto)
    {
        UltimaActualizacion = (
            idProducto,
            producto);
    }

    public ResultadoBajaProducto DarDeBaja(int idProducto)
    {
        UltimaBaja = idProducto;
        return ResultadoBajaADevolver;
    }

    /// <summary>Códigos de barras guardados (DEC-137).</summary>
    public List<CodigoBarrasDto> Codigos { get; } = new();

    public IReadOnlyList<CodigoBarrasDto> CodigosDe(int idProducto) =>
        Codigos.Where(codigo => codigo.IdProducto == idProducto).ToArray();

    public CodigoBarrasDto? BuscarCodigo(string codigo) =>
        Codigos.SingleOrDefault(registrado => registrado.Codigo == codigo);

    public CodigoBarrasDto? ReservarCodigo(string codigo) => BuscarCodigo(codigo);

    public void AgregarCodigo(string codigo, int idProducto, TipoMedicamento tipo, string? marca) =>
        Codigos.Add(new() { Codigo = codigo, IdProducto = idProducto, Tipo = tipo, Marca = marca });

    public bool ActualizarCodigo(string codigo, string codigoNuevo, TipoMedicamento tipo, string? marca)
    {
        if (BuscarCodigo(codigo) is not { } actual)
        {
            return false;
        }

        Codigos.Remove(actual);
        AgregarCodigo(codigoNuevo, actual.IdProducto, tipo, marca);
        return true;
    }

    public bool QuitarCodigo(string codigo) => Codigos.RemoveAll(registrado => registrado.Codigo == codigo) == 1;
}
