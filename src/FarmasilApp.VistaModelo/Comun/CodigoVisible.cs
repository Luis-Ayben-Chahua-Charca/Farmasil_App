using System.Globalization;

namespace FarmasilApp.VistaModelo.Comun;

/// <summary>
/// Códigos visibles que la interfaz muestra en lugar del identificador interno (DEC-048, DEC-100). El formato lo fija
/// la guía de nomenclatura (`diseno/06-guia-nomenclatura-mockups.md`, sección 3.3): un código visible es la
/// presentación del identificador, no un dato que se guarde.
/// </summary>
public static class CodigoVisible
{
    /// <summary>
    /// Código del medicamento: «PROD-» y el identificador con al menos cinco dígitos (<c>PROD-00842</c>). Si el número
    /// tiene más dígitos, se muestra completo.
    /// </summary>
    public static string Producto(int idProducto)
    {
        return "PROD-" + idProducto.ToString("D5", CultureInfo.InvariantCulture);
    }
}
