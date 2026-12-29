# Guía de Estilo de Nomenclatura UI — Farmasil_App

## Historial de versiones

| Fecha | Versión | Descripción | Autor |
| --- | --- | --- | --- |
| 02/06/2026 | 01.00 | Primera versión. Se establecen las convenciones para la elaboración de los mockups. | AUT-0001 |
| 24/06/2026 | 02.00 | Se cambia el separador de los mockups de guion bajo a guion, manteniendo el guion bajo para tablas y atributos de la base de datos. | AUT-0001 |
| 05/09/2026 | 03.00 | Se incorporan los módulos 9 (usuarios, prefijo **USR**) y 10 (proveedores, prefijo **PRV**). Se resuelve la contradicción entre la regla de mayúsculas y los ejemplos de la versión anterior. Se oficializan los tipos de componente **FEC**, **NUM** y **PWD**. Se incorpora la regla de correspondencia entre el tipo del campo en la base de datos y el tipo del componente, y el inventario completo por módulo. | AUT-0001 |
| 05/09/2026 | 04.00 | Se incorpora el módulo 11 (lotes, prefijo **LOT**), derivado de la incorporación de `TBL_LOTES` al Diccionario de Datos v04.00. Los componentes de lote, vencimiento y stock se trasladan del módulo de inventario al nuevo módulo, y los módulos 1, 4 y 7 pasan a operar sobre la remesa en lugar del medicamento. | AUT-0001 |
| 13/10/2026 | 05.00 | La contraseña se describe como hash con sal, conforme a RNF-0006 v05.00. | AUT-0001 |
| 08/11/2026 | 06.00 | Se actualiza la tabla de tipos de la sección de componentes: SQL Server 2025 Express y .NET 10 LTS (DEC-028). | AUT-0001 |
| 09/11/2026 | 07.00 | Auditoría de mockups (#142, DEC-042 a DEC-054): se incorporan los módulos 12 (reabastecimiento, **REA**) y 13 (cotizaciones, **COT**); la convención de artefactos pasa a una pantalla por módulo, `ART-MKP-<MOD>-0001`, y se retiran las referencias a 0002–0004; se agregan la sección de artefactos transversales (plantilla `ART-MKP-CONFIRM-0001`, significado del asterisco, fuentes HTML), el formato de los códigos visibles y la regla de rótulos frente a literales almacenados; el inventario por módulo cita `ART-MKP-<MOD>-0001`; la sección 8 pasa a listar los mockups publicados. No se agregan los IDs nuevos de cada módulo: los incorpora la ficha de cada uno. | AUT-0001 |
| 10/11/2026 | 08.00 | Se agrega la regla del identificador en XAML (DEC-060): el identificador de esta guía va en `AutomationProperties.AutomationId`, y `x:Name` solo cuando el XAML lo necesita, con guion bajo. | AUT-0001 |
| 11/11/2026 | 09.00 | Adecuación de Inventario y Lotes a los mockups aprobados (issue #72, DEC-042): se incorporan identificadores propios para los filtros de consulta de INV y LOT, evitando reutilizar los controles de captura y edición; Inventario adopta una búsqueda única por identificador o nombre y el filtro de categoría mediante `accion_terapeutica` (PEN-010). | AUT-0001 |
| 11/11/2026 | 10.00 | Se completa la adecuación de Inventario y Lotes del issue #72 (revisión del PR #157, issue #158). Se adopta `<MOD>-SRH-<ENTIDAD o CAMPO>` para los buscadores de texto y `<MOD>-CMB-FILTRO-<CAMPO>` para los filtros de lista cerrada (DEC-061), y la lista de tarjetas recibe identificadores propios, `<MOD>-PNL-<COLECCIÓN>`, `<MOD>-CRD-<ENTIDAD>` y `<MOD>-BTN-SELECCIONAR-<ENTIDAD>` (DEC-062): `INV-PNL-CATALOGO`, `INV-CRD-PRODUCTO`, `INV-BTN-SELECCIONAR-PRODUCTO`, `LOT-PNL-REMESAS` y `LOT-CRD-REMESA`. `INV-TXT-BUSQUEDA-PRODUCTO` pasa a `INV-SRH-PRODUCTO` y `LOT-TXT-FILTRO-NUMERO-LOTE` a `LOT-SRH-NUMERO-LOTE`. Se restauran en el módulo 11 `LOT-CMB-ESTADO-LOTE` y `LOT-BTN-CREAR-LOTE`, que la versión 09.00 había retirado de la tabla, y se agrega `LOT-CMB-PROVEEDOR-LOTE`. | AUT-0001 |
| 11/11/2026 | 11.00 | Adecuación de Proveedores al mockup aprobado (issue #81, DEC-042; nomenclatura según DEC-061 y DEC-062): se incorporan **PRV-SRH-PROVEEDOR** (búsqueda única por RUC o razón social), **PRV-CMB-FILTRO-ESTADO** (filtro de consulta separado del estado de la ficha), **PRV-PNL-PROVEEDORES** y **PRV-CRD-PROVEEDOR** (lista de tarjetas, separada de **PRV-TBL-PROVEEDORES**). La tabla conserva el teléfono y usa el identificador como clave no visible. | AUT-0001 |
| 13/11/2026 | 12.00 | Adecuación de Ventas y Usuarios a los mockups (issue #66; DEC-042, DEC-066, DEC-067 y DEC-068): se incorporan en VEN **VEN-PNL-CATALOGO**, **VEN-CRD-PRODUCTO**, **VEN-BTN-SELECCIONAR-PRODUCTO**, **VEN-SRH-PRODUCTO**, **VEN-CMB-FILTRO-ACCION-TERAPEUTICA**, **VEN-PNL-DETALLE-MEDICAMENTO**, **VEN-LBL-FECHA-VENCIMIENTO**, **VEN-PNL-DETALLE-VENTA** y **VEN-LBL-ADVERTENCIAS**, y **VEN-TBL-DETALLE-VENTA** identifica solo la tabla; en USR, **USR-SRH-USUARIO**, **USR-CMB-FILTRO-ROL**, **USR-PNL-CUENTAS** y **USR-CRD-USUARIO**. | AUT-0001 |
| 14/11/2026 | 13.00 | Adecuación documental y visual de Métodos de Pago (#76): se separan los IDs de búsqueda, filtro, lista de tarjetas y tabla según DEC-061/062; las especificaciones y el mockup se alinean con **ART-MKP-PAG-0001**. Se registran DEC-071 y PEN-036 para las discrepancias restantes. | AUT-0001 |
| 14/11/2026 | 14.00 | Adecuación de Alertas de Vencimiento al mockup aprobado (issue #86, DEC-042 y DEC-076; nomenclatura según DEC-061 y DEC-062): se incorporan **ALV-CMB-FILTRO-LOTE** (filtro opcional de remesa), **ALV-CMB-FILTRO-ESTADO-VENCIMIENTO** (Todos, Por vencer o Retirados), **ALV-PNL-LOTES-RIESGO** y **ALV-CRD-LOTE** (lista de tarjetas, separada de **ALV-TBL-ALERTAS-VENCIMIENTO**); **ALV-CMB-LOTE-ALERTA** y **ALV-LBL-FECHA-VENCIMIENTO** quedan reservados a la ficha sanitaria, y **ALV-CHK-LOTE-DEFECTUOSO** indica solo el defecto físico. Una sola pantalla, **ART-MKP-ALV-0001**. | AUT-0001 |
| 17/11/2026 | 15.00 | Adecuación del módulo DOC a ART-MKP-DOC-0001 (issue #83): incorporación de buscadores, filtros, tarjetas y botones de selección conforme a DEC-061 y DEC-062; actualización de los identificadores de previsualización, cancelación y anulación conforme a las especificaciones DOC. | AUT-0001 |
| 22/11/2026 | 16.00 | Inicio de sesión (issue #88, DEC-080): se incorporan en el módulo 9 los identificadores de la pantalla mínima de inicio de sesión, que no tiene mockup aprobado: **USR-FRM-INICIO-SESION**, **USR-TXT-USUARIO-SESION**, **USR-PWD-CONTRASENA-SESION**, **USR-BTN-INICIAR-SESION**, **USR-LBL-ERROR-SESION**, **USR-BTN-VER-CONTRASENA-SESION** y **USR-BTN-CERRAR-SESION**. | AUT-0001 |
| 23/11/2026 | 17.00 | Adecuación de Restricciones de Venta (issue #92, DEC-082): se distinguen los IDs del buscador y filtros de la ficha, y la lista de tarjetas del control tabular; se documentan sus modos en **ART-MKP-RES-0001**, las columnas completas de ESP-0030 y el acceso de solo consulta para el Técnico. | AUT-0001 |
| 24/11/2026 | 18.00 | Adecuación de Devoluciones a Proveedores (issue #96, DEC-083): se separan el buscador (**DEV-SRH-ORDEN**) y filtro (**DEV-CMB-FILTRO-PROVEEDOR**) de la ficha, y el panel de tarjetas (**DEV-PNL-ORDENES**, **DEV-CRD-ORDEN**) como única lista de órdenes, sin tabla de órdenes; se incorporan **DEV-BTN-AGREGAR-LINEA**, **DEV-BTN-QUITAR-LINEA** y **DEV-CMB-ESTADO-ORDEN**; se confirma la edición en dos pasos con **DEV-BTN-CONFIRMAR-ACTUALIZACION** («Guardar cambios», DEC-046) y se documenta el acceso exclusivo del Administrador (DEC-075). | AUT-0001 |
| 26/11/2026 | 19.00 | Issue #110: adecuación documental de REA en una sola pantalla **ART-MKP-REA-0001**. Se separan la búsqueda de producto y el selector de ficha; se incorporan filtros por prioridad y origen, controles de ficha, contadores derivados y confirmación de edición/eliminación. La cantidad sugerida permanece calculada sin persistencia (PEN-033); no se conserva «Pendientes de cotizar» en REA (DEC-052). | AUT-0006 |
| 28/11/2026 | 20.00 | Subsanación del PR #199, issue #107 (DEC-090): se incorpora **DOC-BTN-DESCARGAR-PDF** a la previsualización como descarga opcional de un borrador sin validez tributaria. Se conserva la retirada de **DOC-BTN-CANCELAR-ACTUALIZACION** de DEC-077. La versión 19.00 está reservada por el PR #201 (REA). | AUT-0001 |
| 28/11/2026 | 21.00 | Subsanación del PR #201 / issue #110: se excluyen los contadores de resumen sin respaldo (C3, DEC-042), se aplica **REA-SRH-PRODUCTO** al buscador del HTML y se precisan los contratos de lectura **IInventario** y **VW_STOCK_VENDIBLE**. Se conserva PEN-033 como comportamiento provisional y el PNG aprobado como referencia (DEC-054). | AUT-0001 |
| 28/11/2026 | 22.00 | Issue #108: se incorporan a REP los identificadores separados **REP-SRH-REPORTE**, **REP-PNL-VISTA-PREVIA** y **REP-TBL-DETALLE-REPORTE**; se reserva **REP-TBL-REPORTES** al historial y **REP-BTN-GENERAR-REPORTE** a una sola acción. | AUT-0001 |
| 29/11/2026 | 23.00 | Issue #106: adecuación documental de COT en una sola pantalla **ART-MKP-COT-0001** (DEC-042, DEC-091). Se separan **COT-SRH-PRODUCTO** y **COT-CMB-FILTRO-PRODUCTO** de **COT-BTN-LEER-COTIZACION**; se unifican **COT-NUM-PRECIO-COTIZADO**, **COT-TXA-PROMOCION**, **COT-TBL-COTIZACIONES**, **COT-TBL-COMPARATIVA-PRECIOS**, **COT-CMB-PROVEEDOR-SELECCIONADO**, **COT-CMB-PROVEEDOR-EXPORTAR**, **COT-BTN-EXPORTAR-PROVEEDOR** y **COT-BTN-CONFIRMAR-ACTUALIZACION**. «Tiempo de Entrega (días)» queda fuera de alcance (`PEN-034`). | AUT-0005 |
| 06/12/2026 | 24.00 | Issue #212: se incorpora el control común `<MOD>-BTN-LIMPIAR-<ENTIDAD>` («Limpiar») de las pantallas de mantenimiento (DEC-097). La convención de tarjetas de DEC-062 queda limitada a VEN, DOC y DEV: en USR, PRV, INV, LOT, PAG, RES y ALV la tabla es la única lista (DEC-096) y sus identificadores de tarjetas se retiran del inventario de la sección 6 con el issue que aplica esa decisión. | AUT-0001 |
| 06/12/2026 | 25.00 | Issue #216 (AUD-PAN-002, DEC-103): se incorpora en ALV **ALV-BTN-VER-ALERTAS**, el botón «Ver alertas» del aviso de vencimientos de la ventana principal. Pertenece a ALV porque abre ese módulo y el aviso sale de RNF-0010. La ventana principal no tiene prefijo propio, y los botones del menú siguen sin identificador (PEN-037). | AUT-0001 |
| 11/12/2026 | 26.00 | Issue #217 (HAL-043, DEC-106): **ALV-CMB-FILTRO-LOTE** ofrece todos los lotes con alertas, incluidos los retirados, y se elige por número de lote y medicamento. | AUT-0001 |
| 16/12/2026 | 27.00 | Issue #100 (DEC-110): la pantalla de ventas tiene dos pestañas, **VEN-PNL-NUEVA-VENTA** y **VEN-PNL-VENTAS-REGISTRADAS**. Se agregan al inventario de VEN **VEN-TBL-REGISTRO-VENTAS**, la nueva **VEN-TBL-DETALLE-VENTA-REGISTRADA** y los filtros y el botón de la consulta (ESP-0002). | AUT-0001 |
| 16/12/2026 | 28.00 | Issue #237 (PEN-037, DEC-105): se incorporan los identificadores de los botones del menú de la ventana principal, **VEN-MNU-MODULO**, **DOC-MNU-MODULO**, **INV-MNU-MODULO**, **LOT-MNU-MODULO**, **ALV-MNU-MODULO**, **PAG-MNU-MODULO**, **RES-MNU-MODULO**, **USR-MNU-MODULO**, **PRV-MNU-MODULO** y **DEV-MNU-MODULO**, una fila en el inventario de cada módulo, y se describe el tipo **MNU** con el estado del módulo abierto (HAL-057). REP, REA y COT seguirán el mismo formato cuando entren al menú. | AUT-0001 |
| 16/12/2026 | 29.00 | Issue #225 (DEC-096): se retiran de la sección 6 las tarjetas de USR, PRV, INV, LOT, PAG, RES y ALV, con sus paneles y el botón de selección de Inventario. En esos módulos la tabla es la única lista y su descripción lo dice. La convención de tarjetas (DEC-062) queda para VEN, DOC y DEV. Los mockups no cambian (DEC-054). | AUT-0001 |
| 18/12/2026 | 30.00 | Issue #111 (DEC-118): se incorporan en VEN **VEN-LBL-VENTA-EN-EDICION** y **VEN-BTN-LIMPIAR-VENTA**, y se describen en el inventario los botones **VEN-BTN-CREAR-VENTA**, **VEN-BTN-ACTUALIZAR-VENTA**, **VEN-BTN-CONFIRMAR-ACTUALIZACION** y **VEN-BTN-ELIMINAR-VENTA**. La pestaña «Ventas registradas» deja de ser de solo lectura. | AUT-0001 |
| 18/12/2026 | 31.00 | Issue #119 (DEC-120): se incorporan en REA **REA-BTN-LIMPIAR-ITEM** y **REA-MNU-MODULO**. La regla de «Limpiar» se extiende a REA y a COT, cuyo botón se registrará con el issue #117. Los mockups no cambian (DEC-054). | AUT-0001 |
| 18/12/2026 | 32.00 | Issue #117: se incorporan en COT **COT-BTN-LIMPIAR-COTIZACION** (DEC-120), **COT-MNU-MODULO** (DEC-105) y las pestañas **COT-PNL-COMPARATIVA** y **COT-PNL-COTIZACIONES-REGISTRADAS** (DEC-122). El mockup no cambia (DEC-054). | AUT-0001 |
| 19/12/2026 | 33.00 | Issue #118 (DEC-124): se incorpora el tipo **GRF**, «Gráfico». En REP se retiran REP-CMB-TIPO-REPORTE, REP-CMB-FORMATO-REPORTE y REP-PNL-VISTA-PREVIA, y se incorporan las dos pestañas, los filtros, los totales, los gráficos, **REP-CHK-INCLUIR-PERSONAL**, **REP-BTN-ABRIR-REPORTE**, **REP-BTN-LIMPIAR-REPORTE** y **REP-MNU-MODULO**. El mockup no cambia. | AUT-0001 |
| 19/12/2026 | 34.00 | Issue #114 (DEC-127): se incorpora la sección 4.3, «Identidad visual», con los colores, las medidas y el uso de cada pieza. Los botones de actualizar de PAG y REP pasan del rótulo «Modificar» a «Actualizar». Los mockups no cambian. | AUT-0001 |
| 20/12/2026 | 35.00 | Issue #255 (OBS-016): se registran en DOC **DOC-BTN-LIMPIAR-FILTROS-VENTA**, **DOC-CMB-CODIGO-VENTA** (que la vista ya usaba) y **DOC-TBL-DETALLE-PREVISUALIZACION**. Los mockups no cambian (DEC-054). | AUT-0001 |
| 20/12/2026 | 36.00 | Issue #293 (DEC-128): la descripción de **VEN-PNL-VENTAS-REGISTRADAS** dice que la consulta corre sola la primera vez que se abre. Los mockups no cambian (DEC-054). | AUT-0001 |
| 20/12/2026 | 37.00 | Issue #296 (DEC-130): se registra **DOC-BTN-CONFIRMAR-EMISION** con el rótulo «Confirmar registro», porque DOC registra comprobantes emitidos fuera de FARMASIL y no los emite. El identificador, el nombre del módulo y los demás rótulos no cambian. El mockup no se rehace (DEC-054). | AUT-0001 |
| 21/12/2026 | 38.00 | Issue #294 (DEC-131): se registra **VEN-MDL-CONFIRMAR-RESTRICCION**, la confirmación de una restricción 'Bloqueante' con la plantilla `ART-MKP-CONFIRM-0001`, y **VEN-TBL-REGISTRO-VENTAS** suma la columna «Vendido por». Los mockups no se rehacen (DEC-054). | AUT-0001 |
| 23/12/2026 | 39.00 | Issue #309 (DEC-140): se registra **VEN-BTN-REDUCIR-CANTIDAD**, «Quitar una unidad»; **VEN-TBL-REGISTRO-VENTAS** suma la columna «Método de pago», y **VEN-MDL-CONFIRMAR-RESTRICCION** sale una sola vez por venta. Los mockups no se rehacen (DEC-054). | AUT-0001 |
| 23/12/2026 | 40.00 | Issue #312 (DEC-143): se registra **REP-CHK-LINEA-USUARIO**, una casilla por usuario con ventas en el período, que muestra su línea en **REP-GRF-VENTAS-PERIODO**. El mockup no se rehace (DEC-054). | AUT-0001 |
| 23/12/2026 | 41.00 | Issue #311 (DEC-142): se registra **COT-BTN-EXPORTAR-PDF**; **COT-CMB-PROVEEDOR-EXPORTAR** suma «Todos» y la matriz reparte el ancho disponible. El mockup no se rehace (DEC-054). | AUT-0001 |
| 23/12/2026 | 42.00 | Issue #317 (DEC-139): el módulo DOC se llama «Notas de venta». Se registra **DOC-BTN-ABRIR-CARPETA** y **DOC-BTN-DESCARGAR-PDF** pasa junto a la tabla. Se retiran **DOC-CMB-FILTRO-TIPO**, **DOC-CMB-TIPO-COMPROBANTE**, **DOC-TXT-NUMERO-COMPROBANTE**, **DOC-FEC-FECHA-EMISION**, **DOC-BTN-ACTUALIZAR-COMPROBANTE** y **DOC-BTN-CONFIRMAR-ACTUALIZACION**, que no se reutilizan. El mockup no se rehace (DEC-054). | AUT-0001 |
| 23/12/2026 | 43.00 | Issue #313 (DEC-137): se registran en LOT **LOT-TXT-CODIGO-BARRAS**, **LOT-CMB-TIPO-MEDICAMENTO** y **LOT-CMB-MARCA**, y en INV **INV-TBL-CODIGOS-BARRAS**, **INV-TXT-CODIGO-BARRAS**, **INV-CMB-TIPO-CODIGO**, **INV-TXT-MARCA-CODIGO**, **INV-BTN-ACTUALIZAR-CODIGO** e **INV-BTN-ELIMINAR-CODIGO**. **LOT-TBL-LOTES** suma Tipo y Marca, y las dos tablas de detalle de Ventas, Marca. **VEN-CMB-LOTE-VENTA**, **ALV-CMB-LOTE-ALERTA** y **DEV-CMB-LOTE-DEVOLUCION** muestran la marca junto al lote. Los mockups no se rehacen (DEC-054). | AUT-0001 |
| 23/12/2026 | 44.00 | Issue #314 (DEC-135): el precio pasa a la remesa. Se retira **INV-NUM-PRECIO-PRODUCTO**. Se registran en LOT **LOT-NUM-PRECIO-UNIDAD**, **LOT-NUM-PRECIO-BLISTER**, **LOT-NUM-UNIDADES-BLISTER**, **LOT-NUM-PRECIO-CAJA**, **LOT-NUM-UNIDADES-CAJA**, **LOT-NUM-COSTO-PAGADO**, **LOT-NUM-UNIDADES-COMPRADAS**, **LOT-LBL-COSTO-UNITARIO** y **LOT-MDL-CONFIRMAR-SUMA**, y en VEN **VEN-CMB-PRESENTACION-VENTA**. **LOT-TBL-LOTES** suma «Precio por unidad»; las dos tablas de detalle de Ventas, «Presentación», y **DOC-TBL-DETALLE-PREVISUALIZACION**, «Marca» y «Presentación». **VEN-BTN-REDUCIR-CANTIDAD** se rotula «Quitar uno». | AUT-0001 |
| 23/12/2026 | 45.00 | Issue #315 (DEC-136): Inventario tiene dos pestañas, **INV-PNL-PRODUCTOS** e **INV-PNL-ACCIONES-TERAPEUTICAS**. Las acciones de un producto se marcan en **INV-PNL-ACCIONES-PRODUCTO** con **INV-CHK-ACCION-PRODUCTO**, y se retira **INV-TXT-ACCION-TERAPEUTICA**. La pestaña nueva registra **INV-CMB-FILTRO-ESTADO-ACCION**, **INV-SRH-ACCION**, **INV-BTN-LEER-ACCION**, **INV-TBL-ACCIONES-TERAPEUTICAS**, **INV-TXT-NOMBRE-ACCION**, **INV-CMB-ESTADO-ACCION**, **INV-BTN-CREAR-ACCION**, **INV-BTN-ACTUALIZAR-ACCION**, **INV-BTN-CONFIRMAR-ACTUALIZACION-ACCION**, **INV-BTN-ELIMINAR-ACCION** y **INV-BTN-LIMPIAR-ACCION**. **INV-CMB-FILTRO-ACCION-TERAPEUTICA** y **VEN-CMB-FILTRO-ACCION-TERAPEUTICA** encuentran el medicamento por cualquiera de sus acciones. El mockup no se rehace (DEC-054). | AUT-0001 |
| 24/12/2026 | 46.00 | Issue #316 (DEC-138): Lotes tiene dos pestañas, **LOT-PNL-REMESAS** y **LOT-PNL-HISTORIAL**, con **LOT-LBL-REMESA-HISTORIAL** y **LOT-TBL-MOVIMIENTOS**. El modal de la baja pide el motivo con **LOT-CMB-MOTIVO-BAJA** y **LOT-TXT-DETALLE-BAJA**. **LOT-PNL-REMESAS** nombraba las tarjetas retiradas con DEC-096 y ahora es la pestaña. En ALV, **ALV-CMB-FILTRO-ESTADO-VENCIMIENTO** ofrece Vigentes, Por vencer, Retirados y Cerrados, **ALV-BTN-ELIMINAR-ALERTA** conserva su identificador con el rótulo «Cerrar alerta», y la lista y **ALV-CMB-FILTRO-LOTE** muestran la marca. Los mockups no se rehacen (DEC-054). | AUT-0001 |
| 24/12/2026 | 47.00 | Issue #318 (DEC-144): **LOT-TBL-LOTES** suma «Ganancia por unidad», al final, con la etiqueta «Mayor ganancia», que es contenido de la celda y no lleva identificador propio. | AUT-0001 |
| 24/12/2026 | 48.00 | Issue #288 (DEC-147): prefijo **CFG** para la pantalla transversal Configuración, con **CFG-MNU-MODULO**, **CFG-FRM-CONFIGURACION**, **CFG-CRD-ESTILO**, **CFG-CHK-MODO-OSCURO**, **CFG-BTN-GUARDAR** y **CFG-BTN-RESTABLECER**. La sección 4.3 pasa de colores fijos a cinco estilos en claro y oscuro. El inicio de sesión lleva el logo y el nombre «Mi Reumed»; sus identificadores no cambian. | AUT-0001 |
| 25/12/2026 | 49.00 | Issue #336 (DEC-148): **CFG-FRM-CONFIGURACION** avisa y deshabilita sus controles si la base es anterior a la aplicación. Sin identificadores nuevos. | AUT-0001 |
| 25/12/2026 | 50.00 | Issue #336 (DEC-149): **CFG-MNU-MODULO** deja de ser la última opción del menú y pasa a un botón con el ícono de engranaje, al pie de la barra. El identificador no cambia. | AUT-0001 |
| 29/12/2026 | 51.00 | Issue #338 (DEC-150): la tarjeta del inicio de sesión se titula «:RE umed», el menú lleva el logo «:RE umed» y la aplicación tiene icono propio, `diseno/Mockups/icono-re-umed.png`. Los identificadores no cambian. | AUT-0001 |

---

## 1. Convención general

La estructura oficial se mantiene sin cambios:

```
[MODULO]-[COMPONENTE]-[FUNCION]
```

| Segmento | Descripción |
| --- | --- |
| MÓDULO | Identificador abreviado del módulo funcional del sistema. Tres letras. |
| COMPONENTE | Tipo de elemento de interfaz. |
| FUNCIÓN | Acción o propósito específico del componente. |

### Corrección respecto a la versión 02.00

La versión anterior presentaba dos inconsistencias que conviene dejar resueltas:

1. La regla general indicaba que **todos los nombres se escriben en mayúsculas**, pero los ejemplos usaban notación mixta (`VEN-PAGE-RegistroVenta`, `VEN-BTN-ConfirmarVenta`). Los más de cien componentes ya definidos en las especificaciones siguen la regla, no los ejemplos.
   **Se adopta como oficial la notación en mayúsculas con guion**, y las palabras del segmento de función se separan también con guion: `VEN-BTN-CONFIRMAR-VENTA`, no `VEN-BTN-ConfirmarVenta`.
2. La regla decía "se utilizará el carácter guion bajo (-)", mezclando el nombre de un separador con el símbolo del otro.
   **Separador oficial en interfaz: guion (`-`). Separador oficial en base de datos: guion bajo (`_`).** `VEN-BTN-CREAR-VENTA` frente a `DB_FARMASIL.TBL_REGISTRO_VENTAS`.


### Identificador en XAML (DEC-060)

En la interfaz WPF, cada componente lleva el identificador exacto de esta guía en `AutomationProperties.AutomationId`, por ejemplo `AutomationProperties.AutomationId="VEN-BTN-CREAR-VENTA"`. XAML no admite guiones en `x:Name`, así que `x:Name` no es obligatorio: con MVVM el code-behind no toca controles y la vista se conecta por `Binding`. Se usa solo cuando el XAML lo necesita, por ejemplo para un `ElementName`, y en ese caso es el mismo identificador con guion bajo: `VEN_BTN_CREAR_VENTA`. Así se conserva el identificador tal como aparece en la guía, los mockups y las especificaciones, y las pruebas de interfaz localizan los controles por `AutomationId`.
---

## 2. Tabla de equivalencias de módulos

| # | Nombre técnico del módulo | Nombre de nomenclatura | Prefijo oficial | Educción |
| --- | --- | --- | --- | --- |
| 1 | Gestión de Ventas | ventas | **VEN** | EDU-0001 |
| 2 | Gestión de Inventario | inventario | **INV** | EDU-0002, EDU-0018 |
| 3 | Gestión de Notas de Venta (antes Documentación Tributaria) | documentacion | **DOC** | EDU-0003 |
| 4 | Gestión de Alertas de Productos Vencidos | alertas_vencimiento | **ALV** | EDU-0004 |
| 5 | Gestión de Métodos de Pago | pagos | **PAG** | EDU-0009 |
| 6 | Gestión de Reportes de Ventas | reportes | **REP** | EDU-0010 |
| 7 | Gestión de Devoluciones a Proveedores | devoluciones | **DEV** | EDU-0011 |
| 8 | Gestión de Alertas de Restricciones de Venta | restricciones | **RES** | EDU-0012 |
| 9 | Gestión de Usuarios | usuarios | **USR** | EDU-0013 |
| 10 | Gestión de Proveedores | proveedores | **PRV** | EDU-0014 |
| 11 | Gestión de Lotes | lotes | **LOT** | EDU-0015 |
| 12 | Gestión de Reabastecimiento | reabastecimiento | **REA** | EDU-0016 |
| 13 | Gestión de Comparación de Precios de Proveedores | cotizaciones | **COT** | EDU-0017 |

El inicio y cierre de sesión no constituyen un módulo funcional: están cubiertos por RNF-0006. Las pantallas de autenticación que se diseñen usan el prefijo **USR**, por operar sobre la misma entidad.

La pantalla **Configuración** tampoco es un módulo funcional: es transversal y usa el prefijo **CFG**, sin educción (DEC-147). Los módulos siguen siendo trece.

---

## 3. Tipos de componente

| Tipo de componente | Prefijo |
| --- | --- |
| Página | PAGE |
| Formulario | FRM |
| Panel | PNL |
| Modal | MDL |
| Tabla | TBL |
| Botón | BTN |
| Campo de texto | TXT |
| Área de texto | TXA |
| ComboBox | CMB |
| Checkbox | CHK |
| Etiqueta | LBL |
| Selector de fecha | **FEC** |
| Campo numérico | **NUM** |
| Campo de contraseña | **PWD** |
| Barra de búsqueda | SRH |
| Menú | MNU |
| Tarjeta | CRD |
| Gráfico | **GRF** |

Tres tipos se incorporan en esta versión. **FEC** ya se usaba en `DOC-FEC-FECHA-EMISION` sin estar documentado. **NUM** distingue los campos que solo admiten valores numéricos, que en WPF requieren validación y formato distintos a un TextBox común. **PWD** corresponde al control PasswordBox de WPF, que enmascara el contenido y no expone el texto en claro; usar TXT para una contraseña contradice el atributo de seguridad de RNF-0006. **GRF** identifica un gráfico de datos, como `REP-GRF-VENTAS-PERIODO` (DEC-124).

**LBL** se reserva para valores calculados o generados por el sistema que el usuario no edita, como `VEN-LBL-MONTO-TOTAL` o `INV-LBL-ID-PRODUCTO`.

**MNU** identifica cada botón del menú de la ventana principal como `<MOD>-MNU-MODULO`, con el prefijo oficial del módulo que abre (DEC-105). La barra de módulos no lleva identificador y la ventana principal no tiene prefijo propio (DEC-103). El botón del módulo abierto se marca con el fondo y el texto que fija el estilo (sección 4.3), en negrita, y con el estado «Abierto» para UI Automation.

### 3.1 Regla de correspondencia con el tipo del dato

El tipo del componente no se elige por criterio visual: lo determina el tipo del campo en el Diccionario de Datos v03.00 y el control que le corresponde en WPF según el stack definido en RNF-0008.

| Tipo lógico del dato | SQL Server 2025 Express | Tipo en C# / .NET 10 LTS | Control WPF | Prefijo |
| --- | --- | --- | --- | --- |
| Número entero | `INT` | `int` | TextBox con validación numérica | **NUM** |
| Importe monetario | `DECIMAL(10,2)` | `decimal` | TextBox con formato de moneda | **NUM** |
| Texto corto | `NVARCHAR(n)` | `string` | TextBox | **TXT** |
| Texto extenso | `NVARCHAR(MAX)` | `string` | TextBox multilínea | **TXA** |
| Fecha | `DATE` | `DateOnly` o `DateTime` | DatePicker | **FEC** |
| Fecha y hora | `DATETIME2` | `DateTime` | DatePicker, o solo lectura si la asigna el sistema | **FEC** o **LBL** |
| Valor lógico | `BIT` | `bool` | CheckBox | **CHK** |
| Dominio cerrado de valores | `NVARCHAR(n)` con CHECK | `string` o `enum` | ComboBox | **CMB** |
| Referencia a otra entidad | `INT` con clave foránea | `int` | ComboBox | **CMB** |
| Contraseña | `NVARCHAR(255)` con hash | `string` | PasswordBox | **PWD** |
| Valor calculado o autogenerado | no se captura | según el cálculo | TextBlock | **LBL** |

Dos consecuencias prácticas de esta regla:

- Un campo con dominio cerrado (`rol`, `estado`, `motivo_devolucion`, `tipo_restriccion`, y todos los campos de estado) se captura siempre con **CMB**, nunca escribiéndolo.
- Un campo que es clave foránea se captura con **CMB**, nunca como texto libre: la ilación necesita el identificador de la entidad, no su nombre.

### 3.2 Rótulos mostrados frente a literales almacenados (DEC-049)

Los valores de dominio cerrado se guardan sin tilde y se escriben igual en los `CHECK` y en los `enum` de C# (DEC-031): `'Automatico'`, `'Tecnico'`, `'Bloqueado por devolucion'`. La interfaz puede mostrar el mismo valor con tilde, por ejemplo «Automático», «Técnico» o «Bloqueado por devolución». La conversión vive en la capa de presentación: el nombre de un componente, la especificación y la base de datos usan siempre el literal almacenado.

### 3.3 Códigos visibles (DEC-048)

Un código visible es la presentación de un identificador, no un dato nuevo: no se guarda en una columna ni se captura. Se obtiene dando formato al identificador de la tabla. Los dígitos indicados son un mínimo; si el número los supera, se muestra completo.

| Código visible | Formato | Origen |
| --- | --- | --- |
| Medicamento | `PROD-` y `id_producto` con ceros a la izquierda, mínimo cinco dígitos (`PROD-00842`) | `TBL_PRODUCTOS.id_producto` |
| Venta | `VEN-`, año de `fecha_hora`, `-` y `id_venta` con ceros a la izquierda, mínimo tres dígitos (`VEN-2026-091`) | `TBL_REGISTRO_VENTAS` |
| Orden de devolución | `ORD-`, año de `fecha_creacion`, `-` y `id_devolucion` con ceros a la izquierda, mínimo tres dígitos (`ORD-2026-012`) | `TBL_ORDENES_DEVOLUCION` |

El «Código #» de Ventas muestra provisionalmente el `id_producto` con este formato (PEN-032).

---

## 4. Convención para artefactos de mockup

```
[ART]-[MKP]-[MODULO]-[NUMERO]
```

Cada módulo tiene **una sola pantalla**, `ART-MKP-<MODULO>-0001` (DEC-042, criterio C1). En ella conviven la tabla de registros, el formulario de creación, la consulta con sus filtros, la actualización y la confirmación de baja. Los números 0002, 0003 y 0004 de la convención anterior (consulta, actualización y modal de baja) se retiran: ninguna ilación ni especificación los cita, y lo que describían se resuelve dentro de la pantalla 0001. Si la especificación pide una consulta, una actualización o una baja que el mockup no muestra, manda la especificación (criterio C4) y el mockup no se rehace.

Cada componente tiene un identificador único dentro de la pantalla (criterio C2).

### 4.1 Artefactos transversales (DEC-047)

Los artefactos que no pertenecen a un solo módulo se citan con su propio nombre:

| Artefacto | Qué es |
| --- | --- |
| `ART-MKP-CONFIRM-0001` | Plantilla común de los modales de confirmación. Cada módulo usa sus propios identificadores y textos (`<MOD>-MDL-CONFIRMAR-ELIMINACION`, `<MOD>-TXT-MSJ`, `<MOD>-BTN-CONFIRMAR-SI`, `<MOD>-BTN-CONFIRMAR-NO`) según su especificación. Ventas la usa además para confirmar una restricción 'Bloqueante' (`VEN-MDL-CONFIRMAR-RESTRICCION`, DEC-131). |
| `DOC-MDL-PREVISUALIZAR-COMPROBANTE` | Vista previa del comprobante. Es parte de `ART-MKP-DOC-0001` (criterio C1) y se cita junto con él. |

Un **asterisco** en un identificador del mockup significa «ID propuesto por diseño»: el equipo lo incorpora a esta guía o lo reemplaza por el de la especificación.

### 4.2 Fuentes de los mockups (DEC-054)

Los PNG están en `diseno/Mockups/` y las fuentes HTML en `diseno/Mockups/fuente/`; cada fuente se llama igual que su PNG. El PNG manda en lo aprobado, el HTML manda en la grafía de los identificadores y la especificación manda sobre ambos. Las diferencias entre PNG y HTML no obligan a rehacer ninguno.

### 4.3 Identidad visual (DEC-127, DEC-147)

Los mockups mandan en la disposición y el contenido de cada pantalla; esta sección manda en el aspecto, los títulos y el rótulo «Actualizar». El aspecto está en `src/FarmasilApp.Vista/Comun/`: `Colores/` tiene los colores de cada estilo; `Estilos.xaml`, las medidas; `Piezas.xaml`, la forma de cada pieza, y `Logos.xaml`, los dos logos. Una vista usa las piezas sin fijar colores, altos ni márgenes propios de ellas.

**Colores**

Hay cinco estilos: Gris, Azul y blanco, Violeta Reumed, Turquesa y Marrón, cada uno en claro y en oscuro. El predeterminado es Violeta Reumed claro. La tabla muestra los pinceles principales en claro / oscuro; todos los valores están en `Colores/`.

| Uso | Pincel | Gris | Azul y blanco | Violeta Reumed | Turquesa | Marrón |
| --- | --- | --- | --- | --- | --- | --- |
| Botón principal | `PincelMarca` | `#475569` / `#CBD5E1` | `#0D6EFD` / `#2563EB` | `#6D28D9` / `#7C3AED` | `#0F766E` / `#0D8078` | `#8A4B1F` / `#A65F2B` |
| Foco, pestaña abierta y borde de lo elegido | `PincelMarcaFuerte` | `#334155` / `#E2E8F0` | `#0A58CA` / `#93C5FD` | `#5B21B6` / `#C4B5FD` | `#115E59` / `#7FE3D8` | `#6F3A16` / `#EBBE98` |
| Fila o tarjeta elegida | `PincelSeleccion` | `#DDE2EA` / `#3D4757` | `#DBEAFE` / `#1F3B68` | `#EDE4FF` / `#3E2E66` | `#CFF0EC` / `#174A47` | `#F3E4D6` / `#523925` |
| Borde de un campo | `PincelBordeCampo` | `#7F8998` / `#8791A1` | `#8290A5` / `#7C8CA5` | `#8E84A6` / `#8D82A8` | `#7B9694` / `#76908F` | `#9A8573` / `#957F6D` |
| Menú | `PincelMenuFondo` | `#DDE1E7` / `#111419` | `#0A58CA` / `#0C1C38` | `#4C1D95` / `#1D1136` | `#115E59` / `#0A2524` | `#5C3317` / `#24160C` |

Reglas:

- Los colores de estado, solo en `EstiloTextoEstado` (DEC-095), y los de peligro son iguales en los cinco estilos; en oscuro solo cambia su tono. El rojo lleno, `#DC2626`, no cambia.
- Los pinceles se piden con `DynamicResource`, para que la pantalla cambie sin reiniciar. Los diez diccionarios definen las mismas claves.
- Todo texto cumple un contraste de 4,5:1, salvo el de lo deshabilitado.
- Las series de los gráficos y los PDF no siguen el estilo.
- El punto celeste de los logos no cambia.

**Medidas:** Segoe UI 13; título de pantalla 24 y de ficha 16; botones y campos de 34 de alto; ficha, tabla y modal con esquinas de 12, y campos de 8.

| Pieza | Estilo | Cuándo se usa |
| --- | --- | --- |
| Botón principal, azul lleno | `EstiloBotonPrincipal` | Crea, registra, emite, exporta o guarda |
| Botón blanco con borde | El de todo botón | Lo demás: buscar, actualizar, limpiar, quitar una línea sin guardar |
| Botón de borde rojo | `EstiloBotonBaja` | Da de baja, elimina, anula o desactiva algo guardado |
| Botón rojo lleno | `EstiloBotonConfirmarSi` | Solo confirma la acción en un modal |
| Fila de botones | `EstiloFilaBotones` | Bajo la tabla, en este orden: crear, actualizar, guardar cambios, baja y limpiar. Baja de línea si no cabe |
| Ficha | `EstiloFicha`, `EstiloTituloFicha` | Agrupa los campos de un registro |
| Tarjeta | `EstiloTarjeta` | Un registro elegible de VEN, DOC y DEV (DEC-096) |
| Píldora | `EstiloTextoEstado` | Celda de estado o de tipo, como `CellStyle` de su columna |
| Texto completo | `EstiloTextoCompleto` | Celda que pasa a otra línea: medicamento y lote. Las demás se cortan y muestran el texto en un tooltip |

El título de cada pantalla es el nombre de su módulo en el menú.

---

## 5. Convención para funciones del CRUD

Para que los nombres sean predecibles, la función de los componentes que implementan cada fase se estandariza así:

| Fase | Botón principal | Confirmación |
| --- | --- | --- |
| Crear | `<MOD>-BTN-CREAR-<ENTIDAD>` | El propio botón de crear confirma la operación |
| Leer | `<MOD>-BTN-LEER-<ENTIDAD>` | No aplica |
| Actualizar | `<MOD>-BTN-ACTUALIZAR-<ENTIDAD>` | `<MOD>-BTN-CONFIRMAR-ACTUALIZACION` |
| Eliminar | `<MOD>-BTN-ELIMINAR-<ENTIDAD>` | `<MOD>-MDL-CONFIRMAR-ELIMINACION` con `<MOD>-BTN-CONFIRMAR-SI` y `<MOD>-BTN-CONFIRMAR-NO` |

`<MOD>-BTN-CONFIRMAR-ACTUALIZACION`, con el rótulo «Guardar cambios», es el segundo paso de la actualización en todos los módulos (DEC-046). El texto que se muestra dentro de un modal se nombra `<MOD>-TXT-MSJ`. La tabla principal de registros del módulo se nombra `<MOD>-TBL-<ENTIDAD-EN-PLURAL>`.

**Buscadores y filtros de consulta (DEC-061).** El campo de texto con el que se busca por uno o varios atributos es del tipo SRH y se nombra `<MOD>-SRH-<ENTIDAD o CAMPO>` (`INV-SRH-PRODUCTO`, `LOT-SRH-NUMERO-LOTE`). Los filtros de lista cerrada se nombran `<MOD>-CMB-FILTRO-<CAMPO>` (`INV-CMB-FILTRO-PROVEEDOR`). Ninguno reutiliza un control de captura o edición, que conserva su propio identificador.

**Lista de tarjetas y tabla (DEC-062).** Cuando una pantalla muestra los registros en tarjetas además de la tabla, el contenedor de las tarjetas se nombra `<MOD>-PNL-<COLECCIÓN>`, cada tarjeta `<MOD>-CRD-<ENTIDAD>` y su botón de selección, si lo tiene, `<MOD>-BTN-SELECCIONAR-<ENTIDAD>`. Los textos dentro de la tarjeta no llevan identificador propio, y `<MOD>-TBL-…` identifica solo la tabla. Donde hay tarjetas, las especificaciones de consulta cargan ambas listas, y la selección, en tarjeta o en fila, carga la ficha. Desde DEC-096 solo VEN, DOC y DEV muestran tarjetas, porque en ellas cumplen una función distinta de la tabla; en USR, PRV, INV, LOT, PAG, RES y ALV la tabla es la única lista y la selección de una fila carga la ficha.

**Limpiar la ficha (DEC-097, DEC-120).** Las pantallas de mantenimiento de USR, PRV, INV, LOT, PAG, RES, ALV, DEV, REA y COT tienen el botón `<MOD>-BTN-LIMPIAR-<ENTIDAD>`, con el rótulo «Limpiar» y la misma entidad que su botón de crear: `USR-BTN-LIMPIAR-USUARIO`, `PRV-BTN-LIMPIAR-PROVEEDOR`, `INV-BTN-LIMPIAR-PRODUCTO`, `LOT-BTN-LIMPIAR-LOTE`, `PAG-BTN-LIMPIAR-METODO`, `RES-BTN-LIMPIAR-RESTRICCION`, `ALV-BTN-LIMPIAR-ALERTA`, `DEV-BTN-LIMPIAR-DEVOLUCION`, `REA-BTN-LIMPIAR-ITEM` y `COT-BTN-LIMPIAR-COTIZACION`. INV tiene además `INV-BTN-LIMPIAR-ACCION`, para la ficha de la acción terapéutica (DEC-136). Quita la selección, vacía la ficha, descarta los cambios no guardados y vuelve a habilitar la creación, sin confirmación y sin escribir en la base. Es un control de la pantalla, no una operación: las especificaciones no lo citan. DOC no lo tiene (DEC-077). En VEN, `VEN-BTN-LIMPIAR-VENTA` se ve solo mientras se actualiza una venta registrada: descarta los cambios y vuelve a una venta nueva; no vacía la venta en curso (DEC-118). En REP, `REP-BTN-LIMPIAR-REPORTE` se ve solo mientras se modifica un reporte guardado: sale de la edición sin guardar (DEC-124).

---

## 6. Inventario de componentes por módulo

### Módulo 9 — Usuarios (USR) · nuevo

| Componente | Tipo | Función | Mockup |
| --- | --- | --- | --- |
| USR-TBL-USUARIOS | Tabla | Tabla de cuentas: nombre de usuario, rol y estado. Es la única lista de la consulta (DEC-096): seleccionar una fila carga la ficha. No muestra el identificador, que se conserva como clave de selección (DEC-068), y nunca muestra la contraseña. | ART-MKP-USR-0001 |
| USR-TXT-NOMBRE-USUARIO | Campo de texto | Nombre de usuario para el inicio de sesión. Único. Es el campo de la ficha; la búsqueda de la consulta es **USR-SRH-USUARIO**. | ART-MKP-USR-0001 |
| USR-PWD-CONTRASENA | Campo de contraseña | Contraseña, con el contenido enmascarado. En el formulario de actualización se muestra vacío: si no se completa, la contraseña vigente se conserva. | ART-MKP-USR-0001 |
| USR-CMB-ROL | ComboBox | Rol de la cuenta: 'Administrador' o 'Tecnico'. Es el campo de la ficha; el filtro de la consulta es **USR-CMB-FILTRO-ROL**. | ART-MKP-USR-0001 |
| USR-CMB-ESTADO-USUARIO | ComboBox | Estado de la cuenta: 'Activo' o 'Inactivo'. | ART-MKP-USR-0001 |
| USR-SRH-USUARIO | Barra de búsqueda | Búsqueda de cuentas por nombre de usuario (DEC-061). Se mantiene separada de **USR-TXT-NOMBRE-USUARIO**, usado en la ficha. | ART-MKP-USR-0001 |
| USR-CMB-FILTRO-ROL | ComboBox | Filtro opcional de consulta por rol. Se mantiene separado de **USR-CMB-ROL**, usado en la ficha. | ART-MKP-USR-0001 |
| USR-BTN-CREAR-USUARIO | Botón | Valida y registra la cuenta nueva. | ART-MKP-USR-0001 |
| USR-BTN-LEER-USUARIO | Botón | Ejecuta la búsqueda por nombre de usuario o rol. | ART-MKP-USR-0001 |
| USR-BTN-ACTUALIZAR-USUARIO | Botón | Abre el formulario de actualización de la cuenta seleccionada. | ART-MKP-USR-0001 |
| USR-BTN-CONFIRMAR-ACTUALIZACION | Botón | Guarda los cambios de la cuenta. | ART-MKP-USR-0001 |
| USR-BTN-ELIMINAR-USUARIO | Botón | Inicia la baja de la cuenta seleccionada. | ART-MKP-USR-0001 |
| USR-MDL-CONFIRMAR-ELIMINACION | Modal | Confirmación de la baja. | ART-MKP-USR-0001 |
| USR-TXT-MSJ | Campo de texto | Mensaje del modal. | ART-MKP-USR-0001 |
| USR-BTN-CONFIRMAR-SI | Botón | Confirma la baja. | ART-MKP-USR-0001 |
| USR-BTN-CONFIRMAR-NO | Botón | Cancela la baja. | ART-MKP-USR-0001 |
| USR-FRM-INICIO-SESION | Formulario | Pantalla de inicio de sesión (RNF-0006, condición 1; DEC-012). Contiene el logo «botica reumed» sobre el fondo del estilo y una tarjeta con el título «:RE umed», el usuario, la contraseña, el motivo del rechazo y el botón de ingreso (DEC-147, DEC-150). | Sin mockup (pantalla mínima, DEC-080) |
| USR-TXT-USUARIO-SESION | Campo de texto | Nombre de usuario con el que se inicia sesión. Es distinto de **USR-TXT-NOMBRE-USUARIO**, que es el campo de la ficha de cuentas. | Sin mockup (pantalla mínima, DEC-080) |
| USR-PWD-CONTRASENA-SESION | Campo de contraseña | Contraseña con la que se inicia sesión, con el contenido enmascarado. Es distinta de **USR-PWD-CONTRASENA**, que es la de la ficha. Se borra después de cada intento. | Sin mockup (pantalla mínima, DEC-080) |
| USR-BTN-INICIAR-SESION | Botón | Verifica el usuario y la contraseña contra el hash con sal y el estado de la cuenta, y abre la sesión con el rol de la cuenta. | Sin mockup (pantalla mínima, DEC-080) |
| USR-LBL-ERROR-SESION | Etiqueta | Motivo del rechazo del inicio de sesión («Usuario o contraseña incorrectos.» o «La cuenta está inactiva. Consulte con un administrador.»); vacía si no hay rechazo. | Sin mockup (pantalla mínima, DEC-080) |
| USR-BTN-VER-CONTRASENA-SESION | Botón | Botón del ojo junto a **USR-PWD-CONTRASENA-SESION**: alterna entre la contraseña enmascarada y en claro. Por defecto está enmascarada y vuelve a enmascararse después de cada intento. | Sin mockup (pantalla mínima, DEC-080) |
| USR-BTN-CERRAR-SESION | Botón | Borra la sesión, vacía el menú y vuelve a la pantalla de inicio de sesión. Está en la barra de menú de la ventana principal y solo se ve con sesión. | Sin mockup (pantalla mínima, DEC-080) |
| USR-MNU-MODULO | Menú | Botón del menú de la ventana principal que abre el módulo; visible según el rol (DEC-075). El del módulo abierto se marca (DEC-105) | Ventana principal (sin mockup) |

### Configuración (CFG) · transversal

| Componente | Tipo | Función | Mockup |
| --- | --- | --- | --- |
| CFG-FRM-CONFIGURACION | Formulario | Pantalla para elegir el aspecto de la aplicación. Solo del Administrador (DEC-147). Si a la base le falta la tabla de configuración, lo avisa y deshabilita las tarjetas, el modo oscuro y los dos botones (DEC-148). | Sin mockup (DEC-147) |
| CFG-CRD-ESTILO | Tarjeta | Cada uno de los cinco estilos, con una miniatura de la ventana en el modo marcado. | Sin mockup (DEC-147) |
| CFG-CHK-MODO-OSCURO | Checkbox | Usa la variante oscura del estilo elegido. | Sin mockup (DEC-147) |
| CFG-BTN-GUARDAR | Botón | «Guardar cambios»: guarda el estilo y el modo, y los aplica al momento. | Sin mockup (DEC-147) |
| CFG-BTN-RESTABLECER | Botón | «Restablecer»: vuelve a Violeta Reumed claro, lo guarda y lo aplica. | Sin mockup (DEC-147) |
| CFG-MNU-MODULO | Menú | Botón cuadrado con el ícono de engranaje, al pie de la barra, a la derecha de **USR-BTN-CERRAR-SESION** (DEC-149). Su nombre accesible y su tooltip son «Configuración». Se marca con la pantalla abierta (DEC-105). El Técnico lo ve deshabilitado, con el motivo (DEC-075). | Sin mockup (DEC-147) |

### Módulo 10 — Proveedores (PRV) · nuevo

| Componente | Tipo | Función | Mockup |
| --- | --- | --- | --- |
| PRV-TBL-PROVEEDORES | Tabla | Resultado de la consulta: RUC, razón social, teléfono y estado. El identificador es la clave de selección y no se muestra. Es la única lista de la consulta (DEC-096): seleccionar una fila carga la ficha. | ART-MKP-PRV-0001 |
| PRV-SRH-PROVEEDOR | Barra de búsqueda | Criterio único de consulta: RUC exacto o parte de la razón social. Se mantiene separado de **PRV-TXT-RUC** y **PRV-TXT-RAZON-SOCIAL**, usados en la ficha. | ART-MKP-PRV-0001 |
| PRV-CMB-FILTRO-ESTADO | ComboBox | Filtro opcional de consulta por estado: 'Activo' o 'Inactivo'. Se mantiene separado de **PRV-CMB-ESTADO-PROVEEDOR**, usado en la ficha. | ART-MKP-PRV-0001 |
| PRV-TXT-RUC | Campo de texto | RUC de la empresa en la ficha. Once dígitos numéricos, único. | ART-MKP-PRV-0001 |
| PRV-TXT-RAZON-SOCIAL | Campo de texto | Nombre legal de la droguería o distribuidora, en la ficha. | ART-MKP-PRV-0001 |
| PRV-TXT-TELEFONO | Campo de texto | Teléfono de contacto, en la ficha. Opcional. | ART-MKP-PRV-0001 |
| PRV-CMB-ESTADO-PROVEEDOR | ComboBox | Estado del proveedor en la ficha: 'Activo' o 'Inactivo'. | ART-MKP-PRV-0001 |
| PRV-BTN-CREAR-PROVEEDOR | Botón | Valida y registra el proveedor nuevo. | ART-MKP-PRV-0001 |
| PRV-BTN-LEER-PROVEEDOR | Botón | Ejecuta la consulta con **PRV-SRH-PROVEEDOR** y **PRV-CMB-FILTRO-ESTADO**. | ART-MKP-PRV-0001 |
| PRV-BTN-ACTUALIZAR-PROVEEDOR | Botón | Carga en la ficha el proveedor seleccionado e inicia su edición. | ART-MKP-PRV-0001 |
| PRV-BTN-CONFIRMAR-ACTUALIZACION | Botón | «Guardar cambios»: guarda los cambios del proveedor (DEC-046). No aparece en el mockup; lo exige ESP-0039. | ART-MKP-PRV-0001 |
| PRV-BTN-ELIMINAR-PROVEEDOR | Botón | Inicia la baja del proveedor seleccionado. | ART-MKP-PRV-0001 |
| PRV-MDL-CONFIRMAR-ELIMINACION | Modal | Confirmación de la baja. | ART-MKP-PRV-0001 |
| PRV-TXT-MSJ | Campo de texto | Mensaje del modal. | ART-MKP-PRV-0001 |
| PRV-BTN-CONFIRMAR-SI | Botón | Confirma la baja. | ART-MKP-PRV-0001 |
| PRV-BTN-CONFIRMAR-NO | Botón | Cancela la baja. | ART-MKP-PRV-0001 |
| PRV-MNU-MODULO | Menú | Botón del menú de la ventana principal que abre el módulo; visible según el rol (DEC-075). El del módulo abierto se marca (DEC-105) | Ventana principal (sin mockup) |

### Correcciones de tipo aplicadas

Al contrastar cada componente contra el tipo de su campo aparecieron estas incoherencias, ya corregidas en las ilaciones.

| Nombre anterior | Nombre corregido | Campo y tipo | Motivo |
| --- | --- | --- | --- |
| ALV-CMB-LOTE-DEFECTUOSO | **ALV-CHK-LOTE-DEFECTUOSO** | `es_lote_defectuoso BIT` | Un valor lógico se marca, no se elige de una lista. |
| ALV-CMB-ALERTA-DIGEMID | **ALV-TXT-ALERTA-DIGEMID** | `alerta_digemid NVARCHAR(100)` | Es el código de una resolución sanitaria, texto libre sin dominio cerrado. |
| ALV-TXT-PRODUCTO-ALERTA | **ALV-CMB-PRODUCTO-ALERTA** | `id_producto` para el bloqueo | ILA-0014 debe bloquear el producto afectado, y para eso necesita su identificador, no un nombre escrito a mano. |
| VEN-TXT-CANTIDAD-VENTA | **VEN-NUM-CANTIDAD-VENTA** | `cantidad INT` | Valor numérico. |
| INV-TXT-PRECIO-PRODUCTO | **INV-NUM-PRECIO-PRODUCTO** (retirado) | `precio_venta DECIMAL(10,2)` | Importe monetario. Se retira con DEC-135: el precio es de la remesa (**LOT-NUM-PRECIO-UNIDAD**). |
| INV-TXT-ACCION-TERAPEUTICA | **INV-PNL-ACCIONES-PRODUCTO** | `TBL_PRODUCTOS_ACCIONES` | Un medicamento tiene varias acciones, que se marcan de una lista (DEC-136). El anterior se retira y no se reutiliza. |
| INV-TXT-STOCK-PRODUCTO | **INV-NUM-STOCK-PRODUCTO** | `stock_actual INT` | Valor numérico. |
| INV-TXT-ID-PRODUCTO (en alta y actualización) | **INV-LBL-ID-PRODUCTO** | `id_producto` autoincremental | El identificador lo genera el motor; el usuario no lo escribe. En la consulta, el antiguo campo separado por identificador se sustituye por **INV-SRH-PRODUCTO**, que permite buscar por identificador o nombre (issue #72, DEC-042 C2-C3). |
| INV-TXT-BUSQUEDA-PRODUCTO | **INV-SRH-PRODUCTO** | búsqueda por `id_producto` o `nombre` | El buscador de texto es del tipo SRH, no TXT (DEC-061). |
| LOT-TXT-FILTRO-NUMERO-LOTE | **LOT-SRH-NUMERO-LOTE** | búsqueda por `numero_lote` | El buscador de texto es del tipo SRH, no TXT (DEC-061). |
| DOC-TXT-MONTO-TOTAL | **DOC-LBL-MONTO-TOTAL** | derivado de `monto_total` | Se recupera de la venta; no se captura. |
| USR-TXT-CONTRASENA | **USR-PWD-CONTRASENA** | `contrasena NVARCHAR(255)` | PasswordBox, por RNF-0006. |
| RES-TXT-MOTIVO-ADVERTENCIA | **RES-TXA-MOTIVO-ADVERTENCIA** | `motivo_advertencia NVARCHAR(MAX)` | Texto extenso. |
| Campos de fecha con prefijo TXT | **FEC** | `DATE` | DatePicker. |
| VEN-TXT-FECHA-VENTA (en el alta) | **VEN-LBL-FECHA-VENTA** | `fecha_hora DATETIME2` | La asigna el sistema al confirmar la venta. En la consulta se conserva VEN-FEC-FECHA-VENTA como filtro. |

### Componentes que faltaban por completo

`TBL_DETALLE_DEVOLUCION.cantidad_devolver` está declarado NOT NULL y `TBL_ORDENES_DEVOLUCION.comentario` es obligatorio cuando el motivo es la depuración de un error, pero ninguna ilación los capturaba: la orden se registraba sin decir cuántas unidades se devuelven. Se incorporaron **DEV-NUM-CANTIDAD-DEVOLVER** y **DEV-TXA-COMENTARIO**.

### Módulo 2 — Inventario (INV) · códigos de barras

| Componente | Tipo | Función | Mockup |
| --- | --- | --- | --- |
| INV-TBL-CODIGOS-BARRAS | Tabla | Códigos de barras del producto seleccionado, con su tipo y su marca (DEC-137). Los dos roles la consultan. | Sin mockup |
| INV-TXT-CODIGO-BARRAS | Campo de texto | Código elegido en la tabla, para corregirlo. No registra códigos nuevos: entran con la remesa. Solo el Administrador. | Sin mockup |
| INV-CMB-TIPO-CODIGO | ComboBox | Tipo del código elegido: Genérico o Comercial. Solo el Administrador. | Sin mockup |
| INV-TXT-MARCA-CODIGO | Campo de texto | Marca o laboratorio del código elegido. Solo el Administrador. | Sin mockup |
| INV-BTN-ACTUALIZAR-CODIGO | Botón | «Guardar código»: corrige el código, el tipo y la marca, no el medicamento. Solo el Administrador. | Sin mockup |
| INV-BTN-ELIMINAR-CODIGO | Botón | «Quitar código»: lo borra después de confirmar. Las remesas no cambian. Solo el Administrador. | Sin mockup |

### Módulo 2 — Inventario (INV) · acciones terapéuticas

Inventario tiene dos pestañas (DEC-136, con el patrón de DEC-122). Cambiar de pestaña no descarta lo escrito en la otra.

| Componente | Tipo | Función | Mockup |
| --- | --- | --- | --- |
| INV-PNL-PRODUCTOS | Pestaña | «Productos»: la consulta, la ficha y los códigos de barras. | Sin mockup |
| INV-PNL-ACCIONES-TERAPEUTICAS | Pestaña | «Acciones terapéuticas». El Técnico la ve deshabilitada, con el motivo (DEC-075). | Sin mockup |
| INV-PNL-ACCIONES-PRODUCTO | Lista de casillas | Acciones del producto en su ficha: las activas y las inactivas que ya tiene, con las elegidas primero al cargarla. Escribir una letra lleva a la acción que empieza por ella. Con la ficha de solo lectura muestra solo las que tiene. | Sin mockup |
| INV-CHK-ACCION-PRODUCTO | CheckBox | Marca una acción. Se repite, una por acción de **INV-PNL-ACCIONES-PRODUCTO**. | Sin mockup |
| INV-CMB-FILTRO-ESTADO-ACCION | ComboBox | Filtro opcional por estado: Todos, Activo o Inactivo. | Sin mockup |
| INV-SRH-ACCION | Barra de búsqueda | Parte del nombre de la acción, sin distinguir mayúsculas ni tildes. | Sin mockup |
| INV-BTN-LEER-ACCION | Botón | «Buscar»: ejecuta la consulta de ESP-0054. | Sin mockup |
| INV-TBL-ACCIONES-TERAPEUTICAS | Tabla | Nombre, estado y número de medicamentos que tienen cada acción; seleccionar una fila carga la ficha. | Sin mockup |
| INV-TXT-NOMBRE-ACCION | Campo de texto | Nombre de la acción. No admite punto y coma. | Sin mockup |
| INV-CMB-ESTADO-ACCION | ComboBox | Estado de la acción: Activo o Inactivo. | Sin mockup |
| INV-BTN-CREAR-ACCION | Botón | «Crear acción»: registra la acción de la ficha (ESP-0053). | Sin mockup |
| INV-BTN-ACTUALIZAR-ACCION | Botón | «Actualizar acción»: habilita la ficha de la acción elegida (ESP-0055). | Sin mockup |
| INV-BTN-CONFIRMAR-ACTUALIZACION-ACCION | Botón | «Guardar cambios». Lleva la entidad porque **INV-BTN-CONFIRMAR-ACTUALIZACION** es el de la ficha del producto, en la misma pantalla. | Sin mockup |
| INV-BTN-ELIMINAR-ACCION | Botón | «Desactivar»: cambia el estado a Inactivo después de confirmar en **INV-MDL-CONFIRMAR-ELIMINACION** (ESP-0056). No borra. | Sin mockup |
| INV-BTN-LIMPIAR-ACCION | Botón | «Limpiar»: vacía la ficha de la acción. | Sin mockup |

### Módulo 11 — Lotes (LOT) · nuevo

| Componente | Tipo | Función | Mockup |
| --- | --- | --- | --- |
| LOT-TBL-LOTES | Tabla | Listado de remesas: medicamento, número de lote, tipo, marca, vencimiento, stock en unidades, estado, precio por unidad (DEC-135) y ganancia por unidad, con la etiqueta «Mayor ganancia» (DEC-144). Es la única lista de la consulta (DEC-096): seleccionar una fila carga la ficha. | ART-MKP-LOT-0001 |
| LOT-TXT-CODIGO-BARRAS | Campo de texto | Código de barras de la caja, opcional. El lector lo escribe y manda Enter: un código conocido propone medicamento, tipo y marca, y, en una remesa nueva, las presentaciones y los precios de la última de esa marca, nunca el costo; uno nuevo se registra con la remesa (DEC-135, DEC-137). | Sin mockup |
| LOT-CMB-PRODUCTO | ComboBox | Medicamento del catálogo al que pertenece la remesa. | ART-MKP-LOT-0001 |
| LOT-CMB-TIPO-MEDICAMENTO | ComboBox | Tipo de la remesa (`TBL_LOTES.tipo_medicamento`): Genérico o Comercial. Obligatorio (DEC-137). | Sin mockup |
| LOT-CMB-MARCA | ComboBox editable | Marca o laboratorio de la remesa (`TBL_LOTES.marca`): ofrece las ya usadas en el medicamento y admite una nueva. Obligatoria si es Comercial (DEC-137). | Sin mockup |
| LOT-CMB-PROVEEDOR-LOTE | ComboBox | Proveedor de la remesa (`TBL_LOTES.id_proveedor`). Se alimenta del módulo 10 y es editable en la actualización (ILA-0043). | ART-MKP-LOT-0001 |
| LOT-TXT-NUMERO-LOTE | Campo de texto | Número de lote impreso por el laboratorio. Único por medicamento y marca (DEC-137). | ART-MKP-LOT-0001 |
| LOT-FEC-FECHA-VENCIMIENTO | Selector de fecha | Caducidad de esta remesa. | ART-MKP-LOT-0001 |
| LOT-NUM-STOCK-LOTE | Campo numérico | Existencias de la remesa, siempre en unidades: «Stock en unidades» (DEC-135). | ART-MKP-LOT-0001 |
| LOT-NUM-PRECIO-UNIDAD | Campo numérico | Precio al público de una unidad (`TBL_LOTES.precio_unidad`). Obligatorio; admite 0 (DEC-135). | Sin mockup |
| LOT-NUM-PRECIO-BLISTER | Campo numérico | «Blíster (S/)»: precio del blíster completo, si se vende así. Va junto con **LOT-NUM-UNIDADES-BLISTER** (DEC-135). | Sin mockup |
| LOT-NUM-UNIDADES-BLISTER | Campo numérico | Unidades que trae cada blíster de este lote, mayores que 1 (DEC-135). | Sin mockup |
| LOT-NUM-PRECIO-CAJA | Campo numérico | «Caja (S/)»: precio de la caja completa, si se vende así. Va junto con **LOT-NUM-UNIDADES-CAJA** (DEC-135). | Sin mockup |
| LOT-NUM-UNIDADES-CAJA | Campo numérico | Unidades que trae cada caja de este lote, mayores que 1 (DEC-135). | Sin mockup |
| LOT-NUM-COSTO-PAGADO | Campo numérico | «Pagado (S/)»: lo que se pagó por la compra. Opcional; va junto con **LOT-NUM-UNIDADES-COMPRADAS** (DEC-135). | Sin mockup |
| LOT-NUM-UNIDADES-COMPRADAS | Campo numérico | Unidades que trajo ese pago. Pueden no ser las que entran al stock (DEC-135). | Sin mockup |
| LOT-LBL-COSTO-UNITARIO | Etiqueta | Costo por unidad que tiene la remesa elegida, solo lectura. Al actualizarla, los dos campos anteriores empiezan vacíos y vacíos lo conservan (DEC-135). | Sin mockup |
| LOT-FEC-FECHA-INGRESO | Selector de fecha | Fecha de ingreso al almacén. | ART-MKP-LOT-0001 |
| LOT-CMB-ESTADO-LOTE | ComboBox | Estado de la remesa: 'Disponible', 'Bloqueado por devolucion' o 'Agotado'. Solo lectura en la ficha; se deriva de las existencias (DEC-010). | ART-MKP-LOT-0001 |
| LOT-CMB-FILTRO-PRODUCTO | ComboBox | Filtro de consulta por medicamento. Se mantiene separado de **LOT-CMB-PRODUCTO**, usado en captura y edición. | ART-MKP-LOT-0001 |
| LOT-SRH-NUMERO-LOTE | Barra de búsqueda | Búsqueda de consulta por número de lote. Se mantiene separado de **LOT-TXT-NUMERO-LOTE**, usado en captura y edición. | ART-MKP-LOT-0001 |
| LOT-CMB-FILTRO-ESTADO-LOTE | ComboBox | Filtro de consulta por estado de la remesa. Se mantiene separado de **LOT-CMB-ESTADO-LOTE**, usado para mostrar el estado de la remesa. | ART-MKP-LOT-0001 |
| LOT-BTN-CREAR-LOTE | Botón | Valida y registra la remesa nueva. | ART-MKP-LOT-0001 |
| LOT-BTN-LEER-LOTE | Botón | Ejecuta la búsqueda por medicamento, número de lote o estado. | ART-MKP-LOT-0001 |
| LOT-BTN-ACTUALIZAR-LOTE | Botón | Abre el formulario de actualización de la remesa seleccionada. | ART-MKP-LOT-0001 |
| LOT-BTN-CONFIRMAR-ACTUALIZACION | Botón | Guarda los cambios de la remesa. | ART-MKP-LOT-0001 |
| LOT-BTN-ELIMINAR-LOTE | Botón | Inicia la baja de la remesa seleccionada. | ART-MKP-LOT-0001 |
| LOT-MDL-CONFIRMAR-ELIMINACION | Modal | Confirmación de la baja. | ART-MKP-LOT-0001 |
| LOT-CMB-MOTIVO-BAJA | ComboBox | En el modal de la baja: Vencimiento, Deterioro, Retiro sanitario, Error de registro u Otro. Empieza sin elegir (DEC-138). | Sin mockup |
| LOT-TXT-DETALLE-BAJA | Campo de texto | En el modal de la baja: detalle del motivo, hasta 200 caracteres. Obligatorio con «Otro». **LOT-BTN-CONFIRMAR-SI** se habilita cuando los datos están completos (DEC-138). | Sin mockup |
| LOT-MDL-CONFIRMAR-SUMA | Modal | «Remesa ya registrada»: ofrece sumar las unidades a la remesa que ya existe. Dice cuántas hay y cuántas se suman, qué precios cambian, si conserva otro proveedor y si está bloqueada. Usa **LOT-TXT-MSJ**, **LOT-BTN-CONFIRMAR-SI** y **LOT-BTN-CONFIRMAR-NO** (DEC-135). | `ART-MKP-CONFIRM-0001` |
| LOT-TXT-MSJ | Campo de texto | Mensaje del modal. | ART-MKP-LOT-0001 |
| LOT-BTN-CONFIRMAR-SI | Botón | Confirma la baja. | ART-MKP-LOT-0001 |
| LOT-BTN-CONFIRMAR-NO | Botón | Cancela la baja. | ART-MKP-LOT-0001 |
| LOT-MNU-MODULO | Menú | Botón del menú de la ventana principal que abre el módulo; visible según el rol (DEC-075). El del módulo abierto se marca (DEC-105) | Ventana principal (sin mockup) |
| LOT-PNL-REMESAS | Pestaña | «Remesas»: la consulta y la ficha (DEC-138). | Sin mockup |
| LOT-PNL-HISTORIAL | Pestaña | «Historial»: los cambios de stock de la remesa elegida. El Técnico la ve deshabilitada, con el motivo (DEC-075, DEC-138). | Sin mockup |
| LOT-LBL-REMESA-HISTORIAL | Etiqueta | Remesa a la que pertenece el historial, o el aviso de que falta elegir una. | Sin mockup |
| LOT-TBL-MOVIMIENTOS | Tabla | Movimientos de la remesa, del más reciente al más antiguo: fecha, tipo, unidades con signo, stock que quedó, costo por unidad, motivo y usuario. | Sin mockup |

### Reasignación de componentes por la incorporación de lotes

| Componente | Antes | Ahora |
| --- | --- | --- |
| INV-TXT-NUMERO-LOTE | Módulo 2, formulario de producto | **Se retira.** Su función pasa a LOT-TXT-NUMERO-LOTE. |
| INV-FEC-FECHA-VENCIMIENTO | Módulo 2, formulario de producto | **Se retira.** Su función pasa a LOT-FEC-FECHA-VENCIMIENTO. |
| INV-NUM-STOCK-PRODUCTO | Módulo 2, formulario de producto | **Se retira.** Su función pasa a LOT-NUM-STOCK-LOTE. |
| VEN-CMB-LOTE-VENTA | No existía | **Nuevo.** Selección de la remesa de la que se descuenta, propuesta por defecto según el criterio FEFO. |
| ALV-CMB-PRODUCTO-ALERTA | Selección de medicamento | **ALV-CMB-LOTE-ALERTA.** La alerta se levanta sobre una remesa, no sobre el medicamento completo. |
| ALV-FEC-FECHA-VENCIMIENTO | Campo capturado | **ALV-LBL-FECHA-VENCIMIENTO.** Se obtiene de la remesa seleccionada y deja de escribirse. |
| ALV-TXT-PRODUCTO-ALERTA | Ya retirado en v03.00 | Sin cambios. |
| DEV-CMB-MEDICAMENTO | Selección de medicamento | **DEV-CMB-LOTE-DEVOLUCION.** El proveedor tramita la devolución por lote. |

El módulo 2 conserva únicamente los datos de catálogo del medicamento: nombre, acción terapéutica, proveedor, stock mínimo y estado. El precio pasó a la remesa (DEC-135).

### Componentes nuevos en módulos existentes

Los identificadores nuevos se organizan por módulo. En PAG, el mockup y las especificaciones usan los identificadores canónicos; la descripción e icono de cada método y el panel de previsualización no son requisitos aprobados y se consultan en PEN-036.

#### PAG

| Componente | Tipo | Función | Mockup afectado |
| --- | --- | --- | --- |
| PAG-TBL-METODOS-PAGO | Tabla | Tabla de métodos dentro de «Gestión CRUD». Es la única lista de la consulta (DEC-096): seleccionar una fila carga la ficha. | ART-MKP-PAG-0001 |
| PAG-SRH-METODO | Barra de búsqueda | Filtro opcional de consulta por coincidencia parcial en `nombre_metodo` (ESP-0018). Se mantiene separado de **PAG-TXT-METODO-PAGO**, usado en captura y edición. | ART-MKP-PAG-0001 |
| PAG-CMB-FILTRO-ESTADO | ComboBox | Filtro opcional de consulta por estado. Se mantiene separado de **PAG-CMB-ESTADO-METODO**, usado en captura y edición. | ART-MKP-PAG-0001 |
| PAG-BTN-LEER-METODO | Botón | Ejecuta la consulta con los filtros opcionales de nombre y estado. | ART-MKP-PAG-0001 |
| PAG-BTN-ACTUALIZAR-METODO | Botón | «Actualizar»: inicia la edición del método seleccionado. | ART-MKP-PAG-0001 |
| PAG-BTN-CONFIRMAR-ACTUALIZACION | Botón | «Guardar cambios» confirma la edición (DEC-046); se agrega al mockup en el #76. | ART-MKP-PAG-0001 |
| PAG-MNU-MODULO | Menú | Botón del menú de la ventana principal que abre el módulo; visible según el rol (DEC-075). El del módulo abierto se marca (DEC-105) | Ventana principal (sin mockup) |

#### VEN

| Componente | Tipo | Función | Mockup afectado |
| --- | --- | --- | --- |
| VEN-TBL-DETALLE-VENTA | Tabla | Líneas de la venta en curso, con las columnas Medicamento, Lote, Cantidad, Presentación (DEC-135), Precio unitario, Subtotal y Marca (DEC-137). Una línea se identifica por la remesa y la presentación. Identifica solo la tabla; el panel que la contiene es **VEN-PNL-DETALLE-VENTA** (DEC-051). Es el componente que hace visible la venta de varios productos. | ART-MKP-VEN-0001 |
| VEN-BTN-AGREGAR-PRODUCTO | Botón | Agrega el producto y la cantidad seleccionados como una línea del detalle. | ART-MKP-VEN-0001 |
| VEN-BTN-QUITAR-PRODUCTO | Botón | Retira del detalle la línea seleccionada. | ART-MKP-VEN-0001 |
| VEN-BTN-REDUCIR-CANTIDAD | Botón | «Quitar uno»: resta una presentación (una unidad, un blíster o una caja) a la línea seleccionada. Se deshabilita si solo le queda una; para retirarla está **VEN-BTN-QUITAR-PRODUCTO** (DEC-140, DEC-135). | ART-MKP-VEN-0001 |
| VEN-LBL-MONTO-TOTAL | Etiqueta | Suma calculada del detalle. No editable. | ART-MKP-VEN-0001 |
| VEN-PNL-CATALOGO | Panel | Vista del inventario: catálogo de los medicamentos que se pueden vender, con una tarjeta **VEN-CRD-PRODUCTO** por medicamento. Lo alimenta `ILotes.medicamentosVendibles()` (DEC-044, DEC-066). | ART-MKP-VEN-0001 |
| VEN-CRD-PRODUCTO | Tarjeta | Tarjeta de un medicamento vendible: nombre y precio por unidad de la remesa que propone FEFO (DEC-135). Sus textos no llevan identificador propio; la imagen y el visor 3D quedan fuera del alcance (PEN-027). | ART-MKP-VEN-0001 |
| VEN-BTN-SELECCIONAR-PRODUCTO | Botón | «Añadir» de la tarjeta: elige el medicamento y prepara la remesa FEFO con cantidad 1. No agrega la línea: eso lo hace **VEN-BTN-AGREGAR-PRODUCTO**, el único camino que valida (PEN-031). | ART-MKP-VEN-0001 |
| VEN-SRH-PRODUCTO | Barra de búsqueda | Búsqueda de medicamentos del catálogo por nombre (DEC-061). Filtra la selección de ESP-0001, no la consulta de ventas. | ART-MKP-VEN-0001 |
| VEN-CMB-FILTRO-ACCION-TERAPEUTICA | ComboBox | Filtro opcional del catálogo por acción terapéutica: muestra los medicamentos que la tienen entre las suyas (DEC-136). | ART-MKP-VEN-0001 |
| VEN-PNL-DETALLE-MEDICAMENTO | Panel | Detalle del medicamento elegido: nombre, acción terapéutica, precio por unidad y stock vendible (PEN-028), la remesa FEFO propuesta, la opción de elegir otra, la presentación y la cantidad. | ART-MKP-VEN-0001 |
| VEN-CMB-PRESENTACION-VENTA | ComboBox | Presentación en que se vende la remesa elegida: unidad, y blíster o caja si tienen precio, cada una con sus unidades. Empieza en la unidad. Debajo se ve el precio que se cobra (DEC-135). | Sin mockup |
| VEN-LBL-FECHA-VENCIMIENTO | Etiqueta | Fecha de vencimiento de la remesa elegida, solo lectura. Sustituye al selector de fecha que el mockup rotulaba **VEN-FEC-FECHA-VENTA**, que queda solo como filtro de la consulta (ESP-0002). | ART-MKP-VEN-0001 |
| VEN-PNL-DETALLE-VENTA | Panel | Detalle de la venta: tabla de líneas, monto total, método de pago y registro. Su rótulo es «Detalle de la venta» y sustituye a «Carrito de compras» (DEC-066). | ART-MKP-VEN-0001 |
| VEN-LBL-ADVERTENCIAS | Etiqueta | Área de los mensajes de vendibilidad y de restricción al agregar una línea (PEN-030). | ART-MKP-VEN-0001 |
| VEN-PNL-NUEVA-VENTA | Panel | Pestaña «Nueva venta»: el catálogo, el detalle del medicamento y el detalle de la venta en curso (DEC-066, DEC-067). No cambia con DEC-110. También carga la venta registrada que se actualiza, en lugar de la venta en curso (ESP-0003, DEC-118). Ningún tipo de la guía es una pestaña: el `TabItem` lleva un identificador de panel (DEC-110). | ART-MKP-VEN-0001 |
| VEN-PNL-VENTAS-REGISTRADAS | Panel | Pestaña «Ventas registradas»: la consulta de ESP-0002, con sus filtros, **VEN-TBL-REGISTRO-VENTAS** y **VEN-TBL-DETALLE-VENTA-REGISTRADA**. La primera vez que se abre, consulta sola con la fecha de hoy y «Todos» (DEC-128). Consultar no toca la venta en curso (DEC-110). Desde aquí se actualiza o se elimina la venta elegida (ESP-0003, ESP-0004). | ART-MKP-VEN-0001 |
| VEN-FEC-FECHA-VENTA | Selector de fecha | Filtro obligatorio de la consulta: el día de las ventas, como intervalo semiabierto (DEC-037). Al abrir la pantalla muestra el día de hoy. | ART-MKP-VEN-0001 |
| VEN-CMB-PRODUCTO-VENTA | ComboBox | Filtro opcional de la consulta: «Todos» y los medicamentos que tienen alguna venta, obtenidos con `ILotes.datosRemesas` (DEC-110). | ART-MKP-VEN-0001 |
| VEN-BTN-LEER-VENTA | Botón | «Consultar»: ejecuta la consulta de ventas registradas con la fecha y el medicamento elegidos (ESP-0002). | ART-MKP-VEN-0001 |
| VEN-TBL-REGISTRO-VENTAS | Tabla | Ventas encontradas por la consulta, con las columnas N.º de venta (código visible, DEC-048), Fecha y hora, Vendido por (usuario que registró la venta, DEC-131), Método de pago (también si está inactivo, DEC-140) y Monto total. Al registrar, actualizar o eliminar una venta, se repite la consulta ya hecha (ESP-0001, ESP-0003, ESP-0004). | ART-MKP-VEN-0001 |
| VEN-TBL-DETALLE-VENTA-REGISTRADA | Tabla | Líneas de la venta elegida en **VEN-TBL-REGISTRO-VENTAS**, de solo lectura, con las columnas de DEC-051 más Marca (DEC-137) y Presentación (DEC-135): Medicamento, Lote, Marca, Cantidad, Presentación, Precio unitario y Subtotal. Separada de **VEN-TBL-DETALLE-VENTA** para no pisar la venta en curso (DEC-110). | ART-MKP-VEN-0001 |
| VEN-BTN-CREAR-VENTA | Botón | «Registrar venta»: registra la venta en curso (ESP-0001). No se ve mientras se actualiza una venta registrada (DEC-118). | ART-MKP-VEN-0001 |
| VEN-BTN-ACTUALIZAR-VENTA | Botón | «Actualizar venta»: carga la venta elegida en **VEN-PNL-NUEVA-VENTA** para modificarla (ESP-0003). Solo el Administrador; deshabilitado, con el motivo, para el técnico y mientras ya se actualiza una venta (DEC-075, DEC-118). | ART-MKP-VEN-0001 |
| VEN-LBL-VENTA-EN-EDICION | Etiqueta | Venta que se actualiza, con su código visible: «Actualizando la venta VEN-2026-091». Se ve solo mientras se actualiza (DEC-118). | ART-MKP-VEN-0001 |
| VEN-BTN-CONFIRMAR-ACTUALIZACION | Botón | «Guardar cambios»: guarda la venta que se actualiza (ESP-0003). Ocupa el lugar de **VEN-BTN-CREAR-VENTA** mientras se actualiza (DEC-118). | ART-MKP-VEN-0001 |
| VEN-BTN-LIMPIAR-VENTA | Botón | «Limpiar»: descarta los cambios de la venta que se actualiza y vuelve a una venta nueva, sin confirmación. Se ve solo mientras se actualiza (DEC-097, DEC-118). | ART-MKP-VEN-0001 |
| VEN-BTN-ELIMINAR-VENTA | Botón | «Eliminar venta»: elimina la venta elegida y restituye su stock, tras confirmar en **VEN-MDL-CONFIRMAR-ELIMINACION** (ESP-0004). Solo el Administrador; se deshabilita igual que **VEN-BTN-ACTUALIZAR-VENTA**. | ART-MKP-VEN-0001 |
| VEN-MDL-CONFIRMAR-RESTRICCION | Modal | «Restricción de venta»: pide confirmar las restricciones 'Bloqueante' activas del medicamento al presionar **VEN-BTN-AGREGAR-PRODUCTO**, una sola vez por venta (ESP-0001, ESP-0003, DEC-131, DEC-140). Muestra la condición y el motivo de cada una. **VEN-BTN-CONFIRMAR-SI** agrega la línea y **VEN-BTN-CONFIRMAR-NO** no la agrega. | `ART-MKP-CONFIRM-0001` |
| VEN-MNU-MODULO | Menú | Botón del menú de la ventana principal que abre el módulo; visible según el rol (DEC-075). El del módulo abierto se marca (DEC-105) | Ventana principal (sin mockup) |

#### INV

| Componente | Tipo | Función | Mockup afectado |
| --- | --- | --- | --- |
| INV-TXT-STOCK-PRODUCTO | Campo de texto | Cantidad de unidades recibidas o disponibles. | ART-MKP-INV-0001 |
| INV-CMB-PROVEEDOR | ComboBox | Proveedor que abastece el producto. Se alimenta del módulo 10. | ART-MKP-INV-0001 |
| INV-SRH-PRODUCTO | Barra de búsqueda | Búsqueda única de productos por identificador o nombre. Sustituye los criterios separados de búsqueda. | ART-MKP-INV-0001 |
| INV-CMB-FILTRO-PROVEEDOR | ComboBox | Filtro opcional de consulta por proveedor. Se mantiene separado de **INV-CMB-PROVEEDOR**, usado en captura y edición. | ART-MKP-INV-0001 |
| INV-CMB-FILTRO-ACCION-TERAPEUTICA | ComboBox | Filtro opcional por acción terapéutica: muestra los productos que la tienen entre las suyas. Ofrece las que tiene algún producto, también las inactivas (DEC-136). | ART-MKP-INV-0001 |
| INV-MNU-MODULO | Menú | Botón del menú de la ventana principal que abre el módulo; visible según el rol (DEC-075). El del módulo abierto se marca (DEC-105) | Ventana principal (sin mockup) |

#### DEV

| Componente | Tipo | Función | Mockup afectado |
| --- | --- | --- | --- |
| DEV-PNL-ORDENES | Panel | Lista de órdenes en tarjetas: contiene una tarjeta **DEV-CRD-ORDEN** por orden (DEC-062). | ART-MKP-DEV-0001 |
| DEV-CRD-ORDEN | Tarjeta | Tarjeta de orden de devolución: código visible «ORD-AAAA-NNN» (DEC-048), proveedor, motivo, líneas, estado y fecha. Al seleccionarla se carga la ficha. | ART-MKP-DEV-0001 |
| DEV-CMB-FILTRO-PROVEEDOR | ComboBox | Filtro opcional de consulta por proveedor. Se mantiene separado de **DEV-CMB-PROVEEDOR**, usado en la ficha. | ART-MKP-DEV-0001 |
| DEV-SRH-ORDEN | Barra de búsqueda | Búsqueda de órdenes por número visible «ORD-AAAA-NNN» o número de lote (DEC-061). | ART-MKP-DEV-0001 |
| DEV-TBL-DETALLE-DEVOLUCION | Tabla | Medicamentos incluidos en la orden: producto, lote y cantidad a devolver. | ART-MKP-DEV-0001 |
| DEV-NUM-CANTIDAD-DEVOLVER | Campo numérico | Unidades físicas a devolver por cada línea de la orden. | ART-MKP-DEV-0001 |
| DEV-BTN-AGREGAR-LINEA | Botón | Agrega la remesa y la cantidad seleccionadas como línea al detalle de la orden. | ART-MKP-DEV-0001 |
| DEV-BTN-QUITAR-LINEA | Botón | Retira del detalle la línea seleccionada. | ART-MKP-DEV-0001 |
| DEV-CMB-ESTADO-ORDEN | ComboBox | Estado de la orden ('Pendiente', 'Completada') para la transición según EST-02. | ART-MKP-DEV-0001 |
| DEV-TXA-COMENTARIO | Área de texto | Observaciones de la orden. Obligatorio cuando el motivo es la depuración de un error. | ART-MKP-DEV-0001 |
| DEV-BTN-CONFIRMAR-ACTUALIZACION | Botón | «Guardar cambios»: confirma la edición de la orden en dos pasos (DEC-046). | ART-MKP-DEV-0001 |
| DEV-MNU-MODULO | Menú | Botón del menú de la ventana principal que abre el módulo; visible según el rol (DEC-075). El del módulo abierto se marca (DEC-105) | Ventana principal (sin mockup) |

#### ALV

| Componente | Tipo | Función | Mockup afectado |
| --- | --- | --- | --- |
| ALV-CMB-FILTRO-LOTE | ComboBox | Filtro opcional de consulta por lote con alertas, incluidos los retirados; se elige por número de lote, marca y medicamento (DEC-106, DEC-138). Va en la parte superior (ESP-0013). Se mantiene separado de **ALV-CMB-LOTE-ALERTA**, usado en la ficha sanitaria. | ART-MKP-ALV-0001 |
| ALV-CMB-FILTRO-ESTADO-VENCIMIENTO | ComboBox | Filtro de consulta: Vigentes (al inicio), que reúne las remesas por vencer y los retiros abiertos, Por vencer, Retirados o Cerrados (DEC-138). No modifica el umbral ni el estado de la remesa. | ART-MKP-ALV-0001 |
| ALV-CMB-LOTE-ALERTA | ComboBox | Remesa de la ficha sanitaria, con su lote, marca y medicamento (DEC-137). Solo lectura al modificar (DEC-035). | ART-MKP-ALV-0001 |
| ALV-LBL-FECHA-VENCIMIENTO | Etiqueta | Fecha de vencimiento de la remesa de la ficha; solo lectura. | ART-MKP-ALV-0001 |
| ALV-CHK-LOTE-DEFECTUOSO | Casilla | Indica exclusivamente defecto físico (`es_lote_defectuoso`). El bloqueo lo causa el registro de la alerta, no la casilla. | ART-MKP-ALV-0001 |
| ALV-TBL-ALERTAS-VENCIMIENTO | Tabla | Medicamento, lote, marca, vencimiento, defecto y origen; con Cerrados, la fecha y el usuario del cierre en lugar del origen (DEC-138). Es la única lista de la consulta (DEC-096): seleccionar una fila carga la ficha. | ART-MKP-ALV-0001 |
| ALV-BTN-VER-ALERTAS | Botón | En el aviso de vencimientos de la ventana principal (RNF-0010); abre Alertas de vencimiento. No ejecuta la consulta de ESP-0013 | Ventana principal (sin mockup) |
| ALV-MNU-MODULO | Menú | Botón del menú de la ventana principal que abre el módulo; visible según el rol (DEC-075). El del módulo abierto se marca (DEC-105) | Ventana principal (sin mockup) |

Modificar, confirmar y cerrar (**ALV-BTN-ELIMINAR-ALERTA**, «Cerrar alerta») se habilitan solo para el Administrador y para alertas registradas que sigan abiertas; para la Técnica quedan visibles y deshabilitados con el motivo (RNF-0006, DEC-075). La implementación en WPF usa estos identificadores en `AutomationProperties.AutomationId` (DEC-060).

#### DOC

| Componente | Tipo | Función | Mockup afectado |
| --- | --- | --- | --- |
| DOC-MNU-MODULO | Menú | Botón del menú de la ventana principal que abre el módulo; visible según el rol (DEC-075). El del módulo abierto se marca (DEC-105) | Ventana principal (sin mockup) |
| DOC-BTN-LIMPIAR-FILTROS-VENTA | Botón | «Limpiar filtros»: vacía solo **DOC-SRH-VENTA** y **DOC-FEC-FILTRO-VENTA**. No toca la venta seleccionada. | Sin mockup |
| DOC-CMB-CODIGO-VENTA | ComboBox | Código de la venta pendiente para la que se genera la nota («VEN-AAAA-NNN», DEC-048); elegirlo equivale a seleccionar la tarjeta **DOC-CRD-VENTA**. Se rotula «Venta seleccionada». | ART-MKP-DOC-0001 |
| DOC-TBL-DETALLE-PREVISUALIZACION | Tabla | Líneas de la venta (producto, lote, marca, presentación, cantidad, precio unitario y subtotal) dentro de **DOC-MDL-PREVISUALIZAR-COMPROBANTE**. Solo lectura. | Sin mockup |
| DOC-BTN-CREAR-COMPROBANTE | Botón | Rotulado «Vista previa»: abre **DOC-MDL-PREVISUALIZAR-COMPROBANTE** con la venta elegida (DEC-139). | ART-MKP-DOC-0001 |
| DOC-BTN-CONFIRMAR-EMISION | Botón | Rotulado «Generar nota» (DEC-139): genera la nota de venta. El identificador conserva «EMISION» (DEC-060); el mockup aprobado conserva el rótulo anterior (DEC-054). | ART-MKP-DOC-0001 |
| DOC-BTN-DESCARGAR-PDF | Botón | «Descargar PDF»: guarda la nota elegida en Documentos/FarmasilApp/PDF. Está junto a **DOC-TBL-COMPROBANTES** y solo se habilita con una nota 'Emitido'; en otro caso muestra el motivo. Los dos roles (DEC-139). | Sin mockup |
| DOC-BTN-ABRIR-CARPETA | Botón | «Abrir carpeta»: abre Documentos/FarmasilApp/PDF en el explorador de archivos y la crea si falta. Los dos roles (DEC-139). | Sin mockup |

#### RES

| Componente | Tipo | Función | Mockup afectado |
| --- | --- | --- | --- |
| RES-MNU-MODULO | Menú | Botón del menú de la ventana principal que abre el módulo; visible según el rol (DEC-075). El del módulo abierto se marca (DEC-105) | Ventana principal (sin mockup) |

#### REA — Reabastecimiento (issue #110)

Todos los controles pertenecen a la pantalla única **ART-MKP-REA-0001**, conforme a DEC-042. La cantidad sugerida es informativa y no se almacena (PEN-033). Los indicadores de resumen sin respaldo quedan fuera de alcance (DEC-042, C3); nombre, estado y stock mínimo se obtienen de **IInventario**, y el stock vendible de **VW_STOCK_VENDIBLE** (DEC-055/056).

| Componente | Tipo | Función | Mockup |
| --- | --- | --- | --- |
| REA-SRH-PRODUCTO | Búsqueda | Filtro textual opcional por nombre; distinto de **REA-CMB-PRODUCTO**. | ART-MKP-REA-0001 |
| REA-CMB-FILTRO-PRIORIDAD | ComboBox | Filtro opcional por `Normal`/`Urgente`; separado del selector de ficha. | ART-MKP-REA-0001 |
| REA-CMB-FILTRO-ORIGEN | ComboBox | Filtro opcional `Manual`/`Automatico`. | ART-MKP-REA-0001 |
| REA-BTN-LEER-ITEM | Botón | Ejecuta la consulta filtrada. | ART-MKP-REA-0001 |
| REA-TBL-LISTA-REABASTECIMIENTO | Tabla | Nombre, stock vendible, mínimo, cantidad sugerida, prioridad, origen y fecha de inclusión; solo tabla. | ART-MKP-REA-0001 |
| REA-CMB-PRODUCTO | ComboBox | Medicamento de la ficha; solo lectura al actualizar. | ART-MKP-REA-0001 |
| REA-CMB-PRIORIDAD | ComboBox | Prioridad editable al crear y actualizar: `Normal`/`Urgente`. | ART-MKP-REA-0001 |
| REA-LBL-FECHA-INCLUSION | Etiqueta | Fecha del sistema al crear; solo lectura. | ART-MKP-REA-0001 |
| REA-LBL-ORIGEN | Etiqueta | `Manual`/`Automatico`, siempre solo lectura. | ART-MKP-REA-0001 |
| REA-NUM-CANTIDAD-SUGERIDA | Campo numérico | `MAX(stock_minimo − stock vendible, 0)`, solo lectura y no persistido (PEN-033). | ART-MKP-REA-0001 |
| REA-BTN-CREAR-ITEM | Botón | Registra ítem manual (ESP-0045). | ART-MKP-REA-0001 |
| REA-BTN-ACTUALIZAR-ITEM | Botón | Activa modo edición del ítem (ESP-0047). | ART-MKP-REA-0001 |
| REA-BTN-CONFIRMAR-ACTUALIZACION | Botón | «Guardar cambios»: confirma edición en dos pasos. | ART-MKP-REA-0001 |
| REA-BTN-ELIMINAR-ITEM | Botón | Abre confirmación de eliminación. | ART-MKP-REA-0001 |
| REA-BTN-LIMPIAR-ITEM | Botón | Vuelve a la ficha en blanco y descarta la edición sin guardar (DEC-120). | Sin mockup |
| REA-MDL-CONFIRMAR-ELIMINACION | Modal | Confirmación de baja desde la pantalla única. | ART-MKP-REA-0001 |
| REA-TXT-MSJ | Mensaje | Mensaje literal de eliminación de ESP-0048. | ART-MKP-REA-0001 |
| REA-BTN-CONFIRMAR-SI | Botón | Confirma la eliminación. | ART-MKP-REA-0001 |
| REA-BTN-CONFIRMAR-NO | Botón | Cancela sin cambios. | ART-MKP-REA-0001 |
| REA-MNU-MODULO | Menú | Botón del menú de la ventana principal que abre el módulo; visible según el rol (DEC-075). El del módulo abierto se marca (DEC-105) | Ventana principal (sin mockup) |

El botón visual «Generar Lista» no crea otra operación manual: la generación automática continúa definida en RNF-0010, condición 2, y el alcance del botón permanece provisional por PEN-033. El indicador «Pendientes de cotizar» no forma parte de REA (DEC-052). Solo accede el rol Administrador.

#### COT — Comparación de precios de proveedores (issue #106)

Todos los controles pertenecen a la pantalla única **ART-MKP-COT-0001**, conforme a DEC-042 y DEC-091, repartida en dos pestañas (DEC-122): «Comparativa», con la matriz, la exportación y la ficha, y «Cotizaciones registradas», con el historial, «Actualizar» y «Eliminar». Los filtros, «Buscar» y el mensaje son comunes. Los datos de medicamento, proveedor e ítems por reabastecer se obtienen por `IInventario`, `IProveedores` e `IReabastecimiento` (sin lecturas SQL cruzadas). El campo visual «Tiempo de Entrega (días)» queda fuera de alcance (`PEN-034`). Solo accede el rol Administrador (DEC-075).

| Componente | Tipo | Función | Mockup |
| --- | --- | --- | --- |
| COT-PNL-COMPARATIVA | Panel | Pestaña «Comparativa»: matriz, exportación y ficha (DEC-122). | ART-MKP-COT-0001 |
| COT-PNL-COTIZACIONES-REGISTRADAS | Panel | Pestaña «Cotizaciones registradas»: historial, «Actualizar» y «Eliminar» (DEC-122). | Sin mockup |
| COT-CMB-FILTRO-PRODUCTO | ComboBox | Filtro opcional por medicamento de la comparativa e historial (`ESP-0050`). | ART-MKP-COT-0001 |
| COT-SRH-PRODUCTO | Búsqueda | Búsqueda textual opcional por nombre de medicamento; separado de **COT-BTN-LEER-COTIZACION**. | ART-MKP-COT-0001 |
| COT-BTN-LEER-COTIZACION | Botón | Ejecuta la consulta filtrada de comparativa e historial (`ESP-0050`). | ART-MKP-COT-0001 |
| COT-TBL-COMPARATIVA-PRECIOS | Tabla | Matriz de precios vigentes por medicamento y proveedor (resalta el mínimo y muestra la columna visual «Mejor Precio»). | ART-MKP-COT-0001 |
| COT-CMB-PROVEEDOR-SELECCIONADO | ComboBox | Selector efímero por fila de la comparativa para elegir el proveedor al que se comprará ese medicamento (`ESP-0050`). | ART-MKP-COT-0001 |
| COT-CMB-PROVEEDOR-EXPORTAR | ComboBox | Selector del proveedor del archivo, o «Todos»; al abrir no hay ninguno elegido (`ESP-0050`, DEC-142). | ART-MKP-COT-0001 |
| COT-BTN-EXPORTAR-PROVEEDOR | Botón | «Exportar CSV»: genera el pedido en CSV (`ESP-0050`, DEC-142, `PEN-033`). | ART-MKP-COT-0001 |
| COT-BTN-EXPORTAR-PDF | Botón | «Exportar PDF»: genera el pedido en PDF (`ESP-0050`, DEC-142). | Sin mockup |
| COT-TBL-COTIZACIONES | Tabla | Historial completo de cotizaciones (`id_cotizacion` no visible como clave de selección) para editar o eliminar (`ESP-0051`, `ESP-0052`). | ART-MKP-COT-0001 |
| COT-CMB-PRODUCTO | ComboBox | Medicamento de la cotización en la ficha; solo lectura al actualizar (`ESP-0051`). | ART-MKP-COT-0001 |
| COT-CMB-PROVEEDOR | ComboBox | Proveedor de la cotización en la ficha; solo lectura al actualizar (`ESP-0051`). | ART-MKP-COT-0001 |
| COT-NUM-PRECIO-COTIZADO | Campo numérico | Precio ofrecido en soles (`precio_cotizado`, decimal >= 0). | ART-MKP-COT-0001 |
| COT-FEC-FECHA-COTIZACION | Fecha | Fecha de obtención de la cotización (no posterior a la fecha actual). | ART-MKP-COT-0001 |
| COT-TXA-PROMOCION | Área de texto | Notas opcionales de promoción o descuento (`promocion`). | ART-MKP-COT-0001 |
| COT-BTN-CREAR-COTIZACION | Botón | Registra una nueva cotización sin sobrescribir el historial (`ESP-0049`). | ART-MKP-COT-0001 |
| COT-BTN-ACTUALIZAR-COTIZACION | Botón | Carga en la ficha la cotización elegida en el historial, inicia la edición y abre «Comparativa» (`ESP-0051`, DEC-122). | ART-MKP-COT-0001 |
| COT-BTN-CONFIRMAR-ACTUALIZACION | Botón | «Guardar cambios»: confirma la corrección de la cotización en dos pasos (`DEC-046`). | ART-MKP-COT-0001 |
| COT-BTN-ELIMINAR-COTIZACION | Botón | Abre el modal de confirmación de eliminación (`ESP-0052`). | ART-MKP-COT-0001 |
| COT-MDL-CONFIRMAR-ELIMINACION | Modal | Confirmación de eliminación física en la pantalla única. | ART-MKP-COT-0001 |
| COT-TXT-MSJ | Mensaje | Texto literal de eliminación de `ESP-0052`. | ART-MKP-COT-0001 |
| COT-BTN-CONFIRMAR-SI | Botón | Confirma la eliminación de la cotización. | ART-MKP-COT-0001 |
| COT-BTN-CONFIRMAR-NO | Botón | Cierra el modal sin modificar datos. | ART-MKP-COT-0001 |
| COT-BTN-LIMPIAR-COTIZACION | Botón | Vuelve a la ficha en blanco y descarta la edición sin guardar (DEC-120). | Sin mockup |
| COT-MNU-MODULO | Menú | Botón del menú de la ventana principal que abre el módulo; visible según el rol (DEC-075). El del módulo abierto se marca (DEC-105) | Ventana principal (sin mockup) |

### Módulos 1 a 8 — componentes vigentes

Los componentes ya definidos en las especificaciones se mantienen. El inventario consolidado, incluyendo los nuevos, queda así:

| Módulo | Componentes |
| --- | --- |
| **VEN** | VEN-TBL-REGISTRO-VENTAS, VEN-PNL-CATALOGO, VEN-CRD-PRODUCTO, VEN-BTN-SELECCIONAR-PRODUCTO, VEN-SRH-PRODUCTO, VEN-CMB-FILTRO-ACCION-TERAPEUTICA, VEN-PNL-DETALLE-MEDICAMENTO, VEN-LBL-FECHA-VENCIMIENTO, VEN-PNL-DETALLE-VENTA, VEN-TBL-DETALLE-VENTA, VEN-LBL-ADVERTENCIAS, VEN-PNL-NUEVA-VENTA, VEN-PNL-VENTAS-REGISTRADAS, VEN-TBL-DETALLE-VENTA-REGISTRADA, VEN-CMB-PRODUCTO-VENTA (filtro de la consulta, ESP-0002), VEN-CMB-LOTE-VENTA, VEN-CMB-PRESENTACION-VENTA, VEN-CMB-METODO-PAGO, VEN-NUM-CANTIDAD-VENTA, VEN-LBL-FECHA-VENTA, VEN-FEC-FECHA-VENTA, VEN-LBL-MONTO-TOTAL, VEN-BTN-AGREGAR-PRODUCTO, VEN-BTN-REDUCIR-CANTIDAD, VEN-BTN-QUITAR-PRODUCTO, VEN-BTN-CREAR-VENTA, VEN-BTN-LEER-VENTA, VEN-BTN-ACTUALIZAR-VENTA, VEN-LBL-VENTA-EN-EDICION, VEN-BTN-CONFIRMAR-ACTUALIZACION, VEN-BTN-LIMPIAR-VENTA, VEN-BTN-ELIMINAR-VENTA, VEN-MDL-CONFIRMAR-ELIMINACION, VEN-MDL-CONFIRMAR-RESTRICCION, VEN-TXT-MSJ, VEN-BTN-CONFIRMAR-SI, VEN-BTN-CONFIRMAR-NO, VEN-MNU-MODULO |
| **INV** | INV-TBL-PRODUCTOS, INV-LBL-ID-PRODUCTO, INV-SRH-PRODUCTO, INV-TXT-NOMBRE-PRODUCTO, INV-PNL-ACCIONES-PRODUCTO, INV-CHK-ACCION-PRODUCTO, INV-CMB-PROVEEDOR, INV-NUM-STOCK-MINIMO, INV-TBL-CODIGOS-BARRAS, INV-TXT-CODIGO-BARRAS, INV-CMB-TIPO-CODIGO, INV-TXT-MARCA-CODIGO, INV-BTN-ACTUALIZAR-CODIGO, INV-BTN-ELIMINAR-CODIGO, INV-CMB-FILTRO-PROVEEDOR, INV-CMB-FILTRO-ACCION-TERAPEUTICA, INV-BTN-CREAR-PRODUCTO, INV-BTN-LEER-PRODUCTO, INV-BTN-ACTUALIZAR-PRODUCTO, INV-BTN-CONFIRMAR-ACTUALIZACION, INV-BTN-ELIMINAR-PRODUCTO, INV-MDL-CONFIRMAR-ELIMINACION, INV-TXT-MSJ, INV-BTN-CONFIRMAR-SI, INV-BTN-CONFIRMAR-NO, INV-MNU-MODULO, INV-PNL-PRODUCTOS, INV-PNL-ACCIONES-TERAPEUTICAS, INV-CMB-FILTRO-ESTADO-ACCION, INV-SRH-ACCION, INV-BTN-LEER-ACCION, INV-TBL-ACCIONES-TERAPEUTICAS, INV-TXT-NOMBRE-ACCION, INV-CMB-ESTADO-ACCION, INV-BTN-CREAR-ACCION, INV-BTN-ACTUALIZAR-ACCION, INV-BTN-CONFIRMAR-ACTUALIZACION-ACCION, INV-BTN-ELIMINAR-ACCION |
| **DOC** | DOC-TBL-COMPROBANTES, DOC-SRH-NUMERO-COMPROBANTE, DOC-FEC-FILTRO-EMISION, DOC-SRH-VENTA, DOC-FEC-FILTRO-VENTA, DOC-BTN-LIMPIAR-FILTROS-VENTA, DOC-PNL-VENTAS, DOC-CRD-VENTA, DOC-BTN-SELECCIONAR-VENTA, DOC-CMB-CODIGO-VENTA, DOC-LBL-MONTO-TOTAL, DOC-BTN-CREAR-COMPROBANTE, DOC-BTN-LEER-COMPROBANTE, DOC-BTN-ELIMINAR-COMPROBANTE, DOC-BTN-CONFIRMAR-EMISION, DOC-BTN-CANCELAR-EMISION, DOC-BTN-DESCARGAR-PDF, DOC-BTN-ABRIR-CARPETA, DOC-MDL-PREVISUALIZAR-COMPROBANTE, DOC-TBL-DETALLE-PREVISUALIZACION, DOC-MDL-CONFIRMAR-ELIMINACION, DOC-TXT-MSJ, DOC-BTN-CONFIRMAR-SI, DOC-BTN-CONFIRMAR-NO, DOC-MNU-MODULO |
| **ALV** | ALV-CMB-FILTRO-LOTE, ALV-CMB-FILTRO-ESTADO-VENCIMIENTO, ALV-TBL-ALERTAS-VENCIMIENTO, ALV-CMB-LOTE-ALERTA, ALV-LBL-FECHA-VENCIMIENTO, ALV-CHK-LOTE-DEFECTUOSO, ALV-TXT-ALERTA-DIGEMID, ALV-BTN-CREAR-ALERTA, ALV-BTN-LEER-ALERTA, ALV-BTN-ACTUALIZAR-ALERTA, ALV-BTN-CONFIRMAR-ACTUALIZACION, ALV-BTN-ELIMINAR-ALERTA, ALV-MDL-CONFIRMAR-ELIMINACION, ALV-TXT-MSJ, ALV-BTN-CONFIRMAR-SI, ALV-BTN-CONFIRMAR-NO, ALV-BTN-VER-ALERTAS, ALV-MNU-MODULO |
| **PAG** | PAG-SRH-METODO, PAG-CMB-FILTRO-ESTADO, PAG-TBL-METODOS-PAGO, PAG-TXT-METODO-PAGO, PAG-CMB-ESTADO-METODO, PAG-BTN-CREAR-METODO, PAG-BTN-LEER-METODO, PAG-BTN-ACTUALIZAR-METODO, PAG-BTN-CONFIRMAR-ACTUALIZACION, PAG-BTN-ELIMINAR-METODO, PAG-MDL-CONFIRMAR-ELIMINACION, PAG-TXT-MSJ, PAG-BTN-CONFIRMAR-SI, PAG-BTN-CONFIRMAR-NO, PAG-MNU-MODULO |
| **REP** | REP-PNL-RESUMEN-VENTAS, REP-PNL-REPORTES-GUARDADOS, REP-CMB-PERIODO, REP-CMB-FILTRO-MEDICAMENTO, REP-CHK-LINEA-USUARIO, REP-FEC-FECHA-INICIO, REP-FEC-FECHA-FIN, REP-LBL-CANTIDAD-VENTAS, REP-LBL-UNIDADES-VENDIDAS, REP-LBL-TOTAL-VENDIDO, REP-GRF-VENTAS-PERIODO, REP-GRF-VENTAS-PERSONAL, REP-TBL-DETALLE-REPORTE, REP-CHK-INCLUIR-PERSONAL, REP-BTN-GENERAR-REPORTE, REP-SRH-REPORTE, REP-BTN-LEER-REPORTE, REP-TBL-REPORTES, REP-BTN-ABRIR-REPORTE, REP-BTN-ACTUALIZAR-REPORTE, REP-BTN-CONFIRMAR-ACTUALIZACION, REP-BTN-LIMPIAR-REPORTE, REP-BTN-ELIMINAR-REPORTE, REP-MDL-CONFIRMAR-ELIMINACION, REP-TXT-MSJ, REP-BTN-CONFIRMAR-SI, REP-BTN-CONFIRMAR-NO, REP-MNU-MODULO |
| **DEV** | DEV-PNL-ORDENES, DEV-CRD-ORDEN, DEV-CMB-FILTRO-PROVEEDOR, DEV-SRH-ORDEN, DEV-BTN-LEER-DEVOLUCION, DEV-CMB-PROVEEDOR, DEV-FEC-FECHA-DEVOLUCION, DEV-CMB-MOTIVO-DEVOLUCION, DEV-CMB-LOTE-DEVOLUCION, DEV-NUM-CANTIDAD-DEVOLVER, DEV-BTN-AGREGAR-LINEA, DEV-BTN-QUITAR-LINEA, DEV-CMB-ESTADO-ORDEN, DEV-TXA-COMENTARIO, DEV-TBL-DETALLE-DEVOLUCION, DEV-BTN-CREAR-DEVOLUCION, DEV-BTN-ACTUALIZAR-DEVOLUCION, DEV-BTN-CONFIRMAR-ACTUALIZACION, DEV-BTN-ELIMINAR-DEVOLUCION, DEV-MDL-CONFIRMAR-ELIMINACION, DEV-TXT-MSJ, DEV-BTN-CONFIRMAR-SI, DEV-BTN-CONFIRMAR-NO, DEV-MNU-MODULO |
| **LOT** | LOT-PNL-REMESAS, LOT-PNL-HISTORIAL, LOT-LBL-REMESA-HISTORIAL, LOT-TBL-MOVIMIENTOS, LOT-CMB-MOTIVO-BAJA, LOT-TXT-DETALLE-BAJA, LOT-TBL-LOTES, LOT-TXT-CODIGO-BARRAS, LOT-CMB-PRODUCTO, LOT-CMB-TIPO-MEDICAMENTO, LOT-CMB-MARCA, LOT-CMB-PROVEEDOR-LOTE, LOT-TXT-NUMERO-LOTE, LOT-FEC-FECHA-VENCIMIENTO, LOT-NUM-STOCK-LOTE, LOT-NUM-PRECIO-UNIDAD, LOT-NUM-PRECIO-BLISTER, LOT-NUM-UNIDADES-BLISTER, LOT-NUM-PRECIO-CAJA, LOT-NUM-UNIDADES-CAJA, LOT-NUM-COSTO-PAGADO, LOT-NUM-UNIDADES-COMPRADAS, LOT-LBL-COSTO-UNITARIO, LOT-FEC-FECHA-INGRESO, LOT-CMB-ESTADO-LOTE, LOT-CMB-FILTRO-PRODUCTO, LOT-SRH-NUMERO-LOTE, LOT-CMB-FILTRO-ESTADO-LOTE, LOT-BTN-CREAR-LOTE, LOT-BTN-LEER-LOTE, LOT-BTN-ACTUALIZAR-LOTE, LOT-BTN-CONFIRMAR-ACTUALIZACION, LOT-BTN-ELIMINAR-LOTE, LOT-MDL-CONFIRMAR-ELIMINACION, LOT-MDL-CONFIRMAR-SUMA, LOT-TXT-MSJ, LOT-BTN-CONFIRMAR-SI, LOT-BTN-CONFIRMAR-NO, LOT-MNU-MODULO |
| **RES** | RES-SRH-MEDICAMENTO, RES-CMB-FILTRO-TIPO, RES-CMB-FILTRO-ESTADO, RES-TBL-RESTRICCIONES-VENTA, RES-CMB-MEDICAMENTO, RES-CMB-TIPO-RESTRICCION, RES-TXT-CONDICION-CLIENTE, RES-TXA-MOTIVO-ADVERTENCIA, RES-CMB-ESTADO-ALERTA, RES-BTN-CREAR-RESTRICCION, RES-BTN-LEER-RESTRICCION, RES-BTN-ACTUALIZAR-RESTRICCION, RES-BTN-CONFIRMAR-ACTUALIZACION, RES-BTN-ELIMINAR-RESTRICCION, RES-MDL-CONFIRMAR-ELIMINACION, RES-TXT-MSJ, RES-BTN-CONFIRMAR-SI, RES-BTN-CONFIRMAR-NO, RES-MNU-MODULO |
| **COT** | COT-CMB-FILTRO-PRODUCTO, COT-SRH-PRODUCTO, COT-BTN-LEER-COTIZACION, COT-TBL-COMPARATIVA-PRECIOS, COT-CMB-PROVEEDOR-SELECCIONADO, COT-CMB-PROVEEDOR-EXPORTAR, COT-BTN-EXPORTAR-PROVEEDOR, COT-BTN-EXPORTAR-PDF, COT-TBL-COTIZACIONES, COT-CMB-PRODUCTO, COT-CMB-PROVEEDOR, COT-NUM-PRECIO-COTIZADO, COT-FEC-FECHA-COTIZACION, COT-TXA-PROMOCION, COT-BTN-CREAR-COTIZACION, COT-BTN-ACTUALIZAR-COTIZACION, COT-BTN-CONFIRMAR-ACTUALIZACION, COT-BTN-ELIMINAR-COTIZACION, COT-MDL-CONFIRMAR-ELIMINACION, COT-TXT-MSJ, COT-BTN-CONFIRMAR-SI, COT-BTN-CONFIRMAR-NO, COT-BTN-LIMPIAR-COTIZACION, COT-MNU-MODULO, COT-PNL-COMPARATIVA, COT-PNL-COTIZACIONES-REGISTRADAS |

En REP, la pantalla tiene dos pestañas (DEC-124). **REP-PNL-RESUMEN-VENTAS**, «Resumen de ventas»: los filtros, los totales, los gráficos y los medicamentos vendidos, en **REP-TBL-DETALLE-REPORTE**; **REP-BTN-GENERAR-REPORTE** lleva el rótulo «Exportar PDF». **REP-PNL-REPORTES-GUARDADOS**, «Reportes guardados»: el historial, en **REP-TBL-REPORTES**, con su búsqueda y los botones «Abrir», «Actualizar» (**REP-BTN-ACTUALIZAR-REPORTE**) y «Eliminar». En **REP-GRF-VENTAS-PERIODO** el total siempre se ve; **REP-CHK-LINEA-USUARIO** se repite, una por usuario con ventas en el período, y muestra su línea con el color de su sector, mientras el total pasa a gris oscuro. Al modificar un reporte guardado quedan desmarcadas y deshabilitadas, con el motivo visible (DEC-143). El mockup ART-MKP-REP-0001 no se rehace: donde difiera, prevalecen DEC-124 y DEC-143.

En RES, **RES-SRH-MEDICAMENTO** y los dos **RES-CMB-FILTRO-…** son controles de consulta; **RES-CMB-MEDICAMENTO**, **RES-CMB-TIPO-RESTRICCION** y **RES-CMB-ESTADO-ALERTA** pertenecen a la ficha. **RES-TBL-RESTRICCIONES-VENTA** es la única lista de la consulta (DEC-096). Crear, actualizar, confirmar y desactivar son acciones exclusivas del Administrador; para el Técnico quedan visibles y deshabilitadas con el motivo «Solo disponible para el Administrador.» (DEC-075).

En DEV, **DEV-CMB-FILTRO-PROVEEDOR** y **DEV-SRH-ORDEN** son controles de consulta superior; **DEV-CMB-PROVEEDOR** (editable al registrar y de solo lectura al actualizar según DEC-038), **DEV-FEC-FECHA-DEVOLUCION**, **DEV-CMB-MOTIVO-DEVOLUCION**, **DEV-CMB-LOTE-DEVOLUCION**, **DEV-NUM-CANTIDAD-DEVOLVER**, **DEV-BTN-AGREGAR-LINEA**, **DEV-BTN-QUITAR-LINEA**, **DEV-CMB-ESTADO-ORDEN** y **DEV-TXA-COMENTARIO** pertenecen a la ficha y al detalle de la orden. **DEV-PNL-ORDENES** contiene las tarjetas **DEV-CRD-ORDEN** y es la única lista de órdenes (no hay tabla de órdenes, DEC-083), mientras **DEV-TBL-DETALLE-DEVOLUCION** lista las líneas de la orden seleccionada. La confirmación de actualización usa **DEV-BTN-CONFIRMAR-ACTUALIZACION** («Guardar cambios», DEC-046). Las cuatro operaciones son exclusivas del Administrador (DEC-075).

---

## 7. Renombramientos

### 7.1 Obligatorios

Estos componentes nombran algo distinto de lo que hacen, están duplicados o usan un nombre genérico prohibido por la regla 5 de la guía.

| Nombre actual | Nombre correcto | Motivo |
| --- | --- | --- |
| DEV-CMB-ESTADO-PRODUCTO | **DEV-CMB-MOTIVO-DEVOLUCION** | El campo captura `motivo_devolucion` ('Por Vencimiento' o 'Por Depuracion de Error'), no el estado del producto. |
| DEV-BTN-CONFIRMAR | **DEV-BTN-CONFIRMAR-ACTUALIZACION** | Nombre genérico, sin función identificable. |
| DEV-BTN-CONFIRMAR-REGISTRO | **DEV-BTN-CREAR-DEVOLUCION** | Duplicaba la función del botón de creación. |
| RES-TXT-MEDICAMENTO | *(se elimina)* | Duplica a RES-CMB-MEDICAMENTO. El medicamento se selecciona del inventario, no se escribe. |
| RES-TXT-MOTIVO-ADVERTENCIA | **RES-TXA-MOTIVO-ADVERTENCIA** | El campo es de tipo TEXT en la base de datos y contiene el texto que ve el cajero; corresponde un área de texto. |
| VEN-TXT-FECHA | **VEN-FEC-FECHA-VENTA** | Nombre incompleto, ya corregido en ILA-0003. |
| VEN-TXT-PRODUCTO | **VEN-CMB-PRODUCTO-VENTA** | Nombre incompleto y tipo incorrecto, ya corregido en ILA-0003. |
| VEN-MDL-MSJ | **VEN-TXT-MSJ** | MDL designa un modal, no el texto que contiene. |
| DOC-MDL-CONFIRMACION-ELIMINACION | **DOC-MDL-CONFIRMAR-ELIMINACION** | Única variante en todo el catálogo. |

### 7.2 Recomendados

Uniformidad con la convención de la sección 5. No corrigen un error, pero eliminan tres formas distintas de nombrar la misma fase del CRUD. Implican retocar los mockups existentes, así que la decisión es del equipo.

| Nombre actual | Nombre propuesto |
| --- | --- |
| PAG-BTN-REGISTRAR-METODO y PAG-BTN-CONFIRMAR-GUARDAR | PAG-BTN-CREAR-METODO |
| PAG-BTN-ELIMINAR-SI / PAG-BTN-ELIMINAR-NO | PAG-BTN-CONFIRMAR-SI / PAG-BTN-CONFIRMAR-NO |
| DOC-BTN-CONSULTAR-COMPROBANTE | DOC-BTN-LEER-COMPROBANTE |
| ALV-BTN-CONSULTAR-ALERTA | ALV-BTN-LEER-ALERTA |
| REP-BTN-VISUALIZAR-REPORTE | REP-BTN-LEER-REPORTE |
| RES-BTN-REGISTRAR-ALERTA | RES-BTN-CREAR-RESTRICCION |
| RES-BTN-CONSULTAR-ALERTA | RES-BTN-LEER-RESTRICCION |
| RES-BTN-MODIFICAR-ALERTA | RES-BTN-ACTUALIZAR-RESTRICCION |
| RES-BTN-CONFIRMAR-MODIFICACION | RES-BTN-CONFIRMAR-ACTUALIZACION |
| RES-BTN-ELIMINAR-ALERTA | RES-BTN-ELIMINAR-RESTRICCION |
| Campos de fecha con prefijo TXT: INV-TXT-FECHA-VENCIMIENTO, ALV-TXT-FECHA-VENCIMIENTO, REP-TXT-FECHA-INICIO, REP-TXT-FECHA-FIN, VEN-TXT-FECHA-VENTA | Mismo nombre con prefijo FEC |

---

## 8. Mockups publicados

Una pantalla por módulo (DEC-042) más la plantilla de confirmación. Los PNG están en `diseno/Mockups/` y las fuentes en `diseno/Mockups/fuente/`.

| Mockup | Módulo |
| --- | --- |
| ART-MKP-VEN-0001 | Ventas |
| ART-MKP-INV-0001 | Inventario |
| ART-MKP-DOC-0001 (con DOC-MDL-PREVISUALIZAR-COMPROBANTE) | Documentación tributaria |
| ART-MKP-ALV-0001 | Alertas de vencimiento |
| ART-MKP-PAG-0001 | Métodos de pago |
| ART-MKP-REP-0001 | Reportes de ventas |
| ART-MKP-DEV-0001 | Devoluciones a proveedores |
| ART-MKP-RES-0001 | Restricciones de venta |
| ART-MKP-USR-0001 | Usuarios |
| ART-MKP-PRV-0001 | Proveedores |
| ART-MKP-LOT-0001 | Lotes |
| ART-MKP-REA-0001 | Reabastecimiento |
| ART-MKP-COT-0001 | Cotizaciones |
| ART-MKP-CONFIRM-0001 | Plantilla de confirmación de baja (transversal) |

La adecuación del catálogo a cada mockup se hace en un issue por módulo (DEC-043), y cada ficha incorpora a esta guía los identificadores nuevos de su módulo. La aprobación de los diseños por la dueña sigue en PEN-006.
