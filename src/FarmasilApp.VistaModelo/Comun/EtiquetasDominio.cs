using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.Configuracion;
using FarmasilApp.Modelo.DEV;

namespace FarmasilApp.VistaModelo.Comun;

/// <summary>
/// Rótulos que la interfaz muestra para los valores de dominio cerrado (DEC-049, DEC-100). Es el único lugar con
/// esos textos: las VistaModelos y el convertidor de la Vista los toman de aquí.
/// </summary>
/// <remarks>
/// Trabaja sobre los <c>enum</c> del Modelo, no sobre el literal de la base: los literales almacenados sin tilde
/// (DEC-031) siguen en Persistencia. La conversión va en los dos sentidos, para los combos de filtro que muestran el
/// rótulo y necesitan volver al valor.
/// </remarks>
public static class EtiquetasDominio
{
    private static readonly IReadOnlyDictionary<Enum, string> RotulosPorValor = new Dictionary<Enum, string>
    {
        [Rol.Administrador] = "Administrador",
        [Rol.Tecnico] = "Técnico",
        [EstadoLote.Disponible] = "Disponible",
        [EstadoLote.BloqueadoPorDevolucion] = "Bloqueado por devolución",
        [EstadoLote.Agotado] = "Agotado",
        [TipoMedicamento.Generico] = "Genérico",
        [TipoMedicamento.Comercial] = "Comercial",
        [TipoMovimientoLote.Restitucion] = "Restitución",
        [TipoMovimientoLote.Devolucion] = "Devolución",
        [MotivoBaja.RetiroSanitario] = "Retiro sanitario",
        [MotivoBaja.ErrorDeRegistro] = "Error de registro",
        [Presentacion.Unidad] = "Unidad",
        [Presentacion.Blister] = "Blíster",
        [Presentacion.Caja] = "Caja",
        [OrigenReabastecimiento.Automatico] = "Automático",
        [OrigenReabastecimiento.Manual] = "Manual",
        [EstiloAspecto.Azul] = "Azul y blanco",
        [EstiloAspecto.Violeta] = "Violeta Reumed",
        [EstiloAspecto.Marron] = "Marrón",
    };

    /// <summary>Rótulo de un valor de dominio. Un valor sin rótulo propio se muestra con su nombre.</summary>
    public static string Rotulo(Enum valor)
    {
        ArgumentNullException.ThrowIfNull(valor);
        return RotulosPorValor.TryGetValue(valor, out var rotulo) ? rotulo : valor.ToString();
    }

    /// <summary>
    /// Rótulo de cualquier valor enlazado: los <c>enum</c> con su rótulo, el motivo de devolución con su tilde, una línea
    /// vendida con su presentación, el resto con su texto y <c>null</c> como texto vacío. Lo usa el convertidor de la Vista.
    /// </summary>
    public static string Rotulo(object? valor)
    {
        return valor switch
        {
            null => string.Empty,
            Enum enumerado => Rotulo(enumerado),
            OrdenDevolucion.MotivoPorDepuracionDeError => "Por Depuración de Error",
            IVendidoPorPresentacion linea => PresentacionVendida(linea.Presentacion, linea.UnidadesPorPresentacion),
            _ => valor.ToString() ?? string.Empty,
        };
    }

    /// <summary>
    /// Presentación con las unidades que trae: «Unidad», «Blíster de 10», «Caja de 100» (DEC-135). Las unidades se dicen
    /// siempre porque cambian entre remesas.
    /// </summary>
    public static string PresentacionVendida(Presentacion presentacion, int unidades) =>
        presentacion == Presentacion.Unidad ? Rotulo(presentacion) : $"{Rotulo(presentacion)} de {unidades}";

    /// <summary>Rótulos de todos los valores del dominio, en el orden en que los declara el <c>enum</c>.</summary>
    public static IReadOnlyList<string> Rotulos<TEnum>()
        where TEnum : struct, Enum
    {
        return Enum.GetValues<TEnum>().Select(valor => Rotulo(valor)).ToArray();
    }

    /// <summary>Vuelve del rótulo al valor. Devuelve <c>false</c> si el texto no es el rótulo de ningún valor.</summary>
    public static bool TryValor<TEnum>(string? rotulo, out TEnum valor)
        where TEnum : struct, Enum
    {
        foreach (var candidato in Enum.GetValues<TEnum>())
        {
            if (string.Equals(Rotulo(candidato), rotulo, StringComparison.Ordinal))
            {
                valor = candidato;
                return true;
            }
        }

        valor = default;
        return false;
    }
}
