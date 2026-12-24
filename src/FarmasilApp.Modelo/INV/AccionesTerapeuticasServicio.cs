using System.Text.RegularExpressions;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.Seguridad;

namespace FarmasilApp.Modelo.INV;

/// <summary>
/// Acciones terapéuticas que se asignan a los medicamentos (ESP-0053 a ESP-0056, DEC-136). Solo las administra el
/// Administrador. Una acción nunca se borra: se desactiva, y los medicamentos que la tienen la conservan.
/// </summary>
public sealed partial class AccionesTerapeuticasServicio
{
    public const int LongitudMaximaNombre = 150;

    private readonly IAccionesTerapeuticasRepositorio _repositorio;
    private readonly ISesion _sesion;

    public AccionesTerapeuticasServicio(IAccionesTerapeuticasRepositorio repositorio, ISesion sesion)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        _sesion = sesion ?? throw new ArgumentNullException(nameof(sesion));
    }

    /// <summary>ESP-0054 - Consulta por parte del nombre y por estado. Puede no haber ninguna.</summary>
    public IReadOnlyList<AccionTerapeuticaDto> Consultar(string? nombre = null, EstadoRegistro? estado = null)
    {
        _sesion.ExigirRol(Rol.Administrador);

        return _repositorio.Consultar(string.IsNullOrWhiteSpace(nombre) ? null : SinEspaciosSobrantes(nombre), estado);
    }

    /// <summary>ESP-0053 - Registro.</summary>
    public int Crear(string? nombre, EstadoRegistro? estado)
    {
        _sesion.ExigirRol(Rol.Administrador);

        return _repositorio.Crear(ValidarNombre(nombre, idAccion: null), ValidarEstado(estado));
    }

    /// <summary>
    /// ESP-0055 - Actualización del nombre y del estado. Es también la forma de volver a activar una acción. El nombre
    /// puede cambiar solo en mayúsculas o tildes.
    /// </summary>
    public void Actualizar(int idAccion, string? nombre, EstadoRegistro? estado)
    {
        _sesion.ExigirRol(Rol.Administrador);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idAccion);

        _repositorio.Actualizar(idAccion, ValidarNombre(nombre, idAccion), ValidarEstado(estado));
    }

    /// <summary>ESP-0056 - Desactivación. No borra la acción, aunque ningún medicamento la tenga.</summary>
    public void Desactivar(int idAccion)
    {
        _sesion.ExigirRol(Rol.Administrador);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idAccion);

        _repositorio.Desactivar(idAccion);
    }

    private string ValidarNombre(string? nombre, int? idAccion)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ReglaDeNegocioException(MensajesAccionesTerapeuticas.NombreVacio);
        }

        var normalizado = SinEspaciosSobrantes(nombre);

        if (normalizado.Length > LongitudMaximaNombre)
        {
            throw new ReglaDeNegocioException(MensajesAccionesTerapeuticas.NombreDemasiadoLargo);
        }

        if (normalizado.Contains(';', StringComparison.Ordinal))
        {
            throw new ReglaDeNegocioException(MensajesAccionesTerapeuticas.NombreConPuntoYComa);
        }

        if (_repositorio.BuscarPorNombre(normalizado) is { } existente && existente.IdAccion != idAccion)
        {
            throw new ReglaDeNegocioException(MensajesAccionesTerapeuticas.YaExiste(existente));
        }

        return normalizado;
    }

    private static EstadoRegistro ValidarEstado(EstadoRegistro? estado) =>
        estado is { } valor && Enum.IsDefined(valor)
            ? valor
            : throw new ReglaDeNegocioException(MensajesAccionesTerapeuticas.EstadoInvalido);

    // Igual que cargar_datos.ps1: también entre palabras, para que dos nombres no difieran solo en espacios.
    private static string SinEspaciosSobrantes(string texto) => Espacios().Replace(texto, " ").Trim();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Espacios();
}
