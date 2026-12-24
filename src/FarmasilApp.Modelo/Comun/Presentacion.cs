namespace FarmasilApp.Modelo.Comun;

/// <summary>Cómo se vende un medicamento (DEC-135). El stock se cuenta siempre en unidades.</summary>
public enum Presentacion
{
    Unidad,
    Blister,
    Caja,
}

/// <summary>Una cantidad vendida en una presentación: con cuántas unidades se vendió cada una (DEC-135).</summary>
public interface IVendidoPorPresentacion
{
    Presentacion Presentacion { get; }

    /// <summary>1 si es por unidad; en un blíster o una caja, las que trae.</summary>
    int UnidadesPorPresentacion { get; }
}
