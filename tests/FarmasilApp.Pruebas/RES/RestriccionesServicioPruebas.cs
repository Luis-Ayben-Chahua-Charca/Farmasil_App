using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.RES;
using FarmasilApp.Modelo.Seguridad;

namespace FarmasilApp.Pruebas.RES;

public class RestriccionesServicioPruebas
{
    [Fact]
    [Trait("Especificacion", "ESP-0001")]
    [Trait("Tecnica", "T-006")]
    public void RestriccionesActivasDevuelveTodasConTipoYMotivo()
    {
        var (servicio, repositorio, _) = Crear();
        repositorio.Agregar(Restriccion(1, TipoRestriccion.Informativa, "Activo", "Advertencia informativa"));
        repositorio.Agregar(Restriccion(2, TipoRestriccion.Bloqueante, "Activo", "No completar la venta"));
        repositorio.Agregar(Restriccion(3, TipoRestriccion.Bloqueante, "Inactivo", "Historial"));

        var resultado = servicio.RestriccionesActivas(1);

        Assert.Equal(2, resultado.Count);
        Assert.Equal(TipoRestriccion.Informativa, resultado[0].Tipo);
        Assert.Equal("Advertencia informativa", resultado[0].MotivoAdvertencia);
        Assert.Equal(TipoRestriccion.Bloqueante, resultado[1].Tipo);
        Assert.Equal("No completar la venta", resultado[1].MotivoAdvertencia);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0001")]
    [Trait("Tecnica", "T-001")]
    public void RestriccionesActivasDevuelveListaVaciaCuandoNoHayRegistrosActivos()
    {
        var (servicio, repositorio, _) = Crear();
        repositorio.Agregar(Restriccion(1, TipoRestriccion.Informativa, "Inactivo", "Historial"));

        Assert.Empty(servicio.RestriccionesActivas(1));
    }

    [Theory]
    [Trait("Especificacion", "ESP-0001")]
    [Trait("Tecnica", "T-001")]
    [InlineData(0)]
    [InlineData(-1)]
    public void RestriccionesActivasRechazaUnIdentificadorNoPositivo(int idProducto)
    {
        var (servicio, _, _) = Crear();

        Assert.Throws<ArgumentOutOfRangeException>(() => servicio.RestriccionesActivas(idProducto));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0030")]
    [Trait("Tecnica", "T-002")]
    public void ConsultarPermiteAlTecnicoUsarNombreYFiltrosOpcionales()
    {
        var (servicio, repositorio, _) = Crear(Rol.Tecnico);
        repositorio.Agregar(Restriccion(1, TipoRestriccion.Bloqueante, "Activo", "Advertencia"));

        var resultado = servicio.Consultar("  Amoxi ", "Bloqueante", "Activo");

        Assert.Equal(("Bloqueante", "Activo"), repositorio.UltimaConsulta);
        Assert.Equal("Amoxicilina", Assert.Single(resultado).NombreMedicamento);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0030")]
    [Trait("Tecnica", "T-002")]
    public void ConsultarObtieneElNombreActualDelInventario()
    {
        var (servicio, repositorio, inventario) = Crear();
        repositorio.Agregar(Restriccion(4, TipoRestriccion.Bloqueante, "Activo", "Advertencia"));
        inventario.Productos[0] = new MedicamentoDto
        {
            IdProducto = 1,
            Nombre = "Medicamento actualizado",
        };

        var resultado = Assert.Single(servicio.Consultar("actualizado", null, null));

        Assert.Equal("Medicamento actualizado", resultado.NombreMedicamento);
        Assert.Equal(4, resultado.IdRestriccion);
        Assert.Equal(1, resultado.IdProducto);
        Assert.Equal("Condición libre", resultado.CondicionCliente);
        Assert.Equal(TipoRestriccion.Bloqueante, resultado.Tipo);
        Assert.Equal("Advertencia", resultado.MotivoAdvertencia);
        Assert.Equal("Activo", resultado.Estado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0030")]
    [Trait("Tecnica", "T-001")]
    public void ConsultarCombinaNombreTipoYEstadoSinIncluirOtrosProductos()
    {
        var (servicio, repositorio, inventario) = Crear();
        inventario.Productos.Add(new MedicamentoDto { IdProducto = 2, Nombre = "Diclofenaco" });
        repositorio.Agregar(Restriccion(1, TipoRestriccion.Bloqueante, "Activo", "Coincide"));
        repositorio.Agregar(Restriccion(2, TipoRestriccion.Informativa, "Activo", "Otro tipo"));
        repositorio.Agregar(Restriccion(3, TipoRestriccion.Bloqueante, "Inactivo", "Otro estado"));
        repositorio.Agregar(Restriccion(4, TipoRestriccion.Bloqueante, "Activo", "Otro producto", 2));

        var resultado = servicio.Consultar("  aMoXi  ", "  Bloqueante  ", "  Activo  ");

        Assert.Equal(1, Assert.Single(resultado).IdRestriccion);
        Assert.Equal(("Bloqueante", "Activo"), repositorio.UltimaConsulta);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0030")]
    [Trait("Tecnica", "T-001")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ConsultarSinFiltrosIncluyeAmbosEstadosYMedicamentosDescontinuados(string? busqueda)
    {
        var (servicio, repositorio, inventario) = Crear();
        inventario.Productos.Add(new MedicamentoDto
        {
            IdProducto = 2,
            Nombre = "Diclofenaco",
            Estado = EstadoProducto.Descontinuado,
        });
        repositorio.Agregar(Restriccion(1, TipoRestriccion.Bloqueante, "Activo", "Advertencia"));
        repositorio.Agregar(Restriccion(2, TipoRestriccion.Informativa, "Inactivo", "Historial", 2));

        var resultado = servicio.Consultar(busqueda, " ", " ");

        Assert.Equal(new[] { 1, 2 }, resultado.Select(restriccion => restriccion.IdRestriccion));
        Assert.Equal(new[] { "Amoxicilina", "Diclofenaco" }, resultado.Select(restriccion => restriccion.NombreMedicamento));
        Assert.Equal(((string?)null, (string?)null), repositorio.UltimaConsulta);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0030")]
    [Trait("Tecnica", "T-001")]
    [InlineData("%")]
    [InlineData("_")]
    [InlineData("[")]
    [InlineData("]")]
    [InlineData("\\")]
    public void ConsultarTrataLosCaracteresDeBusquedaComoTextoLiteral(string busqueda)
    {
        var (servicio, repositorio, inventario) = Crear();
        inventario.Productos[0] = new MedicamentoDto { IdProducto = 1, Nombre = $"Medicamento {busqueda}" };
        inventario.Productos.Add(new MedicamentoDto { IdProducto = 2, Nombre = "Medicamento normal" });
        repositorio.Agregar(Restriccion(1, TipoRestriccion.Bloqueante, "Activo", "Coincide"));
        repositorio.Agregar(Restriccion(2, TipoRestriccion.Bloqueante, "Activo", "No coincide", 2));

        var resultado = servicio.Consultar(busqueda, null, null);

        Assert.Equal(1, Assert.Single(resultado).IdRestriccion);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0030")]
    [Trait("Tecnica", "T-001")]
    [InlineData("ÁCIDO", true)]
    [InlineData("acido", false)]
    public void ConsultarIgnoraMayusculasYConservaLaDistincionDeTildes(string busqueda, bool coincide)
    {
        var (servicio, repositorio, inventario) = Crear();
        inventario.Productos[0] = new MedicamentoDto { IdProducto = 1, Nombre = "Ácido fólico" };
        repositorio.Agregar(Restriccion(1, TipoRestriccion.Informativa, "Activo", "Advertencia"));

        var resultado = servicio.Consultar(busqueda, null, null);

        Assert.Equal(coincide ? 1 : 0, resultado.Count);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0030")]
    [Trait("Tecnica", "T-002")]
    public void ConsultarOrdenaPorNombreDelInventarioYDespuesPorIdentificador()
    {
        var (servicio, repositorio, inventario) = Crear();
        inventario.Productos[0] = new MedicamentoDto { IdProducto = 1, Nombre = "Zinc" };
        inventario.Productos.Add(new MedicamentoDto { IdProducto = 2, Nombre = "Ácido fólico" });
        repositorio.Agregar(Restriccion(2, TipoRestriccion.Informativa, "Activo", "Zinc"));
        repositorio.Agregar(Restriccion(8, TipoRestriccion.Informativa, "Activo", "Segundo ácido", 2));
        repositorio.Agregar(Restriccion(3, TipoRestriccion.Bloqueante, "Activo", "Primer ácido", 2));

        var resultado = servicio.Consultar(null, null, null);

        Assert.Equal(new[] { 3, 8, 2 }, resultado.Select(restriccion => restriccion.IdRestriccion));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0030")]
    [Trait("Tecnica", "T-001")]
    public void ConsultarDevuelveListaVaciaSiElNombreNoCoincide()
    {
        var (servicio, repositorio, _) = Crear();
        repositorio.Agregar(Restriccion(1, TipoRestriccion.Bloqueante, "Activo", "Advertencia"));

        Assert.Empty(servicio.Consultar("Inexistente", null, null));
    }

    [Theory]
    [Trait("Especificacion", "ESP-0029")]
    [Trait("Tecnica", "T-002")]
    [InlineData("Informativa", TipoRestriccion.Informativa)]
    [InlineData("Bloqueante", TipoRestriccion.Bloqueante)]
    public void CrearRegistraLosDosTiposYConservaLaCondicionComoTextoLibre(
        string tipo,
        TipoRestriccion tipoEsperado)
    {
        var (servicio, repositorio, _) = Crear();

        servicio.Crear(1, tipo, "  Texto libre  ", "Advertencia", "Activo");

        var escritura = Assert.IsType<RestriccionEscritura>(repositorio.UltimaCreacion);
        Assert.Equal(1, escritura.IdProducto);
        Assert.Equal("Texto libre", escritura.CondicionCliente);
        Assert.Equal(tipoEsperado, escritura.Tipo);
        Assert.Equal("Activo", escritura.Estado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0029")]
    [Trait("Tecnica", "T-001")]
    public void CrearRechazaUnTipoFueraDelDominioSinEscribir()
    {
        var (servicio, repositorio, _) = Crear();

        var excepcion = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.Crear(1, "Otro", "Condición", "Motivo", "Activo"));

        Assert.Equal(MensajesRES.TipoInvalido, excepcion.Message);
        Assert.Null(repositorio.UltimaCreacion);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0029")]
    [Trait("Tecnica", "T-001")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void CrearRechazaCondicionVacia(string? condicion)
    {
        var (servicio, repositorio, _) = Crear();

        var excepcion = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.Crear(1, "Bloqueante", condicion, "Motivo", "Activo"));

        Assert.Equal(MensajesRES.CondicionVacia, excepcion.Message);
        Assert.Null(repositorio.UltimaCreacion);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0029")]
    [Trait("Tecnica", "T-001")]
    public void CrearRechazaUnMedicamentoQueNoExiste()
    {
        var (servicio, repositorio, _) = Crear();

        var excepcion = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.Crear(99, "Bloqueante", "Condición", "Motivo", "Activo"));

        Assert.Equal(MensajesRES.MedicamentoInvalido, excepcion.Message);
        Assert.Null(repositorio.UltimaCreacion);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0029")]
    [Trait("Tecnica", "T-001")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void CrearRechazaMotivoVacio(string? motivo)
    {
        var (servicio, repositorio, _) = Crear();

        var excepcion = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.Crear(1, "Bloqueante", "Condición", motivo, "Activo"));

        Assert.Equal(MensajesRES.MotivoVacio, excepcion.Message);
        Assert.Null(repositorio.UltimaCreacion);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0029")]
    [Trait("Tecnica", "T-001")]
    public void CrearRechazaUnEstadoFueraDelDominio()
    {
        var (servicio, repositorio, _) = Crear();

        var excepcion = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.Crear(1, "Bloqueante", "Condición", "Motivo", "Archivado"));

        Assert.Equal(MensajesRES.EstadoInvalido, excepcion.Message);
        Assert.Null(repositorio.UltimaCreacion);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0029")]
    [Trait("Tecnica", "T-001")]
    public void CrearRechazaUnaCondicionQueExcedeLaColumnaActual()
    {
        var (servicio, repositorio, _) = Crear();

        var excepcion = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.Crear(
                1,
                "Bloqueante",
                new string('x', RestriccionesServicio.LongitudMaximaCondicionCliente + 1),
                "Motivo",
                "Activo"));

        Assert.Equal(MensajesRES.CondicionDemasiadoLarga, excepcion.Message);
        Assert.Null(repositorio.UltimaCreacion);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0029")]
    [Trait("Tecnica", "T-001")]
    public void CrearConservaUnaCondicionDelMaximoAdmitidoPorLaColumna()
    {
        var (servicio, repositorio, _) = Crear();
        var condicion = new string('x', RestriccionesServicio.LongitudMaximaCondicionCliente);

        servicio.Crear(1, "Informativa", condicion, "Motivo", "Activo");

        Assert.Equal(condicion, repositorio.UltimaCreacion?.CondicionCliente);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0031")]
    [Trait("Tecnica", "T-002")]
    public void ActualizarGuardaLosCamposValidados()
    {
        var (servicio, repositorio, _) = Crear();
        repositorio.Agregar(Restriccion(4, TipoRestriccion.Informativa, "Activo", "Motivo anterior"));

        servicio.Actualizar(4, 1, "Bloqueante", "Condición", "No vender", "Inactivo");

        Assert.Equal(4, repositorio.UltimaActualizacion?.IdRestriccion);
        Assert.Equal(TipoRestriccion.Bloqueante, repositorio.UltimaActualizacion?.Escritura.Tipo);
        Assert.Equal("Inactivo", repositorio.UltimaActualizacion?.Escritura.Estado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0032")]
    [Trait("Tecnica", "T-007")]
    public void DesactivarConservaElRegistroComoInactivo()
    {
        var (servicio, repositorio, _) = Crear();
        repositorio.Agregar(Restriccion(7, TipoRestriccion.Bloqueante, "Activo", "Advertencia"));

        servicio.Desactivar(7);

        Assert.Equal(7, repositorio.UltimaDesactivacion);
        Assert.Single(repositorio.Resultados);
        Assert.Equal("Inactivo", repositorio.Resultados[0].Estado);
        Assert.Empty(servicio.RestriccionesActivas(1));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0029")]
    [Trait("Tecnica", "T-012")]
    public void TecnicoNoPuedeInvocarDirectamenteElAlta()
    {
        var (servicio, repositorio, _) = Crear(Rol.Tecnico);

        Assert.Throws<AccesoDenegadoException>(
            () => servicio.Crear(1, "Informativa", "Condición", "Motivo", "Activo"));
        Assert.Null(repositorio.UltimaCreacion);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0031")]
    [Trait("Tecnica", "T-012")]
    public void TecnicoNoPuedeInvocarDirectamenteLaActualizacion()
    {
        var (servicio, repositorio, _) = Crear(Rol.Tecnico);

        Assert.Throws<AccesoDenegadoException>(
            () => servicio.Actualizar(1, 1, "Informativa", "Condición", "Motivo", "Activo"));
        Assert.Null(repositorio.UltimaActualizacion);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0032")]
    [Trait("Tecnica", "T-012")]
    public void TecnicoNoPuedeInvocarDirectamenteLaDesactivacion()
    {
        var (servicio, repositorio, _) = Crear(Rol.Tecnico);

        Assert.Throws<AccesoDenegadoException>(() => servicio.Desactivar(1));
        Assert.Null(repositorio.UltimaDesactivacion);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0029")]
    [Trait("Tecnica", "T-002")]
    public void RegistrarRestriccionCaminoBasicoCreaRegistroExitosamente()
    {
        var (servicio, repositorio, inventario) = Crear(Rol.Administrador);

        if (inventario.ObtenerMedicamento(1) is null)
        {
            inventario.Productos.Add(new MedicamentoDto
            {
                IdProducto = 1,
                Nombre = "Paracetamol 500 mg",
                AccionTerapeutica = "Analgésico y antipirético",
                PrecioVenta = 2.50m,
                Estado = EstadoProducto.Disponible,
                IdProveedor = 1,
                StockMinimo = 10,
            });
        }

        var idRestriccion = servicio.Crear(
            idProducto: 1,
            tipo: "Bloqueante",
            condicionCliente: "Mayor de edad",
            motivoAdvertencia: "Requiere validación previa en caja.",
            estado: "Activo");

        Assert.Equal(1, idRestriccion);
        Assert.NotNull(repositorio.UltimaCreacion);
        Assert.Equal(1, repositorio.UltimaCreacion!.IdProducto);
        Assert.Equal(TipoRestriccion.Bloqueante, repositorio.UltimaCreacion.Tipo);
        Assert.Equal("Mayor de edad", repositorio.UltimaCreacion.CondicionCliente);
        Assert.Equal("Requiere validación previa en caja.", repositorio.UltimaCreacion.MotivoAdvertencia);
        Assert.Equal("Activo", repositorio.UltimaCreacion.Estado);
    }


    [Theory]
    [Trait("Especificacion", "ESP-0029")]
    [Trait("Tecnica", "T-001")]
    [InlineData("Informativa", TipoRestriccion.Informativa)]
    [InlineData("Bloqueante", TipoRestriccion.Bloqueante)]
    public void CrearConTipoValidoRegistraRestriccionConTipoEsperado(
    string tipoEntrada,
    TipoRestriccion tipoEsperado)
    {
        var (servicio, repositorio, _) = Crear(Rol.Administrador);

        var idRestriccion = servicio.Crear(
            idProducto: 1,
            tipo: tipoEntrada,
            condicionCliente: "Mayor de edad",
            motivoAdvertencia: "Validar condición del cliente.",
            estado: "Activo");

        Assert.True(idRestriccion > 0);
        Assert.NotNull(repositorio.UltimaCreacion);
        Assert.Equal(tipoEsperado, repositorio.UltimaCreacion!.Tipo);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0029")]
    [Trait("Tecnica", "T-001")]
    [InlineData("Critica")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void CrearConTipoFueraDeDominioLanzaReglaDeNegocioException(string? tipoInvalido)
    {
        var (servicio, repositorio, _) = Crear(Rol.Administrador);

        Assert.Throws<ReglaDeNegocioException>(() => servicio.Crear(
            idProducto: 1,
            tipo: tipoInvalido,
            condicionCliente: "Mayor de edad",
            motivoAdvertencia: "Validar condición del cliente.",
            estado: "Activo"));

        Assert.Null(repositorio.UltimaCreacion);
    }


    [Fact]
    [Trait("Especificacion", "ESP-0030")]
    [Trait("Tecnica", "T-002")]
    public void ConsultarPorMedicamentoDevuelveRestriccionesAsociadas()
    {
        var (servicio, repositorio, inventario) = Crear(Rol.Administrador);

        var medicamento = inventario.Productos.First();
        repositorio.Agregar(Restriccion(
            id: 1,
            tipo: TipoRestriccion.Bloqueante,
            estado: "Activo",
            motivo: "Requiere receta retenida.",
            idProducto: medicamento.IdProducto));
        repositorio.Agregar(Restriccion(
            id: 2,
            tipo: TipoRestriccion.Informativa,
            estado: "Activo",
            motivo: "Evitar consumo con alcohol.",
            idProducto: medicamento.IdProducto));
        repositorio.Agregar(Restriccion(
            id: 3,
            tipo: TipoRestriccion.Bloqueante,
            estado: "Activo",
            motivo: "Otro medicamento.",
            idProducto: medicamento.IdProducto + 99));

        var resultado = servicio.Consultar(
            busqueda: medicamento.Nombre,
            tipo: null,
            estado: null);

        Assert.Equal(2, resultado.Count);
        Assert.All(resultado, item =>
        {
            Assert.Equal(medicamento.IdProducto, item.IdProducto);
            Assert.Equal(medicamento.Nombre, item.NombreMedicamento);
        });
    }


    [Fact]
    [Trait("Especificacion", "ESP-0030")]
    [Trait("Tecnica", "T-001")]
    public void ConsultarMedicamentoSinRestriccionesDevuelveColeccionVacia()
    {
        var (servicio, repositorio, inventario) = Crear(Rol.Administrador);

        var medicamento = inventario.Productos.First();
        repositorio.Agregar(Restriccion(
            id: 1,
            tipo: TipoRestriccion.Bloqueante,
            estado: "Activo",
            motivo: "Restricción de otro medicamento.",
            idProducto: medicamento.IdProducto + 99));

        var resultado = servicio.Consultar(
            busqueda: medicamento.Nombre,
            tipo: null,
            estado: null);

        Assert.NotNull(resultado);
        Assert.Empty(resultado);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0031")]
    [Trait("Tecnica", "T-002")]
    public void ActualizarRestriccionCaminoBasicoModificaCamposCorrectamente()
    {
        var (servicio, repositorio, inventario) = Crear(Rol.Administrador);

        var medicamento = inventario.Productos.First();
        repositorio.Agregar(Restriccion(
            id: 1,
            tipo: TipoRestriccion.Informativa,
            estado: "Activo",
            motivo: "Motivo inicial.",
            idProducto: medicamento.IdProducto));

        servicio.Actualizar(
            idRestriccion: 1,
            idProducto: medicamento.IdProducto,
            tipo: "Bloqueante",
            condicionCliente: "Menor de edad",
            motivoAdvertencia: "Prohibida su venta a menores.",
            estado: "Inactivo");

        Assert.NotNull(repositorio.UltimaActualizacion);
        Assert.Equal(1, repositorio.UltimaActualizacion!.Value.IdRestriccion);

        var escritura = repositorio.UltimaActualizacion.Value.Escritura;
        Assert.Equal(medicamento.IdProducto, escritura.IdProducto);
        Assert.Equal(TipoRestriccion.Bloqueante, escritura.Tipo);
        Assert.Equal("Menor de edad", escritura.CondicionCliente);
        Assert.Equal("Prohibida su venta a menores.", escritura.MotivoAdvertencia);
        Assert.Equal("Inactivo", escritura.Estado);
    }


    [Theory]
    [Trait("Especificacion", "ESP-0031")]
    [Trait("Tecnica", "T-001")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void ActualizarConMotivoVacioLanzaReglaDeNegocioException(string? motivoInvalido)
    {
        var (servicio, repositorio, inventario) = Crear(Rol.Administrador);
        var medicamento = inventario.Productos.First();

        repositorio.Agregar(Restriccion(
            id: 1,
            tipo: TipoRestriccion.Informativa,
            estado: "Activo",
            motivo: "Motivo previo.",
            idProducto: medicamento.IdProducto));

        Assert.Throws<ReglaDeNegocioException>(() => servicio.Actualizar(
            idRestriccion: 1,
            idProducto: medicamento.IdProducto,
            tipo: "Bloqueante",
            condicionCliente: "Mayor de edad",
            motivoAdvertencia: motivoInvalido,
            estado: "Activo"));

        Assert.Null(repositorio.UltimaActualizacion);
    }

    [Theory]
    [Trait("Especificacion", "ESP-0031")]
    [Trait("Tecnica", "T-001")]
    [InlineData("Receta retenida")]
    [InlineData("Advertencia detallada sobre contraindicaciones, interacciones medicamentosas y validacion farmaceutica obligatoria antes de completar la dispensacion en mostrador.")]
    public void ActualizarConMotivoBreveOExtensoGuardaMotivoNormalizado(string motivoEntrada)
    {
        var (servicio, repositorio, inventario) = Crear(Rol.Administrador);
        var medicamento = inventario.Productos.First();

        repositorio.Agregar(Restriccion(
            id: 1,
            tipo: TipoRestriccion.Informativa,
            estado: "Activo",
            motivo: "Motivo previo.",
            idProducto: medicamento.IdProducto));

        servicio.Actualizar(
            idRestriccion: 1,
            idProducto: medicamento.IdProducto,
            tipo: "Bloqueante",
            condicionCliente: "Mayor de edad",
            motivoAdvertencia: $"  {motivoEntrada}  ",
            estado: "Activo");

        Assert.NotNull(repositorio.UltimaActualizacion);
        Assert.Equal(motivoEntrada, repositorio.UltimaActualizacion!.Value.Escritura.MotivoAdvertencia);
    }


    [Fact]
    [Trait("Especificacion", "ESP-0032")]
    [Trait("Tecnica", "T-002")]
    public void DesactivarRestriccionCaminoBasicoCambiaEstadoAInactivo()
    {
        var (servicio, repositorio, inventario) = Crear(Rol.Administrador);
        var medicamento = inventario.Productos.First();

        repositorio.Agregar(Restriccion(
            id: 1,
            tipo: TipoRestriccion.Bloqueante,
            estado: "Activo",
            motivo: "Restricción activa inicial.",
            idProducto: medicamento.IdProducto));

        servicio.Desactivar(1);

        Assert.Equal(1, repositorio.UltimaDesactivacion);
        var actualizada = Assert.Single(repositorio.Resultados);
        Assert.Equal("Inactivo", actualizada.Estado);
    }

    [Fact]
    [Trait("Especificacion", "RNF-0006")]
    [Trait("Tecnica", "T-012")]
    public void SesionTecnicoPermiteSoloConsultaYEchazaEscrituras()
    {
        var (servicio, repositorio, inventario) = Crear(Rol.Tecnico);
        var medicamento = inventario.Productos.First();

        repositorio.Agregar(Restriccion(
            id: 1,
            tipo: TipoRestriccion.Informativa,
            estado: "Activo",
            motivo: "Consulta permitida a técnico.",
            idProducto: medicamento.IdProducto));

        // ESP-0030 (Consulta): permitida para Rol.Tecnico
        var consulta = servicio.Consultar(
            busqueda: medicamento.Nombre,
            tipo: null,
            estado: null);
        Assert.Single(consulta);

        // ESP-0029 (Crear): rechazada para Rol.Tecnico
        Assert.ThrowsAny<Exception>(() => servicio.Crear(
            idProducto: medicamento.IdProducto,
            tipo: "Bloqueante",
            condicionCliente: "Mayor de edad",
            motivoAdvertencia: "No permitido para técnico.",
            estado: "Activo"));
        Assert.Null(repositorio.UltimaCreacion);

        // ESP-0031 (Actualizar): rechazada para Rol.Tecnico
        Assert.ThrowsAny<Exception>(() => servicio.Actualizar(
            idRestriccion: 1,
            idProducto: medicamento.IdProducto,
            tipo: "Bloqueante",
            condicionCliente: "Mayor de edad",
            motivoAdvertencia: "No permitido para técnico.",
            estado: "Activo"));
        Assert.Null(repositorio.UltimaActualizacion);

        // ESP-0032 (Desactivar): rechazada para Rol.Tecnico
        Assert.ThrowsAny<Exception>(() => servicio.Desactivar(1));
        Assert.Null(repositorio.UltimaDesactivacion);
    }

    private static (RestriccionesServicio Servicio, RepositorioDeRestriccionesFalso Repositorio, InventarioDeRestriccionesFalso Inventario) Crear(
        Rol rol = Rol.Administrador)
    {
        var repositorio = new RepositorioDeRestriccionesFalso();
        var inventario = InventarioPrueba.Crear();
        var sesion = new SesionSimulada(rol);
        return (new RestriccionesServicio(repositorio, inventario, sesion), repositorio, inventario);
    }

    private static RestriccionConsulta Restriccion(
        int id,
        TipoRestriccion tipo,
        string estado,
        string motivo,
        int idProducto = 1) =>
        new()
        {
            IdRestriccion = id,
            IdProducto = idProducto,
            CondicionCliente = "Condición libre",
            Tipo = tipo,
            MotivoAdvertencia = motivo,
            Estado = estado,
        };
}
