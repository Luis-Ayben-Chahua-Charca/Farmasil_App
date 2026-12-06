using System.Globalization;
using System.Windows.Data;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.Vista.Comun;

/// <summary>
/// Muestra en un binding el rótulo de un valor de dominio (DEC-049). Solo delega en <see cref="EtiquetasDominio"/>,
/// que es el único lugar con los textos (DEC-100).
/// </summary>
[ValueConversion(typeof(object), typeof(string))]
public sealed class EtiquetaDominioConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return EtiquetasDominio.Rotulo(value);
    }

    /// <summary>Los rótulos son de solo lectura: el valor seleccionado se enlaza aparte.</summary>
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }
}
