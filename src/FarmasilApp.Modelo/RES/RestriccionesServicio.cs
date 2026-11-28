using System.Globalization;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.Seguridad;

namespace FarmasilApp.Modelo.RES;

public sealed class RestriccionesServicio : IRestricciones
{
    /// <summary>
    /// Tamaño de <c>TBL_RESTRICCIONES_VENTA.condicion_cliente</c>; PEN-025 mantiene su contenido como texto libre.
    /// </summary>
    public const int LongitudMaximaCondicionCliente = 50;

    private readonly IRestriccionesRepositorio _repositorio;
    private readonly IInventario _inventario;
    private readonly ISesion _sesion;

    public RestriccionesServicio(
        IRestriccionesRepositorio repositorio,
        IInventario inventario,
        ISesion sesion)
    {
        _repositorio = repositorio
            ?? throw new ArgumentNullException(nameof(repositorio));
        _inventario = inventario
            ?? throw new ArgumentNullException(nameof(inventario));
        _sesion = sesion
            ?? throw new ArgumentNullException(nameof(sesion));
    }

    public IReadOnlyList<RestriccionConsulta> Consultar(
        string? busqueda,
        string? tipo,
        string? estado)
    {
        ExigirRolDeConsulta();

        var busquedaNormalizada = Normalizar(busqueda);
        var cultura = CultureInfo.GetCultureInfo("es-ES");
        var medicamentos = _inventario.Medicamentos();

        return _repositorio.Consultar(Normalizar(tipo), Normalizar(estado))
            .Join(
                medicamentos,
                restriccion => restriccion.IdProducto,
                medicamento => medicamento.IdProducto,
                (restriccion, medicamento) => new RestriccionConsulta
                {
                    IdRestriccion = restriccion.IdRestriccion,
                    IdProducto = restriccion.IdProducto,
                    NombreMedicamento = medicamento.Nombre,
                    CondicionCliente = restriccion.CondicionCliente,
                    Tipo = restriccion.Tipo,
                    MotivoAdvertencia = restriccion.MotivoAdvertencia,
                    Estado = restriccion.Estado,
                })
            .Where(restriccion => busquedaNormalizada is null
                || cultura.CompareInfo.IndexOf(
                    restriccion.NombreMedicamento,
                    busquedaNormalizada,
                    CompareOptions.IgnoreCase) >= 0)
            .OrderBy(
                restriccion => restriccion.NombreMedicamento,
                StringComparer.Create(cultura, ignoreCase: true))
            .ThenBy(restriccion => restriccion.IdRestriccion)
            .ToArray();
    }

    public IReadOnlyList<MedicamentoDto> Medicamentos()
    {
        ExigirRolDeConsulta();
        return _inventario.Medicamentos();
    }

    public int Crear(
        int? idProducto,
        string? tipo,
        string? condicionCliente,
        string? motivoAdvertencia,
        string? estado)
    {
        _sesion.ExigirRol(Rol.Administrador);

        return _repositorio.Crear(Validar(
            idProducto,
            tipo,
            condicionCliente,
            motivoAdvertencia,
            estado));
    }

    public void Actualizar(
        int idRestriccion,
        int? idProducto,
        string? tipo,
        string? condicionCliente,
        string? motivoAdvertencia,
        string? estado)
    {
        _sesion.ExigirRol(Rol.Administrador);

        if (idRestriccion <= 0)
        {
            throw new ReglaDeNegocioException(MensajesRES.SeleccioneParaActualizar);
        }

        _repositorio.Actualizar(
            idRestriccion,
            Validar(idProducto, tipo, condicionCliente, motivoAdvertencia, estado));
    }

    public void Desactivar(int idRestriccion)
    {
        _sesion.ExigirRol(Rol.Administrador);

        if (idRestriccion <= 0)
        {
            throw new ReglaDeNegocioException(MensajesRES.SeleccioneParaDesactivar);
        }

        _repositorio.Desactivar(idRestriccion);
    }

    public IReadOnlyList<RestriccionDto> RestriccionesActivas(int idProducto)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idProducto);
        ExigirRolDeConsulta();
        return _repositorio.RestriccionesActivas(idProducto);
    }

    private RestriccionEscritura Validar(
        int? idProducto,
        string? tipo,
        string? condicionCliente,
        string? motivoAdvertencia,
        string? estado)
    {
        if (idProducto is null
            || idProducto <= 0
            || _inventario.ObtenerMedicamento(idProducto.Value) is null)
        {
            throw new ReglaDeNegocioException(MensajesRES.MedicamentoInvalido);
        }

        if (tipo is not ("Informativa" or "Bloqueante"))
        {
            throw new ReglaDeNegocioException(MensajesRES.TipoInvalido);
        }

        if (string.IsNullOrWhiteSpace(condicionCliente))
        {
            throw new ReglaDeNegocioException(MensajesRES.CondicionVacia);
        }

        var condicionNormalizada = condicionCliente.Trim();
        if (condicionNormalizada.Length > LongitudMaximaCondicionCliente)
        {
            throw new ReglaDeNegocioException(MensajesRES.CondicionDemasiadoLarga);
        }

        if (string.IsNullOrWhiteSpace(motivoAdvertencia))
        {
            throw new ReglaDeNegocioException(MensajesRES.MotivoVacio);
        }

        if (estado is not ("Activo" or "Inactivo"))
        {
            throw new ReglaDeNegocioException(MensajesRES.EstadoInvalido);
        }

        return new RestriccionEscritura
        {
            IdProducto = idProducto.Value,
            CondicionCliente = condicionNormalizada,
            Tipo = tipo == "Informativa"
                ? TipoRestriccion.Informativa
                : TipoRestriccion.Bloqueante,
            MotivoAdvertencia = motivoAdvertencia.Trim(),
            Estado = estado,
        };
    }

    private void ExigirRolDeConsulta()
    {
        var rol = _sesion.UsuarioActual.Rol;
        if (rol is not (Rol.Administrador or Rol.Tecnico))
        {
            throw new AccesoDenegadoException(MensajesRES.AccesoDenegado);
        }

        _sesion.ExigirRol(rol);
    }

    private static string? Normalizar(string? valor) =>
        string.IsNullOrWhiteSpace(valor)
            ? null
            : valor.Trim();
}
