# Guion de la prueba de aceptación

| Artefacto | Guion por módulo para que la dueña acepte FARMASIL (T-005) |
| --- | --- |
| Versión | 01.03 |
| Fecha | 29/12/2026 |
| Responsable | R8 — Calidad y entrega (Leyni). Preparado por el Codificador alto. |

## Historial de versiones

| Versión | Fecha | Cambio |
| --- | --- | --- |
| 01.00 | 24/12/2026 | Primera versión (issue #132). Los pasos y las cifras se ensayaron en la aplicación con los datos de prueba. |
| 01.01 | 24/12/2026 | Issue #288: paso de Configuración y nombre «Mi Reumed» (DEC-147). |
| 01.02 | 25/12/2026 | Issue #336: Configuración se abre con el engranaje, al pie del menú (DEC-149). |
| 01.03 | 29/12/2026 | Issue #338: nombre «:RE umed» (DEC-150). |

## Cómo se usa

- La dueña maneja el ratón; quien conduce lee el paso y anota. Dura cerca de una hora y media.
- Se hace con **datos de prueba**, sobre una base recién creada el mismo día. Las cifras de «Debe pasar» suponen que se siguen todos los pasos en orden y sin otras operaciones.
- En **Resultado** se escribe «Sí» o «No». Un «No» se explica en la sección 4, con las palabras de la dueña. No se corrige nada durante la prueba.
- Si pide algo nuevo, se anota como pedido y no cuenta como «No».

## 1. Preparación

- [ ] La versión instalada es: ____________ (`C:\Program Files\FARMASIL\version.txt`).
- [ ] La base se creó hoy con `2-Crear-base-de-prueba.cmd`.
- [ ] Entran `admin_prueba` y `tecnico_prueba`. La contraseña está al inicio de `database\002_datos_prueba.sql`.
- [ ] El equipo abre archivos PDF y CSV.

## 2. Con la cuenta del Técnico

| N.º | Módulo | Qué hacer | Debe pasar | Resultado |
| --- | --- | --- | --- | --- |
| 1 | Inicio de sesión | Entrar como `tecnico_prueba` con una contraseña equivocada y después con la correcta. | Primero, «Usuario o contraseña incorrectos.». Después se abre **Ventas**. |  |
| 2 | Menú | Pasar el cursor por los módulos que se ven apagados y por el engranaje de abajo. | Reportes, Usuarios, Proveedores, Devoluciones, Reabastecimiento, Cotizaciones y Configuración (el engranaje) están deshabilitados, y dicen por qué. |  |
| 3 | Ventas | Elegir Paracetamol, escribir 500 en **Cantidad** y pulsar **Agregar producto**. | No se agrega: supera el stock de la remesa (20 unidades). |  |
| 4 | Ventas | Agregar un blíster de Paracetamol y una unidad de Loratadina. Elegir Yape y registrar. | El total es S/ 23.00 y aparece «Venta registrada correctamente». |  |
| 5 | Ventas | Añadir Amoxicilina y agregarla. En el aviso, cancelar. Agregarla otra vez y confirmar. | Al cancelar no se agrega; al confirmar, sí. |  |
| 6 | Ventas | Pasar a otro módulo sin registrar y volver. Abrir **Ventas registradas**. | La Amoxicilina ya no está. La venta de S/ 23.00 aparece con quién la hizo y con Yape. |  |
| 7 | Notas de venta | Seleccionar esa venta, ver la **Vista previa**, generar la nota y descargarla. | La nota es NV-000003. El PDF muestra el detalle y dice que no es comprobante de pago. |  |
| 8 | Lotes | Escribir `7750000000011` en **Código de barras** y pulsar Enter. Completar: lote `ACEPTA-1`, vencimiento dentro de un año, 100 unidades, pagado 120 y 100 unidades compradas. Crear la remesa. | El código propone Paracetamol de Marca Andina a S/ 3.00. La remesa queda «Disponible». |  |
| 9 | Lotes | Registrar otra vez el mismo lote, con el mismo vencimiento y 20 unidades. | Pregunta si se suman. Al confirmar, la remesa queda con 120. |  |
| 10 | Alertas de vencimiento | Elegir la remesa IBU-002, marcar **Lote defectuoso** y registrar la alerta. Volver a **Ventas**. | El Ibuprofeno ya no se ofrece. |  |

## 3. Con la cuenta del Administrador

| N.º | Módulo | Qué hacer | Debe pasar | Resultado |
| --- | --- | --- | --- | --- |
| 11 | Ventas | En **Ventas registradas**, intentar actualizar la venta de S/ 23.00. | No deja: primero hay que anular la nota. |  |
| 12 | Notas de venta | Consultar, seleccionar NV-000003 y anularla. | La nota se conserva como «Anulado». |  |
| 13 | Ventas | Actualizar la venta: quitar la Loratadina y guardar. Consultar la Loratadina en **Inventario**. | La venta queda en S/ 20.00 y el stock de Loratadina vuelve a 3. |  |
| 14 | Alertas de vencimiento | Filtrar por «Retirados», seleccionar IBU-002 y cerrar la alerta. | El Ibuprofeno vuelve a **Ventas**. |  |
| 15 | Inventario | Crear la acción terapéutica «Vitamina». Crear «Vitamina C 500 mg tableta» con esa acción y stock mínimo 10. | Aparece en la tabla con stock 0. |  |
| 16 | Lotes | Dar de baja ACEPTA-1 con motivo «Vencimiento» y abrir su **Historial**. | Queda «Agotado». El historial tiene +100, +20 y −120, con la cuenta que hizo cada uno. |  |
| 17 | Proveedores | Crear uno con el RUC 20100070970. Después, con 20999999991. | El primero se rechaza porque ya existe; el segundo se registra. |  |
| 18 | Métodos de pago | Crear «Plin» y mirar los métodos en **Ventas**. Después darlo de baja. | Se ofrece en Ventas al crearlo y deja de ofrecerse al darlo de baja. |  |
| 19 | Restricciones de venta | Crear una «Bloqueante» para Loratadina: «Menor de 2 años». Agregar Loratadina en **Ventas**. | Aparece el aviso con esa condición. |  |
| 20 | Usuarios | Crear una cuenta de Técnico, entrar con ella y salir. Volver como Administrador y darla de baja. | La cuenta entra; después de la baja, ya no puede. |  |
| 21 | Reabastecimiento | Mirar la lista y agregar la Vitamina C a mano. | Diclofenaco y Omeprazol están como «Urgente», porque no queda nada para vender. La Vitamina C se agrega. |  |
| 22 | Cotizaciones | Mirar la comparativa. Elegir «Laboratorios del Pacifico SAC» para Omeprazol y Diclofenaco, y también en **Archivo para**. Exportar en PDF y en CSV. | El precio más bajo está en verde. Los dos archivos se abren y tienen los dos medicamentos, con cantidad y precio. |  |
| 23 | Devoluciones a proveedores | Crear una orden para «Laboratorios del Pacifico SAC» con 2 unidades de AMO-PROX-001. Mirar el stock de Amoxicilina. Después, completar la orden y mirarlo otra vez. | El stock sigue en 12 mientras está pendiente y baja a 10 al completarla. |  |
| 24 | Reportes de ventas | Elegir el período «Hoy» y exportar el PDF. | Una venta, 10 unidades y S/ 20.00. El PDF dice lo mismo. |  |
| 25 | Configuración | Pulsar el engranaje, al pie del menú. Elegir «Turquesa», marcar **Modo oscuro** y guardar. Abrir **Ventas** y volver a Configuración. | Los colores cambian al momento y todo se lee. |  |
| 26 | Todos | Cerrar :RE umed, reiniciar el equipo y entrar otra vez. Pulsar **Restablecer** en Configuración. | La venta, la orden y los registros de hoy siguen ahí, con el estilo elegido. Al restablecer, vuelve el violeta claro. |  |

## 4. Observaciones

| Paso | Qué pasó o qué pide, con sus palabras | ¿Impide usar el sistema? | Issue |
| --- | --- | --- | --- |
|  |  |  |  |
|  |  |  |  |
|  |  |  |  |

La columna «Issue» se completa después, con el #131.

## 5. Resultado

- [ ] **Aceptado.** Todos los pasos dieron «Sí».
- [ ] **Aceptado con observaciones.** Ninguna impide usar el sistema; se corrigen en los issues anotados.
- [ ] **No aceptado.** Hay al menos una que impide usarlo. Se corrige y se repiten esos pasos.

| | Nombre | Firma | Fecha |
| --- | --- | --- | --- |
| Dueña |  |  |  |
| Conduce la prueba |  |  |  |

La hoja firmada no se sube al repositorio, porque lleva datos personales. En el issue #132 se anota solo el resultado, la versión y la fecha.
