using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.REA;

namespace FarmasilApp.Pruebas.REA;

/// <summary>Lista de reabastecimiento en memoria, con la misma unicidad por medicamento que la tabla (DEC-020).</summary>
internal sealed class RepositorioReabastecimientoFalso : IReabastecimientoRepositorio
{
    public List<ItemReabastecimientoRegistro> Items { get; } = new();

    public Dictionary<int, int> Stock { get; } = new();

    public bool Falla { get; set; }

    /// <summary>Se ejecuta justo antes de cada alta: permite que otra escritura se adelante.</summary>
    public Action? AntesDeAgregar { get; set; }

    public IReadOnlyList<ItemReabastecimientoRegistro> Consultar()
    {
        Comprobar();
        return Items.ToArray();
    }

    public IReadOnlyDictionary<int, int> StockVendible()
    {
        Comprobar();
        return Stock;
    }

    public bool Agregar(int idProducto, OrigenReabastecimiento origen, Prioridad prioridad, DateOnly fechaInclusion)
    {
        Comprobar();
        AntesDeAgregar?.Invoke();

        if (Items.Any(item => item.IdProducto == idProducto))
        {
            return false;
        }

        Poner(idProducto, origen, prioridad, fechaInclusion);
        return true;
    }

    public bool ActualizarPrioridad(int idReabastecimiento, Prioridad prioridad)
    {
        Comprobar();
        var indice = Items.FindIndex(item => item.IdReabastecimiento == idReabastecimiento);
        if (indice < 0)
        {
            return false;
        }

        var anterior = Items[indice];
        Items[indice] = new ItemReabastecimientoRegistro
        {
            IdReabastecimiento = anterior.IdReabastecimiento,
            IdProducto = anterior.IdProducto,
            Origen = anterior.Origen,
            Prioridad = prioridad,
            FechaInclusion = anterior.FechaInclusion,
        };
        return true;
    }

    public bool Eliminar(int idReabastecimiento)
    {
        Comprobar();
        return Items.RemoveAll(item => item.IdReabastecimiento == idReabastecimiento) == 1;
    }

    /// <summary>Deja un ítem en la lista; su identificador es 100 más el del medicamento.</summary>
    public void Poner(
        int idProducto,
        OrigenReabastecimiento origen = OrigenReabastecimiento.Manual,
        Prioridad prioridad = Prioridad.Normal,
        DateOnly? fecha = null) =>
        Items.Add(new ItemReabastecimientoRegistro
        {
            IdReabastecimiento = 100 + idProducto,
            IdProducto = idProducto,
            Origen = origen,
            Prioridad = prioridad,
            FechaInclusion = fecha ?? new DateOnly(2026, 12, 1),
        });

    private void Comprobar()
    {
        if (Falla)
        {
            throw new InvalidOperationException("Falla simulada de la base de datos.");
        }
    }
}

internal sealed class InventarioEnMemoria : IInventario
{
    public List<MedicamentoDto> Items { get; } = new();

    public void Poner(
        int id,
        string nombre,
        int stockMinimo,
        EstadoProducto estado = EstadoProducto.Disponible) =>
        Items.Add(new MedicamentoDto { IdProducto = id, Nombre = nombre, StockMinimo = stockMinimo, Estado = estado });

    public IReadOnlyList<MedicamentoDto> Medicamentos() => Items.ToArray();

    public MedicamentoDto? ObtenerMedicamento(int idProducto) =>
        Items.SingleOrDefault(medicamento => medicamento.IdProducto == idProducto);

    public CodigoBarrasDto? BuscarCodigo(string codigo) => throw new NotSupportedException();

    public void RegistrarCodigo(string codigo, int idProducto, TipoMedicamento tipo, string? marca) =>
        throw new NotSupportedException();
}

internal sealed class UltimaGeneracionFalsa : IUltimaGeneracion
{
    public DateOnly? Fecha { get; set; }

    public DateOnly? Leer() => Fecha;

    public void Registrar(DateOnly fecha) => Fecha = fecha;
}
