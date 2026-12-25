<#
.SYNOPSIS
    Carga por única vez los datos reales de la farmacia (issue #113, DEC-115).

.DESCRIPTION
    Lee la plantilla de Excel que llenó la dueña, valida todas las filas con las reglas de alta de las
    especificaciones e informa todos los errores con su hoja y fila. Solo escribe si no hay ninguno y si
    todas las tablas de la base están vacías, salvo la configuración que crea el esquema; lo hace en una transacción: entra todo o no entra nada.
    Nunca borra. No necesita Excel instalado.

.EXAMPLE
    ./cargar_datos.ps1 -Plantilla C:\datos\farmacia.xlsx -SoloValidar
    Revisa la plantilla sin conectarse a la base.

.EXAMPLE
    ./cargar_datos.ps1 -Plantilla C:\datos\farmacia.xlsx
    Pide la cuenta de la administradora y carga los datos en DB_FARMASIL.
#>
param(
    [Parameter(Mandatory = $true)]
    [string]$Plantilla,

    [string]$Base = "DB_FARMASIL",
    [string]$Servidor = "lpc:localhost\SQLEXPRESS",

    # Cuenta de SQL Server (DEC-114). Su contraseña se lee de la variable de entorno SQLCMDPASSWORD.
    # Sin -Usuario se usa la cuenta de Windows.
    [string]$Usuario = "",

    # Confiar en un certificado autofirmado, como el de un contenedor o el de Express.
    [switch]$ConfiarCertificado,

    # Informa los errores de la plantilla sin conectarse a la base ni escribir.
    [switch]$SoloValidar,

    # Nombre de la cuenta Administrador que se crea en la aplicación. Si falta, se pide.
    [string]$Administrador = "",

    # Contraseña de esa cuenta. Si falta, se pide dos veces sin mostrarla: es la forma normal de uso.
    [System.Security.SecureString]$Contrasena
)

$ErrorActionPreference = "Stop"
Set-StrictMode -Version Latest

Add-Type -AssemblyName System.IO.Compression

$Invariante = [System.Globalization.CultureInfo]::InvariantCulture
$Hoy = (Get-Date).Date

# Columnas de cada hoja, en el orden de la plantilla.
$Columnas = [ordered]@{
    "Proveedores"     = @("RUC", "Razón social", "Teléfono")
    "Medicamentos"    = @("Nombre", "Acción terapéutica", "Stock mínimo", "Proveedor habitual")
    "Remesas"         = @("Medicamento", "Número de lote", "Fecha de vencimiento", "Cantidad", "Proveedor que la entregó",
        "Tipo", "Marca o laboratorio", "Precio por unidad", "Precio por blíster", "Unidades por blíster",
        "Precio por caja", "Unidades por caja", "Costo pagado", "Unidades compradas por ese costo", "Código de barras")
    "Métodos de pago" = @("Método de pago")
}

$Errores = New-Object System.Collections.Generic.List[string]

# DEC-136: las acciones terapéuticas de la plantilla, con la primera escritura de cada una, y las que se unieron a ellas.
$Acciones = New-Object System.Collections.Generic.List[string]
$AccionesUnidas = New-Object System.Collections.Generic.List[string]
$MaximoAccion = 150

# Compara como la columna nombre de TBL_ACCIONES_TERAPEUTICAS (Modern_Spanish_CI_AI): no distingue mayúsculas ni tildes,
# pero la ñ es otra letra.
$ComparadorDeAcciones = [System.Globalization.CultureInfo]::GetCultureInfo("es-ES").CompareInfo
$OpcionesDeAcciones = [System.Globalization.CompareOptions]"IgnoreCase, IgnoreNonSpace, IgnoreKanaType, IgnoreWidth"

function Add-ErrorDeFila([string]$Hoja, [int]$Fila, [string]$Mensaje) {
    $Errores.Add("$Hoja, fila ${Fila}: $Mensaje")
}

# =========================================================
# Lectura del .xlsx: es un ZIP con documentos XML
# =========================================================

function Read-Parte([System.IO.Compression.ZipArchive]$Zip, [string]$Nombre) {
    $entrada = $Zip.GetEntry($Nombre)

    if ($null -eq $entrada) {
        return $null
    }

    $flujo = $entrada.Open()
    try {
        $documento = New-Object System.Xml.XmlDocument
        $documento.PreserveWhitespace = $true
        $documento.XmlResolver = $null
        $documento.Load($flujo)
        return , $documento
    }
    finally {
        $flujo.Dispose()
    }
}

function Get-Nodos([System.Xml.XmlNode]$Nodo, [string]$Etiqueta) {
    $raiz = if ($Nodo -is [System.Xml.XmlDocument]) { $Nodo.get_DocumentElement() } else { $Nodo }
    return , @($raiz.GetElementsByTagName($Etiqueta, $raiz.get_NamespaceURI()))
}

# Une los fragmentos de un texto con formato y omite las guías fonéticas (rPh).
function Get-TextoEnriquecido([System.Xml.XmlNode]$Nodo) {
    $texto = New-Object System.Text.StringBuilder

    foreach ($t in (Get-Nodos $Nodo "t")) {
        if ($t.get_ParentNode().get_LocalName() -ne "rPh") {
            [void]$texto.Append($t.get_InnerText())
        }
    }

    return $texto.ToString()
}

# Devuelve el tipo (texto, numero, error u otro) y el valor de una celda, o $null si está vacía.
function Read-Celda([System.Xml.XmlNode]$Celda, $TextosCompartidos) {
    $tipo = $Celda.GetAttribute("t")

    if ($tipo -eq "inlineStr") {
        $resultado = @{ Tipo = "texto"; Valor = (Get-TextoEnriquecido $Celda) }
    }
    else {
        $valores = Get-Nodos $Celda "v"

        if ($valores.Count -eq 0) {
            return $null
        }

        $crudo = $valores[0].get_InnerText()

        if ($tipo -eq "s") {
            $resultado = @{ Tipo = "texto"; Valor = $TextosCompartidos[[int]$crudo] }
        }
        elseif ($tipo -eq "str") {
            $resultado = @{ Tipo = "texto"; Valor = $crudo }
        }
        elseif ($tipo -eq "" -or $tipo -eq "n") {
            $resultado = @{ Tipo = "numero"; Valor = $crudo }
        }
        else {
            # e: error de una fórmula, como #N/A. b: VERDADERO o FALSO. d: fecha ISO, que Excel no escribe.
            $resultado = @{ Tipo = "invalido"; Valor = $crudo }
        }
    }

    if ([string]::IsNullOrWhiteSpace($resultado.Valor)) {
        return $null
    }

    return $resultado
}

function Get-IndiceDeColumna([string]$Referencia) {
    $indice = 0

    foreach ($letra in ($Referencia -replace "[0-9]", "").ToCharArray()) {
        $indice = $indice * 26 + ([int]$letra - [int][char]"A" + 1)
    }

    return $indice - 1
}

# Filas con datos de una hoja, sin la de títulos: número de fila y celdas por título.
function Read-Hoja([System.Xml.XmlDocument]$Documento, $TextosCompartidos, [string]$Hoja) {
    $titulos = $Columnas[$Hoja]
    $encabezado = @{}
    $filas = New-Object System.Collections.Generic.List[object]
    $numero = 0

    foreach ($nodoFila in (Get-Nodos $Documento "row")) {
        $numero = if ($nodoFila.HasAttribute("r")) { [int]$nodoFila.GetAttribute("r") } else { $numero + 1 }
        $celdas = @{}
        $columna = -1

        foreach ($nodoCelda in (Get-Nodos $nodoFila "c")) {
            $columna = if ($nodoCelda.HasAttribute("r")) { Get-IndiceDeColumna $nodoCelda.GetAttribute("r") } else { $columna + 1 }

            if ($columna -lt $titulos.Count) {
                $leida = Read-Celda $nodoCelda $TextosCompartidos

                if ($null -ne $leida) {
                    $celdas[$titulos[$columna]] = $leida
                }
            }
        }

        if ($numero -eq 1) {
            $encabezado = $celdas
        }
        elseif ($celdas.Count -gt 0) {
            $filas.Add([pscustomobject]@{ Numero = $numero; Celdas = $celdas })
        }
    }

    foreach ($titulo in $titulos) {
        if (-not $encabezado.ContainsKey($titulo) -or $encabezado[$titulo].Valor.Trim() -ne $titulo) {
            $posicion = [char]([int][char]"A" + [array]::IndexOf($titulos, $titulo))
            Add-ErrorDeFila $Hoja 1 "La columna $posicion debe titularse «$titulo». Use la plantilla sin cambiar sus títulos."
        }
    }

    return , $filas
}

function Read-Plantilla([string]$Ruta) {
    if (-not (Test-Path -LiteralPath $Ruta -PathType Leaf)) {
        throw "No se encontró la plantilla: $Ruta"
    }

    # ReadWrite: permite leerla aunque siga abierta en Excel. Se lee lo último que se guardó.
    $archivo = [System.IO.File]::Open(
        (Resolve-Path -LiteralPath $Ruta).ProviderPath,
        [System.IO.FileMode]::Open,
        [System.IO.FileAccess]::Read,
        [System.IO.FileShare]::ReadWrite)

    try {
        try {
            $zip = New-Object System.IO.Compression.ZipArchive($archivo)
        }
        catch {
            throw "El archivo no es un libro de Excel (.xlsx): $Ruta"
        }

        $libro = Read-Parte $zip "xl/workbook.xml"
        $relaciones = Read-Parte $zip "xl/_rels/workbook.xml.rels"

        if ($null -eq $libro -or $null -eq $relaciones) {
            throw "El archivo no es un libro de Excel (.xlsx): $Ruta"
        }

        # Los libros antiguos de Mac cuentan las fechas desde 1904.
        $propiedades = Get-Nodos $libro "workbookPr"
        $desde1904 = $propiedades.Count -gt 0 -and $propiedades[0].GetAttribute("date1904") -in @("1", "true")

        $textos = New-Object System.Collections.Generic.List[string]
        $compartidos = Read-Parte $zip "xl/sharedStrings.xml"

        if ($null -ne $compartidos) {
            foreach ($nodo in (Get-Nodos $compartidos "si")) {
                $textos.Add((Get-TextoEnriquecido $nodo))
            }
        }

        $destinos = @{}
        foreach ($relacion in (Get-Nodos $relaciones "Relationship")) {
            $destino = $relacion.GetAttribute("Target")
            $destinos[$relacion.GetAttribute("Id")] =
                if ($destino.StartsWith("/")) { $destino.Substring(1) } else { "xl/$destino" }
        }

        $partes = @{}
        foreach ($nodoHoja in (Get-Nodos $libro "sheet")) {
            $id = @($nodoHoja.get_Attributes() | Where-Object { $_.get_LocalName() -eq "id" })[0].get_Value()
            $partes[$nodoHoja.GetAttribute("name").Trim()] = $destinos[$id]
        }

        $hojas = @{}
        foreach ($hoja in $Columnas.Keys) {
            if ($partes.ContainsKey($hoja)) {
                $hojas[$hoja] = Read-Hoja (Read-Parte $zip $partes[$hoja]) $textos $hoja
            }
            else {
                $Errores.Add("Falta la hoja «$hoja».")
                $hojas[$hoja] = New-Object System.Collections.Generic.List[object]
            }
        }

        return [pscustomobject]@{ Hojas = $hojas; Desde1904 = $desde1904 }
    }
    finally {
        $archivo.Dispose()
    }
}

# =========================================================
# Conversión de las celdas. Cada función anota el error y devuelve $null.
# El .xlsx guarda los números con punto y las fechas como número, sin importar el idioma del equipo.
# =========================================================

function Get-Celda([string]$Hoja, $Fila, [string]$Columna, [switch]$Opcional) {
    $celda = $Fila.Celdas[$Columna]

    if ($null -eq $celda) {
        if (-not $Opcional) {
            Add-ErrorDeFila $Hoja $Fila.Numero "Falta «$Columna»."
        }

        return $null
    }

    if ($celda.Tipo -eq "invalido") {
        Add-ErrorDeFila $Hoja $Fila.Numero "«$Columna» no tiene un valor válido ($($celda.Valor))."
        return $null
    }

    return $celda
}

function Get-Texto([string]$Hoja, $Fila, [string]$Columna, [int]$Maximo, [switch]$Opcional) {
    $celda = Get-Celda $Hoja $Fila $Columna -Opcional:$Opcional

    if ($null -eq $celda) {
        return $null
    }

    # Como número, Excel ya pudo quitar ceros a la izquierda o convertir un lote «12E5» en 1200000.
    if ($celda.Tipo -eq "numero") {
        Add-ErrorDeFila $Hoja $Fila.Numero "«$Columna» está guardado como número. Ponga la celda en formato Texto y vuelva a escribirlo."
        return $null
    }

    $texto = $celda.Valor.Trim()

    if ($texto.Length -gt $Maximo) {
        Add-ErrorDeFila $Hoja $Fila.Numero "«$Columna» supera los $Maximo caracteres."
        return $null
    }

    return $texto
}

# Devuelve el literal que guarda la base (DEC-031, DEC-137).
function Get-TipoDeMedicamento([string]$Hoja, $Fila, [string]$Columna) {
    $texto = Get-Texto $Hoja $Fila $Columna 60

    if ($null -eq $texto) {
        return $null
    }

    if ($texto -in @("Genérico", "Generico")) {
        return "Generico"
    }

    if ($texto -eq "Comercial") {
        return "Comercial"
    }

    Add-ErrorDeFila $Hoja $Fila.Numero "«$Columna» debe ser Genérico o Comercial («$texto»)."
    return $null
}

function Get-Numero([string]$Hoja, $Fila, [string]$Columna, [switch]$Opcional) {
    $celda = Get-Celda $Hoja $Fila $Columna -Opcional:$Opcional

    if ($null -eq $celda) {
        return $null
    }

    $numero = 0.0

    if ($celda.Tipo -ne "numero" -or
        -not [double]::TryParse($celda.Valor, [System.Globalization.NumberStyles]::Float, $Invariante, [ref]$numero)) {
        Add-ErrorDeFila $Hoja $Fila.Numero "«$Columna» debe ser un número, sin letras ni símbolos («$($celda.Valor)»)."
        return $null
    }

    return $numero
}

function Get-Entero([string]$Hoja, $Fila, [string]$Columna, [int]$Minimo, [string]$Mensaje, [switch]$Opcional) {
    $numero = Get-Numero $Hoja $Fila $Columna -Opcional:$Opcional

    if ($null -eq $numero) {
        return $null
    }

    if ($numero -lt $Minimo -or $numero -gt [int]::MaxValue -or $numero -ne [Math]::Floor($numero)) {
        Add-ErrorDeFila $Hoja $Fila.Numero $Mensaje
        return $null
    }

    return [int]$numero
}

function Get-Precio([string]$Hoja, $Fila, [string]$Columna, [switch]$Opcional) {
    $numero = Get-Numero $Hoja $Fila $Columna -Opcional:$Opcional

    if ($null -eq $numero) {
        return $null
    }

    # DECIMAL(10,2) del diccionario de datos.
    if ($numero -lt 0 -or $numero -gt 99999999.99) {
        Add-ErrorDeFila $Hoja $Fila.Numero "«$Columna» debe estar entre 0 y 99999999.99."
        return $null
    }

    # Pasar de double a decimal quita el ruido binario: 2.5499999999999998 vuelve a ser 2.55.
    $precio = [decimal]$numero

    if ($precio -ne [Math]::Round($precio, 2)) {
        Add-ErrorDeFila $Hoja $Fila.Numero "«$Columna» admite solo dos decimales."
        return $null
    }

    return $precio
}

# DEC-135: dos datos que van juntos o faltan los dos. Una celda con un valor no válido ya tiene su propio error.
function Test-Pareja([string]$Hoja, $Fila, [string]$Primera, [string]$Segunda) {
    if ($Fila.Celdas.ContainsKey($Primera) -ne $Fila.Celdas.ContainsKey($Segunda)) {
        Add-ErrorDeFila $Hoja $Fila.Numero "«$Primera» y «$Segunda» van juntos: llene los dos o deje los dos vacíos."
    }
}

function Get-Fecha([string]$Hoja, $Fila, [string]$Columna, [bool]$Desde1904) {
    $celda = Get-Celda $Hoja $Fila $Columna

    if ($null -eq $celda) {
        return $null
    }

    $fecha = [datetime]::MinValue

    if ($celda.Tipo -eq "texto") {
        if ([datetime]::TryParseExact(
                $celda.Valor.Trim(), "dd/MM/yyyy", $Invariante,
                [System.Globalization.DateTimeStyles]::None, [ref]$fecha)) {
            return $fecha
        }
    }
    else {
        $serie = 0.0

        if ([double]::TryParse($celda.Valor, [System.Globalization.NumberStyles]::Float, $Invariante, [ref]$serie)) {
            if ($Desde1904) {
                $serie += 1462
            }

            # 61 es el 01/03/1900 y 2958466, el primer valor posterior al 31/12/9999.
            if ($serie -ge 61 -and $serie -lt 2958466) {
                return [datetime]::FromOADate($serie).Date
            }
        }
    }

    Add-ErrorDeFila $Hoja $Fila.Numero "«$Columna» debe ser una fecha, por ejemplo 31/12/2027 («$($celda.Valor)»)."
    return $null
}

# Anota la clave y avisa si ya estaba. No distingue mayúsculas, igual que la intercalación de la base.
function Test-Repetido([hashtable]$Vistos, [string]$Clave, [string]$Hoja, [int]$Fila, [string]$Mensaje) {
    if ($Vistos.ContainsKey($Clave)) {
        Add-ErrorDeFila $Hoja $Fila "$Mensaje (fila $($Vistos[$Clave]))."
        return $true
    }

    $Vistos[$Clave] = $Fila
    return $false
}

# =========================================================
# Validación. Repite las reglas de alta de los servicios de Modelo (DEC-115); si una cambia allí, cambia aquí.
# =========================================================

function Get-Proveedores($Filas) {
    $hoja = "Proveedores"
    $rucs = @{}
    $nombres = @{}
    $validos = New-Object System.Collections.Generic.List[object]

    foreach ($fila in $Filas) {
        $ruc = Get-Texto $hoja $fila "RUC" 255
        $razonSocial = Get-Texto $hoja $fila "Razón social" 150
        $telefono = Get-Texto $hoja $fila "Teléfono" 15 -Opcional

        # ESP-0037: RUC de 11 dígitos y sin repetir.
        if ($null -ne $ruc) {
            if ($ruc -cnotmatch "\A[0-9]{11}\z") {
                Add-ErrorDeFila $hoja $fila.Numero "El RUC debe tener 11 dígitos («$ruc»)."
            }
            else {
                [void](Test-Repetido $rucs $ruc $hoja $fila.Numero "El RUC $ruc ya está en la hoja")
            }
        }

        # Regla de la plantilla, no de ESP-0037: las otras hojas nombran al proveedor por su razón social.
        if ($null -ne $razonSocial -and
            -not (Test-Repetido $nombres $razonSocial $hoja $fila.Numero "La razón social «$razonSocial» ya está en la hoja")) {
            $validos.Add([pscustomobject]@{ Ruc = $ruc; RazonSocial = $razonSocial; Telefono = $telefono })
        }
    }

    return , $validos
}

# DEC-136: la acción ya anotada que solo difiere en mayúsculas o tildes. Si no hay ninguna, anota esta escritura.
function Resolve-Accion([string]$Texto) {
    foreach ($anotada in $Acciones) {
        if ($ComparadorDeAcciones.Compare($anotada, $Texto, $OpcionesDeAcciones) -eq 0) {
            if ($anotada -cne $Texto) {
                $aviso = "«$Texto» se une a «$anotada»."

                if (-not $AccionesUnidas.Contains($aviso)) {
                    $AccionesUnidas.Add($aviso)
                }
            }

            return $anotada
        }
    }

    $Acciones.Add($Texto)
    return $Texto
}

# DEC-136: una celda con una o más acciones, separadas por punto y coma. Los trozos vacíos se ignoran.
function Get-Acciones([string]$Hoja, $Fila, [string]$Columna) {
    $deLaFila = New-Object System.Collections.Generic.List[string]
    $texto = Get-Texto $Hoja $Fila $Columna ([int]::MaxValue)

    if ($null -eq $texto) {
        return , $deLaFila
    }

    $trozos = @($texto.Split(";") | ForEach-Object { ($_ -replace "\s+", " ").Trim() } | Where-Object { $_ -ne "" })

    if ($trozos.Count -eq 0) {
        Add-ErrorDeFila $Hoja $Fila.Numero "«$Columna» no tiene ninguna acción."
    }

    foreach ($trozo in $trozos) {
        if ($trozo.Length -gt $MaximoAccion) {
            Add-ErrorDeFila $Hoja $Fila.Numero "«$Columna»: cada acción admite hasta $MaximoAccion caracteres."
            continue
        }

        $accion = Resolve-Accion $trozo

        if (-not $deLaFila.Contains($accion)) {
            $deLaFila.Add($accion)
        }
    }

    return , $deLaFila
}

function Get-Medicamentos($Filas, [hashtable]$ProveedoresPorNombre) {
    $hoja = "Medicamentos"
    $nombres = @{}
    $validos = New-Object System.Collections.Generic.List[object]

    foreach ($fila in $Filas) {
        # ESP-0005: nombre y al menos una acción terapéutica; stock mínimo mayor o igual a cero; proveedor registrado.
        $nombre = Get-Texto $hoja $fila "Nombre" 100
        $accionesDelMedicamento = Get-Acciones $hoja $fila "Acción terapéutica"
        $stockMinimo = Get-Entero $hoja $fila "Stock mínimo" 0 "«Stock mínimo» debe ser un entero mayor o igual a cero."
        $proveedor = Get-Texto $hoja $fila "Proveedor habitual" 150

        if ($null -ne $proveedor -and -not $ProveedoresPorNombre.ContainsKey($proveedor)) {
            Add-ErrorDeFila $hoja $fila.Numero "El proveedor «$proveedor» no está en la hoja Proveedores."
        }

        # Regla de la plantilla, no de ESP-0005: las remesas nombran al medicamento por su nombre.
        if ($null -ne $nombre -and
            -not (Test-Repetido $nombres $nombre $hoja $fila.Numero "El medicamento «$nombre» ya está en la hoja; agregue lo que los distingue")) {
            $validos.Add([pscustomobject]@{
                    Nombre = $nombre; Acciones = $accionesDelMedicamento; StockMinimo = $stockMinimo; Proveedor = $proveedor
                })
        }
    }

    return , $validos
}

function Get-Remesas($Filas, [hashtable]$MedicamentosPorNombre, [hashtable]$ProveedoresPorNombre, [bool]$Desde1904) {
    $hoja = "Remesas"
    $lotes = @{}
    $codigos = @{}
    $validas = New-Object System.Collections.Generic.List[object]

    foreach ($fila in $Filas) {
        $medicamento = Get-Texto $hoja $fila "Medicamento" 100
        $lote = Get-Texto $hoja $fila "Número de lote" 30
        $vencimiento = Get-Fecha $hoja $fila "Fecha de vencimiento" $Desde1904
        $cantidad = Get-Entero $hoja $fila "Cantidad" 1 "«Cantidad» debe ser un entero mayor que cero. No anote remesas sin unidades."
        $proveedor = Get-Texto $hoja $fila "Proveedor que la entregó" 150 -Opcional
        $tipo = Get-TipoDeMedicamento $hoja $fila "Tipo"
        $marca = Get-Texto $hoja $fila "Marca o laboratorio" 60 -Opcional
        $precioUnidad = Get-Precio $hoja $fila "Precio por unidad"
        $precioBlister = Get-Precio $hoja $fila "Precio por blíster" -Opcional
        $unidadesBlister = Get-Entero $hoja $fila "Unidades por blíster" 2 "«Unidades por blíster» debe ser un entero mayor que uno." -Opcional
        $precioCaja = Get-Precio $hoja $fila "Precio por caja" -Opcional
        $unidadesCaja = Get-Entero $hoja $fila "Unidades por caja" 2 "«Unidades por caja» debe ser un entero mayor que uno." -Opcional
        $pagado = Get-Precio $hoja $fila "Costo pagado" -Opcional
        $compradas = Get-Entero $hoja $fila "Unidades compradas por ese costo" 1 "«Unidades compradas por ese costo» debe ser un entero mayor que cero." -Opcional
        $codigo = Get-Texto $hoja $fila "Código de barras" 50 -Opcional

        Test-Pareja $hoja $fila "Precio por blíster" "Unidades por blíster"
        Test-Pareja $hoja $fila "Precio por caja" "Unidades por caja"
        Test-Pareja $hoja $fila "Costo pagado" "Unidades compradas por ese costo"

        # DEC-135: se guarda por unidad, como ReglaCostoRemesa.PorUnidad. Sin costo queda vacío, que no es lo mismo que cero.
        $costo = $null
        if ($null -ne $pagado -and $null -ne $compradas) {
            $costo = [decimal]::Round($pagado / $compradas, 4, [MidpointRounding]::AwayFromZero)

            if ($costo -gt 999999.9999) {
                Add-ErrorDeFila $hoja $fila.Numero "El costo por unidad supera 999999.9999. Revise «Costo pagado» y «Unidades compradas por ese costo»."
            }
        }

        # DEC-137: la marca es obligatoria si el medicamento es comercial.
        if ($tipo -eq "Comercial" -and -not $fila.Celdas.ContainsKey("Marca o laboratorio")) {
            Add-ErrorDeFila $hoja $fila.Numero "Falta «Marca o laboratorio», obligatoria si el tipo es Comercial."
        }

        # ESP-0041: medicamento y proveedor registrados, lote sin repetir en el medicamento y la marca, y vencimiento futuro.
        if ($null -ne $medicamento) {
            if (-not $MedicamentosPorNombre.ContainsKey($medicamento)) {
                Add-ErrorDeFila $hoja $fila.Numero "El medicamento «$medicamento» no está en la hoja Medicamentos."
            }
            elseif ($null -ne $lote) {
                $deMarca = if ($null -ne $marca) { ", marca «$marca»," } else { "" }
                [void](Test-Repetido $lotes "$medicamento`n$lote`n$marca" $hoja $fila.Numero "El lote «$lote» de «$medicamento»$deMarca ya está en la hoja")
            }
        }

        if ($null -ne $proveedor -and -not $ProveedoresPorNombre.ContainsKey($proveedor)) {
            Add-ErrorDeFila $hoja $fila.Numero "El proveedor «$proveedor» no está en la hoja Proveedores."
        }

        if ($null -ne $vencimiento -and $vencimiento -le $Hoy) {
            Add-ErrorDeFila $hoja $fila.Numero "La fecha de vencimiento ($($vencimiento.ToString("dd/MM/yyyy", $Invariante))) debe ser posterior a hoy. No anote remesas vencidas."
        }

        # DEC-137: un código identifica un solo medicamento, tipo y marca; se puede repetir en sus demás remesas.
        if ($null -ne $codigo -and $null -ne $medicamento -and $null -ne $tipo) {
            $duenoDelCodigo = "$medicamento`n$tipo`n$marca"

            if (-not $codigos.ContainsKey($codigo)) {
                $codigos[$codigo] = @{ Dueno = $duenoDelCodigo; Fila = $fila.Numero }
            }
            elseif ($codigos[$codigo].Dueno -ne $duenoDelCodigo) {
                Add-ErrorDeFila $hoja $fila.Numero "El código de barras «$codigo» ya está en otro medicamento, tipo o marca (fila $($codigos[$codigo].Fila))."
            }
        }

        $validas.Add([pscustomobject]@{
                Medicamento = $medicamento; Lote = $lote; Vencimiento = $vencimiento; Cantidad = $cantidad; Proveedor = $proveedor
                Tipo = $tipo; Marca = $marca; Codigo = $codigo
                PrecioUnidad = $precioUnidad; PrecioBlister = $precioBlister; UnidadesBlister = $unidadesBlister
                PrecioCaja = $precioCaja; UnidadesCaja = $unidadesCaja; Costo = $costo
            })
    }

    return , $validas
}

function Get-MetodosDePago($Filas) {
    $hoja = "Métodos de pago"
    $nombres = @{}
    $validos = New-Object System.Collections.Generic.List[object]

    foreach ($fila in $Filas) {
        # ESP-0017: nombre obligatorio y sin repetir.
        $nombre = Get-Texto $hoja $fila "Método de pago" 50

        if ($null -ne $nombre -and
            -not (Test-Repetido $nombres $nombre $hoja $fila.Numero "El método «$nombre» ya está en la hoja")) {
            $validos.Add($nombre)
        }
    }

    return , $validos
}

# =========================================================
# Cuenta de la administradora (ESP-0033)
# =========================================================

function Get-TextoPlano([System.Security.SecureString]$Secreto) {
    return (New-Object System.Net.NetworkCredential("", $Secreto)).Password
}

function Read-ContrasenaNueva {
    while ($true) {
        $primera = Read-Host "Contraseña (no se muestra)" -AsSecureString
        $segunda = Read-Host "Repita la contraseña" -AsSecureString

        if ($primera.Length -eq 0) {
            Write-Host "La contraseña es obligatoria."
        }
        elseif ((Get-TextoPlano $primera) -cne (Get-TextoPlano $segunda)) {
            Write-Host "Las contraseñas no coinciden. Escríbalas de nuevo."
        }
        else {
            return $primera
        }
    }
}

# Formato de DEC-041, con las iteraciones y la sal de HashContrasenasPbkdf2 (Modelo/Seguridad).
function Get-HashDeContrasena([System.Security.SecureString]$Secreto) {
    $iteraciones = 100000
    $sal = New-Object byte[] 16

    $generador = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    try { $generador.GetBytes($sal) } finally { $generador.Dispose() }

    $derivador = New-Object System.Security.Cryptography.Rfc2898DeriveBytes(
        [System.Text.Encoding]::UTF8.GetBytes((Get-TextoPlano $Secreto)),
        $sal,
        $iteraciones,
        [System.Security.Cryptography.HashAlgorithmName]::SHA256)
    try { $hash = $derivador.GetBytes(32) } finally { $derivador.Dispose() }

    return "PBKDF2-SHA256`$$iteraciones`$$([Convert]::ToBase64String($sal))`$$([Convert]::ToBase64String($hash))"
}

# =========================================================
# Base de datos
# =========================================================

function Invoke-Escalar($Conexion, $Transaccion, [string]$Sql, [hashtable]$Parametros = @{}) {
    $comando = $Conexion.CreateCommand()

    try {
        $comando.Transaction = $Transaccion
        $comando.CommandText = $Sql

        foreach ($nombre in $Parametros.Keys) {
            $valor = if ($null -eq $Parametros[$nombre]) { [DBNull]::Value } else { $Parametros[$nombre] }
            [void]$comando.Parameters.AddWithValue("@$nombre", $valor)
        }

        return $comando.ExecuteScalar()
    }
    finally {
        $comando.Dispose()
    }
}

# La carga solo entra en una base recién creada: sus tablas existen y están todas vacías. TBL_CONFIGURACION no cuenta:
# 001_esquema.sql la crea con su única fila (DEC-147).
function Assert-BaseVacia($Conexion, $Transaccion) {
    $lista = Invoke-Escalar $Conexion $Transaccion @"
SELECT STRING_AGG(CAST(QUOTENAME(s.name) + N'.' + QUOTENAME(t.name) AS NVARCHAR(MAX)), N'|')
FROM sys.tables AS t
INNER JOIN sys.schemas AS s ON s.schema_id = t.schema_id
WHERE t.is_ms_shipped = 0 AND t.name <> N'TBL_CONFIGURACION';
"@

    if ($lista -is [DBNull]) {
        throw "La base '$Base' no tiene tablas. Créela antes con recrear.ps1 -Base $Base -SinDatosPrueba."
    }

    $conDatos = @($lista.Split("|") | Where-Object {
            [int](Invoke-Escalar $Conexion $Transaccion "SELECT CASE WHEN EXISTS (SELECT 1 FROM $_) THEN 1 ELSE 0 END;") -eq 1
        })

    if ($conDatos.Count -gt 0) {
        throw "La base '$Base' ya tiene datos en $($conDatos -join ', '). No se cargó nada: la carga necesita una base recién creada con recrear.ps1 -SinDatosPrueba."
    }
}

# DEC-119: sin esta opción la aplicación no puede leer ventas ni devoluciones. 001_esquema.sql la activa; una base anterior no la tiene.
function Assert-OpcionDeLaBase($Conexion) {
    $estado = Invoke-Escalar $Conexion $null "SELECT snapshot_isolation_state FROM sys.databases WHERE database_id = DB_ID();"

    if ([int]$estado -ne 1) {
        throw "La base '$Base' no tiene activa la opción ALLOW_SNAPSHOT_ISOLATION. No se cargó nada. Vuelva a crearla con recrear.ps1 -Base $Base -SinDatosPrueba."
    }
}

# =========================================================
# Programa
# =========================================================

Write-Host "Plantilla: $Plantilla"

$libroLeido = Read-Plantilla $Plantilla
$proveedores = Get-Proveedores $libroLeido.Hojas["Proveedores"]

$proveedoresPorNombre = @{}
foreach ($p in $proveedores) { $proveedoresPorNombre[$p.RazonSocial] = $p }

$medicamentos = Get-Medicamentos $libroLeido.Hojas["Medicamentos"] $proveedoresPorNombre

$medicamentosPorNombre = @{}
foreach ($m in $medicamentos) { $medicamentosPorNombre[$m.Nombre] = $m }

$remesas = Get-Remesas $libroLeido.Hojas["Remesas"] $medicamentosPorNombre $proveedoresPorNombre $libroLeido.Desde1904
$metodos = Get-MetodosDePago $libroLeido.Hojas["Métodos de pago"]

# Sin proveedores, medicamentos o métodos de pago no se puede vender.
foreach ($hoja in @("Proveedores", "Medicamentos", "Métodos de pago")) {
    if ($libroLeido.Hojas[$hoja].Count -eq 0) {
        $Errores.Add("La hoja «$hoja» no tiene datos.")
    }
}

Write-Host ""
foreach ($hoja in $Columnas.Keys) {
    Write-Host "${hoja}: $($libroLeido.Hojas[$hoja].Count) filas"
}

$conRemesa = @{}
foreach ($r in $remesas) { if ($null -ne $r.Medicamento) { $conRemesa[$r.Medicamento] = $true } }
$sinRemesa = @($medicamentos | Where-Object { -not $conRemesa.ContainsKey($_.Nombre) })

if ($sinRemesa.Count -gt 0) {
    Write-Host ""
    Write-Host "Aviso: medicamentos sin remesas, que quedarían sin existencias ($($sinRemesa.Count)):"
    $sinRemesa | ForEach-Object { Write-Host "  - $($_.Nombre)" }
}

# DEC-136: la lista final, también con -SoloValidar, para corregir en la plantilla dos nombres casi iguales.
if ($Acciones.Count -gt 0) {
    Write-Host ""
    Write-Host "Acciones terapéuticas ($($Acciones.Count)). Revise que no haya dos que sean la misma:"

    foreach ($accion in ($Acciones | Sort-Object)) {
        $cuantos = @($medicamentos | Where-Object { $_.Acciones.Contains($accion) }).Count
        Write-Host "  - ${accion}: $cuantos $(if ($cuantos -eq 1) { "medicamento" } else { "medicamentos" })"
    }
}

if ($AccionesUnidas.Count -gt 0) {
    Write-Host ""
    Write-Host "Aviso: acciones que solo difieren en mayúsculas o tildes ($($AccionesUnidas.Count)):"
    $AccionesUnidas | ForEach-Object { Write-Host "  - $_" }
}

Write-Host ""
if ($Errores.Count -gt 0) {
    Write-Host "Errores en la plantilla ($($Errores.Count)). No se cargó nada:"
    $Errores | ForEach-Object { Write-Host "  - $_" }
    exit 1
}

Write-Host "La plantilla no tiene errores."

if ($SoloValidar) {
    exit 0
}

$cadena = New-Object System.Data.SqlClient.SqlConnectionStringBuilder
$cadena["Data Source"] = $Servidor
$cadena["Initial Catalog"] = $Base

if ($Usuario) {
    if (-not $env:SQLCMDPASSWORD) {
        throw "Con -Usuario, define antes la variable de entorno SQLCMDPASSWORD con la contraseña de '$Usuario'."
    }

    $cadena["User ID"] = $Usuario
    $cadena["Password"] = $env:SQLCMDPASSWORD
}
else {
    $cadena["Integrated Security"] = $true
}

if ($ConfiarCertificado) {
    $cadena["Encrypt"] = $true
    $cadena["TrustServerCertificate"] = $true
}

$conexion = New-Object System.Data.SqlClient.SqlConnection($cadena.get_ConnectionString())

try {
    $conexion.Open()

    Write-Host ""
    Write-Host "Servidor: $Servidor"
    Write-Host "Base: $Base"

    # Antes de pedir la cuenta, para no hacerla escribir en vano. Se repite dentro de la transacción.
    Assert-BaseVacia $conexion $null
    Assert-OpcionDeLaBase $conexion

    # ESP-0033: nombre obligatorio y de hasta 50 caracteres; contraseña obligatoria, que no se recorta.
    if (-not $Administrador) {
        Write-Host ""
        Write-Host "Cuenta de la administradora de la farmacia. Con ella se crean las demás en la aplicación."
        $Administrador = Read-Host "Nombre de usuario"
    }

    $Administrador = $Administrador.Trim()

    if ($Administrador.Length -eq 0 -or $Administrador.Length -gt 50) {
        throw "El nombre de usuario es obligatorio y admite hasta 50 caracteres."
    }

    if ($null -eq $Contrasena) {
        $Contrasena = Read-ContrasenaNueva
    }
    elseif ($Contrasena.Length -eq 0) {
        throw "La contraseña es obligatoria."
    }

    $hashContrasena = Get-HashDeContrasena $Contrasena
    $transaccion = $conexion.BeginTransaction()

    try {
        Assert-BaseVacia $conexion $transaccion

        $idAdministrador = [int](Invoke-Escalar $conexion $transaccion @"
INSERT INTO dbo.TBL_USUARIOS (nombre_usuario, contrasena, rol, estado)
OUTPUT INSERTED.id_usuario
VALUES (@nombre, @hash, N'Administrador', N'Activo');
"@ @{ nombre = $Administrador; hash = $hashContrasena })

        $idProveedor = @{}
        foreach ($p in $proveedores) {
            $idProveedor[$p.RazonSocial] = [int](Invoke-Escalar $conexion $transaccion @"
INSERT INTO dbo.TBL_PROVEEDORES (ruc, razon_social, telefono, estado)
OUTPUT INSERTED.id_proveedor
VALUES (@ruc, @razon_social, @telefono, N'Activo');
"@ @{ ruc = $p.Ruc; razon_social = $p.RazonSocial; telefono = $p.Telefono })
        }

        foreach ($m in $metodos) {
            [void](Invoke-Escalar $conexion $transaccion @"
INSERT INTO dbo.TBL_METODOS_PAGO (nombre_metodo, estado)
VALUES (@nombre, N'Activo');
"@ @{ nombre = $m })
        }

        $idAccion = New-Object "System.Collections.Generic.Dictionary[string,int]" ([System.StringComparer]::Ordinal)
        foreach ($accion in $Acciones) {
            $idAccion[$accion] = [int](Invoke-Escalar $conexion $transaccion @"
INSERT INTO dbo.TBL_ACCIONES_TERAPEUTICAS (nombre, estado)
OUTPUT INSERTED.id_accion
VALUES (@nombre, N'Activo');
"@ @{ nombre = $accion })
        }

        $idProducto = @{}
        foreach ($m in $medicamentos) {
            $idProducto[$m.Nombre] = [int](Invoke-Escalar $conexion $transaccion @"
INSERT INTO dbo.TBL_PRODUCTOS (nombre, estado_producto, id_proveedor, stock_minimo)
OUTPUT INSERTED.id_producto
VALUES (@nombre, N'Disponible', @id_proveedor, @stock_minimo);
"@ @{
                    nombre = $m.Nombre
                    id_proveedor = $idProveedor[$m.Proveedor]; stock_minimo = $m.StockMinimo
                })

            foreach ($accion in $m.Acciones) {
                [void](Invoke-Escalar $conexion $transaccion @"
INSERT INTO dbo.TBL_PRODUCTOS_ACCIONES (id_producto, id_accion)
VALUES (@id_producto, @id_accion);
"@ @{ id_producto = $idProducto[$m.Nombre]; id_accion = $idAccion[$accion] })
            }
        }

        # ESP-0041: la remesa entra 'Disponible', con la fecha de la carga como ingreso y, si no se indicó otro,
        # con el proveedor habitual del medicamento. Su código de barras se registra una sola vez (DEC-137).
        $codigosRegistrados = @{}
        foreach ($r in $remesas) {
            $entregadaPor = if ($null -ne $r.Proveedor) { $r.Proveedor } else { $medicamentosPorNombre[$r.Medicamento].Proveedor }

            $idLote = [int](Invoke-Escalar $conexion $transaccion @"
INSERT INTO dbo.TBL_LOTES (id_producto, numero_lote, fecha_vencimiento, stock_actual, estado_lote, fecha_ingreso, id_proveedor, tipo_medicamento, marca,
    precio_unidad, precio_blister, unidades_blister, precio_caja, unidades_caja, costo_unitario)
OUTPUT INSERTED.id_lote
VALUES (@id_producto, @lote, @vencimiento, @cantidad, N'Disponible', @ingreso, @id_proveedor, @tipo, @marca,
    @precio_unidad, @precio_blister, @unidades_blister, @precio_caja, @unidades_caja, @costo);
"@ @{
                    id_producto = $idProducto[$r.Medicamento]; lote = $r.Lote; vencimiento = $r.Vencimiento
                    cantidad = $r.Cantidad; ingreso = $Hoy; id_proveedor = $idProveedor[$entregadaPor]
                    tipo = $r.Tipo; marca = $r.Marca
                    precio_unidad = $r.PrecioUnidad; precio_blister = $r.PrecioBlister; unidades_blister = $r.UnidadesBlister
                    precio_caja = $r.PrecioCaja; unidades_caja = $r.UnidadesCaja; costo = $r.Costo
                })

            # DEC-138: el historial de la remesa empieza con lo que trae la carga, a nombre de la cuenta que se crea.
            [void](Invoke-Escalar $conexion $transaccion @"
INSERT INTO dbo.TBL_MOVIMIENTOS_LOTE (id_lote, fecha_hora, tipo, unidades, stock_resultante, costo_unitario, id_usuario)
VALUES (@id_lote, @fecha_hora, N'Ingreso', @cantidad, @cantidad, @costo, @id_usuario);
"@ @{
                    id_lote = $idLote; fecha_hora = [DateTime]::Now; cantidad = $r.Cantidad; costo = $r.Costo
                    id_usuario = $idAdministrador
                })

            if ($null -ne $r.Codigo -and -not $codigosRegistrados.ContainsKey($r.Codigo)) {
                $codigosRegistrados[$r.Codigo] = $true

                [void](Invoke-Escalar $conexion $transaccion @"
INSERT INTO dbo.TBL_CODIGOS_BARRAS (codigo, id_producto, tipo_medicamento, marca)
VALUES (@codigo, @id_producto, @tipo, @marca);
"@ @{ codigo = $r.Codigo; id_producto = $idProducto[$r.Medicamento]; tipo = $r.Tipo; marca = $r.Marca })
            }
        }

        # DEC-032: la única regla de alerta, que ninguna operación de la aplicación crea.
        [void](Invoke-Escalar $conexion $transaccion @"
INSERT INTO dbo.TBL_ALERTAS_VENCIMIENTO (descripcion, umbral_meses, estado, fecha_ultima_verif)
VALUES (N'Alerta Base Cuarentena', 2, N'Activo', NULL);
"@)

        # DEC-115: recrear.ps1 se niega a borrar una base con esta marca.
        [void](Invoke-Escalar $conexion $transaccion @"
EXEC sys.sp_addextendedproperty @name = N'FARMASIL_DATOS_REALES', @value = @fecha;
"@ @{ fecha = $Hoy.ToString("yyyy-MM-dd", $Invariante) })

        $transaccion.Commit()
    }
    finally {
        # Sin Commit, Dispose deshace todo.
        $transaccion.Dispose()
    }
}
finally {
    $conexion.Dispose()
}

Write-Host ""
Write-Host "Datos cargados en ${Base}: $($proveedores.Count) proveedores, $($medicamentos.Count) medicamentos, $($remesas.Count) remesas y $($metodos.Count) métodos de pago."
Write-Host "Cuenta Administrador creada: $Administrador"
