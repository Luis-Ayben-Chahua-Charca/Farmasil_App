<#
.SYNOPSIS
    Da acceso a la base de FARMASIL a las cuentas de Windows que usarán la aplicación (issue #124, DEC-133).

.DESCRIPTION
    Cada cuenta recibe solo lectura y escritura sobre los datos (db_datareader y db_datawriter), sin ningún permiso
    sobre el servidor. Se puede repetir sin error. Hay que volver a ejecutarlo cada vez que se recrea la base, porque
    los accesos se pierden con ella. Lo ejecuta la cuenta de Windows que instaló SQL Server.

.EXAMPLE
    ./dar_acceso.ps1
    Muestra las cuentas del equipo y pregunta a cuáles dar acceso.

.EXAMPLE
    ./dar_acceso.ps1 -Cuentas Farmacia, Tecnica
    Da acceso a esas dos cuentas del equipo.
#>
param(
    # Cuentas de Windows. Sin equipo ni dominio, se entiende que son de este equipo.
    [string[]]$Cuentas = @(),

    [string]$Base = "DB_FARMASIL",
    [string]$Servidor = "lpc:localhost\SQLEXPRESS"
)

$ErrorActionPreference = "Stop"
Set-StrictMode -Version Latest

if (-not $Cuentas) {
    Write-Host "Cuentas de Windows de este equipo:"
    Get-LocalUser | Where-Object Enabled | ForEach-Object { Write-Host "  $($_.Name)" }
    Write-Host ""
    $respuesta = Read-Host "Cuentas que usarán FARMASIL, separadas por comas"
    $Cuentas = $respuesta -split ","
}

$Cuentas = @($Cuentas | ForEach-Object { $_.Trim() } | Where-Object { $_ })

if (-not $Cuentas) {
    throw "No se indicó ninguna cuenta. No se cambió nada."
}

# La cuenta se busca por su SID, así que repetir el script no crea duplicados. Los nombres van como parámetros y
# entran en las sentencias solo con QUOTENAME.
$SqlAcceso = @"
SET XACT_ABORT ON;

DECLARE @Sid VARBINARY(85) = SUSER_SID(@Cuenta);

IF @Sid IS NULL
    THROW 50010, N'Windows no reconoce esa cuenta.', 1;

DECLARE @Login SYSNAME = (SELECT name FROM sys.server_principals WHERE sid = @Sid);
DECLARE @Sentencia NVARCHAR(MAX);

IF @Login IS NULL
BEGIN
    SET @Login = SUSER_SNAME(@Sid);
    SET @Sentencia = N'CREATE LOGIN ' + QUOTENAME(@Login) + N' FROM WINDOWS;';
    EXEC sys.sp_executesql @Sentencia;
END;

DECLARE @Usuario SYSNAME = (SELECT name FROM sys.database_principals WHERE sid = @Sid);

IF @Usuario = N'dbo'
BEGIN
    SELECT N'ya es la dueña de la base; no necesita más permisos';
    RETURN;
END;

IF @Usuario IS NULL
BEGIN
    SET @Usuario = @Login;
    SET @Sentencia = N'CREATE USER ' + QUOTENAME(@Usuario) + N' FOR LOGIN ' + QUOTENAME(@Login) + N';';
    EXEC sys.sp_executesql @Sentencia;
END;

SET @Sentencia = N'ALTER ROLE db_datareader ADD MEMBER ' + QUOTENAME(@Usuario) + N';'
               + N'ALTER ROLE db_datawriter ADD MEMBER ' + QUOTENAME(@Usuario) + N';';
EXEC sys.sp_executesql @Sentencia;

SELECT N'puede leer y escribir los datos';
"@

$cadena = New-Object System.Data.SqlClient.SqlConnectionStringBuilder
$cadena["Data Source"] = $Servidor
$cadena["Initial Catalog"] = $Base
$cadena["Integrated Security"] = $true

$conexion = New-Object System.Data.SqlClient.SqlConnection($cadena.get_ConnectionString())
$fallos = 0

try {
    $conexion.Open()

    foreach ($cuenta in $Cuentas) {
        $completa = if ($cuenta.Contains("\")) { $cuenta } else { "$env:COMPUTERNAME\$cuenta" }

        $orden = $conexion.CreateCommand()
        $orden.CommandText = $SqlAcceso
        [void]$orden.Parameters.AddWithValue("@Cuenta", $completa)

        try {
            Write-Host "${completa}: $($orden.ExecuteScalar())."
        }
        catch {
            Write-Host "${completa}: no se pudo dar acceso. $($_.Exception.GetBaseException().Message)" -ForegroundColor Red
            $fallos++
        }
    }
}
finally {
    $conexion.Dispose()
}

if ($fallos -gt 0) {
    exit 1
}
