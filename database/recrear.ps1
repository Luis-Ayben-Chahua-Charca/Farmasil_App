param(
    [string]$Base = "DB_FARMASIL",
    [string]$Servidor = "lpc:localhost\SQLEXPRESS",

    # Cuenta de SQL Server (DEC-114). Su contraseña se lee de la variable de entorno SQLCMDPASSWORD.
    # Sin -Usuario se usa la cuenta de Windows.
    [string]$Usuario = "",

    # Confiar en un certificado autofirmado, como el de un contenedor o el de Express.
    [switch]$ConfiarCertificado,

    # Deja la base vacía, sin 002_datos_prueba.sql, para cargar los datos reales con cargar_datos.ps1 (DEC-115).
    [switch]$SinDatosPrueba
)

$ErrorActionPreference = "Stop"

# -I fija QUOTED_IDENTIFIER ON en la sesion de sqlcmd. El sqlcmd antiguo (ODBC) la abre en
# OFF y 002_datos_prueba.sql falla con el error 1934; el de winget ya la abre en ON.

if ($Usuario) {
    if (-not $env:SQLCMDPASSWORD) {
        throw "Con -Usuario, define antes la variable de entorno SQLCMDPASSWORD con la contraseña de '$Usuario'."
    }

    $Conexion = @("-S", $Servidor, "-U", $Usuario)
}
else {
    $Conexion = @("-S", $Servidor, "-E")
}

if ($ConfiarCertificado) {
    $Conexion += "-C"
}

$DirectorioScript = Split-Path -Parent $MyInvocation.MyCommand.Path
$ScriptEsquema = Join-Path $DirectorioScript "001_esquema.sql"
$ScriptDatos = Join-Path $DirectorioScript "002_datos_prueba.sql"

# El paquete de instalación lleva su propio sqlcmd en esta carpeta (DEC-133). Si no está, se usa el del equipo.
$Sqlcmd = Join-Path $DirectorioScript "sqlcmd.exe"
if (-not (Test-Path $Sqlcmd)) {
    $Sqlcmd = "sqlcmd"
}

if (-not (Test-Path $ScriptEsquema)) {
    throw "No se encontró el archivo: $ScriptEsquema"
}

Write-Host "Servidor: $Servidor"
Write-Host "Base: $Base"

Write-Host ""
Write-Host "Eliminando la base si ya existe..."

# Una base marcada por cargar_datos.ps1 tiene los datos reales de la farmacia y no se borra (DEC-115).
# No hay parámetro para saltarse la protección. Si la marca no se puede leer, tampoco se borra.
$SqlRecrear = @"
IF DB_ID(N'$Base') IS NOT NULL
BEGIN
    DECLARE @Marcas INT = NULL;

    EXEC sys.sp_executesql
        N'SELECT @Marcas = COUNT(*) FROM [$Base].sys.extended_properties WHERE class = 0 AND name = N''FARMASIL_DATOS_REALES'';',
        N'@Marcas INT OUTPUT',
        @Marcas = @Marcas OUTPUT;

    IF @Marcas IS NULL
        THROW 50001, N'No se pudo comprobar si la base tiene datos reales. No se modificó nada.', 1;

    IF @Marcas > 0
        THROW 50002, N'La base tiene los datos reales de la farmacia (FARMASIL_DATOS_REALES). No se modificó nada.', 1;

    ALTER DATABASE [$Base] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [$Base];
END;

CREATE DATABASE [$Base]
COLLATE Modern_Spanish_CI_AS;
"@

& $Sqlcmd `
    @Conexion `
    -I `
    -b `
    -Q $SqlRecrear

if ($LASTEXITCODE -ne 0) {
    throw "No se pudo crear la base de datos '$Base'."
}

Write-Host "Base creada correctamente."

Write-Host ""
Write-Host "Ejecutando 001_esquema.sql..."

& $Sqlcmd `
    @Conexion `
    -I `
    -b `
    -d $Base `
    -i $ScriptEsquema

if ($LASTEXITCODE -ne 0) {
    throw "Ocurrió un error al ejecutar 001_esquema.sql."
}

if ($SinDatosPrueba) {
    Write-Host ""
    Write-Host "Sin datos de prueba: la base queda vacía."
}
else {
    Write-Host ""
    Write-Host "Ejecutando 002_datos_prueba.sql..."

    & $Sqlcmd `
        @Conexion `
        -I `
        -b `
        -d $Base `
        -i $ScriptDatos

    if ($LASTEXITCODE -ne 0) {
        throw "Ocurrió un error al ejecutar 002_datos_prueba.sql."
    }
}

Write-Host ""
Write-Host "Verificando objetos creados..."

$SqlVerificacion = @"
SELECT
    (SELECT COUNT(*)
     FROM sys.tables
     WHERE is_ms_shipped = 0) AS tablas,

    (SELECT COUNT(*)
     FROM sys.views
     WHERE is_ms_shipped = 0) AS vistas;
"@

& $Sqlcmd `
    @Conexion `
    -I `
    -b `
    -d $Base `
    -Q $SqlVerificacion

if ($LASTEXITCODE -ne 0) {
    throw "No se pudo verificar la base de datos."
}

Write-Host ""
Write-Host "$Base recreada correctamente."
Write-Host "Las cuentas de Windows que tenían acceso lo perdieron con la base anterior: dáselo de nuevo con dar_acceso.ps1."
