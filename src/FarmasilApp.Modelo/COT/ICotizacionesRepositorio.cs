namespace FarmasilApp.Modelo.COT;

/// <summary>Acceso a <c>TBL_COTIZACIONES_PROVEEDOR</c>.</summary>
public interface ICotizacionesRepositorio
{
    IReadOnlyList<CotizacionProveedor> Consultar();

    void Crear(int idProducto, int idProveedor, decimal precio, DateOnly fecha, string? promocion, int idUsuario);

    /// <summary>Corrige precio, fecha y promoción. Devuelve falso si la cotización ya no existe.</summary>
    bool Actualizar(int idCotizacion, decimal precio, DateOnly fecha, string? promocion);

    /// <summary>Baja física. Devuelve falso si la cotización ya no existe.</summary>
    bool Eliminar(int idCotizacion);
}
