# Revisión de coherencia de la integración final — FARMASIL

| Artefacto | Revisión de coherencia |
| --- | --- |
| Versión | 01.00 |
| Fecha | 24/12/2026 |
| Responsable | AUT-0001 |
| Issue | #120 |

## Historial de versiones

| Versión | Fecha | Cambio |
| --- | --- | --- |
| 01.00 | 24/12/2026 | Primera versión (issue #120). |

## 1. Resultado

- **No quedan errores abiertos del núcleo** (prioridad 1 del plan: Usuarios, Inventario, Proveedores, Lotes, Métodos de pago y Ventas), ni de los demás módulos. Las listas de hallazgos y de observaciones abiertas están vacías.
- El catálogo, los diagramas, el esquema de la base y el código dicen lo mismo en lo que se comparó. Las diferencias encontradas están en la sección 3, ya corregidas.
- De los 48 riesgos que seguían abiertos, 30 están resueltos, 6 dependen de la instalación, el respaldo o la capacitación, y 12 esperan la decisión de Leyni (PEN-012).

Se revisó `main` en `b34ca30` más los cambios de este issue, con apoyo de un agente de IA.

## 2. Qué se revisó y cómo

| Qué | Cómo | Resultado |
| --- | --- | --- |
| Esquema y diccionario de datos | Comparación automática de `001_esquema.sql` con `05-diccionario-datos.md` | Coinciden las 20 tablas y sus 124 columnas |
| Identificadores de pantalla | Comparación automática de los `AutomationId` con la guía de nomenclatura | Todos están en la guía |
| Mensajes de las especificaciones | Búsqueda en el código de los textos literales de cada ESP vigente | Todos los que se pueden comparar así están en el código |
| Especificaciones y pruebas | Búsqueda de cada ESP en las pruebas automáticas | Las 56 vigentes tienen pruebas; ESP-0011 está retirada |
| Permisos por rol | Comprobación de rol de cada servicio frente a la matriz de permisos | Una diferencia: OBS-065 |
| Interfaces entre módulos | Interfaces del código frente a la matriz de interfaces y a VL-01 | Coinciden |
| Consultas SQL | Lectura de toda consulta con texto interpolado | Solo se interpolan constantes; los valores van como parámetros |
| Lógica en el code-behind | Lectura de los `.xaml.cs` | No hay, salvo el arranque en `App.xaml.cs` |
| Fallo de la base | Los trece módulos y las acciones disponibles al abrirlos, con la base inaccesible. Las que piden una selección se revisaron en el código | Un fallo: HAL-079 |
| Recorrido con las dos cuentas de prueba | La aplicación real contra SQL Server, con una base de prueba | Sección 4 |
| Volumen | 3007 productos, 6008 remesas y 36 503 ventas en un año | Sección 5 |

La comparación de mensajes no cubre los que llevan datos variables ni los que la especificación describe sin citarlos. Para esos se cuenta con las pruebas automáticas.

## 3. Qué se encontró

| Código | Diferencia | Estado |
| --- | --- | --- |
| HAL-079 | Abrir Lotes con la base inaccesible cerraba la aplicación | Corregido |
| HAL-080 | Restricciones y Reabastecimiento no avisaban cuando no había resultados | Corregido |
| HAL-081 | Motivo de devolución sin tilde en pantalla | Corregido |
| HAL-082 | Ventas y Reportes, lentos con muchos medicamentos | Corregido |
| HAL-083 | Al filtrar tarjetas no se veía el primer resultado | Corregido |
| OBS-039 | El plan de pruebas no nombraba tres elementos de ESP-0050 | Corregido |
| OBS-061 | Error genérico al guardar dos veces a la vez el mismo número de lote | Corregido |
| OBS-065 | Las lecturas de Inventario no comprobaban la sesión | Corregido |
| OBS-057, OBS-064 | Interbloqueos con varios usuarios a la vez | Descartadas por RNF-0003, con condición para reabrirlas |
| DEC-145 | Un error que ninguna pantalla controlaba cerraba FARMASIL sin explicación y sin dejar rastro | Aplicada |
| — | `README.md` contaba 56 ilaciones y especificaciones en lugar de 57, y le faltaban las de Lotes | Corregido |

## 4. Recorrido completo

Con `admin_prueba` y `tecnico_prueba` se abrieron todos los módulos del menú. El técnico entra en siete; los otros seis están deshabilitados, con el motivo «Solo disponible para el Administrador.».

| Paso | Administrador | Técnico |
| --- | --- | --- |
| Registrar una remesa de 20 unidades | Correcto | Correcto |
| Vender 3, con la confirmación de una restricción bloqueante | Correcto, quedan 17 | Correcto, quedan 17 |
| Generar la nota de venta | Correcto | Correcto |
| Devolver 2 al proveedor y completar la orden | Correcto, quedan 15 | No le corresponde |
| Ver las ventas en Reportes | Correcto | No le corresponde |
| Historial de la remesa | Ingreso 20, Venta −3 y Devolución −2, con su usuario | No le corresponde |

También se comprobó en la aplicación el tratamiento de los errores inesperados (DEC-145): con uno o dos sigue abierta en la misma pantalla, y al tercero en un minuto avisa y se cierra. Con la configuración dañada avisa que no pudo iniciarse. El registro en archivo se comprobó con la aplicación compilada para entrega.

En el #318, Lotes se vio vacía dos veces al volver desde Alertas. Se comprobó reteniendo la tabla de remesas unos segundos: mientras la base no responde, la pantalla no muestra datos ni mensaje, y se llena sola al terminar. No es un error de datos.

## 5. Tiempos con volumen

Medidos en el equipo de desarrollo, no en el de la farmacia. La medición de RNF-0005 en el equipo definitivo sigue pendiente (#129).

| Operación | Antes | Después |
| --- | --- | --- |
| Abrir Ventas | 3,9 s | 0,1 a 0,2 s |
| Registrar una venta y recargar el catálogo | No se midió | 0,1 a 0,2 s |
| Resumen de un año en Reportes | 5 a 9 s | 0,4 s |
| Abrir Inventario | 0,3 a 0,7 s | Sin cambios |
| Abrir Lotes | 0,2 a 0,3 s | Sin cambios |
| Comparativa de 506 medicamentos en Cotizaciones | 1,3 s | Sin cambios |

Una de las once ventas medidas marcó 4,6 s. No se repitió en las otras diez y no se encontró la causa, así que conviene mirar ese tiempo al medir en el equipo definitivo.

## 6. Qué queda fuera

- La prueba en el equipo de la farmacia, el respaldo y la restauración (#121, #129, PEN-046).
- La prueba de facilidad de uso con el personal (30/12/2026, PEN-004).
- Los 12 riesgos por aceptar o corregir (PEN-012).
