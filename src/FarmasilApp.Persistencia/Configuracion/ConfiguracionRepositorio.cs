using System.Data;
using FarmasilApp.Modelo.Configuracion;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Persistencia.Configuracion;

/// <summary><c>TBL_CONFIGURACION</c>: una sola fila, que crea <c>001_esquema.sql</c> (DEC-147).</summary>
public sealed class ConfiguracionRepositorio : IConfiguracionRepositorio
{
    private const string SinFila = "TBL_CONFIGURACION no tiene su fila.";

    private readonly OpcionesBaseDatos _opciones;

    public ConfiguracionRepositorio(OpcionesBaseDatos opciones)
    {
        _opciones = opciones ?? throw new ArgumentNullException(nameof(opciones));
    }

    public Aspecto LeerAspecto()
    {
        const string sql = "SELECT estilo, modo_oscuro FROM dbo.TBL_CONFIGURACION WHERE id_configuracion = 1;";

        using var conexion = new SqlConnection(_opciones.CadenaConexion);
        using var comando = new SqlCommand(sql, conexion);
        conexion.Open();
        using var lector = comando.ExecuteReader();
        if (!lector.Read())
        {
            throw new InvalidOperationException(SinFila);
        }

        return new Aspecto(Enum.Parse<EstiloAspecto>(lector.GetString(0)), lector.GetBoolean(1));
    }

    public void GuardarAspecto(Aspecto aspecto)
    {
        ArgumentNullException.ThrowIfNull(aspecto);
        const string sql = """
            UPDATE dbo.TBL_CONFIGURACION
            SET estilo = @estilo, modo_oscuro = @modoOscuro
            WHERE id_configuracion = 1;
            """;

        using var conexion = new SqlConnection(_opciones.CadenaConexion);
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@estilo", SqlDbType.NVarChar, 20).Value = aspecto.Estilo.ToString();
        comando.Parameters.Add("@modoOscuro", SqlDbType.Bit).Value = aspecto.ModoOscuro;
        conexion.Open();
        if (comando.ExecuteNonQuery() != 1)
        {
            throw new InvalidOperationException(SinFila);
        }
    }
}
