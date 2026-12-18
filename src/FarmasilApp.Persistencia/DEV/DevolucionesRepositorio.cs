using System.Data;
using FarmasilApp.Modelo.DEV;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Persistencia.DEV;

/// <summary>
/// Implementación SQL real de <see cref="IDevolucionesRepositorio"/>.
/// Lee y escribe únicamente <c>TBL_ORDENES_DEVOLUCION</c> y <c>TBL_DETALLE_DEVOLUCION</c> (DEC-055, DEC-057),
/// y comparte su transacción mediante <see cref="ContextoTransaccionSql"/> para coordinar <c>ILotes.Descontar</c> (ESP-0027).
/// </summary>
public sealed class DevolucionesRepositorio : IDevolucionesRepositorio
{
    private readonly OpcionesBaseDatos _opciones;
    private readonly ContextoTransaccionSql _contextoTransaccion;

    /// <summary>
    /// El contexto llega solo por inyección (DEC-094): es el singleton que comparte la transacción con
    /// <c>ILotes.Descontar</c>. Un contexto propio dejaría esa escritura fuera de ella.
    /// </summary>
    public DevolucionesRepositorio(
        OpcionesBaseDatos opciones,
        ContextoTransaccionSql contextoTransaccion)
    {
        _opciones = opciones ?? throw new ArgumentNullException(nameof(opciones));
        _contextoTransaccion = contextoTransaccion ?? throw new ArgumentNullException(nameof(contextoTransaccion));
    }

    public IReadOnlyList<OrdenDevolucionRegistro> Consultar(int? idProveedor)
    {
        const string sqlOrdenes = """
            SELECT
                o.id_devolucion,
                o.fecha_creacion,
                o.motivo_devolucion,
                o.id_proveedor,
                o.comentario,
                o.estado_orden,
                o.id_usuario
            FROM dbo.TBL_ORDENES_DEVOLUCION AS o
            WHERE o.estado_orden <> N'Eliminada'
              AND (@idProveedor IS NULL OR o.id_proveedor = @idProveedor)
            ORDER BY o.fecha_creacion DESC, o.id_devolucion DESC;
            """;

        const string sqlDetalles = """
            SELECT
                d.id_detalle_dev,
                d.id_devolucion,
                d.id_lote,
                d.cantidad_devolver
            FROM dbo.TBL_DETALLE_DEVOLUCION AS d
            INNER JOIN dbo.TBL_ORDENES_DEVOLUCION AS o
                ON o.id_devolucion = d.id_devolucion
            WHERE o.estado_orden <> N'Eliminada'
              AND (@idProveedor IS NULL OR o.id_proveedor = @idProveedor)
            ORDER BY d.id_devolucion, d.id_detalle_dev;
            """;

        using var conexion = Abrir();

        // Las dos consultas ven el mismo instante: la orden y su detalle siempre corresponden (DEC-119).
        return TransaccionSql.Instantanea(
            conexion,
            transaccion => Leer(conexion, transaccion, sqlOrdenes, sqlDetalles, idProveedor));
    }

    private static IReadOnlyList<OrdenDevolucionRegistro> Leer(
        SqlConnection conexion,
        SqlTransaction transaccion,
        string sqlOrdenes,
        string sqlDetalles,
        int? idProveedor)
    {
        var cabeceras = new List<(
            int IdDevolucion,
            DateOnly FechaCreacion,
            string Motivo,
            int IdProveedor,
            string? Comentario,
            string Estado,
            int IdUsuario)>();

        using (var cmdOrdenes = new SqlCommand(sqlOrdenes, conexion, transaccion))
        {
            cmdOrdenes.Parameters.Add("@idProveedor", SqlDbType.Int).Value =
                (object?)idProveedor ?? DBNull.Value;

            using var lector = cmdOrdenes.ExecuteReader();
            while (lector.Read())
            {
                cabeceras.Add((
                    lector.GetInt32(0),
                    DateOnly.FromDateTime(lector.GetDateTime(1)),
                    lector.GetString(2),
                    lector.GetInt32(3),
                    lector.IsDBNull(4) ? null : lector.GetString(4),
                    lector.GetString(5),
                    lector.GetInt32(6)));
            }
        }

        if (cabeceras.Count == 0)
        {
            return Array.Empty<OrdenDevolucionRegistro>();
        }

        var detallesPorOrden = new Dictionary<int, List<DetalleDevolucionRegistro>>();
        using (var cmdDetalles = new SqlCommand(sqlDetalles, conexion, transaccion))
        {
            cmdDetalles.Parameters.Add("@idProveedor", SqlDbType.Int).Value =
                (object?)idProveedor ?? DBNull.Value;

            using var lector = cmdDetalles.ExecuteReader();
            while (lector.Read())
            {
                var detalle = LeerDetalle(lector);
                if (!detallesPorOrden.TryGetValue(detalle.IdDevolucion, out var lista))
                {
                    lista = new List<DetalleDevolucionRegistro>();
                    detallesPorOrden[detalle.IdDevolucion] = lista;
                }

                lista.Add(detalle);
            }
        }

        return cabeceras
            .Select(c => new OrdenDevolucionRegistro
            {
                IdDevolucion = c.IdDevolucion,
                FechaCreacion = c.FechaCreacion,
                MotivoDevolucion = c.Motivo,
                IdProveedor = c.IdProveedor,
                Comentario = c.Comentario,
                EstadoOrden = c.Estado,
                IdUsuario = c.IdUsuario,
                Detalle = detallesPorOrden.TryGetValue(c.IdDevolucion, out var lista)
                    ? lista.ToArray()
                    : Array.Empty<DetalleDevolucionRegistro>(),
            })
            .ToArray();
    }

    public OrdenDevolucionRegistro? ObtenerPorId(int idDevolucion)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idDevolucion);

        using var conexion = Abrir();
        return TransaccionSql.Instantanea(
            conexion,
            transaccion => ObtenerPorIdInterno(conexion, transaccion, idDevolucion, bloquear: false));
    }

    public T EjecutarTransaccion<T>(Func<IDevolucionesUnidadTrabajo, T> operacion)
    {
        ArgumentNullException.ThrowIfNull(operacion);

        using var conexion = Abrir();

        // Alcanza con READ COMMITTED: la orden que se cambia se reserva con UPDLOCK y HOLDLOCK y las remesas con UPDLOCK
        // (DEC-112), y una baja del proveedor espera a la orden recién insertada (DEC-117).
        return TransaccionSql.Confirmada(conexion, transaccion =>
        {
            using var alcance = _contextoTransaccion.Establecer(conexion, transaccion);
            return operacion(new UnidadTrabajo(conexion, transaccion));
        });
    }

    private SqlConnection Abrir()
    {
        var conexion = new SqlConnection(_opciones.CadenaConexion);
        conexion.Open();
        return conexion;
    }

    private static OrdenDevolucionRegistro? ObtenerPorIdInterno(
        SqlConnection conexion,
        SqlTransaction transaccion,
        int idDevolucion,
        bool bloquear)
    {
        var sugerenciaBloqueo = bloquear ? " WITH (UPDLOCK, HOLDLOCK)" : string.Empty;
        var sqlCabecera = $"""
            SELECT
                id_devolucion,
                fecha_creacion,
                motivo_devolucion,
                id_proveedor,
                comentario,
                estado_orden,
                id_usuario
            FROM dbo.TBL_ORDENES_DEVOLUCION{sugerenciaBloqueo}
            WHERE id_devolucion = @idDevolucion;
            """;

        const string sqlDetalle = """
            SELECT
                id_detalle_dev,
                id_devolucion,
                id_lote,
                cantidad_devolver
            FROM dbo.TBL_DETALLE_DEVOLUCION
            WHERE id_devolucion = @idDevolucion
            ORDER BY id_detalle_dev;
            """;

        int id;
        DateOnly fecha;
        string motivo;
        int idProveedor;
        string? comentario;
        string estado;
        int idUsuario;

        using (var cmdCabecera = new SqlCommand(sqlCabecera, conexion, transaccion))
        {
            cmdCabecera.Parameters.Add("@idDevolucion", SqlDbType.Int).Value = idDevolucion;

            using var lector = cmdCabecera.ExecuteReader();
            if (!lector.Read())
            {
                return null;
            }

            id = lector.GetInt32(0);
            fecha = DateOnly.FromDateTime(lector.GetDateTime(1));
            motivo = lector.GetString(2);
            idProveedor = lector.GetInt32(3);
            comentario = lector.IsDBNull(4) ? null : lector.GetString(4);
            estado = lector.GetString(5);
            idUsuario = lector.GetInt32(6);
        }

        var detalle = new List<DetalleDevolucionRegistro>();
        using (var cmdDetalle = new SqlCommand(sqlDetalle, conexion, transaccion))
        {
            cmdDetalle.Parameters.Add("@idDevolucion", SqlDbType.Int).Value = idDevolucion;

            using var lector = cmdDetalle.ExecuteReader();
            while (lector.Read())
            {
                detalle.Add(LeerDetalle(lector));
            }
        }

        return new OrdenDevolucionRegistro
        {
            IdDevolucion = id,
            FechaCreacion = fecha,
            MotivoDevolucion = motivo,
            IdProveedor = idProveedor,
            Comentario = comentario,
            EstadoOrden = estado,
            IdUsuario = idUsuario,
            Detalle = detalle.ToArray(),
        };
    }

    private static DetalleDevolucionRegistro LeerDetalle(SqlDataReader lector) =>
        new()
        {
            IdDetalleDevolucion = lector.GetInt32(0),
            IdDevolucion = lector.GetInt32(1),
            IdLote = lector.GetInt32(2),
            CantidadDevolver = lector.GetInt32(3),
        };

    private static void InsertarLineas(
        SqlConnection conexion,
        SqlTransaction transaccion,
        int idDevolucion,
        IReadOnlyList<LineaDevolucionEscritura> lineas)
    {
        const string sqlLinea = """
            INSERT INTO dbo.TBL_DETALLE_DEVOLUCION (id_devolucion, id_lote, cantidad_devolver)
            VALUES (@idDevolucion, @idLote, @cantidadDevolver);
            """;

        foreach (var linea in lineas)
        {
            using var cmdLinea = new SqlCommand(sqlLinea, conexion, transaccion);
            cmdLinea.Parameters.Add("@idDevolucion", SqlDbType.Int).Value = idDevolucion;
            cmdLinea.Parameters.Add("@idLote", SqlDbType.Int).Value = linea.IdLote;
            cmdLinea.Parameters.Add("@cantidadDevolver", SqlDbType.Int).Value = linea.CantidadDevolver;
            cmdLinea.ExecuteNonQuery();
        }
    }

    private sealed class UnidadTrabajo : IDevolucionesUnidadTrabajo
    {
        private readonly SqlConnection _conexion;
        private readonly SqlTransaction _tx;

        internal UnidadTrabajo(SqlConnection conexion, SqlTransaction tx)
        {
            _conexion = conexion;
            _tx = tx;
        }

        public OrdenDevolucionRegistro? ObtenerPorId(int idDevolucion) =>
            ObtenerPorIdInterno(_conexion, _tx, idDevolucion, bloquear: true);

        public int Crear(NuevaOrdenDevolucion orden)
        {
            ArgumentNullException.ThrowIfNull(orden);

            const string sqlOrden = """
                INSERT INTO dbo.TBL_ORDENES_DEVOLUCION
                (
                    fecha_creacion,
                    motivo_devolucion,
                    id_proveedor,
                    comentario,
                    estado_orden,
                    id_usuario
                )
                VALUES
                (
                    @fechaCreacion,
                    @motivo,
                    @idProveedor,
                    @comentario,
                    N'Pendiente',
                    @idUsuario
                );

                SELECT CAST(SCOPE_IDENTITY() AS int);
                """;

            int idDevolucion;
            using (var cmdOrden = new SqlCommand(sqlOrden, _conexion, _tx))
            {
                cmdOrden.Parameters.Add("@fechaCreacion", SqlDbType.Date).Value =
                    orden.FechaCreacion.ToDateTime(TimeOnly.MinValue);
                cmdOrden.Parameters.Add("@motivo", SqlDbType.NVarChar, 50).Value = orden.MotivoDevolucion;
                cmdOrden.Parameters.Add("@idProveedor", SqlDbType.Int).Value = orden.IdProveedor;
                cmdOrden.Parameters.Add("@comentario", SqlDbType.NVarChar, -1).Value =
                    (object?)orden.Comentario ?? DBNull.Value;
                cmdOrden.Parameters.Add("@idUsuario", SqlDbType.Int).Value = orden.IdUsuario;

                idDevolucion = Convert.ToInt32(cmdOrden.ExecuteScalar(), System.Globalization.CultureInfo.InvariantCulture);
            }

            InsertarLineas(_conexion, _tx, idDevolucion, orden.Lineas);
            return idDevolucion;
        }

        public void Actualizar(int idDevolucion, ActualizacionOrdenDevolucion actualizacion)
        {
            ArgumentNullException.ThrowIfNull(actualizacion);

            const string sqlActualizarOrden = """
                UPDATE dbo.TBL_ORDENES_DEVOLUCION
                SET motivo_devolucion = @motivo,
                    comentario = @comentario,
                    estado_orden = @estadoOrden
                WHERE id_devolucion = @idDevolucion;
                """;

            const string sqlEliminarDetalle = """
                DELETE FROM dbo.TBL_DETALLE_DEVOLUCION
                WHERE id_devolucion = @idDevolucion;
                """;

            // DEC-119: el detalle antes que la orden, en el mismo sentido en que se leen las órdenes pendientes. Al revés, la
            // lectura y esta escritura se interbloquean.
            using (var cmdLimpiarDetalle = new SqlCommand(sqlEliminarDetalle, _conexion, _tx))
            {
                cmdLimpiarDetalle.Parameters.Add("@idDevolucion", SqlDbType.Int).Value = idDevolucion;
                cmdLimpiarDetalle.ExecuteNonQuery();
            }

            InsertarLineas(_conexion, _tx, idDevolucion, actualizacion.Lineas);

            using (var cmdActualizar = new SqlCommand(sqlActualizarOrden, _conexion, _tx))
            {
                cmdActualizar.Parameters.Add("@motivo", SqlDbType.NVarChar, 50).Value = actualizacion.MotivoDevolucion;
                cmdActualizar.Parameters.Add("@comentario", SqlDbType.NVarChar, -1).Value =
                    (object?)actualizacion.Comentario ?? DBNull.Value;
                cmdActualizar.Parameters.Add("@estadoOrden", SqlDbType.NVarChar, 15).Value = actualizacion.EstadoOrden;
                cmdActualizar.Parameters.Add("@idDevolucion", SqlDbType.Int).Value = idDevolucion;

                if (cmdActualizar.ExecuteNonQuery() != 1)
                {
                    throw new InvalidOperationException($"La orden de devolución {idDevolucion} no existe.");
                }
            }
        }

        public void EliminarLogicamente(int idDevolucion)
        {
            const string sqlEliminarDetalle = """
                DELETE FROM dbo.TBL_DETALLE_DEVOLUCION
                WHERE id_devolucion = @idDevolucion;
                """;

            const string sqlBajaLogica = """
                UPDATE dbo.TBL_ORDENES_DEVOLUCION
                SET estado_orden = N'Eliminada'
                WHERE id_devolucion = @idDevolucion;
                """;

            using (var cmdDetalle = new SqlCommand(sqlEliminarDetalle, _conexion, _tx))
            {
                cmdDetalle.Parameters.Add("@idDevolucion", SqlDbType.Int).Value = idDevolucion;
                cmdDetalle.ExecuteNonQuery();
            }

            using var cmdBaja = new SqlCommand(sqlBajaLogica, _conexion, _tx);
            cmdBaja.Parameters.Add("@idDevolucion", SqlDbType.Int).Value = idDevolucion;

            if (cmdBaja.ExecuteNonQuery() != 1)
            {
                throw new InvalidOperationException($"La orden de devolución {idDevolucion} no existe.");
            }
        }
    }
}
