using System.Data;
using FarmasilApp.Modelo.REP;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Persistencia.REP;

/// <summary>Registro de los reportes exportados (ESP-0021 a ESP-0024). Escribe solo <c>TBL_REPORTES_VENTAS</c>.</summary>
public sealed class ReportesRepositorio : IReportesRepositorio
{
    private const string Columnas =
        "id_reporte, tipo_reporte, formato, fecha_inicio, fecha_fin, total_recaudado, fecha_generacion, ruta_archivo, id_producto";

    private readonly OpcionesBaseDatos _opciones;

    public ReportesRepositorio(OpcionesBaseDatos opciones)
    {
        _opciones = opciones ?? throw new ArgumentNullException(nameof(opciones));
    }

    public IReadOnlyList<ReporteVentas> Consultar()
    {
        const string sql = $"SELECT {Columnas} FROM dbo.TBL_REPORTES_VENTAS ORDER BY fecha_generacion DESC, id_reporte DESC;";

        using var conexion = Abrir();
        using var comando = new SqlCommand(sql, conexion);
        using var lector = comando.ExecuteReader();

        var reportes = new List<ReporteVentas>();
        while (lector.Read())
        {
            reportes.Add(Leer(lector));
        }

        return reportes;
    }

    public ReporteVentas? Obtener(int idReporte)
    {
        const string sql = $"SELECT {Columnas} FROM dbo.TBL_REPORTES_VENTAS WHERE id_reporte = @id;";

        using var conexion = Abrir();
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@id", SqlDbType.Int).Value = idReporte;

        using var lector = comando.ExecuteReader();
        return lector.Read() ? Leer(lector) : null;
    }

    public int Crear(string tipo, string formato, int? idProducto, DatosReporte datos)
    {
        ArgumentNullException.ThrowIfNull(datos);

        const string sql = """
            INSERT INTO dbo.TBL_REPORTES_VENTAS
                (tipo_reporte, formato, id_producto, fecha_inicio, fecha_fin, total_recaudado, fecha_generacion, ruta_archivo)
            OUTPUT INSERTED.id_reporte
            VALUES (@tipo, @formato, @idProducto, @inicio, @fin, @total, @generacion, @ruta);
            """;

        using var conexion = Abrir();
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@tipo", SqlDbType.NVarChar, 50).Value = tipo;
        comando.Parameters.Add("@formato", SqlDbType.NVarChar, 10).Value = formato;
        comando.Parameters.Add("@idProducto", SqlDbType.Int).Value = (object?)idProducto ?? DBNull.Value;
        AgregarDatos(comando, datos);
        return (int)comando.ExecuteScalar()!;
    }

    public string? Actualizar(int idReporte, DatosReporte datos)
    {
        ArgumentNullException.ThrowIfNull(datos);

        const string sql = """
            UPDATE dbo.TBL_REPORTES_VENTAS
            SET fecha_inicio = @inicio, fecha_fin = @fin, total_recaudado = @total,
                fecha_generacion = @generacion, ruta_archivo = @ruta
            OUTPUT DELETED.ruta_archivo
            WHERE id_reporte = @id;
            """;

        using var conexion = Abrir();
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@id", SqlDbType.Int).Value = idReporte;
        AgregarDatos(comando, datos);
        return comando.ExecuteScalar() as string;
    }

    public bool Eliminar(int idReporte, Action<string> antesDeConfirmar)
    {
        ArgumentNullException.ThrowIfNull(antesDeConfirmar);

        const string sql = "DELETE FROM dbo.TBL_REPORTES_VENTAS OUTPUT DELETED.ruta_archivo WHERE id_reporte = @id;";

        using var conexion = Abrir();
        using var transaccion = conexion.BeginTransaction();
        using var comando = new SqlCommand(sql, conexion, transaccion);
        comando.Parameters.Add("@id", SqlDbType.Int).Value = idReporte;
        if (comando.ExecuteScalar() is not string ruta)
        {
            return false;
        }

        // Si falla, la transacción se descarta sin confirmar y la fila se conserva.
        antesDeConfirmar(ruta);
        transaccion.Commit();
        return true;
    }

    private static void AgregarDatos(SqlCommand comando, DatosReporte datos)
    {
        comando.Parameters.Add("@inicio", SqlDbType.Date).Value = datos.FechaInicio.ToDateTime(TimeOnly.MinValue);
        comando.Parameters.Add("@fin", SqlDbType.Date).Value = datos.FechaFin.ToDateTime(TimeOnly.MinValue);

        var total = comando.Parameters.Add("@total", SqlDbType.Decimal);
        total.Precision = 10;
        total.Scale = 2;
        total.Value = datos.TotalRecaudado;

        comando.Parameters.Add("@generacion", SqlDbType.DateTime2).Value = datos.FechaGeneracion;
        comando.Parameters.Add("@ruta", SqlDbType.NVarChar, ReportesServicio.LongitudMaximaRuta).Value = datos.RutaArchivo;
    }

    private static ReporteVentas Leer(SqlDataReader lector) => new(
        lector.GetInt32(0),
        lector.GetString(1),
        lector.GetString(2),
        DateOnly.FromDateTime(lector.GetDateTime(3)),
        DateOnly.FromDateTime(lector.GetDateTime(4)),
        lector.GetDecimal(5),
        lector.GetDateTime(6),
        lector.GetString(7),
        lector.IsDBNull(8) ? null : lector.GetInt32(8));

    private SqlConnection Abrir()
    {
        var conexion = new SqlConnection(_opciones.CadenaConexion);
        conexion.Open();
        return conexion;
    }
}
