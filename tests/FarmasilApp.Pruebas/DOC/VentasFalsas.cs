using FarmasilApp.Modelo.VEN;

namespace FarmasilApp.Pruebas.DOC;

/// <summary>Implementación controlada de IVentas para probar la resolución del importe.</summary>
internal sealed class VentasFalsas : IVentas
{
    private readonly Dictionary<int, VentaDto> _ventas = new();

    public List<int> IdsConsultados { get; } = new();
    public List<FiltroVentas> Filtros { get; } = new();

    /// <summary>Falla solo la carga de ventas pendientes, que es la que excluye identificadores.</summary>
    public bool FallarAlConsultarPendientes { get; set; }

    public void Agregar(VentaDto venta) => _ventas[venta.IdVenta] = venta;

    public IReadOnlyList<VentaDto> ConsultarVentas(FiltroVentas filtro)
    {
        if (FallarAlConsultarPendientes && filtro.IdsExcluidos is not null)
        {
            throw new InvalidOperationException("Falla simulada al consultar ventas.");
        }

        Filtros.Add(filtro);
        return _ventas.Values
            .Where(v => filtro.Ids is null || filtro.Ids.Contains(v.IdVenta))
            .Where(v => filtro.IdsExcluidos is null || !filtro.IdsExcluidos.Contains(v.IdVenta))
            .OrderBy(v => v.IdVenta)
            .ToArray();
    }

    public VentaDto? ObtenerVenta(int idVenta)
    {
        IdsConsultados.Add(idVenta);
        return _ventas.GetValueOrDefault(idVenta);
    }

    public IReadOnlyList<MedicamentoConVentasDto> MedicamentosConVentas() => Array.Empty<MedicamentoConVentasDto>();
}
