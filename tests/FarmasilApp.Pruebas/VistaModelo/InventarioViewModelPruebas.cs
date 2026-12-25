using System.Collections.Specialized;
using System.Globalization;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Pruebas.INV;
using FarmasilApp.VistaModelo.INV;

namespace FarmasilApp.Pruebas.VistaModelo;

public class InventarioViewModelPruebas
{
    /// <summary>OBS-066: si la pantalla se abrió sin base, «Buscar» recarga también las listas cuando la base vuelve.</summary>
    [Fact]
    [Trait("Especificacion", "RNF-0009")]
    [Trait("Tecnica", "T-002")]
    public async Task BuscarRecargaLasListasSiFallaronAlAbrir()
    {
        var repositorio = new RepositorioDeInventarioFalso { FallaAlObtenerProveedores = true };
        repositorio.IdsDeProveedor.Add(1);
        var vistaModelo = Crear(repositorio);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        Assert.Empty(vistaModelo.ProveedoresActivos);

        await vistaModelo.BuscarCommand.ExecuteAsync();
        Assert.StartsWith("No se pudieron cargar los filtros del inventario.", vistaModelo.Mensaje);

        repositorio.FallaAlObtenerProveedores = false;
        await vistaModelo.BuscarCommand.ExecuteAsync();

        Assert.Equal(3, vistaModelo.ProveedoresActivos.Count);
        Assert.Equal(2, vistaModelo.Proveedores.Count);
        Assert.DoesNotContain("No se pudieron", vistaModelo.Mensaje);
    }

    private static InventarioViewModel Crear(
        RepositorioDeInventarioFalso repositorio,
        Rol rol = Rol.Administrador,
        RepositorioDeAccionesFalso? acciones = null)
    {
        var sesion = new SesionSimulada(rol);

        return new InventarioViewModel(
            new InventarioServicio(
                repositorio,
                new ProveedoresSimulado(),
                sesion),
            new AccionesTerapeuticasServicio(acciones ?? new RepositorioDeAccionesFalso("Prueba"), sesion),
            new MensajeServicioFalso(),
            sesion);
    }

    private static (
        InventarioViewModel VistaModelo,
        MensajeServicioFalso Mensajes)
        CrearConMensajes(
            RepositorioDeInventarioFalso repositorio,
            Rol rol = Rol.Administrador,
            RepositorioDeAccionesFalso? acciones = null)
    {
        var sesion = new SesionSimulada(rol);
        var mensajes = new MensajeServicioFalso();

        var vistaModelo = new InventarioViewModel(
            new InventarioServicio(
                repositorio,
                new ProveedoresSimulado(),
                sesion),
            new AccionesTerapeuticasServicio(acciones ?? new RepositorioDeAccionesFalso("Prueba"), sesion),
            mensajes,
            sesion);

        return (vistaModelo, mensajes);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0006")]
    [Trait("Tecnica", "T-002")]
    public async Task InicializarCargaElFiltroDeProveedorPorRazonSocial()
    {
        var repositorio = new RepositorioDeInventarioFalso();
        repositorio.IdsDeProveedor.AddRange(new[] { 1, 3 });

        var vistaModelo = Crear(repositorio);

        await vistaModelo.InicializarCommand.ExecuteAsync();

        Assert.Equal(
            new[]
            {
                "Todos",
                "Drogueria Andina SAC",
                "Laboratorios del Pacifico SAC"
            },
            vistaModelo.Proveedores.Select(p => p.Nombre));

        Assert.Same(
            ProveedorFiltro.Todos,
            vistaModelo.ProveedorSeleccionado);
    }

    /// <summary>
    /// AUD-PAN-012: la ficha de un producto de un proveedor dado de baja muestra el proveedor, y deja de ofrecerlo al
    /// quitar la selección.
    /// </summary>
    [Fact]
    [Trait("Especificacion", "ESP-0006")]
    [Trait("Tecnica", "T-002")]
    public async Task LaFichaMuestraElProveedorDadoDeBajaDelProducto()
    {
        var repositorio = new RepositorioDeInventarioFalso();
        repositorio.IdsDeProveedor.AddRange(new[] { 1, 4 });
        var vistaModelo = Crear(repositorio);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        Assert.DoesNotContain(vistaModelo.ProveedoresActivos, p => p.IdProveedor == 4);

        vistaModelo.ProductoSeleccionado = new ProductoInventario
        {
            IdProducto = 9,
            Nombre = "Producto de un proveedor dado de baja",
            AccionesTerapeuticas = [Accion(1, "Prueba")],
            EstadoProducto = "Disponible",
            IdProveedor = 4,
            StockMinimo = 2,
            StockFisico = 0
        };

        Assert.Equal("Proveedor Inactivo SAC", vistaModelo.ProveedorFicha?.RazonSocial);
        Assert.Contains(vistaModelo.ProveedorFicha, vistaModelo.ProveedoresActivos);

        vistaModelo.ProductoSeleccionado = null;

        Assert.Null(vistaModelo.ProveedorFicha);
        Assert.DoesNotContain(vistaModelo.ProveedoresActivos, p => p.IdProveedor == 4);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0006")]
    [Trait("Tecnica", "T-001")]
    public async Task ConTodosSeleccionadoLaConsultaNoFiltraPorProveedor()
    {
        var repositorio = new RepositorioDeInventarioFalso();
        repositorio.IdsDeProveedor.Add(1);

        var vistaModelo = Crear(repositorio);

        await vistaModelo.InicializarCommand.ExecuteAsync();

        Assert.Null(
            repositorio.UltimaConsulta?.IdProveedor);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0006")]
    [Trait("Tecnica", "T-001")]
    public async Task AlElegirUnProveedorLaConsultaFiltraPorSuIdentificador()
    {
        var repositorio = new RepositorioDeInventarioFalso();
        repositorio.IdsDeProveedor.AddRange(new[] { 1, 3 });

        var vistaModelo = Crear(repositorio);

        await vistaModelo.InicializarCommand.ExecuteAsync();

        vistaModelo.ProveedorSeleccionado =
            vistaModelo.Proveedores.Single(
                p => p.IdProveedor == 3);

        await vistaModelo.BuscarCommand.ExecuteAsync();

        Assert.Equal(
            3,
            repositorio.UltimaConsulta?.IdProveedor);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0006")]
    [Trait("Tecnica", "T-001")]
    public async Task SiLaListaDeProveedoresSePierdeLaConsultaNoFiltra()
    {
        // Al vaciarse la lista, el ComboBox deja la selección en nulo.
        var repositorio = new RepositorioDeInventarioFalso();

        var vistaModelo = Crear(repositorio);

        await vistaModelo.InicializarCommand.ExecuteAsync();

        vistaModelo.ProveedorSeleccionado = null;

        await vistaModelo.BuscarCommand.ExecuteAsync();

        Assert.Null(
            repositorio.UltimaConsulta?.IdProveedor);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0006")]
    [Trait("Tecnica", "T-002")]
    public async Task SiFallaLaCargaDeProveedoresQuedaSoloTodosYSeAvisa()
    {
        var repositorio =
            new RepositorioDeInventarioFalso
            {
                FallaAlObtenerProveedores = true
            };

        var vistaModelo = Crear(repositorio);

        await vistaModelo.InicializarCommand.ExecuteAsync();

        Assert.Equal(
            new[] { "Todos" },
            vistaModelo.Proveedores.Select(p => p.Nombre));

        Assert.StartsWith(
            "No se pudieron cargar los filtros del inventario.",
            vistaModelo.Mensaje);
    }

    /// <summary>OBS-003: guardar recarga los combos de filtro y la consulta conserva lo que se estaba filtrando.</summary>
    [Theory]
    [Trait("Especificacion", "ESP-0006")]
    [Trait("Tecnica", "T-002")]
    [InlineData("crear")]
    [InlineData("actualizar")]
    [InlineData("baja")]
    public async Task TrasGuardarSeConservanLaBusquedaYLosFiltros(string operacion)
    {
        var repositorio = new RepositorioDeInventarioFalso();
        repositorio.IdsDeProveedor.AddRange(new[] { 1, 3 });
        repositorio.Acciones.AddRange([Accion(1, "Analgésico"), Accion(2, "Antibiótico")]);
        var vistaModelo = Crear(repositorio);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        VaciarSeleccionAlRecargar(vistaModelo);
        vistaModelo.Busqueda = "para";
        vistaModelo.ProveedorSeleccionado = vistaModelo.Proveedores.Single(p => p.IdProveedor == 3);
        vistaModelo.AccionTerapeuticaSeleccionada = vistaModelo.AccionesTerapeuticas.Single(a => a.IdAccion == 2);

        await Guardar(vistaModelo, operacion);

        Assert.Equal("para", vistaModelo.Busqueda);
        Assert.Equal(3, vistaModelo.ProveedorSeleccionado?.IdProveedor);
        Assert.Contains(vistaModelo.ProveedorSeleccionado, vistaModelo.Proveedores);
        Assert.Equal("Antibiótico", vistaModelo.AccionTerapeuticaSeleccionada?.Nombre);
        Assert.Equal(("para", 3, 2), repositorio.UltimaConsulta);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0006")]
    [Trait("Tecnica", "T-002")]
    public async Task SiElValorFiltradoDejaDeExistirElFiltroVuelveATodos()
    {
        var repositorio = new RepositorioDeInventarioFalso();
        repositorio.IdsDeProveedor.AddRange(new[] { 1, 3 });
        repositorio.Acciones.Add(Accion(2, "Antibiótico"));
        var vistaModelo = Crear(repositorio);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        VaciarSeleccionAlRecargar(vistaModelo);
        vistaModelo.ProveedorSeleccionado = vistaModelo.Proveedores.Single(p => p.IdProveedor == 3);
        vistaModelo.AccionTerapeuticaSeleccionada = vistaModelo.AccionesTerapeuticas.Single(a => a.IdAccion == 2);
        repositorio.IdsDeProveedor.Remove(3);
        repositorio.Acciones.Clear();

        await Guardar(vistaModelo, "baja");

        Assert.Same(ProveedorFiltro.Todos, vistaModelo.ProveedorSeleccionado);
        Assert.Equal("Todos", vistaModelo.AccionTerapeuticaSeleccionada?.Nombre);
    }

    /// <summary>Imita al ComboBox y al DataGrid de WPF, que pierden su selección cuando se vacía la lista enlazada.</summary>
    private static void VaciarSeleccionAlRecargar(InventarioViewModel vistaModelo)
    {
        vistaModelo.Proveedores.CollectionChanged += (_, e) =>
        {
            if (e.Action == NotifyCollectionChangedAction.Reset)
            {
                vistaModelo.ProveedorSeleccionado = null;
            }
        };
        vistaModelo.AccionesTerapeuticas.CollectionChanged += (_, e) =>
        {
            if (e.Action == NotifyCollectionChangedAction.Reset)
            {
                vistaModelo.AccionTerapeuticaSeleccionada = null;
            }
        };
        vistaModelo.Productos.CollectionChanged += (_, e) =>
        {
            if (e.Action == NotifyCollectionChangedAction.Reset)
            {
                vistaModelo.ProductoSeleccionado = null;
            }
        };
    }

    private static async Task Guardar(InventarioViewModel vistaModelo, string operacion)
    {
        if (operacion != "crear")
        {
            vistaModelo.ProductoSeleccionado = new ProductoInventario
            {
                IdProducto = 8,
                Nombre = "Producto de prueba",
                AccionesTerapeuticas = [Accion(1, "Prueba")],
                EstadoProducto = "Disponible",
                IdProveedor = 1,
                StockMinimo = 2,
                StockFisico = 0
            };
        }

        switch (operacion)
        {
            case "crear":
                vistaModelo.NombreProducto = "Producto de prueba";
                vistaModelo.AccionesFicha[0].Marcada = true;
                vistaModelo.ProveedorFicha = vistaModelo.ProveedoresActivos.First();
                vistaModelo.StockMinimoTexto = "2";
                await vistaModelo.CrearCommand.ExecuteAsync();
                break;
            case "actualizar":
                vistaModelo.ActualizarCommand.Execute(null);
                await vistaModelo.ConfirmarActualizacionCommand.ExecuteAsync();
                break;
            default:
                await vistaModelo.EliminarCommand.ExecuteAsync();
                break;
        }
    }

    [Fact]
    [Trait("Especificacion", "ESP-0008")]
    [Trait("Tecnica", "T-003")]
    public async Task ConfirmacionNegativaNoDaDeBajaElProducto()
    {
        var repositorio = new RepositorioDeInventarioFalso();

        var (vistaModelo, mensajes) =
            CrearConMensajes(repositorio);

        mensajes.RespuestaConfirmacion = false;

        vistaModelo.ProductoSeleccionado =
            new ProductoInventario
            {
                IdProducto = 8,
                Nombre = "Producto de prueba",
                AccionesTerapeuticas = [Accion(1, "Prueba")],
                EstadoProducto = "Disponible",
                IdProveedor = 1,
                StockMinimo = 2,
                StockFisico = 0
            };

        await vistaModelo.EliminarCommand.ExecuteAsync();

        Assert.Null(
            repositorio.UltimaBaja);

        var confirmacion =
            Assert.Single(mensajes.Confirmaciones);

        Assert.Equal(
            "INV",
            confirmacion.Modulo);

        Assert.Equal(
            "¿Está seguro de dar de baja este producto?",
            confirmacion.Mensaje);

        Assert.Empty(
            mensajes.Exitos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0008")]
    [Trait("Tecnica", "T-002")]
    public async Task ConfirmacionPositivaDaDeBajaElProducto()
    {
        var repositorio =
            new RepositorioDeInventarioFalso
            {
                ResultadoBajaADevolver =
                    ResultadoBajaProducto.Descontinuado
            };

        var (vistaModelo, mensajes) =
            CrearConMensajes(repositorio);

        mensajes.RespuestaConfirmacion = true;

        vistaModelo.ProductoSeleccionado =
            new ProductoInventario
            {
                IdProducto = 3,
                Nombre = "Amoxicilina 500 mg",
                AccionesTerapeuticas = [Accion(1, "Prueba")],
                EstadoProducto = "Disponible",
                IdProveedor = 1,
                StockMinimo = 5,
                StockFisico = 12
            };

        await vistaModelo.EliminarCommand.ExecuteAsync();

        Assert.Equal(
            3,
            repositorio.UltimaBaja);

        var exito =
            Assert.Single(mensajes.Exitos);

        Assert.Equal(
            "Inventario",
            exito.Titulo);

        Assert.Equal(
            "Producto dado de baja correctamente",
            exito.Mensaje);
    }

    [Fact]
    [Trait("Especificacion", "RNF-0006")]
    [Trait("Tecnica", "T-016")]
    public void TecnicaTieneLasOperacionesDeEscrituraDeshabilitadas()
    {
        var repositorio = new RepositorioDeInventarioFalso();

        var vistaModelo =
            Crear(repositorio, Rol.Tecnico);

        vistaModelo.ProductoSeleccionado =
            new ProductoInventario
            {
                IdProducto = 1,
                Nombre = "Producto",
                AccionesTerapeuticas = [Accion(1, "Prueba")],
                EstadoProducto = "Disponible",
                IdProveedor = 1,
                StockMinimo = 1,
                StockFisico = 0
            };

        Assert.False(
            vistaModelo.CrearCommand.CanExecute(null));

        Assert.False(
            vistaModelo.ActualizarCommand.CanExecute(null));

        Assert.False(
            vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));

        Assert.False(
            vistaModelo.EliminarCommand.CanExecute(null));

        Assert.Equal(
            "Solo disponible para el Administrador.",
            vistaModelo.MotivoAccionesAdministrador);
    }

    // =============================
    // Estados de la ficha (DEC-098, #213)
    // =============================

    /// <summary>HAL-004: con un producto seleccionado no se crea otro a partir de la ficha.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0006")]
    [Trait("Tecnica", "T-016")]
    public void ConUnProductoSeleccionadoNoSePuedeCrearYLaFichaEsDeSoloLectura()
    {
        var vistaModelo = Crear(new RepositorioDeInventarioFalso());

        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);

        vistaModelo.ProductoSeleccionado = ProductoDePrueba();

        Assert.False(vistaModelo.CrearCommand.CanExecute(null));
        Assert.True(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.False(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.True(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.False(vistaModelo.Ficha.Editable);
    }

    /// <summary>HAL-019: la ficha muestra el código visible del producto, no su identificador interno (DEC-048).</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0006")]
    [Trait("Tecnica", "T-002")]
    public void LaFichaMuestraElCodigoDelProductoYEnBlancoNoMuestraNinguno()
    {
        var vistaModelo = Crear(new RepositorioDeInventarioFalso());
        var notificadas = new List<string?>();
        vistaModelo.PropertyChanged += (_, e) => notificadas.Add(e.PropertyName);

        Assert.Null(vistaModelo.CodigoProductoFicha);

        vistaModelo.ProductoSeleccionado = ProductoDePrueba();

        Assert.Equal("PROD-00001", vistaModelo.CodigoProductoFicha);
        Assert.Contains(nameof(vistaModelo.CodigoProductoFicha), notificadas);

        vistaModelo.ProductoSeleccionado = null;

        Assert.Null(vistaModelo.CodigoProductoFicha);
    }

    /// <summary>HAL-020: durante la edición solo queda habilitado «Guardar cambios» (DEC-046).</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0007")]
    [Trait("Tecnica", "T-016")]
    public void AlPulsarActualizarSoloQuedaHabilitadoGuardarCambios()
    {
        var vistaModelo = Crear(new RepositorioDeInventarioFalso());
        vistaModelo.ProductoSeleccionado = ProductoDePrueba();

        vistaModelo.ActualizarCommand.Execute(null);

        Assert.True(vistaModelo.EnEdicion);
        Assert.False(vistaModelo.CrearCommand.CanExecute(null));
        Assert.False(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.True(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.False(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);
    }

    /// <summary>HAL-031: para la Técnica la ficha es siempre de solo lectura, con o sin selección.</summary>
    [Fact]
    [Trait("Especificacion", "RNF-0006")]
    [Trait("Tecnica", "T-012")]
    public void ParaLaTecnicaLaFichaEsSiempreDeSoloLectura()
    {
        var vistaModelo = Crear(new RepositorioDeInventarioFalso(), Rol.Tecnico);

        Assert.False(vistaModelo.Ficha.Editable);

        vistaModelo.ProductoSeleccionado = ProductoDePrueba();
        vistaModelo.ActualizarCommand.Execute(null);

        Assert.False(vistaModelo.EnEdicion);
        Assert.False(vistaModelo.Ficha.Editable);
    }

    // =============================
    // «Limpiar» (DEC-097, OBS-004)
    // =============================

    [Fact]
    [Trait("Especificacion", "ESP-0005")]
    [Trait("Tecnica", "T-016")]
    public void LimpiarQuitaLaSeleccionYVuelveALaFichaEnBlanco()
    {
        var vistaModelo = Crear(new RepositorioDeInventarioFalso());
        vistaModelo.ProductoSeleccionado = ProductoDePrueba();

        vistaModelo.LimpiarCommand.Execute(null);

        Assert.Null(vistaModelo.ProductoSeleccionado);
        Assert.Null(vistaModelo.CodigoProductoFicha);
        Assert.Equal(string.Empty, vistaModelo.NombreProducto);
        Assert.DoesNotContain(vistaModelo.AccionesFicha, accion => accion.Marcada);
        Assert.Equal(string.Empty, vistaModelo.StockMinimoTexto);
        Assert.Null(vistaModelo.ProveedorFicha);
        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.False(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.False(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0007")]
    [Trait("Tecnica", "T-016")]
    public void LimpiarDuranteLaEdicionLaCancelaSinGuardar()
    {
        var repositorio = new RepositorioDeInventarioFalso();
        var (vistaModelo, mensajes) = CrearConMensajes(repositorio);
        vistaModelo.ProductoSeleccionado = ProductoDePrueba();
        vistaModelo.ActualizarCommand.Execute(null);
        vistaModelo.NombreProducto = "Cambio sin guardar";

        vistaModelo.LimpiarCommand.Execute(null);

        Assert.False(vistaModelo.EnEdicion);
        Assert.False(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.Equal(string.Empty, vistaModelo.NombreProducto);
        Assert.Null(repositorio.UltimaActualizacion);
        Assert.Empty(mensajes.Confirmaciones);
        Assert.Empty(mensajes.Exitos);
        Assert.Empty(mensajes.Advertencias);
        Assert.Empty(mensajes.Errores);
    }

    /// <summary>DEC-137: al elegir un producto se ven sus códigos, y el Administrador corrige el elegido.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0007")]
    [Trait("Tecnica", "T-002")]
    public async Task ElAdministradorCorrigeElCodigoDeBarrasElegido()
    {
        var repositorio = ConCodigo();
        var (vistaModelo, mensajes) = CrearConMensajes(repositorio);

        vistaModelo.ProductoSeleccionado = ProductoDePrueba();
        await vistaModelo.CargaDeCodigos;

        Assert.False(vistaModelo.ActualizarCodigoCommand.CanExecute(null));
        vistaModelo.CodigoSeleccionado = Assert.Single(vistaModelo.CodigosBarras);
        Assert.Equal(("111", "Comercial", "Marca Andina"), (vistaModelo.CodigoTexto, vistaModelo.TipoCodigo, vistaModelo.MarcaCodigo));

        vistaModelo.CodigoTexto = "112";
        vistaModelo.MarcaCodigo = "Marca Norte";
        await vistaModelo.ActualizarCodigoCommand.ExecuteAsync();

        var guardado = Assert.Single(vistaModelo.CodigosBarras);
        Assert.Equal(("112", "Marca Norte"), (guardado.Codigo, guardado.Marca));
        Assert.Null(vistaModelo.CodigoSeleccionado);
        Assert.Empty(vistaModelo.CodigoTexto);
        Assert.Single(mensajes.Exitos);

        vistaModelo.ProductoSeleccionado = null;
        await vistaModelo.CargaDeCodigos;
        Assert.Empty(vistaModelo.CodigosBarras);
    }

    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 0)]
    [Trait("Especificacion", "ESP-0007")]
    [Trait("Tecnica", "T-003")]
    public async Task QuitarUnCodigoPideConfirmacion(bool respuesta, int quedan)
    {
        var repositorio = ConCodigo();
        var (vistaModelo, mensajes) = CrearConMensajes(repositorio);
        mensajes.RespuestaConfirmacion = respuesta;
        vistaModelo.ProductoSeleccionado = ProductoDePrueba();
        await vistaModelo.CargaDeCodigos;
        vistaModelo.CodigoSeleccionado = vistaModelo.CodigosBarras[0];

        await vistaModelo.QuitarCodigoCommand.ExecuteAsync();

        Assert.Contains("111", Assert.Single(mensajes.Confirmaciones).Mensaje);
        Assert.Equal(quedan, repositorio.Codigos.Count);
        Assert.Equal(quedan, vistaModelo.CodigosBarras.Count);
    }

    /// <summary>El Técnico ve los códigos sin poder cambiarlos; durante la edición de la ficha tampoco se cambian.</summary>
    [Theory]
    [InlineData(Rol.Tecnico, false)]
    [InlineData(Rol.Administrador, true)]
    [Trait("Especificacion", "ESP-0007")]
    [Trait("Tecnica", "T-012")]
    public async Task LosCodigosSoloLosCambiaElAdministradorYFueraDeLaEdicion(Rol rol, bool puede)
    {
        var vistaModelo = Crear(ConCodigo(), rol);
        vistaModelo.ProductoSeleccionado = ProductoDePrueba();
        await vistaModelo.CargaDeCodigos;
        vistaModelo.CodigoSeleccionado = Assert.Single(vistaModelo.CodigosBarras);

        Assert.Equal(puede, vistaModelo.PuedeCambiarCodigo);
        Assert.Equal(puede, vistaModelo.ActualizarCodigoCommand.CanExecute(null));
        Assert.Equal(puede, vistaModelo.QuitarCodigoCommand.CanExecute(null));

        if (puede)
        {
            vistaModelo.ActualizarCommand.Execute(null);
            Assert.False(vistaModelo.QuitarCodigoCommand.CanExecute(null));
        }
    }

    // =============================
    // Acciones terapéuticas (DEC-136)
    // =============================

    /// <summary>
    /// La ficha ofrece las activas y las inactivas que el producto ya tiene, con las suyas marcadas y primero; marcar no
    /// cambia el orden.
    /// </summary>
    [Fact]
    [Trait("Especificacion", "ESP-0007")]
    [Trait("Tecnica", "T-002")]
    public async Task LaFichaOfreceLasActivasYLasInactivasDelProducto()
    {
        var acciones = new RepositorioDeAccionesFalso("Antiácido", "Laxante", "Vitamina", "Antigripal");
        acciones.Desactivar(3);
        acciones.Desactivar(4);
        var repositorio = new RepositorioDeInventarioFalso();
        var vistaModelo = Crear(repositorio, acciones: acciones);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        Assert.Equal(["Antiácido", "Laxante"], Rotulos(vistaModelo));

        vistaModelo.ProductoSeleccionado = ProductoDePrueba(acciones.Acciones[2]);
        Assert.Equal(["Vitamina (inactiva)*", "Antiácido", "Laxante"], Rotulos(vistaModelo));

        vistaModelo.ActualizarCommand.Execute(null);
        Marcar(vistaModelo, "Laxante", true);
        Marcar(vistaModelo, "Vitamina", false);
        Assert.Equal(["Vitamina (inactiva)", "Antiácido", "Laxante*"], Rotulos(vistaModelo));

        // Mientras no se guarde, la inactiva se puede volver a marcar.
        Marcar(vistaModelo, "Vitamina", true);
        await vistaModelo.ConfirmarActualizacionCommand.ExecuteAsync();
        Assert.Equal([2, 3], repositorio.UltimaActualizacion?.Producto.IdsAcciones.Order());
    }

    /// <summary>Se está registrando un producto, falta la acción, se crea en la otra pestaña y se vuelve.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0005")]
    [Trait("Especificacion", "ESP-0053")]
    [Trait("Tecnica", "T-016")]
    public async Task CrearUnaAccionLaOfreceSinPerderLoEscritoEnLaFicha()
    {
        var vistaModelo = Crear(new RepositorioDeInventarioFalso(), acciones: new("Laxante", "Vitamina"));
        await vistaModelo.InicializarCommand.ExecuteAsync();
        vistaModelo.NombreProducto = "Producto nuevo";
        vistaModelo.StockMinimoTexto = "7";
        vistaModelo.ProveedorFicha = vistaModelo.ProveedoresActivos.First();
        Marcar(vistaModelo, "Vitamina", true);

        vistaModelo.Acciones.NombreAccion = "Antiácido";
        await vistaModelo.Acciones.CrearCommand.ExecuteAsync();

        Assert.Equal(["Vitamina*", "Antiácido", "Laxante"], Rotulos(vistaModelo));
        Assert.Equal(("Producto nuevo", "7"), (vistaModelo.NombreProducto, vistaModelo.StockMinimoTexto));
        Assert.NotNull(vistaModelo.ProveedorFicha);
        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
    }

    /// <summary>Renombrar y desactivar actualizan la tabla y el filtro sin descartar la edición en curso.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0007")]
    [Trait("Especificacion", "ESP-0055")]
    [Trait("Especificacion", "ESP-0056")]
    [Trait("Tecnica", "T-016")]
    public async Task CambiarUnaAccionActualizaLaTablaSinDescartarLaEdicion()
    {
        var acciones = new RepositorioDeAccionesFalso("Laxante", "Vitamina");
        var repositorio = new RepositorioDeInventarioFalso();
        repositorio.Productos.Add(ProductoDePrueba(acciones.Acciones[0]));
        repositorio.Acciones.Add(acciones.Acciones[0]);
        var vistaModelo = Crear(repositorio, acciones: acciones);
        await vistaModelo.InicializarCommand.ExecuteAsync();
        VaciarSeleccionAlRecargar(vistaModelo);
        vistaModelo.AccionTerapeuticaSeleccionada = vistaModelo.AccionesTerapeuticas[1];
        vistaModelo.ProductoSeleccionado = vistaModelo.Productos[0];
        vistaModelo.ActualizarCommand.Execute(null);
        vistaModelo.NombreProducto = "Sin guardar";
        Marcar(vistaModelo, "Vitamina", true);

        vistaModelo.Acciones.AccionSeleccionada = vistaModelo.Acciones.Acciones.Single(a => a.IdAccion == 1);
        vistaModelo.Acciones.ActualizarCommand.Execute(null);
        vistaModelo.Acciones.NombreAccion = "Laxante suave";
        repositorio.Productos[0] = ProductoDePrueba(Accion(1, "Laxante suave"));
        repositorio.Acciones[0] = Accion(1, "Laxante suave");
        await vistaModelo.Acciones.ConfirmarActualizacionCommand.ExecuteAsync();

        Assert.True(vistaModelo.EnEdicion);
        Assert.Equal("Sin guardar", vistaModelo.NombreProducto);
        Assert.Equal(["Laxante suave*", "Vitamina*"], Rotulos(vistaModelo));
        Assert.Equal("Laxante suave", vistaModelo.AccionTerapeuticaSeleccionada?.Nombre);
        Assert.Same(Assert.Single(vistaModelo.Productos), vistaModelo.ProductoSeleccionado);

        // Una marcada que se desactiva sigue a la vista, rotulada: al guardar, el repositorio la rechaza.
        vistaModelo.Acciones.AccionSeleccionada = vistaModelo.Acciones.Acciones.Single(a => a.IdAccion == 2);
        await vistaModelo.Acciones.DesactivarCommand.ExecuteAsync();

        Assert.True(vistaModelo.EnEdicion);
        Assert.Equal(["Laxante suave*", "Vitamina (inactiva)*"], Rotulos(vistaModelo));
    }

    /// <summary>El Técnico no administra las acciones, pero ve en la ficha las del producto.</summary>
    [Fact]
    [Trait("Especificacion", "RNF-0006")]
    [Trait("Tecnica", "T-012")]
    public async Task ElTecnicoVeLasAccionesDelProductoSinAdministrarlas()
    {
        var vistaModelo = Crear(new RepositorioDeInventarioFalso(), Rol.Tecnico, new("Laxante", "Vitamina"));
        await vistaModelo.InicializarCommand.ExecuteAsync();

        Assert.False(vistaModelo.EsAdministrador);
        Assert.Empty(vistaModelo.Acciones.Acciones);
        Assert.False(vistaModelo.Acciones.CrearCommand.CanExecute(null));
        Assert.StartsWith("No se encontraron productos", vistaModelo.Mensaje, StringComparison.Ordinal);

        vistaModelo.ProductoSeleccionado = ProductoDePrueba(Accion(2, "Vitamina"));
        Assert.Equal(["Vitamina*"], Rotulos(vistaModelo));
    }

    /// <summary>Rótulos de las casillas de la ficha, con un asterisco en las marcadas.</summary>
    private static string[] Rotulos(InventarioViewModel vistaModelo) =>
        vistaModelo.AccionesFicha.Select(accion => accion.Rotulo + (accion.Marcada ? "*" : string.Empty)).ToArray();

    private static void Marcar(InventarioViewModel vistaModelo, string nombre, bool marcada) =>
        vistaModelo.AccionesFicha.Single(accion => accion.Nombre == nombre).Marcada = marcada;

    private static AccionTerapeuticaDto Accion(int id, string nombre) => new() { IdAccion = id, Nombre = nombre };

    private static RepositorioDeInventarioFalso ConCodigo()
    {
        var repositorio = new RepositorioDeInventarioFalso();
        repositorio.AgregarCodigo("111", 1, TipoMedicamento.Comercial, "Marca Andina");
        return repositorio;
    }

    private static ProductoInventario ProductoDePrueba(AccionTerapeuticaDto? accion = null) =>
        new()
        {
            IdProducto = 1,
            Nombre = "Producto",
            AccionesTerapeuticas = [accion ?? Accion(1, "Prueba")],
            EstadoProducto = "Disponible",
            IdProveedor = 1,
            StockMinimo = 1,
            StockFisico = 0
        };
}
