using System.Data;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Persistencia.LOT;

/// <summary>
/// Implementación SQL real del contrato ILotes.
/// Las consultas abren su propia conexión.
/// Las escrituras deben participar en la transacción del módulo llamador (DEC-094).
/// </summary>
public sealed class LotesSql : ILotes
{
    private readonly OpcionesBaseDatos _opciones;
    private readonly ContextoTransaccionSql _contextoTransaccion;
    private readonly TimeProvider _reloj;

    private const string RemesaNoExiste =
        "La remesa indicada no existe.";

    public LotesSql(
        OpcionesBaseDatos opciones,
        ContextoTransaccionSql contextoTransaccion,
        TimeProvider reloj)
    {
        _opciones = opciones
            ?? throw new ArgumentNullException(nameof(opciones));

        _contextoTransaccion = contextoTransaccion
            ?? throw new ArgumentNullException(nameof(contextoTransaccion));

        _reloj = reloj
            ?? throw new ArgumentNullException(nameof(reloj));
    }

    private DateOnly Hoy =>
        DateOnly.FromDateTime(
            _reloj.GetLocalNow().DateTime);

    public IReadOnlyList<MedicamentoVendibleDto> MedicamentosVendibles()
    {
        // Las acciones se unen aparte: con el JOIN en la suma, las existencias contarían una vez por acción. El punto y coma
        // las separa sin ambigüedad, porque un nombre no lo admite (DEC-136).
        // El precio es el de la remesa que propone SugerirFefo: la primera en el mismo orden (DEC-135).
        // IX_TBL_LOTES_FEFO cubre todo lo que se lee de TBL_LOTES. Si se agrega otra columna, revisar el índice: ir a
        // buscarla a la remesa se interbloquea con una venta que la agota (DEC-119, OBS-064).
        const string sql = """
            WITH vendibles AS
            (
                SELECT p.id_producto,
                       p.nombre,
                       l.precio_unidad,
                       SUM(l.stock_actual) OVER (PARTITION BY p.id_producto) AS stock_vendible,
                       ROW_NUMBER() OVER (
                           PARTITION BY p.id_producto
                           ORDER BY l.fecha_vencimiento, l.id_lote) AS orden
                FROM dbo.TBL_PRODUCTOS AS p
                INNER JOIN dbo.TBL_LOTES AS l
                    ON l.id_producto = p.id_producto
                WHERE p.estado_producto = N'Disponible'
                  AND l.estado_lote = N'Disponible'
                  AND l.stock_actual > 0
                  AND l.fecha_vencimiento > @hoy
            )
            SELECT v.id_producto,
                   v.nombre,
                   acciones.nombres,
                   v.precio_unidad,
                   v.stock_vendible
            FROM vendibles AS v
            OUTER APPLY
            (
                SELECT STRING_AGG(CAST(a.nombre AS NVARCHAR(MAX)), N';') WITHIN GROUP (ORDER BY a.nombre) AS nombres
                FROM dbo.TBL_PRODUCTOS_ACCIONES AS pa
                INNER JOIN dbo.TBL_ACCIONES_TERAPEUTICAS AS a
                    ON a.id_accion = pa.id_accion
                WHERE pa.id_producto = v.id_producto
            ) AS acciones
            WHERE v.orden = 1
            ORDER BY v.id_producto;
            """;

        using var conexion =
            new SqlConnection(
                _opciones.CadenaConexion);

        using var comando =
            new SqlCommand(
                sql,
                conexion);

        comando.Parameters
            .Add("@hoy", SqlDbType.Date)
            .Value =
                Hoy.ToDateTime(
                    TimeOnly.MinValue);

        conexion.Open();

        using var lector =
            comando.ExecuteReader();

        var resultado =
            new List<MedicamentoVendibleDto>();

        while (lector.Read())
        {
            resultado.Add(
                new MedicamentoVendibleDto
                {
                    IdProducto =
                        lector.GetInt32(0),

                    Nombre =
                        lector.GetString(1),

                    AccionesTerapeuticas =
                        lector.IsDBNull(2) ? [] : lector.GetString(2).Split(';'),

                    PrecioUnidad =
                        lector.GetDecimal(3),

                    StockVendible =
                        lector.GetInt32(4),
                });
        }

        return resultado;
    }

    public IReadOnlyList<RemesaVendibleDto> SugerirFefo(
        int idProducto)
    {
        ArgumentOutOfRangeException
            .ThrowIfNegativeOrZero(
                idProducto);

        const string sql = $"""
            SELECT l.id_lote,
                   p.id_producto,
                   p.nombre,
                   l.numero_lote,
                   l.fecha_vencimiento,
                   l.stock_actual,
                   l.tipo_medicamento,
                   l.marca,
                   {PreciosSql.Columnas}
            FROM dbo.TBL_LOTES AS l
            INNER JOIN dbo.TBL_PRODUCTOS AS p
                ON p.id_producto = l.id_producto
            WHERE p.id_producto = @producto
              AND p.estado_producto = N'Disponible'
              AND l.estado_lote = N'Disponible'
              AND l.stock_actual > 0
              AND l.fecha_vencimiento > @hoy
            ORDER BY l.fecha_vencimiento,
                     l.id_lote;
            """;

        using var conexion =
            new SqlConnection(
                _opciones.CadenaConexion);

        using var comando =
            new SqlCommand(
                sql,
                conexion);

        comando.Parameters
            .Add("@producto", SqlDbType.Int)
            .Value =
                idProducto;

        comando.Parameters
            .Add("@hoy", SqlDbType.Date)
            .Value =
                Hoy.ToDateTime(
                    TimeOnly.MinValue);

        conexion.Open();

        using var lector =
            comando.ExecuteReader();

        var resultado =
            new List<RemesaVendibleDto>();

        while (lector.Read())
        {
            resultado.Add(
                new RemesaVendibleDto
                {
                    IdLote =
                        lector.GetInt32(0),

                    IdProducto =
                        lector.GetInt32(1),

                    NombreMedicamento =
                        lector.GetString(2),

                    NumeroLote =
                        lector.GetString(3),

                    FechaVencimiento =
                        DateOnly.FromDateTime(
                            lector.GetDateTime(4)),

                    StockActual =
                        lector.GetInt32(5),

                    Tipo =
                        TipoYMarcaSql.LeerTipo(lector, 6),

                    Marca =
                        TipoYMarcaSql.LeerMarca(lector, 7),

                    Presentaciones =
                        PreciosSql.Leer(lector, 8).Presentaciones(),
                });
        }

        return resultado;
    }

    public IReadOnlyList<DatosRemesaDto> DatosRemesas(
        IReadOnlyCollection<int> idsLote)
    {
        ArgumentNullException
            .ThrowIfNull(
                idsLote);

        foreach (var id in idsLote)
        {
            ArgumentOutOfRangeException
                .ThrowIfNegativeOrZero(
                    id);
        }

        var ids =
            idsLote
                .Distinct()
                .ToArray();

        if (ids.Length == 0)
        {
            return Array.Empty<DatosRemesaDto>();
        }

        var sql = $"""
            SELECT l.id_lote,
                   l.numero_lote,
                   l.fecha_vencimiento,
                   p.nombre,
                   l.id_proveedor,
                   l.estado_lote,
                   l.stock_actual,
                   l.id_producto,
                   l.tipo_medicamento,
                   l.marca,
                   {PreciosSql.Columnas}
            FROM dbo.TBL_LOTES AS l
            INNER JOIN dbo.TBL_PRODUCTOS AS p
                ON p.id_producto = l.id_producto
            WHERE l.id_lote IN {ListaDeIds.Subconsulta("@ids")};
            """;

        using var conexion =
            new SqlConnection(
                _opciones.CadenaConexion);

        using var comando =
            new SqlCommand(
                sql,
                conexion);

        // Un solo parámetro: con uno por remesa, la consulta falla desde 2099 (DEC-116, OBS-052).
        ListaDeIds.Agregar(
            comando,
            "@ids",
            ids);

        conexion.Open();

        using var lector =
            comando.ExecuteReader();

        var encontrados =
            new Dictionary<int, DatosRemesaDto>();

        while (lector.Read())
        {
            var remesa =
                LeerDatosRemesa(
                    lector);

            encontrados[remesa.IdLote] =
                remesa;
        }

        var resultado =
            new List<DatosRemesaDto>();

        foreach (var id in ids)
        {
            if (encontrados.TryGetValue(
                    id,
                    out var remesa))
            {
                resultado.Add(
                    remesa);
            }
        }

        return resultado;
    }

    public IReadOnlyList<DatosRemesaDto> RemesasDevolvibles(
        int idProveedor)
    {
        ArgumentOutOfRangeException
            .ThrowIfNegativeOrZero(
                idProveedor);

        const string sql = $"""
            SELECT l.id_lote,
                   l.numero_lote,
                   l.fecha_vencimiento,
                   p.nombre,
                   l.id_proveedor,
                   l.estado_lote,
                   l.stock_actual,
                   l.id_producto,
                   l.tipo_medicamento,
                   l.marca,
                   {PreciosSql.Columnas}
            FROM dbo.TBL_LOTES AS l
            INNER JOIN dbo.TBL_PRODUCTOS AS p
                ON p.id_producto = l.id_producto
            WHERE l.id_proveedor = @proveedor
              AND l.estado_lote IN (
                    N'Disponible',
                    N'Bloqueado por devolucion')
              AND l.stock_actual > 0
            ORDER BY l.fecha_vencimiento,
                     l.id_lote;
            """;

        using var conexion =
            new SqlConnection(
                _opciones.CadenaConexion);

        using var comando =
            new SqlCommand(
                sql,
                conexion);

        comando.Parameters
            .Add("@proveedor", SqlDbType.Int)
            .Value =
                idProveedor;

        conexion.Open();

        return LeerDatosRemesas(
            comando);
    }

    public IReadOnlyList<DatosRemesaDto> RemesasPorVencer(
        DateOnly fechaLimite)
    {
        const string sql = $"""
            SELECT l.id_lote,
                   l.numero_lote,
                   l.fecha_vencimiento,
                   p.nombre,
                   l.id_proveedor,
                   l.estado_lote,
                   l.stock_actual,
                   l.id_producto,
                   l.tipo_medicamento,
                   l.marca,
                   {PreciosSql.Columnas}
            FROM dbo.TBL_LOTES AS l
            INNER JOIN dbo.TBL_PRODUCTOS AS p
                ON p.id_producto = l.id_producto
            WHERE l.estado_lote = N'Disponible'
              AND l.stock_actual > 0
              AND l.fecha_vencimiento <= @limite
            ORDER BY l.fecha_vencimiento,
                     l.id_lote;
            """;

        using var conexion =
            new SqlConnection(
                _opciones.CadenaConexion);

        using var comando =
            new SqlCommand(
                sql,
                conexion);

        comando.Parameters
            .Add("@limite", SqlDbType.Date)
            .Value =
                fechaLimite.ToDateTime(
                    TimeOnly.MinValue);

        conexion.Open();

        return LeerDatosRemesas(
            comando);
    }

    public IReadOnlyList<DatosRemesaDto> RemesasDisponibles()
    {
        const string sql = $"""
            SELECT l.id_lote,
                   l.numero_lote,
                   l.fecha_vencimiento,
                   p.nombre,
                   l.id_proveedor,
                   l.estado_lote,
                   l.stock_actual,
                   l.id_producto,
                   l.tipo_medicamento,
                   l.marca,
                   {PreciosSql.Columnas}
            FROM dbo.TBL_LOTES AS l
            INNER JOIN dbo.TBL_PRODUCTOS AS p
                ON p.id_producto = l.id_producto
            WHERE l.estado_lote IN (
                    N'Disponible',
                    N'Bloqueado por devolucion')
              AND l.stock_actual > 0
            ORDER BY l.fecha_vencimiento,
                     l.id_lote;
            """;

        using var conexion =
            new SqlConnection(
                _opciones.CadenaConexion);

        using var comando =
            new SqlCommand(
                sql,
                conexion);

        conexion.Open();

        return LeerDatosRemesas(
            comando);
    }

    public decimal? Descontar(
        int idLote,
        int cantidad,
        TipoMovimientoLote tipo,
        int idUsuario)
    {
        ArgumentOutOfRangeException
            .ThrowIfNegativeOrZero(
                idLote);

        ArgumentOutOfRangeException
            .ThrowIfNegativeOrZero(
                cantidad);

        if (tipo is not (TipoMovimientoLote.Venta or TipoMovimientoLote.Devolucion))
        {
            throw new ArgumentException($"'{tipo}' no es una salida de la remesa.", nameof(tipo));
        }

        const string sinExistencias =
            "La remesa no existe o no tiene existencias suficientes.";

        var actual =
            _contextoTransaccion.ExigirActual();

        var fila =
            LeerParaEscribir(actual, idLote)
            ?? throw new InvalidOperationException(sinExistencias);

        if (fila.Stock < cantidad)
        {
            throw new InvalidOperationException(sinExistencias);
        }

        var stock = fila.Stock - cantidad;

        Escribir(
            actual,
            idLote,
            stock,
            ReglaEstadoRemesa.Derivar(
                fila.Estado,
                stock,
                fila.FechaVencimiento,
                Hoy));

        GuardarMovimiento(actual, idLote, fila, stock, tipo, idUsuario);

        return fila.CostoUnitario;
    }

    public void Restituir(
        int idLote,
        int cantidad,
        TipoMovimientoLote tipo,
        int idUsuario)
    {
        ArgumentOutOfRangeException
            .ThrowIfNegativeOrZero(
                idLote);

        ArgumentOutOfRangeException
            .ThrowIfNegativeOrZero(
                cantidad);

        if (tipo is not TipoMovimientoLote.Restitucion)
        {
            throw new ArgumentException($"'{tipo}' no es una restitución.", nameof(tipo));
        }

        var actual =
            _contextoTransaccion.ExigirActual();

        var fila =
            LeerParaEscribir(actual, idLote)
            ?? throw new InvalidOperationException(RemesaNoExiste);

        var stock = checked(fila.Stock + cantidad);

        Escribir(
            actual,
            idLote,
            stock,
            ReglaEstadoRemesa.Derivar(
                fila.Estado,
                stock,
                fila.FechaVencimiento,
                Hoy));

        GuardarMovimiento(actual, idLote, fila, stock, tipo, idUsuario);
    }

    // DEC-138: en la misma transacción que el stock. El costo no cambia con una salida ni con una restitución.
    private void GuardarMovimiento(
        (SqlConnection Conexion, SqlTransaction Transaccion) actual,
        int idLote,
        FilaRemesa antes,
        int stock,
        TipoMovimientoLote tipo,
        int idUsuario) =>
        MovimientosSql.Guardar(
            actual.Conexion,
            actual.Transaccion,
            idLote,
            new MovimientoRemesa(
                tipo, stock - antes.Stock, stock, antes.CostoUnitario, _reloj.GetLocalNow().DateTime, idUsuario));

    public RemesaReservadaDto? Reservar(
        int idLote)
    {
        ArgumentOutOfRangeException
            .ThrowIfNegativeOrZero(
                idLote);

        return LeerParaEscribir(_contextoTransaccion.ExigirActual(), idLote) is { } fila
            ? new RemesaReservadaDto(fila.FechaVencimiento, fila.Stock)
            : null;
    }

    public void Bloquear(
        int idLote)
    {
        ArgumentOutOfRangeException
            .ThrowIfNegativeOrZero(
                idLote);

        const string sql = """
            UPDATE dbo.TBL_LOTES
            SET estado_lote = N'Bloqueado por devolucion'
            WHERE id_lote = @id;
            """;

        var actual =
            _contextoTransaccion.ExigirActual();

        using var comando =
            new SqlCommand(
                sql,
                actual.Conexion,
                actual.Transaccion);

        comando.Parameters
            .Add("@id", SqlDbType.Int)
            .Value =
                idLote;

        if (comando.ExecuteNonQuery() != 1)
        {
            throw new InvalidOperationException(
                RemesaNoExiste);
        }
    }

    public void Liberar(
        int idLote)
    {
        ArgumentOutOfRangeException
            .ThrowIfNegativeOrZero(
                idLote);

        var actual =
            _contextoTransaccion.ExigirActual();

        var fila =
            LeerParaEscribir(actual, idLote)
            ?? throw new InvalidOperationException(RemesaNoExiste);

        Escribir(
            actual,
            idLote,
            fila.Stock,
            ReglaEstadoRemesa.AlLiberar(
                fila.Stock));
    }

    /// <summary>
    /// DEC-112: lee la fila con UPDLOCK en la transacción de quien llama (DEC-094), para que nadie la cambie
    /// entre esta lectura y <see cref="Escribir"/>. Devuelve <see langword="null"/> si la remesa no existe.
    /// </summary>
    private static FilaRemesa? LeerParaEscribir(
        (SqlConnection Conexion, SqlTransaction Transaccion) actual,
        int idLote)
    {
        const string sql = """
            SELECT stock_actual,
                   estado_lote,
                   fecha_vencimiento,
                   costo_unitario
            FROM dbo.TBL_LOTES WITH (UPDLOCK, ROWLOCK)
            WHERE id_lote = @id;
            """;

        using var comando =
            new SqlCommand(
                sql,
                actual.Conexion,
                actual.Transaccion);

        comando.Parameters
            .Add("@id", SqlDbType.Int)
            .Value =
                idLote;

        using var lector =
            comando.ExecuteReader();

        if (!lector.Read())
        {
            return null;
        }

        return new FilaRemesa(
            lector.GetInt32(0),
            EstadoDesdeBase(
                lector.GetString(1)),
            DateOnly.FromDateTime(
                lector.GetDateTime(2)),
            PreciosSql.LeerDecimal(lector, 3));
    }

    /// <summary>
    /// DEC-034 y DEC-112: el estado se guarda en la misma sentencia que el stock, ya calculado
    /// con <see cref="ReglaEstadoRemesa"/>.
    /// </summary>
    private static void Escribir(
        (SqlConnection Conexion, SqlTransaction Transaccion) actual,
        int idLote,
        int stock,
        EstadoLote estado)
    {
        const string sql = """
            UPDATE dbo.TBL_LOTES
            SET stock_actual = @stock,
                estado_lote = @estado
            WHERE id_lote = @id;
            """;

        using var comando =
            new SqlCommand(
                sql,
                actual.Conexion,
                actual.Transaccion);

        comando.Parameters
            .Add("@id", SqlDbType.Int)
            .Value =
                idLote;

        comando.Parameters
            .Add("@stock", SqlDbType.Int)
            .Value =
                stock;

        comando.Parameters
            .Add("@estado", SqlDbType.NVarChar, 25)
            .Value =
                EstadoParaBase(
                    estado);

        if (comando.ExecuteNonQuery() != 1)
        {
            throw new InvalidOperationException(
                RemesaNoExiste);
        }
    }

    private sealed record FilaRemesa(
        int Stock,
        EstadoLote Estado,
        DateOnly FechaVencimiento,
        decimal? CostoUnitario);

    private static IReadOnlyList<DatosRemesaDto> LeerDatosRemesas(
        SqlCommand comando)
    {
        using var lector =
            comando.ExecuteReader();

        var resultado =
            new List<DatosRemesaDto>();

        while (lector.Read())
        {
            resultado.Add(
                LeerDatosRemesa(
                    lector));
        }

        return resultado;
    }

    private static DatosRemesaDto LeerDatosRemesa(
        SqlDataReader lector)
    {
        return new DatosRemesaDto
        {
            IdLote =
                lector.GetInt32(0),

            NumeroLote =
                lector.GetString(1),

            FechaVencimiento =
                DateOnly.FromDateTime(
                    lector.GetDateTime(2)),

            NombreMedicamento =
                lector.GetString(3),

            IdProveedor =
                lector.GetInt32(4),

            EstadoLote =
                EstadoDesdeBase(
                    lector.GetString(5)),

            StockActual =
                lector.GetInt32(6),

            IdProducto =
                lector.GetInt32(7),

            Tipo =
                TipoYMarcaSql.LeerTipo(lector, 8),

            Marca =
                TipoYMarcaSql.LeerMarca(lector, 9),

            Presentaciones =
                PreciosSql.Leer(lector, 10).Presentaciones(),
        };
    }

    private static string EstadoParaBase(
        EstadoLote estado)
    {
        return estado switch
        {
            EstadoLote.Disponible =>
                "Disponible",

            EstadoLote.BloqueadoPorDevolucion =>
                "Bloqueado por devolucion",

            EstadoLote.Agotado =>
                "Agotado",

            _ =>
                throw new ArgumentOutOfRangeException(
                    nameof(estado)),
        };
    }

    private static EstadoLote EstadoDesdeBase(
        string estado)
    {
        return estado switch
        {
            "Disponible" =>
                EstadoLote.Disponible,

            "Bloqueado por devolucion" =>
                EstadoLote.BloqueadoPorDevolucion,

            "Agotado" =>
                EstadoLote.Agotado,

            _ =>
                throw new InvalidOperationException(
                    $"Estado de remesa desconocido: '{estado}'."),
        };
    }
}
