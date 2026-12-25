using System.Windows;
using FarmasilApp.Modelo.Configuracion;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.Vista.Comun;

/// <summary>
/// Cambia los colores de la aplicación (DEC-147): reemplaza el primer diccionario de App.xaml por el del aspecto elegido. Las
/// pantallas abiertas se repintan solas, porque usan los colores con <c>DynamicResource</c>.
/// </summary>
public sealed class AspectoServicio : IAspectoServicio
{
    /// <summary>
    /// Pinta un elemento y su contenido con los colores de un aspecto que no es el de la aplicación. Lo usan las miniaturas
    /// de Configuración.
    /// </summary>
    public static readonly DependencyProperty MuestraProperty = DependencyProperty.RegisterAttached(
        "Muestra",
        typeof(Aspecto),
        typeof(AspectoServicio),
        new PropertyMetadata(null, (elemento, evento) =>
            ((FrameworkElement)elemento).Resources =
                evento.NewValue is Aspecto aspecto ? Colores(aspecto) : new ResourceDictionary()));

    public static Aspecto? GetMuestra(DependencyObject elemento) => (Aspecto?)elemento.GetValue(MuestraProperty);

    public static void SetMuestra(DependencyObject elemento, Aspecto? valor) => elemento.SetValue(MuestraProperty, valor);

    public void Aplicar(Aspecto aspecto)
    {
        ArgumentNullException.ThrowIfNull(aspecto);
        Application.Current.Resources.MergedDictionaries[0] = Colores(aspecto);
    }

    private static ResourceDictionary Colores(Aspecto aspecto) => new()
    {
        Source = new Uri(
            $"/FarmasilApp;component/Comun/Colores/{aspecto.Estilo}{(aspecto.ModoOscuro ? "Oscuro" : "Claro")}.xaml",
            UriKind.Relative),
    };
}
