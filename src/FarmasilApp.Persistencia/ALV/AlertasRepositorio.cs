using System.Data;
using FarmasilApp.Modelo.ALV;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Persistencia.ALV;

/// <summary>Solo escribe dbo.TBL_PRODUCTOS_RETIRADOS. El estado de LOT es responsabilidad de ILotes.</summary>
public sealed class AlertasRepositorio : IAlertasRepositorio
{
    private readonly OpcionesBaseDatos _opciones;
    private readonly ContextoTransaccionSql _contextoTransaccion;

    /// <summary>
    /// El contexto llega solo por inyección (DEC-094): es el singleton que comparte la transacción con
    /// <c>ILotes.Reservar</c>, <c>ILotes.Bloquear</c> y <c>ILotes.Liberar</c>. Un contexto propio dejaría esas operaciones
    /// fuera de ella.
    /// </summary>
    public AlertasRepositorio(
        OpcionesBaseDatos opciones,
        ContextoTransaccionSql contextoTransaccion)
    {
        _opciones = opciones
            ?? throw new ArgumentNullException(nameof(opciones));

        _contextoTransaccion = contextoTransaccion
            ?? throw new ArgumentNullException(nameof(contextoTransaccion));
    }

    public int ObtenerUmbralMesesActivo()
    {
        const string sql = """
            SELECT TOP (2) umbral_meses FROM dbo.TBL_ALERTAS_VENCIMIENTO
            WHERE estado = @estado ORDER BY id_alerta;
            """;
        using var conexion = new SqlConnection(_opciones.CadenaConexion);
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@estado", SqlDbType.NVarChar, 10).Value = "Activo";
        conexion.Open();
        using var lector = comando.ExecuteReader();
        if (!lector.Read()) throw new InvalidOperationException("No hay regla activa de vencimiento.");
        var umbral = lector.GetInt32(0);
        if (lector.Read()) throw new InvalidOperationException("Hay más de una regla activa.");
        return umbral;
    }

    public void ActualizarFechaUltimaVerificacion(DateTime fechaHoraLocal)
    {
        const string sql = """
            UPDATE dbo.TBL_ALERTAS_VENCIMIENTO
            SET fecha_ultima_verif = @fecha
            WHERE estado = @estado;
            """;
        using var conexion = new SqlConnection(_opciones.CadenaConexion);
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@fecha", SqlDbType.DateTime2).Value = fechaHoraLocal;
        comando.Parameters.Add("@estado", SqlDbType.NVarChar, 10).Value = "Activo";
        conexion.Open();
        if (comando.ExecuteNonQuery() != 1)
            throw new InvalidOperationException("Debe existir una sola regla activa para registrar la evaluación.");
    }

    public IReadOnlyList<AlertaConsulta> ConsultarRetiros()
    {
        const string sql = """
            SELECT id_retiro, id_lote, nombre_producto, numero_lote,
                   fecha_vencimiento, es_lote_defectuoso, alerta_digemid,
                   marca, fecha_cierre, id_usuario_cierre
            FROM dbo.TBL_PRODUCTOS_RETIRADOS
            ORDER BY fecha_vencimiento, nombre_producto, numero_lote, id_retiro;
            """;
        using var conexion = new SqlConnection(_opciones.CadenaConexion);
        using var comando = new SqlCommand(sql, conexion);
        conexion.Open();
        using var lector = comando.ExecuteReader();
        var resultado = new List<AlertaConsulta>();
        while (lector.Read())
        {
            var cierre = LeerCierre(lector, 8);
            resultado.Add(new AlertaConsulta
            {
                IdRetiro = lector.GetInt32(0),
                IdLote = lector.GetInt32(1),
                Medicamento = lector.GetString(2),
                NumeroLote = lector.GetString(3),
                FechaVencimiento = DateOnly.FromDateTime(lector.GetDateTime(4)),
                EsLoteDefectuoso = lector.GetBoolean(5),
                AlertaDigemid = lector.IsDBNull(6) ? null : lector.GetString(6),
                Marca = TipoYMarcaSql.LeerMarca(lector, 7),
                Origen = cierre is null ? "Retirado" : "Cerrado",
                FechaCierre = cierre,
                IdUsuarioCierre = lector.IsDBNull(9) ? null : lector.GetInt32(9)
            });
        }
        return resultado;
    }

    public AlertaRetiro? ObtenerRetiro(int idRetiro)
    {
        const string sql = """
            SELECT id_retiro, id_lote, nombre_producto, numero_lote,
                   fecha_vencimiento, es_lote_defectuoso, alerta_digemid, fecha_cierre
            FROM dbo.TBL_PRODUCTOS_RETIRADOS
            WHERE id_retiro = @id;
            """;
        using var conexion = new SqlConnection(_opciones.CadenaConexion);
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@id", SqlDbType.Int).Value = idRetiro;
        conexion.Open();
        return LeerRetiro(comando);
    }

    public T EjecutarTransaccion<T>(Func<IAlertasUnidadTrabajo, T> operacion)
    {
        ArgumentNullException.ThrowIfNull(operacion);
        using var conexion = new SqlConnection(_opciones.CadenaConexion);
        conexion.Open();

        // Alcanza con READ COMMITTED: quien agrega o cierra un retiro reservó antes su remesa, así que nadie cambia los que se
        // cuentan (DEC-125). Con SERIALIZABLE, el conteo se interbloqueaba con la baja de otra remesa.
        return TransaccionSql.Confirmada(conexion, transaccion =>
        {
            using var alcance = _contextoTransaccion.Establecer(conexion, transaccion);
            return operacion(new UnidadTrabajo(conexion, transaccion));
        });
    }

    private static AlertaRetiro? LeerRetiro(SqlCommand comando)
    {
        using var lector = comando.ExecuteReader();
        if (!lector.Read()) return null;
        return new AlertaRetiro
        {
            IdRetiro = lector.GetInt32(0),
            IdLote = lector.GetInt32(1),
            NombreProducto = lector.GetString(2),
            NumeroLote = lector.GetString(3),
            FechaVencimiento = DateOnly.FromDateTime(lector.GetDateTime(4)),
            EsLoteDefectuoso = lector.GetBoolean(5),
            AlertaDigemid = lector.IsDBNull(6) ? null : lector.GetString(6),
            FechaCierre = LeerCierre(lector, 7)
        };
    }

    private static DateOnly? LeerCierre(SqlDataReader lector, int columna) =>
        lector.IsDBNull(columna) ? null : DateOnly.FromDateTime(lector.GetDateTime(columna));

    private sealed class UnidadTrabajo : IAlertasUnidadTrabajo
    {
        private readonly SqlConnection _conexion;
        private readonly SqlTransaction _tx;
        internal UnidadTrabajo(SqlConnection conexion, SqlTransaction tx) { _conexion = conexion; _tx = tx; }
        private SqlCommand Comando(string sql) => new(sql, _conexion, _tx);

        public AlertaRetiro? ObtenerRetiro(int idRetiro)
        {
            const string sql = """
                SELECT id_retiro, id_lote, nombre_producto, numero_lote,
                       fecha_vencimiento, es_lote_defectuoso, alerta_digemid, fecha_cierre
                FROM dbo.TBL_PRODUCTOS_RETIRADOS WITH (UPDLOCK, HOLDLOCK)
                WHERE id_retiro = @id;
                """;
            using var cmd = Comando(sql);
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = idRetiro;
            return LeerRetiro(cmd);
        }

        public int Insertar(NuevaAlertaRetiro retiro)
        {
            const string sql = """
                INSERT INTO dbo.TBL_PRODUCTOS_RETIRADOS
                (id_lote, nombre_producto, numero_lote, fecha_vencimiento,
                 es_lote_defectuoso, alerta_digemid, marca, fecha_registro)
                OUTPUT INSERTED.id_retiro
                VALUES (@lote, @producto, @numero, @vence, @defecto, @digemid, @marca, @registrado);
                """;
            using var cmd = Comando(sql);
            cmd.Parameters.Add("@lote", SqlDbType.Int).Value = retiro.IdLote;
            cmd.Parameters.Add("@producto", SqlDbType.NVarChar, 100).Value = retiro.NombreProducto;
            cmd.Parameters.Add("@numero", SqlDbType.NVarChar, 30).Value = retiro.NumeroLote;
            cmd.Parameters.Add("@vence", SqlDbType.Date).Value = retiro.FechaVencimiento.ToDateTime(TimeOnly.MinValue);
            cmd.Parameters.Add("@defecto", SqlDbType.Bit).Value = retiro.EsLoteDefectuoso;
            cmd.Parameters.Add("@digemid", SqlDbType.NVarChar, 100).Value = (object?)retiro.AlertaDigemid ?? DBNull.Value;
            TipoYMarcaSql.AgregarMarca(cmd, retiro.Marca);
            cmd.Parameters.Add("@registrado", SqlDbType.Date).Value = retiro.FechaRegistro.ToDateTime(TimeOnly.MinValue);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool Actualizar(int idRetiro, bool esDefectuoso, string? codigoDigemid)
        {
            const string sql = """
                UPDATE dbo.TBL_PRODUCTOS_RETIRADOS
                SET es_lote_defectuoso = @defecto, alerta_digemid = @digemid
                WHERE id_retiro = @id AND fecha_cierre IS NULL;
                """;
            using var cmd = Comando(sql);
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = idRetiro;
            cmd.Parameters.Add("@defecto", SqlDbType.Bit).Value = esDefectuoso;
            cmd.Parameters.Add("@digemid", SqlDbType.NVarChar, 100).Value = (object?)codigoDigemid ?? DBNull.Value;
            return cmd.ExecuteNonQuery() == 1;
        }

        public bool Cerrar(int idRetiro, DateOnly fecha, int idUsuario)
        {
            const string sql = """
                UPDATE dbo.TBL_PRODUCTOS_RETIRADOS
                SET fecha_cierre = @fecha, id_usuario_cierre = @usuario
                WHERE id_retiro = @id AND fecha_cierre IS NULL;
                """;
            using var cmd = Comando(sql);
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = idRetiro;
            cmd.Parameters.Add("@fecha", SqlDbType.Date).Value = fecha.ToDateTime(TimeOnly.MinValue);
            cmd.Parameters.Add("@usuario", SqlDbType.Int).Value = idUsuario;
            return cmd.ExecuteNonQuery() == 1;
        }

        public int ContarRetirosAbiertos(int idLote)
        {
            // Sin pistas de bloqueo: la remesa ya está reservada por quien llama (DEC-125). FORCESEEK obliga a buscar por
            // IX_TBL_PRODUCTOS_RETIRADOS_Lote: con pocas filas, SQL Server recorría la tabla entera y dos cierres
            // simultáneos de remesas distintas se interbloqueaban (OBS-068).
            const string sql = """
                SELECT COUNT(*) FROM dbo.TBL_PRODUCTOS_RETIRADOS WITH (FORCESEEK)
                WHERE id_lote = @lote AND fecha_cierre IS NULL;
                """;
            using var cmd = Comando(sql);
            cmd.Parameters.Add("@lote", SqlDbType.Int).Value = idLote;
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}
