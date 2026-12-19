namespace FarmasilApp.Modelo.COT;

/// <summary>Columna de la comparativa: un proveedor activo con alguna cotización vigente (DEC-121).</summary>
public sealed record ProveedorComparado(int IdProveedor, string Nombre);

/// <summary>Cotización vigente de un proveedor para un medicamento; sin valor si no lo ha cotizado.</summary>
public sealed record PrecioComparado(int IdProveedor, decimal? Precio, bool EsMejor);

/// <summary>Fila de la comparativa.</summary>
/// <param name="Precios">Uno por columna, en el mismo orden que <see cref="ComparativaPrecios.Proveedores"/>.</param>
/// <param name="Cotizantes">Los proveedores que se pueden elegir en la fila.</param>
/// <param name="MejorPrecio">Los nombres de quienes ofrecen el precio más bajo; varios si empatan.</param>
public sealed record FilaComparada(
    int IdProducto,
    string NombreMedicamento,
    IReadOnlyList<PrecioComparado> Precios,
    IReadOnlyList<ProveedorComparado> Cotizantes,
    string MejorPrecio);

/// <summary><c>COT-TBL-COMPARATIVA-PRECIOS</c> (ESP-0050).</summary>
public sealed record ComparativaPrecios(
    IReadOnlyList<ProveedorComparado> Proveedores,
    IReadOnlyList<FilaComparada> Filas);

/// <summary>Resultado de «Leer cotización»: el historial y la comparativa con los mismos filtros.</summary>
public sealed record ConsultaCotizaciones(
    IReadOnlyList<CotizacionConsulta> Historial,
    ComparativaPrecios Comparativa);
