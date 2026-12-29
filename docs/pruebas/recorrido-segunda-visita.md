# Recorrido de la segunda visita a la farmacia (30/12/2026)

| Artefacto | Hoja para actualizar FARMASIL, hacer la prueba de usabilidad, mostrar lo que cambió y cerrar las preguntas abiertas |
| --- | --- |
| Versión | 01.03 |
| Fecha | 29/12/2026 |
| Responsable | R1 (Leyni). Preparado por el Codificador alto. |

## Historial de versiones

| Versión | Fecha | Cambio |
| --- | --- | --- |
| 01.00 | 24/12/2026 | Primera versión (issue #306), ensayada con los datos de prueba de la 0.10.0. |
| 01.01 | 24/12/2026 | Issue #288: se lleva la 0.11.0, con el nombre «Mi Reumed», el logo y Configuración (DEC-147). Cambian las preguntas del nombre y de los colores. |
| 01.02 | 25/12/2026 | Issue #336: Configuración se abre con el engranaje, al pie del menú (DEC-149). |
| 01.03 | 29/12/2026 | Issue #338: nombre «:RE umed», logo e icono nuevos, y la pregunta del logo los incluye (DEC-150). |

El [recorrido de la primera visita](recorrido-visita.md) describe las pantallas de la 0.9.1: Ventas, Lotes, comprobantes y Cotizaciones ya cambiaron. Para esta visita vale esta hoja.

## 1. Qué llevar

- La carpeta `FARMASIL-0.11.0`, descomprimida en el USB. Lleva también la 0.10.0, por si la nueva falla. SQL Server ya está instalado en la laptop.
- Esta hoja y el anexo D de la [entrevista](entrevista-duena.md), la hoja de observación.
- Un reloj o el celular para medir el tiempo.

## 2. Actualizar la laptop (antes de que lleguen las usuarias)

Hazlo el mismo día: las fechas de vencimiento de los datos de prueba se calculan con el día en que se crea la base.

1. Pregunta si alguien anotó en FARMASIL algo que quiera conservar. Lo registrado desde la primera visita **se borra**.
2. Cierra FARMASIL en todas las cuentas de Windows.
3. Doble clic en `2-Crear-base-de-prueba.cmd`, escribe `CREAR` y luego las cuentas de Windows que usarán FARMASIL.
4. Doble clic en `3-Instalar-aplicacion.cmd`.
5. Comprueba que `C:\Program Files\FARMASIL\version.txt` diga 0.11.0 y que el acceso directo se llame «RE umed» y muestre su icono.
6. Inicia sesión con `admin_prueba` y con `tecnico_prueba`. La contraseña está al inicio de `database\002_datos_prueba.sql`.

No registres ninguna venta todavía: la prueba de la sección 3 cuenta con el stock inicial. Si la 0.11.0 no funciona, repite los pasos 3 a 5 con la 0.10.0; si tampoco, usa tu laptop.

## 3. Prueba de usabilidad (T-016, RNF-0002)

La hace una técnica que **no haya usado FARMASIL**. La 0.9.1 quedó en la farmacia desde el 22/12, así que pregúntaselo primero y anótalo. No debe ver esta hoja.

**Antes de empezar,** acuerda con la dueña cuánto tiempo y cuántas ayudas daría por buenos (PEN-004, pregunta C12.1). En la primera visita no hubo una medida concreta, y sin ella la prueba no se puede dar por aprobada ni rechazada.

Entra con `tecnico_prueba`, deja abierta **Ventas** y lee cada tarea tal cual. No señales la pantalla. Cada ayuda que pida cuenta.

| Tarea | Qué le dices | Está bien si |
| --- | --- | --- |
| U1 | «Un cliente quiere dos pastillas de paracetamol y una de loratadina. Paga en efectivo.» | Aparece «Venta registrada correctamente» y el total fue **S/ 8.00**. |
| U2 | «¿Cuántas loratadinas quedan?» | Responde **2**. |

Anota los resultados en el anexo D. Si pide cambiar colores o letra, anótalo con sus palabras.

## 4. Mostrar lo que cambió

Con la dueña y con `admin_prueba`. Son los cambios que salieron de la primera visita. Deja que ella use el ratón.

| Paso | Qué hacer | Qué se ve |
| --- | --- | --- |
| 4.1 | En **Ventas**, busca Paracetamol, pulsa **Añadir** y abre **Presentación**. | Se vende por unidad (S/ 2.50), blíster de 10 (S/ 20.00) o caja de 100 (S/ 180.00). |
| 4.2 | Elige el blíster, pulsa **Agregar producto** y luego agrega una Amoxicilina. | El aviso de alergia a las penicilinas, que se confirma una sola vez por venta. |
| 4.3 | Señala **Quitar uno** y **Quitar producto**. No registres la venta. | Se corrige una cantidad sin quitar la línea completa. Al pasar a otro módulo, la venta sin registrar se descarta. |
| 4.4 | Abre la pestaña **Ventas registradas**. | La venta de la prueba, con quién la hizo y el **Método de pago**. |
| 4.5 | En **Notas de venta**, pulsa **Seleccionar** en la venta de hoy, **Vista previa** y **Generar nota**. Después, **Descargar PDF**. | El detalle de la compra para el cliente, con el aviso de que no es comprobante de pago. |
| 4.6 | En **Lotes**, escribe `7750000000011` en **Código de barras** y pulsa Enter. | La ficha propone el medicamento, el tipo, la marca, el proveedor y el precio. |
| 4.7 | Completa: lote `PRUEBA-30`, vencimiento dentro de un año, 100 unidades, pagado 120 y 100 unidades compradas. Pulsa **Crear remesa** y busca Paracetamol. | El costo sale solo. La remesa nueva deja S/ 1.80 por unidad y lleva la etiqueta **Mayor ganancia**; PAR-001 deja S/ 1.10. |
| 4.8 | Con esa remesa elegida, abre **Historial**. | Cada entrada y salida, con la fecha y quién la hizo. |
| 4.9 | En **Inventario**, mira la columna **Acciones terapéuticas** y abre la pestaña del mismo nombre. | Un medicamento puede tener varias, y ella puede crear las suyas. |
| 4.10 | En **Reabastecimiento**, mira Diclofenaco. | Está como **Urgente** porque no queda nada para vender. |
| 4.11 | En **Cotizaciones**, elige un proveedor en **Proveedor elegido**, deja **Todos** en «Archivo para» y pulsa **Exportar PDF**. | El pedido en PDF. También sigue en CSV. |
| 4.12 | En **Reportes de ventas**, marca `tecnico_prueba` encima del gráfico. | Su línea de ventas junto a la del total. |
| 4.13 | Muestra el icono del escritorio, el inicio de sesión y el menú. | El nombre «:RE umed», su icono y su logo en el menú. El inicio de sesión conserva el logo «botica reumed». |
| 4.14 | En **Configuración** (el engranaje, al pie del menú), deja que ella elija un estilo, pruebe el **Modo oscuro** y pulse **Guardar cambios**. | Los colores cambian al momento, para todas las cuentas. **Restablecer** vuelve al violeta claro. |

Entra después con `tecnico_prueba`: ahora registra y actualiza remesas, pero no las da de baja ni ve el historial.

## 5. Preguntas que siguen abiertas

| Pregunta | Origen | Respuesta |
| --- | --- | --- |
| ¿Cada cuánto se guarda la copia de seguridad, quiere poder cambiarlo ella, dónde se guarda y quién se lleva una copia fuera del equipo? **Sin esta respuesta no se pueden cargar los datos reales.** | PEN-046, C11.5 |  |
| ¿Quiere que el sistema arme de nuevo toda la lista de lo que falta cuando ella lo pida, o le basta con la automática y con agregar uno a uno? | PEN-033 |  |
| ¿Le parecen bien el nombre «:RE umed», su logo y su icono? ¿Tiene el logo original de la botica en un archivo? | PEN-045 |  |
| ¿El nombre «Reumed» debe salir en los documentos que se dan al cliente? | PEN-045 |  |
| ¿Con qué estilo se queda? | #288 |  |
| ¿Hay ya un equipo definitivo? Anotar la versión de Windows y el estado del Control inteligente de aplicaciones. | PEN-043, #129 |  |
| ¿Qué fechas le acomodan para la capacitación y la aceptación? | C11.6, #130, #132 |  |

## 6. El Excel

Si ya está lleno, revísalo con ella antes de irte:

- las hojas Proveedores, Medicamentos, Remesas y Métodos de pago tienen datos;
- los proveedores y los medicamentos se llaman igual en todas las hojas;
- cada remesa tiene número de lote, fecha de vencimiento y precio por unidad;
- la plantilla es la del 23/12: la de la primera visita no tiene el precio por blíster y por caja, el costo ni el código de barras.

El Excel lleno no se sube al repositorio. Se valida con `cargar_datos.ps1 -SoloValidar`, que no carga nada.

## Al terminar

1. Recuérdale que siguen siendo datos inventados y que no debe usarlo para ventas reales.
2. Cada respuesta pasa a su `PEN` en [`11-registro-pendientes.md`](../../seguimiento/11-registro-pendientes.md); cada fallo que se vea, a [`15-hallazgos-de-uso.md`](../../seguimiento/15-hallazgos-de-uso.md).
