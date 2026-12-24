using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Globalization;

namespace FarmasilApp.Persistencia.INV;

/// <summary>
/// Persistencia del módulo de Inventario.
/// Todas las entradas se envían a SQL Server mediante parámetros.
/// </summary>
public sealed class InventarioRepositorio : IInventarioRepositorio
{
    private const int ErrorConflictoDeRestriccion = 547;
    private const string PuntoDeGuardado = "antes_baja_producto";

    private readonly OpcionesBaseDatos _opciones;
    private readonly ContextoTransaccionSql _contextoTransaccion;

    /// <summary>
    /// El contexto llega solo por inyección (DEC-094): trae la transacción de Lotes, que registra la remesa y su código de
    /// barras a la vez (DEC-137).
    /// </summary>
    public InventarioRepositorio(
        OpcionesBaseDatos opciones,
        ContextoTransaccionSql contextoTransaccion)
    {
        _opciones = opciones
            ?? throw new ArgumentNullException(nameof(opciones));

        _contextoTransaccion = contextoTransaccion
            ?? throw new ArgumentNullException(nameof(contextoTransaccion));
    }

    public IReadOnlyList<ProductoInventario> Consultar(
        string? busqueda,
        int? idProveedor,
        int? idAccion)
    {
        const string sql = """
            SELECT
                p.id_producto,
                p.nombre,
                p.estado_producto,
                p.id_proveedor,
                p.stock_minimo,
                COALESCE(s.stock_fisico, 0) AS stock_fisico
            FROM dbo.TBL_PRODUCTOS AS p
            LEFT JOIN dbo.VW_STOCK_FISICO AS s
                ON s.id_producto = p.id_producto
            WHERE
                (
                    @busqueda IS NULL
                    OR p.nombre LIKE '%' + @busquedaLike + '%' ESCAPE '\'
                    OR CONVERT(nvarchar(20), p.id_producto) = @busqueda
                )
                AND
                (
                    @idProveedor IS NULL
                    OR p.id_proveedor = @idProveedor
                )
                AND
                (
                    @idAccion IS NULL
                    OR EXISTS
                    (
                        SELECT 1
                        FROM dbo.TBL_PRODUCTOS_ACCIONES AS pa
                        WHERE pa.id_producto = p.id_producto
                          AND pa.id_accion = @idAccion
                    )
                )
            ORDER BY p.nombre, p.id_producto;
            """;

        var productos = new List<ProductoInventario>();

        using var conexion = Abrir();
        using var comando = new SqlCommand(sql, conexion);

        comando.Parameters.Add(
            new SqlParameter("@busqueda", SqlDbType.NVarChar, 100)
            {
                Value = (object?)busqueda ?? DBNull.Value
            });

        comando.Parameters.Add(
            new SqlParameter("@busquedaLike", SqlDbType.NVarChar, 400)
            {
                Value = busqueda is null
                    ? DBNull.Value
                    : EscaparLike(busqueda)
            });

        comando.Parameters.Add(
            new SqlParameter("@idProveedor", SqlDbType.Int)
            {
                Value = (object?)idProveedor ?? DBNull.Value
            });

        comando.Parameters.Add(
            new SqlParameter("@idAccion", SqlDbType.Int)
            {
                Value = (object?)idAccion ?? DBNull.Value
            });

        var acciones = AccionesPorProducto(conexion);

        using var lector = comando.ExecuteReader();

        while (lector.Read())
        {
            var idProducto = lector.GetInt32(
                lector.GetOrdinal("id_producto"));

            productos.Add(new ProductoInventario
            {
                IdProducto = idProducto,

                Nombre = lector.GetString(
                    lector.GetOrdinal("nombre")),

                AccionesTerapeuticas = acciones[idProducto].ToArray(),

                EstadoProducto = lector.GetString(
                    lector.GetOrdinal("estado_producto")),

                IdProveedor = lector.GetInt32(
                    lector.GetOrdinal("id_proveedor")),

                StockMinimo = lector.GetInt32(
                    lector.GetOrdinal("stock_minimo")),

                StockFisico = lector.GetInt32(
                    lector.GetOrdinal("stock_fisico"))
            });
        }

        return productos;
    }

    public IReadOnlyList<int> ObtenerProveedores()
    {
        const string sql = """
            SELECT DISTINCT id_proveedor
            FROM dbo.TBL_PRODUCTOS
            ORDER BY id_proveedor;
            """;

        var proveedores = new List<int>();

        using var conexion = Abrir();
        using var comando = new SqlCommand(sql, conexion);
        using var lector = comando.ExecuteReader();

        while (lector.Read())
        {
            proveedores.Add(lector.GetInt32(0));
        }

        return proveedores;
    }

    /// <summary>
    /// Todas las acciones de todos los productos, también las inactivas, por nombre. Se leen aparte porque unirlas a la
    /// consulta repetiría cada producto por cada acción suya.
    /// </summary>
    private static ILookup<int, AccionTerapeuticaDto> AccionesPorProducto(SqlConnection conexion)
    {
        const string sql = """
            SELECT a.id_accion, a.nombre, a.estado, pa.id_producto
            FROM dbo.TBL_PRODUCTOS_ACCIONES AS pa
            INNER JOIN dbo.TBL_ACCIONES_TERAPEUTICAS AS a
                ON a.id_accion = pa.id_accion
            ORDER BY a.nombre;
            """;

        using var comando = new SqlCommand(sql, conexion);
        using var lector = comando.ExecuteReader();

        var acciones = new List<(int IdProducto, AccionTerapeuticaDto Accion)>();

        while (lector.Read())
        {
            acciones.Add((lector.GetInt32(3), LeerAccion(lector)));
        }

        return acciones.ToLookup(par => par.IdProducto, par => par.Accion);
    }

    private static AccionTerapeuticaDto LeerAccion(SqlDataReader lector) => new()
    {
        IdAccion = lector.GetInt32(0),
        Nombre = lector.GetString(1),
        Estado = Enum.Parse<EstadoRegistro>(lector.GetString(2)),
    };

    public IReadOnlyList<AccionTerapeuticaDto> ObtenerAccionesTerapeuticas()
    {
        const string sql = """
            SELECT a.id_accion, a.nombre, a.estado
            FROM dbo.TBL_ACCIONES_TERAPEUTICAS AS a
            WHERE EXISTS (SELECT 1 FROM dbo.TBL_PRODUCTOS_ACCIONES AS pa WHERE pa.id_accion = a.id_accion)
            ORDER BY a.nombre;
            """;

        var acciones = new List<AccionTerapeuticaDto>();

        using var conexion = Abrir();
        using var comando = new SqlCommand(sql, conexion);
        using var lector = comando.ExecuteReader();

        while (lector.Read())
        {
            acciones.Add(LeerAccion(lector));
        }

        return acciones;
    }

    /// <summary>
    /// ESP-0005. Registra el producto como Disponible y devuelve
    /// el identificador generado por SQL Server.
    /// </summary>
    public int Crear(ProductoEscritura producto)
    {
        ArgumentNullException.ThrowIfNull(producto);

        const string sql = """
            INSERT INTO dbo.TBL_PRODUCTOS
                (
                    nombre,
                    estado_producto,
                    id_proveedor,
                    stock_minimo
                )
            OUTPUT INSERTED.id_producto
            VALUES
                (
                    @nombre,
                    N'Disponible',
                    @idProveedor,
                    @stockMinimo
                );
            """;

        using var conexion = Abrir();
        using var transaccion = conexion.BeginTransaction();
        using var comando = new SqlCommand(sql, conexion, transaccion);

        AgregarParametrosProducto(comando, producto);

        var resultado = comando.ExecuteScalar();

        if (resultado is null || resultado is DBNull)
        {
            throw new InvalidOperationException(
                "SQL Server no devolvió el identificador del producto creado.");
        }

        var idProducto = Convert.ToInt32(
            resultado,
            CultureInfo.InvariantCulture);

        GuardarAcciones(conexion, transaccion, idProducto, producto.IdsAcciones);

        transaccion.Commit();

        return idProducto;
    }

    /// <summary>
    /// ESP-0007. Actualiza solamente los datos editables.
    /// El identificador y las referencias existentes permanecen intactos.
    /// </summary>
    public void Actualizar(
        int idProducto,
        ProductoEscritura producto)
    {
        ArgumentNullException.ThrowIfNull(producto);

        const string sql = """
            UPDATE dbo.TBL_PRODUCTOS
            SET nombre = @nombre,
                id_proveedor = @idProveedor,
                stock_minimo = @stockMinimo
            WHERE id_producto = @idProducto;
            """;

        using var conexion = Abrir();
        using var transaccion = conexion.BeginTransaction();
        using var comando = new SqlCommand(sql, conexion, transaccion);

        comando.Parameters.Add(
            new SqlParameter("@idProducto", SqlDbType.Int)
            {
                Value = idProducto
            });

        AgregarParametrosProducto(comando, producto);

        var filas = comando.ExecuteNonQuery();

        if (filas != 1)
        {
            throw new InvalidOperationException(
                $"El producto {idProducto} no existe.");
        }

        GuardarAcciones(conexion, transaccion, idProducto, producto.IdsAcciones);

        transaccion.Commit();
    }

    /// <summary>
    /// Deja al producto con esas acciones (DEC-136). Las que ya tenía se conservan aunque estén inactivas; una nueva debe
    /// estar activa. La fila del producto ya está reservada por la escritura de quien llama.
    /// </summary>
    private static void GuardarAcciones(
        SqlConnection conexion,
        SqlTransaction transaccion,
        int idProducto,
        IReadOnlyCollection<int> idsAcciones)
    {
        var actuales = new HashSet<int>();

        using (var leer = ComandoDeAccion(
                   "SELECT id_accion FROM dbo.TBL_PRODUCTOS_ACCIONES WHERE id_producto = @idProducto;"))
        using (var lector = leer.ExecuteReader())
        {
            while (lector.Read())
            {
                actuales.Add(lector.GetInt32(0));
            }
        }

        foreach (var idAccion in actuales.Except(idsAcciones))
        {
            using var quitar = ComandoDeAccion(
                "DELETE FROM dbo.TBL_PRODUCTOS_ACCIONES WHERE id_producto = @idProducto AND id_accion = @idAccion;",
                idAccion);
            quitar.ExecuteNonQuery();
        }

        foreach (var idAccion in idsAcciones.Except(actuales).Order())
        {
            ExigirAccionActiva(idAccion);

            using var agregar = ComandoDeAccion(
                "INSERT INTO dbo.TBL_PRODUCTOS_ACCIONES (id_producto, id_accion) VALUES (@idProducto, @idAccion);",
                idAccion);
            agregar.ExecuteNonQuery();
        }

        // HOLDLOCK: nadie la desactiva hasta que termine la transacción.
        void ExigirAccionActiva(int idAccion)
        {
            using var comando = ComandoDeAccion(
                """
                SELECT id_accion, nombre, estado
                FROM dbo.TBL_ACCIONES_TERAPEUTICAS WITH (HOLDLOCK)
                WHERE id_accion = @idAccion;
                """,
                idAccion);
            using var lector = comando.ExecuteReader();

            if (!lector.Read())
            {
                throw new InvalidOperationException($"La acción terapéutica {idAccion} no existe.");
            }

            if (LeerAccion(lector) is { Estado: not EstadoRegistro.Activo } accion)
            {
                throw new ReglaDeNegocioException(MensajesAccionesTerapeuticas.Inactiva(accion.Nombre));
            }
        }

        SqlCommand ComandoDeAccion(string sql, int? idAccion = null)
        {
            var comando = new SqlCommand(sql, conexion, transaccion);
            comando.Parameters.Add("@idProducto", SqlDbType.Int).Value = idProducto;

            if (idAccion is { } id)
            {
                comando.Parameters.Add("@idAccion", SqlDbType.Int).Value = id;
            }

            return comando;
        }
    }

    /// <summary>
    /// ESP-0008. Baja condicional según DEC-009 y DEC-029 (VP-B).
    /// Primero intenta el borrado físico. Si una clave foránea lo impide
    /// mediante el error 547 y la transacción sigue confirmable, vuelve
    /// al punto de guardado y marca el producto como Descontinuado.
    /// Los códigos de barras y las acciones se borran con el producto (ON DELETE CASCADE); si queda Descontinuado, se
    /// conservan (DEC-136, DEC-137).
    /// </summary>
    public ResultadoBajaProducto DarDeBaja(int idProducto)
    {
        const string sqlBorrar = """
            DELETE FROM dbo.TBL_PRODUCTOS
            WHERE id_producto = @idProducto;
            """;

        const string sqlDescontinuar = """
            UPDATE dbo.TBL_PRODUCTOS
            SET estado_producto = N'Descontinuado'
            WHERE id_producto = @idProducto;
            """;

        using var conexion = Abrir();

        using (var xactAbort =
               new SqlCommand("SET XACT_ABORT OFF;", conexion))
        {
            xactAbort.ExecuteNonQuery();
        }

        using var transaccion = conexion.BeginTransaction();

        transaccion.Save(PuntoDeGuardado);

        try
        {
            using var borrar =
                new SqlCommand(sqlBorrar, conexion, transaccion);

            borrar.Parameters.Add(
                new SqlParameter("@idProducto", SqlDbType.Int)
                {
                    Value = idProducto
                });

            if (borrar.ExecuteNonQuery() != 1)
            {
                throw new InvalidOperationException(
                    $"El producto {idProducto} no existe.");
            }

            transaccion.Commit();

            return ResultadoBajaProducto.Eliminado;
        }
        catch (SqlException ex)
            when (ex.Number == ErrorConflictoDeRestriccion)
        {
            if (EstadoDeLaTransaccion(
                    conexion,
                    transaccion) != 1)
            {
                transaccion.Rollback();

                throw new InvalidOperationException(
                    $"La baja del producto {idProducto} no se pudo completar: " +
                    "la transacción quedó no confirmable.",
                    ex);
            }

            transaccion.Rollback(PuntoDeGuardado);

            using var descontinuar =
                new SqlCommand(
                    sqlDescontinuar,
                    conexion,
                    transaccion);

            descontinuar.Parameters.Add(
                new SqlParameter("@idProducto", SqlDbType.Int)
                {
                    Value = idProducto
                });

            if (descontinuar.ExecuteNonQuery() != 1)
            {
                throw new InvalidOperationException(
                    $"El producto {idProducto} no existe.");
            }

            transaccion.Commit();

            return ResultadoBajaProducto.Descontinuado;
        }
    }

    public IReadOnlyList<CodigoBarrasDto> CodigosDe(int idProducto)
    {
        const string sql = SelectCodigos + """

            WHERE c.id_producto = @idProducto
            ORDER BY c.tipo_medicamento DESC, c.marca, c.codigo;
            """;

        using var conexion = Abrir();
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@idProducto", SqlDbType.Int).Value = idProducto;
        using var lector = comando.ExecuteReader();

        var codigos = new List<CodigoBarrasDto>();

        while (lector.Read())
        {
            codigos.Add(LeerCodigo(lector));
        }

        return codigos;
    }

    public CodigoBarrasDto? BuscarCodigo(string codigo)
    {
        using var conexion = Abrir();
        using var comando = new SqlCommand(SelectCodigos + " WHERE c.codigo = @codigo;", conexion);
        return LeerCodigo(comando, codigo);
    }

    public CodigoBarrasDto? ReservarCodigo(string codigo)
    {
        // HOLDLOCK retiene también el hueco de un código que todavía no existe: dos registros a la vez no lo duplican.
        const string sql = """
            SELECT c.codigo, c.id_producto, p.nombre, c.tipo_medicamento, c.marca
            FROM dbo.TBL_CODIGOS_BARRAS AS c WITH (UPDLOCK, HOLDLOCK)
            INNER JOIN dbo.TBL_PRODUCTOS AS p
                ON p.id_producto = c.id_producto
            WHERE c.codigo = @codigo;
            """;

        var actual = _contextoTransaccion.ExigirActual();
        using var comando = new SqlCommand(sql, actual.Conexion, actual.Transaccion);
        return LeerCodigo(comando, codigo);
    }

    public void AgregarCodigo(string codigo, int idProducto, TipoMedicamento tipo, string? marca)
    {
        const string sql = """
            INSERT INTO dbo.TBL_CODIGOS_BARRAS (codigo, id_producto, tipo_medicamento, marca)
            VALUES (@codigo, @idProducto, @tipoMedicamento, @marca);
            """;

        var actual = _contextoTransaccion.ExigirActual();
        using var comando = new SqlCommand(sql, actual.Conexion, actual.Transaccion);
        AgregarCodigo(comando, "@codigo", codigo);
        comando.Parameters.Add("@idProducto", SqlDbType.Int).Value = idProducto;
        TipoYMarcaSql.Agregar(comando, tipo, marca);
        comando.ExecuteNonQuery();
    }

    public bool ActualizarCodigo(string codigo, string codigoNuevo, TipoMedicamento tipo, string? marca)
    {
        const string sql = """
            UPDATE dbo.TBL_CODIGOS_BARRAS
            SET codigo = @codigoNuevo,
                tipo_medicamento = @tipoMedicamento,
                marca = @marca
            WHERE codigo = @codigo;
            """;

        using var conexion = Abrir();
        using var comando = new SqlCommand(sql, conexion);
        AgregarCodigo(comando, "@codigo", codigo);
        AgregarCodigo(comando, "@codigoNuevo", codigoNuevo);
        TipoYMarcaSql.Agregar(comando, tipo, marca);
        return comando.ExecuteNonQuery() == 1;
    }

    public bool QuitarCodigo(string codigo)
    {
        using var conexion = Abrir();
        using var comando = new SqlCommand("DELETE FROM dbo.TBL_CODIGOS_BARRAS WHERE codigo = @codigo;", conexion);
        AgregarCodigo(comando, "@codigo", codigo);
        return comando.ExecuteNonQuery() == 1;
    }

    private const string SelectCodigos = """
        SELECT c.codigo, c.id_producto, p.nombre, c.tipo_medicamento, c.marca
        FROM dbo.TBL_CODIGOS_BARRAS AS c
        INNER JOIN dbo.TBL_PRODUCTOS AS p
            ON p.id_producto = c.id_producto
        """;

    private static void AgregarCodigo(SqlCommand comando, string parametro, string codigo) =>
        comando.Parameters.Add(parametro, SqlDbType.NVarChar, ReglaCodigoBarras.LongitudMaxima).Value = codigo;

    private static CodigoBarrasDto? LeerCodigo(SqlCommand comando, string codigo)
    {
        AgregarCodigo(comando, "@codigo", codigo);
        using var lector = comando.ExecuteReader();
        return lector.Read() ? LeerCodigo(lector) : null;
    }

    private static CodigoBarrasDto LeerCodigo(SqlDataReader lector) => new()
    {
        Codigo = lector.GetString(0),
        IdProducto = lector.GetInt32(1),
        NombreMedicamento = lector.GetString(2),
        Tipo = TipoYMarcaSql.LeerTipo(lector, 3),
        Marca = TipoYMarcaSql.LeerMarca(lector, 4),
    };

    private SqlConnection Abrir()
    {
        var conexion =
            new SqlConnection(_opciones.CadenaConexion);

        conexion.Open();

        return conexion;
    }

    private static void AgregarParametrosProducto(
        SqlCommand comando,
        ProductoEscritura producto)
    {
        comando.Parameters.Add(
            new SqlParameter(
                "@nombre",
                SqlDbType.NVarChar,
                InventarioServicio.LongitudMaximaNombre)
            {
                Value = producto.Nombre
            });

        comando.Parameters.Add(
            new SqlParameter(
                "@idProveedor",
                SqlDbType.Int)
            {
                Value = producto.IdProveedor
            });

        comando.Parameters.Add(
            new SqlParameter(
                "@stockMinimo",
                SqlDbType.Int)
            {
                Value = producto.StockMinimo
            });
    }

    private static int EstadoDeLaTransaccion(
        SqlConnection conexion,
        SqlTransaction transaccion)
    {
        using var comando =
            new SqlCommand(
                "SELECT XACT_STATE();",
                conexion,
                transaccion);

        return Convert.ToInt32(
            comando.ExecuteScalar(),
            CultureInfo.InvariantCulture);
    }

    private static string EscaparLike(string valor)
    {
        return valor
            .Replace(@"\", @"\\")
            .Replace("%", @"\%")
            .Replace("_", @"\_")
            .Replace("[", @"\[");
    }
}
