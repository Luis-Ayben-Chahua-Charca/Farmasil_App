using System.Globalization;
using System.Windows.Data;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.Vista.Comun;

/// <summary>
/// Muestra en un binding el código visible del medicamento («PROD-00842», DEC-048) a partir de su identificador. Solo
/// delega en <see cref="CodigoVisible"/>, que es el único lugar con el formato (DEC-100).
/// </summary>
[ValueConversion(typeof(int), typeof(string))]
public sealed class CodigoProductoConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is int idProducto ? CodigoVisible.Producto(idProducto) : null;
    }

    /// <summary>El código es de solo lectura: no se vuelve al identificador.</summary>
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }
}
