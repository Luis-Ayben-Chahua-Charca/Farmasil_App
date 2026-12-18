using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Persistencia;

/// <summary>
/// Pasa una lista de identificadores a SQL Server en un solo parámetro JSON que la consulta lee con OPENJSON (DEC-116).
/// Con un parámetro por identificador, SQL Server rechaza la consulta al llegar a su máximo de 2100.
/// </summary>
internal static class ListaDeIds
{
    /// <summary>Subconsulta con los identificadores del parámetro, para usarla con <c>IN</c> o <c>NOT IN</c>.</summary>
    public static string Subconsulta(string parametro) =>
        $"(SELECT lista.id FROM OPENJSON({parametro}) WITH (id INT '$') AS lista WHERE lista.id IS NOT NULL)";

    /// <summary>Agrega el parámetro con la lista, o con NULL si no hay lista.</summary>
    public static void Agregar(SqlCommand comando, string parametro, IEnumerable<int>? ids)
    {
        ArgumentNullException.ThrowIfNull(comando);

        comando.Parameters.Add(parametro, SqlDbType.NVarChar, -1).Value = ids is null
            ? DBNull.Value
            : $"[{string.Join(',', ids.Select(id => id.ToString(CultureInfo.InvariantCulture)))}]";
    }
}
