using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.Seguridad;

namespace FarmasilApp.Pruebas.INV;

/// <summary>DEC-137: un código de barras identifica un solo medicamento, tipo y marca.</summary>
public class CodigosDeBarrasPruebas
{
    private const string Codigo = "7750000000028";

    [Fact]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-002")]
    public void RegistrarUnCodigoNuevoLoGuardaSinEspacios()
    {
        var repositorio = new RepositorioDeInventarioFalso();

        new InventarioContrato(repositorio).RegistrarCodigo($" {Codigo} ", 2, TipoMedicamento.Comercial, " Marca Sur ");

        var guardado = Assert.Single(repositorio.Codigos);
        Assert.Equal((Codigo, 2, TipoMedicamento.Comercial, "Marca Sur"), (guardado.Codigo, guardado.IdProducto, guardado.Tipo, guardado.Marca));
    }

    /// <summary>La siguiente remesa de la misma marca repite el código: no es un error ni una fila más.</summary>
    [Theory]
    [InlineData("Marca Sur")]
    [InlineData("MARCA SUR")]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    public void RegistrarOtraVezElMismoCodigoNoHaceNada(string marca)
    {
        var repositorio = ConCodigo();

        new InventarioContrato(repositorio).RegistrarCodigo(Codigo, 2, TipoMedicamento.Comercial, marca);

        Assert.Equal("Marca Sur", Assert.Single(repositorio.Codigos).Marca);
    }

    [Theory]
    [InlineData(3, TipoMedicamento.Comercial, "Marca Sur")]
    [InlineData(2, TipoMedicamento.Generico, "Marca Sur")]
    [InlineData(2, TipoMedicamento.Comercial, "Marca Andina")]
    [InlineData(2, TipoMedicamento.Generico, null)]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    public void UnCodigoDeOtroMedicamentoTipoOMarcaSeRechaza(int idProducto, TipoMedicamento tipo, string? marca)
    {
        var repositorio = ConCodigo();

        var ex = Assert.Throws<ReglaDeNegocioException>(
            () => new InventarioContrato(repositorio).RegistrarCodigo(Codigo, idProducto, tipo, marca));

        Assert.Equal(
            $"El código de barras {Codigo} ya pertenece a Ibuprofeno 400 mg, comercial de Marca Sur. " +
            "El Administrador puede corregirlo en Inventario.",
            ex.Message);
        Assert.Single(repositorio.Codigos);
    }

    [Theory]
    [InlineData("", ReglaCodigoBarras.Obligatorio)]
    [InlineData("123456789012345678901234567890123456789012345678901", ReglaCodigoBarras.DemasiadoLargo)]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-001")]
    public void UnCodigoVacioODeMasDe50CaracteresSeRechaza(string codigo, string mensaje)
    {
        var contrato = new InventarioContrato(new RepositorioDeInventarioFalso());

        Assert.Equal(mensaje, Assert.Throws<ReglaDeNegocioException>(() => contrato.BuscarCodigo(codigo)).Message);
        Assert.Equal(mensaje, Assert.Throws<ReglaDeNegocioException>(
            () => contrato.RegistrarCodigo(codigo, 1, TipoMedicamento.Generico, null)).Message);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0007")]
    [Trait("Tecnica", "T-002")]
    public void ElAdministradorCorrigeElCodigoElTipoYLaMarca()
    {
        var repositorio = ConCodigo();

        Servicio(repositorio).ActualizarCodigo(Codigo, "7750000000099", TipoMedicamento.Generico, " ");

        var guardado = Assert.Single(repositorio.Codigos);
        Assert.Equal(("7750000000099", 2, TipoMedicamento.Generico, null), (guardado.Codigo, guardado.IdProducto, guardado.Tipo, guardado.Marca));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0007")]
    [Trait("Tecnica", "T-001")]
    public void NoSeCorrigeAUnCodigoYaRegistradoNiSeCambiaUnoQueYaNoExiste()
    {
        var repositorio = ConCodigo();
        repositorio.AgregarCodigo("111", 1, TipoMedicamento.Generico, null);
        var servicio = Servicio(repositorio);

        var repetido = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.ActualizarCodigo("111", Codigo, TipoMedicamento.Generico, null));
        var sinMarca = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.ActualizarCodigo("111", "111", TipoMedicamento.Comercial, null));
        var inexistente = Assert.Throws<ReglaDeNegocioException>(
            () => servicio.ActualizarCodigo("999", "999", TipoMedicamento.Generico, null));

        Assert.Equal($"El código de barras {Codigo} ya pertenece a Ibuprofeno 400 mg, comercial de Marca Sur.", repetido.Message);
        Assert.Equal(ReglaTipoYMarca.MarcaObligatoria, sinMarca.Message);
        Assert.Equal(InventarioServicio.CodigoYaNoExiste, inexistente.Message);
        Assert.Equal(InventarioServicio.CodigoYaNoExiste, Assert.Throws<ReglaDeNegocioException>(() => servicio.QuitarCodigo("999")).Message);
        Assert.Equal(2, repositorio.Codigos.Count);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0007")]
    [Trait("Tecnica", "T-012")]
    public void ElTecnicoVeLosCodigosPeroNoLosCorrigeNiLosQuita()
    {
        var repositorio = ConCodigo();
        var servicio = Servicio(repositorio, Rol.Tecnico);

        Assert.Single(servicio.CodigosDe(2));
        Assert.Throws<AccesoDenegadoException>(() => servicio.ActualizarCodigo(Codigo, "1", TipoMedicamento.Generico, null));
        Assert.Throws<AccesoDenegadoException>(() => servicio.QuitarCodigo(Codigo));
        Assert.Equal(Codigo, Assert.Single(repositorio.Codigos).Codigo);
    }

    private static InventarioServicio Servicio(RepositorioDeInventarioFalso repositorio, Rol rol = Rol.Administrador) =>
        new(repositorio, new ProveedoresSimulado(), new SesionSimulada(rol));

    private static RepositorioDeInventarioFalso ConCodigo()
    {
        var repositorio = new RepositorioDeInventarioFalso();
        repositorio.Codigos.Add(new CodigoBarrasDto
        {
            Codigo = Codigo,
            IdProducto = 2,
            NombreMedicamento = "Ibuprofeno 400 mg",
            Tipo = TipoMedicamento.Comercial,
            Marca = "Marca Sur",
        });
        return repositorio;
    }
}
