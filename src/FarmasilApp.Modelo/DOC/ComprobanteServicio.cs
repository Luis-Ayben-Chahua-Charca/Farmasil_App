using System.Globalization;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.VEN;

namespace FarmasilApp.Modelo.DOC;

/// <summary>Reglas para generar, consultar, descargar y anular notas de venta (ESP-0009, ESP-0010 y ESP-0012; DEC-139).</summary>
public sealed class ComprobanteServicio
{
    private readonly IComprobanteRepositorio _repositorio;
    private readonly IVentas _ventas;
    private readonly ISesion _sesion;
    private readonly TimeProvider _reloj;

    public ComprobanteServicio(
        IComprobanteRepositorio repositorio, IVentas ventas, ISesion sesion, TimeProvider reloj)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        _ventas = ventas ?? throw new ArgumentNullException(nameof(ventas));
        _sesion = sesion ?? throw new ArgumentNullException(nameof(sesion));
        _reloj = reloj ?? throw new ArgumentNullException(nameof(reloj));
    }

    /// <summary>
    /// Obtiene las ventas que todavía no tienen una nota vigente. DOC las busca en su propia tabla y Ventas
    /// descarta esas en la consulta, sin leer notas (DEC-059, DEC-116).
    /// </summary>
    public IReadOnlyList<VentaDto> ConsultarVentasPendientes()
    {
        ExigirAcceso();
        return _ventas.ConsultarVentas(new FiltroVentas
        {
            IdsExcluidos = _repositorio.ConsultarIdsVentasConComprobanteEmitido()
        });
    }

    /// <summary>
    /// Genera la nota de una venta registrada, con la fecha de hoy, y devuelve su identificador. El número lo pone la
    /// base (DEC-139).
    /// </summary>
    public int Registrar(int idVenta)
    {
        ExigirAcceso();

        if (idVenta <= 0 || _ventas.ObtenerVenta(idVenta) is null)
        {
            throw new ReglaDeNegocioException(MensajesComprobantes.VentaNoEncontrada);
        }

        if (_repositorio.ConsultarIdsVentasConComprobanteEmitido().Contains(idVenta))
        {
            throw new ReglaDeNegocioException(MensajesComprobantes.VentaYaEmitida);
        }

        return _repositorio.Registrar(_reloj.GetLocalNow().Date, idVenta);
    }

    /// <summary>
    /// Datos del PDF de una nota vigente. Una anulada no se descarga: su venta se puede corregir después y el PDF
    /// saldría con datos que la nota no tuvo (DEC-139).
    /// </summary>
    public DatosComprobantePdf ObtenerDatosPdf(int idComprobante)
    {
        ExigirAcceso();
        var comprobante = ObtenerComprobanteExistente(idComprobante);
        if (!EsEmitido(comprobante))
        {
            throw new ReglaDeNegocioException(MensajesComprobantes.AnuladaNoSeDescarga);
        }

        var venta = _ventas.ObtenerVenta(comprobante.IdVenta)
            ?? throw new ReglaDeNegocioException(MensajesComprobantes.VentaNoEncontrada);

        return new DatosComprobantePdf
        {
            NumeroComprobante = comprobante.NumeroComprobante,
            FechaEmision = comprobante.FechaEmision,
            CodigoVenta = ConVenta(comprobante, venta).CodigoVenta,
            FechaVenta = venta.FechaHora,
            MontoTotal = venta.MontoTotal,
            Detalle = venta.Detalle.Select(DetalleComprobantePdf.Desde).ToArray()
        };
    }

    /// <summary>Comprueba que la nota se puede anular, antes de pedir la confirmación. Exclusivo del Administrador.</summary>
    public void VerificarAnulacion(int idComprobante)
    {
        _sesion.ExigirRol(Rol.Administrador);
        ExigirEmitido(ObtenerComprobanteExistente(idComprobante));
    }

    /// <summary>
    /// Anula lógicamente una nota vigente. La fila se conserva; el índice único filtrado permite generar otra nota de la
    /// misma venta después de la anulación.
    /// </summary>
    public void Anular(int idComprobante)
    {
        VerificarAnulacion(idComprobante);

        if (!_repositorio.Anular(idComprobante))
        {
            throw new ReglaDeNegocioException(MensajesComprobantes.ComprobanteNoEmitido);
        }
    }

    public IReadOnlyList<ComprobanteTributario> Consultar(
        string? numeroComprobante,
        DateTime? fechaEmision)
    {
        ExigirAcceso();
        return ConsultarValidado(numeroComprobante, fechaEmision, null);
    }

    /// <summary>Conserva el texto de fecha para rechazar valores inválidos antes de consultar (DEC-079).</summary>
    public IReadOnlyList<ComprobanteTributario> ConsultarConFechaTexto(
        string? numeroComprobante,
        string? fechaEmision)
    {
        ExigirAcceso();
        return ConsultarValidado(numeroComprobante, null, fechaEmision);
    }

    private IReadOnlyList<ComprobanteTributario> ConsultarValidado(
        string? numeroComprobante,
        DateTime? fechaEmision,
        string? fechaTexto)
    {
        var numero = Normalizar(numeroComprobante);
        if (numero is { Length: > 20 })
        {
            throw new ReglaDeNegocioException(MensajesComprobantes.NumeroDemasiadoLargo);
        }

        if (!string.IsNullOrWhiteSpace(fechaTexto))
        {
            if (!DateTime.TryParse(
                fechaTexto,
                CultureInfo.GetCultureInfo("es-PE"),
                DateTimeStyles.AllowWhiteSpaces,
                out var fecha))
            {
                throw new ReglaDeNegocioException(MensajesComprobantes.FechaInvalida);
            }

            fechaEmision = fecha;
        }

        var filtro = new FiltroConsultaComprobantes
        {
            NumeroComprobante = numero,
            FechaEmision = fechaEmision?.Date
        };

        var comprobantes = _repositorio.Consultar(filtro);

        // ESP-0010: las ventas de todas las notas se piden a Ventas en una sola consulta (DEC-116).
        var ventas = _ventas
            .ConsultarVentas(new FiltroVentas
            {
                Ids = comprobantes.Select(comprobante => comprobante.IdVenta).Distinct().ToArray()
            })
            .ToDictionary(venta => venta.IdVenta);

        return comprobantes
            .Select(comprobante => ConVenta(comprobante, ventas.GetValueOrDefault(comprobante.IdVenta)))
            .ToArray();
    }

    private ComprobanteTributario ObtenerComprobanteExistente(int idComprobante)
    {
        if (idComprobante <= 0)
        {
            throw new ReglaDeNegocioException(MensajesComprobantes.ComprobanteNoEncontrado);
        }

        var comprobante = _repositorio.ObtenerPorId(idComprobante);
        if (comprobante is null)
        {
            throw new ReglaDeNegocioException(MensajesComprobantes.ComprobanteNoEncontrado);
        }

        return comprobante;
    }

    private static void ExigirEmitido(ComprobanteTributario comprobante)
    {
        if (!EsEmitido(comprobante))
        {
            throw new ReglaDeNegocioException(MensajesComprobantes.ComprobanteNoEmitido);
        }
    }

    private static bool EsEmitido(ComprobanteTributario comprobante) =>
        string.Equals(comprobante.EstadoDocumento, "Emitido", StringComparison.OrdinalIgnoreCase);

    private static ComprobanteTributario ConVenta(ComprobanteTributario comprobante, VentaDto? venta)
    {
        return new ComprobanteTributario
        {
            IdComprobante = comprobante.IdComprobante,
            NumeroComprobante = comprobante.NumeroComprobante,
            FechaEmision = comprobante.FechaEmision,
            IdVenta = comprobante.IdVenta,
            CodigoVenta = venta is null
                ? $"Venta #{comprobante.IdVenta}"
                : $"VEN-{venta.FechaHora:yyyy}-{venta.IdVenta:000}",
            MontoTotal = venta?.MontoTotal ?? 0m,
            EstadoDocumento = comprobante.EstadoDocumento
        };
    }

    private void ExigirAcceso() => _sesion.ExigirAlgunRol(Rol.Administrador, Rol.Tecnico);

    private static string? Normalizar(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
