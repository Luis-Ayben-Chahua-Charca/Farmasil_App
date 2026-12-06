using System.Data;
using FarmasilApp.Modelo.DEV;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Persistencia.DEV;

/// <summary>
/// Implementación SQL real del contrato <see cref="IDevoluciones"/> (#105).
/// Expone las órdenes en estado 'Pendiente' asociadas a una remesa para <c>ALV</c> (ESP-0016).
/// </summary>
public sealed class DevolucionesContrato : IDevoluciones
{
    private readonly OpcionesBaseDatos _opciones;

    public DevolucionesContrato(OpcionesBaseDatos opciones)
    {
        _opciones = opciones ?? throw new ArgumentNullException(nameof(opciones));
    }

    public IReadOnlyList<OrdenPendienteDto> OrdenesPendientesDeRemesa(int idLote)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idLote);

        const string sql = """
            SELECT
                o.id_devolucion,
                o.fecha_creacion,
                d.cantidad_devolver
            FROM dbo.TBL_DETALLE_DEVOLUCION AS d
            INNER JOIN dbo.TBL_ORDENES_DEVOLUCION AS o
                ON o.id_devolucion = d.id_devolucion
            WHERE d.id_lote = @idLote
              AND o.estado_orden = N'Pendiente'
            ORDER BY o.id_devolucion ASC;
            """;

        using var conexion = new SqlConnection(_opciones.CadenaConexion);
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@idLote", SqlDbType.Int).Value = idLote;

        conexion.Open();
        using var lector = comando.ExecuteReader();

        var resultado = new List<OrdenPendienteDto>();
        while (lector.Read())
        {
            resultado.Add(new OrdenPendienteDto
            {
                IdDevolucion = lector.GetInt32(0),
                FechaCreacion = DateOnly.FromDateTime(lector.GetDateTime(1)),
                CantidadDevolver = lector.GetInt32(2),
            });
        }

        return resultado;
    }
}
