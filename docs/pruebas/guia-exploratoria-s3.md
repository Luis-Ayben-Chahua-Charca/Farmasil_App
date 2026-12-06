# Guía exploratoria S3 del núcleo

| Artefacto | Guía exploratoria S3 del núcleo (LOT, RES, DEV, ALV y DOC) |
| --- | --- |
| Versión | 01.01 |
| Fecha | 05/12/2026 |
| Responsable | R4 — Pruebas exploratorias y documentación de usuario |
| Issue | #103 |

## Historial de versiones

| Versión | Fecha | Cambio |
| --- | --- | --- |
| 01.00 | 28/11/2026 | Primera versión (Raúl): estado de las capturas de LOT, RES, DEV, ALV y DOC frente a lo que deben mostrar. |
| 01.01 | 05/12/2026 | Revisión del PR #207 (cierra el #103): DEV ya está en `main` (#206); los hallazgos de estas pantallas están en la auditoría del #210 (`seguimiento/17-auditoria-pantallas.md`, HAL-036 a HAL-055) y en la prueba manual de Lotes (HAL-004 a HAL-014). Se retiran las cinco capturas que mostraban otra pantalla o repetían un archivo. |

## Alcance

Esta guía documenta las capturas de las sesiones exploratorias de LOT, RES, DEV, ALV y DOC. Las capturas se identifican por su contenido real: el nombre de un archivo no lo convierte en evidencia de una función.

Las imágenes se guardan en `docs/pruebas/evidencias-pdf/Capturas S3/`, sin contraseñas ni datos sensibles.

## Estado de disponibilidad y hallazgos

Las cinco pantallas están en `main`: LOT, RES, ALV y DOC desde S3, y DEV desde el #206. La revisión de cada una frente a sus especificaciones, mockups y la guía de nomenclatura está en la auditoría de pantallas del #210, [seguimiento/17-auditoria-pantallas.md](../../seguimiento/17-auditoria-pantallas.md), y sus hallazgos en [seguimiento/15-hallazgos-de-uso.md](../../seguimiento/15-hallazgos-de-uso.md):

| Módulo | Hallazgos |
| --- | --- |
| LOT | HAL-004 a HAL-014 (prueba manual de Leyni) |
| RES | HAL-036 a HAL-039 |
| ALV | HAL-040 a HAL-044 |
| DEV | HAL-045 y HAL-046 |
| DOC | HAL-047 y HAL-048 |
| Varios módulos | HAL-050 a HAL-055 |

## Capturas

| Módulo | Captura | Estado | Qué muestra |
| --- | --- | --- | --- |
| ALV | [S3-ALV-01-consulta-alertas.png](evidencias-pdf/Capturas%20S3/S3-ALV-01-consulta-alertas.png) | Válida | La pantalla de Alertas de vencimiento con filtros, lotes en riesgo, conteo y tabla (ESP-0013). |
| ALV | [S3-ALV-02-registrar-alerta.png](evidencias-pdf/Capturas%20S3/S3-ALV-02-registrar-alerta.png) | Válida | El mensaje «Alerta registrada correctamente» después de registrar un retiro (ESP-0014). Las fechas en formato mes/día están en HAL-051. |
| DOC | [S3-DOC-01-consulta-comprobantes.png](evidencias-pdf/Capturas%20S3/S3-DOC-01-consulta-comprobantes.png) | Válida | La pantalla de Documentación tributaria con los filtros de comprobantes y sin una venta seleccionada (ESP-0010). |
| LOT | S3-LOT-01-consulta-remesas | Retirada | El archivo mostraba la pantalla de Alertas. |
| LOT | S3-LOT-02-registro-remesa | Retirada | El archivo mostraba la pantalla de Inventario. |
| RES | S3-RES-01-consulta-restricciones | Retirada | El archivo mostraba la pantalla de Venta. |
| RES | S3-RES-02-desactivar-restriccion | Retirada | El archivo mostraba la pantalla de Venta. Raúl informó que no encontró la opción de desactivar; la pantalla la ofrece con el botón «Desactivar» (`RES-BTN-ELIMINAR-RESTRICCION`). |
| DOC | S3-DOC-02-previsualizar-comprobante | Retirada | Era el mismo archivo que S3-DOC-01. Para previsualizar hace falta una venta registrada, que todavía no se puede crear desde la aplicación (#99). |
| DEV | S3-DEV-01 y S3-DEV-02 | Pendiente | No se tomaron: DEV entró a `main` después de la sesión. |

## Cierre del issue #103

- Errores registrados como issues: los hallazgos de estas pantallas se corrigen en los issues #212 a #217.
- Manual del núcleo: [docs/manual/manual-usuario.md](../manual/manual-usuario.md) (02.00), con Ventas, Inventario, Proveedores y Lotes, además de Usuarios y Métodos de pago. El registro de la venta se documentará con el #99.
- Quedan fuera las capturas de LOT, RES, DEV y de la previsualización de DOC, que se tomarán cuando se corrijan las pantallas.
