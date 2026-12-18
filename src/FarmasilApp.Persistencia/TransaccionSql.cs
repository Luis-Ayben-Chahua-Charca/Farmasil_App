using System.Data;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Persistencia;

/// <summary>
/// Único lugar que abre transacciones con un nivel de aislamiento distinto de READ COMMITTED (DEC-119). SQL Server
/// conserva el nivel en la conexión aunque la transacción termine, y el pool la entrega así a la siguiente lectura. Por
/// eso el nivel se repone antes de devolverla.
/// </summary>
internal static class TransaccionSql
{
    /// <summary>Escritura protegida por sus propios bloqueos (UPDLOCK, HOLDLOCK).</summary>
    public static T Confirmada<T>(SqlConnection conexion, Func<SqlTransaction, T> operacion) =>
        Ejecutar(conexion, IsolationLevel.ReadCommitted, operacion);

    /// <summary>Escritura que depende de que nadie agregue ni quite filas de lo que leyó.</summary>
    public static T Serializable<T>(SqlConnection conexion, Func<SqlTransaction, T> operacion) =>
        Ejecutar(conexion, IsolationLevel.Serializable, operacion);

    /// <summary>
    /// Lectura en varias consultas que ven la base en el mismo instante, sin esperar a las escrituras ni detenerlas.
    /// No sirve para decidir una escritura: no ve la que está a punto de confirmarse. Exige
    /// <c>ALLOW_SNAPSHOT_ISOLATION</c>, que activa <c>database/001_esquema.sql</c>.
    /// </summary>
    public static T Instantanea<T>(SqlConnection conexion, Func<SqlTransaction, T> operacion) =>
        Ejecutar(conexion, IsolationLevel.Snapshot, operacion);

    private static T Ejecutar<T>(SqlConnection conexion, IsolationLevel nivel, Func<SqlTransaction, T> operacion)
    {
        ArgumentNullException.ThrowIfNull(conexion);
        ArgumentNullException.ThrowIfNull(operacion);

        try
        {
            using var transaccion = conexion.BeginTransaction(nivel);

            try
            {
                var resultado = operacion(transaccion);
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
        finally
        {
            if (nivel != IsolationLevel.ReadCommitted)
            {
                ReponerNivel(conexion);
            }
        }
    }

    // La operación ya terminó: si no se puede reponer el nivel, se descarta la conexión en lugar de fallar.
    private static void ReponerNivel(SqlConnection conexion)
    {
        try
        {
            using var comando = new SqlCommand("SET TRANSACTION ISOLATION LEVEL READ COMMITTED;", conexion);
            comando.ExecuteNonQuery();
        }
        catch (Exception error) when (error is SqlException or InvalidOperationException)
        {
            SqlConnection.ClearPool(conexion);
        }
    }
}
