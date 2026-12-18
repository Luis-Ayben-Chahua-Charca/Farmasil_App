using System.Globalization;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.Seguridad;

namespace FarmasilApp.Modelo.REA;

/// <summary>
/// Operaciones de la lista de reabastecimiento (ESP-0045 a ESP-0048) y contrato <see cref="IReabastecimiento"/>.
/// Solo las usa el Administrador (matriz de permisos, módulo 12).
/// </summary>
/// <remarks>
/// Los datos del medicamento salen de <see cref="IInventario"/> y el stock vendible, de la vista de Lotes (DEC-055,
/// DEC-056). La generación automática no pasa por aquí, porque corre sin sesión.
/// </remarks>
public sealed class ReabastecimientoServicio : IReabastecimiento
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-ES");

    private readonly IReabastecimientoRepositorio _repositorio;
    private readonly IInventario _inventario;
    private readonly ISesion _sesion;
    private readonly TimeProvider _reloj;

    public ReabastecimientoServicio(
        IReabastecimientoRepositorio repositorio,
        IInventario inventario,
        ISesion sesion,
        TimeProvider reloj)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        _inventario = inventario ?? throw new ArgumentNullException(nameof(inventario));
        _sesion = sesion ?? throw new ArgumentNullException(nameof(sesion));
        _reloj = reloj ?? throw new ArgumentNullException(nameof(reloj));
    }

    /// <summary>Fecha de inclusión de un ítem que se agregue hoy.</summary>
    public DateOnly Hoy => DateOnly.FromDateTime(_reloj.GetLocalNow().DateTime);

    /// <summary>ESP-0046. Los urgentes van primero y después se ordena por nombre. Sin filtros devuelve toda la lista.</summary>
    public IReadOnlyList<ItemReabastecimientoConsulta> Consultar(
        string? nombreMedicamento = null,
        Prioridad? prioridad = null,
        OrigenReabastecimiento? origen = null)
    {
        _sesion.ExigirRol(Rol.Administrador);

        var busqueda = nombreMedicamento?.Trim() ?? string.Empty;

        return Leer()
            .Where(item => prioridad is null || item.Prioridad == prioridad)
            .Where(item => origen is null || item.Origen == origen)
            .Where(item => Cultura.CompareInfo.IndexOf(item.NombreMedicamento, busqueda, CompareOptions.IgnoreCase) >= 0)
            .OrderByDescending(item => item.Prioridad == Prioridad.Urgente)
            .ThenBy(item => item.NombreMedicamento, StringComparer.Create(Cultura, ignoreCase: true))
            .ThenBy(item => item.IdReabastecimiento)
            .ToArray();
    }

    /// <summary>Medicamentos 'Disponible' que se pueden agregar, por nombre, con su cantidad sugerida (ESP-0045).</summary>
    public IReadOnlyList<MedicamentoReabastecible> Medicamentos()
    {
        _sesion.ExigirRol(Rol.Administrador);

        var stock = _repositorio.StockVendible();

        return _inventario.Medicamentos()
            .Where(medicamento => medicamento.Estado == EstadoProducto.Disponible)
            .OrderBy(medicamento => medicamento.Nombre, StringComparer.Create(Cultura, ignoreCase: true))
            .Select(medicamento => new MedicamentoReabastecible
            {
                IdProducto = medicamento.IdProducto,
                Nombre = medicamento.Nombre,
                CantidadSugerida = ReglaReabastecimiento.CantidadSugerida(
                    medicamento.StockMinimo,
                    stock.GetValueOrDefault(medicamento.IdProducto)),
            })
            .ToArray();
    }

    /// <summary>ESP-0045: agrega el medicamento con origen 'Manual' y la fecha de hoy.</summary>
    public void Agregar(int? idProducto, Prioridad prioridad)
    {
        _sesion.ExigirRol(Rol.Administrador);

        if (idProducto is not > 0)
        {
            throw new ReglaDeNegocioException(MensajesReabastecimiento.SeleccioneMedicamento);
        }

        ValidarPrioridad(prioridad);

        if (_inventario.ObtenerMedicamento(idProducto.Value) is not { Estado: EstadoProducto.Disponible })
        {
            throw new ReglaDeNegocioException(MensajesReabastecimiento.MedicamentoNoDisponible);
        }

        if (!_repositorio.Agregar(idProducto.Value, OrigenReabastecimiento.Manual, prioridad, Hoy))
        {
            throw new ReglaDeNegocioException(MensajesReabastecimiento.YaFigura);
        }
    }

    /// <summary>ESP-0047: solo cambia la prioridad; el medicamento, el origen y la fecha se conservan.</summary>
    public void ActualizarPrioridad(int idReabastecimiento, Prioridad prioridad)
    {
        _sesion.ExigirRol(Rol.Administrador);
        ValidarItem(idReabastecimiento);
        ValidarPrioridad(prioridad);

        if (!_repositorio.ActualizarPrioridad(idReabastecimiento, prioridad))
        {
            throw new ReglaDeNegocioException(MensajesReabastecimiento.ItemInexistente);
        }
    }

    /// <summary>ESP-0048: baja física. El medicamento puede volver a la lista más adelante (DEC-020).</summary>
    public void Eliminar(int idReabastecimiento)
    {
        _sesion.ExigirRol(Rol.Administrador);
        ValidarItem(idReabastecimiento);

        if (!_repositorio.Eliminar(idReabastecimiento))
        {
            throw new ReglaDeNegocioException(MensajesReabastecimiento.ItemInexistente);
        }
    }

    public IReadOnlyList<ItemReabastecimientoDto> ListaReabastecimiento()
    {
        _sesion.ExigirRol(Rol.Administrador);

        return Leer()
            .OrderBy(item => item.IdProducto)
            .Select(item => new ItemReabastecimientoDto
            {
                IdProducto = item.IdProducto,
                Origen = item.Origen,
                Prioridad = item.Prioridad,
                FechaInclusion = item.FechaInclusion,
                CantidadSugerida = item.CantidadSugerida,
            })
            .ToArray();
    }

    private IEnumerable<ItemReabastecimientoConsulta> Leer()
    {
        var stock = _repositorio.StockVendible();

        return _repositorio.Consultar().Join(
            _inventario.Medicamentos(),
            item => item.IdProducto,
            medicamento => medicamento.IdProducto,
            (item, medicamento) => new ItemReabastecimientoConsulta
            {
                IdReabastecimiento = item.IdReabastecimiento,
                IdProducto = item.IdProducto,
                NombreMedicamento = medicamento.Nombre,
                Origen = item.Origen,
                Prioridad = item.Prioridad,
                FechaInclusion = item.FechaInclusion,
                StockVendible = stock.GetValueOrDefault(item.IdProducto),
                StockMinimo = medicamento.StockMinimo,
            });
    }

    private static void ValidarItem(int idReabastecimiento)
    {
        if (idReabastecimiento <= 0)
        {
            throw new ReglaDeNegocioException(MensajesReabastecimiento.SeleccioneItem);
        }
    }

    private static void ValidarPrioridad(Prioridad prioridad)
    {
        if (!Enum.IsDefined(prioridad))
        {
            throw new ReglaDeNegocioException(MensajesReabastecimiento.PrioridadInvalida);
        }
    }
}
