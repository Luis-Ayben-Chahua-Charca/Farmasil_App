using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.Seguridad;

namespace FarmasilApp.Modelo.DEV;

/// <summary>
/// Servicio de aplicación del módulo DEV (ESP-0025 a ESP-0028).
/// Solo el Administrador opera este módulo (DEC-075).
/// Las lecturas de proveedores y remesas se realizan exclusivamente mediante <see cref="IProveedores"/> e <see cref="ILotes"/> (DEC-057, DEC-069).
/// </summary>
public sealed class DevolucionesServicio
{
    private readonly IDevolucionesRepositorio _repositorio;
    private readonly ILotes _lotes;
    private readonly IProveedores _proveedores;
    private readonly ISesion _sesion;
    private readonly TimeProvider _reloj;

    public DevolucionesServicio(
        IDevolucionesRepositorio repositorio,
        ILotes lotes,
        IProveedores proveedores,
        ISesion sesion,
        TimeProvider reloj)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        _lotes = lotes ?? throw new ArgumentNullException(nameof(lotes));
        _proveedores = proveedores ?? throw new ArgumentNullException(nameof(proveedores));
        _sesion = sesion ?? throw new ArgumentNullException(nameof(sesion));
        _reloj = reloj ?? throw new ArgumentNullException(nameof(reloj));
    }

    /// <summary>Fecha actual del sistema para inicializar <c>DEV-FEC-FECHA-DEVOLUCION</c>.</summary>
    public DateOnly FechaActual() => DateOnly.FromDateTime(_reloj.GetLocalNow().DateTime);

    /// <summary>Proveedores activos para <c>DEV-CMB-PROVEEDOR</c>: con ellos se registra una orden.</summary>
    public IReadOnlyList<ProveedorDto> ProveedoresActivos()
    {
        _sesion.ExigirRol(Rol.Administrador);
        return _proveedores.ProveedoresActivos();
    }

    /// <summary>
    /// Opciones de <c>DEV-CMB-FILTRO-PROVEEDOR</c> (ESP-0026): los proveedores activos y, después, por razón social, los
    /// dados de baja que tienen órdenes, para que esas órdenes se puedan seguir buscando (AUD-PAN-037).
    /// </summary>
    public IReadOnlyList<ProveedorDto> ProveedoresParaFiltro()
    {
        _sesion.ExigirRol(Rol.Administrador);
        var activos = _proveedores.ProveedoresActivos();

        var dadosDeBaja = _repositorio.Consultar(null)
            .Select(o => o.IdProveedor)
            .Distinct()
            .Where(id => activos.All(p => p.IdProveedor != id))
            .Select(_proveedores.ObtenerProveedor)
            .OfType<ProveedorDto>()
            .OrderBy(p => p.RazonSocial, StringComparer.CurrentCulture);

        return activos.Concat(dadosDeBaja).ToArray();
    }

    /// <summary>
    /// Remesas del proveedor en estado 'Disponible' o 'Bloqueado por devolucion' con existencias,
    /// ordenadas por vencimiento ascendente para <c>DEV-CMB-LOTE-DEVOLUCION</c> (ESP-0025).
    /// </summary>
    public IReadOnlyList<DatosRemesaDto> RemesasDevolvibles(int idProveedor)
    {
        _sesion.ExigirRol(Rol.Administrador);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idProveedor);
        return _lotes.RemesasDevolvibles(idProveedor);
    }

    /// <summary>
    /// ESP-0026. Consulta las órdenes vigentes filtrando opcionalmente por proveedor y por texto libre
    /// (código visible <c>ORD-AAAA-NNN</c> o número de lote).
    /// </summary>
    public IReadOnlyList<OrdenDevolucion> Consultar(int? idProveedor, string? busqueda)
    {
        _sesion.ExigirRol(Rol.Administrador);

        if (idProveedor is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(idProveedor));
        }

        var registros = _repositorio.Consultar(idProveedor);
        var ordenes = HidratarOrdenes(registros);

        var termino = Normalizar(busqueda);
        if (termino is null)
        {
            return ordenes;
        }

        return ordenes
            .Where(o =>
                o.CodigoVisible.Contains(termino, StringComparison.OrdinalIgnoreCase)
                || o.Detalle.Any(d => d.NumeroLote.Contains(termino, StringComparison.OrdinalIgnoreCase)))
            .ToArray();
    }

    /// <summary>Obtiene una orden vigente con su proveedor y detalle hidratados (ESP-0026).</summary>
    public OrdenDevolucion Obtener(int idDevolucion)
    {
        _sesion.ExigirRol(Rol.Administrador);

        if (idDevolucion <= 0)
        {
            throw new ReglaDeNegocioException(MensajesDevolucion.OrdenObligatoria);
        }

        var registro = _repositorio.ObtenerPorId(idDevolucion);
        if (registro is null || registro.EstadoOrden == OrdenDevolucion.EstadoEliminada)
        {
            throw new ReglaDeNegocioException(MensajesDevolucion.OrdenObligatoria);
        }

        return HidratarOrdenes(new[] { registro })[0];
    }

    /// <summary>
    /// ESP-0025 y ESP-0027 (<c>DEV-BTN-AGREGAR-LINEA</c>): valida la remesa y la cantidad, y acumula si ya figura
    /// en el detalle actual (DEC-036).
    /// </summary>
    public DetalleDevolucion PrepararLinea(
        int? idProveedor,
        int? idLote,
        int cantidad,
        IReadOnlyList<DetalleDevolucion> detalleActual)
    {
        _sesion.ExigirRol(Rol.Administrador);
        ArgumentNullException.ThrowIfNull(detalleActual);

        if (idProveedor is null || idProveedor <= 0)
        {
            throw new ReglaDeNegocioException(MensajesDevolucion.ProveedorObligatorio);
        }

        if (idLote is null || idLote <= 0)
        {
            throw new ReglaDeNegocioException(MensajesDevolucion.RemesaObligatoria);
        }

        if (cantidad <= 0)
        {
            throw new ReglaDeNegocioException(MensajesDevolucion.CantidadInvalida);
        }

        var remesa = _lotes.DatosRemesas(new[] { idLote.Value }).SingleOrDefault()
            ?? throw new ReglaDeNegocioException(MensajesDevolucion.RemesaObligatoria);

        if (remesa.IdProveedor != idProveedor.Value)
        {
            throw new ReglaDeNegocioException(MensajesDevolucion.RemesaDeOtroProveedor);
        }

        if (!EsEstadoRemesaDevolvible(remesa.EstadoLote))
        {
            throw new ReglaDeNegocioException(MensajesDevolucion.EstadoRemesaNoAdmitido);
        }

        var existente = detalleActual.FirstOrDefault(l => l.IdLote == remesa.IdLote);
        var cantidadTotal = cantidad + (existente?.CantidadDevolver ?? 0);

        if (cantidadTotal > remesa.StockActual)
        {
            throw new ReglaDeNegocioException(
                MensajesDevolucion.StockInsuficienteParaLinea(remesa.NumeroLote, remesa.StockActual));
        }

        return new DetalleDevolucion
        {
            IdDetalleDevolucion = existente?.IdDetalleDevolucion ?? 0,
            IdDevolucion = existente?.IdDevolucion ?? 0,
            IdLote = remesa.IdLote,
            NombreMedicamento = remesa.NombreMedicamento,
            NumeroLote = remesa.NumeroLote,
            CantidadDevolver = cantidadTotal,
        };
    }

    /// <summary>
    /// ESP-0025. Registra la orden de devolución en estado 'Pendiente' sin descontar stock. Si el proveedor se da de baja
    /// mientras tanto, no queda ninguna orden (DEC-117).
    /// </summary>
    public int Crear(
        int? idProveedor,
        DateOnly fechaCreacion,
        string? motivo,
        string? comentario,
        IReadOnlyList<LineaDevolucionEscritura>? lineas)
    {
        _sesion.ExigirRol(Rol.Administrador);

        var proveedor = ValidarProveedorActivo(idProveedor);
        var lineasValidadas = ValidarLineasBase(lineas);
        var motivoValido = ValidarMotivoYComentario(motivo, comentario, out var comentarioNormalizado);

        var remesas = ObtenerRemesasPorId(lineasValidadas);
        foreach (var linea in lineasValidadas)
        {
            var remesa = remesas[linea.IdLote];
            if (remesa.IdProveedor != proveedor.IdProveedor)
            {
                throw new ReglaDeNegocioException(MensajesDevolucion.RemesaDeOtroProveedor);
            }

            if (!EsEstadoRemesaDevolvible(remesa.EstadoLote))
            {
                throw new ReglaDeNegocioException(MensajesDevolucion.EstadoRemesaNoAdmitido);
            }

            if (linea.CantidadDevolver > remesa.StockActual)
            {
                throw new ReglaDeNegocioException(
                    MensajesDevolucion.StockInsuficienteParaLinea(remesa.NumeroLote, remesa.StockActual));
            }
        }

        var nuevaOrden = new NuevaOrdenDevolucion
        {
            FechaCreacion = fechaCreacion,
            MotivoDevolucion = motivoValido,
            IdProveedor = proveedor.IdProveedor,
            Comentario = comentarioNormalizado,
            IdUsuario = _sesion.UsuarioActual.IdUsuario,
            Lineas = lineasValidadas,
        };

        return _repositorio.EjecutarTransaccion(u =>
        {
            var id = u.Crear(nuevaOrden);

            // DEC-117: el proveedor se vuelve a leer después de insertar la orden, no antes. La inserción espera a una baja
            // en curso, así que esta lectura ya ve su resultado; y una baja que empiece ahora espera a la orden y la ve.
            // Leído antes de insertar, el proveedor todavía podría darse de baja entre la lectura y la inserción.
            ValidarProveedorActivo(nuevaOrden.IdProveedor);
            return id;
        });
    }

    /// <summary>
    /// ESP-0027 (pasos 2–3): verifica que la orden esté 'Pendiente' antes de habilitar su edición.
    /// </summary>
    public OrdenDevolucion VerificarEdicion(int idDevolucion)
    {
        _sesion.ExigirRol(Rol.Administrador);

        var orden = Obtener(idDevolucion);
        if (orden.EstadoOrden == OrdenDevolucion.EstadoCompletada)
        {
            throw new ReglaDeNegocioException(MensajesDevolucion.OrdenYaDespachada);
        }

        return orden;
    }

    /// <summary>
    /// ESP-0027. Actualiza cabecera y detalle; si pasa a 'Completada', revalida stock y descuenta vía <see cref="ILotes.Descontar"/>
    /// dentro de la misma transacción SQL.
    /// </summary>
    public void Actualizar(
        int idDevolucion,
        string? motivo,
        string? comentario,
        string? estadoNuevo,
        IReadOnlyList<LineaDevolucionEscritura>? lineas)
    {
        _sesion.ExigirRol(Rol.Administrador);

        if (idDevolucion <= 0)
        {
            throw new ReglaDeNegocioException(MensajesDevolucion.OrdenObligatoria);
        }

        var lineasValidadas = ValidarLineasBase(lineas);
        var motivoValido = ValidarMotivoYComentario(motivo, comentario, out var comentarioNormalizado);
        var estadoValido = ValidarEstadoOrden(estadoNuevo);

        _repositorio.EjecutarTransaccion(u =>
        {
            var actual = u.ObtenerPorId(idDevolucion);
            if (actual is null || actual.EstadoOrden == OrdenDevolucion.EstadoEliminada)
            {
                throw new ReglaDeNegocioException(MensajesDevolucion.OrdenObligatoria);
            }

            if (actual.EstadoOrden == OrdenDevolucion.EstadoCompletada)
            {
                throw new ReglaDeNegocioException(MensajesDevolucion.OrdenYaDespachada);
            }

            var remesas = ObtenerRemesasPorId(lineasValidadas);
            foreach (var linea in lineasValidadas)
            {
                var remesa = remesas[linea.IdLote];
                if (remesa.IdProveedor != actual.IdProveedor)
                {
                    throw new ReglaDeNegocioException(MensajesDevolucion.RemesaDeOtroProveedor);
                }

                if (estadoValido == OrdenDevolucion.EstadoCompletada
                    && (!EsEstadoRemesaDevolvible(remesa.EstadoLote)
                        || linea.CantidadDevolver > remesa.StockActual))
                {
                    throw new ReglaDeNegocioException(
                        MensajesDevolucion.StockInsuficienteParaCompletar(remesa.NumeroLote));
                }
            }

            u.Actualizar(
                idDevolucion,
                new ActualizacionOrdenDevolucion
                {
                    MotivoDevolucion = motivoValido,
                    Comentario = comentarioNormalizado,
                    EstadoOrden = estadoValido,
                    Lineas = lineasValidadas,
                });

            if (estadoValido == OrdenDevolucion.EstadoCompletada)
            {
                // Las remesas se descuentan en orden de identificador, como en Ventas (VP-01): en orden distinto, una venta
                // y una devolución de las mismas remesas se bloquearían entre sí.
                foreach (var linea in lineasValidadas.OrderBy(linea => linea.IdLote))
                {
                    try
                    {
                        _lotes.Descontar(
                            linea.IdLote,
                            linea.CantidadDevolver,
                            TipoMovimientoLote.Devolucion,
                            _sesion.UsuarioActual.IdUsuario);
                    }
                    catch (InvalidOperationException)
                    {
                        // Otra operación se llevó el stock después de la validación de arriba: se revierte todo.
                        throw new ReglaDeNegocioException(
                            MensajesDevolucion.StockInsuficienteParaCompletar(remesas[linea.IdLote].NumeroLote));
                    }
                }
            }

            return true;
        });
    }

    /// <summary>
    /// ESP-0028: comprueba antes del modal de confirmación que la orden existe y no está 'Completada'.
    /// </summary>
    public void VerificarEliminacion(int idDevolucion)
    {
        _sesion.ExigirRol(Rol.Administrador);

        if (idDevolucion <= 0)
        {
            throw new ReglaDeNegocioException(MensajesDevolucion.OrdenObligatoria);
        }

        ExigirOrdenPendienteParaEliminar(_repositorio.ObtenerPorId(idDevolucion));
    }

    /// <summary>
    /// ESP-0028. Baja lógica: elimina las líneas del detalle y marca la cabecera como 'Eliminada' sin tocar el stock.
    /// </summary>
    public void Eliminar(int idDevolucion)
    {
        _sesion.ExigirRol(Rol.Administrador);

        if (idDevolucion <= 0)
        {
            throw new ReglaDeNegocioException(MensajesDevolucion.OrdenObligatoria);
        }

        _repositorio.EjecutarTransaccion(u =>
        {
            ExigirOrdenPendienteParaEliminar(u.ObtenerPorId(idDevolucion));
            u.EliminarLogicamente(idDevolucion);
            return true;
        });
    }

    private IReadOnlyList<OrdenDevolucion> HidratarOrdenes(IReadOnlyList<OrdenDevolucionRegistro> registros)
    {
        if (registros.Count == 0)
        {
            return Array.Empty<OrdenDevolucion>();
        }

        var idsLote = registros
            .SelectMany(o => o.Detalle)
            .Select(d => d.IdLote)
            .Where(id => id > 0)
            .Distinct()
            .ToArray();

        var remesasPorId = idsLote.Length == 0
            ? new Dictionary<int, DatosRemesaDto>()
            : _lotes.DatosRemesas(idsLote).ToDictionary(r => r.IdLote);

        var proveedoresPorId = new Dictionary<int, string>();
        foreach (var idProveedor in registros.Select(o => o.IdProveedor).Distinct())
        {
            proveedoresPorId[idProveedor] = _proveedores.ObtenerProveedor(idProveedor)?.RazonSocial ?? string.Empty;
        }

        return registros
            .Select(r => new OrdenDevolucion
            {
                IdDevolucion = r.IdDevolucion,
                CodigoVisible = OrdenDevolucion.FormatearCodigo(r.IdDevolucion, r.FechaCreacion),
                FechaCreacion = r.FechaCreacion,
                MotivoDevolucion = r.MotivoDevolucion,
                IdProveedor = r.IdProveedor,
                NombreProveedor = proveedoresPorId[r.IdProveedor],
                Comentario = r.Comentario,
                EstadoOrden = r.EstadoOrden,
                IdUsuario = r.IdUsuario,
                Detalle = r.Detalle.Select(d =>
                {
                    remesasPorId.TryGetValue(d.IdLote, out var remesa);
                    return new DetalleDevolucion
                    {
                        IdDetalleDevolucion = d.IdDetalleDevolucion,
                        IdDevolucion = d.IdDevolucion,
                        IdLote = d.IdLote,
                        NombreMedicamento = remesa?.NombreMedicamento ?? string.Empty,
                        NumeroLote = remesa?.NumeroLote ?? string.Empty,
                        CantidadDevolver = d.CantidadDevolver,
                    };
                }).ToArray(),
            })
            .ToArray();
    }

    private ProveedorDto ValidarProveedorActivo(int? idProveedor)
    {
        if (idProveedor is null || idProveedor <= 0)
        {
            throw new ReglaDeNegocioException(MensajesDevolucion.ProveedorObligatorio);
        }

        var proveedor = _proveedores.ObtenerProveedor(idProveedor.Value);
        if (proveedor is null || proveedor.Estado != EstadoRegistro.Activo)
        {
            throw new ReglaDeNegocioException(MensajesDevolucion.ProveedorNoExiste);
        }

        return proveedor;
    }

    private IReadOnlyDictionary<int, DatosRemesaDto> ObtenerRemesasPorId(
        IReadOnlyList<LineaDevolucionEscritura> lineas)
    {
        var ids = lineas.Select(l => l.IdLote).Distinct().ToArray();
        var remesas = _lotes.DatosRemesas(ids).ToDictionary(r => r.IdLote);

        foreach (var idLote in ids)
        {
            if (!remesas.ContainsKey(idLote))
            {
                throw new ReglaDeNegocioException(MensajesDevolucion.RemesaObligatoria);
            }
        }

        return remesas;
    }

    private static IReadOnlyList<LineaDevolucionEscritura> ValidarLineasBase(
        IReadOnlyList<LineaDevolucionEscritura>? lineas)
    {
        if (lineas is null || lineas.Count == 0)
        {
            throw new ReglaDeNegocioException(MensajesDevolucion.DetalleObligatorio);
        }

        var lotesVistos = new HashSet<int>();
        var resultado = new List<LineaDevolucionEscritura>(lineas.Count);

        foreach (var linea in lineas)
        {
            if (linea.IdLote <= 0)
            {
                throw new ReglaDeNegocioException(MensajesDevolucion.RemesaObligatoria);
            }

            if (linea.CantidadDevolver <= 0)
            {
                throw new ReglaDeNegocioException(MensajesDevolucion.CantidadInvalida);
            }

            if (!lotesVistos.Add(linea.IdLote))
            {
                throw new ReglaDeNegocioException(MensajesDevolucion.RemesaDuplicada);
            }

            resultado.Add(new LineaDevolucionEscritura
            {
                IdLote = linea.IdLote,
                CantidadDevolver = linea.CantidadDevolver,
            });
        }

        return resultado;
    }

    private static string ValidarMotivoYComentario(
        string? motivo,
        string? comentario,
        out string? comentarioNormalizado)
    {
        var motivoNormalizado = Normalizar(motivo);
        if (motivoNormalizado is not (OrdenDevolucion.MotivoPorVencimiento
            or OrdenDevolucion.MotivoPorDepuracionDeError))
        {
            throw new ReglaDeNegocioException(MensajesDevolucion.MotivoInvalido);
        }

        comentarioNormalizado = Normalizar(comentario);
        if (motivoNormalizado == OrdenDevolucion.MotivoPorDepuracionDeError
            && comentarioNormalizado is null)
        {
            throw new ReglaDeNegocioException(MensajesDevolucion.ComentarioObligatorio);
        }

        return motivoNormalizado;
    }

    private static string ValidarEstadoOrden(string? estadoOrden)
    {
        var estadoNormalizado = Normalizar(estadoOrden);
        if (estadoNormalizado is not (OrdenDevolucion.EstadoPendiente
            or OrdenDevolucion.EstadoCompletada))
        {
            throw new ReglaDeNegocioException(MensajesDevolucion.EstadoOrdenInvalido);
        }

        return estadoNormalizado;
    }

    private static void ExigirOrdenPendienteParaEliminar(OrdenDevolucionRegistro? registro)
    {
        if (registro is null || registro.EstadoOrden == OrdenDevolucion.EstadoEliminada)
        {
            throw new ReglaDeNegocioException(MensajesDevolucion.OrdenObligatoria);
        }

        if (registro.EstadoOrden == OrdenDevolucion.EstadoCompletada)
        {
            throw new ReglaDeNegocioException(MensajesDevolucion.OrdenCompletadaNoEliminable);
        }
    }

    private static bool EsEstadoRemesaDevolvible(EstadoLote estado) =>
        estado is EstadoLote.Disponible or EstadoLote.BloqueadoPorDevolucion;

    private static string? Normalizar(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
