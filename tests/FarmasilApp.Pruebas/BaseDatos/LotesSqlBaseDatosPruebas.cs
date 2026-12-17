using FarmasilApp.Modelo.Comun;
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

        EnTransaccion(lotes => lotes.Descontar(id, 2));

        Assert.Equal((3, "Disponible"), Leer(id));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void DescontarTodoElStockLaDejaAgotada()
    {
        var id = CrearRemesa(3, "Disponible", Hoy.AddMonths(6));

        EnTransaccion(lotes => lotes.Descontar(id, 3));

        Assert.Equal((0, "Agotado"), Leer(id));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void DescontarUnaRemesaBloqueadaLaMantieneBloqueada()
    {
        var id = CrearRemesa(4, "Bloqueado por devolucion", Hoy.AddMonths(6));

        EnTransaccion(lotes => lotes.Descontar(id, 4));

        Assert.Equal((0, "Bloqueado por devolucion"), Leer(id));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void DescontarMasQueElStockFallaSinCambiarNada()
    {
        var id = CrearRemesa(2, "Disponible", Hoy.AddMonths(6));

        var error = Assert.Throws<InvalidOperationException>(() => EnTransaccion(lotes => lotes.Descontar(id, 3)));

        Assert.Equal("La remesa no existe o no tiene existencias suficientes.", error.Message);
        Assert.Equal((2, "Disponible"), Leer(id));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void DescontarUnaRemesaInexistenteFalla()
    {
        var error = Assert.Throws<InvalidOperationException>(
            () => EnTransaccion(lotes => lotes.Descontar(int.MaxValue, 1)));

        Assert.Equal("La remesa no existe o no tiene existencias suficientes.", error.Message);
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void RestituirUnaRemesaAgotadaVigenteLaVuelveDisponible()
    {
        var id = CrearRemesa(0, "Agotado", Hoy.AddMonths(6));

        EnTransaccion(lotes => lotes.Restituir(id, 2));

        Assert.Equal((2, "Disponible"), Leer(id));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void RestituirUnaRemesaAgotadaVencidaLaDejaAgotada()
    {
        var id = CrearRemesa(0, "Agotado", Hoy.AddDays(-1));

        EnTransaccion(lotes => lotes.Restituir(id, 2));

        Assert.Equal((2, "Agotado"), Leer(id));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void RestituirUnaRemesaBloqueadaLaMantieneBloqueada()
    {
        var id = CrearRemesa(0, "Bloqueado por devolucion", Hoy.AddMonths(6));

        EnTransaccion(lotes => lotes.Restituir(id, 1));

        Assert.Equal((1, "Bloqueado por devolucion"), Leer(id));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void RestituirUnaRemesaInexistenteFalla()
    {
        var error = Assert.Throws<InvalidOperationException>(
            () => EnTransaccion(lotes => lotes.Restituir(int.MaxValue, 1)));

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
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-012")]
    public void SinLaTransaccionDeQuienLlamaNoEscribe()
    {
        var id = CrearRemesa(5, "Disponible", Hoy.AddMonths(6));
        var lotes = new LotesSql(
            new OpcionesBaseDatos(BaseDatosIntegracion.Cadena), new ContextoTransaccionSql(), TimeProvider.System);

        Assert.Throws<InvalidOperationException>(() => lotes.Descontar(id, 1));

        Assert.Equal((5, "Disponible"), Leer(id));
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
                (id_producto, numero_lote, fecha_vencimiento, stock_actual, estado_lote, fecha_ingreso, id_proveedor)
            OUTPUT INSERTED.id_lote
            VALUES (@producto, @numero, @vencimiento, @stock, @estado, @ingreso, @proveedor);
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
