using System.Globalization;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;

namespace FarmasilApp.Pruebas.INV;

/// <summary>Acciones terapéuticas en memoria, que comparan sin mayúsculas ni tildes como la columna de SQL Server.</summary>
internal sealed class RepositorioDeAccionesFalso : IAccionesTerapeuticasRepositorio
{
    public RepositorioDeAccionesFalso(params string[] activas)
    {
        foreach (var nombre in activas)
        {
            Crear(nombre, EstadoRegistro.Activo);
        }
    }

    public List<AccionTerapeuticaDto> Acciones { get; } = new();

    public IReadOnlyList<AccionTerapeuticaDto> Consultar(string? nombre, EstadoRegistro? estado) => Acciones
        .Where(accion => nombre is null || accion.Nombre.Contains(nombre, StringComparison.CurrentCultureIgnoreCase))
        .Where(accion => estado is null || accion.Estado == estado)
        .OrderBy(accion => accion.Nombre, StringComparer.CurrentCultureIgnoreCase)
        .ToArray();

    public AccionTerapeuticaDto? BuscarPorNombre(string nombre) =>
        Acciones.SingleOrDefault(accion => string.Compare(
            accion.Nombre,
            nombre,
            CultureInfo.GetCultureInfo("es-ES"),
            CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) == 0);

    public int Crear(string nombre, EstadoRegistro estado)
    {
        var id = Acciones.Count + 1;
        Acciones.Add(new() { IdAccion = id, Nombre = nombre, Estado = estado });
        return id;
    }

    public void Actualizar(int idAccion, string nombre, EstadoRegistro estado)
    {
        var indice = Acciones.FindIndex(accion => accion.IdAccion == idAccion);
        Acciones[indice] = new() { IdAccion = idAccion, Nombre = nombre, Estado = estado };
    }

    public void Desactivar(int idAccion) =>
        Actualizar(idAccion, Acciones.Single(accion => accion.IdAccion == idAccion).Nombre, EstadoRegistro.Inactivo);
}
