using Microsoft.Data.SqlClient;

namespace FarmasilApp.Pruebas.BaseDatos;

/// <summary>
/// DEC-113: acceso de las pruebas contra SQL Server. La cadena solo vive en la variable de entorno
/// <see cref="Variable"/>; no se versiona en ningún archivo. Sin la variable, las pruebas se omiten
/// (<see cref="FactBaseDatosAttribute"/>). Solo se admite una base cuyo nombre termine en
/// <see cref="SufijoBase"/>: DB_FARMASIL_INTEGRACION, desechable y recreada con <c>database/recrear.ps1</c>.
/// Nunca DB_FARMASIL ni DB_FARMASIL_PRUEBAS, que es la de las pruebas a mano.
/// </summary>
internal static class BaseDatosIntegracion
{
    public const string Variable = "FARMASIL_BD_PRUEBAS";

    public const string SufijoBase = "_INTEGRACION";

    public const string Categoria = "BaseDatos";

    /// <summary>Filas semilla de <c>002_datos_prueba.sql</c> en las que se apoyan las pruebas; ninguna las modifica.</summary>
    public const int IdProductoSemilla = 1;

    public const int IdProveedorSemilla = 1;

    public const int IdUsuarioSemilla = 1;

    public static string? CadenaDefinida =>
        Environment.GetEnvironmentVariable(Variable) is { Length: > 0 } cadena ? cadena : null;

    public static string MotivoOmision =>
        $"Prueba contra SQL Server: define {Variable} con la cadena de DB_FARMASIL_INTEGRACION (README, «Levantar la base de datos»).";

    /// <summary>
    /// La cadena validada. Falla, sin escribir nada, si la base no termina en <see cref="SufijoBase"/>.
    /// </summary>
    public static string Cadena
    {
        get
        {
            var cadena = CadenaDefinida
                ?? throw new InvalidOperationException(MotivoOmision);

            var baseDatos = new SqlConnectionStringBuilder(cadena).InitialCatalog;

            if (!baseDatos.EndsWith(SufijoBase, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    $"{Variable} apunta a la base '{baseDatos}'. Las pruebas automáticas solo escriben en una base " +
                    $"que termine en {SufijoBase} (DEC-113); nunca en DB_FARMASIL ni en DB_FARMASIL_PRUEBAS.");
            }

            return cadena;
        }
    }

    public static SqlConnection Abrir()
    {
        var conexion = new SqlConnection(Cadena);
        conexion.Open();
        return conexion;
    }

    /// <summary>Ejecuta una sentencia con sus parámetros, en una conexión propia o en la transacción indicada.</summary>
    public static object? Escalar(string sql, params (string Nombre, object Valor)[] parametros)
    {
        using var conexion = Abrir();
        return Escalar(conexion, null, sql, parametros);
    }

    public static object? Escalar(
        SqlConnection conexion,
        SqlTransaction? transaccion,
        string sql,
        params (string Nombre, object Valor)[] parametros)
    {
        using var comando = new SqlCommand(sql, conexion, transaccion);

        foreach (var (nombre, valor) in parametros)
        {
            comando.Parameters.AddWithValue(nombre, valor);
        }

        var resultado = comando.ExecuteScalar();
        return resultado is DBNull ? null : resultado;
    }

    /// <summary>Un texto único para columnas con restricción UNIQUE (número de lote, razón social).</summary>
    public static string Unico(string prefijo) =>
        $"{prefijo}-{Guid.NewGuid():N}"[..Math.Min(prefijo.Length + 21, 30)];

    /// <summary>Un RUC de 11 dígitos que no existe en la base.</summary>
    public static string RucUnico()
    {
        while (true)
        {
            var ruc = "9" + Random.Shared.NextInt64(0, 10_000_000_000).ToString("D10");

            if (Escalar("SELECT COUNT(*) FROM dbo.TBL_PROVEEDORES WHERE ruc = @ruc;", ("@ruc", ruc)) is 0)
            {
                return ruc;
            }
        }
    }
}

/// <summary>DEC-113: prueba contra SQL Server; se omite si no está definida <see cref="BaseDatosIntegracion.Variable"/>.</summary>
public sealed class FactBaseDatosAttribute : FactAttribute
{
    public FactBaseDatosAttribute()
    {
        if (BaseDatosIntegracion.CadenaDefinida is null)
        {
            Skip = BaseDatosIntegracion.MotivoOmision;
        }
    }
}

/// <summary>DEC-113: teoría contra SQL Server; se omite si no está definida <see cref="BaseDatosIntegracion.Variable"/>.</summary>
public sealed class TheoryBaseDatosAttribute : TheoryAttribute
{
    public TheoryBaseDatosAttribute()
    {
        if (BaseDatosIntegracion.CadenaDefinida is null)
        {
            Skip = BaseDatosIntegracion.MotivoOmision;
        }
    }
}
