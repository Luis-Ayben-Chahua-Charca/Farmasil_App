using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.PAG;
using FarmasilApp.Modelo.RES;
using FarmasilApp.Modelo.Seguridad;

namespace FarmasilApp.Modelo.VEN;

/// <summary>
/// Reglas de la pantalla de venta (ESP-0001): catálogo, remesa FEFO, método de pago, validación de cada línea y registro
/// de la venta; y la consulta de las ventas registradas (ESP-0002). Trabaja contra <see cref="ILotes"/>, <see cref="IPagos"/> e <see cref="IRestricciones"/>, y guarda la
/// venta con <see cref="IVentasRepositorio"/>.
/// </summary>
/// <remarks>
/// <para><b>Vendibilidad (DEC-033).</b> La aplica <see cref="ILotes"/>: el catálogo y la remesa FEFO nunca traen un
/// medicamento descontinuado ni una remesa vencida, bloqueada o agotada. Este servicio no consulta Inventario (DEC-044).
/// Como entre mostrar la remesa y agregarla puede cambiar, <see cref="AgregarLinea"/> la vuelve a leer con
/// <see cref="ILotes.DatosRemesas"/>.</para>
/// <para><b>Cómo se informa un rechazo (DEC-072).</b> Toda línea rechazada lanza <see cref="ReglaDeNegocioException"/> con
/// el texto de <see cref="MensajesVentas"/>; la pantalla lo muestra en <c>VEN-LBL-ADVERTENCIAS</c>. Una sesión sin rol de
/// venta recibe <see cref="AccesoDenegadoException"/>.</para>
/// <para><b>Registro (VP-01).</b> <see cref="RegistrarVenta"/> vuelve a verificar la vendibilidad antes de abrir la
/// transacción (DEC-108) y graba la cabecera, el detalle y el descuento de stock como una unidad (DEC-094).</para>
/// <para><b>Consulta (ESP-0002).</b> <see cref="ConsultarVentas"/> lee con el repositorio propio de VEN, no con
/// <see cref="IVentas"/>, que es para otros módulos; el medicamento y el lote de cada línea los da
/// <see cref="ILotes.DatosRemesas"/> (DEC-110).</para>
/// </remarks>
public sealed class VentaServicio
{
    private readonly IVentasRepositorio _repositorio;
    private readonly ILotes _lotes;
    private readonly IRestricciones _restricciones;
    private readonly IPagos _pagos;
    private readonly ISesion _sesion;
    private readonly TimeProvider _reloj;
    private readonly LecturaVentas _lectura;

    public VentaServicio(
        IVentasRepositorio repositorio,
        ILotes lotes,
        IRestricciones restricciones,
        IPagos pagos,
        ISesion sesion,
        TimeProvider reloj)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        _lotes = lotes ?? throw new ArgumentNullException(nameof(lotes));
        _restricciones = restricciones ?? throw new ArgumentNullException(nameof(restricciones));
        _pagos = pagos ?? throw new ArgumentNullException(nameof(pagos));
        _sesion = sesion ?? throw new ArgumentNullException(nameof(sesion));
        _reloj = reloj ?? throw new ArgumentNullException(nameof(reloj));
        _lectura = new LecturaVentas(repositorio, lotes);
    }

    /// <summary>Fecha y hora del sistema para <c>VEN-LBL-FECHA-VENTA</c>.</summary>
    public DateTime FechaHoraSistema() => _reloj.GetLocalNow().DateTime;

    /// <summary>
    /// Medicamentos vendibles del catálogo, filtrados con <see cref="Filtrar"/> (ESP-0001).
    /// </summary>
    public IReadOnlyList<MedicamentoVendibleDto> MedicamentosVendibles(string? busqueda = null, string? accionTerapeutica = null)
    {
        ExigirAcceso();

        return Filtrar(_lotes.MedicamentosVendibles(), busqueda, accionTerapeutica);
    }

    /// <summary>
    /// Aplica el filtro de ESP-0001 a un catálogo ya cargado: <paramref name="busqueda"/> filtra por nombre (contiene, sin
    /// distinguir mayúsculas) y <paramref name="accionTerapeutica"/> por categoría exacta; un criterio vacío no filtra.
    /// La pantalla lo usa para filtrar mientras se escribe sin volver a consultar a Lotes.
    /// </summary>
    public static IReadOnlyList<MedicamentoVendibleDto> Filtrar(
        IEnumerable<MedicamentoVendibleDto> catalogo,
        string? busqueda,
        string? accionTerapeutica)
    {
        ArgumentNullException.ThrowIfNull(catalogo);

        var texto = string.IsNullOrWhiteSpace(busqueda) ? null : busqueda.Trim();
        var accion = string.IsNullOrWhiteSpace(accionTerapeutica) ? null : accionTerapeutica.Trim();

        return catalogo
            .Where(m => texto is null || m.Nombre.Contains(texto, StringComparison.CurrentCultureIgnoreCase))
            .Where(m => accion is null || string.Equals(m.AccionTerapeutica, accion, StringComparison.CurrentCultureIgnoreCase))
            .ToArray();
    }

    /// <summary>Remesas vendibles del medicamento por vencimiento; la primera es la FEFO sugerida.</summary>
    public IReadOnlyList<RemesaVendibleDto> RemesasSugeridas(int idProducto)
    {
        ExigirAcceso();
        return _lotes.SugerirFefo(idProducto);
    }

    /// <summary>Métodos de pago 'Activo' para <c>VEN-CMB-METODO-PAGO</c>.</summary>
    public IReadOnlyList<MetodoPagoDto> MetodosPagoActivos()
    {
        ExigirAcceso();
        return _pagos.MetodosActivos();
    }

    /// <summary>
    /// ESP-0001, agregar producto. Valida en el orden de la especificación y agrega la línea al carrito, acumulando la
    /// cantidad si la remesa ya figura (DEC-036). Devuelve los avisos informativos de las restricciones, que no impiden la
    /// venta.
    /// </summary>
    /// <exception cref="ReglaDeNegocioException">La línea se rechaza; el mensaje es el de <see cref="MensajesVentas"/> o el de la restricción.</exception>
    public IReadOnlyList<string> AgregarLinea(CarritoVenta carrito, RemesaVendibleDto? remesa, int cantidad)
    {
        ArgumentNullException.ThrowIfNull(carrito);
        ExigirAcceso();

        if (remesa is null)
        {
            throw new ReglaDeNegocioException(MensajesVentas.SinRemesa);
        }

        if (cantidad <= 0)
        {
            throw new ReglaDeNegocioException(MensajesVentas.CantidadInvalida);
        }

        // Estado vigente de la remesa: pudo cambiar desde que se mostró.
        var datos = _lotes.DatosRemesas(new[] { remesa.IdLote }).FirstOrDefault()
            ?? throw new ReglaDeNegocioException(MensajesVentas.RemesaNoDisponible);

        var cantidadTotal = cantidad + carrito.CantidadDe(remesa.IdLote);
        if (cantidadTotal > datos.StockActual)
        {
            throw new ReglaDeNegocioException(string.Format(MensajesVentas.StockInsuficiente, datos.StockActual));
        }

        // El medicamento descontinuado lo excluye ILotes al armar el catálogo y la remesa FEFO (DEC-033); aquí no se lee Inventario.
        var hoy = DateOnly.FromDateTime(FechaHoraSistema());
        if (datos.FechaVencimiento <= hoy)
        {
            throw new ReglaDeNegocioException(MensajesVentas.RemesaVencida);
        }

        if (datos.EstadoLote != EstadoLote.Disponible)
        {
            throw new ReglaDeNegocioException(MensajesVentas.RemesaConAlerta);
        }

        var activas = _restricciones.RestriccionesActivas(remesa.IdProducto);
        var bloqueantes = activas.Where(r => r.Tipo == TipoRestriccion.Bloqueante).ToArray();
        if (bloqueantes.Length > 0)
        {
            throw new ReglaDeNegocioException(string.Join(Environment.NewLine, bloqueantes.Select(r => r.MotivoAdvertencia)));
        }

        carrito.Agregar(remesa, cantidad);

        return activas
            .Where(r => r.Tipo == TipoRestriccion.Informativa)
            .Select(r => r.MotivoAdvertencia)
            .ToArray();
    }

    /// <summary>
    /// ESP-0001, registrar la venta (VP-01). Valida el detalle y el método de pago, vuelve a verificar que cada remesa siga
    /// vendible (DEC-108) y, en una sola transacción, graba la cabecera con el usuario de la sesión, las líneas y el
    /// descuento de stock de cada remesa, en orden de <c>id_lote</c>. Devuelve el <c>id_venta</c> generado.
    /// </summary>
    /// <remarks>
    /// La fecha y hora es la del sistema al confirmar. Si algo falla, no se guarda nada y el carrito queda igual: vaciarlo
    /// después del registro es de la pantalla.
    /// </remarks>
    /// <exception cref="ReglaDeNegocioException">El detalle está vacío, falta el método de pago o ya no está activo, o una
    /// remesa ya no se puede vender en esa cantidad.</exception>
    public int RegistrarVenta(CarritoVenta carrito, MetodoPagoDto? metodoPago)
    {
        ArgumentNullException.ThrowIfNull(carrito);
        ExigirAcceso();

        var lineas = carrito.Lineas.ToArray();
        if (lineas.Length == 0)
        {
            throw new ReglaDeNegocioException(MensajesVentas.SinDetalle);
        }

        if (metodoPago is null)
        {
            throw new ReglaDeNegocioException(MensajesVentas.SinMetodoPago);
        }

        if (_pagos.MetodosActivos().All(m => m.IdMetodoPago != metodoPago.IdMetodoPago))
        {
            throw new ReglaDeNegocioException(MensajesVentas.MetodoPagoInactivo);
        }

        // DEC-108: fuera de la transacción, porque SugerirFefo abre su propia conexión y podría quedar bloqueada por ella.
        VerificarVendibilidad(lineas);

        var venta = new NuevaVenta
        {
            FechaHora = FechaHoraSistema(),
            MontoTotal = lineas.Sum(linea => linea.Subtotal),
            IdMetodoPago = metodoPago.IdMetodoPago,
            IdUsuario = _sesion.UsuarioActual.IdUsuario,
            Lineas = lineas,
        };

        return _repositorio.EjecutarTransaccion(unidad =>
        {
            var idVenta = unidad.Registrar(venta);

            // Las remesas se actualizan en orden de identificador (VP-01).
            foreach (var linea in lineas.OrderBy(linea => linea.IdLote))
            {
                try
                {
                    _lotes.Descontar(linea.IdLote, linea.Cantidad);
                }
                catch (InvalidOperationException)
                {
                    // ILotes lanza InvalidOperationException cuando la remesa no existe o el stock no alcanza: se revierte todo.
                    throw new ReglaDeNegocioException(MensajesVentas.RemesaYaNoDisponible(linea.NumeroLote));
                }
            }

            return idVenta;
        });
    }

    // DEC-108: una línea es vendible si su remesa sigue en SugerirFefo, que aplica el predicado de DEC-033, con stock
    // suficiente para la suma de lo pedido de esa remesa. Se consulta una vez por medicamento.
    private void VerificarVendibilidad(IReadOnlyList<LineaVenta> lineas)
    {
        var pedidoPorRemesa = lineas
            .GroupBy(linea => linea.IdLote)
            .ToDictionary(grupo => grupo.Key, grupo => grupo.Sum(linea => linea.Cantidad));

        var vendiblesPorProducto = lineas
            .Select(linea => linea.IdProducto)
            .Distinct()
            .ToDictionary(id => id, id => _lotes.SugerirFefo(id));

        foreach (var linea in lineas)
        {
            var remesa = vendiblesPorProducto[linea.IdProducto].FirstOrDefault(r => r.IdLote == linea.IdLote);
            if (remesa is null || remesa.StockActual < pedidoPorRemesa[linea.IdLote])
            {
                throw new ReglaDeNegocioException(MensajesVentas.RemesaYaNoDisponible(linea.NumeroLote));
            }
        }
    }

    // RNF-0006, condición 3: la venta es de los dos roles; una sesión sin ninguno (o sin sesión) se rechaza.
    /// <summary>Opciones de <c>VEN-CMB-PRODUCTO-VENTA</c>: los medicamentos con alguna venta registrada (DEC-110).</summary>
    public IReadOnlyList<MedicamentoConVentasDto> MedicamentosConVentas()
    {
        ExigirAcceso();
        return _lectura.MedicamentosConVentas();
    }

    /// <summary>
    /// ESP-0002: ventas del día <paramref name="fecha"/> (intervalo semiabierto, DEC-037), por identificador y con su
    /// detalle; si se indica <paramref name="idProducto"/>, solo las que tienen alguna línea de ese medicamento. No
    /// modifica nada.
    /// </summary>
    /// <exception cref="ReglaDeNegocioException">Falta la fecha.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="idProducto"/> no es positivo (DEC-107).</exception>
    public IReadOnlyList<VentaDto> ConsultarVentas(DateOnly? fecha, int? idProducto)
    {
        ExigirAcceso();

        if (fecha is not { } dia)
        {
            throw new ReglaDeNegocioException(MensajesVentas.SinFechaConsulta);
        }

        return _lectura.Consultar(new FiltroVentas { Desde = dia, Hasta = dia, IdProducto = idProducto });
    }

    private void ExigirAcceso()
    {
        var rol = _sesion.UsuarioActual.Rol;
        if (rol is not (Rol.Administrador or Rol.Tecnico))
        {
            throw new AccesoDenegadoException(MensajesVentas.AccesoDenegado);
        }

        _sesion.ExigirRol(rol);
    }
}
