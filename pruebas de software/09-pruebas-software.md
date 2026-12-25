# Pruebas de Software — Proyecto FARMASIL

| Artefacto | Pruebas de software |
| --- | --- |
| Versión | 43.00 |
| Fecha | 25/12/2026 |
| Responsable | AUT-0001 |

> **Versión 43.00.** Issue #336 (DEC-148): Configuración con una base anterior a la aplicación. Caso nuevo en RNF-0009 (1). El número de casos pasa a 377.

> **Versión 42.00.** Issue #288 (DEC-147): aspecto configurable. Casos nuevos en RNF-0002 (1), RNF-0006 (1) y RNF-0009 (2). La integridad del esquema se verifica con las veintiuna tablas del Diccionario de Datos v24.00. El número de casos pasa a 376.

> **Versión 41.00.** Issue #122: «Buscar» recarga las listas que fallaron al abrir la pantalla (OBS-066). El PDF de un solo día se genera (HAL-084). Casos nuevos en ESP-0021 (1) y RNF-0009 (1). El número de casos pasa a 372.

> **Versión 40.00.** Issue #120: integración final. Las filas de ESP-0050 nombran la búsqueda, el selector de proveedor y la cantidad sugerida (OBS-039). Casos nuevos en ESP-0001 (1), el módulo 2 (1), ESP-0043 (1), ESP-0046 (1), RNF-0005 (1) y RNF-0009 (3). El número de casos pasa a 370.

> **Versión 39.00.** Issue #318 (DEC-144): ganancia por unidad y etiqueta «Mayor ganancia» en Lotes. Casos nuevos en ESP-0042 (3). El número de casos pasa a 362.

> **Versión 38.00.** Issue #316 (DEC-138): permisos del técnico, baja con motivo, historial de remesas y cierre de alertas. Casos nuevos en ESP-0013 (1), ESP-0015 (1), ESP-0016 (2), ESP-0041 (1), ESP-0043 (2), ESP-0044 (3) y ESP-0057 (3). El número de casos pasa a 359.

> **Versión 37.00.** Issue #315 (DEC-136): un medicamento tiene varias acciones terapéuticas. Casos nuevos en ESP-0001 (1), ESP-0005 (1), ESP-0006 (1), ESP-0007 (1), ESP-0053 (3), ESP-0054 (2), ESP-0055 (3) y ESP-0056 (2). El número de casos pasa a 346.

> **Versión 36.00.** Issue #314 (DEC-135): el precio, el costo y las presentaciones son de la remesa. Casos nuevos en ESP-0001 (3), ESP-0003 (1), ESP-0009 (1), ESP-0021 (1), ESP-0041 (5) y ESP-0043 (2). En ESP-0005 sale la partición del precio, y el caso del precio de ESP-0007 pasa a ESP-0043. El número de casos pasa a 332.

> **Versión 35.00.** Issue #327 (OBS-063): en ESP-0042 se agrega el caso de la ficha al buscar. El número de casos pasa a 320.

> **Versión 34.00.** Issue #325 (HAL-078): en ESP-0041 se agrega el caso del proveedor que propone la remesa nueva. El número de casos pasa a 319.

> **Versión 33.00.** Issue #313 (DEC-137): se agregan los casos del tipo, la marca y el código de barras en ESP-0001, ESP-0007, ESP-0008, ESP-0041 y ESP-0043, y la unicidad de la remesa incluye la marca. El número de casos pasa a 318.

> **Versión 32.00.** Issue #317 (DEC-139): el módulo 3 prueba notas de venta. Se agregan los casos del número correlativo, de la descarga y de la carpeta, y salen los de ESP-0011, que está retirada. El número de casos pasa a 310, y la tabla de cobertura vuelve a coincidir con él.

> **Versión 31.00.** Issue #311 (DEC-142): en ESP-0050 se agregan los casos del PDF, de «Todos» y del ancho de la matriz. El número de casos pasa a 308.

> **Versión 30.00.** Issue #312 (DEC-143): se agregan los casos de las líneas por usuario del gráfico y del PDF (ESP-0021) y el de la regeneración solo con el total (ESP-0023). El número de casos pasa a 304.

> **Versión 29.00.** Issue #310 (DEC-141, HAL-070): los casos de la lista de reabastecimiento de RNF-0010 verifican la prioridad que pone la generación automática. Se agrega el caso del medicamento que se agota cuando ya figura. El número de casos pasa a 299.

> **Versión 28.00.** Issue #309 (DEC-140): el caso de la restricción 'Bloqueante' de ESP-0001 verifica que se confirme una sola vez por venta. Se agregan los casos de «Quitar una unidad», en ESP-0001 y ESP-0003, y de la columna «Método de pago», en ESP-0002. El número de casos pasa a 298.

> **Versión 27.00.** Issue #139 (PEN-009): el pendiente de los datos de prueba queda resuelto. No cambian los casos.

> **Versión 26.00.** Issue #294 (DEC-131, HAL-067): los casos de una restricción 'Bloqueante' en ESP-0001, ESP-0029 y ESP-0031 verifican su confirmación en lugar del rechazo. Se agregan los casos de la restricción activada después de agregar la línea, de la columna «Vendido por» y de la confirmación al actualizar. El número de casos pasa a 295.

> **Versión 25.00.** Issue #255 (OBS-007, OBS-033): los casos de camino básico de ESP-0030 y ESP-0026 describen la búsqueda y los filtros que ya tiene la pantalla. No se añaden filas: siguen siendo 292 casos.

> **Versión 24.00.** Issue #118 (DEC-123, DEC-124, OBS-024): las filas de ESP-0021 a ESP-0024 siguen la consulta en pantalla con exportación a PDF. Se agregan los casos de los períodos, el filtro por medicamento, el gráfico, la búsqueda de reportes y las fallas al registrar, actualizar o eliminar. El número de casos pasa a 292.

> **Versión 23.00.** Issue #117 (DEC-121): en ESP-0049 a ESP-0052 se agregan los casos del proveedor dado de baja: comparativa y exportación, historial, y corrección o eliminación de sus cotizaciones. Con DEC-122 (pestañas), se agregan en ESP-0050 y ESP-0051 los casos de la ficha separada del historial. El número de casos pasa a 282.

> **Versión 22.00.** Issue #119 (DEC-120, OBS-022): en REA, las filas agregan la búsqueda parcial por nombre, la cantidad sugerida calculada y de solo lectura, y el botón «Limpiar»; la de la condición 2 de RNF-0010 agrega el stock vendible, los 15 días y la fecha de la última generación. No se añaden filas: siguen siendo 276 casos.

> **Versión 21.00.** Issue #274 (DEC-119): en ESP-0002 y ESP-0026, la fila del detalle agrega la lectura hecha a la vez que otra operación edita o elimina el registro. No se añaden filas: siguen siendo 276 casos.
>
> **Versión 20.00.** Issue #111 (DEC-118): en ESP-0003, las filas del comprobante emitido y de las líneas que se agregan precisan el comprobante que se emite mientras se edita, el precio que se conserva y la validación de solo lo que aumenta; en ESP-0004, la del comprobante agrega el que se emite a la vez que la eliminación. No se añaden filas: siguen siendo 276 casos.
>
> **Versión 19.00.** Issue #263 (DEC-117): la fila de ESP-0039 sobre el cambio a 'Inactivo' y la de ESP-0040 sobre la orden 'Pendiente' agregan el rechazo desde la ficha y la orden registrada a la vez que la baja. No se añaden filas: siguen siendo 276 casos.
>
> **Versión 18.00.** Issue #225 (DEC-096): en USR, PRV, INV y LOT las filas de consulta, actualización y baja cargan y seleccionan solo en la tabla del módulo; las tarjetas se retiran. No se añaden filas: siguen siendo 276 casos.
>
> **Versión 17.00.** Issue #217 (DEC-093, OBS-035): la fila de ESP-0042 agrega el caso de búsqueda parcial por número de lote. No se añaden filas: siguen siendo 276 casos.
>
> **Versión 16.00.** Subsanación del PR #199 / issue #107 (DEC-090): se precisa la descarga del borrador PDF desde la previsualización, sin registro implícito, y la comunicación de errores de recarga tras actualizar o anular. No se añaden filas: siguen siendo 276 casos definidos, distintos de las ejecuciones unitarias.
>
> **Versión 15.00.** Subsanación del PR #176 / issue #80: se precisan la independencia de las guardas de ESP-0035, el contrato sin credenciales de ESP-0034 y la confirmación negativa de ESP-0036 en VistaModelo. Se corrige el resumen a 276 casos definidos; no se añaden filas al plan ni se confunde ese total con las ejecuciones unitarias.
>
> **Versión 14.00.** Agregar caso de prueba unitario para la regla DEC-073 en el Módulo 9 (USR). Cambia el número de pruebas a 276.
>
> **Versión 13.00.** Alinea ESP-0013 con los filtros opcionales de la consulta de alertas (issue #86; DEC-076): el camino básico elige remesa y estado, y la partición cubre remesa (una o todas) por estado (Todos, Por vencer, Retirados). No cambia el número de pruebas: 275.
>
> **Versión 12.00.** Alinea ESP-0018 con la búsqueda opcional por nombre: el camino básico consulta nombre y estado, y la partición cubre nombre exacto, nombre parcial, estado, combinación y ausencia de criterios (issue #76). No cambia el número de pruebas: 275.
>
> **Versión 11.00.** Alinea las pruebas de Ventas y Usuarios con la adecuación de los mockups del issue #66 (DEC-042, DEC-066, DEC-067 y DEC-068). La prueba de ESP-0001 selecciona el medicamento en el catálogo **VEN-PNL-CATALOGO** (búsqueda **VEN-SRH-PRODUCTO** y filtro **VEN-CMB-FILTRO-ACCION-TERAPEUTICA**) y verifica la remesa FEFO con cantidad 1 y la validación al presionar **VEN-BTN-AGREGAR-PRODUCTO**; la de ESP-0034 verifica la lista de tarjetas **USR-PNL-CUENTAS** y la tabla, sin mostrar el identificador. No cambia el número de pruebas: 275.
>
> **Versión 10.00.** Alinea las pruebas de Proveedores con la adecuación del mockup del issue #81 (DEC-042, DEC-061 y DEC-062). La consulta usa la búsqueda única **PRV-SRH-PROVEEDOR** y el filtro opcional **PRV-CMB-FILTRO-ESTADO**; sin criterios se listan todos los proveedores, y la lista de tarjetas muestra el mismo resultado que la tabla. La actualización confirma con **PRV-BTN-CONFIRMAR-ACTUALIZACION** (DEC-046). No cambia el número de pruebas: 275.
>
> **Versión 09.00.** Completa la adecuación de Inventario y Lotes (issue #158, revisión del PR #157; DEC-061 y DEC-062). El buscador de texto de Inventario pasa de `INV-TXT-BUSQUEDA-PRODUCTO` a **INV-SRH-PRODUCTO** y el de Lotes, de `LOT-TXT-FILTRO-NUMERO-LOTE` a **LOT-SRH-NUMERO-LOTE**. Las pruebas de consulta (ESP-0006 y ESP-0042) verifican también la lista de tarjetas, **INV-PNL-CATALOGO** y **LOT-PNL-REMESAS**, y las de actualización y baja (ESP-0007, ESP-0043 y ESP-0044) aceptan la selección desde la tarjeta o desde la fila. No cambia el número de pruebas: 275.
>
> **Versión 08.00.** Alinea las pruebas de Inventario y Lotes con la adecuación de los mockups del issue #72 (DEC-042). La consulta de Inventario incorpora la búsqueda única por identificador o nombre y los filtros de proveedor y categoría mediante `accion_terapeutica` (PEN-010); el stock físico se verifica mediante `VW_STOCK_FISICO`, incluyendo el caso de medicamentos sin remesas con stock 0; la actualización usa `INV-BTN-CONFIRMAR-ACTUALIZACION` (DEC-046). En Lotes se distinguen los controles de filtro de los campos de captura y se mantiene el medicamento de la remesa en solo lectura durante la actualización. No cambia el número de pruebas: 275.
>
> **Versión 07.00.** La prueba de RNF-0009 verifica el esquema según el Diccionario de Datos v10.00 y no según el v09.00. No cambia el número de pruebas (275).
>
> **Versión 06.00.** Alinea las pruebas con las correcciones de las auditorías de la base de datos (issue #63): predicado de vendibilidad, estado de la remesa por una regla única, varios retiros por remesa, una línea por remesa, intervalos de fecha semiabiertos, un comprobante 'Emitido' por venta, proveedor de las devoluciones, desempate de la cotización vigente y stock físico y vendible. Se agregan 18 pruebas, se ajustan cuatro filas y se reemplaza la de cambio de remesa de ESP-0015 por la de remesa de solo lectura. Se corrige además el total de la tabla de cobertura, que decía 256 cuando el plan tenía 257. Total: 275 pruebas.
>
> **Versión 05.00.** Alinea las pruebas de devoluciones y de la lista de reabastecimiento con DEC-019, DEC-020 y DEC-023: el combo de remesas de ESP-0025 ya no usa el umbral de vencimiento, ESP-0027 rechaza completar una orden cuya remesa no conserva stock suficiente, y el proceso 2 de RNF-0010 continúa cuando la restricción de unicidad rechaza un ítem que ya figura. Se agrega una prueba. Total: 257 pruebas.
>
> **Versión 04.00.** Completa las especificaciones de los módulos 12 y 13 y los procesos programados de RNF-0010, con el mismo criterio de la versión 03.00: solo las pruebas que cubren una clase de defecto que ninguna otra cubre. Agrega además las pruebas de las reglas incorporadas en la auditoría de coherencia del 12-13/10/2026: bajas condicionales por rechazo del motor, estado de remesa derivado y no editable, y remesa vencida que no vuelve a la venta. Total: 256 pruebas.
>
> **Versión 03.00.** Reduce el plan a las pruebas que el sistema necesita. La versión 02.00 contenía 294 pruebas, de las cuales unas cuarenta repetían el mismo caso de verificación de rol en cada especificación, seis pruebas de carga estaban dispersas por los módulos cuando bastaban tres consolidadas, y varios tipos aparecían una sola vez con una etiqueta forzada, elegidos para que ningún tipo del catálogo quedara sin representar. Esta versión aplica el criterio de que el tipo de prueba lo determina el riesgo del sistema y no la extensión del catálogo.
>
> Sustituye también a la versión 01.00, derivada de especificaciones ya superadas: describía la venta de un único producto, no contemplaba el descuento de stock ni las restricciones sanitarias, y probaba operaciones que dejaron de existir.

## Criterio de diseño

Cada prueba de este documento existe porque cubre una clase de defecto que ninguna otra cubre. El diseño se apoya en cuatro tipos, que son los que encuentran defectos en un sistema de gestión transaccional:

- **T-002 caja blanca**, el camino básico de cada procedimiento. Una por especificación, sin excepción.
- **T-001 caja negra**, particiones de equivalencia y valores límite sobre las entradas de cada operación.
- **T-006 integración**, el efecto que una operación produce sobre otro módulo. Es el tipo más denso del plan porque aquí está el riesgo real: el stock, los bloqueos por lote y la relación entre venta y comprobante.
- **T-012 seguridad**, reservada a las transacciones y a los tres casos de control de acceso con lógica propia.

**Verificación de rol.** Se prueba una vez por módulo y de forma sistemática en la sección de requisitos no funcionales, recorriendo las 51 operaciones contra la Matriz de Permisos. Repetirla en cada especificación producía cuarenta veces el mismo caso.

**Rendimiento y volumen.** Se concentran en la sección de requisitos no funcionales. No son opcionales: RNF-0005 fija un máximo de 4 segundos por venta, de modo que sin ellas ese requisito quedaría sin forma de darse por aprobado. No se prueba concurrencia entre usuarios, porque el sistema lo usa una sola persona a la vez (RNF-0003). Pero una vez consolidadas, no necesitan repetirse por módulo.

**Sobre la priorización.** Se evaluó marcar cada prueba como crítica o secundaria, y se descartó: al aplicar el criterio de "sin esta prueba no puede afirmarse que el requisito se cumple", 198 de las 223 quedaban como críticas, con lo que la distinción no discriminaba nada. La razón es que en un sistema transaccional casi toda prueba custodia la integridad de los datos: el stock, el bloqueo por remesa, la relación entre venta y comprobante o la atomicidad de una transacción no admiten quedar sin verificar. La priorización útil aquí es por módulo, y está al final del documento.

## Tipos de prueba utilizados

| Clave | Descripción | Uso en este plan |
| --- | --- | --- |
| T-001 | Prueba de caja negra | Particiones y valores límite de las entradas |
| T-002 | Prueba de caja blanca | Camino básico de cada procedimiento |
| T-003 | Prueba de complejidad ciclomática | Operaciones con tres o más ramas |
| T-004 | Prueba unitaria | Validaciones de campo con lógica propia |
| T-005 | Prueba de aceptación | Demostración al cliente de las funciones que solicitó |
| T-006 | Prueba de integración | Efectos entre módulos |
| T-007 | Prueba de regresión | Integridad referencial e histórico tras bajas y cambios |
| T-008 | Prueba de carga | Volumen de datos |
| T-010 | Prueba de escalabilidad | Crecimiento del volumen a varios años |
| T-012 | Prueba de seguridad | Transacciones, control de acceso y credenciales |
| T-015 | Prueba de compatibilidad | Visualización en el equipo objetivo |
| T-016 | Prueba de usabilidad | Operación sin capacitación previa |
| T-017 | Prueba de rendimiento | Límite de 4 segundos por venta |
| T-018 | Prueba de configuración | Esquema y parámetros del sistema |
| T-019 | Prueba de conversión | Restauración de la base desde respaldo |
| T-020 | Prueba de instalación | Despliegue en el equipo objetivo |

**Tipos del catálogo que no se utilizan, con su motivo.** T-009 prueba de estrés: el sistema lo opera una sola persona a la vez en un solo equipo según RNF-0003 y RNF-0007, de modo que no existe un escenario de sobrecarga que probar más allá de la prueba de carga. T-011 portabilidad: el despliegue es sobre un único equipo definido, ya cubierto por T-020. T-013 interoperabilidad: el sistema no intercambia información con ningún sistema externo. T-014 componente: la arquitectura no se compone de módulos desarrollados por terceros.

T-019 se emplea para la restauración desde respaldo por ser el tipo más cercano disponible; el catálogo del capítulo 10 no contempla una prueba de recuperación específica.

---

## Módulo 1 — Gestión de Ventas (EDU-0001)

| Clave | Requisito (Nombre / Operación) | Descripción de la prueba | Tipo |
| --- | --- | --- | --- |
| ESP-0001 | Creación del registro de venta (Crear) | Camino básico: selección del medicamento en el catálogo (con búsqueda y filtro), propuesta de remesa por FEFO con cantidad 1, cantidad, agregar producto, cálculo del monto, método de pago y confirmación. | T-002 |
|  |  | Con un medicamento de dos acciones terapéuticas y dos remesas, filtrar el catálogo por cada acción: aparece con las dos, y su stock vendible no se multiplica. | T-006 |
|  |  | Partición de equivalencia sobre la cantidad: menor al stock, igual al stock, mayor al stock, cero, negativa y no numérica. | T-001 |
|  |  | Con tres remesas disponibles de vencimientos distintos, verificar que el sistema proponga la más próxima a vencer. | T-004 |
|  |  | Registrar una venta con cuatro medicamentos y verificar que se creen cuatro filas de detalle con su id_lote y una sola cabecera. | T-006 |
|  |  | Verificar que el stock de cada remesa quede descontado y que la que llegue a cero pase a 'Agotado'. | T-006 |
|  |  | Agregar un medicamento con restricción 'Bloqueante' activa y verificar que el modal muestre la condición y el motivo; con «Cancelar» la línea no se agrega y al confirmar sí. Al agregarlo otra vez en la misma venta, verificar que no se pregunte de nuevo; después de registrarla o de quitar su última línea, verificar que sí. Con una cantidad inválida, verificar que se rechace sin preguntar. | T-006 |
|  |  | Activar una restricción 'Bloqueante' con el medicamento ya en la venta y verificar que el registro se rechace sin descontar stock; retirar la línea, agregarla confirmando y verificar que la venta se registre. | T-006 |
|  |  | Intentar agregar una remesa bloqueada y verificar que se rechace, comprobando que las demás del mismo medicamento sigan ofreciéndose. | T-006 |
|  |  | Interrumpir la transacción entre la cabecera y el detalle y verificar que no quede una venta sin líneas ni stock descontado. | T-012 |
|  |  | Verificar que la venta registre el id_usuario de la sesión activa. | T-012 |
|  |  | Presentar al cliente la pantalla de venta con varios productos y el monto total calculado. | T-005 |
|  |  | Intentar vender una remesa vencida con estado 'Disponible' y verificar el rechazo con el mensaje de remesa vencida; comprobar que no se ofrezca en el combo ni se proponga por FEFO. | T-001 |
|  |  | Intentar vender un medicamento 'Descontinuado' y verificar el rechazo con el mensaje de medicamento descontinuado. | T-001 |
|  |  | Con un medicamento que tiene dos restricciones activas, una 'Informativa' y otra 'Bloqueante', verificar que se confirme solo la 'Bloqueante' y que después se muestre la 'Informativa'; con dos 'Informativa', verificar que se muestren ambas y se acepte la línea. | T-006 |
|  |  | Agregar dos veces la misma remesa en una venta y verificar que se acumule en una sola línea y que la validación de stock use la cantidad acumulada. | T-006 |
|  |  | Quitar unidades de una línea de tres y verificar que la cantidad y el total bajen de una en una, y que con una sola «Quitar uno» quede deshabilitado; repetir con blísteres, que bajan de blíster en blíster. | T-001 |
|  |  | Vender de una misma remesa por unidad, por blíster y por caja en la misma venta: verificar que cada presentación tenga su línea y su precio, y que el stock baje la suma en unidades, con un solo descuento por remesa. | T-006 |
|  |  | Con blíster de 10 y 25 unidades en stock, verificar que se acepten 2 blísteres y 5 unidades, y que se rechacen una unidad más o un tercer blíster. | T-001 |
|  |  | Vender una remesa con costo y otra sin él, y verificar que el detalle guarde el costo por unidad de la primera y deje vacío el de la segunda. | T-006 |
|  |  | Con dos remesas del mismo medicamento y el mismo número de lote, de marcas distintas, verificar que el combo y las dos tablas de detalle las distingan por la marca. | T-006 |
|  |  | Desplazar el catálogo hasta el final y filtrar: verificar que se vea el primer resultado. | T-004 |
| ESP-0002 | Consulta del registro de venta (Leer) | Camino básico: aplicar filtros de fecha y medicamento y desplegar resultados. | T-002 |
|  |  | Partición sobre los filtros: coincidencia exacta, parcial, sin resultados y filtros vacíos. | T-001 |
|  |  | Verificar que el filtro por medicamento se resuelva uniendo detalle y lotes, y devuelva las ventas correctas. | T-006 |
|  |  | Seleccionar una venta y verificar que el detalle muestre el número de lote de cada línea; leerla mientras otra operación la edita o la elimina, y verificar que el total corresponda a las líneas y que ninguna de las dos operaciones se cancele. | T-006 |
|  |  | Registrar una venta a las 23:50 y consultarla por su fecha, y verificar que aparezca (filtro por intervalo semiabierto). | T-001 |
|  |  | Verificar que «Vendido por» muestre el usuario que registró cada venta, también si su cuenta está inactiva. | T-006 |
|  |  | Verificar que «Método de pago» muestre el de cada venta, también si después se desactivó. | T-006 |
| ESP-0003 | Actualización del registro de venta (Actualizar) | Camino básico: seleccionar venta sin comprobante, modificar líneas y método de pago, recalcular y confirmar. | T-002 |
|  |  | Complejidad ciclomática: ramas de comprobante emitido, agregar línea y quitar línea. | T-003 |
|  |  | Intentar actualizar una venta con comprobante 'Emitido', y otra cuyo comprobante se emite mientras se edita, y verificar que la operación se cancele sin cambiar la venta ni el stock. | T-006 |
|  |  | Aumentar la cantidad de una línea y verificar que el stock se descuente solo por la diferencia. | T-006 |
|  |  | Reducir la cantidad de una línea y verificar que la diferencia se devuelva al stock de la remesa. | T-007 |
|  |  | Verificar que el monto_total resultante coincida con la suma del nuevo detalle. | T-004 |
|  |  | Corregir una venta hasta dejar una remesa en cero y verificar que pase a 'Agotado'; quitar la línea de una remesa 'Agotado' no vencida y verificar que vuelva a 'Disponible' con su stock restituido. | T-006 |
|  |  | Agregar a la venta una remesa que ya figura, y otra remesa vencida, y verificar que la primera se acumule y la segunda se rechace; quitar y volver a agregar la línea de una remesa que ya no es vendible y verificar que se acepte hasta su cantidad original, no más, y que conserve su precio unitario aunque el de la remesa haya cambiado. | T-006 |
|  |  | Corregir una venta de una remesa cuyos precios, unidades por blíster y costo cambiaron después: verificar que la línea original conserve su precio, sus unidades y su costo; que otra remesa del mismo medicamento, tipo, marca y presentación tome el precio de la venta, y que una presentación nueva tome el vigente. | T-006 |
|  |  | Aumentar un medicamento con restricción 'Bloqueante' activa y verificar que se pida confirmarla, y que no se pida si su cantidad total no supera la original; guardar con una sin confirmar y verificar que se rechace. | T-006 |
|  |  | Quitar una unidad de una línea de la venta registrada, guardar y verificar que la cantidad guardada baje en uno. | T-006 |
| ESP-0004 | Eliminación del registro de venta (Eliminar) | Camino básico: seleccionar venta sin comprobante, confirmar y verificar la eliminación del detalle y de la cabecera. | T-002 |
|  |  | Complejidad ciclomática: ramas de comprobante asociado, confirmación afirmativa y negativa. | T-003 |
|  |  | Verificar que se restituya el stock de cada remesa antes de eliminar líneas y cabecera. | T-006 |
|  |  | Verificar que no queden filas huérfanas en el detalle tras la eliminación. | T-007 |
|  |  | Intentar eliminar una venta con comprobante 'Emitido' y otra con comprobante 'Anulado', y verificar el rechazo en ambos casos, también si el comprobante se emite a la vez que la eliminación. | T-006 |
|  |  | Presionar el botón de cancelar del modal y verificar que no se produzca ningún cambio. | T-001 |
|  |  | Eliminar una venta que había agotado una remesa y verificar que la remesa vuelva a 'Disponible' y a ofrecerse en ventas. | T-006 |
| Módulo 1 | Control de acceso del módulo | Con sesión 'Tecnico', verificar que ESP-0001 y ESP-0002 se ejecuten y que ESP-0003 y ESP-0004 sean rechazadas. | T-012 |

## Módulo 2 — Gestión de Inventario (EDU-0002 y EDU-0018)

| Clave | Requisito (Nombre / Operación) | Descripción de la prueba | Tipo |
| --- | --- | --- | --- |
| ESP-0005 | Creación del producto de inventario (Crear) | Camino básico: nombre, dos acciones terapéuticas, proveedor y stock mínimo, validación y registro con estado 'Disponible'. | T-002 |
|  |  | Partición sobre el nombre vacío y el stock mínimo: positivo, cero, negativo y no numérico; verificar que la ficha no pida el precio. | T-001 |
|  |  | Intentar guardar sin ninguna acción terapéutica, y con una que se desactivó mientras la ficha estaba abierta, y verificar el rechazo sin registros parciales. | T-001 |
|  |  | Verificar que el identificador se genere automáticamente y se muestre sin permitir edición. | T-004 |
|  |  | Verificar que un medicamento recién creado, sin remesas, no se ofrezca en el módulo de ventas. | T-006 |
| ESP-0006 | Consulta del producto de inventario (Leer) | Camino básico: búsqueda por identificador o nombre mediante **INV-SRH-PRODUCTO**, aplicación opcional de filtros por proveedor y categoría, y despliegue del resultado con stock físico en **INV-TBL-PRODUCTOS**; seleccionar una fila carga la ficha. | T-002 |
|  |  | Partición sobre los criterios: identificador existente e inexistente, nombre parcial, proveedor, acción terapéutica, combinación de filtros y filtros vacíos. | T-001 |
|  |  | Verificar que un medicamento con dos acciones aparezca al filtrar por cualquiera de las dos, una sola vez y con las dos en la tabla. | T-006 |
|  |  | Verificar que el stock físico se obtenga mediante **VW_STOCK_FISICO**, corresponda a la suma de las existencias de todas las remesas y que un medicamento sin remesas muestre stock 0. | T-006 |
|  |  | Crear una segunda remesa y verificar que el stock físico se actualice sin duplicar la fila del producto. | T-007 |
|  |  | Con una remesa bloqueada y otra vencida, verificar que el stock mostrado sea el físico (incluye ambas), distinto del stock vendible. | T-006 |
| ESP-0007 | Actualización del producto de inventario (Actualizar) | Camino básico: seleccionar producto en una fila de **INV-TBL-PRODUCTOS**, iniciar la edición, modificar los campos de catálogo y confirmar los cambios mediante **INV-BTN-CONFIRMAR-ACTUALIZACION**. | T-002 |
|  |  | Verificar que el identificador permanezca inalterado y que las referencias desde lotes y restricciones sigan siendo válidas. | T-007 |
|  |  | Agregar y quitar acciones: una inactiva que el medicamento ya tenía se conserva; si se quita y se guarda, no se ofrece otra vez. | T-006 |
|  |  | Corregir el código, el tipo y la marca de un código de barras; repetir con un código que ya existe, vacío, sin tipo y comercial sin marca, y verificar el rechazo. | T-001 |
|  |  | Quitar un código: con «No» se conserva; al confirmar se borra y la remesa mantiene su tipo y su marca. | T-006 |
| ESP-0008 | Eliminación del producto de inventario (Eliminar) | Camino básico: seleccionar producto, confirmar y verificar la baja aplicada. | T-002 |
|  |  | Complejidad ciclomática: ramas de producto con movimientos, sin movimientos y confirmación negativa. | T-003 |
|  |  | Dar de baja un medicamento con remesas y verificar que se aplique baja lógica con estado 'Descontinuado'. | T-006 |
|  |  | Dar de baja un medicamento sin remesas ni restricciones y verificar que se elimine físicamente. | T-001 |
|  |  | Verificar que en ningún caso se produzca una violación de integridad referencial. | T-007 |
|  |  | Dar de baja un producto que solo figura en la lista de reabastecimiento o en una cotización y verificar que el rechazo del motor derive en baja lógica 'Descontinuado'. | T-006 |
|  |  | Dar de baja un medicamento sin remesas y verificar que se borren sus códigos de barras; con remesas queda 'Descontinuado' y los conserva. | T-007 |
| ESP-0053 | Registro de acción terapéutica (Crear) | Camino básico: nombre y estado, registro y aparición en la tabla y, si está activa, en la ficha del producto. | T-002 |
|  |  | Partición sobre el nombre: vacío, solo espacios, 150 y 151 caracteres, con punto y coma, con espacios sobrantes, y repetido con otras mayúsculas o tildes, activo e inactivo; verificar que el mensaje avise si la existente está inactiva y que «ñ» y «n» sean distintas. | T-001 |
|  |  | Con un producto a medio registrar, crear una acción en la otra pestaña y verificar que al volver la ficha conserve lo escrito y lo marcado y ofrezca la acción nueva. | T-006 |
| ESP-0054 | Consulta de acciones terapéuticas (Leer) | Camino básico: consultar sin filtros y verificar el nombre, el estado y el número de medicamentos de cada acción; con la tabla vacía no hay error. | T-002 |
|  |  | Partición sobre los filtros: por estado, por parte del nombre sin tildes, combinados y sin resultados. | T-001 |
| ESP-0055 | Actualización de acción terapéutica (Actualizar) | Camino básico: cambiar el nombre y verificar que se vea en todos los medicamentos que la tienen y en los filtros de Inventario y de Ventas. | T-002 |
|  |  | Corregir solo una tilde o una mayúscula, y repetir con el nombre de otra acción: la primera se acepta y la segunda se rechaza. | T-001 |
|  |  | Volver a activar una acción inactiva y verificar que se ofrezca a todos los medicamentos. | T-006 |
| ESP-0056 | Desactivación de acción terapéutica (Eliminar) | Camino básico: desactivar tras confirmar; con «Cancelar» no cambia nada. Verificar que no se borre, tampoco si ningún medicamento la tiene. | T-002 |
|  |  | Verificar que los medicamentos que la tienen la conserven, que los filtros la sigan ofreciendo y que no se pueda marcar en otros. | T-006 |
| Módulo 2 | Control de acceso del módulo | Con sesión 'Tecnico', verificar que solo ESP-0006 se ejecute, que las otras siete sean rechazadas, conforme a RNF-0006, y que la pestaña «Acciones terapéuticas» se vea deshabilitada con el motivo. | T-012 |
| Módulo 2 | Sesión en las consultas | Sin sesión iniciada, verificar que la consulta y las listas de proveedores, acciones terapéuticas y códigos de barras se rechacen; con los dos roles, que respondan. | T-012 |

## Módulo 3 — Gestión de Notas de Venta (EDU-0003)

ESP-0011 está retirada (DEC-139) y no tiene casos.

| Clave | Requisito (Nombre / Operación) | Descripción de la prueba | Tipo |
| --- | --- | --- | --- |
| ESP-0009 | Generación de nota de venta (Crear) | Camino básico: elegir una venta pendiente, revisar en la vista previa su detalle y el aviso «No es comprobante de pago. Sin validez tributaria.», sin número, y generar la nota. Verificar que quede 'Emitido', con la fecha actual, y seleccionada en la tabla. Cancelar no registra. | T-002 |
|  |  | Verificar que el combo de ventas liste únicamente las que no tienen una nota 'Emitido'. | T-004 |
|  |  | Generar varias notas y verificar que cada número sea 'NV-' más su identificador, sin repetirse, y que la base rechace escribir `numero_comprobante`. | T-006 |
|  |  | Valores límite del número: 1, 999 999 y 1 000 000. Verificar que se complete con ceros hasta seis dígitos y que después crezca sin cortarse. | T-001 |
|  |  | Con una venta de unidades y blísteres de dos marcas, verificar que la vista previa y el PDF muestren la marca y la presentación de cada línea y que el total coincida con el de la venta. | T-006 |
|  |  | Verificar que el monto se recupere de la venta y no sea editable, de modo que nota y venta no puedan declarar importes distintos. | T-006 |
|  |  | Generar una nota y verificar que la venta quede bloqueada para modificación y eliminación. | T-006 |
|  |  | Ejecutar la operación sobre una base con la tabla de notas vacía y verificar que el primer registro sea posible. | T-001 |
|  |  | Presentar al cliente la generación de una nota y su PDF. | T-005 |
|  |  | Anular la nota 'Emitido' de una venta y generar otra para la misma venta: verificar que se acepte, que la venta nunca tenga dos 'Emitido' y que el motor rechace la segunda 'Emitido'. | T-006 |
| ESP-0010 | Consulta y descarga de notas de venta (Leer) | Camino básico: aplicar filtros de fecha y número y desplegar el resultado. | T-002 |
|  |  | Partición sobre los filtros, incluyendo búsqueda sin resultados. | T-001 |
|  |  | Verificar que las notas anuladas permanezcan visibles con su estado. | T-006 |
|  |  | Descargar una nota y verificar el nombre del archivo, el número, las fechas, el detalle, el total y el aviso en todas las páginas; descargarla otra vez y verificar que reemplace el archivo. | T-002 |
|  |  | Verificar que la descarga esté deshabilitada, con su motivo, sin nota elegida y con una anulada, y que el servicio también rechace la anulada. | T-001 |
|  |  | Descargar una nota con su PDF abierto en otro programa y verificar que se informe el error. | T-001 |
|  |  | Abrir la carpeta de los PDF, también cuando todavía no existe. | T-002 |
| ESP-0012 | Anulación de nota de venta (Eliminar) | Camino básico: seleccionar una nota, confirmar y verificar el cambio a estado 'Anulado'. Si falla la recarga de notas o ventas pendientes, conservar el resultado de la anulación y mostrar el error de recarga. | T-002 |
|  |  | Verificar que el registro se conserve físicamente y siga siendo consultable. | T-006 |
|  |  | Anular una nota y verificar que la venta asociada quede nuevamente habilitada para modificación, y que siga sin poder eliminarse. | T-007 |
|  |  | Verificar que no exista ninguna ruta de código que modifique o elimine físicamente una nota generada. | T-002 |
| Módulo 3 | Control de acceso del módulo | Con sesión 'Tecnico', verificar que ESP-0009 y ESP-0010 se ejecuten y que ESP-0012 sea rechazada. | T-012 |

## Módulo 4 — Gestión de Alertas de Productos Vencidos (EDU-0004)

| Clave | Requisito (Nombre / Operación) | Descripción de la prueba | Tipo |
| --- | --- | --- | --- |
| ESP-0013 | Consulta de alertas de productos vencidos (Leer) | Camino básico: elegir opcionalmente remesa y estado, leer el umbral, comparar los vencimientos de las remesas y consolidar con las ya retiradas. | T-002 |
|  |  | Valores límite sobre el umbral: remesa que vence justo en el límite, un día antes y un día después. | T-001 |
|  |  | Verificar que el resultado identifique cada entrada por medicamento y número de lote, y que los filtros de remesa (una o todas) y de estado (Vigentes, Por vencer, Retirados) devuelvan solo lo elegido sin modificar datos. | T-006 |
|  |  | Verificar que Vigentes no incluya las alertas cerradas y que Cerrados muestre solo esas, con su fecha y su usuario, sin poder modificarlas ni cerrarlas; con dos remesas del mismo número y distinta marca, que la lista y el filtro las distingan. | T-006 |
|  |  | Modificar el umbral en la base y verificar que la consulta refleje el nuevo criterio sin cambios en el código. | T-018 |
|  |  | Verificar que una remesa 'Bloqueado por devolucion' o 'Agotado' no se cuente entre las próximas a vencer y que el conteo coincida con el aviso del proceso 1 de RNF-0010. | T-006 |
| ESP-0014 | Registro manual de alerta de producto vencido (Crear) | Camino básico: seleccionar remesa, marcar lote defectuoso, registrar código DIGEMID y confirmar. | T-002 |
|  |  | Verificar que la fecha de vencimiento se muestre derivada de la remesa y no sea editable. | T-004 |
|  |  | Verificar que la alerta y el bloqueo de la remesa se apliquen de forma atómica: si una falla, ninguna se aplica. | T-012 |
|  |  | Levantar una alerta sobre una remesa y verificar que las demás del mismo medicamento sigan vendiéndose. | T-006 |
|  |  | Verificar que la remesa bloqueada deje de ofrecerse en ventas y quede disponible para una orden de devolución. | T-006 |
|  |  | Verificar que el registro conserve el nombre del medicamento, el número de lote y la marca como copia de texto. | T-007 |
| ESP-0015 | Modificación de alerta de producto vencido (Actualizar) | Camino básico: seleccionar alerta, modificar sus condiciones y confirmar. | T-002 |
|  |  | Verificar que la remesa y su fecha de vencimiento se muestren en solo lectura y que ninguna ruta permita cambiar la remesa de una alerta existente. | T-012 |
|  |  | Verificar que el bloqueo de venta se mantenga vigente durante y después de la modificación. | T-007 |
|  |  | Intentar modificar una alerta ya cerrada, también si otro equipo la cerró mientras se editaba, y verificar el rechazo. | T-006 |
| ESP-0016 | Cierre de alerta de producto vencido (Eliminar) | Camino básico: seleccionar alerta, confirmar y verificar el cierre con restitución del estado de la remesa. | T-002 |
|  |  | Complejidad ciclomática: ramas de devolución pendiente, confirmación afirmativa y negativa. | T-003 |
|  |  | Intentar cerrar la alerta de una remesa comprometida en una devolución pendiente y verificar el rechazo. | T-006 |
|  |  | Verificar que tras el cierre la remesa vuelva a 'Disponible' y se ofrezca de nuevo en ventas. | T-006 |
|  |  | Intentar cerrar la alerta de una remesa con existencias y fecha de vencimiento igual o anterior a la actual y verificar el rechazo y que la remesa no vuelva a 'Disponible'; repetir con stock 0 y verificar que se cierre y quede 'Agotado'. | T-001 |
|  |  | Registrar dos alertas sobre la misma remesa, cerrar una y verificar que la remesa siga 'Bloqueado por devolucion'; cerrar la otra y verificar que quede 'Disponible', o 'Agotado' si no tiene existencias. | T-006 |
|  |  | Cerrar una alerta y verificar que el retiro se conserve con la fecha y el usuario del cierre, y que la base rechace uno sin el otro. | T-007 |
|  |  | Cerrar la misma alerta desde dos equipos a la vez y verificar que solo uno lo consiga y que el otro reciba el aviso. | T-006 |
| Módulo 4 | Control de acceso del módulo | Con sesión 'Tecnico', verificar que ESP-0013 y ESP-0014 se ejecuten y que ESP-0015 y ESP-0016 sean rechazadas. | T-012 |

## Módulo 5 — Gestión de Métodos de Pago (EDU-0009)

| Clave | Requisito (Nombre / Operación) | Descripción de la prueba | Tipo |
| --- | --- | --- | --- |
| ESP-0017 | Registro de método de pago (Crear) | Camino básico: ingresar nombre y estado, validar unicidad y registrar. | T-002 |
|  |  | Partición sobre el nombre: válido, duplicado, vacío y con longitud superior a la permitida. | T-001 |
|  |  | Registrar un método 'Activo' y verificar que aparezca en el combo de ventas; registrarlo 'Inactivo' y verificar que no aparezca. | T-006 |
| ESP-0018 | Consulta de métodos de pago (Leer) | Camino básico: buscar por nombre, aplicar el filtro de estado y desplegar el resultado. | T-002 |
|  |  | Partición de criterios: nombre exacto, nombre parcial, estado ('Activo' o 'Inactivo'), combinación de nombre y estado, y sin criterios. | T-001 |
| ESP-0019 | Actualización de método de pago (Actualizar) | Camino básico: seleccionar método, modificar nombre o estado y confirmar. | T-002 |
|  |  | Intentar asignar un nombre que ya pertenece a otro método y verificar el rechazo. | T-001 |
|  |  | Cambiar un método a 'Inactivo' y verificar que deje de ofrecerse pero que las ventas históricas conserven su referencia. | T-007 |
| ESP-0020 | Desactivación de método de pago (Eliminar) | Camino básico: seleccionar método, confirmar y verificar la baja aplicada. | T-002 |
|  |  | Complejidad ciclomática: ramas de método con ventas, sin ventas y confirmación negativa. | T-003 |
|  |  | Dar de baja un método usado en ventas y verificar que se aplique baja lógica con estado 'Inactivo'. | T-006 |
|  |  | Verificar que el histórico de ventas quede intacto y sin violaciones de integridad referencial. | T-007 |
| Módulo 5 | Control de acceso del módulo | Con sesión 'Tecnico', verificar que solo ESP-0018 se ejecute y que las otras tres sean rechazadas. | T-012 |

## Módulo 6 — Gestión de Reportes de Ventas (EDU-0010)

| Clave | Requisito (Nombre / Operación) | Descripción de la prueba | Tipo |
| --- | --- | --- | --- |
| ESP-0021 | Generación de reportes de ventas (Crear) | Camino básico: elegir el período y exportar el PDF; verificar el archivo, su registro y que se abra. | T-002 |
|  |  | Exportar el PDF de un solo día con ventas, con y sin líneas de usuario; verificar que se genere y que el gráfico muestre el total de ese día. | T-001 |
|  |  | Consultar el resumen con cualquier filtro y verificar que no se cree ningún archivo ni registro. | T-007 |
|  |  | Valores límite sobre el intervalo: inicio igual al fin, inicio posterior al fin, fecha vacía, intervalo sin ventas e intervalo de un año. | T-001 |
|  |  | Consultar con ventas registradas el último día del intervalo, incluidas las posteriores a la medianoche, y verificar que entren en el total vendido. | T-001 |
|  |  | Verificar el intervalo de cada período predefinido, incluido «Mes anterior» en enero. | T-001 |
|  |  | Gráfico de líneas: 62 días van por día y 63 por mes; los días o meses sin ventas valen 0. | T-001 |
|  |  | Filtrar por un medicamento en ventas que tienen otros y verificar que las unidades, el dinero y los gráficos cuenten solo sus líneas. | T-001 |
|  |  | Con ventas por unidad, blíster y caja, verificar que «Unidades vendidas» y el desglose por medicamento sumen unidades y no presentaciones, y que los importes no cambien. | T-001 |
|  |  | Verificar las ventas de cada persona, también de una cuenta inactiva, resolviendo la unión con la tabla de usuarios. | T-006 |
|  |  | Cambiar el filtro mientras una consulta anterior sigue en curso y verificar que su resultado se descarte. | T-006 |
|  |  | Provocar una falla al registrar el reporte y verificar que el archivo generado no quede en la carpeta. | T-006 |
|  |  | Verificar que la consolidación no modifique ninguna venta ni línea de detalle. | T-007 |
|  |  | Presentar al cliente la pantalla y un PDF con las ventas por personal. | T-005 |
|  |  | Al abrir ninguna línea de usuario está marcada; marcar y desmarcar una y verificar su línea, su color (el de su sector) y que el total pase a gris oscuro. | T-002 |
|  |  | Verificar que la suma de las líneas de todos los usuarios sea igual al total en cada día o mes, y que valga 0 quien no vendió ese día. | T-001 |
|  |  | Cambiar el período o el medicamento con líneas marcadas y verificar que se conserve la marca de quien siga apareciendo. | T-006 |
|  |  | Exportar con líneas marcadas y verificar en el PDF sus líneas y su leyenda; sin marcas, solo el total. | T-002 |
| ESP-0022 | Consulta de reportes de ventas (Leer) | Camino básico: listar los reportes y abrir el archivo seleccionado en solo lectura. | T-002 |
|  |  | Buscar por número, por una parte del tipo, sin criterio y con un criterio sin resultados. | T-001 |
|  |  | Verificar que el archivo se abra como se generó y no se regenere al consultarlo. | T-004 |
|  |  | Consultar un reporte cuyo archivo fue movido o borrado y verificar el manejo del error. | T-001 |
| ESP-0023 | Actualización del intervalo de un reporte (Actualizar) | Camino básico: seleccionar reporte, modificar el intervalo, recalcular y actualizar el registro. | T-002 |
|  |  | Comparar las dos tablas de origen antes y después de la operación y verificar que sean idénticas. | T-007 |
|  |  | Verificar que el reporte regenerado conserve el tipo, el formato y el medicamento, recalcule el total y reemplace el archivo anterior. | T-006 |
|  |  | Cambiar la fila elegida durante la edición y verificar que se guarde el reporte que se estaba modificando. | T-001 |
|  |  | Provocar una falla al actualizar y verificar que se conserven el registro y el archivo anteriores. | T-006 |
|  |  | Valores límite sobre el nuevo intervalo, incluyendo inicio posterior al fin. | T-001 |
|  |  | Modificar un reporte con líneas marcadas y verificar que las casillas queden desmarcadas y deshabilitadas y que el PDF regenerado lleve solo el total. | T-002 |
| ESP-0024 | Eliminación de un reporte generado (Eliminar) | Camino básico: seleccionar reporte, confirmar y verificar la eliminación del índice y del archivo. | T-002 |
|  |  | Verificar que las ventas y su detalle permanezcan íntegros tras la eliminación. | T-007 |
|  |  | Eliminar un reporte cuyo archivo ya no existe en disco y verificar que el índice se elimine sin dejar el sistema inconsistente. | T-006 |
|  |  | Eliminar un reporte cuyo archivo está abierto en otro programa y verificar que se conserven el registro y el archivo. | T-006 |
| Módulo 6 | Control de acceso del módulo | Con sesión 'Tecnico', verificar que las cuatro operaciones sean rechazadas, conforme a RNF-0006. | T-012 |

## Módulo 7 — Gestión de Devoluciones a Proveedores (EDU-0011)

| Clave | Requisito (Nombre / Operación) | Descripción de la prueba | Tipo |
| --- | --- | --- | --- |
| ESP-0025 | Registro de orden de devolución (Crear) | Camino básico: registrar fecha, proveedor y motivo, agregar remesas con sus cantidades, comentario y confirmar. | T-002 |
|  |  | Verificar que el combo de remesas liste únicamente las del proveedor seleccionado con existencias, en estado 'Bloqueado por devolucion' o 'Disponible', y ordenadas por fecha de vencimiento. | T-004 |
|  |  | Partición sobre la cantidad a devolver: menor al stock, igual al stock, mayor al stock, cero y negativa. | T-001 |
|  |  | Registrar una orden con tres remesas y verificar que se creen tres líneas de detalle, cada una con su id_lote. | T-006 |
|  |  | Seleccionar el motivo 'Por Depuracion de Error' con el comentario vacío y verificar que el sistema exija completarlo. | T-001 |
|  |  | Verificar que al registrar la orden el stock de las remesas permanezca sin modificación, por quedar 'Pendiente'. | T-006 |
|  |  | Presentar al cliente la orden generada con el número de lote de cada línea, para confirmar que sirve al trámite con el proveedor. | T-005 |
|  |  | Agregar dos veces la misma remesa a una orden y verificar que se acumule en una sola línea y que el motor rechace una segunda fila de la misma remesa. | T-006 |
| ESP-0026 | Consulta de orden de devolución (Leer) | Camino básico: buscar por código visible o número de lote en **DEV-SRH-ORDEN**, filtrar por proveedor en **DEV-CMB-FILTRO-PROVEEDOR**, presionar **DEV-BTN-LEER-DEVOLUCION**, seleccionar una orden y desplegar cabecera y detalle. | T-002 |
|  |  | Verificar que el detalle muestre por cada línea el medicamento, el número de lote y la cantidad; leer la orden mientras otra operación la elimina, y verificar que conserve su detalle y que ninguna de las dos operaciones se cancele. | T-006 |
|  |  | Partición sobre el estado de la orden: 'Pendiente', 'Completada' y 'Eliminada'. | T-001 |
| ESP-0027 | Actualización de orden de devolución (Actualizar) | Camino básico: seleccionar orden 'Pendiente', modificar cabecera y líneas, y confirmar. | T-002 |
|  |  | Complejidad ciclomática: ramas de orden completada, cambio de estado a 'Completada' y actualización sin cambio de estado. | T-003 |
|  |  | Intentar modificar una orden 'Completada' y verificar que la operación se cancele. | T-001 |
|  |  | Marcar una orden como 'Completada' y verificar que el stock de cada remesa se descuente y que las remesas 'Disponible' que lleguen a cero pasen a 'Agotado'. | T-006 |
|  |  | Registrar una orden de 8 unidades sobre una remesa de 10, vender 5 de esa remesa y completar la orden: verificar el rechazo con la remesa indicada y que ningún stock se descuente. | T-001 |
|  |  | Verificar que el descuento de stock y el cambio de estado ocurran dentro de la misma transacción. | T-012 |
|  |  | Verificar que el proveedor de la orden esté en solo lectura; editar una orden de depuración sin comentario, o con una línea de otro proveedor o de cantidad cero, y verificar el rechazo. | T-001 |
| ESP-0028 | Eliminación de orden de devolución (Eliminar) | Camino básico: seleccionar orden 'Pendiente', confirmar y verificar el cambio a estado 'Eliminada'. | T-002 |
|  |  | Intentar eliminar una orden 'Completada' y verificar el rechazo, ya que la mercancía fue despachada. | T-001 |
|  |  | Verificar que las líneas se eliminen sin dejar filas huérfanas y que la cabecera se conserve para auditoría. | T-007 |
|  |  | Verificar que las remesas conserven su stock y su bloqueo, ya que la mercancía nunca salió del almacén. | T-006 |
| Módulo 7 | Control de acceso del módulo | Con sesión 'Tecnico', verificar que las cuatro operaciones sean rechazadas. | T-012 |

## Módulo 8 — Gestión de Alertas de Restricciones de Venta (EDU-0012)

| Clave | Requisito (Nombre / Operación) | Descripción de la prueba | Tipo |
| --- | --- | --- | --- |
| ESP-0029 | Registro de restricción de venta (Crear) | Camino básico: seleccionar medicamento, tipo, condición del cliente y motivo, y confirmar. | T-002 |
|  |  | Partición sobre el tipo de restricción: 'Informativa', 'Bloqueante' y valor fuera de dominio. | T-001 |
|  |  | Registrar una restricción 'Bloqueante' y verificar que la venta de ese medicamento pida confirmarla. | T-006 |
|  |  | Registrar una 'Informativa' y verificar que la venta muestre la advertencia pero permita continuar. | T-006 |
|  |  | Verificar que la restricción aplique al medicamento completo y no a una remesa concreta. | T-006 |
|  |  | Presentar al cliente la advertencia mostrada al intentar vender un medicamento restringido a una gestante. | T-005 |
| ESP-0030 | Consulta de restricciones de venta (Leer) | Camino básico: buscar el medicamento en **RES-SRH-MEDICAMENTO**, filtrar por tipo y estado en **RES-CMB-FILTRO-TIPO** y **RES-CMB-FILTRO-ESTADO**, presionar **RES-BTN-LEER-RESTRICCION** y desplegar las restricciones asociadas. | T-002 |
|  |  | Consultar un medicamento sin restricciones y verificar que se avise «No se encontraron restricciones.». | T-001 |
|  |  | Verificar la legibilidad del motivo de advertencia en pantalla sin necesidad de desplazamiento. | T-016 |
| ESP-0031 | Modificación de restricción de venta (Actualizar) | Camino básico: seleccionar restricción, modificar sus campos y confirmar. | T-002 |
|  |  | Cambiar una restricción de 'Informativa' a 'Bloqueante' y verificar que la venta pase a pedir su confirmación en la siguiente operación. | T-006 |
|  |  | Partición sobre el motivo de advertencia: vacío, breve y extenso cercano al límite del campo. | T-001 |
| ESP-0032 | Desactivación de restricción de venta (Eliminar) | Camino básico: seleccionar restricción, confirmar y verificar el cambio a 'Inactivo'. | T-002 |
|  |  | Verificar que la restricción desactivada deje de participar en la validación de la venta. | T-006 |
|  |  | Verificar que el registro se conserve físicamente para auditoría sanitaria. | T-007 |
| Módulo 8 | Control de acceso del módulo | Con sesión 'Tecnico', verificar que solo ESP-0030 se ejecute y que las otras tres sean rechazadas. | T-012 |

## Módulo 9 — Gestión de Usuarios (EDU-0013)

| Clave | Requisito (Nombre / Operación) | Descripción de la prueba | Tipo |
| --- | --- | --- | --- |
| ESP-0033 | Creación de usuario (Crear) | Camino básico: ingresar nombre, contraseña, rol y estado, validar y registrar la cuenta. | T-002 |
|  |  | Partición sobre el nombre de usuario y el rol: duplicado, vacío y rol fuera de dominio. | T-001 |
|  |  | Inspeccionar la tabla tras el registro y verificar que la contraseña no esté almacenada en texto plano. | T-012 |
|  |  | Verificar que el campo de contraseña enmascare el contenido y que la tabla de la interfaz no tenga columna de contraseña. | T-012 |
|  |  | Crear una cuenta 'Activo' y verificar que pueda iniciar sesión; crearla 'Inactivo' y verificar que no pueda. | T-006 |
|  |  | Crear dos cuentas con la misma contraseña y verificar que sus hashes almacenados sean distintos, lo que confirma la sal individual. | T-012 |
| ESP-0034 | Consulta de usuarios (Leer) | Camino básico: aplicar filtros por nombre y rol y desplegar el resultado en **USR-TBL-USUARIOS**, sin mostrar el identificador. | T-002 |
|  |  | Inspeccionar la respuesta y verificar que no incluya el campo de contraseña ni su hash. | T-012 |
|  |  | Verificar que el resultado muestre el estado de cada cuenta, para distinguir activas de dadas de baja. | T-004 |
| ESP-0035 | Actualización de usuario (Actualizar) | Camino básico: seleccionar cuenta, modificar nombre, rol o estado y confirmar. | T-002 |
|  |  | Complejidad ciclomática: ramas de contraseña vacía, contraseña nueva y bloqueo por último administrador. | T-003 |
|  |  | Dejar el campo de contraseña vacío y verificar que la vigente se conserve intacta tras la actualización. | T-004 |
|  |  | Ingresar una contraseña nueva y verificar que se guarde un hash nuevo y que la anterior deje de ser válida. | T-012 |
|  |  | Degradar a 'Tecnico' la única cuenta administradora activa y verificar que el sistema cancele la operación. | T-012 |
|  |  | Desactivar la única cuenta administradora activa y verificar que el sistema cancele la operación. | T-012 |
|  |  | Verificar que la cuenta propia en sesión activa no permita modificar su propio rol ni su estado. | T-012 |
| ESP-0036 | Desactivación de usuario (Eliminar) | Camino básico: seleccionar cuenta ajena, confirmar y verificar la baja aplicada. | T-002 |
|  |  | Complejidad ciclomática: ramas de cuenta propia, con operaciones, sin operaciones y confirmación negativa. | T-003 |
|  |  | Intentar dar de baja la cuenta con la que está abierta la sesión y verificar que el sistema lo impida. | T-012 |
|  |  | Dar de baja una cuenta que registró ventas y verificar que se aplique baja lógica, conservando la atribución. | T-006 |
|  |  | Intentar iniciar sesión con una cuenta recién desactivada y credenciales correctas, y verificar la denegación. | T-012 |
|  |  | Verificar que en ningún caso se produzca una violación de integridad referencial. | T-007 |
|  |  | Dar de baja una cuenta que solo registró cotizaciones y verificar que se aplique baja lógica. | T-006 |
| Módulo 9 | Control de acceso del módulo | Con sesión 'Tecnico', verificar que las cuatro operaciones sean rechazadas. | T-012 |

## Módulo 10 — Gestión de Proveedores (EDU-0014)

| Clave | Requisito (Nombre / Operación) | Descripción de la prueba | Tipo |
| --- | --- | --- | --- |
| ESP-0037 | Registro de proveedor (Crear) | Camino básico: ingresar RUC, razón social, teléfono y estado, validar y registrar. | T-002 |
|  |  | Valores límite sobre el RUC: diez dígitos, once, doce, con letras, con espacios y duplicado. | T-001 |
|  |  | Verificar que un RUC con ceros a la izquierda se conserve íntegro, dado que el campo es de texto. | T-004 |
|  |  | Registrar un proveedor 'Activo' y verificar que aparezca en los combos de inventario y devoluciones. | T-006 |
|  |  | Registrar un proveedor sin teléfono y verificar que la operación se complete, por ser campo opcional. | T-001 |
| ESP-0038 | Consulta de proveedores (Leer) | Camino básico: buscar por RUC o razón social en **PRV-SRH-PROVEEDOR**, aplicar opcionalmente **PRV-CMB-FILTRO-ESTADO** y desplegar el resultado en **PRV-TBL-PROVEEDORES** (con teléfono); seleccionar una fila carga la ficha. | T-002 |
|  |  | Partición sobre los criterios: RUC exacto, razón social parcial, estado 'Activo', estado 'Inactivo', búsqueda combinada con estado, sin criterios (lista todos) y sin resultados. | T-001 |
| ESP-0039 | Actualización de proveedor (Actualizar) | Camino básico: seleccionar proveedor, iniciar la edición con **PRV-BTN-ACTUALIZAR-PROVEEDOR**, modificar sus datos en la ficha y confirmar con **PRV-BTN-CONFIRMAR-ACTUALIZACION**. | T-002 |
|  |  | Intentar asignar un RUC que ya pertenece a otro proveedor y verificar el rechazo. | T-001 |
|  |  | Cambiar a 'Inactivo' un proveedor sin órdenes 'Pendiente' y verificar que deje de ofrecerse pero que productos y órdenes ya asociados conserven su referencia; con una orden 'Pendiente', verificar el rechazo. | T-007 |
| ESP-0040 | Desactivación de proveedor (Eliminar) | Camino básico: seleccionar proveedor, confirmar y verificar la baja aplicada. | T-002 |
|  |  | Complejidad ciclomática: ramas de devolución pendiente, con registros, sin registros y confirmación negativa. | T-003 |
|  |  | Intentar dar de baja un proveedor con una orden 'Pendiente' y verificar el rechazo, para que ninguna orden quede sin destinatario; repetirlo registrando la orden a la vez que la baja y verificar que solo una de las dos se complete. | T-006 |
|  |  | Dar de baja un proveedor con productos asociados y verificar que se aplique baja lógica. | T-006 |
|  |  | Verificar que no se produzca ninguna violación de integridad referencial. | T-007 |
|  |  | Dar de baja un proveedor que solo tiene remesas o cotizaciones asociadas y verificar que se aplique baja lógica. | T-006 |
| Módulo 10 | Control de acceso del módulo | Con sesión 'Tecnico', verificar que las cuatro operaciones sean rechazadas. | T-012 |

## Módulo 11 — Gestión de Lotes (EDU-0015)

| Clave | Requisito (Nombre / Operación) | Descripción de la prueba | Tipo |
| --- | --- | --- | --- |
| ESP-0041 | Registro de remesa (Crear) | Camino básico: seleccionar medicamento y proveedor, ingresar número de lote, vencimiento, existencias y fecha de ingreso, y confirmar. | T-002 |
|  |  | Registrar dos remesas del mismo medicamento con el mismo número de lote y la misma marca, y dos sin marca, y verificar que no se cree una segunda fila: la aplicación ofrece sumar las unidades y la base rechaza el duplicado; con otra marca se admite. | T-012 |
|  |  | Registrar el mismo número de lote para dos medicamentos distintos y verificar que sea admitido, ya que la unicidad es por medicamento. | T-001 |
|  |  | Valores límite sobre el vencimiento y las existencias: fecha anterior a hoy, igual a hoy, posterior; existencias cero, positivas y negativas. | T-001 |
|  |  | Registrar tres remesas del mismo medicamento con vencimientos distintos y verificar que coexistan sin duplicar la fila del producto. | T-006 |
|  |  | Verificar que el stock físico del medicamento se incremente en las unidades recibidas. | T-006 |
|  |  | Partición sobre el tipo y la marca: sin tipo, comercial sin marca y marca de más de 60 caracteres se rechazan; genérico sin marca se admite. | T-001 |
|  |  | Pasar por el lector un código conocido y verificar que proponga medicamento, tipo y marca; uno nuevo, que se avise y se registre con la remesa; y el de un descontinuado, que se avise sin proponer nada. El Enter del lector no registra la remesa. | T-002 |
|  |  | En una remesa nueva, elegir otro medicamento, a mano o por código de barras, y verificar que proponga su proveedor habitual y que se pueda cambiar; con el proveedor habitual dado de baja, que quede vacío y no se registre sin elegir uno. Una remesa seleccionada conserva su proveedor. | T-002 |
|  |  | Partición sobre los precios: por unidad vacío, negativo o con tres decimales se rechaza y 0 se admite; el blíster o la caja con el precio sin las unidades, las unidades sin el precio o 1 unidad se rechazan. | T-001 |
|  |  | Partición sobre el costo: sin pagado ni unidades compradas se admite, uno sin el otro y 0 unidades se rechazan, y pagado 0 se admite; verificar que se guarde por unidad con 4 decimales y que 450 entre 300 dé 1.5000. | T-001 |
|  |  | Registrar una remesa ya registrada: verificar que se pida confirmar y que «No» no cambie nada; al confirmar, que sume las unidades, conserve proveedor y fecha de ingreso, reemplace los precios escritos y conserve la presentación vacía. Con otro vencimiento u otro tipo se rechaza; una bloqueada sigue bloqueada y una agotada vuelve a 'Disponible'. | T-006 |
|  |  | Sumar unidades y verificar el costo en cada caso: con costo en las dos partes, promedio ponderado por unidades; la entrada sin costo lo conserva; la remesa sin costo y con unidades sigue sin él; la remesa en 0 toma el de la entrada. Repetir mientras otro equipo vende de la misma remesa y verificar que no se pierda ninguna unidad. | T-006 |
|  |  | Con un código conocido y una remesa nueva, verificar que proponga las presentaciones y los precios de la última remesa de ese medicamento, tipo y marca, y no el costo; con una remesa seleccionada, que sus precios no cambien. | T-002 |
|  |  | Registrar una remesa con el código de otro medicamento, tipo o marca y verificar que no se guarde ni la remesa ni el código; repetir con dos equipos que registran a la vez el mismo código nuevo. | T-012 |
|  |  | Registrar una remesa y sumarle otra entrega con costo, estando la remesa sin él: verificar un 'Ingreso' por entrega, el segundo con su costo, y que la remesa siga sin costo. | T-006 |
|  |  | Presentar al cliente el registro de dos remesas del mismo medicamento con vencimientos distintos. | T-005 |
| ESP-0042 | Consulta de remesas (Leer) | Camino básico: aplicar los filtros independientes **LOT-CMB-FILTRO-PRODUCTO**, **LOT-SRH-NUMERO-LOTE** y **LOT-CMB-FILTRO-ESTADO-LOTE**, y desplegar el resultado en **LOT-TBL-LOTES**; seleccionar una fila carga la ficha. Búsqueda parcial (DEC-093): un fragmento del número de lote encuentra las remesas cuyo número lo contiene, y un `%`, `_` o `[` ingresado se busca como texto. | T-002 |
|  |  | Con una remesa seleccionada, también a media edición, presionar «Buscar» y verificar que la ficha quede como después de «Limpiar» y que se conserven los filtros; sin selección, que no se borre lo escrito en la ficha. | T-002 |
|  |  | Verificar que el resultado se muestre ordenado por vencimiento ascendente, como contraparte visual del criterio FEFO. | T-004 |
|  |  | Partición sobre el filtro de estado: 'Disponible', 'Bloqueado por devolucion', 'Agotado' y sin filtro. | T-001 |
|  |  | Con los dos roles, consultar dos medicamentos con varias remesas con costo y verificar la ganancia de cada una y una «Mayor ganancia» por medicamento. Repetir con la de mayor ganancia vencida, bloqueada, agotada o de un medicamento descontinuado: muestra su ganancia, pero no compite. | T-002 |
|  |  | Partición de la etiqueta: una sola remesa con costo, empate de todas y mayor ganancia igual a cero o negativa no marcan ninguna; un empate de algunas en el máximo las marca a todas. Con costos que solo difieren en el tercer decimal, verificar que se marque una sola. | T-001 |
|  |  | Filtrar por un número de lote o un estado que oculte la remesa marcada y verificar que ninguna otra tome la etiqueta. | T-004 |
| ESP-0043 | Actualización de remesa (Actualizar) | Camino básico: seleccionar remesa en una fila de **LOT-TBL-LOTES**, modificar lote, vencimiento, existencias o proveedor, y confirmar. | T-002 |
|  |  | Verificar que el medicamento esté en solo lectura y que no exista ruta alguna para reasignar la remesa a otro. | T-012 |
|  |  | Reducir las existencias por debajo de lo comprometido en una devolución pendiente y verificar que se cancele la operación. | T-006 |
|  |  | Intentar asignar un número de lote que ya existe para el mismo medicamento y verificar el rechazo. | T-001 |
|  |  | Llevar las existencias a cero y verificar que la remesa pase a 'Agotado' y deje de ofrecerse en ventas; repetir con una remesa 'Bloqueado por devolucion' y verificar que conserve su estado. | T-006 |
|  |  | Verificar que el estado se muestre en solo lectura y que no exista ruta para modificarlo. | T-012 |
|  |  | Cambiar la fecha de vencimiento a una fecha pasada y verificar el rechazo; editar otro campo de una remesa ya vencida sin tocar su fecha y verificar que se acepte. | T-001 |
|  |  | Cambiar el proveedor de una remesa que figura en una orden de devolución (de cualquier estado) y verificar el rechazo; cambiarlo en una remesa sin devoluciones y verificar que se acepte. | T-001 |
|  |  | Cambiar el tipo y la marca y agregar un código: verificar que se guarden juntos, que un código ajeno revierta todo y que los códigos ya registrados no cambien. | T-012 |
|  |  | Cambiar los precios de una remesa y verificar que las ventas ya registradas conserven los suyos; quitar el blíster y verificar que deje de ofrecerse en Ventas. | T-006 |
|  |  | Guardar con «Pagado» y «Unid. compradas» vacíos y verificar que se conserve el costo; llenarlos y verificar que lo reemplacen, sin promediar. | T-001 |
|  |  | Cambiar el stock y verificar un 'Ajuste' con la diferencia y el usuario; cambiar solo el precio, el costo u otros datos y verificar que no quede ningún movimiento. Con sesión 'Tecnico', bajar el stock hasta 0 y verificar que se admita. | T-006 |
|  |  | Vender una unidad desde otro equipo con la ficha abierta y guardar: verificar que no se guarde nada y que se pida volver a seleccionar la remesa. | T-006 |
|  |  | Corregir a la vez dos remesas del mismo medicamento al mismo número de lote y verificar que una se guarde y la otra avise que la remesa ya existe. | T-006 |
| ESP-0044 | Baja de remesa (Eliminar) | Camino básico: seleccionar remesa en una fila de **LOT-TBL-LOTES**, elegir el motivo, confirmar y verificar que quede 'Agotado' con stock 0 y una 'Baja' en su historial. | T-002 |
|  |  | Complejidad ciclomática: ramas de devolución pendiente, sin existencias, stock cambiado y confirmación negativa. | T-003 |
|  |  | Intentar dar de baja una remesa comprometida en una devolución pendiente y verificar el rechazo. | T-006 |
|  |  | Dar de baja una remesa con ventas y otra sin ellas y verificar que ninguna se borre. Repetir con una remesa 'Bloqueado por devolucion' y verificar que siga bloqueada. | T-006 |
|  |  | Partición sobre el motivo: sin elegir no se puede confirmar; 'Otro' sin detalle, o con el detalle en blanco, tampoco; los demás admiten el detalle vacío. | T-001 |
|  |  | Intentar dar de baja una remesa con stock 0, y otra cuyo stock cambió con la ficha abierta, y verificar el rechazo. | T-001 |
|  |  | Corregir el stock de una remesa dada de baja y verificar que vuelva a 'Disponible' si no está vencida ni bloqueada. | T-006 |
|  |  | Tras la baja, consultar las ventas históricas de esa remesa y verificar que el rastreo por lote siga siendo posible. | T-012 |
|  |  | Verificar que el stock físico del medicamento se reduzca en las existencias dadas de baja. | T-006 |
|  |  | Dar de baja una remesa con una alerta abierta y verificar que la alerta siga abierta y se pueda cerrar después. | T-007 |
| ESP-0057 | Consulta del historial de una remesa (Leer) | Camino básico: seleccionar una remesa, abrir **LOT-PNL-HISTORIAL** y verificar sus movimientos, del más reciente al más antiguo, con el tipo, las unidades, el stock, el costo, el motivo y el usuario. | T-002 |
|  |  | Registrar, sumar, vender, corregir la venta, eliminarla, devolver, ajustar y dar de baja una remesa: verificar un movimiento por cada cambio, con quien hizo la operación, y que la suma de las unidades sea el stock después de cada paso. | T-006 |
|  |  | Provocar un error después de cambiar el stock y verificar que no quede ni el cambio ni el movimiento; comprobar que la base rechace un signo que no corresponda al tipo y una 'Baja' sin motivo. | T-001 |
| Módulo 11 | Control de acceso del módulo | Con sesión 'Tecnico', verificar que ESP-0041, ESP-0042 y ESP-0043 se ejecuten, también con el costo, y que ESP-0044 y ESP-0057 sean rechazadas. | T-012 |

## Módulo 12 — Gestión de Reabastecimiento (EDU-0016)

| Clave | Requisito (Nombre / Operación) | Descripción de la prueba | Tipo |
| --- | --- | --- | --- |
| ESP-0045 | Incorporación manual de ítem (Crear) | Camino básico: seleccionar medicamento y prioridad, y registrar el ítem con origen 'Manual' y fecha de inclusión automática. La cantidad sugerida se muestra al elegir el medicamento, es de solo lectura y no se guarda. | T-002 |
|  |  | Partición: medicamento que ya figura en la lista, medicamento nuevo, medicamento que dejó de estar 'Disponible' y prioridad fuera de dominio. Límites de la cantidad sugerida: stock vendible 0, uno menos que el mínimo, igual al mínimo y mayor. | T-001 |
|  |  | Registrar un ítem 'Urgente' y verificar que aparezca primero y resaltado en rojo en la consulta. | T-006 |
| ESP-0046 | Consulta de la lista de reabastecimiento (Leer) | Camino básico: aplicar filtros y desplegar la lista con el stock vendible, el stock mínimo y la cantidad sugerida de cada ítem. Un medicamento sin remesas vendibles muestra stock vendible 0. | T-002 |
|  |  | Partición sobre los filtros: por nombre exacto o parcial, por prioridad, por origen, combinados y sin filtro. | T-001 |
|  |  | Buscar un medicamento que no está en la lista y verificar que se avise «No se encontraron medicamentos en la lista de reabastecimiento.». | T-001 |
| ESP-0047 | Actualización de ítem (Actualizar) | Camino básico: seleccionar ítem, cambiar la prioridad y confirmar. «Limpiar» descarta la edición sin guardar (DEC-120). | T-002 |
|  |  | Verificar que el medicamento, el origen, la fecha de inclusión y la cantidad sugerida se muestren en solo lectura y no puedan modificarse. | T-004 |
| ESP-0048 | Eliminación de ítem (Eliminar) | Camino básico: seleccionar ítem, confirmar y verificar la eliminación; cancelar y verificar que no haya cambios. | T-002 |
|  |  | Eliminar un ítem y verificar que las cotizaciones del mismo medicamento permanezcan intactas. | T-007 |
| Módulo 12 | Control de acceso del módulo | Con sesión 'Tecnico', verificar que las cuatro operaciones sean rechazadas. | T-012 |

## Módulo 13 — Comparación de Precios de Proveedores (EDU-0017)

| Clave | Requisito (Nombre / Operación) | Descripción de la prueba | Tipo |
| --- | --- | --- | --- |
| ESP-0049 | Registro de cotización (Crear) | Camino básico: seleccionar medicamento y proveedor, ingresar precio, fecha y promoción opcional, y registrar. | T-002 |
|  |  | Valores límite sobre el precio y la fecha: precio negativo, cero, con tres decimales; fecha futura, actual y pasada. | T-001 |
|  |  | Registrar dos cotizaciones del mismo medicamento y proveedor y verificar que la anterior se conserve en el historial. | T-007 |
| ESP-0050 | Consulta comparativa y exportación (Leer) | Camino básico: filtrar por medicamento o buscar parte de su nombre en **COT-SRH-PRODUCTO**, desplegar la comparativa, elegir el proveedor de cada fila en **COT-CMB-PROVEEDOR-SELECCIONADO** y exportar el CSV de un proveedor. | T-002 |
|  |  | Con varias cotizaciones por proveedor, verificar que la comparativa tome la más reciente de cada uno y destaque el precio más bajo. | T-004 |
|  |  | Verificar que el CSV contenga solo ítems pendientes de la lista de reabastecimiento y del proveedor elegido en su fila, con la cantidad sugerida que entrega Reabastecimiento, y que exportar no registre ninguna fila en la base. | T-006 |
|  |  | Con dos cotizaciones del mismo día para un mismo proveedor y medicamento, verificar que la comparativa tome la de mayor identificador. | T-001 |
|  |  | Con la ficha a medio escribir, o en edición, buscar y verificar que se conserve lo escrito. | T-002 |
|  |  | Con un proveedor dado de baja, verificar que sus cotizaciones no se comparen, no cuenten como mejor precio ni se puedan elegir o exportar, que un medicamento cotizado solo por él no salga en la comparativa y que, al reactivarlo, vuelvan. | T-004 |
|  |  | Con un proveedor dado de baja, verificar que el historial conserve sus cotizaciones con su nombre. | T-006 |
|  |  | Exportar en PDF y en CSV y verificar que los dos lleven los mismos medicamentos, cantidades, precios y proveedor elegido. | T-006 |
|  |  | Con «Todos», verificar que el PDF agrupe por proveedor y avise que es de uso interno, y que el CSV lleve Proveedor como primera columna. | T-006 |
|  |  | Al abrir no hay proveedor elegido en «Archivo para» y exportar se rechaza. | T-001 |
|  |  | Con dos proveedores y con muchos, verificar que la matriz llene el ancho y que se desplace cuando no quepa. | T-002 |
| ESP-0051 | Actualización de cotización (Actualizar) | Camino básico: seleccionar cotización, corregir precio, fecha o promoción, y confirmar. | T-002 |
|  |  | Verificar que el medicamento y el proveedor se muestren en solo lectura. | T-004 |
| ESP-0052 | Eliminación de cotización (Eliminar) | Camino básico: seleccionar cotización, confirmar y verificar la eliminación; cancelar y verificar que no haya cambios. | T-002 |
|  |  | Eliminar la cotización más reciente de un proveedor y verificar que la comparativa pase a usar la anterior. | T-006 |
|  |  | Elegir una fila del historial y verificar que la ficha no cambie; «Actualizar» la carga, abre «Comparativa» y, mientras se edita, «Actualizar» y «Eliminar» quedan deshabilitados con su motivo. | T-002 |
|  |  | Durante la edición, elegir otra fila del historial y guardar: verificar que se corrija la cotización en edición y no la elegida después. | T-004 |
|  |  | Corregir y eliminar una cotización de un proveedor dado de baja. | T-006 |
| Módulo 13 | Control de acceso del módulo | Con sesión 'Tecnico', verificar que las cuatro operaciones sean rechazadas. | T-012 |

---

## Pruebas de los requisitos no funcionales

| Clave | Requisito | Descripción de la prueba | Tipo |
| --- | --- | --- | --- |
| RNF-0001 | Funcionamiento sin conexión permanente | Desconectar el equipo de la red y ejecutar el registro de una venta, la consulta de inventario y la generación de un reporte. | T-001 |
| RNF-0002 | Facilidad de uso sin capacitación | Sesión con una técnica sin entrenamiento previo, midiendo si completa un registro de venta y una consulta de stock sin asistencia. | T-016 |
| RNF-0002 | Legibilidad de los estilos | Comprobar que las diez combinaciones de estilo y modo definan los mismos colores y que cada par de texto y fondo cumpla un contraste de 4,5:1 (DEC-147). | T-007 |
| RNF-0003 | Operación de un solo usuario por vez | Registrar una venta mientras se ejecutan los procesos programados de RNF-0010 y verificar que la interfaz no se bloquee y que ningún dato quede inconsistente. | T-006 |
| RNF-0004 | Tiempo de recuperación del servicio | Restaurar la base desde una copia de respaldo en un equipo nuevo y medir el tiempo total hasta dejar el sistema operativo. | T-019 |
| RNF-0005 | Velocidad en el registro de ventas | Medir el tiempo desde la confirmación de la venta hasta el fin de la transacción, incluido el descuento de stock, sobre el equipo objetivo. | T-017 |
| RNF-0005 | Velocidad bajo volumen real | Repetir la medición anterior con el volumen de un año de operación cargado, para verificar que el límite de 4 segundos se mantenga. | T-008 |
| RNF-0005 | Velocidad con un catálogo grande | Con 3000 medicamentos vendibles, abrir Ventas, registrar una venta y verificar que se creen solo las tarjetas visibles y que la recarga quede dentro de los 4 segundos. | T-008 |
| RNF-0006 | Condición 1 — Autenticación | Iniciar sesión con credenciales válidas, con contraseña incorrecta, con usuario inexistente y con cuenta 'Inactivo'. | T-012 |
| RNF-0006 | Condición 2 — Identificación en la trazabilidad | Registrar una venta y una devolución desde dos cuentas distintas y verificar que cada operación quede atribuida a su usuario. | T-012 |
| RNF-0006 | Condición 3 — Autorización por rol | Recorrer las 56 operaciones con una sesión 'Tecnico' y verificar que las 44 restringidas sean rechazadas y las 12 permitidas se ejecuten, conforme a la Matriz de Permisos. | T-012 |
| RNF-0006 | Condición 3 — Verificación en el sistema | Invocar directamente una operación restringida sin pasar por la interfaz y verificar que el sistema la rechace igualmente. | T-012 |
| RNF-0006 | Condición 3 — Configuración | Con sesión 'Tecnico', verificar que Configuración se vea deshabilitada y que el servicio rechace guardar el aspecto; con sesión 'Administrador', guardar y restablecer, y verificar que el cambio se aplique al momento (DEC-147). | T-012 |
| RNF-0006 | Condición 4 — Operación no autorizada | Con sesión 'Tecnico', verificar que las opciones restringidas se muestren visibles pero deshabilitadas, indicando el motivo al intentar activarlas. | T-016 |
| RNF-0006 | Condición 5 — Protección de credenciales | Inspeccionar la tabla, los resultados de consulta, los reportes y los archivos de registro, y verificar que la contraseña no aparezca en texto plano en ninguno. | T-012 |
| RNF-0006 | Condición 6 — Continuidad de la administración | Intentar dejar el sistema sin cuenta administradora activa por las dos vías posibles: degradación y desactivación. | T-012 |
| RNF-0007 | Funcionamiento en el equipo objetivo | Instalar y ejecutar el sistema en Windows 11 con la especificación declarada, sin instalar software adicional. | T-020 |
| RNF-0007 | Visualización en el equipo objetivo | Verificar la visualización de los mockups de los trece módulos en la resolución del equipo objetivo. | T-015 |
| RNF-0008 | Stack tecnológico | Verificar que los importes se manejen con el tipo decimal y no con float o double, comprobando que no aparezcan errores de redondeo en el monto total. | T-004 |
| RNF-0009 | Integridad del esquema | Verificar que las veintiuna tablas existan con sus claves primarias, foráneas, restricciones de unicidad y reglas de borrado según el Diccionario de Datos v24.00, incluidos los `CHECK` de dominios y de fila, `CHECK (estado_lote <> 'Disponible' OR stock_actual > 0)` en `TBL_LOTES`, los UNIQUE de los detalles, los índices únicos filtrados de comprobantes y de alertas y el UNIQUE de `TBL_LISTA_REABASTECIMIENTO.id_producto`. | T-018 |
| RNF-0009 | Atomicidad de las operaciones | Interrumpir cada una de las operaciones transaccionales del catálogo a mitad de ejecución y verificar que ninguna deje datos parciales. | T-012 |
| RNF-0009 | Base inaccesible | Abrir los trece módulos con la base inaccesible y ejecutar las acciones disponibles al abrirlos: verificar que cada uno avise y que ninguno cierre la aplicación. | T-006 |
| RNF-0009 | La base vuelve | Abrir Inventario, Lotes, Devoluciones y Restricciones con la base inaccesible, recuperarla y pulsar «Buscar»: verificar que se carguen los resultados y también las listas de la ficha y de los filtros. | T-002 |
| RNF-0009 | Errores que ninguna pantalla controló | Provocar un error no controlado y verificar el aviso sin texto técnico y que la aplicación siga abierta; al tercero en un minuto, que avise y se cierre; antes de mostrar la ventana, que avise que no pudo iniciarse (DEC-145). | T-012 |
| RNF-0009 | Registro en archivo | Verificar que cada error quede en el archivo del mes con fecha y hora, que se conserven los tres últimos meses, que no haya contraseñas ni la cadena de conexión y que la aplicación siga igual si no se puede escribir (DEC-145). | T-018 |
| RNF-0009 | Aspecto al arrancar | Arrancar con el aspecto guardado, con la base inaccesible y con una lectura que tarda más de un segundo: verificar que la aplicación abra siempre, que use el predeterminado mientras no haya otro, que aplique el que llega tarde salvo que ya se haya guardado uno, y que registre el error (DEC-147). | T-006 |
| RNF-0009 | Fila única del aspecto | Verificar que la base se cree con una sola fila en `TBL_CONFIGURACION`, que no admita otra ni un estilo fuera de los cinco, y que la carga de datos reales no se rechace por esa fila (DEC-147). | T-018 |
| RNF-0009 | Aspecto con una base anterior | Abrir Configuración con una base sin `TBL_CONFIGURACION`, sin una de sus columnas o sin su fila: verificar que la pantalla lo avise, que no se pueda elegir ni guardar, y que con otro error de lectura sí se pueda (DEC-148). | T-006 |
| RNF-0009 | Respaldo y restauración | Ejecutar una copia de respaldo, modificar datos, restaurar y verificar que el estado coincida con el del momento de la copia. | T-019 |
| RNF-0009 | Crecimiento del volumen de datos | Cargar el volumen estimado de cinco años de operación y verificar que los tiempos de consulta y de registro se mantengan dentro de los límites, considerando el tamaño máximo de SQL Server Express. | T-010 |
| RNF-0010 | Condición 1 — Evaluación de vencimientos | Con remesas que vencen dentro y fuera del umbral, iniciar la aplicación y verificar que el aviso cuente solo las primeras, que no se registren filas de alerta y que se actualice `fecha_ultima_verif`. | T-001 |
|  |  | Con una remesa bloqueada y otra vencida que, sumadas, superen el mínimo, verificar que el proceso 2 las excluya del stock vendible y agregue el medicamento. | T-006 |
| RNF-0010 | Condición 2 — Lista de reabastecimiento | Llevar un medicamento bajo su stock mínimo y ejecutar el proceso: verificar un único ítem 'Automatico', 'Urgente' si no tiene stock vendible y 'Normal' si le queda alguna unidad; ejecutarlo de nuevo y verificar que no se duplique. Un medicamento con stock mínimo 0 no entra; con un ítem ya incorporado a mano, verificar que el rechazo por unicidad no detenga el proceso. Un medicamento con existencias solo vencidas o bloqueadas también entra en la lista. Con la última generación hace 14 días no se ejecuta; con 15, sí, y también si la fecha falta, es futura o es de una base anterior con el mismo nombre. Si la generación falla o no hay medicamentos 'Disponible', la fecha no se registra (DEC-120). | T-006 |
| RNF-0010 | Condición 2 — Prioridad de los que ya figuran | Agotar un medicamento que figura como 'Normal', también si se agregó a mano, y verificar que en la siguiente ejecución suba a 'Urgente' sin cambiar su origen ni su fecha; reponer uno 'Urgente' y verificar que no baje. | T-006 |
| RNF-0010 | Condición 2 — Reingreso de ítems | Eliminar un ítem automático cuyo medicamento sigue bajo el mínimo y verificar que reaparezca en la siguiente ejecución. | T-006 |

---

## Cobertura

| Verificación | Resultado |
| --- | --- |
| Pruebas definidas | 377 |
| Especificaciones con al menos una prueba | 56 de 56 vigentes |
| Especificaciones con prueba de camino básico (T-002) | 56 de 56 vigentes |
| Módulos con verificación de rol | 13 de 13 |
| Especificaciones con prueba de complejidad ciclomática (T-003) | 10, las que tienen tres o más ramas |
| Condiciones de RNF-0006 con prueba propia | 6 de 6 |
| Requisitos no funcionales con al menos una prueba | 10 de 10 |
| Tipos de prueba utilizados | 16 de 20, con el motivo documentado de los cuatro restantes |

## Orden de ejecución por riesgo

Si el tiempo obliga a escalonar la ejecución, este es el orden que concentra antes los defectos más costosos.

| Prioridad | Módulos | Motivo |
| --- | --- | --- |
| 1 | 1 Ventas, 11 Lotes | Concentran el descuento de stock, el criterio FEFO y el vínculo entre venta y remesa. Un defecto aquí corrompe el inventario y arrastra a los módulos 4 y 7. |
| 2 | 4 Alertas de vencimiento, 7 Devoluciones | Operan sobre el estado de las remesas y sobre el stock. Dependen de que el módulo 11 sea correcto. |
| 3 | 3 Notas de venta, 9 Usuarios | Un defecto entrega al cliente un detalle equivocado en el primer caso y afecta a la seguridad en el segundo, pero no propaga corrupción al resto del modelo. |
| 4 | 2 Inventario, 8 Restricciones, 10 Proveedores | Catálogos maestros. Sus defectos se detectan pronto durante el uso normal. |
| 5 | 5 Métodos de pago, 6 Reportes, 12 Reabastecimiento, 13 Comparación de precios | Menor acoplamiento y menor consecuencia. Los reportes son de solo lectura sobre datos ya validados, y reabastecimiento y comparación de precios apoyan decisiones de compra sin alterar stock ni ventas. |

Las pruebas de los requisitos no funcionales se ejecutan al final, cuando el sistema está desplegado en el equipo objetivo, salvo las seis condiciones de RNF-0006, que deben verificarse antes de dar por aprobado cualquier módulo porque condicionan las precondiciones de las 44 operaciones.

## Pendientes

1. ~~**Datos de prueba.**~~ **Resuelto el 21/12/2026** (PEN-009): la carga inicial está en `database/002_datos_prueba.sql`, con medicamentos, remesas con vencimientos escalonados, proveedores, cuentas de ambos roles y ventas históricas.
2. ~~**Pruebas de la generación automática de alertas.**~~ **Resuelto el 13/10/2026:** RNF-0010 documenta los procesos programados y tiene tres pruebas propias.
3. **Criterio de aceptación de RNF-0002.** Se prueba por observación; conviene fijar con el cliente qué se considera aprobado, por ejemplo el tiempo máximo que una técnica sin entrenamiento debe tardar en completar una venta.
