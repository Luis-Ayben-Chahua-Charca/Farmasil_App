using System.Data;
using FarmasilApp.Modelo.Configuracion;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Persistencia.Configuracion;

/// <summary><c>TBL_CONFIGURACION</c>: una sola fila, que crea <c>001_esquema.sql</c> (DEC-147).</summary>
public sealed class ConfiguracionRepositorio : IConfiguracionRepositorio
{
    private const int ErrorColumnaInexistente = 207;
    private const int ErrorTablaInexistente = 208;

    private readonly OpcionesBaseDatos _opciones;

    public ConfiguracionRepositorio(OpcionesBaseDatos opciones)
    {
        _opciones = opciones ?? throw new ArgumentNullException(nameof(opciones));
    }

    public Aspecto LeerAspecto() => ConLaTabla(() =>
    {
        const string sql = "SELECT estilo, modo_oscuro FROM dbo.TBL_CONFIGURACION WHERE id_configuracion = 1;";

        using var conexion = new SqlConnection(_opciones.CadenaConexion);
        using var comando = new SqlCommand(sql, conexion);
        conexion.Open();
        using var lector = comando.ExecuteReader();
        if (!lector.Read())
        {
            throw new ConfiguracionNoDisponibleException();
        }

        return new Aspecto(Enum.Parse<EstiloAspecto>(lector.GetString(0)), lector.GetBoolean(1));
    });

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
        if (ConLaTabla(comando.ExecuteNonQuery) != 1)
        {
            throw new ConfiguracionNoDisponibleException();
        }
    }

    /// <summary>Una base con la estructura anterior no es un fallo pasajero: se distingue de los demás errores (DEC-148).</summary>
    private static T ConLaTabla<T>(Func<T> consulta)
    {
        try
        {
            return consulta();
        }
        catch (SqlException ex) when (ex.Number is ErrorColumnaInexistente or ErrorTablaInexistente)
        {
            throw new ConfiguracionNoDisponibleException(ex);
        }
    }
}
