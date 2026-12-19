using System.Data;
using FarmasilApp.Modelo.COT;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Persistencia.COT;

/// <summary>Cotizaciones de proveedores (ESP-0049 a ESP-0052). Cada escritura es una sola sentencia.</summary>
public sealed class CotizacionesRepositorio : ICotizacionesRepositorio
{
    private readonly OpcionesBaseDatos _opciones;

    public CotizacionesRepositorio(OpcionesBaseDatos opciones)
    {
        _opciones = opciones ?? throw new ArgumentNullException(nameof(opciones));
    }

    public IReadOnlyList<CotizacionProveedor> Consultar()
    {
        const string sql = """
            SELECT id_cotizacion, id_producto, id_proveedor, precio_cotizado, fecha_cotizacion, promocion
            FROM dbo.TBL_COTIZACIONES_PROVEEDOR
            ORDER BY id_cotizacion;
            """;

        using var conexion = Abrir();
        using var comando = new SqlCommand(sql, conexion);
        using var lector = comando.ExecuteReader();

        var cotizaciones = new List<CotizacionProveedor>();
        while (lector.Read())
        {
            cotizaciones.Add(new CotizacionProveedor(
                lector.GetInt32(0),
                lector.GetInt32(1),
                lector.GetInt32(2),
                lector.GetDecimal(3),
                DateOnly.FromDateTime(lector.GetDateTime(4)),
                lector.IsDBNull(5) ? null : lector.GetString(5)));
        }

        return cotizaciones;
    }

    public void Crear(int idProducto, int idProveedor, decimal precio, DateOnly fecha, string? promocion, int idUsuario)
    {
        const string sql = """
            INSERT INTO dbo.TBL_COTIZACIONES_PROVEEDOR
                (id_producto, id_proveedor, precio_cotizado, fecha_cotizacion, promocion, id_usuario)
            VALUES (@idProducto, @idProveedor, @precio, @fecha, @promocion, @idUsuario);
            """;

        Ejecutar(sql, comando =>
        {
            comando.Parameters.Add("@idProducto", SqlDbType.Int).Value = idProducto;
            comando.Parameters.Add("@idProveedor", SqlDbType.Int).Value = idProveedor;
            comando.Parameters.Add("@idUsuario", SqlDbType.Int).Value = idUsuario;
            AgregarDatos(comando, precio, fecha, promocion);
        });
    }

    public bool Actualizar(int idCotizacion, decimal precio, DateOnly fecha, string? promocion)
    {
        const string sql = """
            UPDATE dbo.TBL_COTIZACIONES_PROVEEDOR
            SET precio_cotizado = @precio, fecha_cotizacion = @fecha, promocion = @promocion
            WHERE id_cotizacion = @idCotizacion;
            """;

        return Ejecutar(sql, comando =>
        {
            comando.Parameters.Add("@idCotizacion", SqlDbType.Int).Value = idCotizacion;
            AgregarDatos(comando, precio, fecha, promocion);
        });
    }

    public bool Eliminar(int idCotizacion)
    {
        const string sql = "DELETE FROM dbo.TBL_COTIZACIONES_PROVEEDOR WHERE id_cotizacion = @idCotizacion;";

        return Ejecutar(sql, comando => comando.Parameters.Add("@idCotizacion", SqlDbType.Int).Value = idCotizacion);
    }

    private static void AgregarDatos(SqlCommand comando, decimal precio, DateOnly fecha, string? promocion)
    {
        var parametroPrecio = comando.Parameters.Add("@precio", SqlDbType.Decimal);
        parametroPrecio.Precision = 10;
        parametroPrecio.Scale = 2;
        parametroPrecio.Value = precio;

        comando.Parameters.Add("@fecha", SqlDbType.Date).Value = fecha.ToDateTime(TimeOnly.MinValue);
        comando.Parameters.Add("@promocion", SqlDbType.NVarChar, -1).Value = (object?)promocion ?? DBNull.Value;
    }

    private bool Ejecutar(string sql, Action<SqlCommand> parametros)
    {
        using var conexion = Abrir();
        using var comando = new SqlCommand(sql, conexion);
        parametros(comando);
        return comando.ExecuteNonQuery() == 1;
    }

    private SqlConnection Abrir()
    {
        var conexion = new SqlConnection(_opciones.CadenaConexion);
        conexion.Open();
        return conexion;
    }
}
