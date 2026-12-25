# Requisitos No Funcionales — FARMASIL

---

| Código | RNF-0001 |
| --- | --- |
| Nombre | Funcionamiento sin conexión a internet permanente |
| Atributo de calidad | Disponibilidad |
| Versión | 01.00 |
| Fecha | 06/05/2026 |
| Autor de la plantilla | AUT-0004 |
| Fuente | Ninguno |
| Experto | Ninguno |
| Descripción | El sistema debe ser capaz de operar plenamente sin una conexión a internet constante, permitiendo el registro de ventas y consulta de stock de forma local. |
| Importancia | Vital |
| Estado | Pendiente |
| Comentario | La farmacia solo cuenta con internet mediante datos móviles intermitentes. |

| Código | RNF-0002 |
| --- | --- |
| Nombre | Facilidad de uso de la interfaz sin capacitación |
| Atributo de calidad | Usabilidad |
| Versión | 02.00 |
| Fecha | 09/05/2026 |
| Autor de la plantilla | AUT-0004 |
| Fuente | Ninguno |
| Experto | Ninguno |
| Descripción | A pesar de ser un sistema completo y complejo en sus funciones, la interfaz debe ser lo suficientemente intuitiva para ser operada por las técnicas en farmacia sin entrenamiento previo. |
| Importancia | Vital |
| Estado | Pendiente |
| Comentario | La dueña no posee experiencia previa en el uso de sistemas de información. |

| Código | RNF-0003 |
| --- | --- |
| Nombre | Operación de un solo usuario por vez |
| Atributo de calidad | Restricción de operación |
| Versión | 02.00 |
| Fecha | 18/10/2026 |
| Autor de la plantilla | AUT-0004 |
| Fuente | Ninguno |
| Experto | Ninguno |
| Descripción | El sistema opera en un único equipo (RNF-0007) y lo usa una sola persona a la vez, con una única sesión activa. No se requiere que varias sesiones transaccionen simultáneamente. La única ejecución concurrente dentro de la aplicación es la de los procesos programados de RNF-0010, que corren en segundo plano sin bloquear la interfaz y sin comprometer la integridad de los datos. |
| Importancia | Vital |
| Estado | Pendiente |
| Comentario | **Versión 02.00:** corrige un error de la versión anterior, que exigía que al menos dos personas transaccionaran simultáneamente. La farmacia cuenta con un solo equipo y lo opera una persona a la vez (aclaración del equipo del 18/10/2026), de modo que el diseño no necesita mecanismos de concurrencia entre usuarios: bloqueos, revalidación dentro de la transacción o control de versiones de fila. |

| Código | RNF-0004 |
| --- | --- |
| Nombre | Tiempo de recuperación del servicio |
| Atributo de calidad | Fiabilidad |
| Versión | 01.00 |
| Fecha | 06/05/2026 |
| Autor de la plantilla | AUT-0004 |
| Fuente | Ninguno |
| Experto | Ninguno |
| Descripción | En caso de daño en el hardware, el sistema y sus datos deben poder restablecerse en un plazo máximo de 15 días calendario. |
| Importancia | Vital |
| Estado | Pendiente |
| Comentario | Ninguno |

| Código | RNF-0005 |
| --- | --- |
| Nombre | Velocidad en el registro de ventas |
| Atributo de calidad | Rendimiento |
| Versión | 02.00 |
| Fecha | 19/07/2026 |
| Autor de la plantilla | AUT-0007 |
| Fuente | Entrevista 2 |
| Experto | Ninguno |
| Descripción | El sistema debe registrar y guardar una venta completamente en un tiempo máximo de 4 segundos desde que el usuario confirma la transacción, incluyendo el descuento automático del stock de la remesa vendida. |
| Importancia | Vital |
| Estado | Pendiente |
| Comentario | Este límite de tiempo, obtenido en la Entrevista 2, se utiliza como criterio para seleccionar el hardware objetivo (RNF-0007) y el lenguaje y framework de desarrollo (RNF-0008). Pendiente anexar el archivo de la Entrevista 2 al proyecto para asignar el código de fuente (FUE) definitivo. |

| Código | RNF-0006 |
| --- | --- |
| Nombre | Control de acceso, autorización y protección de credenciales |
| Atributo de calidad | Seguridad |
| Versión | 06.00 |
| Fecha | 24/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Fuente | Entrevista 2 |
| Experto | Ninguno |
| Descripción | El sistema debe controlar quién accede y qué puede hacer cada persona dentro de él, conforme a las siguientes condiciones:<br>**1. Autenticación.** El ingreso al sistema se realiza únicamente mediante nombre de usuario y contraseña, validados contra **DB_FARMASIL.TBL_USUARIOS**. Una cuenta cuyo `estado` sea 'Inactivo' no puede iniciar sesión, aunque sus credenciales sean correctas.<br>**2. Identificación del usuario en las operaciones.** La sesión activa identifica al usuario durante toda su duración, y su identificador queda registrado en cada venta, orden de devolución y cotización de proveedor que registre, en cada cambio de stock de una remesa y en cada alerta que cierre, de modo que toda operación sea atribuible a una persona concreta.<br>**3. Autorización por rol.** Cada cuenta tiene asignado un rol. Los roles vigentes son 'Administrador', correspondiente a la dueña de la farmacia, y 'Tecnico', correspondiente al personal que atiende el mostrador. Los permisos de cada rol sobre cada operación del sistema son los establecidos en la Matriz de Actores, Roles y Permisos, documento que constituye la fuente única para esta materia. El sistema verifica el rol antes de ejecutar cualquier operación, y no confía en que la interfaz haya impedido el acceso.<br>**4. Comportamiento ante una operación no autorizada.** Las opciones que el rol del usuario no permite se muestran visibles pero deshabilitadas, indicando el motivo cuando el usuario intenta activarlas. No se ocultan, para que el personal conozca las funciones que el sistema ofrece, ni se dejan activas para rechazarlas después.<br>**5. Protección de credenciales.** La contraseña se almacena como hash irreversible con sal individual (PBKDF2, bcrypt o un algoritmo equivalente), nunca en texto plano ni con un cifrado reversible. El sistema no la muestra en pantalla, no la devuelve en el resultado de ninguna consulta y no la incluye en reportes ni en archivos de registro. Los formularios que la capturan enmascaran su contenido.<br>**6. Continuidad de la administración.** El sistema debe conservar en todo momento al menos una cuenta activa con rol 'Administrador'. Ninguna operación puede dejar al sistema sin capacidad de administración. |
| Importancia | Vital |
| Estado | Pendiente |
| Comentario | Requisito derivado de la Entrevista 2. Pendiente anexar el archivo de la entrevista para asignar el código FUE definitivo.<br>**Refundido en la versión 03.00.** La versión anterior describía el control de acceso en una sola frase que enumeraba tres capacidades del administrador y dos del operador. Esa redacción presentaba cuatro problemas: llamaba *operador* a un perfil que el Diccionario de Datos almacena como `'Tecnico'` y las educciones llaman técnica en farmacia; enumeraba cinco capacidades cuando el catálogo tiene 44 operaciones, y lo hacía con la palabra "solo", de modo que contradecía a la Matriz de Permisos; no mencionaba el encriptado de la contraseña, pese a que ESP-0033 y ESP-0034 lo invocaban citando este requisito; y no contemplaba que una cuenta dada de baja no pueda iniciar sesión, condición que ILA-0036 y ESP-0036 afirman en su postcondición sin que ningún requisito la respaldara.<br>**Extensibilidad.** La condición 3 delega los permisos concretos en la Matriz de Permisos en lugar de enumerarlos aquí. Esa delegación es deliberada: incorporar un rol adicional en el futuro exige actualizar un único artefacto, y no reescribir la descripción de este requisito ni las precondiciones de las 44 ilaciones.<br>**Versión 04.00:** la condición 2 incorpora las cotizaciones de proveedor, que registran `id_usuario` desde el Diccionario de Datos v05.00.<br>**Versión 05.00:** la condición 5 precisa el mecanismo: hash con sal en lugar de "encriptada", término que admitía un cifrado reversible.<br>**Versión 06.00:** (issue #316, DEC-138) la condición 2 incorpora los cambios de stock de una remesa y el cierre de alertas. |

| Código | RNF-0007 |
| --- | --- |
| Nombre | Funcionamiento en el equipo objetivo |
| Atributo de calidad | Compatibilidad |
| Versión | 03.00 |
| Fecha | 19/07/2026 |
| Autor de la plantilla | AUT-0007 |
| Fuente | Entrevista 2 |
| Experto | Ninguno |
| Descripción | El sistema debe ejecutarse correctamente en el equipo definido como objetivo de despliegue: sistema operativo Windows 11, procesador Intel Core i5-12500 (o equivalente), 16 GB de memoria RAM y 1 TB de almacenamiento, sin necesidad de instalar programas adicionales ni licencias de software externo distintas a las ya contempladas en el proyecto (SQL Server Express). |
| Importancia | Vital |
| Estado | Pendiente |
| Comentario | Reemplaza la especificación mínima anterior (Windows 10, doble núcleo, 4 GB RAM), actualizada tras confirmar en la Entrevista 2 el equipo real sobre el cual se instalará el sistema. Esta especificación, junto con RNF-0005, fue la base para seleccionar el stack tecnológico definido en RNF-0008. |

| Código | RNF-0008 |
| --- | --- |
| Nombre | Stack tecnológico de implementación |
| Atributo de calidad | Restricción de implementación |
| Versión | 02.00 |
| Fecha | 08/11/2026 |
| Autor de la plantilla | AUT-0007 |
| Fuente | Ninguno |
| Experto | Ninguno |
| Descripción | El sistema debe desarrollarse utilizando el lenguaje C#, el framework de interfaz WPF, .NET 10 LTS como plataforma de ejecución, publicado de forma autocontenida para win-x64 y sin recorte de ensamblados, y SQL Server 2025 Express como motor de base de datos. |
| Importancia | Vital |
| Estado | Pendiente |
| Comentario | Decisión técnica del equipo de desarrollo, no impuesta directamente por el cliente, basada en la capacidad del hardware objetivo (RNF-0007) y en el requisito de rendimiento de 4 segundos por transacción (RNF-0005). Al ser una restricción de implementación, su fuente es el análisis técnico interno del equipo y no la entrevista.<br>**Versión 02.00:** (DEC-028, AUD-gpt-022) la plataforma pasa a .NET 10 LTS y SQL Server 2025 Express, decisión del 02/11/2026 que no se había registrado ni aplicado. No cambia ningún tipo SQL del Diccionario de Datos. |

| Código | RNF-0009 |
| --- | --- |
| Nombre | Integridad y respaldo de la base de datos DB_FARMASIL |
| Atributo de calidad | Integridad |
| Versión | 10.00 |
| Fecha | 24/12/2026 |
| Autor de la plantilla | AUT-0004 |
| Fuente | Ninguno |
| Experto | Ninguno |
| Descripción | El sistema debe almacenar la información de: Usuarios (TBL_USUARIOS), Proveedores (TBL_PROVEEDORES), Productos (TBL_PRODUCTOS), Códigos de barras (TBL_CODIGOS_BARRAS), Acciones terapéuticas (TBL_ACCIONES_TERAPEUTICAS), Acciones de cada producto (TBL_PRODUCTOS_ACCIONES), Lotes (TBL_LOTES), Movimientos de cada remesa (TBL_MOVIMIENTOS_LOTE), Ventas (TBL_REGISTRO_VENTAS), Detalle de ventas (TBL_DETALLE_VENTAS), Comprobantes tributarios (TBL_COMPROBANTES_TRIBUTARIOS), Métodos de pago (TBL_METODOS_PAGO), Alertas de vencimiento (TBL_ALERTAS_VENCIMIENTO), Productos retirados (TBL_PRODUCTOS_RETIRADOS), Órdenes de devolución (TBL_ORDENES_DEVOLUCION), Detalle de devolución (TBL_DETALLE_DEVOLUCION), Restricciones de venta (TBL_RESTRICCIONES_VENTA), Reportes de ventas (TBL_REPORTES_VENTAS), Lista de reabastecimiento (TBL_LISTA_REABASTECIMIENTO), Cotizaciones de proveedores (TBL_COTIZACIONES_PROVEEDOR) y Configuración (TBL_CONFIGURACION), en una base de datos estructurada (DB_FARMASIL), garantizando que los registros no se dupliquen, no se pierdan y mantengan consistencia entre los módulos del sistema. Además, la base de datos debe permitir realizar copias de respaldo periódicas para recuperar la información en caso de fallas del equipo, errores del usuario o pérdida de datos. |
| Importancia | Vital |
| Estado | Pendiente |
| Comentario | Este requisito es necesario debido a que la farmacia actualmente maneja parte de su información de forma manual y ha presentado pérdida de registros físicos.<br>En la versión 05.00 se incorporó `TBL_LOTES`, que eleva el modelo a catorce tablas, conforme al Diccionario de Datos v04.00.<br>**Versión 06.00:** se incorporan `TBL_LISTA_REABASTECIMIENTO` y `TBL_COTIZACIONES_PROVEEDOR`, que elevan el modelo a dieciséis tablas, conforme al Diccionario de Datos v06.00.<br>**Versión 07.00:** (issue #313, DEC-137) se incorpora `TBL_CODIGOS_BARRAS`, que eleva el modelo a diecisiete tablas, conforme al Diccionario de Datos v20.00.<br>**Versión 08.00:** (issue #315, DEC-136) se incorporan `TBL_ACCIONES_TERAPEUTICAS` y `TBL_PRODUCTOS_ACCIONES`, que elevan el modelo a diecinueve tablas, conforme al Diccionario de Datos v22.00.<br>**Versión 09.00:** (issue #316, DEC-138) se incorpora `TBL_MOVIMIENTOS_LOTE`, que eleva el modelo a veinte tablas, conforme al Diccionario de Datos v23.00.<br>**Versión 10.00:** (issue #288, DEC-147) se incorpora `TBL_CONFIGURACION`, que eleva el modelo a veintiuna tablas, conforme al Diccionario de Datos v24.00. |

| Código | RNF-0010 |
| --- | --- |
| Nombre | Procesos programados del sistema |
| Atributo de calidad | Adecuación funcional |
| Versión | 06.00 |
| Fecha | 23/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Fuente | Entrevista 1, Entrevista 3 |
| Experto | Ninguno |
| Descripción | El sistema debe ejecutar, sin intervención del usuario y de forma local (RNF-0001), los dos procesos siguientes:<br>**1. Evaluación de vencimientos.** Al iniciar la aplicación, y luego cada 24 horas mientras permanezca abierta, el sistema identifica las remesas con `estado_lote` = 'Disponible' y `stock_actual` mayor que cero, cuya `fecha_vencimiento` sea igual o anterior a la fecha actual más el umbral `umbral_meses` de **DB_FARMASIL.TBL_ALERTAS_VENCIMIENTO**, y muestra un aviso con la cantidad encontrada que conduce a **ALV-TBL-ALERTAS-VENCIMIENTO**. El cálculo es el mismo de ESP-0013 y no genera registros de alerta: las alertas por vencimiento se derivan de **DB_FARMASIL.TBL_LOTES** en cada evaluación, y los retiros manuales siguen registrándose por ESP-0014. Al terminar cada evaluación, el sistema registra la fecha y hora en `fecha_ultima_verif` de la regla activa de **DB_FARMASIL.TBL_ALERTAS_VENCIMIENTO**, que es NULL (todavía no evaluada) hasta la primera evaluación.<br>**2. Generación de la lista de reabastecimiento.** Cada 15 días, el sistema agrega a **DB_FARMASIL.TBL_LISTA_REABASTECIMIENTO**, con origen 'Automatico', la fecha actual y prioridad 'Urgente' si su stock vendible es 0, o 'Normal' en otro caso, cada medicamento con `estado_producto` = 'Disponible' cuyo stock vendible (la suma de `stock_actual` de sus remesas 'Disponible' no vencidas) sea inferior a `stock_minimo` y que no figure ya en la lista. Si al insertar un ítem la restricción de unicidad de `id_producto` lo rechaza, porque el medicamento ya figura (por ejemplo, porque la dueña lo agregó por ESP-0045 durante la ejecución), el proceso lo trata como "ya figura" y continúa con el siguiente medicamento. Después sube a 'Urgente' la prioridad de los medicamentos 'Disponible' que ya figuran y cuyo stock vendible es 0. El proceso nunca baja una prioridad, no cambia el origen de un ítem ni retira ítems de la lista: un ítem lo retira la dueña cuando el pedido se realizó (ESP-0048), y si el medicamento sigue bajo el mínimo vuelve a agregarse en la siguiente ejecución. Si al iniciar la aplicación han pasado 15 días o más desde la última ejecución, el proceso se ejecuta en ese momento. |
| Importancia | Importante |
| Estado | Pendiente |
| Comentario | Reúne en un solo requisito los dos procesos que el catálogo describía sin requisito formal: la generación de alertas a la que remitían ILA-0013 y ESP-0013, y la generación automática de la lista de reabastecimiento que mencionaban ILA-0045, ESP-0045 y el Anexo de `02-ilaciones.md`.<br>La periodicidad de 15 días del segundo proceso proviene de la Entrevista 3. La frecuencia diaria del primero es una decisión del equipo, pensada para que las remesas próximas a vencer se vean al empezar cada jornada; puede ajustarse con la dueña.<br>La fecha de la última ejecución del proceso 2 se conserva en la configuración local de la aplicación, no en `DB_FARMASIL`.<br>**Versión 02.00:** el proceso 1 actualiza `fecha_ultima_verif`, columna obligatoria que ningún requisito alimentaba (PEN-015). Permite mostrar cuándo se evaluó por última vez y detectar si el proceso de fondo dejó de ejecutarse.<br>**Versión 03.00:** el proceso 2 trata como "ya figura" el rechazo por la restricción de unicidad de `TBL_LISTA_REABASTECIMIENTO.id_producto` (Diccionario de Datos v09.00). Es la única ejecución concurrente del sistema, y la restricción evita que coincida con una incorporación manual y duplique un ítem (DEC-020).<br>**Versión 04.00:** (AUD-claude-008, 016, 025, 031; AUD-gpt-015, 019; DEC-031, DEC-032, DEC-040, PEN-024) el proceso 1 cuenta las mismas remesas que ESP-0013 (estado 'Disponible' y existencias); `fecha_ultima_verif` es anulable y NULL significa «todavía no evaluada» (actualiza DEC-018); el proceso 2 compara `stock_minimo` con el stock vendible, mientras Inventario muestra el stock físico (provisional hasta que la dueña responda); y el literal de origen pasa a 'Automatico', sin tilde.<br>**Versión 05.00:** (issue #119, DEC-120) la fecha de la última ejecución del proceso 2 se guarda en `%LOCALAPPDATA%\FARMASIL\procesos.json`, por base, identificada por su nombre y su fecha de creación. La aplicación comprueba al iniciar y cada 24 horas si pasaron los 15 días. La fecha se registra solo si la generación terminó sin error y había algún medicamento 'Disponible'; si no hay una fecha válida, la lista se genera en la siguiente comprobación, y puede volver a incluir un medicamento que la dueña ya retiró.<br>**Versión 06.00:** (issue #310, DEC-141) el proceso 2 pone prioridad 'Urgente' al medicamento sin stock vendible y sube a 'Urgente' al que ya figura y se agotó (HAL-070, respuesta de la dueña). Hasta la versión 05.00 agregaba siempre con 'Normal' y no cambiaba ninguna prioridad. |

---

## Requisitos identificados y no incorporados

Se dejan documentados para que la omisión conste como decisión y no como olvido.

| Tema | Situación | Motivo |
| --- | --- | --- |
| Generación automática de alertas de vencimiento y de la lista de reabastecimiento | Incorporado como RNF-0010 el 13/10/2026 | ILA-0013 y el Anexo de `02-ilaciones.md` remitían a un requisito que no existía. |
| Gestión de roles configurable | No incorporado | Ningún enunciado del cliente la solicita. Ver la nota de evolución más abajo. |
| Alertas de bajo stock, registro de clientes, tipo y presentación del producto, regla de descuentos | No incorporados | Solicitados por la dueña en la Entrevista 1 pero fuera del alcance acordado. Documentados en el Diccionario de Datos v04.00 como vacíos del modelo pendientes de decisión. |

## Nota de evolución: gestión de roles

El sistema opera hoy con dos roles fijos, definidos por el cliente. Si en el futuro se requiriera un tercero, la vía de crecimiento sería normalizar el rol en una tabla `TBL_ROLES`, incorporar `TBL_PERMISOS` y `TBL_ROL_PERMISO`, y añadir el módulo funcional que administre esas entidades.

No se incorpora ahora por tres razones. Ningún enunciado del cliente lo solicita, y sería la única educción del catálogo sin fuente trazable. La escala del negocio no lo justifica: un equipo de despliegue (RNF-0007), un solo usuario por vez (RNF-0003) y dos perfiles declarados por la dueña. Y convertir los permisos en datos modificables en tiempo de ejecución debilitaría la verificación: las precondiciones de las 44 ilaciones dejarían de garantizar quién puede ejecutar cada operación, para depender del contenido de una tabla.

La escalabilidad se resuelve por la vía barata en la condición 3 de RNF-0006: al delegar los permisos concretos en la Matriz de Permisos en lugar de enumerarlos en el texto del requisito, incorporar un rol adicional afecta a un solo artefacto.


> **Actualización del 05/09/2026.** Cambios respecto a la versión anterior:
> - **RNF-0006 refundido a la versión 03.00.** Pasa de describir el control de acceso en una sola frase enumerativa a cubrir las cinco características de seguridad que el catálogo necesita: autenticación, identificación del usuario en la trazabilidad, autorización por rol, comportamiento ante intento no autorizado y protección de credenciales. Se detallan los motivos en el comentario del propio requisito.
> - **RNF-0009 actualizado a la versión 05.00** para incorporar `TBL_LOTES`, que eleva el modelo a catorce tablas.
> - El resto de los requisitos se reproduce sin cambios.

> **Actualización del 13/10/2026.** Cambios respecto a la versión anterior:
> - **RNF-0010 nuevo**, procesos programados del sistema: evaluación de vencimientos y generación de la lista de reabastecimiento.
> - **RNF-0009 actualizado a la versión 06.00**: dieciséis tablas, conforme al Diccionario de Datos v06.00.
> - **RNF-0006 actualizado a la versión 04.00**: la condición 2 incorpora las cotizaciones de proveedor.
> - **RNF-0006 actualizado a la versión 05.00**: la contraseña se almacena como hash con sal.

> **Actualización del 18/10/2026.** Cambios respecto a la versión anterior:
> - **RNF-0003 corregido a la versión 02.00**: el sistema lo usa una sola persona a la vez en un único equipo; se retira la exigencia de dos usuarios simultáneos, que era un error.
> - **RNF-0010 actualizado a la versión 02.00**: el proceso de evaluación de vencimientos registra `fecha_ultima_verif`.

> **Actualización del 01/11/2026.** Cambios respecto a la versión anterior:
> - **RNF-0010 actualizado a la versión 03.00**: el proceso de generación de la lista de reabastecimiento trata como "ya figura" el rechazo por la restricción de unicidad de `TBL_LISTA_REABASTECIMIENTO.id_producto`.

> **Actualización del 08/11/2026 (auditorías de la base de datos, issue #63).** Cambios respecto a la versión anterior:
> - **RNF-0008 actualizado a la versión 02.00**: .NET 10 LTS y SQL Server 2025 Express, con publicación autocontenida win-x64 sin recorte de ensamblados (DEC-028).
> - **RNF-0010 actualizado a la versión 04.00**: el proceso 1 cuenta las mismas remesas que ESP-0013, `fecha_ultima_verif` es NULL hasta la primera evaluación, el proceso 2 usa el stock vendible y el origen pasa a 'Automatico' (DEC-031, DEC-032, DEC-040).

> **Actualización del 23/12/2026 (issue #310).** Cambios respecto a la versión anterior:
> - **RNF-0010 actualizado a la versión 06.00**: la generación de la lista de reabastecimiento pone prioridad 'Urgente' a los medicamentos sin stock vendible, también a los que ya figuran (DEC-141).

> **Actualización del 23/12/2026 (issue #313).** Cambios respecto a la versión anterior:
> - **RNF-0009 actualizado a la versión 07.00**: diecisiete tablas, con `TBL_CODIGOS_BARRAS` (DEC-137).

> **Actualización del 23/12/2026 (issue #315).** Cambios respecto a la versión anterior:
> - **RNF-0009 actualizado a la versión 08.00**: diecinueve tablas, con `TBL_ACCIONES_TERAPEUTICAS` y `TBL_PRODUCTOS_ACCIONES` (DEC-136).

> **Actualización del 24/12/2026 (issue #316).** Cambios respecto a la versión anterior:
> - **RNF-0006 actualizado a la versión 06.00**: la condición 2 incluye los cambios de stock y el cierre de alertas (DEC-138).
> - **RNF-0009 actualizado a la versión 09.00**: veinte tablas, con `TBL_MOVIMIENTOS_LOTE` (DEC-138).

> **Actualización del 24/12/2026 (issue #288).** Cambios respecto a la versión anterior:
> - **RNF-0009 actualizado a la versión 10.00**: veintiuna tablas, con `TBL_CONFIGURACION` (DEC-147).
