using FarmasilApp.Modelo.LOT;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.LOT;

/// <summary>Mensaje de <c>LOT-MDL-CONFIRMAR-SUMA</c>: qué cambia al sumar unidades a una remesa ya registrada (DEC-135).</summary>
internal static class TextoSumaRemesa
{
    /// <param name="proveedorConservado">Nombre del proveedor de la remesa si se eligió otro en la ficha; si no, nulo.</param>
    public static string De(SumaRemesa suma, string? proveedorConservado)
    {
        ArgumentNullException.ThrowIfNull(suma);

        var parrafos = new List<string>
        {
            $"Esta remesa ya está registrada. Tiene {Unidades(suma.StockActual)} y se le sumarán {suma.UnidadesQueEntran}: " +
            $"quedará con {(long)suma.StockActual + suma.UnidadesQueEntran}.",
            Precios(suma),
        };

        if (proveedorConservado is not null)
        {
            parrafos.Add($"Conserva su proveedor, {proveedorConservado}, no el que eligió.");
        }

        if (suma.Bloqueada)
        {
            parrafos.Add("Está bloqueada por una devolución y seguirá bloqueada: estas unidades tampoco se podrán vender.");
        }

        parrafos.Add("¿Desea sumar las unidades?");
        return string.Join(Environment.NewLine + Environment.NewLine, parrafos);
    }

    private static string Precios(SumaRemesa suma)
    {
        var actuales = suma.PreciosActuales.Presentaciones().ToDictionary(p => p.Presentacion);
        var cambios = suma.PreciosNuevos.Presentaciones()
            .Where(nueva => actuales.GetValueOrDefault(nueva.Presentacion) != nueva)
            .Select(nueva => actuales.TryGetValue(nueva.Presentacion, out var actual)
                ? $"{Describir(actual)} pasa a {Describir(nueva)}"
                : $"{Describir(nueva)}, que antes no se vendía así")
            .ToArray();

        return cambios.Length == 0
            ? "Los precios no cambian."
            : string.Join(Environment.NewLine, cambios.Prepend("Cambian los precios:"));
    }

    private static string Describir(PresentacionDto presentacion) =>
        $"{EtiquetasDominio.PresentacionVendida(presentacion.Presentacion, presentacion.Unidades)} a {FormatoVisible.Moneda(presentacion.Precio)}";

    private static string Unidades(int cantidad) => cantidad == 1 ? "1 unidad" : $"{cantidad} unidades";
}
