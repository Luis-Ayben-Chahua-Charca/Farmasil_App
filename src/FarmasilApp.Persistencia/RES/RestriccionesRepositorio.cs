using System.Data;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.RES;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Persistencia.RES;

public sealed class RestriccionesRepositorio : IRestriccionesRepositorio
{
    private readonly OpcionesBaseDatos _opciones;

    public RestriccionesRepositorio(OpcionesBaseDatos opciones)
    {
        _opciones = opciones
            ?? throw new ArgumentNullException(nameof(opciones));
    }

    public IReadOnlyList<RestriccionConsulta> Consultar(
        string? busqueda,
        string? tipo,
        string? estado)
    {
        const string sql = """
            SELECT
                r.id_restriccion,
                r.id_producto,
                p.nombre AS nombre_medicamento,
                r.condicion_cliente,
                r.tipo_restriccion,
                r.motivo_advertencia,
                r.estado_alerta
            FROM dbo.TBL_RESTRICCIONES_VENTA AS r
            INNER JOIN dbo.TBL_PRODUCTOS AS p
                ON p.id_producto = r.id_producto
            WHERE
                (
                    @busqueda IS NULL
                    OR p.nombre LIKE N'%' + @busqueda + N'%' ESCAPE '\'
                )
                AND (@tipo IS NULL OR r.tipo_restriccion = @tipo)
                AND (@estado IS NULL OR r.estado_alerta = @estado)
            ORDER BY p.nombre, r.id_restriccion;
            """;

        var restricciones = new List<RestriccionConsulta>();
        using var conexion = Abrir();
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add(new SqlParameter("@busqueda", SqlDbType.NVarChar, -1)
        {
            Value = busqueda is null ? DBNull.Value : EscaparLike(busqueda),
        });
        comando.Parameters.Add(new SqlParameter("@tipo", SqlDbType.NVarChar, 25)
        {
            Value = (object?)tipo ?? DBNull.Value,
        });
        comando.Parameters.Add(new SqlParameter("@estado", SqlDbType.NVarChar, 10)
        {
            Value = (object?)estado ?? DBNull.Value,
        });

        using var lector = comando.ExecuteReader();
        while (lector.Read())
        {
            restricciones.Add(new RestriccionConsulta
            {
                IdRestriccion = lector.GetInt32(lector.GetOrdinal("id_restriccion")),
                IdProducto = lector.GetInt32(lector.GetOrdinal("id_producto")),
                NombreMedicamento = lector.GetString(lector.GetOrdinal("nombre_medicamento")),
                CondicionCliente = lector.GetString(lector.GetOrdinal("condicion_cliente")),
                Tipo = LeerTipo(lector.GetString(lector.GetOrdinal("tipo_restriccion"))),
                MotivoAdvertencia = lector.GetString(lector.GetOrdinal("motivo_advertencia")),
                Estado = lector.GetString(lector.GetOrdinal("estado_alerta")),
            });
        }

        return restricciones;
    }

    public IReadOnlyList<RestriccionDto> RestriccionesActivas(int idProducto)
    {
        const string sql = """
            SELECT
                id_restriccion,
                id_producto,
                condicion_cliente,
                tipo_restriccion,
                motivo_advertencia
            FROM dbo.TBL_RESTRICCIONES_VENTA
            WHERE id_producto = @idProducto
              AND estado_alerta = N'Activo'
            ORDER BY id_restriccion;
            """;

        var restricciones = new List<RestriccionDto>();
        using var conexion = Abrir();
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add(ParametroId("@idProducto", idProducto));

        using var lector = comando.ExecuteReader();
        while (lector.Read())
        {
            restricciones.Add(new RestriccionDto
            {
                IdRestriccion = lector.GetInt32(lector.GetOrdinal("id_restriccion")),
                IdProducto = lector.GetInt32(lector.GetOrdinal("id_producto")),
                CondicionCliente = lector.GetString(lector.GetOrdinal("condicion_cliente")),
                Tipo = LeerTipo(lector.GetString(lector.GetOrdinal("tipo_restriccion"))),
                MotivoAdvertencia = lector.GetString(lector.GetOrdinal("motivo_advertencia")),
            });
        }

        return restricciones;
    }

    public int Crear(RestriccionEscritura restriccion)
    {
        const string sql = """
            INSERT INTO dbo.TBL_RESTRICCIONES_VENTA
                (id_producto, condicion_cliente, tipo_restriccion, motivo_advertencia, estado_alerta)
            OUTPUT INSERTED.id_restriccion
            VALUES
                (@idProducto, @condicionCliente, @tipo, @motivo, @estado);
            """;

        using var conexion = Abrir();
        using var transaccion = conexion.BeginTransaction();
        using var comando = new SqlCommand(sql, conexion, transaccion);
        AgregarParametrosDeEscritura(comando, restriccion);

        var idRestriccion = (int)comando.ExecuteScalar()!;
        transaccion.Commit();
        return idRestriccion;
    }

    public void Actualizar(int idRestriccion, RestriccionEscritura restriccion)
    {
        const string sql = """
            UPDATE dbo.TBL_RESTRICCIONES_VENTA
            SET id_producto = @idProducto,
                condicion_cliente = @condicionCliente,
                tipo_restriccion = @tipo,
                motivo_advertencia = @motivo,
                estado_alerta = @estado
            WHERE id_restriccion = @idRestriccion;
            """;

        using var conexion = Abrir();
        using var transaccion = conexion.BeginTransaction();
        using var comando = new SqlCommand(sql, conexion, transaccion);
        comando.Parameters.Add(ParametroId("@idRestriccion", idRestriccion));
        AgregarParametrosDeEscritura(comando, restriccion);

        if (comando.ExecuteNonQuery() != 1)
        {
            throw new InvalidOperationException($"La restricción {idRestriccion} no existe.");
        }

        transaccion.Commit();
    }

    public void Desactivar(int idRestriccion)
    {
        const string sql = """
            UPDATE dbo.TBL_RESTRICCIONES_VENTA
            SET estado_alerta = N'Inactivo'
            WHERE id_restriccion = @idRestriccion;
            """;

        using var conexion = Abrir();
        using var transaccion = conexion.BeginTransaction();
        using var comando = new SqlCommand(sql, conexion, transaccion);
        comando.Parameters.Add(ParametroId("@idRestriccion", idRestriccion));

        if (comando.ExecuteNonQuery() != 1)
        {
            throw new InvalidOperationException($"La restricción {idRestriccion} no existe.");
        }

        transaccion.Commit();
    }

    private SqlConnection Abrir()
    {
        var conexion = new SqlConnection(_opciones.CadenaConexion);
        conexion.Open();
        return conexion;
    }

    private static void AgregarParametrosDeEscritura(
        SqlCommand comando,
        RestriccionEscritura restriccion)
    {
        comando.Parameters.Add(ParametroId("@idProducto", restriccion.IdProducto));
        comando.Parameters.Add(new SqlParameter("@condicionCliente", SqlDbType.NVarChar, -1)
        {
            Value = restriccion.CondicionCliente,
        });
        comando.Parameters.Add(new SqlParameter("@tipo", SqlDbType.NVarChar, 25)
        {
            Value = restriccion.Tipo.ToString(),
        });
        comando.Parameters.Add(new SqlParameter("@motivo", SqlDbType.NVarChar, -1)
        {
            Value = restriccion.MotivoAdvertencia,
        });
        comando.Parameters.Add(new SqlParameter("@estado", SqlDbType.NVarChar, 10)
        {
            Value = restriccion.Estado,
        });
    }

    private static string EscaparLike(string valor) =>
        valor
            .Replace(@"\", @"\\")
            .Replace("%", @"\%")
            .Replace("_", @"\_")
            .Replace("[", @"\[");

    private static TipoRestriccion LeerTipo(string valor) =>
        Enum.TryParse<TipoRestriccion>(valor, ignoreCase: false, out var tipo)
        && Enum.IsDefined(tipo)
            ? tipo
            : throw new InvalidOperationException($"Tipo de restricción desconocido: '{valor}'.");

    private static SqlParameter ParametroId(string nombre, int id) =>
        new(nombre, SqlDbType.Int) { Value = id };
}
