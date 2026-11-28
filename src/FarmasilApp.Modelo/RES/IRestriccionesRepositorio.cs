namespace FarmasilApp.Modelo.RES;

public interface IRestriccionesRepositorio
{
    /// <summary>Lee los datos propios de RES; el servicio incorpora el nombre mediante IInventario.</summary>
    IReadOnlyList<RestriccionConsulta> Consultar(
        string? tipo,
        string? estado);

    IReadOnlyList<RestriccionDto> RestriccionesActivas(int idProducto);

    int Crear(RestriccionEscritura restriccion);

    void Actualizar(int idRestriccion, RestriccionEscritura restriccion);

    void Desactivar(int idRestriccion);
}
