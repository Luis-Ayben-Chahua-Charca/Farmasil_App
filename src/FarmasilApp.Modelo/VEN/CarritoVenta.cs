using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;

namespace FarmasilApp.Modelo.VEN;

/// <summary>
/// Detalle de la venta en curso (ESP-0001) o de la que se actualiza (ESP-0003), el de <c>VEN-TBL-DETALLE-VENTA</c>.
/// Vive en memoria: salir de la pantalla lo
/// descarta (DEC-067) y no escribe en ninguna tabla.
/// </summary>
/// <remarks>
/// <para>Solo guarda las líneas y calcula el total. Las validaciones que dependen de otros módulos (vendibilidad,
/// stock vigente, restricciones) las hace <see cref="VentaServicio.AgregarLinea"/> antes de llamar a
/// <see cref="Agregar"/>.</para>
/// <para>Recuerda las restricciones 'Bloqueante' que se confirmaron para esta venta (DEC-131): no se vuelven a
/// preguntar. Se olvidan al vaciar el detalle, también si se quita su última línea, o al cargar otra venta (DEC-140).</para>
/// <para>Una remesa aparece una sola vez por presentación: si se agrega de nuevo, se acumula la cantidad (DEC-036,
/// DEC-135). Para bajar una cantidad está <see cref="QuitarUno"/>; para subirla se vuelve a agregar, que es lo que valida
/// (DEC-140).</para>
/// </remarks>
public sealed class CarritoVenta
{
    private readonly List<LineaVenta> _lineas = new();
    private readonly HashSet<int> _restriccionesConfirmadas = new();

    public IReadOnlyList<LineaVenta> Lineas => _lineas;

    /// <summary>Suma de cantidad por precio unitario de cada línea (ESP-0001, <c>VEN-LBL-MONTO-TOTAL</c>).</summary>
    public decimal MontoTotal => _lineas.Sum(linea => linea.Subtotal);

    /// <summary>Unidades que el detalle ya tiene de la remesa, sumando sus presentaciones; 0 si no figura.</summary>
    public int UnidadesDe(int idLote) =>
        _lineas.Where(linea => linea.IdLote == idLote).Sum(linea => linea.Unidades);

    /// <summary>
    /// Unidades que aportaría agregar esa cantidad. Si la remesa ya figura en esa presentación, cuentan las unidades de su
    /// línea, que son las que se cobraron.
    /// </summary>
    public long UnidadesAlAgregar(int idLote, PresentacionDto presentacion, int cantidad)
    {
        ArgumentNullException.ThrowIfNull(presentacion);
        var indice = Indice(idLote, presentacion.Presentacion);
        return (long)cantidad * (indice < 0 ? presentacion.Unidades : _lineas[indice].UnidadesPorPresentacion);
    }

    /// <summary>Si esa restricción 'Bloqueante' ya se confirmó para esta venta (DEC-131).</summary>
    public bool EstaConfirmada(int idRestriccion) => _restriccionesConfirmadas.Contains(idRestriccion);

    /// <summary>Recuerda las restricciones 'Bloqueante' confirmadas al agregar una línea (DEC-131).</summary>
    public void Confirmar(IEnumerable<int> idsRestriccion)
    {
        ArgumentNullException.ThrowIfNull(idsRestriccion);
        _restriccionesConfirmadas.UnionWith(idsRestriccion);
    }

    /// <summary>
    /// Agrega la remesa en esa presentación, o suma la cantidad si ya figura así. La línea existente conserva su precio y
    /// sus unidades por presentación.
    /// </summary>
    /// <exception cref="ArgumentNullException">La remesa o la presentación es nula.</exception>
    /// <exception cref="ArgumentOutOfRangeException">La cantidad no es positiva.</exception>
    public void Agregar(RemesaVendibleDto remesa, PresentacionDto presentacion, int cantidad)
    {
        ArgumentNullException.ThrowIfNull(remesa);
        ArgumentNullException.ThrowIfNull(presentacion);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cantidad);

        var indice = Indice(remesa.IdLote, presentacion.Presentacion);
        if (indice < 0)
        {
            _lineas.Add(new LineaVenta
            {
                IdLote = remesa.IdLote,
                IdProducto = remesa.IdProducto,
                NombreMedicamento = remesa.NombreMedicamento,
                NumeroLote = remesa.NumeroLote,
                Tipo = remesa.Tipo,
                Marca = remesa.Marca,
                Presentacion = presentacion.Presentacion,
                UnidadesPorPresentacion = presentacion.Unidades,
                Cantidad = cantidad,
                PrecioUnitario = presentacion.Precio,
            });
            return;
        }

        CambiarCantidad(indice, cantidad);
    }

    /// <summary>
    /// Resta 1 a la cantidad de esa línea: una unidad, un blíster o una caja (DEC-140, DEC-135). Devuelve <c>false</c>, sin
    /// cambiar nada, si no figura o si su cantidad es 1: la línea se retira con <see cref="Quitar"/>.
    /// </summary>
    public bool QuitarUno(int idLote, Presentacion presentacion)
    {
        var indice = Indice(idLote, presentacion);
        if (indice < 0 || _lineas[indice].Cantidad <= 1)
        {
            return false;
        }

        CambiarCantidad(indice, -1);
        return true;
    }

    /// <summary>
    /// Retira la línea de esa remesa y presentación. Devuelve <c>false</c> si no figuraba. Sin líneas, la venta empieza de nuevo: olvida
    /// las restricciones confirmadas (DEC-140).
    /// </summary>
    public bool Quitar(int idLote, Presentacion presentacion)
    {
        var indice = Indice(idLote, presentacion);
        if (indice < 0)
        {
            return false;
        }

        _lineas.RemoveAt(indice);
        if (_lineas.Count == 0)
        {
            Vaciar();
        }

        return true;
    }

    public void Vaciar()
    {
        _lineas.Clear();
        _restriccionesConfirmadas.Clear();
    }

    /// <summary>Reemplaza el detalle por las líneas de una venta registrada, con su precio (ESP-0003).</summary>
    public void Cargar(IEnumerable<LineaVenta> lineas)
    {
        ArgumentNullException.ThrowIfNull(lineas);
        Vaciar();
        _lineas.AddRange(lineas);
    }

    private int Indice(int idLote, Presentacion presentacion) =>
        _lineas.FindIndex(linea => linea.IdLote == idLote && linea.Presentacion == presentacion);

    private void CambiarCantidad(int indice, int diferencia) =>
        _lineas[indice] = _lineas[indice] with { Cantidad = _lineas[indice].Cantidad + diferencia };
}
