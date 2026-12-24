using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.PAG;
using FarmasilApp.Modelo.RES;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.USR;

namespace FarmasilApp.Modelo.VEN;

/// <summary>
/// Reglas de la pantalla de venta (ESP-0001): catálogo, remesa FEFO, método de pago, validación de cada línea y registro
/// de la venta; y la consulta (ESP-0002), la actualización (ESP-0003) y la eliminación (ESP-0004) de las ventas
/// registradas. Trabaja contra <see cref="ILotes"/>, <see cref="IPagos"/> e <see cref="IRestricciones"/>, y guarda la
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
/// <para><b>Restricciones 'Bloqueante' (DEC-131).</b> No impiden la venta: se confirman. La pantalla pide las que faltan
/// con <see cref="RestriccionesPorConfirmar"/> y <see cref="AgregarLinea"/> recibe las confirmadas, que guarda el
/// <see cref="CarritoVenta"/>. Al registrar y al actualizar se vuelven a leer y solo se rechaza una sin confirmar.</para>
/// <para><b>Registro (VP-01).</b> <see cref="RegistrarVenta"/> vuelve a verificar la vendibilidad antes de abrir la
/// transacción (DEC-108) y graba la cabecera, el detalle y el descuento de stock como una unidad (DEC-094).</para>
/// <para><b>Consulta (ESP-0002).</b> <see cref="ConsultarVentas"/> lee con el repositorio propio de VEN, no con
/// <see cref="IVentas"/>, que es para otros módulos; el medicamento y el lote de cada línea los da
/// <see cref="ILotes.DatosRemesas"/> (DEC-110).</para>
/// <para><b>Actualización (ESP-0003, DEC-118).</b> Usa los mismos pasos del alta, que reciben la
/// <see cref="VentaEnEdicion"/>: lo que la venta ya tenía no se vuelve a validar como una venta nueva ni cambia de precio.
/// Actualizar y eliminar son del Administrador y comprueban los comprobantes dos veces: al empezar, para avisar, y dentro
/// de la transacción, que es la que decide.</para>
/// </remarks>
public sealed class VentaServicio
{
    private readonly IVentasRepositorio _repositorio;
    private readonly ILotes _lotes;
    private readonly IRestricciones _restricciones;
    private readonly IPagos _pagos;
    private readonly IUsuarios _usuarios;
    private readonly ISesion _sesion;
    private readonly TimeProvider _reloj;
    private readonly LecturaVentas _lectura;

    public VentaServicio(
        IVentasRepositorio repositorio,
        ILotes lotes,
        IRestricciones restricciones,
        IPagos pagos,
        IUsuarios usuarios,
        ISesion sesion,
        TimeProvider reloj)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        _lotes = lotes ?? throw new ArgumentNullException(nameof(lotes));
        _restricciones = restricciones ?? throw new ArgumentNullException(nameof(restricciones));
        _pagos = pagos ?? throw new ArgumentNullException(nameof(pagos));
        _usuarios = usuarios ?? throw new ArgumentNullException(nameof(usuarios));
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
    /// Catálogo mientras se actualiza una venta (DEC-118): los medicamentos vendibles y los que la venta ya tenía, aunque
    /// hoy no tengan remesas vendibles. Los de la venta cuentan sus unidades como disponibles. El precio es el vigente por
    /// unidad (DEC-135): lo que se cobra al corregir se ve en las presentaciones de <see cref="RemesasParaActualizar"/>. Uno que ya no es vendible viene sin acción terapéutica, que <see cref="ILotes"/> no da por remesa.
    /// </summary>
    public IReadOnlyList<MedicamentoVendibleDto> MedicamentosParaActualizar(VentaEnEdicion edicion)
    {
        ArgumentNullException.ThrowIfNull(edicion);
        ExigirAcceso();

        var vendibles = _lotes.MedicamentosVendibles();
        var lotesNoVendibles = edicion.Lineas
            .DistinctBy(linea => linea.IdProducto)
            .Where(linea => vendibles.All(m => m.IdProducto != linea.IdProducto))
            .Select(linea => linea.IdLote)
            .ToArray();
        var soloDeLaVenta = _lotes.DatosRemesas(lotesNoVendibles)
            .Select(remesa => new MedicamentoVendibleDto
            {
                IdProducto = remesa.IdProducto,
                Nombre = remesa.NombreMedicamento,
                PrecioUnidad = remesa.Presentaciones.FirstOrDefault()?.Precio ?? 0,
            });

        return vendibles
            .Concat(soloDeLaVenta)
            .OrderBy(m => m.IdProducto)
            .Select(m => new MedicamentoVendibleDto
            {
                IdProducto = m.IdProducto,
                Nombre = m.Nombre,
                AccionesTerapeuticas = m.AccionesTerapeuticas,
                PrecioUnidad = m.PrecioUnidad,
                StockVendible = m.StockVendible + edicion.UnidadesDeProducto(m.IdProducto),
            })
            .ToArray();
    }

    /// <summary>
    /// Aplica el filtro de ESP-0001 a un catálogo ya cargado: <paramref name="busqueda"/> filtra por nombre (contiene, sin
    /// distinguir mayúsculas) y <paramref name="accionTerapeutica"/> deja los medicamentos que tienen esa
    /// acción entre las suyas (DEC-136); un criterio vacío no filtra.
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
            .Where(m => accion is null || m.AccionesTerapeuticas.Contains(accion, StringComparer.CurrentCultureIgnoreCase))
            .ToArray();
    }

    /// <summary>Remesas vendibles del medicamento por vencimiento; la primera es la FEFO sugerida.</summary>
    public IReadOnlyList<RemesaVendibleDto> RemesasSugeridas(int idProducto)
    {
        ExigirAcceso();
        return _lotes.SugerirFefo(idProducto);
    }

    /// <summary>
    /// Remesas que se ofrecen al actualizar una venta (DEC-118): las vendibles y las que la venta ya tenía, por
    /// vencimiento. Cada una lleva las presentaciones y los precios con que entraría en la venta (DEC-135), y las de la
    /// venta cuentan sus unidades como disponibles; si ya no es vendible, solo esas.
    /// </summary>
    public IReadOnlyList<RemesaVendibleDto> RemesasParaActualizar(int idProducto, VentaEnEdicion edicion)
    {
        ArgumentNullException.ThrowIfNull(edicion);
        ExigirAcceso();

        var vendibles = _lotes.SugerirFefo(idProducto);
        var soloDeLaVenta = edicion.Lineas
            .Where(linea => linea.IdProducto == idProducto && vendibles.All(r => r.IdLote != linea.IdLote))
            .Select(linea => linea.IdLote)
            .Distinct()
            .ToArray();

        return vendibles
            .Concat(_lotes.DatosRemesas(soloDeLaVenta).Select(datos => new RemesaVendibleDto
            {
                IdLote = datos.IdLote,
                IdProducto = datos.IdProducto,
                NombreMedicamento = datos.NombreMedicamento,
                NumeroLote = datos.NumeroLote,
                FechaVencimiento = datos.FechaVencimiento,
                Tipo = datos.Tipo,
                Marca = datos.Marca,
                Presentaciones = datos.Presentaciones,
            }))
            .OrderBy(remesa => remesa.FechaVencimiento)
            .ThenBy(remesa => remesa.IdLote)
            .Select(remesa => new RemesaVendibleDto
            {
                IdLote = remesa.IdLote,
                IdProducto = remesa.IdProducto,
                NombreMedicamento = remesa.NombreMedicamento,
                NumeroLote = remesa.NumeroLote,
                FechaVencimiento = remesa.FechaVencimiento,
                StockActual = remesa.StockActual + edicion.UnidadesDe(remesa.IdLote),
                Tipo = remesa.Tipo,
                Marca = remesa.Marca,
                Presentaciones = edicion.Presentaciones(remesa),
            })
            .ToArray();
    }

    /// <summary>Métodos de pago 'Activo' para <c>VEN-CMB-METODO-PAGO</c>.</summary>
    public IReadOnlyList<MetodoPagoDto> MetodosPagoActivos()
    {
        ExigirAcceso();
        return _pagos.MetodosActivos();
    }

    /// <summary>
    /// Métodos que se ofrecen al actualizar una venta: los activos y, si ya no lo está, el que la venta tiene, para poder
    /// conservarlo (DEC-118). Se ofrece con un nombre que avisa que está inactivo.
    /// </summary>
    public IReadOnlyList<MetodoPagoDto> MetodosPagoParaActualizar(VentaEnEdicion edicion)
    {
        ArgumentNullException.ThrowIfNull(edicion);
        var activos = MetodosPagoActivos();

        return activos.Any(m => m.IdMetodoPago == edicion.IdMetodoPago)
            ? activos
            : activos
                .Append(new MetodoPagoDto
                {
                    IdMetodoPago = edicion.IdMetodoPago,
                    Nombre = MensajesVentas.MetodoPagoOriginalInactivo,
                })
                .ToArray();
    }

    /// <summary>
    /// ESP-0001, antes de agregar producto: valida la línea como <see cref="AgregarLinea"/> y devuelve las restricciones
    /// 'Bloqueante' activas que hay que confirmar, sin las ya confirmadas en esta venta, o ninguna (DEC-131, DEC-140). No
    /// modifica el carrito.
    /// </summary>
    /// <param name="edicion">La venta que se actualiza, o <c>null</c> en el alta; ver <see cref="AgregarLinea"/>.</param>
    /// <exception cref="ReglaDeNegocioException">La línea se rechaza, así que no hay nada que confirmar.</exception>
    public IReadOnlyList<RestriccionDto> RestriccionesPorConfirmar(
        CarritoVenta carrito,
        RemesaVendibleDto? remesa,
        PresentacionDto? presentacion,
        int cantidad,
        VentaEnEdicion? edicion = null) =>
        ValidarLinea(carrito, remesa, presentacion, cantidad, edicion).PorConfirmar;

    /// <summary>
    /// ESP-0001, agregar producto. Valida en el orden de la especificación y agrega la línea al carrito, acumulando la
    /// cantidad si la remesa ya figura en esa presentación (DEC-036, DEC-135). Devuelve los avisos informativos de las
    /// restricciones, que no impiden la venta.
    /// </summary>
    /// <param name="cantidad">Cuántas presentaciones; el stock y las restricciones se comparan en unidades.</param>
    /// <param name="confirmadas">
    /// Los <c>id_restriccion</c> 'Bloqueante' que el usuario confirmó para esta línea (DEC-131). El carrito los recuerda
    /// hasta que la venta se guarde.
    /// </param>
    /// <param name="edicion">
    /// La venta que se actualiza, o <c>null</c> en el alta. Lo que la venta ya tenía se puede volver a agregar sin exigir
    /// que la remesa siga vendible; solo se valida lo que lo supera. Las restricciones 'Bloqueante' se confirman si la
    /// cantidad total del medicamento supera la que ya tenía (DEC-118, DEC-131).
    /// </param>
    /// <exception cref="ReglaDeNegocioException">La línea se rechaza, también si falta confirmar una restricción
    /// 'Bloqueante'; el mensaje es el de <see cref="MensajesVentas"/>.</exception>
    public IReadOnlyList<string> AgregarLinea(
        CarritoVenta carrito,
        RemesaVendibleDto? remesa,
        PresentacionDto? presentacion,
        int cantidad,
        VentaEnEdicion? edicion = null,
        IReadOnlyCollection<int>? confirmadas = null)
    {
        var (valida, elegida, activas, porConfirmar) = ValidarLinea(carrito, remesa, presentacion, cantidad, edicion);

        if (porConfirmar.Any(r => confirmadas?.Contains(r.IdRestriccion) != true))
        {
            throw new ReglaDeNegocioException(MensajesVentas.RestriccionNueva(valida.NombreMedicamento));
        }

        carrito.Agregar(valida, elegida, cantidad);
        carrito.Confirmar(porConfirmar.Select(r => r.IdRestriccion));

        return activas
            .Where(r => r.Tipo == TipoRestriccion.Informativa)
            .Select(r => r.MotivoAdvertencia)
            .ToArray();
    }

    private LineaValidada ValidarLinea(
        CarritoVenta carrito,
        RemesaVendibleDto? remesa,
        PresentacionDto? presentacion,
        int cantidad,
        VentaEnEdicion? edicion)
    {
        ArgumentNullException.ThrowIfNull(carrito);
        ExigirAcceso();

        if (remesa is null)
        {
            throw new ReglaDeNegocioException(MensajesVentas.SinRemesa);
        }

        if (presentacion is null)
        {
            throw new ReglaDeNegocioException(MensajesVentas.SinPresentacion);
        }

        if (cantidad <= 0)
        {
            throw new ReglaDeNegocioException(MensajesVentas.CantidadInvalida);
        }

        // Estado vigente de la remesa: pudo cambiar desde que se mostró.
        var datos = _lotes.DatosRemesas(new[] { remesa.IdLote }).FirstOrDefault()
            ?? throw new ReglaDeNegocioException(MensajesVentas.RemesaNoDisponible);

        // Lo que la venta que se actualiza ya tenía de esta remesa está descontado de su stock.
        var elegida = edicion?.Ajustar(remesa, presentacion) ?? presentacion;
        var original = edicion?.UnidadesDe(remesa.IdLote) ?? 0;

        // En long: una cantidad de nueve cifras por una caja no cabe en int, y tiene que rechazarse por stock.
        var pedidas = carrito.UnidadesAlAgregar(remesa.IdLote, elegida, cantidad);
        var adicional = pedidas + carrito.UnidadesDe(remesa.IdLote) - original;
        if (adicional > datos.StockActual)
        {
            throw new ReglaDeNegocioException(string.Format(MensajesVentas.StockInsuficiente, datos.StockActual + original));
        }

        if (adicional > 0)
        {
            ExigirVendible(datos, edicion);
        }

        var activas = _restricciones.RestriccionesActivas(remesa.IdProducto);
        var totalProducto = pedidas
            + carrito.Lineas.Where(linea => linea.IdProducto == remesa.IdProducto).Sum(linea => linea.Unidades);
        var seConfirma = edicion is null || totalProducto > edicion.UnidadesDeProducto(remesa.IdProducto);

        // DEC-140: cada restricción se confirma una sola vez por venta.
        return new LineaValidada(
            remesa,
            elegida,
            activas,
            seConfirma
                ? Bloqueantes(activas).Where(r => !carrito.EstaConfirmada(r.IdRestriccion)).ToArray()
                : Array.Empty<RestriccionDto>());
    }

    private sealed record LineaValidada(
        RemesaVendibleDto Remesa,
        PresentacionDto Presentacion,
        IReadOnlyList<RestriccionDto> Activas,
        IReadOnlyList<RestriccionDto> PorConfirmar);

    /// <summary>
    /// ESP-0001, registrar la venta (VP-01). Valida el detalle y el método de pago, vuelve a verificar que cada remesa siga
    /// vendible (DEC-108) y que no haya una restricción 'Bloqueante' sin confirmar (DEC-131). En una sola transacción
    /// descuenta las unidades de cada remesa, una sola vez cada una y en orden de <c>id_lote</c>, y graba la cabecera con el
    /// usuario de la sesión y las líneas con el costo que da el descuento (DEC-135). Devuelve el <c>id_venta</c> generado.
    /// </summary>
    /// <remarks>
    /// La fecha y hora es la del sistema al confirmar. Si algo falla, no se guarda nada y el carrito queda igual: vaciarlo
    /// después del registro es de la pantalla.
    /// </remarks>
    /// <exception cref="ReglaDeNegocioException">El detalle está vacío, falta el método de pago o ya no está activo, una
    /// remesa ya no se puede vender en esa cantidad o falta confirmar una restricción 'Bloqueante'.</exception>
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
        ExigirConfirmadas(carrito, lineas);

        var fechaHora = FechaHoraSistema();
        var idUsuario = _sesion.UsuarioActual.IdUsuario;

        return _repositorio.EjecutarTransaccion(unidad =>
        {
            // Las remesas se actualizan en orden de identificador (VP-01).
            var costos = lineas
                .GroupBy(linea => linea.IdLote)
                .OrderBy(remesa => remesa.Key)
                .ToDictionary(
                    remesa => remesa.Key,
                    remesa => Descontar(remesa.First(), remesa.Sum(linea => linea.Unidades)));

            return unidad.Registrar(new NuevaVenta
            {
                FechaHora = fechaHora,
                MontoTotal = lineas.Sum(linea => linea.Subtotal),
                IdMetodoPago = metodoPago.IdMetodoPago,
                IdUsuario = idUsuario,
                Lineas = ConCosto(lineas, costos),
            });
        });
    }

    /// <summary>
    /// ESP-0003, primer paso: carga la venta para actualizarla, si no tiene un comprobante 'Emitido'.
    /// </summary>
    /// <exception cref="ReglaDeNegocioException">La venta tiene un comprobante emitido o ya no existe.</exception>
    public VentaEnEdicion IniciarActualizacion(int idVenta)
    {
        _sesion.ExigirRol(Rol.Administrador);
        ExigirSinComprobanteEmitido(_repositorio.Comprobantes(idVenta));

        return _lectura.ObtenerParaEditar(idVenta)
            ?? throw new ReglaDeNegocioException(MensajesVentas.VentaCambiada);
    }

    /// <summary>
    /// ESP-0003, guardar los cambios (DEC-118). Vuelve a validar lo que supera a la venta original y, en una sola
    /// transacción, ajusta cada remesa por la diferencia de unidades y guarda el monto, el método de pago y las líneas. La
    /// venta conserva su fecha y su usuario, y las remesas que ya tenía, su costo (DEC-135).
    /// </summary>
    /// <exception cref="ReglaDeNegocioException">El detalle está vacío, falta el método de pago o el nuevo no está activo,
    /// una remesa ya no se puede vender en esa cantidad, falta confirmar una restricción 'Bloqueante', la venta tiene un
    /// comprobante emitido o cambió desde que se cargó. No se guarda nada.</exception>
    public void ActualizarVenta(VentaEnEdicion edicion, CarritoVenta carrito, MetodoPagoDto? metodoPago)
    {
        ArgumentNullException.ThrowIfNull(edicion);
        ArgumentNullException.ThrowIfNull(carrito);
        _sesion.ExigirRol(Rol.Administrador);

        var lineas = carrito.Lineas.ToArray();
        if (lineas.Length == 0)
        {
            throw new ReglaDeNegocioException(MensajesVentas.SinDetalleActualizacion);
        }

        if (metodoPago is null)
        {
            throw new ReglaDeNegocioException(MensajesVentas.SinMetodoPago);
        }

        if (metodoPago.IdMetodoPago != edicion.IdMetodoPago
            && _pagos.MetodosActivos().All(m => m.IdMetodoPago != metodoPago.IdMetodoPago))
        {
            throw new ReglaDeNegocioException(MensajesVentas.MetodoPagoInactivo);
        }

        VerificarVendibilidad(lineas, edicion);
        ExigirConfirmadas(carrito, lineas, edicion);

        _repositorio.EjecutarTransaccion(unidad =>
        {
            LeerSinCambios(unidad, edicion.IdVenta, edicion.IdMetodoPago, edicion.Cargada.Lineas);
            ExigirSinComprobanteEmitido(unidad.Comprobantes(edicion.IdVenta));

            var costos = edicion.Lineas
                .DistinctBy(linea => linea.IdLote)
                .ToDictionary(linea => linea.IdLote, linea => linea.CostoUnitario);

            // Las remesas de los dos detalles, una sola vez cada una y en orden de identificador (VP-01, DEC-118).
            foreach (var remesa in edicion.Lineas.Concat(lineas).DistinctBy(linea => linea.IdLote).OrderBy(linea => linea.IdLote))
            {
                var nuevas = lineas.Where(linea => linea.IdLote == remesa.IdLote).Sum(linea => linea.Unidades);
                var diferencia = nuevas - edicion.UnidadesDe(remesa.IdLote);
                if (diferencia > 0)
                {
                    // Una remesa que ya estaba en la venta conserva su costo, también si no se conocía.
                    costos.TryAdd(remesa.IdLote, Descontar(remesa, diferencia));
                }
                else if (diferencia < 0)
                {
                    _lotes.Restituir(
                        remesa.IdLote, -diferencia, TipoMovimientoLote.Restitucion, _sesion.UsuarioActual.IdUsuario);
                }
            }

            unidad.Actualizar(
                edicion.IdVenta,
                lineas.Sum(linea => linea.Subtotal),
                metodoPago.IdMetodoPago,
                ConCosto(lineas, costos));

            return edicion.IdVenta;
        });
    }

    /// <summary>ESP-0004: comprueba que la venta se pueda eliminar, antes de pedir la confirmación. No modifica nada.</summary>
    /// <exception cref="ReglaDeNegocioException">La venta tiene algún comprobante, emitido o anulado (DEC-013).</exception>
    public void VerificarEliminacion(int idVenta)
    {
        _sesion.ExigirRol(Rol.Administrador);
        ExigirSinComprobantes(_repositorio.Comprobantes(idVenta));
    }

    /// <summary>
    /// ESP-0004, ya confirmada: en una sola transacción, restituye las unidades de cada remesa y elimina el detalle y la
    /// cabecera. <paramref name="venta"/> es la venta tal como se mostró.
    /// </summary>
    /// <exception cref="ReglaDeNegocioException">La venta tiene algún comprobante o cambió desde que se mostró. No se
    /// elimina nada.</exception>
    public void EliminarVenta(VentaDto venta)
    {
        ArgumentNullException.ThrowIfNull(venta);
        _sesion.ExigirRol(Rol.Administrador);

        _repositorio.EjecutarTransaccion(unidad =>
        {
            var actual = LeerSinCambios(
                unidad,
                venta.IdVenta,
                venta.IdMetodoPago,
                venta.Detalle.Select(linea => new LineaGuardada(
                    linea.IdLote, linea.Presentacion, linea.UnidadesPorPresentacion, linea.Cantidad, linea.PrecioUnitario)));
            ExigirSinComprobantes(unidad.Comprobantes(venta.IdVenta));

            foreach (var remesa in actual.Lineas.GroupBy(linea => linea.IdLote).OrderBy(remesa => remesa.Key))
            {
                _lotes.Restituir(
                    remesa.Key,
                    remesa.Sum(linea => linea.Unidades),
                    TipoMovimientoLote.Restitucion,
                    _sesion.UsuarioActual.IdUsuario);
            }

            unidad.Eliminar(venta.IdVenta);
            return venta.IdVenta;
        });
    }

    // DEC-118: lo que se validó o se confirmó en pantalla tiene que ser lo mismo que se escribe.
    private static VentaGuardada LeerSinCambios(
        IVentasUnidadTrabajo unidad,
        int idVenta,
        int idMetodoPago,
        IEnumerable<LineaGuardada> lineas)
    {
        return unidad.LeerParaCambiar(idVenta) is { } actual && actual.Coincide(idMetodoPago, lineas)
            ? actual
            : throw new ReglaDeNegocioException(MensajesVentas.VentaCambiada);
    }

    private static void ExigirSinComprobanteEmitido(ComprobantesDeVenta comprobantes)
    {
        if (comprobantes == ComprobantesDeVenta.Emitido)
        {
            throw new ReglaDeNegocioException(MensajesVentas.ComprobanteEmitido);
        }
    }

    private static void ExigirSinComprobantes(ComprobantesDeVenta comprobantes)
    {
        if (comprobantes != ComprobantesDeVenta.Ninguno)
        {
            throw new ReglaDeNegocioException(MensajesVentas.ComprobanteAsociado);
        }
    }

    private void ExigirVendible(DatosRemesaDto datos, VentaEnEdicion? edicion)
    {
        var hoy = DateOnly.FromDateTime(FechaHoraSistema());
        if (datos.FechaVencimiento <= hoy)
        {
            throw new ReglaDeNegocioException(MensajesVentas.RemesaVencida);
        }

        if (datos.EstadoLote != EstadoLote.Disponible)
        {
            throw new ReglaDeNegocioException(MensajesVentas.RemesaConAlerta);
        }

        // En el alta, ILotes ya excluye el medicamento descontinuado del catálogo y de la remesa FEFO (DEC-033). Al
        // actualizar, las remesas de la venta se ofrecen sin ese filtro; aquí no se lee Inventario.
        if (edicion is not null && _lotes.SugerirFefo(datos.IdProducto).All(r => r.IdLote != datos.IdLote))
        {
            throw new ReglaDeNegocioException(MensajesVentas.MedicamentoDescontinuado);
        }
    }

    // DEC-131: una 'Bloqueante' pudo activarse después de agregar la línea. Al actualizar solo cuenta el medicamento cuya
    // cantidad total supera la de la venta original (DEC-118).
    private void ExigirConfirmadas(CarritoVenta carrito, IEnumerable<LineaVenta> lineas, VentaEnEdicion? edicion = null)
    {
        foreach (var producto in lineas.GroupBy(linea => linea.IdProducto))
        {
            if (producto.Sum(linea => linea.Unidades) > (edicion?.UnidadesDeProducto(producto.Key) ?? 0)
                && Bloqueantes(_restricciones.RestriccionesActivas(producto.Key)).Any(r => !carrito.EstaConfirmada(r.IdRestriccion)))
            {
                throw new ReglaDeNegocioException(MensajesVentas.RestriccionSinConfirmar(producto.First().NombreMedicamento));
            }
        }
    }

    private static RestriccionDto[] Bloqueantes(IEnumerable<RestriccionDto> activas) =>
        activas.Where(r => r.Tipo == TipoRestriccion.Bloqueante).ToArray();

    private static LineaVenta[] ConCosto(IEnumerable<LineaVenta> lineas, IReadOnlyDictionary<int, decimal?> costos) =>
        lineas.Select(linea => linea with { CostoUnitario = costos[linea.IdLote] }).ToArray();

    private decimal? Descontar(LineaVenta linea, int unidades)
    {
        try
        {
            return _lotes.Descontar(
                linea.IdLote, unidades, TipoMovimientoLote.Venta, _sesion.UsuarioActual.IdUsuario);
        }
        catch (InvalidOperationException)
        {
            // ILotes lanza InvalidOperationException cuando la remesa no existe o el stock no alcanza: se revierte todo.
            throw new ReglaDeNegocioException(MensajesVentas.RemesaYaNoDisponible(linea.NumeroLote));
        }
    }

    // DEC-108: una línea es vendible si su remesa sigue en SugerirFefo, que aplica el predicado de DEC-033, con stock
    // suficiente para la suma en unidades de lo pedido de esa remesa. Se consulta una vez por medicamento. Al actualizar una
    // venta solo se verifica lo que supera a las unidades originales de la remesa (DEC-118, DEC-135).
    private void VerificarVendibilidad(IReadOnlyList<LineaVenta> detalle, VentaEnEdicion? edicion = null)
    {
        var pedidoPorRemesa = detalle
            .GroupBy(linea => linea.IdLote)
            .ToDictionary(
                grupo => grupo.Key,
                grupo => grupo.Sum(linea => linea.Unidades) - (edicion?.UnidadesDe(grupo.Key) ?? 0));

        var lineas = detalle.Where(linea => pedidoPorRemesa[linea.IdLote] > 0).ToArray();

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

    /// <summary>
    /// Nombre del usuario que registró cada venta, por <c>id_usuario</c>, para la columna «Vendido por» de
    /// <c>VEN-TBL-REGISTRO-VENTAS</c> (DEC-131). Los da <see cref="IUsuarios"/>, la consulta transversal de DEC-123.
    /// </summary>
    public IReadOnlyDictionary<int, string> Vendedores(IReadOnlyCollection<VentaDto> ventas)
    {
        ArgumentNullException.ThrowIfNull(ventas);
        ExigirAcceso();
        return _usuarios.NombresDeUsuario(ventas.Select(venta => venta.IdUsuario).Distinct().ToArray());
    }

    /// <summary>
    /// Nombre del método con que se pagó cada venta, por <c>id_metodo_pago</c>, para la columna «Método de pago» de
    /// <c>VEN-TBL-REGISTRO-VENTAS</c>. Incluye los inactivos (DEC-140).
    /// </summary>
    public IReadOnlyDictionary<int, string> NombresDeMetodosPago(IReadOnlyCollection<VentaDto> ventas)
    {
        ArgumentNullException.ThrowIfNull(ventas);
        ExigirAcceso();
        return _pagos.NombresDeMetodos(ventas.Select(venta => venta.IdMetodoPago).Distinct().ToArray());
    }

    // RNF-0006, condición 3: la venta es de los dos roles; una sesión sin ninguno (o sin sesión) se rechaza.
    private void ExigirAcceso() => _sesion.ExigirAlgunRol(Rol.Administrador, Rol.Tecnico);
}
