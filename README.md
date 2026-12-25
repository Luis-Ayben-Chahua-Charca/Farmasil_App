# Catálogo de Requisitos — FARMASIL

Sistema de gestión para farmacia. Universidad Nacional de San Agustín, Ingeniería de Requisitos.

## Contenido

| Documento | Contenido |
| --- | --- |
| [`catalogo/01-educciones.md`](catalogo/01-educciones.md) | 14 educciones. Requisitos tal como los expresó el cliente. |
| [`catalogo/02-ilaciones.md`](catalogo/02-ilaciones.md) | 57 ilaciones, una retirada (ILA-0011, DEC-139). Cuatro fases CRUD por educción. |
| [`catalogo/03-especificaciones.md`](catalogo/03-especificaciones.md) | 57 especificaciones en pseudocódigo, una retirada (ESP-0011, DEC-139). |
| [`catalogo/04-trazabilidad.md`](catalogo/04-trazabilidad.md) | Matriz EDU↔ILA↔ESP↔artefactos, más trazabilidad hacia RNF, modelo de datos y pruebas. |
| [`modelo/05-diccionario-datos.md`](modelo/05-diccionario-datos.md) | 21 tablas y 2 vistas de `DB_FARMASIL`, correspondencia de tipos, relaciones y convención de nombres. |
| [`diseno/06-guia-nomenclatura-mockups.md`](diseno/06-guia-nomenclatura-mockups.md) | Prefijos por módulo, tipos de componente, inventario completo e identidad visual. |
| [`diseno/07-matriz-permisos.md`](diseno/07-matriz-permisos.md) | Actores, roles y permisos por operación. |
| [`catalogo/08-requisitos-no-funcionales.md`](catalogo/08-requisitos-no-funcionales.md) | 10 requisitos no funcionales. RNF-0006 refundido en seguridad; RNF-0010 documenta los procesos programados. |
| [`pruebas de software/09-pruebas-software.md`](pruebas%20de%20software/09-pruebas-software.md) | Plan de pruebas sobre las 56 especificaciones vigentes y los 10 requisitos no funcionales. |
| [`riesgos/10-gestion-riesgos.md`](riesgos/10-gestion-riesgos.md) | Riesgos generales y de las 57 ilaciones, con su estado verificado contra el catálogo. Insumo de la plantilla GRI_0002. |
| [`seguimiento/11-registro-pendientes.md`](seguimiento/11-registro-pendientes.md) | Cuestiones abiertas (PEN), agenda para la dueña y registro de decisiones (DEC). |
| [`seguimiento/18-revision-coherencia.md`](seguimiento/18-revision-coherencia.md) | Revisión de coherencia de la integración final: qué se comparó, qué se encontró y tiempos con volumen. |

La versión vigente de cada documento está en su propio historial de versiones.

El plan de implementación (roles, calendario de sprints y definición de terminado) está en [`docs/plan/plan-implementacion.md`](docs/plan/plan-implementacion.md).

## Estructura del catálogo

13 módulos. Cada educción tiene cuatro ilaciones y cuatro especificaciones, salvo la de Lotes, que suma el historial de remesas (ILA-0057, ESP-0057), y cada módulo una educción, salvo Inventario, que tiene dos.

| # | Módulo | Educción | Ilaciones | Especificaciones | Prefijo UI |
| --- | --- | --- | --- | --- | --- |
| 1 | Ventas | EDU-0001 | ILA-0001 a 0004 | ESP-0001 a 0004 | VEN |
| 2 | Inventario | EDU-0002, EDU-0018 | ILA-0005 a 0008, ILA-0053 a 0056 | ESP-0005 a 0008, ESP-0053 a 0056 | INV |
| 3 | Notas de venta | EDU-0003 | ILA-0009 a 0012 | ESP-0009 a 0012 | DOC |
| 4 | Alertas de vencimiento | EDU-0004 | ILA-0013 a 0016 | ESP-0013 a 0016 | ALV |
| 5 | Métodos de pago | EDU-0009 | ILA-0017 a 0020 | ESP-0017 a 0020 | PAG |
| 6 | Reportes de ventas | EDU-0010 | ILA-0021 a 0024 | ESP-0021 a 0024 | REP |
| 7 | Devoluciones | EDU-0011 | ILA-0025 a 0028 | ESP-0025 a 0028 | DEV |
| 8 | Restricciones de venta | EDU-0012 | ILA-0029 a 0032 | ESP-0029 a 0032 | RES |
| 9 | Usuarios | EDU-0013 | ILA-0033 a 0036 | ESP-0033 a 0036 | USR |
| 10 | Proveedores | EDU-0014 | ILA-0037 a 0040 | ESP-0037 a 0040 | PRV |
| 11 | Lotes | EDU-0015 | ILA-0041 a 0044, ILA-0057 | ESP-0041 a 0044, ESP-0057 | LOT |
| 12 | Reabastecimiento | EDU-0016 | ILA-0045 a 0048 | ESP-0045 a 0048 | REA |
| 13 | Comparación de precios de proveedores | EDU-0017 | ILA-0049 a 0052 | ESP-0049 a 0052 | COT |

Los códigos EDU-0005 a EDU-0008 están reservados y no se reasignan: corresponden a requisitos reclasificados como no funcionales. El salto de numeración es intencional.

## Convenciones

- Componentes de interfaz: guion y mayúsculas (`VEN-BTN-CREAR-VENTA`).
- Tablas y campos de base de datos: guion bajo, con punto separador (`DB_FARMASIL.TBL_PRODUCTOS`).
- Versión `DD.DD`, fecha `dd/mm/aaaa`, ningún campo vacío (`Ninguno` cuando no aplica).
- Toda operación que escriba en más de una tabla se ejecuta dentro de una transacción.

## Desarrollo local

Para preparar el entorno (herramientas, paquetes y verificación), sigue «Preparar el entorno» en [`CONTRIBUTING.md`](CONTRIBUTING.md).

La aplicación es C# sobre .NET 10 LTS con WPF y SQL Server 2025 Express (RNF-0008, DEC-028). La solución es `FarmasilApp.slnx`, con un proyecto por capa (Vista, VistaModelo, Modelo y Persistencia) y uno de pruebas (`tests/FarmasilApp.Pruebas`).

Requisitos: Windows 11, el SDK de .NET 10 (`global.json`) y SQL Server 2025 Express con la instancia `SQLEXPRESS` en el mismo equipo (VF-01).

Compilar y probar, con los mismos pasos que la CI:

```bash
dotnet build FarmasilApp.slnx --configuration Release
dotnet test FarmasilApp.slnx --configuration Release --no-build
```

Ejecutar la aplicación:

```bash
dotnet run --project src/FarmasilApp.Vista
```

### Levantar la base de datos

Esta guía deja una base de pruebas lista para usar la aplicación. Usa siempre una base de pruebas: el script **elimina y vuelve a crear** la base que le indiques, así que nunca lo apuntes a una base con datos reales. Si la base se llenó con [`cargar_datos.ps1`](#cargar-los-datos-reales), el script se detiene sin borrarla.

1. Comprueba que la instancia `SQLEXPRESS` está en marcha. Debe responder con la versión de SQL Server:

   ```powershell
   sqlcmd -S "lpc:localhost\SQLEXPRESS" -E -Q "SELECT @@VERSION"
   ```

2. Crea la base de pruebas con sus datos, desde la raíz del repositorio:

   ```powershell
   powershell -NoProfile -File database/recrear.ps1 -Base DB_FARMASIL_PRUEBAS
   ```

   El script elimina la base si ya existe, la crea con la intercalación `Modern_Spanish_CI_AS`, ejecuta `database/001_esquema.sql` y `database/002_datos_prueba.sql`, y al final muestra cuántas tablas y vistas creó (deben ser 21 y 2). Sin `-Base`, usa `DB_FARMASIL`; `-Servidor` vale por defecto `lpc:localhost\SQLEXPRESS`. Se conecta con tu cuenta de Windows; con `-Usuario` usa una cuenta de SQL Server, cuya contraseña lee de la variable de entorno `SQLCMDPASSWORD`. Con `-SinDatosPrueba` deja las tablas vacías.

3. Apunta la aplicación a esa base con `src/FarmasilApp.Vista/appsettings.local.json`. Ese archivo no se versiona y prevalece sobre `appsettings.json`:

   ```json
   {
     "ConnectionStrings": {
       "DB_FARMASIL": "Server=.\\SQLEXPRESS;Database=DB_FARMASIL_PRUEBAS;Integrated Security=true;TrustServerCertificate=true"
     }
   }
   ```

4. Ejecuta la aplicación con `dotnet run --project src/FarmasilApp.Vista` e inicia sesión con una cuenta de [Datos de prueba](#datos-de-prueba).

Problemas frecuentes:

| Síntoma | Qué hacer |
| --- | --- |
| PowerShell bloquea el script por la política de ejecución | Ejecútalo con `powershell -NoProfile -ExecutionPolicy Bypass -File database/recrear.ps1 -Base DB_FARMASIL_PRUEBAS` |
| `sqlcmd` no encuentra la instancia | Comprueba que el servicio `SQL Server (SQLEXPRESS)` está iniciado y que la instancia se llama `SQLEXPRESS` |
| `sqlcmd` falla con un error de certificado | El `sqlcmd` instalado con `winget` cifra la conexión por defecto y no confía en el certificado de Express. Agrega `-ConfiarCertificado` al comando de `recrear.ps1` |
| Error 1934 al cargar los datos | Es el `sqlcmd` antiguo (ODBC). El script ya usa `-I` para evitarlo; actualiza `sqlcmd` si aún aparece |
| Ventas o Devoluciones falla al leer en una base creada antes del 18/12/2026 | Le falta la opción `ALLOW_SNAPSHOT_ISOLATION` (DEC-119). Recrea la base con `recrear.ps1`, o actívala con `sqlcmd -S "lpc:localhost\SQLEXPRESS" -E -Q "ALTER DATABASE [DB_FARMASIL_PRUEBAS] SET ALLOW_SNAPSHOT_ISOLATION ON;"` |
| Reportes falla en una base creada antes del 19/12/2026 | Le falta la columna `TBL_REPORTES_VENTAS.id_producto` (DEC-124). Recrea la base con `recrear.ps1` |
| Configuración dice que falta actualizar la base de datos | La base es anterior al 25/12/2026 y le falta `TBL_CONFIGURACION` (DEC-147). Recrea la base con `recrear.ps1` |
| La aplicación no se conecta | Revisa que `appsettings.local.json` apunte a la base que creaste y que la cuenta de Windows con la que ejecutas tenga acceso a la instancia |

#### Las tres bases

| Base | Para qué | Quién la usa |
| --- | --- | --- |
| `DB_FARMASIL` | Producción, en la farmacia | `appsettings.json` |
| `DB_FARMASIL_PRUEBAS` | Pruebas a mano de la aplicación | `appsettings.local.json`. Las pruebas automáticas no la tocan |
| `DB_FARMASIL_INTEGRACION` | Solo las pruebas automáticas contra SQL Server. Se puede borrar y se recrea con el script | La variable `FARMASIL_BD_PRUEBAS` |

#### Pruebas contra la base de datos

Las pruebas de `tests/FarmasilApp.Pruebas/BaseDatos/` ejecutan los repositorios reales contra SQL Server (DEC-113). Sin la variable `FARMASIL_BD_PRUEBAS` se omiten. Para ejecutarlas en tu equipo:

1. Crea o recrea la base de integración:

   ```powershell
   powershell -NoProfile -ExecutionPolicy Bypass -File database/recrear.ps1 -Base DB_FARMASIL_INTEGRACION
   ```

2. Define la variable en la sesión de PowerShell. La cadena no se guarda en ningún archivo del repositorio y no lleva contraseña. Con la instancia predeterminada en lugar de Express, usa `Server=localhost` y pasa `-Servidor localhost` al script:

   ```powershell
   $env:FARMASIL_BD_PRUEBAS = "Server=.\SQLEXPRESS;Database=DB_FARMASIL_INTEGRACION;Integrated Security=True;TrustServerCertificate=True"
   ```

3. Ejecuta solo estas pruebas:

   ```powershell
   dotnet test --filter Categoria=BaseDatos
   ```

Cada prueba crea sus propios datos con valores únicos y los deja en la base, que es desechable. Si la variable apunta a una base cuyo nombre no termina en `_INTEGRACION`, las pruebas fallan antes de escribir: nunca usan `DB_FARMASIL` ni `DB_FARMASIL_PRUEBAS`. Las de la carga de datos reales (DEC-115) crean y borran su propia base, `DB_FARMASIL_CARGA_INTEGRACION`, en la misma instancia; para eso necesitan `sqlcmd`.

En la CI las ejecuta el job `pruebas-base-datos` (DEC-114), en Linux y en paralelo con `build-and-test`. El job inicia un contenedor de SQL Server 2025 Express con una contraseña de `sa` aleatoria, crea `DB_FARMASIL_INTEGRACION` con `recrear.ps1` y corre solo `Categoria=BaseDatos`. Falla si alguna prueba falla o se omite, o si no se ejecuta ninguna. Las versiones de la imagen y de `sqlcmd` están fijas en `.github/workflows/ci.yml`; para actualizarlas se cambian ahí.

### Cadena de conexión

La aplicación lee `ConnectionStrings:DB_FARMASIL` de `src/FarmasilApp.Vista/appsettings.json`:

```text
Server=.\SQLEXPRESS;Database=DB_FARMASIL;Integrated Security=true;TrustServerCertificate=true
```

- Se conecta con la cuenta de Windows de quien ejecuta la aplicación (DEC-133). Una cuenta que no administra SQL Server necesita que se le dé acceso con [`database/dar_acceso.ps1`](database/dar_acceso.ps1), y otra vez cada vez que se recrea la base. La cadena de conexión no lleva usuario ni contraseña de SQL Server. Las cuentas de la aplicación son otra cosa: la aplicación pide iniciar sesión (DEC-080) y sus contraseñas se guardan como hash en `TBL_USUARIOS`; las cuentas de prueba están en [Datos de prueba](#datos-de-prueba).
- `TrustServerCertificate=true` es necesario porque el cliente cifra la conexión por defecto y la instancia local de Express no tiene un certificado de confianza.
- Para usar otra instancia o base, por ejemplo `DB_FARMASIL_PRUEBAS`, crea `src/FarmasilApp.Vista/appsettings.local.json` con la misma estructura. Ese archivo no se versiona (`*.local.json` está en `.gitignore`) y prevalece sobre `appsettings.json`.
- La aplicación guarda la fecha de la última generación de la lista de reabastecimiento en `%LOCALAPPDATA%\FARMASIL\procesos.json`, por base y sin datos de conexión (DEC-120). Si se borra el archivo, la lista se genera al iniciar la aplicación y puede volver a incluir medicamentos que ya se habían retirado de ella.
- La base se crea con los scripts de `database/`, como se explica en [Levantar la base de datos](#levantar-la-base-de-datos).

### Datos de prueba

Al ejecutar `database/recrear.ps1` se cargan datos iniciales para pruebas locales. Con estas cuentas se inicia sesión en la aplicación.

| Usuario | Contraseña | Rol | Estado |
| --- | --- | --- | --- |
| `admin_prueba` | `Farmasil2026!` | Administrador | Activo |
| `tecnico_prueba` | `Farmasil2026!` | Tecnico | Activo |

Estas credenciales son exclusivamente para el entorno local de desarrollo y pruebas. No las copies en issues, PR ni capturas de pantalla.
Las contraseñas se almacenan en `TBL_USUARIOS` como hashes PBKDF2-SHA256 con sal, nunca como texto plano.

### Cargar los datos reales

Los datos reales de la farmacia se cargan una sola vez, antes de empezar a usar la aplicación (DEC-115). La dueña llena una copia de `database/plantilla_datos_farmacia.xlsx` con los proveedores, los medicamentos, las remesas y los métodos de pago; la primera hoja explica cómo. También se puede llenar en Google Sheets y descargar como Excel.

La plantilla llena tiene datos privados: guárdala fuera del repositorio. `.gitignore` excluye cualquier `.xlsx`, salvo la plantilla vacía.

1. Revisa la plantilla llena. Este paso no se conecta a la base ni escribe nada; muestra cada error con su hoja y fila, y se puede repetir las veces que haga falta:

   ```powershell
   powershell -NoProfile -ExecutionPolicy Bypass -File database/cargar_datos.ps1 -Plantilla C:\datos\farmacia.xlsx -SoloValidar
   ```

2. Crea la base vacía. **Borra `DB_FARMASIL` si ya existe**, salvo que tenga los datos reales:

   ```powershell
   powershell -NoProfile -ExecutionPolicy Bypass -File database/recrear.ps1 -SinDatosPrueba
   ```

3. Carga los datos, con la dueña presente. El script pide el nombre de usuario y la contraseña de su cuenta, que no se muestra ni se guarda en ningún archivo:

   ```powershell
   powershell -NoProfile -ExecutionPolicy Bypass -File database/cargar_datos.ps1 -Plantilla C:\datos\farmacia.xlsx
   ```

   Entra todo o no entra nada: si hay un error, o si alguna tabla ya tiene datos, la base queda como estaba. `-Base`, `-Servidor`, `-Usuario` y `-ConfiarCertificado` funcionan igual que en `recrear.ps1`.

4. La dueña inicia sesión en la aplicación y crea las demás cuentas en Usuarios.

Para ensayar la carga, usa otra base en los pasos 2 y 3, por ejemplo `-Base DB_FARMASIL_ENSAYO`. Como queda marcada con datos reales, `recrear.ps1` ya no la borra: hay que eliminarla a mano con `DROP DATABASE`.

### Armar el paquete de instalación

El paquete lleva FARMASIL a un equipo sin el repositorio, sin el SDK y sin internet (DEC-133). Se arma en un equipo de desarrollo, con los cambios ya confirmados:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File despliegue/armar_paquete.ps1 -Version 1.0.0
```

El script publica la aplicación autocontenida para win-x64, sin recorte de ensamblados, y la junta con los scripts de `database/`, la plantilla de datos y `sqlcmd`. Deja `FARMASIL-1.0.0.zip` en `despliegue/bin/`, que no se versiona. Se detiene si en el paquete entró una configuración local. Necesita el `sqlcmd` de `winget` en la versión que fija el script, la misma de la CI. Con `-ConCambios` arma un ensayo con cambios sin confirmar.

Cómo instalar, actualizar y desinstalar está en el `LEEME.txt` del paquete ([`despliegue/paquete/LEEME.txt`](despliegue/paquete/LEEME.txt)). Hace falta aparte el instalador completo, sin conexión, de SQL Server 2025 Express en inglés (`SQLEXPR_x64_ENU.exe`): el instalador en español se niega si Windows usa el formato regional de Perú o México.

### Pruebas Automatizadas

La solución tiene un solo proyecto de pruebas, `tests/FarmasilApp.Pruebas`. Para ejecutar todas las pruebas, corre este comando desde la raíz del repositorio (donde está `FarmasilApp.slnx`):

```bash
dotnet test
```

La CI ejecuta las mismas pruebas en cada PR hacia `main`: `build-and-test` corre todas menos las de la base, que corre `pruebas-base-datos`. Un PR con la CI en rojo no se fusiona.

Para ejecutar solo una parte:

```bash
# Por nombre de clase
dotnet test --filter "FullyQualifiedName~InventarioServicioPruebas"

# Por especificación, para las pruebas que ya llevan el atributo Trait
dotnet test --filter Especificacion=ESP-0033
```

Dónde se escriben las pruebas, cómo se nombran y cómo se enlazan con el plan están en [CONTRIBUTING.md, sección «Pruebas»](CONTRIBUTING.md#pruebas). Qué se prueba por especificación está en [`pruebas de software/09-pruebas-software.md`](pruebas%20de%20software/09-pruebas-software.md).
