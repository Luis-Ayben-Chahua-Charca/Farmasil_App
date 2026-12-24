using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.REP;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.USR;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.Pruebas.REP;

/// <summary>
/// Todo lo que usa <see cref="ReportesServicio"/>, en memoria: las ventas, las cuentas, los reportes registrados y los
/// archivos. <see cref="Pasos"/> anota el orden de lo que se escribe.
/// </summary>
internal sealed class EscenarioReportes : IVentas, IUsuarios, IReportesRepositorio, IArchivoReportes, IEscritorReporte
{
    public const int Ana = 1;
    public const int Beto = 2;
    public const int Paracetamol = 10;
    public const int Ibuprofeno = 20;

    /// <summary>Hoy en las pruebas: 19/12/2026.</summary>
    public static readonly DateOnly Hoy = new(2026, 12, 19);

    private int _siguienteReporte = 1;

    public List<VentaDto> Ventas { get; } = new();

    public Dictionary<int, string> Cuentas { get; } = new() { [Ana] = "ana", [Beto] = "beto" };

    public List<ReporteVentas> Reportes { get; } = new();

    /// <summary>Archivos existentes, por su ruta.</summary>
    public HashSet<string> Archivos { get; } = new();

    public List<string> Pasos { get; } = new();

    public List<ContenidoReporte> Escritos { get; } = new();

    public List<FiltroVentas> Filtros { get; } = new();

    public string Carpeta { get; set; } = "C:/Reportes/";

    public bool FallarAlRegistrar { get; set; }

    /// <summary>Archivo que otro programa tiene abierto.</summary>
    public string? ArchivoAbierto { get; set; }

    /// <summary>Se ejecuta en cada lectura de ventas, antes de responder.</summary>
    public Action<FiltroVentas>? AlConsultarVentas { get; set; }

    public ReportesServicio Servicio(ISesion? sesion = null) =>
        new(this, this, this, this, this, sesion ?? new SesionSimulada(), new RelojFijo(Hoy));

    /// <summary>Agrega una venta con esas líneas; su total es la suma.</summary>
    public VentaDto Vender(
        int usuario, DateTime fecha, params (int IdProducto, string Nombre, int Cantidad, decimal Precio)[] lineas)
    {
        var venta = new VentaDto
        {
            IdVenta = Ventas.Count + 1,
            FechaHora = fecha,
            IdUsuario = usuario,
            MontoTotal = lineas.Sum(linea => linea.Cantidad * linea.Precio),
            Detalle = lineas
                .Select(linea => new DetalleVentaDto
                {
                    IdProducto = linea.IdProducto,
                    NombreProducto = linea.Nombre,
                    Cantidad = linea.Cantidad,
                    Unidades = linea.Cantidad,
                    PrecioUnitario = linea.Precio,
                })
                .ToArray(),
        };
        Ventas.Add(venta);
        return venta;
    }

    /// <summary>Ana y Beto venden en diciembre; hay otra venta en noviembre.</summary>
    public EscenarioReportes ConVentas()
    {
        Vender(Ana, new DateTime(2026, 12, 1, 0, 0, 0), (Paracetamol, "Paracetamol", 4, 2.50m));
        Vender(Ana, new DateTime(2026, 12, 3, 9, 0, 0), (Paracetamol, "Paracetamol", 2, 2.50m), (Ibuprofeno, "Ibuprofeno", 1, 5m));
        Vender(Beto, new DateTime(2026, 12, 19, 23, 59, 59), (Ibuprofeno, "Ibuprofeno", 4, 5m));
        Vender(Beto, new DateTime(2026, 11, 30, 23, 59, 59), (Ibuprofeno, "Ibuprofeno", 10, 5m));
        return this;
    }

    IReadOnlyList<VentaDto> IVentas.ConsultarVentas(FiltroVentas filtro)
    {
        AlConsultarVentas?.Invoke(filtro);
        lock (Filtros)
        {
            Filtros.Add(filtro);
        }

        return Ventas
            .Where(venta => filtro.Desde is null || DateOnly.FromDateTime(venta.FechaHora) >= filtro.Desde)
            .Where(venta => filtro.Hasta is null || DateOnly.FromDateTime(venta.FechaHora) <= filtro.Hasta)
            .Where(venta => filtro.IdProducto is null || venta.Detalle.Any(l => l.IdProducto == filtro.IdProducto))
            .ToArray();
    }

    VentaDto? IVentas.ObtenerVenta(int idVenta) => Ventas.SingleOrDefault(venta => venta.IdVenta == idVenta);

    IReadOnlyList<MedicamentoConVentasDto> IVentas.MedicamentosConVentas() => Ventas
        .SelectMany(venta => venta.Detalle)
        .Select(linea => new MedicamentoConVentasDto(linea.IdProducto, linea.NombreProducto))
        .Distinct()
        .OrderBy(medicamento => medicamento.Nombre)
        .ToArray();

    IReadOnlyDictionary<int, string> IUsuarios.NombresDeUsuario(IReadOnlyCollection<int> ids) =>
        Cuentas.Where(cuenta => ids.Contains(cuenta.Key)).ToDictionary(cuenta => cuenta.Key, cuenta => cuenta.Value);

    IReadOnlyList<ReporteVentas> IReportesRepositorio.Consultar() =>
        Reportes.OrderByDescending(reporte => reporte.IdReporte).ToArray();

    ReporteVentas? IReportesRepositorio.Obtener(int idReporte) =>
        Reportes.SingleOrDefault(reporte => reporte.IdReporte == idReporte);

    int IReportesRepositorio.Crear(string tipo, string formato, int? idProducto, DatosReporte datos)
    {
        ExigirBase();
        Pasos.Add("registrar");
        Reportes.Add(new ReporteVentas(
            _siguienteReporte,
            tipo,
            formato,
            datos.FechaInicio,
            datos.FechaFin,
            datos.TotalRecaudado,
            datos.FechaGeneracion,
            datos.RutaArchivo,
            idProducto));
        return _siguienteReporte++;
    }

    string? IReportesRepositorio.Actualizar(int idReporte, DatosReporte datos)
    {
        ExigirBase();
        var indice = Reportes.FindIndex(reporte => reporte.IdReporte == idReporte);
        if (indice < 0)
        {
            return null;
        }

        Pasos.Add("actualizar");
        var anterior = Reportes[indice];
        Reportes[indice] = anterior with
        {
            FechaInicio = datos.FechaInicio,
            FechaFin = datos.FechaFin,
            TotalRecaudado = datos.TotalRecaudado,
            FechaGeneracion = datos.FechaGeneracion,
            RutaArchivo = datos.RutaArchivo,
        };
        return anterior.RutaArchivo;
    }

    bool IReportesRepositorio.Eliminar(int idReporte, Action<string> antesDeConfirmar)
    {
        ExigirBase();
        if (Reportes.SingleOrDefault(reporte => reporte.IdReporte == idReporte) is not { } reporte)
        {
            return false;
        }

        antesDeConfirmar(reporte.RutaArchivo);
        Reportes.Remove(reporte);
        return true;
    }

    // El nombre real lleva la hora; con el reloj fijo, dos reportes tendrían el mismo.
    string IArchivoReportes.RutaPara(string nombreArchivo) => $"{Carpeta}{Pasos.Count}-{nombreArchivo}";

    void IArchivoReportes.Guardar(string ruta, Action<Stream> escribir)
    {
        using var destino = new MemoryStream();
        escribir(destino);
        Pasos.Add("guardar");
        Assert.True(Archivos.Add(ruta), "El archivo ya existía.");
    }

    bool IArchivoReportes.Existe(string ruta) => Archivos.Contains(ruta);

    void IArchivoReportes.Eliminar(string ruta)
    {
        if (ruta == ArchivoAbierto)
        {
            throw new IOException("Archivo en uso.");
        }

        Pasos.Add("borrar");
        Archivos.Remove(ruta);
    }

    void IEscritorReporte.Escribir(ContenidoReporte contenido, Stream destino) => Escritos.Add(contenido);

    private void ExigirBase()
    {
        if (FallarAlRegistrar)
        {
            throw new InvalidOperationException("Falla simulada de la base de datos.");
        }
    }
}

/// <summary>Anota los archivos que se pidió abrir.</summary>
internal sealed class AperturaArchivosFalsa : IAperturaArchivos
{
    public bool HayPrograma { get; set; } = true;

    public List<string> Abiertos { get; } = new();

    public bool Abrir(string ruta)
    {
        Abiertos.Add(ruta);
        return HayPrograma;
    }
}
