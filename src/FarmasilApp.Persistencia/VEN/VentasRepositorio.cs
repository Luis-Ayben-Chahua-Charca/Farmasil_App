using System.Data;
using System.Globalization;
using FarmasilApp.Modelo.VEN;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Persistencia.VEN;

/// <summary>
/// Implementación SQL real de <see cref="IVentasRepositorio"/>. Lee y escribe únicamente <c>TBL_REGISTRO_VENTAS</c> y
/// <c>TBL_DETALLE_VENTAS</c> (DEC-055, DEC-057, DEC-110) y comparte su transacción mediante <see cref="ContextoTransaccionSql"/>
/// para que <c>ILotes.Descontar</c> participe de ella (ESP-0001, VP-01, DEC-094).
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
        using var transaccion = conexion.BeginTransaction(IsolationLevel.Serializable);
        using var alcance = _contextoTransaccion.Establecer(conexion, transaccion);

        try
        {
            var resultado = operacion(new UnidadTrabajo(conexion, transaccion));
            transaccion.Commit();
            return resultado;
        }
        catch
        {
            try
            {
                transaccion.Rollback();
            }
            catch (SqlException)
            {
                // La conexión puede haber fallado antes de revertir.
            }

            throw;
        }
    }

    public IReadOnlyList<VentaGuardada> Consultar(
        DateTime? desde,
        DateTime? hasta,
        IReadOnlyCollection<int>? ids,
        IReadOnlyCollection<int>? idsExcluidos)
    {
        // Intervalo semiabierto sobre fecha_hora (DEC-037). Las líneas se leen con el mismo filtro, en una segunda
        // consulta, para no repetir la cabecera en cada línea.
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
                   d.precio_unitario
            FROM dbo.TBL_DETALLE_VENTAS AS d
            INNER JOIN dbo.TBL_REGISTRO_VENTAS AS v
                ON v.id_venta = d.id_venta
            WHERE {filtro}
            ORDER BY d.id_venta,
                     d.id_detalle_venta;
            """;

        using var conexion = new SqlConnection(_opciones.CadenaConexion);
        conexion.Open();

        return Leer(
            conexion,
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
            });
    }

    public VentaGuardada? Obtener(int idVenta)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idVenta);

        const string sqlCabeceras = """
            SELECT v.id_venta,
                   v.fecha_hora,
                   v.monto_total,
                   v.id_metodo_pago,
                   v.id_usuario
            FROM dbo.TBL_REGISTRO_VENTAS AS v
            WHERE v.id_venta = @idVenta;
            """;

        const string sqlLineas = """
            SELECT d.id_venta,
                   d.id_lote,
                   d.cantidad,
                   d.precio_unitario
            FROM dbo.TBL_DETALLE_VENTAS AS d
            WHERE d.id_venta = @idVenta
            ORDER BY d.id_detalle_venta;
            """;

        using var conexion = new SqlConnection(_opciones.CadenaConexion);
        conexion.Open();

        return Leer(
                conexion,
                sqlCabeceras,
                sqlLineas,
                comando => comando.Parameters.Add("@idVenta", SqlDbType.Int).Value = idVenta)
            .SingleOrDefault();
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
        string sqlCabeceras,
        string sqlLineas,
        Action<SqlCommand> parametros)
    {
        var lineas = new Dictionary<int, List<LineaGuardada>>();
        using (var comando = new SqlCommand(sqlLineas, conexion))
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

                deLaVenta.Add(new LineaGuardada(lector.GetInt32(1), lector.GetInt32(2), lector.GetDecimal(3)));
            }
        }

        var ventas = new List<VentaGuardada>();
        using (var comando = new SqlCommand(sqlCabeceras, conexion))
        {
            parametros(comando);
            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                var idVenta = lector.GetInt32(0);
                ventas.Add(new VentaGuardada(
                    idVenta,
                    lector.GetDateTime(1),
                    lector.GetDecimal(2),
                    lector.GetInt32(3),
                    lector.GetInt32(4),
                    lineas.TryGetValue(idVenta, out var deLaVenta) ? deLaVenta : Array.Empty<LineaGuardada>()));
            }
        }

        return ventas;
    }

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

            const string sqlDetalle = """
                INSERT INTO dbo.TBL_DETALLE_VENTAS
                (
                    id_venta,
                    id_lote,
                    cantidad,
                    precio_unitario
                )
                VALUES
                (
                    @idVenta,
                    @idLote,
                    @cantidad,
                    @precioUnitario
                );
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
                using var detalle = new SqlCommand(sqlDetalle, _conexion, _tx);
                detalle.Parameters.Add("@idVenta", SqlDbType.Int).Value = idVenta;
                detalle.Parameters.Add("@idLote", SqlDbType.Int).Value = linea.IdLote;
                detalle.Parameters.Add("@cantidad", SqlDbType.Int).Value = linea.Cantidad;
                AgregarMonto(detalle, "@precioUnitario", linea.PrecioUnitario);
                detalle.ExecuteNonQuery();
            }

            return idVenta;
        }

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
