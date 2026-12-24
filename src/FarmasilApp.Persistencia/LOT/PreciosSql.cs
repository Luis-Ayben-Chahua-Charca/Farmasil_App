using System.Data;
using FarmasilApp.Modelo.LOT;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Persistencia.LOT;

/// <summary>
/// Precios, unidades por presentación y costo de TBL_LOTES (DEC-135): cómo se envían y se leen. Solo los usa Lotes.
/// </summary>
internal static class PreciosSql
{
    /// <summary>Columnas en el orden que espera <see cref="Leer"/>, de la tabla con alias <c>l</c>.</summary>
    public const string Columnas =
        "l.precio_unidad, l.precio_blister, l.unidades_blister, l.precio_caja, l.unidades_caja";

    public static void Agregar(SqlCommand comando, PreciosRemesa precios, decimal? costoUnitario)
    {
        AgregarDecimal(comando, "@precioUnidad", precios.PrecioUnidad, escala: 2);
        AgregarDecimal(comando, "@precioBlister", precios.PrecioBlister, escala: 2);
        AgregarEntero(comando, "@unidadesBlister", precios.UnidadesBlister);
        AgregarDecimal(comando, "@precioCaja", precios.PrecioCaja, escala: 2);
        AgregarEntero(comando, "@unidadesCaja", precios.UnidadesCaja);
        AgregarDecimal(comando, "@costoUnitario", costoUnitario, escala: 4);
    }

    /// <summary>Lee las columnas de <see cref="Columnas"/> a partir de la posición indicada.</summary>
    public static PreciosRemesa Leer(SqlDataReader lector, int primera) =>
        new(
            lector.GetDecimal(primera),
            LeerDecimal(lector, primera + 1),
            LeerEntero(lector, primera + 2),
            LeerDecimal(lector, primera + 3),
            LeerEntero(lector, primera + 4));

    public static decimal? LeerDecimal(SqlDataReader lector, int columna) =>
        lector.IsDBNull(columna) ? null : lector.GetDecimal(columna);

    private static int? LeerEntero(SqlDataReader lector, int columna) =>
        lector.IsDBNull(columna) ? null : lector.GetInt32(columna);

    private static void AgregarDecimal(SqlCommand comando, string nombre, decimal? valor, byte escala)
    {
        var parametro = comando.Parameters.Add(nombre, SqlDbType.Decimal);
        parametro.Precision = 10;
        parametro.Scale = escala;
        parametro.Value = (object?)valor ?? DBNull.Value;
    }

    private static void AgregarEntero(SqlCommand comando, string nombre, int? valor) =>
        comando.Parameters.Add(nombre, SqlDbType.Int).Value = (object?)valor ?? DBNull.Value;
}
