namespace FarmasilApp.Modelo.RES;

public interface IRestriccionesRepositorio
{
    IReadOnlyList<RestriccionConsulta> Consultar(
        string? busqueda,
        string? tipo,
        string? estado);

    IReadOnlyList<RestriccionDto> RestriccionesActivas(int idProducto);

    int Crear(RestriccionEscritura restriccion);

    void Actualizar(int idRestriccion, RestriccionEscritura restriccion);

    void Desactivar(int idRestriccion);
}
