using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.COT;

/// <summary>Opción de un combo de la pantalla. El identificador 0 es «Todos» o «Sin elegir».</summary>
public sealed record OpcionCotizacion(int Id, string Nombre);

/// <summary>Celda de precio de la comparativa; vacía si el proveedor no cotizó el medicamento.</summary>
public sealed record CeldaPrecio(string Texto, bool EsMejor);

/// <summary>Fila de <c>COT-TBL-COMPARATIVA-PRECIOS</c>, con su proveedor elegido (<c>COT-CMB-PROVEEDOR-SELECCIONADO</c>).</summary>
public sealed class FilaComparativa : ViewModelBase
{
    private readonly Action<int, int> _alElegir;
    private int _idProveedorElegido;

    public FilaComparativa(
        int idProducto,
        string medicamento,
        IReadOnlyList<CeldaPrecio> precios,
        IReadOnlyList<OpcionCotizacion> opciones,
        string mejorPrecio,
        int idProveedorElegido,
        Action<int, int> alElegir)
    {
        IdProducto = idProducto;
        Medicamento = medicamento;
        Precios = precios;
        Opciones = opciones;
        MejorPrecio = mejorPrecio;
        _idProveedorElegido = idProveedorElegido;
        _alElegir = alElegir;
    }

    public int IdProducto { get; }

    public string Medicamento { get; }

    public IReadOnlyList<CeldaPrecio> Precios { get; }

    public IReadOnlyList<OpcionCotizacion> Opciones { get; }

    public string MejorPrecio { get; }

    /// <summary>Empieza sin elegir: el sistema no decide la compra (ESP-0050).</summary>
    public int IdProveedorElegido
    {
        get => _idProveedorElegido;
        set
        {
            if (Establecer(ref _idProveedorElegido, value))
            {
                _alElegir(IdProducto, value);
            }
        }
    }
}
