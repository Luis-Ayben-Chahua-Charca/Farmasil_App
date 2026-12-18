using System.Data;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.REA;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Persistencia.REA;

/// <summary>Lista de reabastecimiento (ESP-0045 a ESP-0048 y RNF-0010, proceso 2).</summary>
public sealed class ReabastecimientoRepositorio : IReabastecimientoRepositorio
{
    private const int ErrorIndiceUnicoDuplicado = 2601;
    private const int ErrorRestriccionUnicaDuplicada = 2627;

    private readonly OpcionesBaseDatos _opciones;

    public ReabastecimientoRepositorio(OpcionesBaseDatos opciones)
    {
        _opciones = opciones ?? throw new ArgumentNullException(nameof(opciones));
    }

    public IReadOnlyList<ItemReabastecimientoRegistro> Consultar()
    {
        const string sql = """
            SELECT id_reabastecimiento, id_producto, origen, prioridad, fecha_inclusion
            FROM dbo.TBL_LISTA_REABASTECIMIENTO
            ORDER BY id_producto;
            """;

        using var conexion = Abrir();
        using var comando = new SqlCommand(sql, conexion);
        using var lector = comando.ExecuteReader();

        var items = new List<ItemReabastecimientoRegistro>();
        while (lector.Read())
        {
            items.Add(new ItemReabastecimientoRegistro
            {
                IdReabastecimiento = lector.GetInt32(0),
                IdProducto = lector.GetInt32(1),
                Origen = LeerDominio<OrigenReabastecimiento>(lector.GetString(2)),
                Prioridad = LeerDominio<Prioridad>(lector.GetString(3)),
                FechaInclusion = DateOnly.FromDateTime(lector.GetDateTime(4)),
            });
        }

        return items;
    }

    public IReadOnlyDictionary<int, int> StockVendible()
    {
        const string sql = "SELECT id_producto, stock_vendible FROM dbo.VW_STOCK_VENDIBLE;";

        using var conexion = Abrir();
        using var comando = new SqlCommand(sql, conexion);
        using var lector = comando.ExecuteReader();

        var stock = new Dictionary<int, int>();
        while (lector.Read())
        {
            stock.Add(lector.GetInt32(0), lector.GetInt32(1));
        }

        return stock;
    }

    public bool Agregar(
        int idProducto,
        OrigenReabastecimiento origen,
        Prioridad prioridad,
        DateOnly fechaInclusion)
    {
        const string sql = """
            INSERT INTO dbo.TBL_LISTA_REABASTECIMIENTO (id_producto, origen, prioridad, fecha_inclusion)
            VALUES (@idProducto, @origen, @prioridad, @fecha);
            """;

        try
        {
            return Ejecutar(sql, comando =>
            {
                comando.Parameters.Add("@idProducto", SqlDbType.Int).Value = idProducto;
                comando.Parameters.Add("@origen", SqlDbType.NVarChar, 20).Value = origen.ToString();
                comando.Parameters.Add("@prioridad", SqlDbType.NVarChar, 10).Value = prioridad.ToString();
                comando.Parameters.Add("@fecha", SqlDbType.Date).Value = fechaInclusion.ToDateTime(TimeOnly.MinValue);
            });
        }
        catch (SqlException error) when (error.Number is ErrorIndiceUnicoDuplicado or ErrorRestriccionUnicaDuplicada)
        {
            return false;
        }
    }

    public bool ActualizarPrioridad(int idReabastecimiento, Prioridad prioridad)
    {
        const string sql = """
            UPDATE dbo.TBL_LISTA_REABASTECIMIENTO
            SET prioridad = @prioridad
            WHERE id_reabastecimiento = @id;
            """;

        return Ejecutar(sql, comando =>
        {
            comando.Parameters.Add("@prioridad", SqlDbType.NVarChar, 10).Value = prioridad.ToString();
            comando.Parameters.Add("@id", SqlDbType.Int).Value = idReabastecimiento;
        });
    }

    public bool Eliminar(int idReabastecimiento)
    {
        const string sql = "DELETE FROM dbo.TBL_LISTA_REABASTECIMIENTO WHERE id_reabastecimiento = @id;";

        return Ejecutar(sql, comando => comando.Parameters.Add("@id", SqlDbType.Int).Value = idReabastecimiento);
    }

    // Cada escritura toca una sola fila. Devuelve si la cambió.
    private bool Ejecutar(string sql, Action<SqlCommand> parametros)
    {
        using var conexion = Abrir();
        return TransaccionSql.Confirmada(conexion, transaccion =>
        {
            using var comando = new SqlCommand(sql, conexion, transaccion);
            parametros(comando);
            return comando.ExecuteNonQuery() == 1;
        });
    }

    private SqlConnection Abrir()
    {
        var conexion = new SqlConnection(_opciones.CadenaConexion);
        conexion.Open();
        return conexion;
    }

    // Los literales guardados coinciden con los nombres del enum (DEC-031).
    private static TEnum LeerDominio<TEnum>(string valor)
        where TEnum : struct, Enum =>
        Enum.TryParse<TEnum>(valor, ignoreCase: false, out var leido) && Enum.IsDefined(leido)
            ? leido
            : throw new InvalidOperationException($"Valor desconocido en la lista de reabastecimiento: '{valor}'.");
}
