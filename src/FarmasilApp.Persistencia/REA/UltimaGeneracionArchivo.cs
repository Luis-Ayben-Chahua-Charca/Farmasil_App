using System.Text.Json;
using FarmasilApp.Modelo.REA;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Persistencia.REA;

/// <summary>
/// Guarda la fecha de la última generación en <c>%LOCALAPPDATA%\FARMASIL\procesos.json</c> (DEC-120), una por base.
/// </summary>
/// <remarks>
/// La base se reconoce por su nombre y su fecha de creación: una base recreada con el mismo nombre no hereda la fecha de
/// la anterior. El archivo no guarda el servidor ni la cadena de conexión. Si falta o no se puede leer, no hay fecha y la
/// lista se genera en la siguiente comprobación.
/// </remarks>
public sealed class UltimaGeneracionArchivo : IUltimaGeneracion
{
    private static readonly JsonSerializerOptions Formato = new() { WriteIndented = true };

    private readonly OpcionesBaseDatos _opciones;
    private readonly string _ruta;

    public UltimaGeneracionArchivo(OpcionesBaseDatos opciones, string ruta)
    {
        _opciones = opciones ?? throw new ArgumentNullException(nameof(opciones));
        ArgumentException.ThrowIfNullOrWhiteSpace(ruta);
        _ruta = ruta;
    }

    public static string RutaPredeterminada => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "FARMASIL",
        "procesos.json");

    public DateOnly? Leer()
    {
        var (nombre, creada) = BaseEnUso();

        return LeerArchivo().ListaReabastecimiento.TryGetValue(nombre, out var registro)
            && registro is not null
            && registro.BaseCreada == creada
            ? registro.UltimaGeneracion
            : null;
    }

    public void Registrar(DateOnly fecha)
    {
        var (nombre, creada) = BaseEnUso();
        var contenido = LeerArchivo();
        contenido.ListaReabastecimiento[nombre] = new Registro(creada, fecha);

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_ruta))!);
        File.WriteAllText(_ruta, JsonSerializer.Serialize(contenido, Formato));
    }

    private Contenido LeerArchivo()
    {
        try
        {
            return JsonSerializer.Deserialize<Contenido>(File.ReadAllText(_ruta)) is { ListaReabastecimiento: not null } leido
                ? leido
                : new Contenido();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
        {
            return new Contenido();
        }
    }

    private (string Nombre, DateTime Creada) BaseEnUso()
    {
        const string sql = "SELECT name, create_date FROM sys.databases WHERE database_id = DB_ID();";

        using var conexion = new SqlConnection(_opciones.CadenaConexion);
        conexion.Open();
        using var comando = new SqlCommand(sql, conexion);
        using var lector = comando.ExecuteReader();

        return lector.Read()
            ? (lector.GetString(0), lector.GetDateTime(1))
            : throw new InvalidOperationException("No se pudo identificar la base en uso.");
    }

    private sealed class Contenido
    {
        public Dictionary<string, Registro?> ListaReabastecimiento { get; init; } = new();
    }

    private sealed record Registro(DateTime BaseCreada, DateOnly UltimaGeneracion);
}
