using System.Data;
using FarmasilApp.Modelo.Comun;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Persistencia;

/// <summary>
/// Columnas <c>tipo_medicamento</c> y <c>marca</c> de TBL_LOTES y TBL_CODIGOS_BARRAS (DEC-137): cómo se envían y se leen.
/// </summary>
internal static class TipoYMarcaSql
{
    public static void Agregar(SqlCommand comando, TipoMedicamento tipo, string? marca)
    {
        comando.Parameters.Add("@tipoMedicamento", SqlDbType.NVarChar, 25).Value = tipo.ToString();
        AgregarMarca(comando, marca);
    }

    public static void AgregarMarca(SqlCommand comando, string? marca) =>
        comando.Parameters.Add("@marca", SqlDbType.NVarChar, ReglaTipoYMarca.LongitudMaximaMarca).Value =
            (object?)marca ?? DBNull.Value;

    public static TipoMedicamento LeerTipo(SqlDataReader lector, int columna)
    {
        var literal = lector.GetString(columna);

        return Enum.TryParse<TipoMedicamento>(literal, ignoreCase: false, out var tipo)
            ? tipo
            : throw new InvalidOperationException($"Tipo de medicamento desconocido: '{literal}'.");
    }

    public static string? LeerMarca(SqlDataReader lector, int columna) =>
        lector.IsDBNull(columna) ? null : lector.GetString(columna);
}
