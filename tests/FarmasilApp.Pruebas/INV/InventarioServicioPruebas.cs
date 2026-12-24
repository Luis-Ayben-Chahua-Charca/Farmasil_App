using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.Seguridad;

namespace FarmasilApp.Pruebas.INV;

public class InventarioServicioPruebas
{
    private static InventarioServicio Servicio(
        RepositorioDeInventarioFalso repositorio,
        Rol rol = Rol.Administrador) =>
        new(
            repositorio,
            new ProveedoresSimulado(),
            new SesionSimulada(rol));

    /// <summary>OBS-065: ESP-0006 exige una sesión; las consultas la admiten con los dos roles.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0006")]
    [Trait("Tecnica", "T-012")]
    public void LasConsultasExigenSesionYAdmitenLosDosRoles()
    {
        static Action[] Consultas(InventarioServicio servicio) =>
        [
            () => servicio.Consultar(null, null, null),
            () => servicio.ObtenerProveedores(),
            () => servicio.ObtenerProveedoresActivos(),
            () => servicio.ObtenerAccionesTerapeuticas(),
            () => servicio.CodigosDe(1),
        ];

        var sinSesion = new InventarioServicio(
            new RepositorioDeInventarioFalso(), new ProveedoresSimulado(), new SinSesion());

        Assert.All(Consultas(sinSesion), consulta => Assert.Throws<AccesoDenegadoException>(consulta));
        Assert.All(
            new[] { Rol.Administrador, Rol.Tecnico }.SelectMany(rol => Consultas(Servicio(new RepositorioDeInventarioFalso(), rol))),
            consulta => Assert.Null(Record.Exception(consulta)));
    }

    private sealed class SinSesion : ISesion
    {
        public SesionUsuario UsuarioActual => throw new AccesoDenegadoException(MensajesSesion.SinSesion);

        public void ExigirRol(Rol rol) => _ = UsuarioActual;
    }

    [Fact]
    [Trait("Especificacion", "ESP-0006")]
    [Trait("Tecnica", "T-002")]
    public void LosProveedoresDelFiltroSeMuestranPorRazonSocial()
    {
        var repositorio = new RepositorioDeInventarioFalso();
        repositorio.IdsDeProveedor.AddRange(new[] { 1, 2, 3 });

        var proveedores =
            Servicio(repositorio).ObtenerProveedores();

        Assert.Equal(
            new[]
            {
                "Drogueria Andina SAC",
                "Distribuidora Salud Sur SAC",
                "Laboratorios del Pacifico SAC"
            },
            proveedores.Select(p => p.Nombre));

        Assert.Equal(
            new int?[] { 1, 2, 3 },
            proveedores.Select(p => p.IdProveedor));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0006")]
    [Trait("Tecnica", "T-001")]
    public void UnProveedorInactivoConProductosTambienSeMuestraConSuNombre()
    {
        var repositorio = new RepositorioDeInventarioFalso();
        repositorio.IdsDeProveedor.Add(4);

        var proveedor =
            Assert.Single(
                Servicio(repositorio)
                    .ObtenerProveedores());

        Assert.Equal(
            "Proveedor Inactivo SAC",
            proveedor.Nombre);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0006")]
    [Trait("Tecnica", "T-001")]
    public void UnProveedorQueIProveedoresNoConoceSeMuestraPorSuIdentificador()
    {
        var repositorio = new RepositorioDeInventarioFalso();
        repositorio.IdsDeProveedor.Add(99);

        var proveedor =
            Assert.Single(
                Servicio(repositorio)
                    .ObtenerProveedores());

        Assert.Equal(99, proveedor.IdProveedor);
        Assert.Equal(
            "Proveedor 99",
            proveedor.Nombre);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0006")]
    [Trait("Tecnica", "T-001")]
    public void SinProductosNoHayProveedoresQueFiltrar()
    {
        Assert.Empty(
            Servicio(
                new RepositorioDeInventarioFalso())
            .ObtenerProveedores());
    }

    [Fact]
    [Trait("Especificacion", "ESP-0006")]
    [Trait("Tecnica", "T-001")]
    public void TodosNoFiltraPorProveedor()
    {
        Assert.Null(
            ProveedorFiltro.Todos.IdProveedor);

        Assert.Equal(
            "Todos",
            ProveedorFiltro.Todos.Nombre);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0006")]
    [Trait("Tecnica", "T-002")]
    public void ElRepositorioLosProveedoresYLaSesionSonObligatorios()
    {
        Assert.Throws<ArgumentNullException>(
            () => new InventarioServicio(
                null!,
                new ProveedoresSimulado(),
                new SesionSimulada()));

        Assert.Throws<ArgumentNullException>(
            () => new InventarioServicio(
                new RepositorioDeInventarioFalso(),
                null!,
                new SesionSimulada()));

        Assert.Throws<ArgumentNullException>(
            () => new InventarioServicio(
                new RepositorioDeInventarioFalso(),
                new ProveedoresSimulado(),
                null!));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0005")]
    [Trait("Tecnica", "T-002")]
    public void CrearNormalizaLosDatosAntesDePersistir()
    {
        var repositorio =
            new RepositorioDeInventarioFalso();

        var servicio = Servicio(repositorio);

        servicio.Crear(
            "  Paracetamol 500 mg  ",
            [3, 5, 3],
            1,
            10);

        var producto =
            Assert.IsType<ProductoEscritura>(
                repositorio.UltimoProductoCreado);

        Assert.Equal(
            "Paracetamol 500 mg",
            producto.Nombre);

        // Sin repetir (DEC-136).
        Assert.Equal(
            [3, 5],
            producto.IdsAcciones);

        Assert.Equal(
            1,
            producto.IdProveedor);

        Assert.Equal(
            10,
            producto.StockMinimo);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0005")]
    [Trait("Tecnica", "T-004")]
    public void CrearDevuelveElIdentificadorGeneradoPorPersistencia()
    {
        var repositorio =
            new RepositorioDeInventarioFalso
            {
                IdProductoCreado = 88
            };

        var id = Servicio(repositorio)
            .Crear(
                "Paracetamol",
                [1],
                1,
                10);

        Assert.Equal(88, id);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0005")]
    [Trait("Tecnica", "T-001")]
    public void CrearRechazaNombreVacio()
    {
        var excepcion =
            Assert.Throws<ReglaDeNegocioException>(
                () => Servicio(
                        new RepositorioDeInventarioFalso())
                    .Crear(
                        "   ",
                        [1],
                        1,
                        10));

        Assert.Contains(
            "nombre",
            excepcion.Message,
            StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>DEC-136: un producto tiene al menos una acción terapéutica.</summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [Trait("Especificacion", "ESP-0005")]
    [Trait("Especificacion", "ESP-0007")]
    [Trait("Tecnica", "T-001")]
    public void GuardarSinAccionesSeRechaza(bool nulas)
    {
        var repositorio = new RepositorioDeInventarioFalso();
        int[]? acciones = nulas ? null : [];

        var alCrear = Assert.Throws<ReglaDeNegocioException>(
            () => Servicio(repositorio).Crear("Paracetamol", acciones, 1, 10));
        var alActualizar = Assert.Throws<ReglaDeNegocioException>(
            () => Servicio(repositorio).Actualizar(1, "Paracetamol", acciones, 1, 10));

        Assert.Equal(MensajesAccionesTerapeuticas.SinAcciones, alCrear.Message);
        Assert.Equal(MensajesAccionesTerapeuticas.SinAcciones, alActualizar.Message);
        Assert.Null(repositorio.UltimoProductoCreado);
        Assert.Null(repositorio.UltimaActualizacion);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0005")]
    [Trait("Tecnica", "T-001")]
    public void CrearRechazaStockMinimoNegativo()
    {
        Assert.Throws<ReglaDeNegocioException>(
            () => Servicio(
                    new RepositorioDeInventarioFalso())
                .Crear(
                    "Paracetamol",
                    [1],
                    1,
                    -1));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0005")]
    [Trait("Tecnica", "T-001")]
    public void CrearRechazaProveedorInactivo()
    {
        Assert.Throws<ReglaDeNegocioException>(
            () => Servicio(
                    new RepositorioDeInventarioFalso())
                .Crear(
                    "Paracetamol",
                    [1],
                    4,
                    10));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0007")]
    [Trait("Tecnica", "T-002")]
    public void ActualizarConservaElIdentificadorYEnviaLosNuevosDatos()
    {
        var repositorio =
            new RepositorioDeInventarioFalso();

        Servicio(repositorio)
            .Actualizar(
                7,
                "  Omeprazol 40 mg ",
                [2],
                2,
                12);

        Assert.NotNull(
            repositorio.UltimaActualizacion);

        var actualizacion =
            repositorio.UltimaActualizacion.Value;

        Assert.Equal(
            7,
            actualizacion.IdProducto);

        Assert.Equal(
            "Omeprazol 40 mg",
            actualizacion.Producto.Nombre);

        Assert.Equal(
            [2],
            actualizacion.Producto.IdsAcciones);

        Assert.Equal(
            2,
            actualizacion.Producto.IdProveedor);

        Assert.Equal(
            12,
            actualizacion.Producto.StockMinimo);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0008")]
    [Trait("Tecnica", "T-002")]
    [InlineData(ResultadoBajaProducto.Eliminado)]
    [InlineData(ResultadoBajaProducto.Descontinuado)]
    [Trait("Tecnica", "T-001")]
    [Trait("Tecnica", "T-003")]
    public void DarDeBajaDelegaLaBajaCondicionalAlRepositorio(ResultadoBajaProducto esperado)
    {
        var repositorio = new RepositorioDeInventarioFalso { ResultadoBajaADevolver = esperado };

        var resultado = Servicio(repositorio).DarDeBaja(3);

        Assert.Equal(3, repositorio.UltimaBaja);
        Assert.Equal(esperado, resultado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0005")]
    [Trait("Tecnica", "T-012")]
    public void TecnicoNoPuedeCrearProductos()
    {
        var repositorio = new RepositorioDeInventarioFalso();

        Assert.Throws<AccesoDenegadoException>(
            () => Servicio(
                    repositorio,
                    Rol.Tecnico)
                .Crear(
                    "Paracetamol",
                    [1],
                    1,
                    10));
        Assert.Null(repositorio.UltimoProductoCreado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0007")]
    [Trait("Tecnica", "T-012")]
    public void TecnicoNoPuedeActualizarProductos()
    {
        var repositorio = new RepositorioDeInventarioFalso();

        Assert.Throws<AccesoDenegadoException>(
            () => Servicio(
                    repositorio,
                    Rol.Tecnico)
                .Actualizar(
                    1,
                    "Paracetamol",
                    [1],
                    1,
                    10));
        Assert.Null(repositorio.UltimaActualizacion);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0008")]
    [Trait("Tecnica", "T-012")]
    public void TecnicoNoPuedeDarDeBajaProductos()
    {
        var repositorio = new RepositorioDeInventarioFalso();

        Assert.Throws<AccesoDenegadoException>(
            () => Servicio(
                    repositorio,
                    Rol.Tecnico)
                .DarDeBaja(1));
        Assert.Null(repositorio.UltimaBaja);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0006")]
    [Trait("Tecnica", "T-001")]
    [InlineData("15", null, null, "15", null, null)]
    [InlineData("99999", null, null, "99999", null, null)]
    [InlineData("  para  ", null, null, "para", null, null)]
    [InlineData(null, 2, null, null, 2, null)]
    [InlineData(null, null, 4, null, null, 4)]
    [InlineData("  ibu  ", 1, 3, "ibu", 1, 3)]
    [InlineData("  \t ", null, null, null, null, null)]
    [InlineData(null, null, null, null, null, null)]
    public void ConsultarParticionesDeCriteriosNormalizaYDelegaAlRepositorio(
    string? busquedaEntrada,
    int? proveedorEntrada,
    int? accionEntrada,
    string? busquedaEsperada,
    int? proveedorEsperado,
    int? accionEsperada)
    {
        var repositorio = new RepositorioDeInventarioFalso();

        var resultado = Servicio(repositorio)
            .Consultar(
                busquedaEntrada,
                proveedorEntrada,
                accionEntrada);

        Assert.NotNull(resultado);
        Assert.NotNull(repositorio.UltimaConsulta);

        var consulta = repositorio.UltimaConsulta.Value;
        Assert.Equal(busquedaEsperada, consulta.Busqueda);
        Assert.Equal(proveedorEsperado, consulta.IdProveedor);
        Assert.Equal(accionEsperada, consulta.IdAccion);
    }

    [Fact]
    [Trait("Especificacion", "RNF-0006")]
    [Trait("Tecnica", "T-012")]
    public void SesionTecnicoPermiteConsultar() =>
        Assert.NotNull(Servicio(new RepositorioDeInventarioFalso(), Rol.Tecnico).Consultar(null, null, null));
}
