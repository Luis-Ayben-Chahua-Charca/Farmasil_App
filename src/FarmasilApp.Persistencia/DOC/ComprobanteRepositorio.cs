using System.Data;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DOC;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Persistencia.DOC;

/// <summary>
/// Repositorio SQL de las notas de venta. Todos los valores ingresados por el usuario se envían como parámetros. El
/// número no se escribe: es una columna calculada a partir del identificador (DEC-139).
/// </summary>
public sealed class ComprobanteRepositorio : IComprobanteRepositorio
{
    private readonly OpcionesBaseDatos _opciones;

    public ComprobanteRepositorio(OpcionesBaseDatos opciones)
    {
        _opciones = opciones ?? throw new ArgumentNullException(nameof(opciones));
    }

    public IReadOnlyList<ComprobanteTributario> Consultar(FiltroConsultaComprobantes filtro)
    {
        ArgumentNullException.ThrowIfNull(filtro);

        const string sql = """
            SELECT
                c.id_comprobante,
                c.numero_comprobante,
                c.fecha_emision,
                c.id_venta,
                c.estado_documento
            FROM dbo.TBL_COMPROBANTES_TRIBUTARIOS AS c
            WHERE
                (@numeroComprobanteLike IS NULL
                    OR c.numero_comprobante LIKE N'%' + @numeroComprobanteLike + N'%' ESCAPE N'\')
                AND (@fechaEmision IS NULL OR c.fecha_emision = @fechaEmision)
            ORDER BY c.fecha_emision DESC, c.id_comprobante DESC;
            """;

        var comprobantes = new List<ComprobanteTributario>();
        using var conexion = new SqlConnection(_opciones.CadenaConexion);
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add(new SqlParameter("@numeroComprobanteLike", SqlDbType.NVarChar, 100)
        {
            Value = filtro.NumeroComprobante is null
                ? DBNull.Value
                : EscaparLike(filtro.NumeroComprobante)
        });
        comando.Parameters.Add(new SqlParameter("@fechaEmision", SqlDbType.Date)
        {
            Value = filtro.FechaEmision is null ? DBNull.Value : filtro.FechaEmision.Value.Date
        });

        conexion.Open();
        using var lector = comando.ExecuteReader();
        while (lector.Read())
        {
            comprobantes.Add(Mapear(lector));
        }

        return comprobantes;
    }

    public ComprobanteTributario? ObtenerPorId(int idComprobante)
    {
        const string sql = """
            SELECT
                id_comprobante,
                numero_comprobante,
                fecha_emision,
                id_venta,
                estado_documento
            FROM dbo.TBL_COMPROBANTES_TRIBUTARIOS
            WHERE id_comprobante = @idComprobante;
            """;

        using var conexion = new SqlConnection(_opciones.CadenaConexion);
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add(new SqlParameter("@idComprobante", SqlDbType.Int)
        {
            Value = idComprobante
        });

        conexion.Open();
        using var lector = comando.ExecuteReader(CommandBehavior.SingleRow);
        return lector.Read() ? Mapear(lector) : null;
    }

    public IReadOnlyList<int> ConsultarIdsVentasConComprobanteEmitido()
    {
        const string sql = """
            SELECT DISTINCT id_venta
            FROM dbo.TBL_COMPROBANTES_TRIBUTARIOS
            WHERE estado_documento = N'Emitido'
            ORDER BY id_venta;
            """;

        var idsVentas = new List<int>();
        using var conexion = new SqlConnection(_opciones.CadenaConexion);
        using var comando = new SqlCommand(sql, conexion);
        conexion.Open();
        using var lector = comando.ExecuteReader();

        while (lector.Read())
        {
            idsVentas.Add(lector.GetInt32(0));
        }

        return idsVentas;
    }

    public int Registrar(DateTime fechaEmision, int idVenta)
    {
        const string sql = """
            INSERT INTO dbo.TBL_COMPROBANTES_TRIBUTARIOS (fecha_emision, id_venta)
            OUTPUT INSERTED.id_comprobante
            VALUES (@fechaEmision, @idVenta);
            """;

        using var conexion = new SqlConnection(_opciones.CadenaConexion);
        conexion.Open();
        using var transaccion = conexion.BeginTransaction();

        try
        {
            using var comando = new SqlCommand(sql, conexion, transaccion);
            comando.Parameters.Add(new SqlParameter("@fechaEmision", SqlDbType.Date) { Value = fechaEmision.Date });
            comando.Parameters.Add(new SqlParameter("@idVenta", SqlDbType.Int) { Value = idVenta });
            var idComprobante = (int)comando.ExecuteScalar()!;
            transaccion.Commit();
            return idComprobante;
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            // El número sale del identificador y no se repite: solo puede ser otra nota vigente de la misma venta.
            transaccion.Rollback();
            throw new ReglaDeNegocioException(MensajesComprobantes.VentaYaEmitida);
        }
        catch
        {
            transaccion.Rollback();
            throw;
        }
    }

    public bool Anular(int idComprobante)
    {
        const string sql = """
            UPDATE dbo.TBL_COMPROBANTES_TRIBUTARIOS
            SET estado_documento = N'Anulado'
            WHERE id_comprobante = @idComprobante
              AND estado_documento = N'Emitido';
            """;

        using var conexion = new SqlConnection(_opciones.CadenaConexion);
        conexion.Open();
        using var transaccion = conexion.BeginTransaction();

        try
        {
            using var comando = new SqlCommand(sql, conexion, transaccion);
            comando.Parameters.Add(new SqlParameter("@idComprobante", SqlDbType.Int)
            {
                Value = idComprobante
            });

            var filas = comando.ExecuteNonQuery();
            transaccion.Commit();
            return filas == 1;
        }
        catch
        {
            transaccion.Rollback();
            throw;
        }
    }

    private static ComprobanteTributario Mapear(SqlDataReader lector) => new()
    {
        IdComprobante = lector.GetInt32(lector.GetOrdinal("id_comprobante")),
        NumeroComprobante = lector.GetString(lector.GetOrdinal("numero_comprobante")),
        FechaEmision = lector.GetDateTime(lector.GetOrdinal("fecha_emision")),
        IdVenta = lector.GetInt32(lector.GetOrdinal("id_venta")),
        EstadoDocumento = lector.GetString(lector.GetOrdinal("estado_documento"))
    };

    private static string EscaparLike(string valor)
    {
        return valor
            .Replace(@"\", @"\\")
            .Replace("%", @"\%")
            .Replace("_", @"\_")
            .Replace("[", @"\[");
    }
}
