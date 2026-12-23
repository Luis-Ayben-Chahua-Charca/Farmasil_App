using System.Diagnostics;
using System.Globalization;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.USR;
using FarmasilApp.Modelo.VEN;

namespace FarmasilApp.Modelo.REP;

/// <summary>
/// Reportes de ventas (ESP-0021 a ESP-0024, DEC-124): consulta el resumen de un período, lo exporta a PDF y administra
/// los reportes guardados. Solo los usa el Administrador (RNF-0006).
/// </summary>
/// <remarks>
/// <para><b>Ventas.</b> Las lee por <see cref="IVentas"/> y los nombres del personal, por <see cref="IUsuarios"/>
/// (DEC-123). Nunca las modifica.</para>
/// <para><b>Archivo y registro (VP-06, DEC-026).</b> Primero se crea el archivo y después se registra. Si el registro
/// falla, se borra el archivo nuevo. Al regenerar, el anterior se borra solo cuando el registro ya apunta al nuevo: un
/// reporte nunca se queda sin archivo.</para>
/// </remarks>
public sealed class ReportesServicio
{
    /// <summary>Longitud de <c>TBL_REPORTES_VENTAS.ruta_archivo</c>.</summary>
    public const int LongitudMaximaRuta = 255;

    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-ES");

    private readonly IReportesRepositorio _repositorio;
    private readonly IVentas _ventas;
    private readonly IUsuarios _usuarios;
    private readonly IEscritorReporte _escritor;
    private readonly IArchivoReportes _archivos;
    private readonly ISesion _sesion;
    private readonly TimeProvider _reloj;

    public ReportesServicio(
        IReportesRepositorio repositorio,
        IVentas ventas,
        IUsuarios usuarios,
        IEscritorReporte escritor,
        IArchivoReportes archivos,
        ISesion sesion,
        TimeProvider reloj)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        _ventas = ventas ?? throw new ArgumentNullException(nameof(ventas));
        _usuarios = usuarios ?? throw new ArgumentNullException(nameof(usuarios));
        _escritor = escritor ?? throw new ArgumentNullException(nameof(escritor));
        _archivos = archivos ?? throw new ArgumentNullException(nameof(archivos));
        _sesion = sesion ?? throw new ArgumentNullException(nameof(sesion));
        _reloj = reloj ?? throw new ArgumentNullException(nameof(reloj));
    }

    public DateOnly Hoy => DateOnly.FromDateTime(Ahora);

    private DateTime Ahora => _reloj.GetLocalNow().DateTime;

    /// <summary>Opciones de <c>REP-CMB-FILTRO-MEDICAMENTO</c>: los medicamentos con alguna venta, por nombre.</summary>
    public IReadOnlyList<MedicamentoConVentasDto> MedicamentosConVentas()
    {
        _sesion.ExigirRol(Rol.Administrador);

        return _ventas.MedicamentosConVentas();
    }

    /// <summary>Resumen de las ventas del intervalo, con sus dos días incluidos completos. No guarda nada.</summary>
    /// <exception cref="ReglaDeNegocioException">Falta una fecha o la inicial es posterior a la final.</exception>
    public ResumenVentas Consultar(DateOnly? desde, DateOnly? hasta, int? idProducto = null)
    {
        _sesion.ExigirRol(Rol.Administrador);

        return Consolidar(desde, hasta, idProducto);
    }

    /// <summary>Exporta el resumen a PDF y lo registra (ESP-0021). Devuelve el reporte con la ruta de su archivo.</summary>
    /// <param name="usuariosEnGrafico">Cuentas con línea propia en el gráfico (DEC-143); las que no vendieron se omiten.</param>
    /// <exception cref="ReglaDeNegocioException">El intervalo no es válido o la ruta del archivo no cabe.</exception>
    public ReporteGenerado Exportar(
        DateOnly? desde,
        DateOnly? hasta,
        int? idProducto,
        bool incluirPersonal,
        IReadOnlyCollection<int>? usuariosEnGrafico = null)
    {
        _sesion.ExigirRol(Rol.Administrador);

        var datos = CrearArchivo(desde, hasta, idProducto, incluirPersonal, usuariosEnGrafico);
        try
        {
            var idReporte = _repositorio.Crear(
                TiposReporte.Segun(idProducto), TiposReporte.FormatoPdf, idProducto, datos);
            return new ReporteGenerado(idReporte, datos.RutaArchivo);
        }
        catch
        {
            Descartar(datos.RutaArchivo);
            throw;
        }
    }

    /// <summary>
    /// Reportes guardados, el más reciente primero (ESP-0022). El criterio es el número del reporte o parte de su tipo;
    /// vacío, devuelve todos.
    /// </summary>
    public IReadOnlyList<ReporteConsulta> ConsultarReportes(string? criterio = null)
    {
        _sesion.ExigirRol(Rol.Administrador);

        var texto = criterio?.Trim() ?? string.Empty;
        var reportes = _repositorio.Consultar()
            .Where(reporte => texto.Length == 0
                || reporte.IdReporte.ToString(CultureInfo.InvariantCulture) == texto
                || Cultura.CompareInfo.IndexOf(
                    reporte.Tipo, texto, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0)
            .ToArray();

        var nombres = reportes.Any(reporte => reporte.IdProducto is not null)
            ? _ventas.MedicamentosConVentas().ToDictionary(m => m.IdProducto, m => m.Nombre)
            : new Dictionary<int, string>();

        return reportes
            .Select(reporte => new ReporteConsulta(
                reporte.IdReporte,
                reporte.Tipo,
                reporte.Formato,
                reporte.FechaInicio,
                reporte.FechaFin,
                reporte.TotalRecaudado,
                reporte.FechaGeneracion,
                reporte.IdProducto,
                reporte.IdProducto is { } id ? nombres.GetValueOrDefault(id, NombreSinVentas(id)) : null))
            .ToArray();
    }

    /// <summary>Ruta del archivo de un reporte guardado, para abrirlo (ESP-0022). No lo regenera.</summary>
    /// <exception cref="ReglaDeNegocioException">El reporte o su archivo ya no existen.</exception>
    public string RutaParaAbrir(int idReporte)
    {
        _sesion.ExigirRol(Rol.Administrador);

        var reporte = Obtener(idReporte);
        return _archivos.Existe(reporte.RutaArchivo)
            ? reporte.RutaArchivo
            : throw new ReglaDeNegocioException(MensajesReportes.ArchivoNoEncontrado);
    }

    /// <summary>
    /// Cambia el intervalo de un reporte y regenera su PDF con las ventas como están ahora (ESP-0023). El tipo y el
    /// medicamento no cambian.
    /// </summary>
    /// <exception cref="ReglaDeNegocioException">El intervalo no es válido o el reporte ya no existe.</exception>
    public void Actualizar(int idReporte, DateOnly? desde, DateOnly? hasta, bool incluirPersonal)
    {
        _sesion.ExigirRol(Rol.Administrador);

        var reporte = Obtener(idReporte);
        // Las líneas por usuario no se guardan: al regenerar va solo el total (DEC-143).
        var datos = CrearArchivo(desde, hasta, reporte.IdProducto, incluirPersonal, usuariosEnGrafico: null);
        string? rutaAnterior;
        try
        {
            rutaAnterior = _repositorio.Actualizar(idReporte, datos)
                ?? throw new ReglaDeNegocioException(MensajesReportes.ReporteInexistente);
        }
        catch
        {
            Descartar(datos.RutaArchivo);
            throw;
        }

        // El reporte ya apunta al archivo nuevo: si el anterior está abierto, queda en la carpeta y no es un error.
        Descartar(rutaAnterior);
    }

    /// <summary>
    /// Elimina el reporte y su archivo, los dos o ninguno (ESP-0024). Si el archivo ya no existe, elimina el registro.
    /// </summary>
    /// <exception cref="ReglaDeNegocioException">El reporte ya no existe o su archivo no se puede borrar.</exception>
    public void Eliminar(int idReporte)
    {
        _sesion.ExigirRol(Rol.Administrador);

        bool eliminado;
        try
        {
            eliminado = _repositorio.Eliminar(idReporte, _archivos.Eliminar);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Trace.TraceWarning("[Reportes] No se pudo borrar el archivo del reporte {0}: {1}", idReporte, ex.Message);
            throw new ReglaDeNegocioException(MensajesReportes.ArchivoEnUso);
        }

        if (!eliminado)
        {
            throw new ReglaDeNegocioException(MensajesReportes.ReporteInexistente);
        }
    }

    private ResumenVentas Consolidar(DateOnly? desde, DateOnly? hasta, int? idProducto)
    {
        if (desde is not { } inicio || hasta is not { } fin)
        {
            throw new ReglaDeNegocioException(MensajesReportes.IndiqueFechas);
        }

        if (inicio > fin)
        {
            throw new ReglaDeNegocioException(MensajesReportes.IntervaloInvalido);
        }

        var ventas = _ventas.ConsultarVentas(new FiltroVentas { Desde = inicio, Hasta = fin, IdProducto = idProducto });
        var cuentas = ventas.Select(venta => venta.IdUsuario).Distinct().ToArray();
        var nombres = cuentas.Length == 0 ? new Dictionary<int, string>() : _usuarios.NombresDeUsuario(cuentas);

        return ConsolidadorVentas.Consolidar(
            ventas, nombres, inicio, fin, idProducto, idProducto is { } id ? NombreMedicamento(id, ventas) : null);
    }

    private string NombreMedicamento(int idProducto, IReadOnlyList<VentaDto> ventas)
    {
        return ventas.SelectMany(venta => venta.Detalle)
                .FirstOrDefault(linea => linea.IdProducto == idProducto)?.NombreProducto
            ?? _ventas.MedicamentosConVentas().FirstOrDefault(m => m.IdProducto == idProducto)?.Nombre
            ?? NombreSinVentas(idProducto);
    }

    // El medicamento ya no tiene ninguna venta: se eliminaron las que hubo (ESP-0004).
    private static string NombreSinVentas(int idProducto) => $"Medicamento {idProducto} (sin ventas)";

    private DatosReporte CrearArchivo(
        DateOnly? desde,
        DateOnly? hasta,
        int? idProducto,
        bool incluirPersonal,
        IReadOnlyCollection<int>? usuariosEnGrafico)
    {
        var resumen = Consolidar(desde, hasta, idProducto);
        var ahora = Ahora;
        var ruta = _archivos.RutaPara(string.Create(
            CultureInfo.InvariantCulture,
            $"Reporte-ventas_{resumen.Desde:yyyyMMdd}-{resumen.Hasta:yyyyMMdd}_{ahora:yyyyMMdd-HHmmss-fff}.pdf"));
        if (ruta.Length > LongitudMaximaRuta)
        {
            throw new ReglaDeNegocioException(MensajesReportes.RutaDemasiadoLarga);
        }

        var lineas = resumen.Personal
            .Select(persona => persona.IdUsuario)
            .Where(id => usuariosEnGrafico?.Contains(id) == true)
            .ToArray();
        var contenido = new ContenidoReporte(resumen, incluirPersonal, ahora, lineas);
        _archivos.Guardar(ruta, destino => _escritor.Escribir(contenido, destino));
        return new DatosReporte(resumen.Desde, resumen.Hasta, resumen.Total, ahora, ruta);
    }

    private ReporteVentas Obtener(int idReporte)
    {
        return _repositorio.Obtener(idReporte)
            ?? throw new ReglaDeNegocioException(MensajesReportes.ReporteInexistente);
    }

    private void Descartar(string ruta)
    {
        try
        {
            _archivos.Eliminar(ruta);
        }
        catch (Exception ex)
        {
            Trace.TraceWarning("[Reportes] No se pudo borrar el archivo {0}: {1}", ruta, ex.Message);
        }
    }
}

/// <summary>Reporte recién exportado, con la ruta completa de su archivo.</summary>
public sealed record ReporteGenerado(int IdReporte, string RutaArchivo);
