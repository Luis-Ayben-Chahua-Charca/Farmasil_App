using FarmasilApp.Modelo.DEV;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FarmasilApp.Persistencia.DEV;

/// <summary>
/// Reemplaza la implementación simulada de <see cref="IDevoluciones"/> por la implementación SQL real (#105).
/// Se invoca después de <c>AgregarModelo</c>: <see cref="DevolucionesContrato"/> vive en Persistencia, que el Modelo no ve (DEC-069).
/// </summary>
public static class RegistroDevolucionesSql
{
    public static IServiceCollection AgregarDevolucionesSql(
        this IServiceCollection servicios)
    {
        ArgumentNullException.ThrowIfNull(servicios);

        servicios.Replace(
            ServiceDescriptor.Singleton<IDevoluciones>(
                proveedor => new DevolucionesContrato(
                    proveedor.GetRequiredService<OpcionesBaseDatos>())));

        return servicios;
    }
}
