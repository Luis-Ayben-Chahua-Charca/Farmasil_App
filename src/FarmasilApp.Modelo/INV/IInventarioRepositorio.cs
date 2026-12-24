using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.INV;

/// <summary>
/// Operaciones de persistencia del módulo de Inventario.
/// </summary>
public interface IInventarioRepositorio
{
    IReadOnlyList<ProductoInventario> Consultar(
        string? busqueda,
        int? idProveedor,
        int? idAccion);

    IReadOnlyList<int> ObtenerProveedores();

    /// <summary>Acciones que tiene algún producto, por nombre, también las inactivas (DEC-136).</summary>
    IReadOnlyList<AccionTerapeuticaDto> ObtenerAccionesTerapeuticas();

    /// <summary>
    /// ESP-0005. Registra el producto como Disponible y devuelve
    /// el identificador generado por SQL Server.
    /// </summary>
    /// <exception cref="ReglaDeNegocioException">Una de las acciones está inactiva.</exception>
    int Crear(ProductoEscritura producto);

    /// <summary>
    /// ESP-0007. Actualiza los datos editables del producto.
    /// El identificador permanece intacto.
    /// </summary>
    /// <exception cref="ReglaDeNegocioException">Una acción que el producto no tenía está inactiva.</exception>
    void Actualizar(
        int idProducto,
        ProductoEscritura producto);

    /// <summary>
    /// ESP-0008. Baja condicional según DEC-009 y DEC-029.
    /// </summary>
    ResultadoBajaProducto DarDeBaja(int idProducto);

    /// <summary>Códigos de barras del medicamento, por tipo, marca y código (DEC-137).</summary>
    IReadOnlyList<CodigoBarrasDto> CodigosDe(int idProducto);

    /// <summary>Código de barras registrado, o <c>null</c> si no existe.</summary>
    CodigoBarrasDto? BuscarCodigo(string codigo);

    /// <summary>
    /// Como <see cref="BuscarCodigo"/>, en la transacción de quien llama (DEC-094): nadie más puede registrar ni cambiar
    /// ese código hasta que termine, aunque todavía no exista.
    /// </summary>
    CodigoBarrasDto? ReservarCodigo(string codigo);

    /// <summary>Inserta el código en la transacción de quien llama, después de <see cref="ReservarCodigo"/>.</summary>
    void AgregarCodigo(string codigo, int idProducto, TipoMedicamento tipo, string? marca);

    /// <summary>
    /// Cambia el código, el tipo y la marca de un código registrado; el medicamento no cambia. Devuelve <c>false</c> si ya
    /// no existe.
    /// </summary>
    bool ActualizarCodigo(string codigo, string codigoNuevo, TipoMedicamento tipo, string? marca);

    /// <summary>Borra el código. Devuelve <c>false</c> si ya no existe.</summary>
    bool QuitarCodigo(string codigo);
}
