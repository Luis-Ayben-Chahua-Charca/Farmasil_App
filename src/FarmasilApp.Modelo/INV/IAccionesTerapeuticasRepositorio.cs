using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.INV;

/// <summary>Operaciones de persistencia de las acciones terapéuticas (ESP-0053 a ESP-0056). Ninguna las borra.</summary>
public interface IAccionesTerapeuticasRepositorio
{
    /// <summary>
    /// Acciones por nombre, con cuántos medicamentos las tienen. El nombre se busca como parte del texto, sin distinguir
    /// mayúsculas ni tildes; un criterio nulo no filtra.
    /// </summary>
    IReadOnlyList<AccionTerapeuticaDto> Consultar(string? nombre, EstadoRegistro? estado);

    /// <summary>Acción con ese nombre, sin distinguir mayúsculas ni tildes, o <c>null</c> si no existe.</summary>
    AccionTerapeuticaDto? BuscarPorNombre(string nombre);

    /// <exception cref="ReglaDeNegocioException">Otra sesión registró antes el mismo nombre.</exception>
    int Crear(string nombre, EstadoRegistro estado);

    /// <exception cref="ReglaDeNegocioException">Otra sesión registró antes el mismo nombre.</exception>
    void Actualizar(int idAccion, string nombre, EstadoRegistro estado);

    void Desactivar(int idAccion);
}
