using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Pruebas.CargaDeDatos;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Pruebas.BaseDatos;

/// <summary>
/// DEC-115, contra SQL Server: <c>cargar_datos.ps1</c> carga la plantilla en una base creada con
/// <c>recrear.ps1 -SinDatosPrueba</c>, todo o nada, y después ninguno de los dos scripts la pisa. Usa una base propia,
/// porque la de DEC-113 necesita las filas semilla; cada prueba la crea y la borra.
/// </summary>
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
public sealed class CargaDeDatosBaseDatosPruebas : IDisposable
{
    private const string Base = "DB_FARMASIL_CARGA" + BaseDatosIntegracion.SufijoBase;
    private const string Administradora = "dueña_prueba";
    private const string Contrasena = "Contraseña de prueba, Ñandú 1";

    public void Dispose()
    {
        if (BaseDatosIntegracion.CadenaDefinida is not null)
        {
            BorrarBase();
        }
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0041")]
    [Trait("Tecnica", "T-012")]
    public void CargaLaPlantillaYDespuesNingunScriptPisaLosDatos()
    {
        CrearBaseVacia();
        using var plantilla = PlantillaDePrueba.Valida();

        var (codigo, salida) = Cargar(plantilla);

        Assert.True(codigo == 0, salida);
        Assert.DoesNotContain(Contrasena, salida, StringComparison.Ordinal);

        Assert.Equal(
            ["20100000001|Droguería Ñusta SAC|054000111|Activo", "20100000002|Distribuidora Sur SAC||Activo"],
            Filas("SELECT CONCAT_WS('|', ruc, razon_social, ISNULL(telefono, ''), estado) FROM dbo.TBL_PROVEEDORES ORDER BY ruc;"));
        Assert.Equal(
            [
                "Jarabe 120 ml|Antipirético;Antitusígeno|0|20100000002|Disponible",
                "Paracetamol 500 mg|Analgésico;Antipirético|10|20100000001|Disponible",
            ],
            Filas("""
                SELECT CONCAT_WS('|', p.nombre,
                    (SELECT STRING_AGG(a.nombre COLLATE DATABASE_DEFAULT, ';') WITHIN GROUP (ORDER BY a.nombre)
                     FROM dbo.TBL_PRODUCTOS_ACCIONES AS pa
                     INNER JOIN dbo.TBL_ACCIONES_TERAPEUTICAS AS a ON a.id_accion = pa.id_accion
                     WHERE pa.id_producto = p.id_producto),
                    p.stock_minimo, v.ruc, p.estado_producto)
                FROM dbo.TBL_PRODUCTOS AS p
                INNER JOIN dbo.TBL_PROVEEDORES AS v ON v.id_proveedor = p.id_proveedor
                ORDER BY p.nombre;
                """));
        Assert.Equal(
            ["Analgésico|Activo", "Antipirético|Activo", "Antitusígeno|Activo"],
            Filas("SELECT CONCAT_WS('|', nombre COLLATE DATABASE_DEFAULT, estado) FROM dbo.TBL_ACCIONES_TERAPEUTICAS ORDER BY nombre;"));
        Assert.Equal(
            [
                "Jarabe 120 ml|0012|2099-03-05|7|20100000002|Disponible|Generico|Laboratorio Sur|18.00|||||",
                "Paracetamol 500 mg|0012|2099-12-31|40|20100000001|Disponible|Generico||2.55|20.50|10|180.00|100|1.2346",
                "Paracetamol 500 mg|0012|2099-12-31|6|20100000001|Disponible|Comercial|Marca Ñandú|4.00|||||0.0000",
                "Paracetamol 500 mg|12E5|2098-06-30|9|20100000001|Disponible|Comercial|Marca Andina|3.50|||||",
                "Paracetamol 500 mg|12E5|2098-06-30|15|20100000002|Disponible|Comercial|Marca Ñandú|3.00|42.00|14|||",
            ],
            Filas("""
                SELECT CONCAT_WS('|', p.nombre, l.numero_lote, l.fecha_vencimiento, l.stock_actual, v.ruc, l.estado_lote,
                    l.tipo_medicamento, ISNULL(l.marca, ''),
                    l.precio_unidad, ISNULL(CAST(l.precio_blister AS NVARCHAR(12)), ''), ISNULL(CAST(l.unidades_blister AS NVARCHAR(12)), ''),
                    ISNULL(CAST(l.precio_caja AS NVARCHAR(12)), ''), ISNULL(CAST(l.unidades_caja AS NVARCHAR(12)), ''),
                    ISNULL(CAST(l.costo_unitario AS NVARCHAR(12)), ''))
                FROM dbo.TBL_LOTES AS l
                INNER JOIN dbo.TBL_PRODUCTOS AS p ON p.id_producto = l.id_producto
                INNER JOIN dbo.TBL_PROVEEDORES AS v ON v.id_proveedor = l.id_proveedor
                ORDER BY p.nombre, l.numero_lote, l.marca;
                """));

        // DEC-137: un código por medicamento, tipo y marca, aunque la hoja lo repita.
        Assert.Equal(
            [
                "0750000000011|Paracetamol 500 mg|Comercial|Marca Ñandú",
                "0750000000028|Jarabe 120 ml|Generico|Laboratorio Sur",
                "0750000000035|Paracetamol 500 mg|Comercial|Marca Andina",
            ],
            Filas("""
                SELECT CONCAT_WS('|', c.codigo, p.nombre, c.tipo_medicamento, ISNULL(c.marca, ''))
                FROM dbo.TBL_CODIGOS_BARRAS AS c
                INNER JOIN dbo.TBL_PRODUCTOS AS p ON p.id_producto = c.id_producto
                ORDER BY c.codigo;
                """));

        // DEC-138: cada remesa entra con su movimiento, a nombre de la administradora.
        Assert.Equal(
            [$"Ingreso|6|0.0000|{Administradora}", $"Ingreso|40|1.2346|{Administradora}"],
            Filas("""
                SELECT CONCAT_WS('|', m.tipo, m.unidades, m.costo_unitario, u.nombre_usuario)
                FROM dbo.TBL_MOVIMIENTOS_LOTE AS m
                INNER JOIN dbo.TBL_USUARIOS AS u ON u.id_usuario = m.id_usuario
                WHERE m.costo_unitario IS NOT NULL
                ORDER BY m.unidades;
                """));
        Assert.Equal(["5|0"], Filas("""
            SELECT CONCAT_WS('|', COUNT(*), SUM(IIF(m.unidades = l.stock_actual AND m.stock_resultante = l.stock_actual, 0, 1)))
            FROM dbo.TBL_LOTES AS l
            LEFT JOIN dbo.TBL_MOVIMIENTOS_LOTE AS m ON m.id_lote = l.id_lote;
            """));
        Assert.Equal(["0"], Filas("SELECT CAST(MAX(ABS(DATEDIFF(DAY, fecha_ingreso, GETDATE()))) AS NVARCHAR(9)) FROM dbo.TBL_LOTES;"));
        Assert.Equal(
            ["Efectivo|Activo", "Yape|Activo"],
            Filas("SELECT CONCAT_WS('|', nombre_metodo, estado) FROM dbo.TBL_METODOS_PAGO ORDER BY nombre_metodo;"));
        Assert.Equal(
            ["Alerta Base Cuarentena|2|Activo|sin evaluar"],
            Filas("""
                SELECT CONCAT_WS('|', descripcion, umbral_meses, estado, ISNULL(CONVERT(NVARCHAR(30), fecha_ultima_verif), 'sin evaluar'))
                FROM dbo.TBL_ALERTAS_VENCIMIENTO;
                """));

        Assert.Equal(
            [$"{Administradora}|Administrador|Activo"],
            Filas("SELECT CONCAT_WS('|', nombre_usuario, rol, estado) FROM dbo.TBL_USUARIOS;"));
        var hash = Assert.Single(Filas("SELECT contrasena FROM dbo.TBL_USUARIOS;"));
        Assert.True(new HashContrasenasPbkdf2().Verificar(Contrasena, hash), "La aplicación no acepta el hash de la carga.");
        Assert.StartsWith($"{HashContrasenasPbkdf2.Algoritmo}${HashContrasenasPbkdf2.Iteraciones}$", hash, StringComparison.Ordinal);

        // Una segunda carga no agrega ni cambia nada.
        (codigo, salida) = Cargar(plantilla);
        Assert.NotEqual(0, codigo);
        Assert.Contains("ya tiene datos", salida, StringComparison.Ordinal);

        // recrear.ps1 no borra una base con datos reales.
        (codigo, salida) = Recrear();
        Assert.NotEqual(0, codigo);
        Assert.Contains("FARMASIL_DATOS_REALES", salida, StringComparison.Ordinal);
        Assert.Equal(["5"], Filas("SELECT CAST(COUNT(*) AS NVARCHAR(9)) FROM dbo.TBL_LOTES;"));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0017")]
    [Trait("Tecnica", "T-012")]
    public void SiLaBaseRechazaUnaFilaNoQuedaNadaCargado()
    {
        CrearBaseVacia();
        using var plantilla = PlantillaDePrueba.Valida();

        // La intercalación de la base no distingue el ancho de las letras y la validación sí: el UNIQUE falla con las
        // cuentas y los proveedores ya insertados.
        plantilla.Llenar(PlantillaDePrueba.MetodosDePago, ["Yape"], ["\uFF39ape"]);

        var (codigo, salida) = Cargar(plantilla);

        Assert.NotEqual(0, codigo);
        Assert.Contains("UQ_TBL_METODOS_PAGO_nombre_metodo", salida, StringComparison.Ordinal);
        Assert.Equal(
            ["0|0|0"],
            Filas("""
                SELECT CONCAT_WS('|',
                    (SELECT COUNT(*) FROM dbo.TBL_USUARIOS),
                    (SELECT COUNT(*) FROM dbo.TBL_PROVEEDORES),
                    (SELECT COUNT(*) FROM sys.extended_properties WHERE class = 0));
                """));
    }

    /// <summary>DEC-119: una base creada antes del cambio no sirve para la aplicación, que no podría leer las ventas.</summary>
    [FactBaseDatos]
    [Trait("Tecnica", "T-012")]
    public void SinLaOpcionDeLecturaNoCargaNada()
    {
        CrearBaseVacia();
        using (var conexion = new SqlConnection(Conexion("master").ConnectionString))
        {
            conexion.Open();
            BaseDatosIntegracion.Escalar(conexion, null, $"ALTER DATABASE [{Base}] SET ALLOW_SNAPSHOT_ISOLATION OFF;");
        }

        using var plantilla = PlantillaDePrueba.Valida();

        var (codigo, salida) = Cargar(plantilla);

        Assert.NotEqual(0, codigo);
        Assert.Contains("ALLOW_SNAPSHOT_ISOLATION", salida, StringComparison.Ordinal);
        Assert.Equal(["0"], Filas("SELECT CAST(COUNT(*) AS NVARCHAR(9)) FROM dbo.TBL_PROVEEDORES;"));
    }

    private static SqlConnectionStringBuilder Conexion(string baseDatos) =>
        new(BaseDatosIntegracion.Cadena) { InitialCatalog = baseDatos, Pooling = false };

    private static void CrearBaseVacia()
    {
        BorrarBase();
        var (codigo, salida) = Recrear();
        Assert.True(codigo == 0, salida);
    }

    /// <summary>A mano, porque <c>recrear.ps1</c> se niega a borrar una base marcada. El nombre es fijo.</summary>
    private static void BorrarBase()
    {
        using var conexion = new SqlConnection(Conexion("master").ConnectionString);
        conexion.Open();
        BaseDatosIntegracion.Escalar(
            conexion,
            null,
            $"IF DB_ID(N'{Base}') IS NOT NULL BEGIN ALTER DATABASE [{Base}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{Base}]; END;");
    }

    private static (int Codigo, string Salida) Recrear() => Ejecutar("recrear.ps1", "-SinDatosPrueba");

    private static (int Codigo, string Salida) Cargar(PlantillaDePrueba plantilla) => Ejecutar(
        "cargar_datos.ps1",
        $"-Plantilla {ScriptPowerShell.Texto(plantilla.Ruta)} -Administrador {ScriptPowerShell.Texto(Administradora)} " +
        "-Contrasena (ConvertTo-SecureString $env:FARMASIL_CONTRASENA_PRUEBA -AsPlainText -Force)",
        ("FARMASIL_CONTRASENA_PRUEBA", Contrasena));

    /// <summary>Los dos scripts reciben el servidor y la cuenta de la cadena de integración.</summary>
    private static (int Codigo, string Salida) Ejecutar(
        string script,
        string argumentos,
        params (string Nombre, string Valor)[] entorno)
    {
        var conexion = Conexion(Base);
        argumentos += $" -Base {Base} -Servidor {ScriptPowerShell.Texto(conexion.DataSource)}";

        if (conexion.TrustServerCertificate)
        {
            argumentos += " -ConfiarCertificado";
        }

        if (!conexion.IntegratedSecurity)
        {
            argumentos += $" -Usuario {ScriptPowerShell.Texto(conexion.UserID)}";
            entorno = [.. entorno, ("SQLCMDPASSWORD", conexion.Password)];
        }

        return ScriptPowerShell.Ejecutar(script, argumentos, entorno);
    }

    private static List<string> Filas(string sql)
    {
        using var conexion = new SqlConnection(Conexion(Base).ConnectionString);
        conexion.Open();
        using var comando = new SqlCommand(sql, conexion);
        using var lector = comando.ExecuteReader();

        var filas = new List<string>();
        while (lector.Read())
        {
            filas.Add(lector.GetString(0));
        }

        return filas;
    }
}
