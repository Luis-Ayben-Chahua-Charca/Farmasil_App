using FarmasilApp.Modelo.ALV;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.Configuracion;
using FarmasilApp.Modelo.COT;
using FarmasilApp.Modelo.REP;
using FarmasilApp.Pruebas.Configuracion;
using FarmasilApp.Pruebas.COT;
using FarmasilApp.Pruebas.REP;
using FarmasilApp.VistaModelo.COT;
using FarmasilApp.VistaModelo.REP;
using FarmasilApp.Modelo.DEV;
using FarmasilApp.Pruebas.ALV;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.PAG;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.REA;
using FarmasilApp.Modelo.RES;
using FarmasilApp.Modelo.USR;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.Pruebas.INV;
using FarmasilApp.Pruebas.PAG;
using FarmasilApp.Pruebas.PRV;
using FarmasilApp.Pruebas.REA;
using FarmasilApp.Pruebas.RES;
using FarmasilApp.Pruebas.USR;
using FarmasilApp.Pruebas.VEN;
using FarmasilApp.VistaModelo.ALV;
using FarmasilApp.VistaModelo.Comun;
using FarmasilApp.VistaModelo.Configuracion;
using FarmasilApp.VistaModelo.DEV;
using FarmasilApp.VistaModelo.INV;
using FarmasilApp.VistaModelo.LOT;
using FarmasilApp.VistaModelo.Principal;
using FarmasilApp.VistaModelo.PAG;
using FarmasilApp.VistaModelo.PRV;
using FarmasilApp.VistaModelo.REA;
using FarmasilApp.VistaModelo.RES;
using FarmasilApp.VistaModelo.USR;
using FarmasilApp.VistaModelo.VEN;
using Microsoft.Extensions.DependencyInjection;
using FarmasilApp.Modelo.DOC;
using FarmasilApp.Pruebas.DOC;
using FarmasilApp.VistaModelo.DOC;

namespace FarmasilApp.Pruebas.VistaModelo;

public class RegistroDependenciasPruebas
{
    private static ServiceProvider CrearProveedor()
    {
        var servicios = new ServiceCollection();
        servicios.AgregarModelo();
        servicios.AddSingleton<IProveedoresRepositorio, RepositorioDeProveedoresFalso>();
        servicios.AddSingleton<IUsuariosRepositorio, RepositorioDeUsuariosFalso>();
        servicios.AddSingleton<IAlertasRepositorio, AlertasRepositorioFalso>();
        servicios.AddSingleton<IAccionesTerapeuticasRepositorio>(new RepositorioDeAccionesFalso());
        servicios.AddSingleton<IInventarioRepositorio, RepositorioDeInventarioFalso>();
        servicios.AddSingleton<ILotesRepositorio, RepositorioLotesFalso>();
        servicios.AddSingleton<IDevolucionesRepositorio, RepositorioDevolucionesFalso>();
        servicios.AddSingleton<IVentasRepositorio, RepositorioVentasFalso>();
        servicios.AddSingleton<ILotes, LotesSimulado>();
        servicios.AddSingleton<IDevoluciones, DevolucionesSimulado>();
        servicios.AddSingleton<IReabastecimientoRepositorio, RepositorioReabastecimientoFalso>();
        servicios.AddSingleton<IUltimaGeneracion, UltimaGeneracionFalsa>();
        servicios.AddSingleton<ICotizacionesRepositorio, EscenarioCotizaciones>();
        servicios.AddSingleton<IArchivoCotizaciones, EscenarioCotizaciones>();
        servicios.AddSingleton<IReportesRepositorio, EscenarioReportes>();
        servicios.AddSingleton<IArchivoReportes, EscenarioReportes>();
        servicios.AddSingleton<IEscritorReporte, EscenarioReportes>();
        servicios.AddSingleton<FarmasilApp.Modelo.COT.IEscritorPedido, FarmasilApp.Pruebas.COT.EscenarioCotizaciones>();
        servicios.AddSingleton<IAperturaArchivos, AperturaArchivosFalsa>();

        // Repositorio falso del módulo DOC.
        servicios.AddSingleton<IComprobanteRepositorio, ComprobanteRepositorioFalso>();

        servicios.AddSingleton<IMetodosPagoRepositorio, RepositorioDeMetodosPagoFalso>();
        servicios.AddSingleton<IRestriccionesRepositorio, RepositorioDeRestriccionesFalso>();
        // La Vista registra el servicio real de mensajes al arrancar (App.xaml.cs); aquí basta uno de prueba.
        servicios.AddSingleton<IMensajeServicio, MensajeServicioFalso>();
        servicios.AddSingleton<IConfiguracionRepositorio, RepositorioDeConfiguracionFalso>();
        servicios.AddSingleton<IAspectoServicio, AspectoServicioFalso>();
        // La Vista registra el servicio real de PDF al arrancar (App.xaml.cs); aquí basta uno de prueba.
        servicios.AddSingleton<IPdfServicio, PdfServicioFalso>();
        servicios.AgregarVistaModelo();
        return servicios.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
    }

    [Fact]
    public void ElProveedorSeConstruyeConTodasLasDependenciasResueltas()
    {
        using var proveedor = CrearProveedor();

        Assert.NotNull(proveedor.GetRequiredService<MainViewModel>());
        Assert.NotNull(proveedor.GetRequiredService<ComprobantesViewModel>());
        Assert.NotNull(proveedor.GetRequiredService<INavegacionServicio>());
        Assert.NotNull(proveedor.GetRequiredService<InicioSesionViewModel>());
        Assert.NotNull(proveedor.GetRequiredService<AlertasViewModel>());
        Assert.NotNull(proveedor.GetRequiredService<InventarioViewModel>());
        Assert.NotNull(proveedor.GetRequiredService<LotesViewModel>());
        Assert.NotNull(proveedor.GetRequiredService<MetodosPagoViewModel>());
        Assert.NotNull(proveedor.GetRequiredService<RestriccionesViewModel>());
        Assert.NotNull(proveedor.GetRequiredService<ProveedoresViewModel>());
        Assert.NotNull(proveedor.GetRequiredService<DevolucionesViewModel>());
        Assert.NotNull(proveedor.GetRequiredService<UsuariosViewModel>());
        Assert.NotNull(proveedor.GetRequiredService<ReabastecimientoViewModel>());
        Assert.NotNull(proveedor.GetRequiredService<CotizacionesViewModel>());
        Assert.NotNull(proveedor.GetRequiredService<ReportesViewModel>());
        Assert.NotNull(proveedor.GetRequiredService<VentaViewModel>());
    }

    [Fact]
    public void CadaModuloNavegableSeRegistraUnaSolaVez()
    {
        using var proveedor = CrearProveedor();

        var modulos = proveedor.GetServices<ModuloMenu>().Select(modulo => modulo.Nombre).ToArray();

        Assert.Equal(
    new[]
    {
      "Ventas",
      "Notas de venta",
    "Inventario",
    "Lotes",
    "Alertas de vencimiento",
    "Métodos de pago",
    "Restricciones de venta",
    "Reportes de ventas",
    "Usuarios",
    "Proveedores",
    "Devoluciones a proveedores",
    "Reabastecimiento",
    "Cotizaciones",
    "Configuración"
    },
    modulos);
    }

    [Fact]
    [Trait("Decision", "DEC-105")]
    public void CadaModuloDelMenuSeIdentificaConElPrefijoDeSuModulo()
    {
        // Prefijos oficiales de la guía de nomenclatura, por pantalla que abre cada opción del menú.
        var equivalencias = new Dictionary<Type, string>
        {
            [typeof(VentaViewModel)] = "VEN",
            [typeof(ComprobantesViewModel)] = "DOC",
            [typeof(InventarioViewModel)] = "INV",
            [typeof(LotesViewModel)] = "LOT",
            [typeof(AlertasViewModel)] = "ALV",
            [typeof(MetodosPagoViewModel)] = "PAG",
            [typeof(RestriccionesViewModel)] = "RES",
            [typeof(ReportesViewModel)] = "REP",
            [typeof(UsuariosViewModel)] = "USR",
            [typeof(ProveedoresViewModel)] = "PRV",
            [typeof(DevolucionesViewModel)] = "DEV",
            [typeof(ReabastecimientoViewModel)] = "REA",
            [typeof(CotizacionesViewModel)] = "COT",
            [typeof(ConfiguracionViewModel)] = "CFG",
        };
        using var proveedor = CrearProveedor();

        var modulos = proveedor.GetServices<ModuloMenu>().ToArray();

        // Los trece módulos y Configuración, que es transversal (DEC-147) y la única al pie de la barra (DEC-149).
        Assert.Equal(14, modulos.Length);
        Assert.Equal(typeof(ConfiguracionViewModel), Assert.Single(modulos, modulo => modulo.AlPie).Pantalla);
        Assert.All(modulos, modulo =>
        {
            Assert.Matches("^[A-Z]{3}-MNU-MODULO$", modulo.AutomationId);
            Assert.True(equivalencias.TryGetValue(modulo.Pantalla, out var prefijo), modulo.Nombre);
            Assert.Equal($"{prefijo}-MNU-MODULO", modulo.AutomationId);
        });
        Assert.Equal(modulos.Length, modulos.Select(modulo => modulo.AutomationId).Distinct().Count());
    }

    [Fact]
    public void LaVentanaPrincipalArrancaEnElInicioDeSesion()
    {
        using var proveedor = CrearProveedor();

        var principal = proveedor.GetRequiredService<MainViewModel>();

        var inicio = Assert.IsType<InicioSesionViewModel>(principal.Navegacion.Actual);
        Assert.Equal("Mi Reumed", principal.Titulo);
        Assert.Equal("Mi Reumed", inicio.Titulo);
        Assert.False(principal.HaySesion);
    }

    [Fact]
    public void LaNavegacionEsUnaUnicaInstancia()
    {
        using var proveedor = CrearProveedor();

        var principal = proveedor.GetRequiredService<MainViewModel>();

        Assert.Same(proveedor.GetRequiredService<INavegacionServicio>(), principal.Navegacion);
    }

    [Fact]
    public void CadaPantallaSeCreaNuevaAlNavegar()
    {
        using var proveedor = CrearProveedor();

        var primera = proveedor.GetRequiredService<InicioSesionViewModel>();
        var segunda = proveedor.GetRequiredService<InicioSesionViewModel>();

        Assert.NotSame(primera, segunda);
    }

    internal sealed class RepositorioLotesFalso : ILotesRepositorio
    {
        public IReadOnlyList<RemesaConsulta> Consultar(
            int? idProducto,
            string? numeroLote,
            EstadoLote? estado)
            => Array.Empty<RemesaConsulta>();

        public RemesaConsulta? ObtenerPorId(int idLote)
            => null;

        public bool ExisteNumeroLote(
            int idProducto,
            string numeroLote,
            string? marca,
            int? excluirIdLote = null)
            => false;

        public IReadOnlyDictionary<int, IReadOnlyList<string>> MarcasPorMedicamento()
            => new Dictionary<int, IReadOnlyList<string>>();

        public PreciosRemesa? UltimosPrecios(int idProducto, TipoMedicamento tipo, string? marca)
            => null;

        public T EjecutarTransaccion<T>(Func<ILotesUnidadTrabajo, T> operacion)
            => throw new NotSupportedException();

        public bool TieneDetalleDevolucion(int idLote)
            => false;

        public int CantidadComprometidaPendiente(int idLote)
            => 0;

        public bool TieneDevolucionPendiente(int idLote)
            => false;

        public IReadOnlyList<MovimientoRemesa> Movimientos(int idLote)
            => Array.Empty<MovimientoRemesa>();
    }

    internal sealed class RepositorioDevolucionesFalso : IDevolucionesRepositorio
    {
        public IReadOnlyList<OrdenDevolucionRegistro> Consultar(int? idProveedor) =>
            Array.Empty<OrdenDevolucionRegistro>();

        public OrdenDevolucionRegistro? ObtenerPorId(int idDevolucion) => null;

        public T EjecutarTransaccion<T>(Func<IDevolucionesUnidadTrabajo, T> operacion) =>
            throw new NotSupportedException();
    }
}
