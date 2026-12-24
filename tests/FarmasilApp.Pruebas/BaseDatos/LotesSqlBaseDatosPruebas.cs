using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.LOT;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Pruebas.BaseDatos;

/// <summary>
/// DEC-112 y DEC-113, contra SQL Server: las escrituras de <see cref="LotesSql"/> leen la remesa con UPDLOCK en la
/// transacción de quien llama, calculan el estado con <c>ReglaEstadoRemesa</c> y guardan stock y estado en una sola
/// sentencia, sin saltar el CHECK estado/stock. Cada prueba inserta su propia remesa, con un número de lote único.
/// </summary>
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
public sealed class LotesSqlBaseDatosPruebas
{
    private static DateOnly Hoy => DateOnly.FromDateTime(TimeProvider.System.GetLocalNow().DateTime);

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void DescontarParteDelStockConservaDisponible()
    {
        var id = CrearRemesa(5, "Disponible", Hoy.AddMonths(6));

        EnTransaccion(lotes => lotes.Descontar(id, 2, TipoMovimientoLote.Venta, 1));

        Assert.Equal((3, "Disponible"), Leer(id));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void DescontarTodoElStockLaDejaAgotada()
    {
        var id = CrearRemesa(3, "Disponible", Hoy.AddMonths(6));

        EnTransaccion(lotes => lotes.Descontar(id, 3, TipoMovimientoLote.Venta, 1));

        Assert.Equal((0, "Agotado"), Leer(id));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void DescontarUnaRemesaBloqueadaLaMantieneBloqueada()
    {
        var id = CrearRemesa(4, "Bloqueado por devolucion", Hoy.AddMonths(6));

        EnTransaccion(lotes => lotes.Descontar(id, 4, TipoMovimientoLote.Venta, 1));

        Assert.Equal((0, "Bloqueado por devolucion"), Leer(id));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void DescontarMasQueElStockFallaSinCambiarNada()
    {
        var id = CrearRemesa(2, "Disponible", Hoy.AddMonths(6));

        var error = Assert.Throws<InvalidOperationException>(() => EnTransaccion(lotes => lotes.Descontar(id, 3, TipoMovimientoLote.Venta, 1)));

        Assert.Equal("La remesa no existe o no tiene existencias suficientes.", error.Message);
        Assert.Equal((2, "Disponible"), Leer(id));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void DescontarUnaRemesaInexistenteFalla()
    {
        var error = Assert.Throws<InvalidOperationException>(
            () => EnTransaccion(lotes => lotes.Descontar(int.MaxValue, 1, TipoMovimientoLote.Venta, 1)));

        Assert.Equal("La remesa no existe o no tiene existencias suficientes.", error.Message);
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void RestituirUnaRemesaAgotadaVigenteLaVuelveDisponible()
    {
        var id = CrearRemesa(0, "Agotado", Hoy.AddMonths(6));

        EnTransaccion(lotes => lotes.Restituir(id, 2, TipoMovimientoLote.Restitucion, 1));

        Assert.Equal((2, "Disponible"), Leer(id));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void RestituirUnaRemesaAgotadaVencidaLaDejaAgotada()
    {
        var id = CrearRemesa(0, "Agotado", Hoy.AddDays(-1));

        EnTransaccion(lotes => lotes.Restituir(id, 2, TipoMovimientoLote.Restitucion, 1));

        Assert.Equal((2, "Agotado"), Leer(id));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void RestituirUnaRemesaBloqueadaLaMantieneBloqueada()
    {
        var id = CrearRemesa(0, "Bloqueado por devolucion", Hoy.AddMonths(6));

        EnTransaccion(lotes => lotes.Restituir(id, 1, TipoMovimientoLote.Restitucion, 1));

        Assert.Equal((1, "Bloqueado por devolucion"), Leer(id));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void RestituirUnaRemesaInexistenteFalla()
    {
        var error = Assert.Throws<InvalidOperationException>(
            () => EnTransaccion(lotes => lotes.Restituir(int.MaxValue, 1, TipoMovimientoLote.Restitucion, 1)));

        Assert.Equal("La remesa indicada no existe.", error.Message);
    }

    [TheoryBaseDatos]
    [InlineData(3, "Disponible")]
    [InlineData(0, "Agotado")]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void LiberarDejaElEstadoSegunElStock(int stock, string esperado)
    {
        var id = CrearRemesa(stock, "Bloqueado por devolucion", Hoy.AddMonths(6));

        EnTransaccion(lotes => lotes.Liberar(id));

        Assert.Equal((stock, esperado), Leer(id));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Tecnica", "T-012")]
    public void ReservarDevuelveElVencimientoYElStockYNoCambiaLaRemesa()
    {
        var id = CrearRemesa(5, "Bloqueado por devolucion", Hoy.AddMonths(6));

        EnTransaccion(lotes =>
        {
            Assert.Equal(new RemesaReservadaDto(Hoy.AddMonths(6), 5), lotes.Reservar(id));
            Assert.Null(lotes.Reservar(int.MaxValue));
            Assert.Throws<ArgumentOutOfRangeException>(() => lotes.Reservar(0));
        });

        Assert.Equal((5, "Bloqueado por devolucion"), Leer(id));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void SinLaTransaccionDeQuienLlamaNoEscribe()
    {
        var id = CrearRemesa(5, "Disponible", Hoy.AddMonths(6));
        var lotes = new LotesSql(
            new OpcionesBaseDatos(BaseDatosIntegracion.Cadena), new ContextoTransaccionSql(), TimeProvider.System);

        Assert.Throws<InvalidOperationException>(() => lotes.Descontar(id, 1, TipoMovimientoLote.Venta, 1));
        Assert.Throws<InvalidOperationException>(() => lotes.Reservar(id));

        Assert.Equal((5, "Disponible"), Leer(id));
    }

    /// <summary>DEC-138: cada operación deja solo los movimientos que le corresponden.</summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0057")]
    [Trait("Tecnica", "T-001")]
    public void UnTipoDeMovimientoQueNoCorrespondeSeRechaza()
    {
        var id = CrearRemesa(5, "Disponible", Hoy.AddMonths(6));

        EnTransaccion(lotes =>
        {
            Assert.Throws<ArgumentException>(() => lotes.Descontar(id, 1, TipoMovimientoLote.Baja, 1));
            Assert.Throws<ArgumentException>(() => lotes.Restituir(id, 1, TipoMovimientoLote.Ingreso, 1));
        });

        Assert.Equal((5, "Disponible"), Leer(id));
    }

    /// <summary>Solo se vende lo Disponible, con stock y que vence después de hoy, primero lo que vence antes (DEC-033).</summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0001")]
    [Trait("Tecnica", "T-001")]
    public void SoloLasRemesasVendiblesSeSugierenDeLaPrimeraEnVencerALaUltima()
    {
        var r = CrearRemesasDeTodosLosEstados();

        Assert.Equal(new[] { r.Proxima, r.Media, r.Lejana }, Lectura.SugerirFefo(r.Surtido.IdProducto).Select(x => x.IdLote));
        Assert.Equal(
            9, Assert.Single(Lectura.MedicamentosVendibles(), m => m.IdProducto == r.Surtido.IdProducto).StockVendible);

        BaseDatosIntegracion.Escalar(
            "UPDATE dbo.TBL_PRODUCTOS SET estado_producto = N'Descontinuado' WHERE id_producto = @id;",
            ("@id", r.Surtido.IdProducto));

        Assert.Empty(Lectura.SugerirFefo(r.Surtido.IdProducto));
        Assert.DoesNotContain(Lectura.MedicamentosVendibles(), m => m.IdProducto == r.Surtido.IdProducto);
    }

    /// <summary>DEC-136: unir las acciones no cuenta las existencias una vez por cada una.</summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0001")]
    [Trait("Tecnica", "T-006")]
    public void VariasAccionesNoMultiplicanElStockVendible()
    {
        var surtido = DatosIntegracion.CrearSurtido();
        DatosIntegracion.AsignarAccion(surtido.IdProducto, "Antipiretico");
        DatosIntegracion.CrearRemesa(surtido, 5);
        DatosIntegracion.CrearRemesa(surtido, 3, DatosIntegracion.Hoy.AddMonths(8));

        var medicamento = Assert.Single(Lectura.MedicamentosVendibles(), m => m.IdProducto == surtido.IdProducto);

        Assert.Equal(8, medicamento.StockVendible);
        Assert.Equal(["Analgesico", "Antipiretico"], medicamento.AccionesTerapeuticas);
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0014")]
    [Trait("Especificacion", "ESP-0025")]
    [Trait("Tecnica", "T-001")]
    public void SeDevuelveYSeRetiraTodoLoQueTieneStockAunqueEsteVencidoOBloqueado()
    {
        var r = CrearRemesasDeTodosLosEstados();
        var esperadas = new[] { r.Vencida, r.VenceHoy, r.Proxima, r.Bloqueada, r.Media, r.Lejana };

        Assert.Equal(esperadas, Lectura.RemesasDevolvibles(r.Surtido.IdProveedor).Select(x => x.IdLote));
        Assert.Equal(
            esperadas,
            Lectura.RemesasDisponibles().Where(x => x.IdProveedor == r.Surtido.IdProveedor).Select(x => x.IdLote));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0013")]
    [Trait("Tecnica", "T-001")]
    public void PorVencerIncluyeLaFechaLimiteYLoVencidoPeroNoLoBloqueadoNiLoAgotado()
    {
        var r = CrearRemesasDeTodosLosEstados();

        int[] PorVencer(DateOnly limite) => Lectura.RemesasPorVencer(limite)
            .Where(x => x.IdProveedor == r.Surtido.IdProveedor).Select(x => x.IdLote).ToArray();

        Assert.Equal(new[] { r.Vencida, r.VenceHoy, r.Proxima }, PorVencer(Hoy.AddMonths(2)));
        Assert.Equal(new[] { r.Vencida, r.VenceHoy }, PorVencer(Hoy.AddMonths(2).AddDays(-1)));
    }

    private static LotesSql Lectura =>
        new(new OpcionesBaseDatos(BaseDatosIntegracion.Cadena), new ContextoTransaccionSql(), TimeProvider.System);

    /// <summary>Un medicamento con una remesa en cada situación, creadas sin orden de vencimiento.</summary>
    private static (Surtido Surtido, int Lejana, int Proxima, int Media, int Vencida, int VenceHoy, int Bloqueada)
        CrearRemesasDeTodosLosEstados()
    {
        var surtido = DatosIntegracion.CrearSurtido();
        DatosIntegracion.CrearRemesa(surtido, 0, Hoy.AddMonths(1), DatosIntegracion.Agotado);
        return (
            surtido,
            DatosIntegracion.CrearRemesa(surtido, 4, Hoy.AddMonths(8)),
            DatosIntegracion.CrearRemesa(surtido, 3, Hoy.AddMonths(2)),
            DatosIntegracion.CrearRemesa(surtido, 2, Hoy.AddMonths(4)),
            DatosIntegracion.CrearRemesa(surtido, 9, Hoy.AddDays(-1)),
            DatosIntegracion.CrearRemesa(surtido, 9, Hoy),
            DatosIntegracion.CrearRemesa(surtido, 9, Hoy.AddMonths(3), DatosIntegracion.Bloqueada));
    }

    /// <summary>
    /// DEC-116 y OBS-052: con un parámetro por remesa, SQL Server rechazaba la consulta desde 2099 identificadores.
    /// </summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0002")]
    [Trait("Tecnica", "T-003")]
    public void DatosRemesasAdmiteMasDe2100IdentificadoresYConservaSuOrden()
    {
        var primera = CrearRemesa(5, "Disponible", Hoy.AddMonths(6));
        var segunda = CrearRemesa(0, "Agotado", Hoy.AddMonths(6));
        var lotes = new LotesSql(
            new OpcionesBaseDatos(BaseDatosIntegracion.Cadena), new ContextoTransaccionSql(), TimeProvider.System);

        // Los demás identificadores no existen: se omiten sin error, como con una lista corta.
        var inexistentes = Enumerable.Range(int.MaxValue - 2500, 2500);
        var remesas = lotes.DatosRemesas(inexistentes.Prepend(segunda).Append(primera).Append(segunda).ToArray());

        Assert.Equal(new[] { segunda, primera }, remesas.Select(r => r.IdLote));
        Assert.Equal(new[] { 0, 5 }, remesas.Select(r => r.StockActual));
    }

    /// <summary>
    /// Como hace un módulo llamador (DEC-094): abre su conexión y transacción, las presta a <see cref="LotesSql"/>
    /// y confirma solo si la operación termina sin error.
    /// </summary>
    private static void EnTransaccion(Action<LotesSql> operacion)
    {
        var contexto = new ContextoTransaccionSql();
        var lotes = new LotesSql(new OpcionesBaseDatos(BaseDatosIntegracion.Cadena), contexto, TimeProvider.System);

        using var conexion = BaseDatosIntegracion.Abrir();
        using var transaccion = conexion.BeginTransaction();

        using (contexto.Establecer(conexion, transaccion))
        {
            operacion(lotes);
        }

        transaccion.Commit();
    }

    private static int CrearRemesa(int stock, string estado, DateOnly vencimiento)
    {
        const string sql = """
            INSERT INTO dbo.TBL_LOTES
                (id_producto, numero_lote, fecha_vencimiento, stock_actual, estado_lote, fecha_ingreso, id_proveedor,
                 tipo_medicamento, marca, precio_unidad)
            OUTPUT INSERTED.id_lote
            VALUES (@producto, @numero, @vencimiento, @stock, @estado, @ingreso, @proveedor, N'Generico', NULL, 1);
            """;

        return (int)BaseDatosIntegracion.Escalar(
            sql,
            ("@producto", BaseDatosIntegracion.IdProductoSemilla),
            ("@numero", BaseDatosIntegracion.Unico("INT")),
            ("@vencimiento", vencimiento.ToDateTime(TimeOnly.MinValue)),
            ("@stock", stock),
            ("@estado", estado),
            ("@ingreso", Hoy.AddMonths(-1).ToDateTime(TimeOnly.MinValue)),
            ("@proveedor", BaseDatosIntegracion.IdProveedorSemilla))!;
    }

    private static (int Stock, string Estado) Leer(int idLote)
    {
        using var conexion = BaseDatosIntegracion.Abrir();
        using var comando = new SqlCommand(
            "SELECT stock_actual, estado_lote FROM dbo.TBL_LOTES WHERE id_lote = @id;", conexion);
        comando.Parameters.AddWithValue("@id", idLote);

        using var lector = comando.ExecuteReader();
        Assert.True(lector.Read(), $"La remesa {idLote} no existe.");
        return (lector.GetInt32(0), lector.GetString(1));
    }
}
