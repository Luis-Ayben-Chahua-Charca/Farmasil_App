# Entrevista con la dueña

| Artefacto | Plantilla de entrevista con la dueña para cerrar los pendientes antes de la corrección de errores y las pruebas de usabilidad |
| --- | --- |
| Versión | 01.00 |
| Fecha | 20/12/2026 |
| Responsable | R1 (Leyni). Plantilla preparada por el Auditor a pedido del Arquitecto. |

## Historial de versiones

| Versión | Fecha | Cambio |
| --- | --- | --- |
| 01.00 | 20/12/2026 | Primera versión (issue #115). Reúne en un solo lugar las preguntas abiertas para la dueña, que hasta ahora estaban en la agenda de la sección 4 de `seguimiento/11-registro-pendientes.md`, junto con HAL-070, PEN-042 y la puesta en marcha (#121, #129, #130, #132). Incluye la hoja de observación de usabilidad (T-016, RNF-0002). |

## Para qué sirve

Ningún issue de S5 ni S6 pregunta a la dueña lo que falta antes de corregir errores y hacer la prueba de usabilidad. El #132 es la aceptación en S6, después de la puesta en producción, y el #131 registra lo que salga de ella. El #121 y el #129 necesitan datos de la farmacia, pero no preguntan. Esta plantilla reúne esas preguntas.

Cada pregunta trae lo que hace hoy la aplicación, copiado del comportamiento provisional de su `PEN` en [`seguimiento/11-registro-pendientes.md`](../../seguimiento/11-registro-pendientes.md). La dueña confirma lo que ya funciona o dice qué cambiar.

## A. Datos de la reunión

| Campo | Valor |
| --- | --- |
| Fecha |  |
| Lugar |  |
| Participantes |  |
| Versión de la aplicación mostrada | Commit o etiqueta: |
| Duración |  |
| Quién anota |  |
| Fuente (FUE) | En blanco hasta que se cierre PEN-007 (catálogo de fuentes). |

## B. Indicaciones para quien entrevista

1. **Pregunta mostrando la pantalla real.** Abre el módulo antes de leer la pregunta y señala lo que se está preguntando. Para PEN-006 no se muestran mockups, sino las pantallas reales (bloque C10).
2. **Anota la respuesta literal,** con sus palabras, aunque parezca obvia. Si duda, anota «no sabe» o «lo piensa».
3. **No prometas funciones.** Si pide algo nuevo, se anota como pedido, sin fecha ni compromiso.
4. **Nada se decide en la reunión.** Cada respuesta vuelve al registro (sección E). Lo que cambie una ESP, una DEC o un RNF lo decide el Arquitecto, y lo que amplíe el alcance, Leyni.
5. **No preguntes por personalizar el aspecto de la aplicación** (colores, tamaño de letra, temas). Si la dueña lo pide por su cuenta, anótalo en la columna «Respuesta» del bloque donde ocurra y en la hoja de observación (anexo D). Es la condición del #288.
6. **Sigue el orden del menú,** con la pantalla abierta. Si el tiempo no alcanza, prioriza C2, C5, C6, C11 y C12.

## C. Preguntas

Columnas de cada tabla:
- **Pregunta:** en palabras simples, para leerla tal cual.
- **Qué hace hoy la aplicación:** el provisional del `PEN` o la decisión vigente.
- **Origen:** `PEN`, `HAL`, `DEC` o issue.
- **Respuesta:** lo que dice la dueña.
- **Acción:** lo que se hace con la respuesta. Se completa después de la reunión (sección E).

### C1. Cómo trabaja hoy

Sirve para crear las cuentas y para preparar la prueba de usabilidad.

| N.º | Pregunta | Qué hace hoy la aplicación | Origen | Respuesta | Acción |
| --- | --- | --- | --- | --- | --- |
| C1.1 | ¿Cuántas ventas hacen en un día normal y en un día de mucho movimiento? | — | Prueba de usabilidad (T-016) |  |  |
| C1.2 | ¿Cuántas personas atienden? ¿En qué turnos? | — | #121, #130 |  |  |
| C1.3 | ¿Quién hace cada cosa: vender, recibir mercadería, ver reportes, hablar con los proveedores? | Hay dos roles, Administrador y Técnico, con los permisos de la matriz de permisos. | Matriz de permisos, #121 |  |  |

### C2. Ventas

| N.º | Pregunta | Qué hace hoy la aplicación | Origen | Respuesta | Acción |
| --- | --- | --- | --- | --- | --- |
| C2.1 | Cuando pulsa «Añadir» en un producto, ¿espera que se agregue una unidad a la venta, o solo que se elija el producto? | Solo elige el producto y prepara la remesa FEFO con cantidad 1; la línea se agrega con «Agregar producto», que es el único camino que valida. | PEN-031 |  |  |
| C2.2 | ¿Con qué código reconoce un producto al vender? ¿Usa o quiere usar un lector de código de barras? | El `id_producto` formateado (DEC-048). El lector de código de barras es una posible mejora posterior a la entrega, fuera del alcance actual (DEC-109). | PEN-032, DEC-109 |  |  |
| C2.3 | ¿Qué espera ver en «Indicaciones» y «Sugerencias»? | El área muestra las advertencias de restricción y los motivos de rechazo (`VEN-LBL-ADVERTENCIAS`); las sugerencias quedan fuera. | PEN-030 |  |  |
| C2.4 | Al elegir un producto, ¿qué datos quiere ver de él? | El panel de selección muestra nombre, acción terapéutica, precio y stock vendible, que ya existen; no hay ficha extendida. | PEN-028 |  |  |
| C2.5 | ¿Necesita un botón para cancelar la venta en curso, o botones − y + para cambiar la cantidad en la tabla? | Para corregir una cantidad se quita la línea y se vuelve a agregar. Salir de la pantalla descarta la venta en curso. El botón «Cancelar», los botones − y + y el contador «Total Items» quedaron fuera de alcance. | ESP-0001 v06.00 (C3), PEN-027, PEN-029, PEN-030 |  |  |
| C2.6 | Las condiciones de las restricciones (embarazo, alergias, etc.), ¿son siempre las mismas, de una lista? ¿Los medicamentos con receta o solo para mayores de edad se registran como restricción? | Texto libre. Las recetas y la mayoría de edad se registran como restricción, con la condición en texto libre (P-13). | PEN-025 |  |  |
| C2.7 | **Validar en pantalla:** al agregar Amoxicilina aparece un aviso con la condición y el motivo, y la venta sigue solo si confirma que el cliente no tiene esa condición. En «Ventas registradas» se ve «Vendido por». ¿Es lo que pidió? | Lo decidió DEC-131 a partir de su respuesta a PEN-040. Mostrar solo si el issue de HAL-067 ya está fusionado; si no, anotar «no se pudo mostrar». | DEC-131, HAL-067 |  |  |
| C2.8 | **Validar en pantalla:** al entrar a «Ventas registradas» se ven las ventas del día sin pulsar «Consultar». ¿Le sirve así? | Lo decidió DEC-128. Mostrar solo si el issue de HAL-068 ya está fusionado. | DEC-128, HAL-068 |  |  |

### C3. Inventario y remesas

| N.º | Pregunta | Qué hace hoy la aplicación | Origen | Respuesta | Acción |
| --- | --- | --- | --- | --- | --- |
| C3.1 | En Inventario, ¿quiere ver todo lo que hay en el local, o solo lo que se puede vender? ¿Cuál de los dos debe avisar que hay que reponer? | Inventario muestra el stock físico y el reabastecimiento usa el vendible (DEC-040). | PEN-024 |  |  |
| C3.2 | ¿Le puede llegar el mismo número de lote de un medicamento en varias entregas o de varios proveedores? | Una fila por par (producto, número de lote), como hoy. | PEN-026 |  |  |
| C3.3 | Si se da de baja una remesa y después se corrige su cantidad, ¿puede volver a venderse? | Sin cambios, puede volver. | PEN-022 |  |  |
| C3.4 | Cuando habla de «Ubicación», ¿se refiere al estante del producto o al de cada remesa? ¿Quién la anotaría? | Fuera de alcance, sin columna nueva. | PEN-029 |  |  |
| C3.5 | ¿Necesita ver los productos en 3D en Ventas o Inventario? | Fuera de alcance (C3 de DEC-042). | PEN-027 |  |  |

### C4. Alertas y retiros

| N.º | Pregunta | Qué hace hoy la aplicación | Origen | Respuesta | Acción |
| --- | --- | --- | --- | --- | --- |
| C4.1 | ¿Le basta con que el aviso de remesas por vencer se revise una vez al día, al abrir el sistema? | La evaluación de vencimientos es diaria, fijada por el equipo en RNF-0010. | PEN-005 |  |  |
| C4.2 | ¿Con cuánta anticipación quiere el aviso de que una remesa va a vencer? ¿Quiere poder cambiarla ella misma? | El umbral es fijo, de 2 meses. `TBL_ALERTAS_VENCIMIENTO` no tiene ninguna operación que la administre, y hay una sola regla activa (DEC-032). | PEN-011 |  |  |
| C4.3 | ¿Una remesa puede tener varios motivos de retiro a la vez, por ejemplo un defecto y una alerta de DIGEMID? | Sí; la remesa se libera cuando no queda ningún retiro (ESP-0016 v04.00, DEC-034). | PEN-020 |  |  |
| C4.4 | Cuando una remesa vuelve a la venta, ¿quiere conservar el registro del retiro como historial? | Se mantiene el borrado físico (ESP-0016). | PEN-021 |  |  |

### C5. Reabastecimiento, proveedores y cotizaciones

| N.º | Pregunta | Qué hace hoy la aplicación | Origen | Respuesta | Acción |
| --- | --- | --- | --- | --- | --- |
| C5.1 | En la lista de lo que hay que reponer, ¿le bastan dos prioridades, Normal y Urgente, o necesita tres? ¿La cantidad a pedir la decide usted o la calcula el sistema? ¿Quiere armar la lista a mano? | Prioridad 'Normal' y 'Urgente'; la «cantidad sugerida» se muestra solo como dato calculado, `MAX(stock_minimo − stock vendible, 0)`, y no se guarda; la generación es solo automática (RNF-0010). | PEN-033 |  |  |
| C5.2 | Si un medicamento se quedó sin nada para vender, ¿debe entrar a la lista como Urgente? | La generación automática asigna siempre 'Normal' (RNF-0010, proceso 2). | HAL-070 |  |  |
| C5.3 | ¿Un proveedor le puede dar dos precios distintos para el mismo medicamento el mismo día? | Gana la cotización de mayor `id_cotizacion` (ESP-0050 v02.00, DEC-039). | PEN-023 |  |  |
| C5.4 | ¿Necesita anotar cuántos días tarda cada proveedor en entregar? | Fuera de alcance. | PEN-034 |  |  |
| C5.5 | **Mostrar el CSV exportado.** ¿Qué medicamentos deben ir en el archivo de cada proveedor, y con qué columnas? | Los ítems de la lista de reabastecimiento para los que se eligió a ese proveedor, con medicamento, cantidad sugerida y precio cotizado, separados por punto y coma (decidió Leyni en el #117). Con los datos de prueba actuales el archivo sale vacío (HAL-069): mostrarlo con datos reales o después del issue de HAL-069. | PEN-002 |  |  |

### C6. Reportes

| N.º | Pregunta | Qué hace hoy la aplicación | Origen | Respuesta | Acción |
| --- | --- | --- | --- | --- | --- |
| C6.1 | **Mostrar el resumen y el PDF.** ¿Le sirven estos reportes así? | Lo que describe DEC-124 (decidió Leyni en el #118): el resumen de ventas de un período y de un medicamento opcional, con cantidad de ventas, unidades, total vendido, un gráfico por día o mes, uno por personal y los medicamentos vendidos. Se exporta a PDF. | PEN-001, DEC-124 |  |  |
| C6.2 | ¿Quiere que Reportes muestre lo vendido en el mes junto al límite de su categoría del Nuevo RUS (S/ 5,000) y le avise cuando se acerque? | No se muestra. Ojo: FARMASIL solo cuenta lo registrado en él, y el límite del Nuevo RUS también aplica a las compras (por confirmar con SUNAT o con un contador). | PEN-042 |  |  |

### C7. Comprobantes

| N.º | Pregunta | Qué hace hoy la aplicación | Origen | Respuesta | Acción |
| --- | --- | --- | --- | --- | --- |
| C7.1 | ¿Quiere imprimir desde FARMASIL el comprobante para el cliente, con la impresora POS? | DOC solo registra comprobantes emitidos fuera de FARMASIL y no imprime nada para el cliente (DEC-090). Antes de especificarlo hay que confirmar con SUNAT si ese ticket vale en el Nuevo RUS (máquina registradora declarada). No prometer. | PEN-041 |  |  |
| C7.2 | **Validar en pantalla:** el botón dice «Confirmar registro», porque FARMASIL anota la boleta que ya emitió, no la emite. ¿Se entiende así? | Lo decidió DEC-130. Mostrar solo si el issue de HAL-072 ya está fusionado. | DEC-130, HAL-072 |  |  |

### C8. Métodos de pago

| N.º | Pregunta | Qué hace hoy la aplicación | Origen | Respuesta | Acción |
| --- | --- | --- | --- | --- | --- |
| C8.1 | ¿Quiere una descripción y un ícono por método de pago, y una vista previa? | No forman parte del alcance aprobado: ni las especificaciones ni el modelo de datos los respaldan, y no se agregan columnas ni requisitos. | PEN-036 |  |  |

### C9. Alcance

Se anota como versión posterior, salvo que la dueña lo pida para la entrega. En ese caso lo decide Leyni.

| N.º | Pregunta | Qué hace hoy la aplicación | Origen | Respuesta | Acción |
| --- | --- | --- | --- | --- | --- |
| C9.1 | ¿Sigue necesitando registrar a los clientes y su historial de compras? | No hay registro de clientes. | PEN-010 |  |  |
| C9.2 | ¿Necesita distinguir genérico y comercial, o el precio por unidad y por caja? ¿Por qué categoría quiere filtrar los productos? | El filtro usa `accion_terapeutica`, que es texto existente (P-07). | PEN-010 |  |  |

### C10. Pantallas

| N.º | Pregunta | Qué hace hoy la aplicación | Origen | Respuesta | Acción |
| --- | --- | --- | --- | --- | --- |
| C10.1 | **Recorrer las pantallas reales** de Usuarios, Proveedores, Lotes, Reabastecimiento y Cotizaciones. ¿Las aprueba como están? Anotar cada cambio que pida. | Esos mockups nunca se pasaron a limpio; las pantallas siguen las especificaciones. Si las aprueba, se consulta al Arquitecto para cerrar PEN-006 con una DEC: las ESP y la aplicación prevalecen (DEC-054). | PEN-006 |  |  |
| C10.2 | **Mostrar el inicio de sesión.** ¿Quiere cambiar algo? | Una pantalla mínima sin mockup aprobado: usuario, contraseña, botón «Iniciar sesión» y, en el menú, «Cerrar sesión». | DEC-080 |  |  |
| C10.3 | **Aviso, sin pregunta:** en Usuarios, Proveedores, Inventario, Lotes, Métodos de pago, Restricciones y Alertas se quitaron las tarjetas que repetían la tabla, y hay un botón «Limpiar». | Ventas, Comprobantes y Devoluciones conservan sus tarjetas (DEC-096, DEC-097). No requiere respuesta; si pide volver a verlas, se registra como cambio. | DEC-096 |  |  |

### C11. Puesta en marcha

| N.º | Pregunta | Qué hace hoy la aplicación | Origen | Respuesta | Acción |
| --- | --- | --- | --- | --- | --- |
| C11.1 | ¿Qué computadora usarán? Anotar la versión de Windows, la memoria, el disco libre, la conexión a internet y el modelo de la impresora POS. | El instalador es autocontenido para Windows de 64 bits (#124). | #129, #124 |  |  |
| C11.2 | ¿Cada persona entra a Windows con su propia cuenta, o todos usan la misma? | La aplicación se conecta a SQL Server con la cuenta de Windows de quien la ejecuta (`Integrated Security=true`), sin usuario ni contraseña en el repositorio. | PEN-035 |  |  |
| C11.3 | ¿Qué cuentas hay que crear en FARMASIL, para quién y con qué rol? | Roles Administrador y Técnico. | #121 |  |  |
| C11.4 | **Mostrar la plantilla de datos reales.** ¿Quién la llena y para cuándo? | Los datos se cargan una sola vez desde la plantilla de Excel que llena la dueña: proveedores, medicamentos, remesas y métodos de pago (DEC-115). | DEC-115, #121 |  |  |
| C11.5 | ¿Dónde se guardará la copia de seguridad (USB, disco externo o nube)? ¿Cada cuánto y quién la hará? | — | #121, #129 |  |  |
| C11.6 | ¿Qué fechas le acomodan para la capacitación y para la prueba de aceptación? | — | #130, #132 |  |  |

### C12. Facilidad de uso

| N.º | Pregunta | Qué hace hoy la aplicación | Origen | Respuesta | Acción |
| --- | --- | --- | --- | --- | --- |
| C12.1 | Si una técnica nueva usa el sistema sin capacitación, ¿en cuánto tiempo y con cuántas ayudas daría por bueno que registre una venta y consulte el stock? | No hay un umbral medible: RNF-0002 y T-016 piden completar una venta y una consulta de stock sin asistencia. | PEN-004, RNF-0002, T-016 |  |  |
| C12.2 | ¿Quién hará la prueba (una técnica que no haya usado FARMASIL) y cuándo? | — | T-016 |  |  |

## D. Anexo: hoja de observación de usabilidad

Va aparte de la entrevista, en otra sesión con una técnica que no haya usado FARMASIL (T-016, RNF-0002). Quien observa no ayuda salvo que la técnica lo pida, y cada pedido cuenta como ayuda. El umbral para aprobar es la respuesta a C12.1.

| Campo | Valor |
| --- | --- |
| Fecha |  |
| Persona observada (rol) |  |
| Quién observa |  |
| Versión de la aplicación | Commit o etiqueta: |
| Umbral acordado (C12.1) |  |

| Tarea | Completó sin ayuda (sí/no) | Tiempo | Ayudas (cuántas y cuáles) | Dudas | Comentarios espontáneos |
| --- | --- | --- | --- | --- | --- |
| U1. Registrar una venta de dos medicamentos y cobrarla en efectivo |  |  |  |  |  |
| U2. Consultar el stock de un medicamento |  |  |  |  |  |

En «Comentarios espontáneos» se anota también si la persona pide cambiar el aspecto (colores, letra), sin preguntárselo (#288).

## E. Después de la reunión

1. Cada respuesta pasa a la fila de su `PEN` en `seguimiento/11-registro-pendientes.md` como *Respondido*, con la fecha y sus palabras.
2. Lo que cambie una ESP, una DEC o un RNF se consulta al Arquitecto, que asigna la DEC. HAL-070 y PEN-006 siempre pasan por él.
3. Un pedido nuevo es alcance: lo decide Leyni antes de que se registre como `PEN` o issue.
4. Un defecto que se vea al mostrar las pantallas se registra como `HAL` en `seguimiento/15-hallazgos-de-uso.md`.
5. La columna «Acción» de esta plantilla se completa con el código que recibe cada respuesta (`PEN`, `DEC`, `HAL` o issue).
