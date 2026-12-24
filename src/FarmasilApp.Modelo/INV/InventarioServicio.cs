using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.Seguridad;

namespace FarmasilApp.Modelo.INV;

/// <summary>
/// Servicio de aplicación de Inventario.
/// Implementa ESP-0005, ESP-0006, ESP-0007 y ESP-0008.
/// </summary>
public sealed class InventarioServicio
{
    public const int LongitudMaximaNombre = 100;

    public const string CodigoYaNoExiste = "El código de barras ya no está registrado. Vuelva a consultar el producto.";

    private readonly IInventarioRepositorio _repositorio;
    private readonly IProveedores _proveedores;
    private readonly ISesion _sesion;

    public InventarioServicio(
        IInventarioRepositorio repositorio,
        IProveedores proveedores,
        ISesion sesion)
    {
        _repositorio = repositorio
            ?? throw new ArgumentNullException(nameof(repositorio));

        _proveedores = proveedores
            ?? throw new ArgumentNullException(nameof(proveedores));

        _sesion = sesion
            ?? throw new ArgumentNullException(nameof(sesion));
    }

    public IReadOnlyList<ProductoInventario> Consultar(
        string? busqueda,
        int? idProveedor,
        int? idAccion)
    {
        ExigirAcceso();

        return _repositorio.Consultar(
            Normalizar(busqueda),
            idProveedor,
            idAccion);
    }

    /// <summary>
    /// Proveedores usados por el filtro de consulta.
    /// Los identificadores salen de Inventario y el nombre de IProveedores.
    /// </summary>
    public IReadOnlyList<ProveedorFiltro> ObtenerProveedores()
    {
        ExigirAcceso();

        return _repositorio.ObtenerProveedores()
            .Select(idProveedor => new ProveedorFiltro
            {
                IdProveedor = idProveedor,
                Nombre = _proveedores.ObtenerProveedor(idProveedor)?.RazonSocial
                    ?? $"Proveedor {idProveedor}",
            })
            .ToArray();
    }

    /// <summary>
    /// Proveedores disponibles para registrar o modificar un producto.
    /// Inventario consume IProveedores y no consulta TBL_PROVEEDORES directamente.
    /// </summary>
    public IReadOnlyList<ProveedorDto> ObtenerProveedoresActivos()
    {
        ExigirAcceso();
        return _proveedores.ProveedoresActivos();
    }

    /// <summary>
    /// Acciones usadas por el filtro de consulta: las que tiene algún producto, también las inactivas (DEC-136).
    /// </summary>
    public IReadOnlyList<AccionTerapeuticaDto> ObtenerAccionesTerapeuticas()
    {
        ExigirAcceso();
        return _repositorio.ObtenerAccionesTerapeuticas();
    }

    /// <summary>
    /// ESP-0005 - Creación del producto.
    /// </summary>
    public int Crear(
        string? nombre,
        IReadOnlyCollection<int>? idsAcciones,
        int? idProveedor,
        int stockMinimo)
    {
        _sesion.ExigirRol(Rol.Administrador);

        var producto = ValidarProducto(
            nombre,
            idsAcciones,
            idProveedor,
            stockMinimo);

        return _repositorio.Crear(producto);
    }

    /// <summary>
    /// ESP-0007 - Actualización del producto.
    /// </summary>
    public void Actualizar(
        int idProducto,
        string? nombre,
        IReadOnlyCollection<int>? idsAcciones,
        int? idProveedor,
        int stockMinimo)
    {
        _sesion.ExigirRol(Rol.Administrador);

        if (idProducto <= 0)
        {
            throw new ReglaDeNegocioException(
                "Seleccione un producto para actualizar.");
        }

        var producto = ValidarProducto(
            nombre,
            idsAcciones,
            idProveedor,
            stockMinimo);

        _repositorio.Actualizar(idProducto, producto);
    }

    /// <summary>
    /// ESP-0008 - Baja condicional.
    /// La base de datos decide si el registro se elimina físicamente
    /// o debe quedar Descontinuado.
    /// </summary>
    public ResultadoBajaProducto DarDeBaja(int idProducto)
    {
        _sesion.ExigirRol(Rol.Administrador);

        if (idProducto <= 0)
        {
            throw new ReglaDeNegocioException(
                "Seleccione un producto para dar de baja.");
        }

        return _repositorio.DarDeBaja(idProducto);
    }

    /// <summary>Códigos de barras del medicamento, para <c>INV-TBL-CODIGOS-BARRAS</c> (ESP-0006, DEC-137).</summary>
    public IReadOnlyList<CodigoBarrasDto> CodigosDe(int idProducto)
    {
        ExigirAcceso();
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idProducto);
        return _repositorio.CodigosDe(idProducto);
    }

    /// <summary>
    /// ESP-0007 - Corrige el código, el tipo o la marca de un código de barras (DEC-137). El medicamento no se cambia: si
    /// el código está en otro, se quita y se registra de nuevo con la remesa.
    /// </summary>
    public void ActualizarCodigo(
        string? codigo,
        string? codigoNuevo,
        TipoMedicamento? tipo,
        string? marca)
    {
        _sesion.ExigirRol(Rol.Administrador);

        var actual = ExigirCodigo(codigo);
        var nuevo = ReglaCodigoBarras.Validar(codigoNuevo);
        var (tipoValido, marcaValida) = ReglaTipoYMarca.Validar(tipo, marca);

        if (!string.Equals(actual, nuevo, StringComparison.OrdinalIgnoreCase)
            && _repositorio.BuscarCodigo(nuevo) is { } registrado)
        {
            throw new ReglaDeNegocioException(ReglaCodigoBarras.YaRegistrado(registrado));
        }

        if (!_repositorio.ActualizarCodigo(actual, nuevo, tipoValido, marcaValida))
        {
            throw new ReglaDeNegocioException(CodigoYaNoExiste);
        }
    }

    /// <summary>ESP-0007 - Quita un código de barras (DEC-137). No cambia las remesas, que no guardan el código.</summary>
    public void QuitarCodigo(string? codigo)
    {
        _sesion.ExigirRol(Rol.Administrador);

        if (!_repositorio.QuitarCodigo(ExigirCodigo(codigo)))
        {
            throw new ReglaDeNegocioException(CodigoYaNoExiste);
        }
    }

    // ESP-0006: consultan los dos roles, con sesión iniciada.
    private void ExigirAcceso() => _sesion.ExigirAlgunRol(Rol.Administrador, Rol.Tecnico);

    private static string ExigirCodigo(string? codigo) =>
        string.IsNullOrWhiteSpace(codigo)
            ? throw new ReglaDeNegocioException("Seleccione un código de barras.")
            : codigo;

    private ProductoEscritura ValidarProducto(
        string? nombre,
        IReadOnlyCollection<int>? idsAcciones,
        int? idProveedor,
        int stockMinimo)
    {
        var nombreNormalizado = ValidarTexto(
            nombre,
            LongitudMaximaNombre,
            "El nombre del producto es obligatorio.",
            "El nombre del producto supera la longitud permitida.");

        // Que una acción nueva para el producto esté activa lo comprueba el repositorio, en la transacción que lo guarda.
        if (idsAcciones is null || idsAcciones.Count == 0)
        {
            throw new ReglaDeNegocioException(MensajesAccionesTerapeuticas.SinAcciones);
        }

        if (stockMinimo < 0)
        {
            throw new ReglaDeNegocioException(
                "El stock mínimo debe ser mayor o igual a cero.");
        }

        if (idProveedor is null || idProveedor <= 0)
        {
            throw new ReglaDeNegocioException(
                "Seleccione un proveedor.");
        }

        var proveedorActivo = _proveedores.ProveedoresActivos()
            .Any(p => p.IdProveedor == idProveedor.Value);

        if (!proveedorActivo)
        {
            throw new ReglaDeNegocioException(
                "El proveedor seleccionado no está activo.");
        }

        return new ProductoEscritura
        {
            Nombre = nombreNormalizado,
            IdsAcciones = idsAcciones.Distinct().ToArray(),
            IdProveedor = idProveedor.Value,
            StockMinimo = stockMinimo,
        };
    }

    private static string ValidarTexto(
        string? valor,
        int longitudMaxima,
        string mensajeVacio,
        string mensajeLongitud)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new ReglaDeNegocioException(mensajeVacio);
        }

        var normalizado = valor.Trim();

        if (normalizado.Length > longitudMaxima)
        {
            throw new ReglaDeNegocioException(mensajeLongitud);
        }

        return normalizado;
    }

    private static string? Normalizar(string? valor)
    {
        return string.IsNullOrWhiteSpace(valor)
            ? null
            : valor.Trim();
    }
}
