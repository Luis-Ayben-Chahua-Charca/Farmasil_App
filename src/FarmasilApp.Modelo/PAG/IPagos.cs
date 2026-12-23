namespace FarmasilApp.Modelo.PAG;

/// <summary>
/// Interfaz provista por Métodos de Pago. La usa Ventas para el combo de método de pago (ESP-0001) y para
/// mostrar con qué se pagó cada venta registrada (ESP-0002).
/// Firma formal: matriz de interfaces, sección 5 bis (DEC-069).
/// </summary>
public interface IPagos
{
    /// <summary>Métodos de pago con estado 'Activo', en el orden de su identificador.</summary>
    IReadOnlyList<MetodoPagoDto> MetodosActivos();

    /// <summary>
    /// Nombre de cada método de pago, también de los inactivos (DEC-140). Un identificador que no existe no aparece en el
    /// resultado.
    /// </summary>
    IReadOnlyDictionary<int, string> NombresDeMetodos(IReadOnlyCollection<int> ids);
}
