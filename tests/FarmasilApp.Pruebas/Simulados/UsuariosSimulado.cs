using FarmasilApp.Modelo.USR;

namespace FarmasilApp.Pruebas;

/// <summary>Doble de <see cref="IUsuarios"/> con las dos cuentas de database/002_datos_prueba.sql, con los mismos ids.</summary>
internal sealed class UsuariosSimulado : IUsuarios
{
    private static readonly Dictionary<int, string> Cuentas = new() { [1] = "admin_prueba", [2] = "tecnico_prueba" };

    public IReadOnlyDictionary<int, string> NombresDeUsuario(IReadOnlyCollection<int> ids) =>
        Cuentas.Where(cuenta => ids.Contains(cuenta.Key)).ToDictionary(cuenta => cuenta.Key, cuenta => cuenta.Value);
}
