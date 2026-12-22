namespace FarmasilApp.Modelo.USR;

/// <summary>
/// Consulta transversal de Usuarios (DEC-059, DEC-123). La usan Reportes de Ventas y Ventas para mostrar quién hizo cada venta (DEC-131).
/// Firma formal: matriz de interfaces, sección 5 bis. Es de solo lectura.
/// </summary>
public interface IUsuarios
{
    /// <summary>
    /// Nombre de usuario de cada cuenta, también de las inactivas, sin su hash, su rol ni su estado. Un identificador
    /// que no existe no aparece en el resultado.
    /// </summary>
    IReadOnlyDictionary<int, string> NombresDeUsuario(IReadOnlyCollection<int> ids);
}

/// <summary>Implementación de <see cref="IUsuarios"/> respaldada por <see cref="IUsuariosRepositorio"/>.</summary>
public sealed class UsuariosContrato : IUsuarios
{
    private readonly IUsuariosRepositorio _repositorio;

    public UsuariosContrato(IUsuariosRepositorio repositorio)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
    }

    public IReadOnlyDictionary<int, string> NombresDeUsuario(IReadOnlyCollection<int> ids)
    {
        ArgumentNullException.ThrowIfNull(ids);

        return ids.Count == 0 ? new Dictionary<int, string>() : _repositorio.Nombres(ids);
    }
}
