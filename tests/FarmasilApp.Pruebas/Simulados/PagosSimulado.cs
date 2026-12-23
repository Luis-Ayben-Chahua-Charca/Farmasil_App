using FarmasilApp.Modelo.PAG;

namespace FarmasilApp.Pruebas;

/// <summary>
/// Doble de <see cref="IPagos"/> para las pruebas sin base de datos.
/// Devuelve siempre los métodos de database/002_datos_prueba.sql, con los mismos ids
/// (los que tiene una base recién creada). No tiene estado.
/// </summary>
internal sealed class PagosSimulado : IPagos
{
    private static readonly IReadOnlyList<MetodoPagoDto> Activos = Array.AsReadOnly(new[]
    {
        new MetodoPagoDto { IdMetodoPago = 1, Nombre = "Efectivo" },
        new MetodoPagoDto { IdMetodoPago = 2, Nombre = "Yape" },
    });

    public IReadOnlyList<MetodoPagoDto> MetodosActivos()
    {
        return Activos;
    }

    /// <summary>El 3 está inactivo: tiene nombre, pero no figura en <see cref="MetodosActivos"/>.</summary>
    public IReadOnlyDictionary<int, string> NombresDeMetodos(IReadOnlyCollection<int> ids) =>
        Activos.Append(new MetodoPagoDto { IdMetodoPago = 3, Nombre = "Plin" })
            .Where(metodo => ids.Contains(metodo.IdMetodoPago))
            .ToDictionary(metodo => metodo.IdMetodoPago, metodo => metodo.Nombre);
}
