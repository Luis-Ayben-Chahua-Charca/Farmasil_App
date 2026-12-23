<#
.SYNOPSIS
    Arma el paquete de instalación de FARMASIL para llevarlo en un USB (issue #124, DEC-133).

.DESCRIPTION
    Publica la aplicación autocontenida para Windows de 64 bits, sin recorte de ensamblados (RNF-0008), y la junta con
    los scripts de la base, la plantilla de datos y sqlcmd. Deja la carpeta y el .zip en despliegue/bin, que no se
    versiona. Se detiene si algo que no debe viajar, como la configuración local de quien publica, entró en el paquete.

.EXAMPLE
    ./despliegue/armar_paquete.ps1 -Version 0.9.0
#>
param(
    [Parameter(Mandatory = $true)]
    [ValidatePattern('^\d+\.\d+\.\d+$')]
    [string]$Version,

    # El sqlcmd de Microsoft que instala «winget install sqlcmd». Se comprueban su firma y su versión.
    [string]$Sqlcmd = (Join-Path $env:ProgramFiles "SqlCmd\sqlcmd.exe"),

    # Arma el paquete aunque haya cambios sin confirmar. Solo para ensayos: la versión queda marcada.
    [switch]$ConCambios
)

$ErrorActionPreference = "Stop"
Set-StrictMode -Version Latest

# La misma versión que usa la CI. Al cambiarla se cambian las dos y se vuelve a probar recrear.ps1.
$VersionSqlcmd = "1.10.0"

$Raiz = Split-Path -Parent $PSScriptRoot
$Nombre = "FARMASIL-$Version"
$Salida = Join-Path $PSScriptRoot "bin"
$Paquete = Join-Path $Salida $Nombre
$Zip = "$Paquete.zip"

function Assert-Sqlcmd {
    if (-not (Test-Path -LiteralPath $Sqlcmd)) {
        throw "No se encontró sqlcmd en $Sqlcmd. Instálalo con: winget install sqlcmd --version $VersionSqlcmd"
    }

    $firma = Get-AuthenticodeSignature -LiteralPath $Sqlcmd
    if ($firma.Status -ne "Valid" -or $firma.SignerCertificate.Subject -notlike "*O=Microsoft Corporation*") {
        throw "El sqlcmd de $Sqlcmd no tiene una firma válida de Microsoft."
    }

    $texto = & $Sqlcmd --version | Out-String
    if ($texto -notmatch "v$([regex]::Escape($VersionSqlcmd))\b") {
        throw "El paquete lleva sqlcmd $VersionSqlcmd y el de $Sqlcmd es otra versión."
    }

    foreach ($licencia in "LICENSE", "NOTICE.md") {
        if (-not (Test-Path -LiteralPath (Join-Path (Split-Path -Parent $Sqlcmd) $licencia))) {
            throw "Falta $licencia junto a $Sqlcmd. sqlcmd no se puede repartir sin su licencia."
        }
    }
}

# Lo que se publica en otro equipo no puede llevar nada del equipo de quien publica.
function Assert-Paquete {
    $aplicacion = Join-Path $Paquete "aplicacion"
    $ajenos = Get-ChildItem -LiteralPath $Paquete -Recurse -File | Where-Object {
        $_.Name -like "*.local.json" -or $_.Extension -eq ".pdb" -or
        ($_.Extension -eq ".xlsx" -and $_.Name -ne "plantilla_datos_farmacia.xlsx")
    }

    if ($ajenos) {
        throw "El paquete contiene archivos que no deben viajar: $(($ajenos | ForEach-Object Name) -join ', ')."
    }

    $configuracion = Get-Content -LiteralPath (Join-Path $aplicacion "appsettings.json") -Raw -Encoding UTF8 | ConvertFrom-Json
    if ($configuracion.ConnectionStrings.DB_FARMASIL -notlike 'Server=.\SQLEXPRESS;Database=DB_FARMASIL;Integrated Security=true;*') {
        throw "appsettings.json no apunta a DB_FARMASIL en SQLEXPRESS con la cuenta de Windows."
    }

    # Con estos archivos el paquete trae su propio .NET.
    foreach ($archivo in "FarmasilApp.exe", "hostfxr.dll", "coreclr.dll", "PresentationFramework.dll", "Microsoft.Data.SqlClient.SNI.dll") {
        if (-not (Test-Path -LiteralPath (Join-Path $aplicacion $archivo))) {
            throw "Falta ${archivo}: la aplicación no quedó autocontenida."
        }
    }
}

Assert-Sqlcmd

$confirmacion = (git -C $Raiz rev-parse --short=8 HEAD).Trim()
# Solo cuenta lo que entra en el paquete: un documento a medio escribir no cambia lo que se instala.
if (git -C $Raiz status --porcelain -- src database despliegue global.json Directory.Build.props) {
    if (-not $ConCambios) {
        throw "Hay cambios sin confirmar. Confírmalos, para saber con qué código se armó el paquete, o usa -ConCambios si es un ensayo."
    }

    $confirmacion += " con cambios sin confirmar (ensayo)"
}

foreach ($previo in $Paquete, $Zip) {
    if (Test-Path -LiteralPath $previo) {
        Remove-Item -LiteralPath $previo -Recurse -Force
    }
}

Write-Host "Publicando la aplicación..."
$aplicacion = Join-Path $Paquete "aplicacion"
dotnet publish (Join-Path $Raiz "src/FarmasilApp.Vista/FarmasilApp.Vista.csproj") `
    --configuration Release --runtime win-x64 --self-contained true `
    -p:PublishTrimmed=false -p:Version=$Version -p:SatelliteResourceLanguages=es `
    --output $aplicacion --nologo --verbosity quiet

if ($LASTEXITCODE -ne 0) {
    throw "La publicación falló."
}

# Los símbolos solo sirven para depurar.
Get-ChildItem -LiteralPath $aplicacion -Recurse -Filter "*.pdb" | Remove-Item -Force

$fecha = Get-Date -Format "dd/MM/yyyy HH:mm"
Set-Content -LiteralPath (Join-Path $aplicacion "version.txt") -Encoding UTF8 -Value @(
    "FARMASIL $Version", "Código: $confirmacion", "Armado: $fecha")

$base = New-Item -ItemType Directory -Path (Join-Path $Paquete "database")
foreach ($archivo in "001_esquema.sql", "002_datos_prueba.sql", "recrear.ps1", "dar_acceso.ps1", "cargar_datos.ps1", "plantilla_datos_farmacia.xlsx") {
    Copy-Item -LiteralPath (Join-Path $Raiz "database/$archivo") -Destination $base.FullName
}

Copy-Item -LiteralPath $Sqlcmd -Destination $base.FullName
Copy-Item -LiteralPath (Join-Path (Split-Path -Parent $Sqlcmd) "LICENSE") -Destination (Join-Path $base.FullName "sqlcmd-LICENSE.txt")
Copy-Item -LiteralPath (Join-Path (Split-Path -Parent $Sqlcmd) "NOTICE.md") -Destination (Join-Path $base.FullName "sqlcmd-NOTICE.md")
Copy-Item -Path (Join-Path $PSScriptRoot "paquete/*") -Destination $Paquete

Assert-Paquete

Write-Host "Comprimiendo..."
Compress-Archive -LiteralPath $Paquete -DestinationPath $Zip

Write-Host ""
Write-Host "Paquete:  $Zip"
Write-Host "Tamaño:   $([math]::Round((Get-Item -LiteralPath $Zip).Length / 1MB)) MB"
Write-Host "SHA-256:  $((Get-FileHash -LiteralPath $Zip -Algorithm SHA256).Hash)"
Write-Host "Código:   $confirmacion"
