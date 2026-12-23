using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace FarmasilApp.Vista.COT;

/// <summary>
/// Reparto del ancho de <c>COT-TBL-COMPARATIVA-PRECIOS</c> (HAL-077, DEC-142). Cada columna pesa lo que su ancho mínimo,
/// así todas crecen en la misma proporción; si los mínimos no caben, la matriz se desplaza.
/// </summary>
/// <remarks>
/// Los pesos se repiten en las columnas del XAML: 105 para el medicamento, 92 por proveedor, 90 para «Mejor Precio» y
/// 122 para el proveedor elegido.
/// </remarks>
public sealed class AnchoMatriz : IMultiValueConverter, IValueConverter
{
    private const double AnchoProveedor = 92;
    private const double AnchoFijas = 105 + 90 + 122;

    /// <summary>Ancho de la matriz: el visible o, si es mayor, la suma de los mínimos.</summary>
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture) =>
        values is [double visible, int proveedores]
            ? Math.Max(visible, AnchoFijas + (AnchoProveedor * proveedores))
            : DependencyProperty.UnsetValue;

    /// <summary>Peso de la columna de los precios, según cuántos proveedores haya.</summary>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        new GridLength(value is int proveedores ? AnchoProveedor * proveedores : 0, GridUnitType.Star);

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
