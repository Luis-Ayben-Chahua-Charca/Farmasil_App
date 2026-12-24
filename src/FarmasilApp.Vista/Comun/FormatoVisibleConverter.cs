using System.Globalization;
using System.Windows.Data;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.Vista.Comun;

/// <summary>
/// Muestra en un binding una fecha, un monto o una lista de textos con el formato común de la interfaz (DEC-101). El parámetro elige qué se
/// muestra: <c>Fecha</c>, <c>FechaHora</c>, <c>Monto</c>, <c>MontoExacto</c> o <c>Moneda</c>. Solo delega en <see cref="FormatoVisible"/>,
/// que es el único lugar con los patrones; aquí no hay ninguno.
/// </summary>
public sealed class FormatoVisibleConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var formato = parameter as string;
        return value switch
        {
            null => null,
            DateOnly fecha => FormatoVisible.Fecha(fecha),
            DateTime fecha when formato == "FechaHora" => FormatoVisible.FechaHora(fecha),
            DateTime fecha => FormatoVisible.Fecha(fecha),
            decimal monto when formato == "Moneda" => FormatoVisible.Moneda(monto),
            decimal monto when formato == "MontoExacto" => FormatoVisible.MontoExacto(monto),
            decimal monto => FormatoVisible.Monto(monto),
            IEnumerable<string> textos => FormatoVisible.Lista(textos),
            _ => System.Convert.ToString(value, FormatoVisible.Cultura),
        };
    }

    /// <summary>El formato es de solo lectura: los montos que se escriben los lee la VistaModelo.</summary>
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }
}
