# Guía exploratoria S3 del núcleo

Versión: 1.00  
Fecha: 28/11/2026  
Issue: #103  

Esta guía documenta el estado observado de las sesiones exploratorias de LOT, RES, DEV, ALV y DOC. Las capturas existentes se identifican por su contenido real; los nombres planificados no convierten un archivo ni un mockup en evidencia de una función implementada.

Las imágenes manuales se guardan en `docs/pruebas/evidencias-pdf/Capturas S3/`. No se incluyen contraseñas ni datos sensibles.

## Estado de disponibilidad

En el código remoto de `main` están disponibles las pantallas y controles de LOT, RES, ALV y DOC. DEV no está disponible en `main`: el issue #105 continúa en revisión mediante el PR #206 y no se encontró una vista ni una ruta de menú DEV fusionadas.

No se ejecutó la aplicación ni se recrearon bases de datos durante la preparación de esta guía.

## LOT

| Evidencia | Nombre planificado | Estado real disponible | Observación |
| --- | --- | --- | --- |
| 1 | `S3-LOT-01-consulta-remesas.png` | Pendiente | El archivo con ese nombre en `Capturas S3/` muestra la pantalla ALV, no la pantalla «Lotes». No se enlaza como evidencia de LOT. |
| 2 | `S3-LOT-02-registro-remesa.png` | Pendiente | El archivo con ese nombre muestra la pantalla de Inventario y no el registro ni el listado de remesas. No se enlaza como evidencia de LOT. |

**No declarar probado:** consulta ESP-0042, registro ESP-0041, duplicados, FEFO, actualización de existencias y bajas de remesas requieren observación en la pantalla «Lotes» y anotaciones de sesión.

## RES

| Evidencia | Nombre planificado | Estado real disponible | Observación |
| --- | --- | --- | --- |
| 1 | `S3-RES-01-consulta-restricciones.png` | Pendiente | El archivo con ese nombre muestra la pantalla «Venta», no la pantalla «Restricciones de venta». No se enlaza como evidencia de RES. |
| 2 | `S3-RES-02-desactivar-restriccion.png` | Pendiente; hallazgo de exploración | El archivo con ese nombre muestra la pantalla «Venta», no una desactivación realizada. Raúl informó que no encontró la opción para desactivar restricciones. El código actual de la pantalla sí declara `RES-BTN-ELIMINAR-RESTRICCION` con el texto «Desactivar», pero esta declaración no sustituye la comprobación manual y no se presenta la operación como completada. |

**No declarar probado:** consulta ESP-0030, creación ESP-0029, actualización ESP-0031 y desactivación ESP-0032.

## DEV

| Evidencia | Nombre planificado | Estado real disponible | Observación |
| --- | --- | --- | --- |
| 1 | `S3-DEV-01-consulta-ordenes.png` | Pendiente; módulo no disponible | DEV no está fusionado en `main` y no existe una pantalla ni una ruta de menú en el estado disponible. |
| 2 | `S3-DEV-02-completar-orden.png` | Pendiente; módulo no disponible | No hay una versión probada de DEV disponible. No se usarán mockups ni implementaciones simuladas como evidencia. |

**No declarar probado:** registro, consulta, actualización, completado y eliminación de órdenes ESP-0025 a ESP-0028.

## ALV

| Evidencia | Nombre planificado | Estado real disponible | Observación |
| --- | --- | --- | --- |
| 1 | `S3-ALV-01-consulta-alertas.png` | Evidencia disponible | [Consulta de alertas](evidencias-pdf/Capturas%20S3/S3-ALV-01-consulta-alertas.png) muestra la pantalla «ALV — Alertas de vencimiento» con filtros, lotes en riesgo, conteo y tabla. Ilustra consulta ESP-0013. |
| 2 | `S3-ALV-02-registrar-alerta.png` | Evidencia disponible | [Registro de alerta](evidencias-pdf/Capturas%20S3/S3-ALV-02-registrar-alerta.png) muestra la pantalla con un modal de confirmación después de ejecutar el registro. La imagen permite revisar el resultado visible, pero no acredita por sí sola el resto de escenarios de ALV. |

**No declarar probado:** límites del proceso diario, exclusión de remesas, modificación, eliminación, permisos y actualización de `fecha_ultima_verif`.

## DOC

| Evidencia | Nombre planificado | Estado real disponible | Observación |
| --- | --- | --- | --- |
| 1 | `S3-DOC-01-consulta-comprobantes.png` | Evidencia disponible | [Consulta de comprobantes](evidencias-pdf/Capturas%20S3/S3-DOC-01-consulta-comprobantes.png) muestra la pantalla «Documentación tributaria», filtros de comprobantes y el área de resultados sin una venta seleccionada. Ilustra consulta ESP-0010. |
| 2 | `S3-DOC-02-previsualizar-comprobante.png` | Pendiente; falta requisito previo | El archivo disponible muestra el formulario de registro sin una venta pendiente seleccionada. Para previsualizar el comprobante debe existir primero una venta registrada y disponible; esta evidencia no demuestra que una venta se haya registrado ni que la previsualización contuviera su detalle. |

**No declarar probado:** emisión confirmada, actualización, anulación, generación/descarga PDF, duplicados y actualización de resultados.

## Anotaciones requeridas en la sesión

- LOT: resultado de filtros, campos de solo lectura, permisos, duplicados, FEFO, baja con referencias y corrección de existencias.
- RES: opción de desactivación encontrada o no encontrada, restricciones activas/inactivas, tipos informativo/bloqueante y comportamiento desde Ventas.
- DEV: disponibilidad de la versión probada, stock suficiente e insuficiente, órdenes con varias remesas, cancelación/eliminación y conservación de stock.
- ALV: vencimientos en el límite, remesas excluidas, modificación/eliminación y proceso diario.
- DOC: venta registrada previa, cancelación/confirmación, comprobante emitido, actualización, anulación, PDF y permisos.
