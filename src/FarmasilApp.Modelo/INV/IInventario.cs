using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.INV;

/// <summary>
/// Interfaz provista por Inventario. La usan Restricciones de Venta, Lotes, Reabastecimiento y Comparación de Precios.
/// Firma formal: matriz de interfaces, sección 5 bis (DEC-069).
/// </summary>
public interface IInventario
{
    /// <summary>Todos los medicamentos del catálogo, también los descontinuados, por identificador.</summary>
    IReadOnlyList<MedicamentoDto> Medicamentos();

    /// <summary>Medicamento con ese identificador o <c>null</c> si no existe.</summary>
    /// <exception cref="ArgumentOutOfRangeException">El identificador no es positivo.</exception>
    MedicamentoDto? ObtenerMedicamento(int idProducto);

    /// <summary>Medicamento, tipo y marca de ese código de barras, o <c>null</c> si no está registrado (DEC-137).</summary>
    /// <exception cref="ReglaDeNegocioException">El código está vacío o es muy largo.</exception>
    CodigoBarrasDto? BuscarCodigo(string codigo);

    /// <summary>
    /// Registra el código de barras de ese medicamento, tipo y marca (DEC-137). No hace nada si ya estaba registrado así.
    /// Participa de la transacción que tenga abierta quien la llama y falla si no hay una (DEC-069, DEC-094). No comprueba
    /// el rol: le corresponde a quien la llama.
    /// </summary>
    /// <exception cref="ReglaDeNegocioException">
    /// El código, el tipo o la marca no son válidos, o el código ya es de otro medicamento, tipo o marca.
    /// </exception>
    void RegistrarCodigo(string codigo, int idProducto, TipoMedicamento tipo, string? marca);
}
