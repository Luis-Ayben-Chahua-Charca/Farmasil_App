<#
.SYNOPSIS
    Instala, actualiza o desinstala FARMASIL en este equipo (issue #124, DEC-133).

.DESCRIPTION
    Copia la carpeta «aplicacion» del paquete a Archivos de programa y crea los accesos directos. Si ya había una
    versión, la reemplaza entera; si algo falla, la deja como estaba. Nunca toca la base de datos, los documentos ni la
    configuración de las usuarias: la base se crea aparte, con los scripts de la carpeta «database». No usa internet.

.EXAMPLE
    ./instalar.ps1 -SoloComprobar
    Revisa el equipo sin cambiar nada.

.EXAMPLE
    ./instalar.ps1
    Instala la aplicación o reemplaza la versión que haya.

.EXAMPLE
    ./instalar.ps1 -Desinstalar
    Quita la aplicación y sus accesos directos. La base y los documentos se conservan.
#>
param(
    # Muestra los datos del equipo y lo que falta, sin cambiar nada.
    [switch]$SoloComprobar,

    [switch]$Desinstalar,

    [string]$Destino = (Join-Path $env:ProgramFiles "FARMASIL"),

    # Carpetas donde va el acceso directo: el menú Inicio y el escritorio de todas las cuentas.
    [string[]]$CarpetasAccesos = @(
        [Environment]::GetFolderPath("CommonPrograms"),
        [Environment]::GetFolderPath("CommonDesktopDirectory")),

    # Espera una tecla al terminar. Lo usan los .cmd, para que la ventana no se cierre sin leerla.
    [switch]$Pausar
)

$ErrorActionPreference = "Stop"
Set-StrictMode -Version Latest

$Ejecutable = "FarmasilApp.exe"
# Sin los dos puntos de «:RE umed»: Windows no los admite en el nombre de un archivo (DEC-150).
$NombreAcceso = "RE umed.lnk"
# Los nombres de las versiones anteriores (DEC-147, DEC-150). Se retiran al instalar y al desinstalar.
$NombresAccesoAnteriores = @("FARMASIL.lnk", "Mi Reumed.lnk")
$Servicio = 'MSSQL$SQLEXPRESS'
$SectorMaximo = 4096

# Las líneas de fsutil que terminan en un número solo son los tamaños de sector. Se buscan por su forma porque Windows
# traduce los nombres: en español no dice PhysicalBytesPerSectorForAtomicity.
$PatronSector = '(?m)^[^:\r\n]+:\s*(\d+)\s*$'

$Origen = Join-Path $PSScriptRoot "aplicacion"

function Test-Administrador {
    $identidad = [Security.Principal.WindowsIdentity]::GetCurrent()
    $principal = New-Object Security.Principal.WindowsPrincipal $identidad
    return $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
}

# El tamaño de sector más grande que informa el disco, o 0 si no se pudo leer (fsutil pide administrador).
function Get-SectorDelDisco([string]$Unidad) {
    $salida = & fsutil.exe fsinfo sectorinfo $Unidad 2>$null | Out-String
    $tamanos = [regex]::Matches($salida, $PatronSector) | ForEach-Object { [int]$_.Groups[1].Value }

    if (-not $tamanos) {
        return 0
    }

    return ($tamanos | Measure-Object -Maximum).Maximum
}

# Escribe los datos del equipo. Devuelve lo que impide instalar; lo que solo conviene saber se avisa.
function Test-Equipo {
    $sistema = Get-CimInstance Win32_OperatingSystem
    $procesador = @(Get-CimInstance Win32_Processor)[0]
    $unidad = $env:SystemDrive
    $libre = [math]::Round((Get-CimInstance Win32_LogicalDisk -Filter "DeviceID='$unidad'").FreeSpace / 1GB, 1)
    $memoria = [math]::Round($sistema.TotalVisibleMemorySize / 1MB, 1)
    $sector = Get-SectorDelDisco $unidad
    $sql = Get-Service -Name $Servicio -ErrorAction SilentlyContinue

    Write-Host "Equipo:        $($sistema.Caption) (compilación $($sistema.BuildNumber))"
    Write-Host "Procesador:    $($procesador.Name.Trim())"
    Write-Host "Memoria:       $memoria GB"
    Write-Host "Disco libre:   $libre GB en $unidad"
    Write-Host "SQL Server:    $(if ($sql) { "instancia SQLEXPRESS, $($sql.Status)" } else { "sin la instancia SQLEXPRESS" })"
    Write-Host ""

    # Arquitectura 9 es x64: la aplicación y SQL Server 2025 no funcionan en 32 bits, y SQL Server tampoco en ARM.
    if ($procesador.Architecture -ne 9 -or -not [Environment]::Is64BitOperatingSystem) {
        "Este equipo no es de 64 bits Intel o AMD (x64)."
    }

    if ([int]$sistema.BuildNumber -lt 17763) {
        "Esta versión de Windows es demasiado antigua. Hace falta Windows 11, o Windows 10 actualizado."
    }

    if (-not $sql) {
        if ($libre -lt 6) {
            Write-Warning "SQL Server necesita 6 GB libres en $unidad para instalarse."
        }

        if ($sector -eq 0) {
            Write-Warning "No se pudo leer el tamaño de sector del disco. Ejecuta la comprobación como administrador."
        }
        elseif ($sector -gt $SectorMaximo) {
            Write-Warning "El disco usa sectores de $sector bytes y SQL Server admite hasta $SectorMaximo. Su instalación fallará hasta aplicar el ajuste del LEEME, «Disco con sectores grandes»."
        }

        Write-Warning "Falta SQL Server 2025 Express con la instancia SQLEXPRESS. La aplicación no abrirá los datos sin él."
    }
    elseif ($sql.Status -ne "Running") {
        Write-Warning "El servicio de SQL Server (SQLEXPRESS) está detenido. Inícialo antes de abrir la aplicación."
    }
}

function Assert-AplicacionCerrada {
    $prefijo = $Destino.TrimEnd('\') + '\'
    $abiertos = Get-Process -Name ([IO.Path]::GetFileNameWithoutExtension($Ejecutable)) -ErrorAction SilentlyContinue |
        Where-Object { -not $_.Path -or $_.Path.StartsWith($prefijo, [StringComparison]::OrdinalIgnoreCase) }

    if ($abiertos) {
        throw "FARMASIL está abierto en este equipo. Ciérralo en todas las cuentas de Windows y vuelve a intentarlo. No se cambió nada."
    }
}

# Solo se reemplaza o se borra una carpeta que contenga FARMASIL.
function Assert-CarpetaPropia {
    if ((Test-Path -LiteralPath $Destino) -and
        (Get-ChildItem -LiteralPath $Destino -Force | Select-Object -First 1) -and
        -not (Test-Path -LiteralPath (Join-Path $Destino $Ejecutable))) {
        throw "La carpeta $Destino existe y no contiene FARMASIL. No se cambió nada."
    }
}

function Remove-Carpeta([string]$Ruta) {
    if (Test-Path -LiteralPath $Ruta) {
        Remove-Item -LiteralPath $Ruta -Recurse -Force
    }
}

# El renombrado se hace entero o no se hace. Move-Item, con un archivo en uso, deja la carpeta repartida entre las dos.
function Rename-Carpeta([string]$Ruta, [string]$Nueva) {
    [IO.Directory]::Move($Ruta, $Nueva)
}

function Get-Version([string]$Carpeta) {
    $archivo = Join-Path $Carpeta "version.txt"

    if (Test-Path -LiteralPath $archivo) {
        return (Get-Content -LiteralPath $archivo -Encoding UTF8 -TotalCount 1)
    }

    return "FARMASIL, versión desconocida"
}

function Get-Resumen([string]$Carpeta) {
    $medida = Get-ChildItem -LiteralPath $Carpeta -Recurse -File -Force | Measure-Object -Property Length -Sum
    return "$($medida.Count) archivos, $($medida.Sum) bytes"
}

function Install-Aplicacion {
    if (-not (Test-Path -LiteralPath (Join-Path $Origen $Ejecutable))) {
        throw "Falta la carpeta «aplicacion» junto a este script. Descomprime el paquete completo y vuelve a intentarlo."
    }

    Assert-CarpetaPropia
    Assert-AplicacionCerrada

    $nueva = "$Destino.nueva"
    $anterior = "$Destino.anterior"
    $habiaVersion = Test-Path -LiteralPath $Destino

    # Una instalación cortada a la mitad pudo dejar la versión buena en «.anterior»: se recupera antes de seguir.
    if (-not $habiaVersion -and (Test-Path -LiteralPath $anterior)) {
        Rename-Carpeta $anterior $Destino
        $habiaVersion = $true
    }

    if ($habiaVersion) {
        Write-Host "Se reemplaza: $(Get-Version $Destino)"
    }

    Remove-Carpeta $nueva
    Remove-Carpeta $anterior

    # Primero se copia todo al lado y se comprueba; la versión en uso no se toca hasta que la nueva está completa.
    try {
        Copy-Item -LiteralPath $Origen -Destination $nueva -Recurse -Force

        if ((Get-Resumen $nueva) -ne (Get-Resumen $Origen)) {
            throw "La copia quedó incompleta."
        }

        # Los archivos que vienen de internet quedan marcados, y Windows avisa cada vez que se abre la aplicación.
        Get-ChildItem -LiteralPath $nueva -Recurse -File | Unblock-File

        if ($habiaVersion) {
            Rename-Carpeta $Destino $anterior
        }

        Rename-Carpeta $nueva $Destino
    }
    catch {
        if ((Test-Path -LiteralPath $anterior) -and -not (Test-Path -LiteralPath $Destino)) {
            Rename-Carpeta $anterior $Destino
        }

        Remove-Carpeta $nueva
        throw "No se pudo instalar: $($_.Exception.Message) $(if ($habiaVersion) { "Se conserva la versión anterior." })"
    }

    Remove-Carpeta $anterior

    $consola = New-Object -ComObject WScript.Shell
    foreach ($carpeta in $CarpetasAccesos) {
        $acceso = $consola.CreateShortcut((Join-Path $carpeta $NombreAcceso))
        $acceso.TargetPath = Join-Path $Destino $Ejecutable
        $acceso.WorkingDirectory = $Destino
        $acceso.Description = "Sistema de gestión de la farmacia"
        $acceso.Save()
    }

    foreach ($nombre in $NombresAccesoAnteriores) {
        Remove-Acceso $nombre
    }

    Write-Host "Instalado: $(Get-Version $Destino)"
    Write-Host "Carpeta:   $Destino"
    Write-Host "La base de datos no se tocó."
}

function Remove-Acceso([string]$Nombre) {
    foreach ($carpeta in $CarpetasAccesos) {
        $acceso = Join-Path $carpeta $Nombre
        if (Test-Path -LiteralPath $acceso) {
            Remove-Item -LiteralPath $acceso -Force
        }
    }
}

function Uninstall-Aplicacion {
    if (-not (Test-Path -LiteralPath $Destino)) {
        Write-Host "FARMASIL no está instalado en $Destino."
    }

    Assert-CarpetaPropia
    Assert-AplicacionCerrada

    foreach ($nombre in @($NombreAcceso) + $NombresAccesoAnteriores) {
        Remove-Acceso $nombre
    }

    Remove-Carpeta $Destino
    Remove-Carpeta "$Destino.nueva"
    Remove-Carpeta "$Destino.anterior"

    Write-Host "Aplicación desinstalada."
    Write-Host "Se conservan la base de datos, SQL Server y los archivos de Documentos\FarmasilApp."
}

# Archivos de programa y los accesos comunes piden administrador: se abre otra ventana con ese permiso.
if (-not (Test-Administrador) -and -not $PSBoundParameters.ContainsKey("Destino")) {
    $argumentos = @("-NoProfile", "-ExecutionPolicy", "Bypass", "-File", "`"$PSCommandPath`"")
    foreach ($opcion in "SoloComprobar", "Desinstalar", "Pausar") {
        if ($PSBoundParameters.ContainsKey($opcion)) {
            $argumentos += "-$opcion"
        }
    }

    try {
        $proceso = Start-Process powershell.exe -Verb RunAs -ArgumentList $argumentos -Wait -PassThru
        exit $proceso.ExitCode
    }
    catch {
        Write-Host "Hace falta el permiso de administrador. No se cambió nada." -ForegroundColor Red
        exit 1
    }
}

$codigo = 0

try {
    if ($Desinstalar) {
        Uninstall-Aplicacion
    }
    else {
        $impedimentos = @(Test-Equipo)

        if ($impedimentos) {
            throw ($impedimentos -join " ")
        }

        if ($SoloComprobar) {
            Write-Host "El equipo sirve para instalar FARMASIL."
        }
        else {
            Install-Aplicacion
        }
    }
}
catch {
    Write-Host $_.Exception.Message -ForegroundColor Red
    $codigo = 1
}

if ($Pausar) {
    Write-Host ""
    [void](Read-Host "Presiona Entrar para cerrar")
}

exit $codigo
