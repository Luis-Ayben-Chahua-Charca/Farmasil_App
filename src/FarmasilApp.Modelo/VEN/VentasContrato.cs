using FarmasilApp.Modelo.LOT;

namespace FarmasilApp.Modelo.VEN;

/// <summary>
/// Implementación real de <see cref="IVentas"/>, respaldada por <see cref="IVentasRepositorio"/>: Documentación
/// Tributaria y Reportes ven las ventas registradas sin leer las tablas de VEN (DEC-069). El nombre del medicamento y el
/// número de lote de cada línea los da <see cref="ILotes"/> (DEC-110). Reemplaza a <see cref="VentasSimulado"/>, que
/// queda para las pruebas.
/// </summary>
public sealed class VentasContrato : IVentas
{
    private readonly LecturaVentas _lectura;

    public VentasContrato(IVentasRepositorio repositorio, ILotes lotes)
    {
        _lectura = new LecturaVentas(repositorio, lotes);
    }

    public IReadOnlyList<VentaDto> ConsultarVentas(FiltroVentas filtro) => _lectura.Consultar(filtro);

    public VentaDto? ObtenerVenta(int idVenta) => _lectura.Obtener(idVenta);

    public IReadOnlyList<MedicamentoConVentasDto> MedicamentosConVentas() => _lectura.MedicamentosConVentas();
}
