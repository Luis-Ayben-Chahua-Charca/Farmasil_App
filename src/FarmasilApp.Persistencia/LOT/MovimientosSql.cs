using System.Data;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Persistencia.LOT;

/// <summary>
/// TBL_MOVIMIENTOS_LOTE (DEC-138): cómo se escribe y se lee el historial de una remesa. Solo lo usa Lotes, en la misma
/// transacción y el mismo método que cambian <c>stock_actual</c>.
/// </summary>
internal static class MovimientosSql
{
    public static void Guardar(
        SqlConnection conexion, SqlTransaction transaccion, int idLote, MovimientoRemesa movimiento)
    {
        ArgumentNullException.ThrowIfNull(movimiento);

        const string sql = """
            INSERT INTO dbo.TBL_MOVIMIENTOS_LOTE
                (id_lote, fecha_hora, tipo, unidades, stock_resultante, costo_unitario, motivo, detalle_motivo, id_usuario)
            VALUES
                (@idLote, @fechaHora, @tipo, @unidades, @stockResultante, @costoUnitario, @motivo, @detalle, @idUsuario);
            """;

        using var comando = new SqlCommand(sql, conexion, transaccion);
        comando.Parameters.Add("@idLote", SqlDbType.Int).Value = idLote;
        comando.Parameters.Add("@fechaHora", SqlDbType.DateTime2, 0).Value = movimiento.FechaHora;
        comando.Parameters.Add("@tipo", SqlDbType.NVarChar, 15).Value = movimiento.Tipo.ToString();
        comando.Parameters.Add("@unidades", SqlDbType.Int).Value = movimiento.Unidades;
        comando.Parameters.Add("@stockResultante", SqlDbType.Int).Value = movimiento.StockResultante;
        PreciosSql.AgregarDecimal(comando, "@costoUnitario", movimiento.CostoUnitario, escala: 4);
        comando.Parameters.Add("@motivo", SqlDbType.NVarChar, 30).Value =
            movimiento.Motivo is { } motivo ? MotivoParaBase(motivo) : DBNull.Value;
        comando.Parameters.Add("@detalle", SqlDbType.NVarChar, ReglaBajaRemesa.LongitudMaximaDetalle).Value =
            (object?)movimiento.Detalle ?? DBNull.Value;
        comando.Parameters.Add("@idUsuario", SqlDbType.Int).Value = movimiento.IdUsuario;
        comando.ExecuteNonQuery();
    }

    /// <summary>Del más reciente al más antiguo.</summary>
    public static IReadOnlyList<MovimientoRemesa> Leer(SqlConnection conexion, int idLote)
    {
        const string sql = """
            SELECT tipo, unidades, stock_resultante, costo_unitario, fecha_hora, id_usuario, motivo, detalle_motivo
            FROM dbo.TBL_MOVIMIENTOS_LOTE
            WHERE id_lote = @idLote
            ORDER BY id_movimiento DESC;
            """;

        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@idLote", SqlDbType.Int).Value = idLote;

        using var lector = comando.ExecuteReader();
        var movimientos = new List<MovimientoRemesa>();

        while (lector.Read())
        {
            movimientos.Add(new MovimientoRemesa(
                TipoDesdeBase(lector.GetString(0)),
                lector.GetInt32(1),
                lector.GetInt32(2),
                PreciosSql.LeerDecimal(lector, 3),
                lector.GetDateTime(4),
                lector.GetInt32(5),
                lector.IsDBNull(6) ? null : MotivoDesdeBase(lector.GetString(6)),
                lector.IsDBNull(7) ? null : lector.GetString(7)));
        }

        return movimientos;
    }

    private static TipoMovimientoLote TipoDesdeBase(string literal) =>
        Enum.TryParse<TipoMovimientoLote>(literal, ignoreCase: false, out var tipo)
            ? tipo
            : throw new InvalidOperationException($"Tipo de movimiento desconocido: '{literal}'.");

    private static string MotivoParaBase(MotivoBaja motivo) => motivo switch
    {
        MotivoBaja.Vencimiento => "Vencimiento",
        MotivoBaja.Deterioro => "Deterioro",
        MotivoBaja.RetiroSanitario => "Retiro sanitario",
        MotivoBaja.ErrorDeRegistro => "Error de registro",
        MotivoBaja.Otro => "Otro",
        _ => throw new ArgumentOutOfRangeException(nameof(motivo)),
    };

    private static MotivoBaja MotivoDesdeBase(string literal) => literal switch
    {
        "Vencimiento" => MotivoBaja.Vencimiento,
        "Deterioro" => MotivoBaja.Deterioro,
        "Retiro sanitario" => MotivoBaja.RetiroSanitario,
        "Error de registro" => MotivoBaja.ErrorDeRegistro,
        "Otro" => MotivoBaja.Otro,
        _ => throw new InvalidOperationException($"Motivo de baja desconocido: '{literal}'."),
    };
}
