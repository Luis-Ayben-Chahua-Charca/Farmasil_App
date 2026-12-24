using System.Data;
using System.Globalization;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Persistencia.INV;

/// <summary>
/// Acciones terapéuticas (ESP-0053 a ESP-0056, DEC-136). La columna <c>nombre</c> compara sin distinguir mayúsculas ni
/// tildes, así que la búsqueda y la unicidad las resuelve SQL Server.
/// </summary>
public sealed class AccionesTerapeuticasRepositorio : IAccionesTerapeuticasRepositorio
{
    private const int ErrorIndiceUnicoDuplicado = 2601;
    private const int ErrorRestriccionUnicaDuplicada = 2627;

    private readonly OpcionesBaseDatos _opciones;

    public AccionesTerapeuticasRepositorio(OpcionesBaseDatos opciones)
    {
        _opciones = opciones ?? throw new ArgumentNullException(nameof(opciones));
    }

    public IReadOnlyList<AccionTerapeuticaDto> Consultar(string? nombre, EstadoRegistro? estado)
    {
        const string sql = """
            SELECT a.id_accion, a.nombre, a.estado,
                   (SELECT COUNT(*) FROM dbo.TBL_PRODUCTOS_ACCIONES AS pa WHERE pa.id_accion = a.id_accion) AS medicamentos
            FROM dbo.TBL_ACCIONES_TERAPEUTICAS AS a
            WHERE (@nombreLike IS NULL OR a.nombre LIKE N'%' + @nombreLike + N'%' ESCAPE '\')
              AND (@estado IS NULL OR a.estado = @estado)
            ORDER BY a.nombre;
            """;

        using var conexion = Abrir();
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@nombreLike", SqlDbType.NVarChar, -1).Value =
            nombre is null ? DBNull.Value : EscaparLike(nombre);
        comando.Parameters.Add("@estado", SqlDbType.NVarChar, 10).Value = (object?)estado?.ToString() ?? DBNull.Value;
        using var lector = comando.ExecuteReader();

        var acciones = new List<AccionTerapeuticaDto>();

        while (lector.Read())
        {
            acciones.Add(Leer(lector));
        }

        return acciones;
    }

    public AccionTerapeuticaDto? BuscarPorNombre(string nombre)
    {
        const string sql = """
            SELECT id_accion, nombre, estado, 0
            FROM dbo.TBL_ACCIONES_TERAPEUTICAS
            WHERE nombre = @nombre;
            """;

        using var conexion = Abrir();
        using var comando = new SqlCommand(sql, conexion);
        AgregarNombre(comando, nombre);
        using var lector = comando.ExecuteReader();
        return lector.Read() ? Leer(lector) : null;
    }

    public int Crear(string nombre, EstadoRegistro estado)
    {
        const string sql = """
            INSERT INTO dbo.TBL_ACCIONES_TERAPEUTICAS (nombre, estado)
            OUTPUT INSERTED.id_accion
            VALUES (@nombre, @estado);
            """;

        using var conexion = Abrir();
        using var comando = new SqlCommand(sql, conexion);
        AgregarNombre(comando, nombre);
        AgregarEstado(comando, estado);
        return ConNombreUnico(() => Convert.ToInt32(comando.ExecuteScalar(), CultureInfo.InvariantCulture));
    }

    public void Actualizar(int idAccion, string nombre, EstadoRegistro estado)
    {
        const string sql = """
            UPDATE dbo.TBL_ACCIONES_TERAPEUTICAS
            SET nombre = @nombre,
                estado = @estado
            WHERE id_accion = @idAccion;
            """;

        using var conexion = Abrir();
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@idAccion", SqlDbType.Int).Value = idAccion;
        AgregarNombre(comando, nombre);
        AgregarEstado(comando, estado);
        ExigirUnaFila(ConNombreUnico(comando.ExecuteNonQuery), idAccion);
    }

    public void Desactivar(int idAccion)
    {
        const string sql = """
            UPDATE dbo.TBL_ACCIONES_TERAPEUTICAS
            SET estado = @estado
            WHERE id_accion = @idAccion;
            """;

        using var conexion = Abrir();
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@idAccion", SqlDbType.Int).Value = idAccion;
        AgregarEstado(comando, EstadoRegistro.Inactivo);
        ExigirUnaFila(comando.ExecuteNonQuery(), idAccion);
    }

    // El servicio ya comprobó el nombre; aquí se cubre otra sesión que lo registre entre la comprobación y la escritura.
    private static int ConNombreUnico(Func<int> escribir)
    {
        try
        {
            return escribir();
        }
        catch (SqlException ex) when (ex.Number is ErrorIndiceUnicoDuplicado or ErrorRestriccionUnicaDuplicada)
        {
            throw new ReglaDeNegocioException(MensajesAccionesTerapeuticas.NombreRepetido);
        }
    }

    private static void ExigirUnaFila(int filas, int idAccion)
    {
        if (filas != 1)
        {
            throw new InvalidOperationException($"La acción terapéutica {idAccion} no existe.");
        }
    }

    private static void AgregarNombre(SqlCommand comando, string nombre) =>
        comando.Parameters.Add("@nombre", SqlDbType.NVarChar, AccionesTerapeuticasServicio.LongitudMaximaNombre).Value = nombre;

    private static void AgregarEstado(SqlCommand comando, EstadoRegistro estado) =>
        comando.Parameters.Add("@estado", SqlDbType.NVarChar, 10).Value = estado.ToString();

    private static AccionTerapeuticaDto Leer(SqlDataReader lector) => new()
    {
        IdAccion = lector.GetInt32(0),
        Nombre = lector.GetString(1),
        Estado = Enum.Parse<EstadoRegistro>(lector.GetString(2)),
        Medicamentos = lector.GetInt32(3),
    };

    private SqlConnection Abrir()
    {
        var conexion = new SqlConnection(_opciones.CadenaConexion);
        conexion.Open();
        return conexion;
    }

    private static string EscaparLike(string valor) => valor
        .Replace(@"\", @"\\")
        .Replace("%", @"\%")
        .Replace("_", @"\_")
        .Replace("[", @"\[");
}
