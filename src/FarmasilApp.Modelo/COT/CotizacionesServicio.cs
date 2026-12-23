using System.Globalization;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.REA;
using FarmasilApp.Modelo.Seguridad;

namespace FarmasilApp.Modelo.COT;

/// <summary>Formato del pedido a proveedores (DEC-142).</summary>
public enum FormatoPedido
{
    Csv,
    Pdf,
}

/// <summary>
/// Cotizaciones y comparación de precios de proveedores (ESP-0049 a ESP-0052). Solo las usa el Administrador (matriz
/// de permisos, módulo 13).
/// </summary>
/// <remarks>
/// Los medicamentos salen de <see cref="IInventario"/>, los proveedores de <see cref="IProveedores"/> y la lista por
/// reponer de <see cref="IReabastecimiento"/>: el módulo no lee tablas ajenas (DEC-055, DEC-091).
/// </remarks>
public sealed class CotizacionesServicio
{
    /// <summary>«Todos» en <c>COT-CMB-PROVEEDOR-EXPORTAR</c>; sin elegir es otro caso y se rechaza (DEC-142).</summary>
    public const int TodosLosProveedores = -1;

    private const decimal PrecioMaximo = 99_999_999.99m;

    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-ES");
    private static readonly StringComparer PorNombre = StringComparer.Create(Cultura, ignoreCase: true);

    private readonly ICotizacionesRepositorio _repositorio;
    private readonly IInventario _inventario;
    private readonly IProveedores _proveedores;
    private readonly IReabastecimiento _reabastecimiento;
    private readonly IArchivoCotizaciones _archivo;
    private readonly IEscritorPedido _escritor;
    private readonly ISesion _sesion;
    private readonly TimeProvider _reloj;

    public CotizacionesServicio(
        ICotizacionesRepositorio repositorio,
        IInventario inventario,
        IProveedores proveedores,
        IReabastecimiento reabastecimiento,
        IArchivoCotizaciones archivo,
        IEscritorPedido escritor,
        ISesion sesion,
        TimeProvider reloj)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        _inventario = inventario ?? throw new ArgumentNullException(nameof(inventario));
        _proveedores = proveedores ?? throw new ArgumentNullException(nameof(proveedores));
        _reabastecimiento = reabastecimiento ?? throw new ArgumentNullException(nameof(reabastecimiento));
        _archivo = archivo ?? throw new ArgumentNullException(nameof(archivo));
        _escritor = escritor ?? throw new ArgumentNullException(nameof(escritor));
        _sesion = sesion ?? throw new ArgumentNullException(nameof(sesion));
        _reloj = reloj ?? throw new ArgumentNullException(nameof(reloj));
    }

    public DateOnly Hoy => DateOnly.FromDateTime(_reloj.GetLocalNow().DateTime);

    /// <summary>Todos los medicamentos, por nombre: se puede cotizar también uno descontinuado.</summary>
    public IReadOnlyList<MedicamentoDto> Medicamentos()
    {
        _sesion.ExigirRol(Rol.Administrador);

        return _inventario.Medicamentos().OrderBy(medicamento => medicamento.Nombre, PorNombre).ToArray();
    }

    public IReadOnlyList<ProveedorDto> ProveedoresActivos()
    {
        _sesion.ExigirRol(Rol.Administrador);

        return _proveedores.ProveedoresActivos()
            .OrderBy(proveedor => proveedor.RazonSocial, PorNombre)
            .ToArray();
    }

    /// <summary>ESP-0050. Sin filtros devuelve todo el historial y toda la comparativa.</summary>
    public ConsultaCotizaciones Consultar(int? idProducto = null, string? busqueda = null)
    {
        _sesion.ExigirRol(Rol.Administrador);

        var texto = busqueda?.Trim() ?? string.Empty;
        var nombres = _inventario.Medicamentos().ToDictionary(m => m.IdProducto, m => m.Nombre);

        var cotizaciones = _repositorio.Consultar()
            .Where(c => idProducto is null || c.IdProducto == idProducto)
            .Where(c => Cultura.CompareInfo.IndexOf(
                nombres.GetValueOrDefault(c.IdProducto, string.Empty), texto, CompareOptions.IgnoreCase) >= 0)
            .ToArray();

        var proveedores = cotizaciones
            .Select(c => c.IdProveedor)
            .Distinct()
            .ToDictionary(id => id, id => _proveedores.ObtenerProveedor(id)?.RazonSocial ?? string.Empty);

        var historial = cotizaciones
            .Select(c => new CotizacionConsulta(
                c.IdCotizacion,
                c.IdProducto,
                c.IdProveedor,
                nombres.GetValueOrDefault(c.IdProducto, string.Empty),
                proveedores[c.IdProveedor],
                c.Precio,
                c.Fecha,
                c.Promocion))
            .OrderBy(c => c.NombreMedicamento, PorNombre)
            .ThenBy(c => c.NombreProveedor, PorNombre)
            .ThenByDescending(c => c.Fecha)
            .ThenByDescending(c => c.IdCotizacion)
            .ToArray();

        return new ConsultaCotizaciones(historial, Comparar(cotizaciones, nombres));
    }

    /// <summary>ESP-0049: cada registro es una fila nueva; nunca sobrescribe el historial.</summary>
    public void Registrar(int? idProducto, int? idProveedor, decimal? precio, DateOnly? fecha, string? promocion)
    {
        _sesion.ExigirRol(Rol.Administrador);

        if (idProducto is not > 0)
        {
            throw new ReglaDeNegocioException(MensajesCotizaciones.SeleccioneMedicamento);
        }

        if (idProveedor is not > 0)
        {
            throw new ReglaDeNegocioException(MensajesCotizaciones.SeleccioneProveedor);
        }

        var (valor, dia) = Validar(precio, fecha);

        if (_inventario.ObtenerMedicamento(idProducto.Value) is null)
        {
            throw new ReglaDeNegocioException(MensajesCotizaciones.MedicamentoInexistente);
        }

        if (_proveedores.ObtenerProveedor(idProveedor.Value) is not { Estado: EstadoRegistro.Activo })
        {
            throw new ReglaDeNegocioException(MensajesCotizaciones.ProveedorNoActivo);
        }

        var usuario = _sesion.UsuarioActual
            ?? throw new ReglaDeNegocioException(MensajesCotizaciones.AccesoDenegado);

        _repositorio.Crear(idProducto.Value, idProveedor.Value, valor, dia, Limpiar(promocion), usuario.IdUsuario);
    }

    /// <summary>ESP-0051: corrige precio, fecha y promoción; el medicamento y el proveedor no cambian.</summary>
    public void Actualizar(int idCotizacion, decimal? precio, DateOnly? fecha, string? promocion)
    {
        _sesion.ExigirRol(Rol.Administrador);
        ValidarSeleccion(idCotizacion);
        var (valor, dia) = Validar(precio, fecha);

        if (!_repositorio.Actualizar(idCotizacion, valor, dia, Limpiar(promocion)))
        {
            throw new ReglaDeNegocioException(MensajesCotizaciones.CotizacionInexistente);
        }
    }

    /// <summary>ESP-0052: baja física.</summary>
    public void Eliminar(int idCotizacion)
    {
        _sesion.ExigirRol(Rol.Administrador);
        ValidarSeleccion(idCotizacion);

        if (!_repositorio.Eliminar(idCotizacion))
        {
            throw new ReglaDeNegocioException(MensajesCotizaciones.CotizacionInexistente);
        }
    }

    /// <summary>
    /// ESP-0050: el pedido en CSV o PDF, con los medicamentos de la lista de reabastecimiento para los que se eligió
    /// proveedor, al precio vigente (DEC-142). No registra nada en la base.
    /// </summary>
    /// <param name="idProveedor">El de <c>COT-CMB-PROVEEDOR-EXPORTAR</c>, o <see cref="TodosLosProveedores"/>.</param>
    /// <param name="elegidos">Proveedor elegido en la comparativa para cada medicamento.</param>
    /// <returns>La ruta del archivo.</returns>
    public string Exportar(
        int? idProveedor, IReadOnlyDictionary<int, int> elegidos, FormatoPedido formato = FormatoPedido.Csv)
    {
        _sesion.ExigirRol(Rol.Administrador);
        ArgumentNullException.ThrowIfNull(elegidos);

        var todos = idProveedor == TodosLosProveedores;
        var proveedores = ProveedoresDelPedido(idProveedor);
        var precios = Vigentes(_repositorio.Consultar())
            .ToDictionary(c => (c.IdProducto, c.IdProveedor), c => c.Precio);
        var nombres = _inventario.Medicamentos().ToDictionary(m => m.IdProducto, m => m.Nombre);

        var items = new List<ItemExportado>();
        foreach (var item in _reabastecimiento.ListaReabastecimiento())
        {
            var elegido = elegidos.GetValueOrDefault(item.IdProducto);
            if (proveedores.TryGetValue(elegido, out var proveedor)
                && precios.TryGetValue((item.IdProducto, elegido), out var precio)
                && nombres.TryGetValue(item.IdProducto, out var medicamento))
            {
                items.Add(new ItemExportado(proveedor, medicamento, item.CantidadSugerida, precio));
            }
        }

        if (items.Count == 0)
        {
            throw new ReglaDeNegocioException(todos
                ? MensajesCotizaciones.SinItemsDeNingunProveedor
                : MensajesCotizaciones.SinItemsParaExportar);
        }

        var ordenados = items
            .OrderBy(item => item.Proveedor, PorNombre)
            .ThenBy(item => item.Medicamento, PorNombre)
            .ToArray();
        var destinatario = todos ? "todos-los-proveedores" : proveedores.Values.Single();

        if (formato == FormatoPedido.Csv)
        {
            return _archivo.Guardar(
                NombreArchivo(destinatario, "csv"), CsvCotizaciones.Generar(ordenados, conProveedor: todos));
        }

        var contenido = new ContenidoPedido(ordenados, todos, _reloj.GetLocalNow().DateTime);
        return _archivo.GuardarPdf(
            NombreArchivo(destinatario, "pdf"), destino => _escritor.Escribir(contenido, destino));
    }

    // Solo entran proveedores activos (DEC-121), tanto con «Todos» como con uno elegido.
    private IReadOnlyDictionary<int, string> ProveedoresDelPedido(int? idProveedor)
    {
        if (idProveedor == TodosLosProveedores)
        {
            return _proveedores.ProveedoresActivos().ToDictionary(p => p.IdProveedor, p => p.RazonSocial);
        }

        if (idProveedor is not > 0)
        {
            throw new ReglaDeNegocioException(MensajesCotizaciones.SeleccioneProveedorExportar);
        }

        if (_proveedores.ObtenerProveedor(idProveedor.Value) is not { Estado: EstadoRegistro.Activo } proveedor)
        {
            throw new ReglaDeNegocioException(MensajesCotizaciones.ProveedorNoActivo);
        }

        return new Dictionary<int, string> { [proveedor.IdProveedor] = proveedor.RazonSocial };
    }

    /// <summary>La cotización vigente de cada medicamento y proveedor: la de fecha más reciente y, si hay empate, la
    /// de mayor identificador (DEC-039).</summary>
    private static IEnumerable<CotizacionProveedor> Vigentes(IEnumerable<CotizacionProveedor> cotizaciones) =>
        cotizaciones
            .GroupBy(c => (c.IdProducto, c.IdProveedor))
            .Select(grupo => grupo.OrderByDescending(c => c.Fecha).ThenByDescending(c => c.IdCotizacion).First());

    // DEC-121: solo se comparan los proveedores activos; el estado del medicamento no filtra.
    private ComparativaPrecios Comparar(
        IReadOnlyList<CotizacionProveedor> cotizaciones,
        IReadOnlyDictionary<int, string> nombres)
    {
        var activos = _proveedores.ProveedoresActivos().ToDictionary(p => p.IdProveedor, p => p.RazonSocial);
        var vigentes = Vigentes(cotizaciones.Where(c => activos.ContainsKey(c.IdProveedor))).ToArray();

        var columnas = vigentes
            .Select(c => c.IdProveedor)
            .Distinct()
            .Select(id => new ProveedorComparado(id, activos[id]))
            .OrderBy(p => p.Nombre, PorNombre)
            .ToArray();

        var filas = vigentes
            .GroupBy(c => c.IdProducto)
            .Select(grupo =>
            {
                var precios = grupo.ToDictionary(c => c.IdProveedor, c => c.Precio);
                var minimo = precios.Values.Min();

                return new FilaComparada(
                    grupo.Key,
                    nombres.GetValueOrDefault(grupo.Key, string.Empty),
                    columnas
                        .Select(p => precios.TryGetValue(p.IdProveedor, out var precio)
                            ? new PrecioComparado(p.IdProveedor, precio, precio == minimo)
                            : new PrecioComparado(p.IdProveedor, null, false))
                        .ToArray(),
                    columnas.Where(p => precios.ContainsKey(p.IdProveedor)).ToArray(),
                    string.Join(", ", columnas
                        .Where(p => precios.TryGetValue(p.IdProveedor, out var precio) && precio == minimo)
                        .Select(p => p.Nombre)));
            })
            .OrderBy(fila => fila.NombreMedicamento, PorNombre)
            .ToArray();

        return new ComparativaPrecios(columnas, filas);
    }

    private (decimal Precio, DateOnly Fecha) Validar(decimal? precio, DateOnly? fecha)
    {
        if (precio is not { } valor || valor < 0 || valor > PrecioMaximo || decimal.Round(valor, 2) != valor)
        {
            throw new ReglaDeNegocioException(MensajesCotizaciones.PrecioInvalido);
        }

        if (fecha is not { } dia)
        {
            throw new ReglaDeNegocioException(MensajesCotizaciones.SeleccioneFecha);
        }

        if (dia > Hoy)
        {
            throw new ReglaDeNegocioException(MensajesCotizaciones.FechaFutura);
        }

        return (valor, dia);
    }

    private static void ValidarSeleccion(int idCotizacion)
    {
        if (idCotizacion <= 0)
        {
            throw new ReglaDeNegocioException(MensajesCotizaciones.SeleccioneCotizacion);
        }
    }

    private static string? Limpiar(string? promocion) =>
        string.IsNullOrWhiteSpace(promocion) ? null : promocion.Trim();

    private string NombreArchivo(string destinatario, string extension)
    {
        var invalidos = Path.GetInvalidFileNameChars();
        var nombre = new string(destinatario.Where(c => !invalidos.Contains(c)).ToArray()).Trim();
        var marca = _reloj.GetLocalNow().ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);

        return $"cotizacion-{nombre}-{marca}.{extension}";
    }
}
