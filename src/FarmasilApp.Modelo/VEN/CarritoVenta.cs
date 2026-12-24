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
/// <para>Una remesa aparece una sola vez: si se agrega de nuevo, se acumula la cantidad (DEC-036). Para bajar una
/// cantidad está <see cref="QuitarUnidad"/>; para subirla se vuelve a agregar, que es lo que valida (DEC-140).</para>
/// </remarks>
public sealed class CarritoVenta
{
    private readonly List<LineaVenta> _lineas = new();
    private readonly HashSet<int> _restriccionesConfirmadas = new();

    public IReadOnlyList<LineaVenta> Lineas => _lineas;

    /// <summary>Suma de cantidad por precio unitario de cada línea (ESP-0001, <c>VEN-LBL-MONTO-TOTAL</c>).</summary>
    public decimal MontoTotal => _lineas.Sum(linea => linea.Subtotal);

    /// <summary>Cantidad que el detalle ya tiene de la remesa; 0 si no figura.</summary>
    public int CantidadDe(int idLote) => _lineas.FirstOrDefault(linea => linea.IdLote == idLote)?.Cantidad ?? 0;

    /// <summary>Si esa restricción 'Bloqueante' ya se confirmó para esta venta (DEC-131).</summary>
    public bool EstaConfirmada(int idRestriccion) => _restriccionesConfirmadas.Contains(idRestriccion);

    /// <summary>Recuerda las restricciones 'Bloqueante' confirmadas al agregar una línea (DEC-131).</summary>
    public void Confirmar(IEnumerable<int> idsRestriccion)
    {
        ArgumentNullException.ThrowIfNull(idsRestriccion);
        _restriccionesConfirmadas.UnionWith(idsRestriccion);
    }

    /// <summary>
    /// Agrega la remesa con esa cantidad, o suma la cantidad si la remesa ya figura. La línea existente conserva su
    /// precio unitario.
    /// </summary>
    /// <exception cref="ArgumentNullException">La remesa es nula.</exception>
    /// <exception cref="ArgumentOutOfRangeException">La cantidad no es positiva.</exception>
    public void Agregar(RemesaVendibleDto remesa, int cantidad)
    {
        ArgumentNullException.ThrowIfNull(remesa);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cantidad);

        var indice = _lineas.FindIndex(linea => linea.IdLote == remesa.IdLote);
        if (indice < 0)
        {
            _lineas.Add(new LineaVenta
            {
                IdLote = remesa.IdLote,
                IdProducto = remesa.IdProducto,
                NombreMedicamento = remesa.NombreMedicamento,
                NumeroLote = remesa.NumeroLote,
                Marca = remesa.Marca,
                Cantidad = cantidad,
                PrecioUnitario = remesa.PrecioVenta,
            });
            return;
        }

        CambiarCantidad(indice, cantidad);
    }

    /// <summary>
    /// Resta 1 a la cantidad de esa remesa (DEC-140). Devuelve <c>false</c>, sin cambiar nada, si no figura o si solo le
    /// queda una unidad: la línea se retira con <see cref="Quitar"/>.
    /// </summary>
    public bool QuitarUnidad(int idLote)
    {
        var indice = _lineas.FindIndex(linea => linea.IdLote == idLote);
        if (indice < 0 || _lineas[indice].Cantidad <= 1)
        {
            return false;
        }

        CambiarCantidad(indice, -1);
        return true;
    }

    /// <summary>
    /// Retira la línea de esa remesa. Devuelve <c>false</c> si no figuraba. Sin líneas, la venta empieza de nuevo: olvida
    /// las restricciones confirmadas (DEC-140).
    /// </summary>
    public bool Quitar(int idLote)
    {
        var indice = _lineas.FindIndex(linea => linea.IdLote == idLote);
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

    private void CambiarCantidad(int indice, int diferencia)
    {
        var actual = _lineas[indice];
        _lineas[indice] = new LineaVenta
        {
            IdLote = actual.IdLote,
            IdProducto = actual.IdProducto,
            NombreMedicamento = actual.NombreMedicamento,
            NumeroLote = actual.NumeroLote,
            Marca = actual.Marca,
            Cantidad = actual.Cantidad + diferencia,
            PrecioUnitario = actual.PrecioUnitario,
        };
    }
}
