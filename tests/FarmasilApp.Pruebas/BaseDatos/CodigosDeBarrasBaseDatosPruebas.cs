using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.LOT;
using static FarmasilApp.Pruebas.BaseDatos.DatosIntegracion;

namespace FarmasilApp.Pruebas.BaseDatos;

/// <summary>
/// DEC-137 contra SQL Server: la remesa y su código de barras se guardan en una sola transacción, el código no se repite en
/// otro medicamento, tipo o marca, y se borra con su medicamento.
/// </summary>
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
public sealed class CodigosDeBarrasBaseDatosPruebas
{
    private const string Marca = "Marca Andina";

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-006")]
    public void LaRemesaRegistraSuCodigoYLaSiguienteDeLaMismaMarcaLoRepite()
    {
        using var puesto = new PuestoDeTrabajo();
        var surtido = CrearSurtido();
        var codigo = BaseDatosIntegracion.Unico("COD");

        var id = Registrar(puesto, surtido, codigo);
        Registrar(puesto, surtido, codigo);

        var registrado = puesto.Servicio<IInventario>().BuscarCodigo(codigo)!;
        Assert.Equal((surtido.IdProducto, TipoMedicamento.Comercial, Marca), (registrado.IdProducto, registrado.Tipo, registrado.Marca));
        Assert.Equal(1, Codigos(surtido.IdProducto));

        // Los demás módulos reciben el tipo y la marca por ILotes.
        var datos = Assert.Single(puesto.Lotes.DatosRemesas(new[] { id }));
        var vendible = puesto.Lotes.SugerirFefo(surtido.IdProducto)[0];
        Assert.Equal((TipoMedicamento.Comercial, Marca), (datos.Tipo, datos.Marca));
        Assert.Equal((TipoMedicamento.Comercial, Marca), (vendible.Tipo, vendible.Marca));
        Assert.Equal($"{datos.NumeroLote} · {Marca}", datos.LoteYMarca);
        Assert.Equal($"{vendible.NumeroLote} · {Marca}", vendible.LoteYMarca);
    }

    /// <summary>Si el código es de otro medicamento, no queda ni el código ni la remesa.</summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-012")]
    public void ConElCodigoDeOtroMedicamentoNoSeGuardaLaRemesa()
    {
        using var puesto = new PuestoDeTrabajo();
        var surtido = CrearSurtido();
        var otro = CrearSurtido();
        var codigo = BaseDatosIntegracion.Unico("COD");
        Registrar(puesto, surtido, codigo);

        var ex = Assert.Throws<ReglaDeNegocioException>(() => Registrar(puesto, otro, codigo));

        Assert.Contains("ya pertenece a", ex.Message);
        Assert.Equal(0, DatosDeRestricciones.Filas("TBL_LOTES", "id_producto", otro.IdProducto));
        Assert.Equal(0, Codigos(otro.IdProducto));
    }

    /// <summary>Al actualizar, un código rechazado tampoco deja el resto de los cambios.</summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void AlActualizarSeAgregaUnCodigoYUnoAjenoRevierteTodo()
    {
        using var puesto = new PuestoDeTrabajo();
        var surtido = CrearSurtido();
        var ajeno = BaseDatosIntegracion.Unico("COD");
        var propio = BaseDatosIntegracion.Unico("COD");
        Registrar(puesto, CrearSurtido(), ajeno);
        var id = CrearRemesa(surtido, 5);

        Assert.Throws<ReglaDeNegocioException>(() => Actualizar(puesto, surtido, id, 9, ajeno));
        Assert.Equal((5, Disponible), Remesa(id));
        Assert.Null(puesto.Servicio<LotesServicio>().Obtener(id).Marca);

        Actualizar(puesto, surtido, id, 9, propio);
        Assert.Equal((9, Disponible), Remesa(id));
        Assert.Equal(surtido.IdProducto, puesto.Servicio<IInventario>().BuscarCodigo(propio)!.IdProducto);
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-012")]
    public void RegistrarCodigoSinUnaTransaccionAbiertaFalla()
    {
        using var puesto = new PuestoDeTrabajo();
        var surtido = CrearSurtido();

        Assert.Throws<InvalidOperationException>(() => puesto.Servicio<IInventario>().RegistrarCodigo(
            BaseDatosIntegracion.Unico("COD"), surtido.IdProducto, TipoMedicamento.Generico, null));

        Assert.Equal(0, Codigos(surtido.IdProducto));
    }

    /// <summary>Dos computadoras registran a la vez el mismo código nuevo en dos medicamentos: solo una lo consigue.</summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-012")]
    public async Task DosRegistrosALaVezDelMismoCodigoNoLoDuplican()
    {
        for (var vuelta = 0; vuelta < 5; vuelta++)
        {
            using var uno = new PuestoDeTrabajo();
            using var dos = new PuestoDeTrabajo();
            using var salida = new Barrier(2);
            var surtidos = new[] { CrearSurtido(), CrearSurtido() };
            var codigo = BaseDatosIntegracion.Unico("COD");

            var errores = await Task.WhenAll(new[] { uno, dos }.Select((puesto, i) => Task.Run(() =>
            {
                salida.SignalAndWait(TimeSpan.FromSeconds(20));
                return Record.Exception(() => Registrar(puesto, surtidos[i], codigo));
            })));

            Assert.Single(errores, error => error is null);
            Assert.IsType<ReglaDeNegocioException>(Assert.Single(errores, error => error is not null));
            Assert.Equal(1, surtidos.Sum(surtido => Codigos(surtido.IdProducto)));
            Assert.Equal(1, surtidos.Sum(surtido => DatosDeRestricciones.Filas("TBL_LOTES", "id_producto", surtido.IdProducto)));
        }
    }

    /// <summary>Sin remesas, los códigos se van con el medicamento; si solo se descontinúa, se conservan.</summary>
    [TheoryBaseDatos]
    [InlineData(false, ResultadoBajaProducto.Eliminado, 0)]
    [InlineData(true, ResultadoBajaProducto.Descontinuado, 1)]
    [Trait("Especificacion", "ESP-0008")]
    [Trait("Tecnica", "T-012")]
    public void LaBajaDelMedicamentoSoloBorraSusCodigosSiLoElimina(bool conRemesa, ResultadoBajaProducto resultado, int quedan)
    {
        using var puesto = new PuestoDeTrabajo();
        var surtido = CrearSurtido();
        if (conRemesa)
        {
            // Ni dada de baja: la remesa se conserva con su historial (DEC-138).
            var id = Registrar(puesto, surtido, BaseDatosIntegracion.Unico("COD"));
            puesto.Servicio<LotesServicio>().DarDeBaja(id, 5, MotivoBaja.ErrorDeRegistro, null);
        }
        else
        {
            BaseDatosIntegracion.Escalar(
                "INSERT INTO dbo.TBL_CODIGOS_BARRAS (codigo, id_producto, tipo_medicamento) VALUES (@codigo, @producto, N'Generico');",
                ("@codigo", BaseDatosIntegracion.Unico("COD")),
                ("@producto", surtido.IdProducto));
        }

        Assert.Equal(resultado, puesto.Servicio<InventarioServicio>().DarDeBaja(surtido.IdProducto));
        Assert.Equal(quedan, Codigos(surtido.IdProducto));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0007")]
    [Trait("Tecnica", "T-002")]
    public void ElAdministradorCorrigeYQuitaUnCodigo()
    {
        using var puesto = new PuestoDeTrabajo();
        var inventario = puesto.Servicio<InventarioServicio>();
        var surtido = CrearSurtido();
        var codigo = BaseDatosIntegracion.Unico("COD");
        var corregido = BaseDatosIntegracion.Unico("COD");
        var id = Registrar(puesto, surtido, codigo);

        inventario.ActualizarCodigo(codigo, corregido, TipoMedicamento.Generico, null);

        var guardado = Assert.Single(inventario.CodigosDe(surtido.IdProducto));
        Assert.Equal((corregido, TipoMedicamento.Generico, null), (guardado.Codigo, guardado.Tipo, guardado.Marca));

        inventario.QuitarCodigo(corregido);

        // La remesa conserva su tipo y su marca: no guarda el código.
        Assert.Empty(inventario.CodigosDe(surtido.IdProducto));
        Assert.Equal(Marca, puesto.Servicio<LotesServicio>().Obtener(id).Marca);
    }

    [TheoryBaseDatos]
    [InlineData("Comercial", "CK_TBL_CODIGOS_BARRAS_marca")]
    [InlineData("Marca propia", "CK_TBL_CODIGOS_BARRAS_tipo_medicamento")]
    [Trait("Especificacion", "ESP-0007")]
    [Trait("Tecnica", "T-001")]
    public void LaBaseRechazaUnCodigoConTipoOMarcaQueNoCorresponden(string tipo, string restriccion)
    {
        var surtido = CrearSurtido();

        DatosDeRestricciones.Rechaza(restriccion, () => BaseDatosIntegracion.Escalar(
            "INSERT INTO dbo.TBL_CODIGOS_BARRAS (codigo, id_producto, tipo_medicamento) VALUES (@codigo, @producto, @tipo);",
            ("@codigo", BaseDatosIntegracion.Unico("COD")),
            ("@producto", surtido.IdProducto),
            ("@tipo", tipo)));
    }

    private static int Codigos(int idProducto) => DatosDeRestricciones.Filas("TBL_CODIGOS_BARRAS", "id_producto", idProducto);

    private static int Registrar(PuestoDeTrabajo puesto, Surtido surtido, string codigo) =>
        puesto.Servicio<LotesServicio>().Crear(
            surtido.IdProducto,
            surtido.IdProveedor,
            BaseDatosIntegracion.Unico("LOT"),
            Hoy.AddMonths(6),
            5,
            Hoy,
            TipoMedicamento.Comercial,
            Marca,
            codigo,
            new PreciosRemesa(surtido.Precio)).IdLote;

    private static void Actualizar(PuestoDeTrabajo puesto, Surtido surtido, int id, int stock, string codigo) =>
        puesto.Servicio<LotesServicio>().Actualizar(
            id,
            Remesa(id).Stock,
            surtido.IdProveedor,
            BaseDatosIntegracion.Unico("LOT"),
            Hoy.AddMonths(6),
            stock,
            TipoMedicamento.Comercial,
            Marca,
            codigo,
            new PreciosRemesa(surtido.Precio));
}
