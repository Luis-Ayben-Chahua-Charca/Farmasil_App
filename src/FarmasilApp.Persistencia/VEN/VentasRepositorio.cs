using System.Data;
using System.Globalization;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.VEN;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Persistencia.VEN;

/// <summary>
/// Implementación SQL real de <see cref="IVentasRepositorio"/>. Escribe únicamente <c>TBL_REGISTRO_VENTAS</c> y
/// <c>TBL_DETALLE_VENTAS</c> (DEC-055, DEC-057, DEC-110); de otra tabla solo lee <c>TBL_COMPROBANTES_TRIBUTARIOS</c>, para
/// saber si la venta tiene comprobantes (H1). Comparte su transacción mediante <see cref="ContextoTransaccionSql"/> para que
/// <c>ILotes.Descontar</c> e <c>ILotes.Restituir</c> participen de ella (ESP-0001, ESP-0003, ESP-0004, VP-01, DEC-094).
/// </summary>
public sealed class VentasRepositorio : IVentasRepositorio
{
    private readonly OpcionesBaseDatos _opciones;
    private readonly ContextoTransaccionSql _contextoTransaccion;

    /// <summary>
    /// El contexto llega solo por inyección (DEC-094): es el singleton que comparte la transacción con
    /// <c>ILotes.Descontar</c>. Un contexto propio dejaría esa escritura fuera de ella.
    /// </summary>
    public VentasRepositorio(
        OpcionesBaseDatos opciones,
        ContextoTransaccionSql contextoTransaccion)
    {
        _opciones = opciones ?? throw new ArgumentNullException(nameof(opciones));
        _contextoTransaccion = contextoTransaccion ?? throw new ArgumentNullException(nameof(contextoTransaccion));
    }

    public T EjecutarTransaccion<T>(Func<IVentasUnidadTrabajo, T> operacion)
    {
        ArgumentNullException.ThrowIfNull(operacion);

        using var conexion = new SqlConnection(_opciones.CadenaConexion);
        conexion.Open();

        // Alcanza con READ COMMITTED: la venta que se cambia y las remesas se reservan con UPDLOCK, y los comprobantes se
        // leen con HOLDLOCK (DEC-112, DEC-118). Con SERIALIZABLE, dos cambios de ventas distintas se interbloqueaban.
        return TransaccionSql.Confirmada(conexion, transaccion =>
        {
            using var alcance = _contextoTransaccion.Establecer(conexion, transaccion);
            return operacion(new UnidadTrabajo(conexion, transaccion));
        });
    }

    public IReadOnlyList<VentaGuardada> Consultar(
        DateTime? desde,
        DateTime? hasta,
        IReadOnlyCollection<int>? ids,
        IReadOnlyCollection<int>? idsExcluidos)
    {
        // Intervalo semiabierto sobre fecha_hora (DEC-037). Las líneas se leen con el mismo filtro, en una segunda
        // consulta, para no repetir la cabecera en cada línea. Las dos ven el mismo instante (DEC-119).
        var filtro = """
            (@desde IS NULL OR v.fecha_hora >= @desde)
              AND (@hasta IS NULL OR v.fecha_hora < @hasta)
            """;

        // Cada lista se agrega solo si se usa: con «@ids IS NULL OR …», SQL Server la recorrería por cada venta.
        if (ids is not null)
        {
            filtro += $" AND v.id_venta IN {ListaDeIds.Subconsulta("@ids")}";
        }

        if (idsExcluidos is { Count: > 0 })
        {
            filtro += $" AND v.id_venta NOT IN {ListaDeIds.Subconsulta("@idsExcluidos")}";
        }

        var sqlCabeceras = $"""
            SELECT v.id_venta,
                   v.fecha_hora,
                   v.monto_total,
                   v.id_metodo_pago,
                   v.id_usuario
            FROM dbo.TBL_REGISTRO_VENTAS AS v
            WHERE {filtro}
            ORDER BY v.id_venta;
            """;

        var sqlLineas = $"""
            SELECT d.id_venta,
                   d.id_lote,
                   d.cantidad,
                   d.precio_unitario,
                   d.presentacion,
                   d.unidades_por_presentacion,
                   d.costo_unitario
            FROM dbo.TBL_DETALLE_VENTAS AS d
            INNER JOIN dbo.TBL_REGISTRO_VENTAS AS v
                ON v.id_venta = d.id_venta
            WHERE {filtro}
            ORDER BY d.id_venta,
                     d.id_detalle_venta;
            """;

        using var conexion = new SqlConnection(_opciones.CadenaConexion);
        conexion.Open();

        return TransaccionSql.Instantanea(conexion, transaccion => Leer(
            conexion,
            transaccion,
            sqlCabeceras,
            sqlLineas,
            comando =>
            {
                comando.Parameters.Add("@desde", SqlDbType.DateTime2).Value = (object?)desde ?? DBNull.Value;
                comando.Parameters.Add("@hasta", SqlDbType.DateTime2).Value = (object?)hasta ?? DBNull.Value;

                if (ids is not null)
                {
                    ListaDeIds.Agregar(comando, "@ids", ids);
                }

                if (idsExcluidos is { Count: > 0 })
                {
                    ListaDeIds.Agregar(comando, "@idsExcluidos", idsExcluidos);
                }
            }));
    }

    public VentaGuardada? Obtener(int idVenta)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idVenta);

        using var conexion = new SqlConnection(_opciones.CadenaConexion);
        conexion.Open();

        return TransaccionSql.Instantanea(
            conexion,
            transaccion => LeerVenta(conexion, transaccion, idVenta, reservar: false));
    }

    public ComprobantesDeVenta Comprobantes(int idVenta)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idVenta);

        using var conexion = new SqlConnection(_opciones.CadenaConexion);
        conexion.Open();

        return LeerComprobantes(conexion, transaccion: null, idVenta);
    }

    // Para cambiar la venta se reserva la cabecera con UPDLOCK, que es compatible con el bloqueo compartido que toma la
    // clave foránea al insertar un comprobante: así las dos operaciones se esperan y no se bloquean entre sí (DEC-118).
    private static VentaGuardada? LeerVenta(
        SqlConnection conexion,
        SqlTransaction transaccion,
        int idVenta,
        bool reservar)
    {
        var reserva = reservar ? " WITH (UPDLOCK, ROWLOCK)" : string.Empty;
        var sqlCabeceras = $"""
            SELECT v.id_venta,
                   v.fecha_hora,
                   v.monto_total,
                   v.id_metodo_pago,
                   v.id_usuario
            FROM dbo.TBL_REGISTRO_VENTAS AS v{reserva}
            WHERE v.id_venta = @idVenta;
            """;

        const string sqlLineas = """
            SELECT d.id_venta,
                   d.id_lote,
                   d.cantidad,
                   d.precio_unitario,
                   d.presentacion,
                   d.unidades_por_presentacion,
                   d.costo_unitario
            FROM dbo.TBL_DETALLE_VENTAS AS d
            WHERE d.id_venta = @idVenta
            ORDER BY d.id_detalle_venta;
            """;

        return Leer(
                conexion,
                transaccion,
                sqlCabeceras,
                sqlLineas,
                comando => comando.Parameters.Add("@idVenta", SqlDbType.Int).Value = idVenta)
            .SingleOrDefault();
    }

    private static ComprobantesDeVenta LeerComprobantes(SqlConnection conexion, SqlTransaction? transaccion, int idVenta)
    {
        const string sql = """
            SELECT COUNT(*),
                   COUNT(CASE WHEN c.estado_documento = N'Emitido' THEN 1 END)
            FROM dbo.TBL_COMPROBANTES_TRIBUTARIOS AS c WITH (HOLDLOCK)
            WHERE c.id_venta = @idVenta;
            """;

        using var comando = new SqlCommand(sql, conexion, transaccion);
        comando.Parameters.Add("@idVenta", SqlDbType.Int).Value = idVenta;
        using var lector = comando.ExecuteReader();
        lector.Read();

        return (lector.GetInt32(0), lector.GetInt32(1)) switch
        {
            (0, _) => ComprobantesDeVenta.Ninguno,
            (_, 0) => ComprobantesDeVenta.SoloAnulados,
            _ => ComprobantesDeVenta.Emitido,
        };
    }

    public IReadOnlyList<int> LotesVendidos()
    {
        const string sql = """
            SELECT DISTINCT d.id_lote
            FROM dbo.TBL_DETALLE_VENTAS AS d
            ORDER BY d.id_lote;
            """;

        using var conexion = new SqlConnection(_opciones.CadenaConexion);
        conexion.Open();
        using var comando = new SqlCommand(sql, conexion);
        using var lector = comando.ExecuteReader();

        var lotes = new List<int>();
        while (lector.Read())
        {
            lotes.Add(lector.GetInt32(0));
        }

        return lotes;
    }

    private static IReadOnlyList<VentaGuardada> Leer(
        SqlConnection conexion,
        SqlTransaction transaccion,
        string sqlCabeceras,
        string sqlLineas,
        Action<SqlCommand> parametros)
    {
        // Las cabeceras van primero: al cambiar una venta, su lectura es la que la reserva.
        var cabeceras = new List<VentaGuardada>();
        using (var comando = new SqlCommand(sqlCabeceras, conexion, transaccion))
        {
            parametros(comando);
            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                cabeceras.Add(new VentaGuardada(
                    lector.GetInt32(0),
                    lector.GetDateTime(1),
                    lector.GetDecimal(2),
                    lector.GetInt32(3),
                    lector.GetInt32(4),
                    Array.Empty<LineaGuardada>()));
            }
        }

        var lineas = new Dictionary<int, List<LineaGuardada>>();
        using (var comando = new SqlCommand(sqlLineas, conexion, transaccion))
        {
            parametros(comando);
            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                var idVenta = lector.GetInt32(0);
                if (!lineas.TryGetValue(idVenta, out var deLaVenta))
                {
                    deLaVenta = new List<LineaGuardada>();
                    lineas.Add(idVenta, deLaVenta);
                }

                deLaVenta.Add(new LineaGuardada(
                    lector.GetInt32(1),
                    LeerPresentacion(lector.GetString(4)),
                    lector.GetInt32(5),
                    lector.GetInt32(2),
                    lector.GetDecimal(3),
                    lector.IsDBNull(6) ? null : lector.GetDecimal(6)));
            }
        }

        return cabeceras
            .Select(venta => lineas.TryGetValue(venta.IdVenta, out var deLaVenta) ? venta with { Lineas = deLaVenta } : venta)
            .ToArray();
    }

    private static Presentacion LeerPresentacion(string literal) =>
        Enum.TryParse<Presentacion>(literal, ignoreCase: false, out var presentacion)
            ? presentacion
            : throw new InvalidOperationException($"Presentación desconocida: '{literal}'.");

    private sealed class UnidadTrabajo : IVentasUnidadTrabajo
    {
        private readonly SqlConnection _conexion;
        private readonly SqlTransaction _tx;

        public UnidadTrabajo(SqlConnection conexion, SqlTransaction tx)
        {
            _conexion = conexion;
            _tx = tx;
        }

        public int Registrar(NuevaVenta venta)
        {
            ArgumentNullException.ThrowIfNull(venta);
            if (venta.Lineas.Count == 0)
            {
                throw new ArgumentException("La venta debe tener al menos una línea.", nameof(venta));
            }

            const string sqlCabecera = """
                INSERT INTO dbo.TBL_REGISTRO_VENTAS
                (
                    fecha_hora,
                    monto_total,
                    id_metodo_pago,
                    id_usuario
                )
                VALUES
                (
                    @fechaHora,
                    @montoTotal,
                    @idMetodoPago,
                    @idUsuario
                );

                SELECT CAST(SCOPE_IDENTITY() AS int);
                """;

            int idVenta;
            using (var cabecera = new SqlCommand(sqlCabecera, _conexion, _tx))
            {
                cabecera.Parameters.Add("@fechaHora", SqlDbType.DateTime2).Value = venta.FechaHora;
                AgregarMonto(cabecera, "@montoTotal", venta.MontoTotal);
                cabecera.Parameters.Add("@idMetodoPago", SqlDbType.Int).Value = venta.IdMetodoPago;
                cabecera.Parameters.Add("@idUsuario", SqlDbType.Int).Value = venta.IdUsuario;

                idVenta = Convert.ToInt32(cabecera.ExecuteScalar(), CultureInfo.InvariantCulture);
            }

            foreach (var linea in venta.Lineas)
            {
                InsertarLinea(idVenta, linea);
            }

            return idVenta;
        }

        public VentaGuardada? LeerParaCambiar(int idVenta) =>
            LeerVenta(_conexion, _tx, idVenta, reservar: true);

        public ComprobantesDeVenta Comprobantes(int idVenta) => LeerComprobantes(_conexion, _tx, idVenta);

        public void Actualizar(int idVenta, decimal montoTotal, int idMetodoPago, IReadOnlyList<LineaVenta> lineas)
        {
            ArgumentNullException.ThrowIfNull(lineas);
            if (lineas.Count == 0)
            {
                throw new ArgumentException("La venta debe tener al menos una línea.", nameof(lineas));
            }

            const string sqlCabecera = """
                UPDATE dbo.TBL_REGISTRO_VENTAS
                SET monto_total = @montoTotal,
                    id_metodo_pago = @idMetodoPago
                WHERE id_venta = @idVenta;
                """;

            using (var cabecera = new SqlCommand(sqlCabecera, _conexion, _tx))
            {
                cabecera.Parameters.Add("@idVenta", SqlDbType.Int).Value = idVenta;
                AgregarMonto(cabecera, "@montoTotal", montoTotal);
                cabecera.Parameters.Add("@idMetodoPago", SqlDbType.Int).Value = idMetodoPago;
                cabecera.ExecuteNonQuery();
            }

            var sqlQuitadas = $"""
                DELETE FROM dbo.TBL_DETALLE_VENTAS
                WHERE id_venta = @idVenta
                  AND presentacion = @presentacion
                  AND id_lote NOT IN {ListaDeIds.Subconsulta("@lotes")};
                """;

            // Una línea es de una remesa y una presentación (DEC-135).
            foreach (var presentacion in Enum.GetValues<Presentacion>())
            {
                using var quitadas = new SqlCommand(sqlQuitadas, _conexion, _tx);
                quitadas.Parameters.Add("@idVenta", SqlDbType.Int).Value = idVenta;
                AgregarPresentacion(quitadas, presentacion);
                ListaDeIds.Agregar(
                    quitadas,
                    "@lotes",
                    lineas.Where(linea => linea.Presentacion == presentacion).Select(linea => linea.IdLote));
                quitadas.ExecuteNonQuery();
            }

            // La línea que sigue en la venta conserva su fila, con su precio, sus unidades y su costo (ESP-0003); la nueva
            // se inserta.
            const string sqlCantidad = """
                UPDATE dbo.TBL_DETALLE_VENTAS
                SET cantidad = @cantidad
                WHERE id_venta = @idVenta
                  AND id_lote = @idLote
                  AND presentacion = @presentacion;
                """;

            foreach (var linea in lineas)
            {
                using var existente = new SqlCommand(sqlCantidad, _conexion, _tx);
                existente.Parameters.Add("@idVenta", SqlDbType.Int).Value = idVenta;
                existente.Parameters.Add("@idLote", SqlDbType.Int).Value = linea.IdLote;
                existente.Parameters.Add("@cantidad", SqlDbType.Int).Value = linea.Cantidad;
                AgregarPresentacion(existente, linea.Presentacion);
                if (existente.ExecuteNonQuery() == 0)
                {
                    InsertarLinea(idVenta, linea);
                }
            }
        }

        public void Eliminar(int idVenta)
        {
            const string sql = """
                DELETE FROM dbo.TBL_DETALLE_VENTAS
                WHERE id_venta = @idVenta;

                DELETE FROM dbo.TBL_REGISTRO_VENTAS
                WHERE id_venta = @idVenta;
                """;

            using var comando = new SqlCommand(sql, _conexion, _tx);
            comando.Parameters.Add("@idVenta", SqlDbType.Int).Value = idVenta;
            comando.ExecuteNonQuery();
        }

        private void InsertarLinea(int idVenta, LineaVenta linea)
        {
            const string sql = """
                INSERT INTO dbo.TBL_DETALLE_VENTAS
                (
                    id_venta,
                    id_lote,
                    cantidad,
                    precio_unitario,
                    presentacion,
                    unidades_por_presentacion,
                    costo_unitario
                )
                VALUES
                (
                    @idVenta,
                    @idLote,
                    @cantidad,
                    @precioUnitario,
                    @presentacion,
                    @unidadesPorPresentacion,
                    @costoUnitario
                );
                """;

            using var comando = new SqlCommand(sql, _conexion, _tx);
            comando.Parameters.Add("@idVenta", SqlDbType.Int).Value = idVenta;
            comando.Parameters.Add("@idLote", SqlDbType.Int).Value = linea.IdLote;
            comando.Parameters.Add("@cantidad", SqlDbType.Int).Value = linea.Cantidad;
            AgregarMonto(comando, "@precioUnitario", linea.PrecioUnitario);
            AgregarPresentacion(comando, linea.Presentacion);
            comando.Parameters.Add("@unidadesPorPresentacion", SqlDbType.Int).Value = linea.UnidadesPorPresentacion;

            // DECIMAL(10,4): lo pagado por unidad se guarda con cuatro decimales.
            var costo = comando.Parameters.Add("@costoUnitario", SqlDbType.Decimal);
            costo.Precision = 10;
            costo.Scale = 4;
            costo.Value = (object?)linea.CostoUnitario ?? DBNull.Value;
            comando.ExecuteNonQuery();
        }

        private static void AgregarPresentacion(SqlCommand comando, Presentacion presentacion) =>
            comando.Parameters.Add("@presentacion", SqlDbType.NVarChar, 10).Value = presentacion.ToString();

        // DECIMAL(10,2) del diccionario de datos.
        private static void AgregarMonto(SqlCommand comando, string nombre, decimal valor)
        {
            var parametro = comando.Parameters.Add(nombre, SqlDbType.Decimal);
            parametro.Precision = 10;
            parametro.Scale = 2;
            parametro.Value = valor;
        }
    }
}
