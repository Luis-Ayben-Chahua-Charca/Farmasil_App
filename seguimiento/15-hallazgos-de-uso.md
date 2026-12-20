# Hallazgos de uso — FARMASIL

| Artefacto | Hallazgos de uso |
| --- | --- |
| Versión | 21.00 |
| Fecha | 19/12/2026 |
| Responsable | AUT-0001 |

## Historial de versiones

| Versión | Fecha | Cambio |
| --- | --- | --- |
| 01.00 | 22/11/2026 | Issue #88: se crea el documento y se registra su convención (DEC-081). Primeros hallazgos, HAL-001 a HAL-003, tomados de la prueba manual del inicio de sesión y de Usuarios. |
| 02.00 | 03/12/2026 | Issue #93: prueba manual de Lotes por Leyni; se registran HAL-004 a HAL-014. |
| 03.00 | 04/12/2026 | Issue #210: auditoría de pantallas; se registran HAL-015 a HAL-025, vistos en las capturas de la guía exploratoria (#188). Lo visto solo en el código queda por confirmar en `17-auditoria-pantallas.md`. |
| 04.00 | 05/12/2026 | Issue #210: recorrido de la aplicación en la auditoría de pantallas; se registran HAL-026 a HAL-055. El paso 4 de la sección 2 admite agrupar por causa (DEC-092). Se anota el issue de cada hallazgo, agrupados por causa (DEC-092): los que esperan una DEC de diseño quedan *En análisis*. |
| 05.00 | 06/12/2026 | Issue #212: los hallazgos de disposición, tarjetas y tabla y limpieza de la ficha citan su decisión (DEC-095, DEC-096, DEC-097) y pasan a *En issue* con el issue que la aplica. HAL-001 se descarta (DEC-097) y pasa a la sección 5. |
| 06.00 | 06/12/2026 | Issue #214: se cierran como Corregido HAL-004, HAL-005, HAL-013, HAL-020, HAL-026, HAL-027, HAL-028, HAL-031, HAL-033, HAL-034, HAL-036, HAL-037, HAL-042, HAL-045 y HAL-046, corregidos por el #213 (PR #230); la ficha queda protegida hasta «Actualizar» (DEC-098). |
| 07.00 | 06/12/2026 | Issue #214: se registra HAL-056, el módulo abierto que queda vacío al pulsarlo de nuevo en el menú, visto al probar las pantallas para las capturas. |
| 08.00 | 06/12/2026 | Issue #215: se cierran como Corregido HAL-010, HAL-011, HAL-018, HAL-019, HAL-032, HAL-040 y HAL-050, corregidos por el #215 (PR #233): la interfaz muestra los rótulos de dominio y los códigos visibles en lugar de los identificadores internos, los nombres de enum y los códigos de la documentación (DEC-100). HAL-011 se cierra por alineación con ESP-0042, que no incluye la columna «Proveedor» en la tabla de lotes. |
| 09.00 | 06/12/2026 | Issue #216: se cierran como Corregido HAL-003, HAL-025, HAL-041, HAL-047, HAL-048, HAL-051 y HAL-055, corregidos por el #216 (PR #235): fechas y montos con un solo formato (DEC-101), Ventas como pantalla inicial (DEC-102), foco de la contraseña tras un intento fallido, motivos y rótulos de DEC-075 y DEC-046, y el texto completo de los combos en un tooltip. Se registran HAL-057 a HAL-059, vistos al aplicar DEC-102 y DEC-104, que pasan a *En issue* con el issue que los corrige. |
| 10.00 | 11/12/2026 | Issue #217: se cierran como Corregido HAL-012 y HAL-043 (DEC-106), y se registran ya corregidos HAL-060 a HAL-062, que confirman AUD-PAN-012, AUD-PAN-014 y AUD-PAN-037 de la auditoría de pantallas. AUD-PAN-033 se descarta: cumple. |
| 11.00 | 16/12/2026 | Issue #231: se cierra como Corregido HAL-056. Pulsar en el menú el módulo abierto ya no lo reemplaza, y `ComandoAlCargar` inicializa la VistaModelo nueva si la vista se reutiliza ya cargada. |
| 12.00 | 16/12/2026 | Issue #237: se cierra como Corregido HAL-057; el menú marca el módulo abierto (DEC-105). HAL-056 cita su PR, #246. |
| 13.00 | 16/12/2026 | Issue #228: se cierran como Corregido HAL-006 y HAL-052. Las ocho pantallas de mantenimiento tienen el botón «Limpiar» (DEC-097). |
| 14.00 | 17/12/2026 | Issue #236: se cierran como Corregido HAL-058 y HAL-059. Las tarjetas de Ventas usan `PanelIdentificado` (DEC-104) y Comprobantes muestra una tarjeta por venta pendiente (ESP-0009). Se registra HAL-063, visto al comprobarlo. |
| 15.00 | 17/12/2026 | Issue #138, cierre de S3: se cierran como Corregido 21 hallazgos que ya habían corregido los PR #232 (#214), #249 (#226) y #251 (#227), pero que seguían *En issue*: HAL-002, 007, 008, 009, 014, 015, 016, 017, 021, 022, 023, 024, 029, 030, 035, 038, 039, 044, 049, 053 y 054. HAL-063 pasa a *En issue* con el #253. |
| 16.00 | 17/12/2026 | Issue #253: se cierra como Corregido HAL-063; la tarjeta de Ventas muestra el precio con el formato `Moneda` (DEC-101). |
| 17.00 | 18/12/2026 | Issue #111: se registra HAL-064, visto al comprobar la actualización de una venta. |
| 18.00 | 18/12/2026 | Issue #272: se cierra como Corregido HAL-064; el filtro «Acción terapéutica» de Ventas muestra «Todas» al abrir. |
| 19.00 | 19/12/2026 | Issue #112: se registra HAL-065; HAL-064 sigue ocurriendo en la aplicación después del #272. |
| 20.00 | 19/12/2026 | Issue #279: se cierra como Corregido HAL-065; el filtro «Acción terapéutica» de Ventas muestra «Todas», comprobado en la aplicación. |
| 21.00 | 19/12/2026 | Issue #114: se registra HAL-066 y se cierra como Corregido; al tamaño mínimo, el menú dejaba «Cerrar sesión» fuera de la ventana. |

## 1. Para qué existe

Hay cosas que ninguna especificación, revisión de código ni prueba automática descubre: solo se ven usando la aplicación. Un botón que sobra, dos listas que muestran lo mismo, un campo que pierde el foco. Este documento reúne esos **hallazgos de uso** para que no se pierdan en un chat o en la memoria de quien los vio, y para que cada uno termine en un issue o se descarte con una razón.

No sustituye a otros documentos:

| Documento | Qué registra | Cuándo NO va aquí |
| --- | --- | --- |
| `11-registro-pendientes.md`, `PEN-NNN` | Una pregunta sin respuesta que bloquea un artefacto | Si el hallazgo es una pregunta para la dueña o el equipo, va como `PEN` |
| `11-registro-pendientes.md`, `DEC-NNN` | Una decisión ya tomada | Si el hallazgo obliga a cambiar una decisión, el cambio se registra como `DEC` nueva |
| Comentarios de un PR | Defectos de un cambio que aún se revisa | Si el defecto está en un PR abierto, se comenta en el PR |
| Issues de GitHub | El trabajo de corregir | Aquí se anota el número cuando el hallazgo se convierte en trabajo |

## 2. Cómo se usa

1. **Registrar.** Quien pruebe a mano la aplicación anota el hallazgo con el siguiente `HAL-NNN` libre, sin esperar a entenderlo del todo. Basta una frase, el módulo y cómo se vio. Pueden registrar la dueña del proyecto, R4 en las pruebas exploratorias y cualquiera que pruebe una pantalla.
2. **Clasificar.** Se asigna tipo y gravedad. Un hallazgo nuevo queda en estado *Nuevo*.
3. **Analizar.** R1 decide qué hacer con él y pasa el estado a *En análisis*. Si corregirlo contradice una `DEC-NNN`, una especificación o un mockup aprobado, **no se corrige primero**: se señala la decisión afectada, se registra la `DEC` nueva que la cambia (y se consulta a la dueña si es de diseño) y solo entonces se abre el issue.
4. **Convertir en issue.** Cada hallazgo que se corrige tiene su **propio issue**, con la etiqueta del módulo (`mod:XXX`), y su número se anota en la columna *Issue*. El estado pasa a *En issue*. Varios hallazgos con la misma causa pueden compartir un issue, aunque sean de distintos módulos: el issue lleva la etiqueta de cada módulo y cada hallazgo se corrige en su propio commit, que cita su código (DEC-092). Los que esperan una `DEC` de diseño quedan *En análisis* con el número del issue que la decide.
5. **Cerrar.** Al fusionarse la corrección, la fila se mueve a la sección 5 con la fecha y el PR. Si se decide no corregirlo, se mueve igual con estado *Descartado* y la razón.
6. **Revisar.** Al cierre de cada sprint se recorre la sección 4: lo que lleve más de un sprint en *Nuevo* o *En análisis* se vuelve a priorizar.

**Agentes de IA.** Antes de proponer un cambio en una pantalla, se revisan los `HAL-NNN` abiertos de su módulo. Si el cambio los toca, se cita el código. Un hallazgo se corrige solo con su issue; no se aprovecha otra tarea para arreglarlo en silencio.

**Tipos:** *Defecto* (no hace lo que debe), *Usabilidad* (funciona, pero confunde o estorba), *Diseño* (redundancia o decisión de pantalla que conviene revisar), *Mejora* (algo útil que no se pidió).
**Gravedad:** *Alta* si impide completar una operación; *Media* si confunde o obliga a rodeos; *Baja* si es cosmético o menor.
**Estados:** *Nuevo*, *En análisis*, *En issue*, *Corregido*, *Descartado*.

## 3. Plantilla de una entrada

| Campo | Qué escribir |
| --- | --- |
| Hallazgo | Qué se vio, en una o dos frases. Qué se esperaba frente a qué ocurrió. |
| Módulo | Prefijo del módulo (`USR`, `INV`…) o `GEN` si es transversal |
| Cómo se vio | Pasos mínimos para repetirlo, cuenta usada y, si ayuda, una captura |
| Relacionado | `ESP`, `DEC`, `PEN`, mockup o issue que toca |
| Origen | Quién lo encontró, cuándo y en qué prueba |

## 4. Hallazgos abiertos

| Código | Hallazgo | Módulo | Tipo | Gravedad | Estado | Registrado | Relacionado | Issue |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |

## 5. Hallazgos cerrados

| Código | Hallazgo | Estado | Cerrado | PR o razón |
| --- | --- | --- | --- | --- |
| HAL-001 | El botón «Actualizar» (`USR-BTN-ACTUALIZAR-USUARIO`) parece innecesario, porque seleccionar una cuenta ya carga la ficha. | Descartado | 06/12/2026 | DEC-097: se mantiene «Actualizar» como paso previo a la edición (DEC-046); la confusión la resuelve #213, que deja la ficha de solo lectura hasta pulsarlo. |
| HAL-002 | Las tarjetas de cuentas (`USR-PNL-CUENTAS`) y la tabla (`USR-TBL-USUARIOS`) muestran los mismos datos: nombre de usuario, rol y estado. Son dos listas redundantes de la misma consulta. Quitar una contradice DEC-062 y el mockup `ART-MKP-USR-0001`, así que antes del issue hace falta una `DEC` nueva y, de preferencia, la opinión de la dueña (agenda de la sección 4 del registro). | Corregido | 16/12/2026 | PR #249 (#226): la consulta se muestra solo en la tabla y se retiran las tarjetas que la repetían (DEC-096); se pasa a cerrado en el cierre de S3 (#138) |
| HAL-003 | Al fallar un intento de inicio de sesión, la contraseña no recupera el foco y hay que hacer clic otra vez para escribir. | Corregido | 06/12/2026 | PR #235 (#216) |
| HAL-004 | Con una remesa seleccionada, «Crear remesa» sigue habilitado y la ficha es editable sin pulsar «Actualizar». Pulsarlo sin cambios avisa que el lote ya existe, pero si se altera un carácter del número de lote (por error o descuido) se registra una remesa que no existe físicamente, con sus existencias. En LOT apareció con la subsanación del PR #198, que quitó «Nueva remesa» y dejó «Crear» siempre habilitado. Inventario y Proveedores habilitan «Crear» del mismo modo: en las capturas PRV-02 y PRV-03 de la guía exploratoria quedó un proveedor duplicado con otro RUC. Visto por Leyni como `admin_prueba` en Lotes. | Corregido | 06/12/2026 | PR #230 (#213) |
| HAL-005 | Al seleccionar una remesa, la ficha queda editable (proveedor, número de lote, vencimiento y existencias) antes de pulsar «Actualizar», y durante la edición «Crear remesa» y «Dar de baja» siguen habilitados. Se esperaba la ficha en solo lectura hasta pulsar «Actualizar» y, en edición, solo «Guardar cambios». Métodos de pago ya deshabilita «Crear» mientras se edita. | Corregido | 06/12/2026 | PR #230 (#213) |
| HAL-006 | No había forma de vaciar la ficha de Lotes después de seleccionar una remesa para digitar una nueva, ni de cancelar una edición. | Corregido | 16/12/2026 | PR del #228; `LOT-BTN-LIMPIAR-LOTE` vuelve a la ficha de una remesa nueva y cancela la edición sin guardar (DEC-097) |
| HAL-007 | Con la ventana pequeña la pantalla de Lotes no tiene barra de desplazamiento: la tabla desaparece y la ficha y sus botones quedan cortados, así que no se pueden usar. El aviso de vencimientos resta todavía más alto. Revisar las demás pantallas con la ventana al tamaño mínimo. | Corregido | 06/12/2026 | PR #232 (#214): el contenido se desplaza dentro de la ventana y la pantalla se usa al tamaño inicial y al mínimo (AUD-PAN-001); se pasa a cerrado en el cierre de S3 (#138) |
| HAL-008 | La disposición no coincide con el mockup aprobado: este tiene los filtros arriba y tres columnas (tarjetas con color según el caso, ficha en vertical, y tabla con los botones), y la pantalla apila todo en vertical, con tarjetas sin color. | Corregido | 17/12/2026 | PR #251 (#227): la pantalla sigue la disposición en tres columnas de su mockup (DEC-095); se pasa a cerrado en el cierre de S3 (#138) |
| HAL-009 | Las tarjetas (`LOT-PNL-REMESAS`) y la tabla (`LOT-TBL-LOTES`) muestran el mismo resultado de la consulta y casi los mismos datos: se perciben como dos listas redundantes. Quitar una o darle otro contenido contradice DEC-062 y ESP-0042, así que antes del issue hace falta una `DEC`. | Corregido | 16/12/2026 | PR #249 (#226): la consulta se muestra solo en la tabla y se retiran las tarjetas que la repetían (DEC-096); se pasa a cerrado en el cierre de S3 (#138) |
| HAL-010 | Las tarjetas y la tabla muestran el estado como «BloqueadoPorDevolucion», el nombre interno del código, en vez de «Bloqueado por devolucion». La ficha sí lo muestra bien. | Corregido | 06/12/2026 | PR #233 (#215) |
| HAL-011 | La columna «Proveedor» de la tabla de lotes muestra el identificador (1, 2, 3) en vez de la razón social. | Corregido | 06/12/2026 | PR #233 (#215); la columna se retira por ESP-0042; la razón social se ve en LOT-CMB-PROVEEDOR-LOTE. |
| HAL-012 | El filtro «Medicamento» de Lotes no tenía la opción «Todos» y solo ofrecía medicamentos «Disponible», así que no se podían filtrar las remesas de uno descontinuado. | Corregido | 11/12/2026 | PR #240 (#217); el filtro tiene «Todos» y todos los medicamentos |
| HAL-013 | En una remesa que figura en una orden de devolución el proveedor se puede cambiar en la ficha, y el rechazo llega recién al guardar. Cumple ESP-0043, pero sería más claro deshabilitar el combo y explicar el motivo. | Corregido | 06/12/2026 | PR #230 (#213) |
| HAL-014 | En el pie del menú se corta el texto de la sesión: se lee «admin_prueba · Administrad». | Corregido | 06/12/2026 | PR #232 (#214): el texto de la sesión del menú ajusta la línea; se pasa a cerrado en el cierre de S3 (#138) |
| HAL-015 | Cada tarjeta de proveedor lleva un botón «Seleccionar» (`PRV-BTN-SELECCIONAR-PROVEEDOR`) que no figura en el inventario de PRV de la guía de nomenclatura ni en el mockup, donde la tarjeta misma se selecciona (`PRV-CRD-PROVEEDOR`: «Seleccionarla equivale a seleccionar su fila»). Visto en la captura PRV-03 de la guía exploratoria. | Corregido | 16/12/2026 | PR #249 (#226): `PRV-BTN-SELECCIONAR-PROVEEDOR` se retiró con las tarjetas de PRV (DEC-096); se pasa a cerrado en el cierre de S3 (#138) |
| HAL-016 | La disposición no coincide con el mockup aprobado: la pantalla apila filtros, tarjetas, tabla y ficha en vertical, y el mockup tiene tres columnas (tarjetas con borde de color según el estado, ficha, y tabla con los botones). Visto en la captura PRV-03. | Corregido | 17/12/2026 | PR #251 (#227): la pantalla sigue la disposición en tres columnas de su mockup (DEC-095); se pasa a cerrado en el cierre de S3 (#138) |
| HAL-017 | Entre las tarjetas y la ficha, la tabla de proveedores muestra una sola fila aunque la consulta devuelve cinco, con la ventana por encima del tamaño mínimo. Visto en la captura PRV-03. | Corregido | 06/12/2026 | PR #232 (#214): la tabla tiene un alto mínimo y su propia barra; se pasa a cerrado en el cierre de S3 (#138) |
| HAL-018 | La ficha del proveedor muestra «ID:» con el identificador interno («Nuevo» si está vacía), aunque DEC-063 decide no mostrar `id_proveedor`. Visto en la captura PRV-03. | Corregido | 06/12/2026 | PR #233 (#215) |
| HAL-019 | Las tarjetas («ID: 3»), la tabla (columna «ID») y la ficha («ID: 6») de Inventario muestran el identificador interno del producto en vez del código con formato (`PROD-00842` en el mockup). Visto en las capturas INV-01 e INV-06. | Corregido | 06/12/2026 | PR #233 (#215) |
| HAL-020 | Con un producto seleccionado, la ficha es editable sin pulsar «Actualizar producto»: el combo de proveedor se despliega y «Crear producto» y «Dar de baja» siguen habilitados. Es el caso de HAL-005 en Inventario. Visto en la captura INV-06. | Corregido | 06/12/2026 | PR #230 (#213) |
| HAL-021 | La disposición no coincide con el mockup aprobado: la pantalla apila filtros, tarjetas, tabla y ficha, y el mockup tiene tres columnas. Visto en las capturas INV-01 e INV-06. | Corregido | 17/12/2026 | PR #251 (#227): la pantalla sigue la disposición en tres columnas de su mockup (DEC-095); se pasa a cerrado en el cierre de S3 (#138) |
| HAL-022 | Entre las tarjetas y la ficha, la tabla de productos muestra una o dos filas de las siete del resultado. Visto en las capturas INV-01 e INV-06; falta comprobarlo al tamaño mínimo, donde la vista (`MinHeight` 600) además dejaría fuera la ficha. | Corregido | 06/12/2026 | PR #232 (#214): la tabla tiene un alto mínimo y su propia barra; se pasa a cerrado en el cierre de S3 (#138) |
| HAL-023 | Las tarjetas de métodos de pago se muestran en una franja horizontal con barra de desplazamiento, y la segunda («Yape») queda cortada: solo se leen sus iniciales. Visto en las capturas PAG-01 y PAG-02. | Corregido | 06/12/2026 | PR #232 (#214): las tarjetas y los títulos de PAG se leen completos; se pasa a cerrado en el cierre de S3 (#138) |
| HAL-024 | La tabla de usuarios se corta por la derecha: su tercera columna queda fuera de la ventana. La vista fija un ancho mínimo de 1000 px, mayor que el espacio del contenido. Visto en la captura USR-01. | Corregido | 06/12/2026 | PR #232 (#214): la vista ya no fija un ancho mínimo mayor que el área de contenido; se pasa a cerrado en el cierre de S3 (#138) |
| HAL-025 | Al iniciar sesión se abre la pantalla de demostración de PDF en vez de una pantalla del producto. | Corregido | 06/12/2026 | PR #235 (#216) |
| HAL-026 | Con una cuenta seleccionada, «Crear» registra otra cuenta a partir de la ficha: se cambió el nombre de `tecnico_prueba` sin pulsar «Actualizar» y se creó `tecnico_tecnico_copia` con su rol y estado. Es el caso de HAL-004 en Usuarios. | Corregido | 06/12/2026 | PR #230 (#213) |
| HAL-027 | La ficha de una cuenta es editable sin pulsar «Actualizar», y durante la edición «Crear», «Actualizar» y «Eliminar» siguen habilitados. | Corregido | 06/12/2026 | PR #230 (#213) |
| HAL-028 | La ficha del proveedor es editable sin pulsar «Actualizar proveedor» (se modificó el teléfono), y durante la edición «Crear proveedor» y «Dar de baja» siguen habilitados. | Corregido | 06/12/2026 | PR #230 (#213) |
| HAL-029 | Con el aviso de vencimientos visible, la tabla de proveedores no aparece y los botones de la ficha se cortan, aun al tamaño inicial (1180x720). Al mínimo (1080x600) solo se ve el encabezado de la ficha: campos y botones quedan fuera de la ventana. | Corregido | 06/12/2026 | PR #232 (#214): el contenido se desplaza dentro de la ventana y la pantalla se usa al tamaño inicial y al mínimo (AUD-PAN-001); se pasa a cerrado en el cierre de S3 (#138) |
| HAL-030 | Con el aviso de vencimientos visible, la tabla de productos desaparece al tamaño inicial, y al mínimo los campos y botones de la ficha quedan fuera de la ventana. | Corregido | 06/12/2026 | PR #232 (#214): el contenido se desplaza dentro de la ventana y la pantalla se usa al tamaño inicial y al mínimo (AUD-PAN-001); se pasa a cerrado en el cierre de S3 (#138) |
| HAL-031 | Con `tecnico_prueba`, la ficha del producto es editable (se modificó el precio), aunque los botones están deshabilitados con su motivo. Debería ser de solo lectura para la Técnica. | Corregido | 06/12/2026 | PR #230 (#213) |
| HAL-032 | La ficha de la remesa muestra el identificador interno («ID: 6»; «Nuevo» si está vacía). | Corregido | 06/12/2026 | PR #233 (#215) |
| HAL-033 | Con un método seleccionado, «Crear» registra otro a partir de la ficha: con «Yape» seleccionado y el nombre cambiado a «YapeX» sin pulsar «Modificar», se creó «YapeX». | Corregido | 06/12/2026 | PR #230 (#213) |
| HAL-034 | La ficha del método de pago es editable sin pulsar «Modificar». | Corregido | 06/12/2026 | PR #230 (#213) |
| HAL-035 | Al tamaño mínimo con el aviso visible, «Eliminar» se corta por abajo, los títulos «Selecciona el Método de Pago» y «Ficha del Método de Pago» se cortan, y solo se ve la primera tarjeta. | Corregido | 06/12/2026 | PR #232 (#214): el contenido se desplaza dentro de la ventana y la pantalla se usa al tamaño inicial y al mínimo (AUD-PAN-001); se pasa a cerrado en el cierre de S3 (#138) |
| HAL-036 | Con una restricción seleccionada, «Crear» registra otra con sus datos: se cambió la condición de la de Ibuprofeno sin pulsar «Actualizar» y se creó una restricción nueva. | Corregido | 06/12/2026 | PR #230 (#213) |
| HAL-037 | La ficha de la restricción es editable sin pulsar «Actualizar». | Corregido | 06/12/2026 | PR #230 (#213) |
| HAL-038 | Ya al tamaño inicial se cortan el botón «Buscar», el botón de baja y la columna «Estado» de la tabla; al mínimo quedan fuera también los botones de la ficha. La vista fija un ancho mínimo de 1000 px. | Corregido | 06/12/2026 | PR #232 (#214): la vista ya no fija un ancho mínimo mayor que el área de contenido; se pasa a cerrado en el cierre de S3 (#138) |
| HAL-039 | Las tarjetas de restricciones no tienen el color por tipo del mockup. | Corregido | 17/12/2026 | PR #251 (#227): el color por tipo va en la celda `tipo_restriccion` de la tabla, porque las tarjetas se retiraron (DEC-096); se pasa a cerrado en el cierre de S3 (#138) |
| HAL-040 | La pantalla de alertas muestra códigos de la documentación: «ALV — Alertas de vencimiento», «Consulta y gestión ESP-0013 a ESP-0016» y la etiqueta «Conteo RNF-0010:». | Corregido | 06/12/2026 | PR #233 (#215) |
| HAL-041 | El Administrador ve en «Modificar» deshabilitado el motivo «Solo disponible para el Administrador.», que es solo para la Técnica. | Corregido | 06/12/2026 | PR #235 (#216) |
| HAL-042 | «Registrar alerta» sigue habilitado con una alerta seleccionada, y al pulsar «Modificar» siguen habilitados «Registrar alerta» y «Eliminar alerta». | Corregido | 06/12/2026 | PR #230 (#213) |
| HAL-043 | El filtro de lote de Alertas solo ofrecía los lotes no retirados del resultado, perdía los demás después de filtrar y volvía a decir «Todos los lotes» con la tabla filtrada; la ficha de un retiro sin remesa dejaba el lote en blanco. | Corregido | 11/12/2026 | PR #240 (#217); el filtro identifica el lote por número y medicamento (DEC-106) |
| HAL-044 | Al tamaño mínimo con el aviso visible, los botones de la ficha se cortan y la tabla queda fuera de la ventana; al tamaño inicial la tabla muestra una fila y media. | Corregido | 06/12/2026 | PR #232 (#214): el contenido se desplaza dentro de la ventana y la pantalla se usa al tamaño inicial y al mínimo (AUD-PAN-001); se pasa a cerrado en el cierre de S3 (#138) |
| HAL-045 | Con una orden seleccionada, «Crear orden» registra otra con su proveedor, motivo y líneas: con ORD-2026-001 seleccionada se creó una orden nueva. | Corregido | 06/12/2026 | PR #230 (#213) |
| HAL-046 | El comentario y las líneas de una orden se pueden modificar sin pulsar «Actualizar», y «Crear orden» y «Eliminar» siguen habilitados. | Corregido | 06/12/2026 | PR #230 (#213) |
| HAL-047 | Al actualizar un comprobante, el botón dice «Confirmar actualización» y el bloque sigue titulado «Registrar comprobante». | Corregido | 06/12/2026 | PR #235 (#216) |
| HAL-048 | El motivo de la Técnica en «Actualizar» y «Anular» de Comprobantes no es el de DEC-075. | Corregido | 06/12/2026 | PR #235 (#216) |
| HAL-049 | Ya al tamaño inicial, la columna «Detalle de la venta» se corta por la derecha: la columna «Subtotal», el combo de método de pago y «Registrar venta». En la tabla de detalle se lee «Parac» y «PA» en vez del medicamento y el lote. | Corregido | 06/12/2026 | PR #232 (#214): la vista ya no fija un ancho mínimo mayor que el área de contenido; se pasa a cerrado en el cierre de S3 (#138) |
| HAL-050 | El rol se muestra con el nombre del enum, «Tecnico», sin tilde: en el pie del menú, en las tarjetas y la tabla de Usuarios y en el combo de rol. | Corregido | 06/12/2026 | PR #233 (#215) |
| HAL-051 | Los formatos de fecha y número no son uniformes: mes/día en Alertas, «$» en Comprobantes y coma decimal en la ficha de Inventario. | Corregido | 06/12/2026 | PR #235 (#216) |
| HAL-052 | Ninguna pantalla de mantenimiento (Usuarios, Proveedores, Métodos de pago, Restricciones, Alertas, Devoluciones) tenía forma de vaciar la ficha ni de cancelar una edición. | Corregido | 16/12/2026 | PR del #228; cada pantalla tiene su `<MOD>-BTN-LIMPIAR-<ENTIDAD>` (DEC-097) |
| HAL-053 | Tarjetas y tabla muestran el mismo resultado también en Proveedores, Inventario, Métodos de pago, Restricciones y Alertas, como HAL-002 (Usuarios) y HAL-009 (Lotes). | Corregido | 16/12/2026 | PR #249 (#226): la consulta se muestra solo en la tabla y se retiran las tarjetas que la repetían (DEC-096); se pasa a cerrado en el cierre de S3 (#138) |
| HAL-054 | Alertas, Devoluciones y Comprobantes apilan sus bloques en vertical; sus mockups aprobados tienen tres columnas. Es lo mismo que HAL-008, HAL-016 y HAL-021. | Corregido | 17/12/2026 | PR #251 (#227): la pantalla sigue la disposición en tres columnas de su mockup (DEC-095); se pasa a cerrado en el cierre de S3 (#138) |
| HAL-055 | Los combos cortan el texto elegido sin forma de leerlo completo. | Corregido | 06/12/2026 | PR #235 (#216) |
| HAL-056 | Al pulsar en el menú el módulo que ya está abierto, los datos desaparecían y quedaba solo la plantilla vacía, porque la navegación creaba otra VistaModelo que la vista reutilizada nunca inicializaba. Pasaba también con el aviso de vencimientos estando en Alertas. | Corregido | 16/12/2026 | PR #246 (#231); el módulo abierto conserva su tabla, su selección y la ficha en edición |
| HAL-057 | El menú no indicaba qué módulo estaba abierto: ningún botón quedaba marcado, tampoco Ventas al iniciar sesión (DEC-102). El resaltado que se veía era solo el del puntero. | Corregido | 16/12/2026 | PR del #237; el botón del módulo abierto lleva fondo más oscuro, barra blanca, negrita y el estado «Abierto» (DEC-105) |
| HAL-058 | La tarjeta de Ventas `VEN-CRD-PRODUCTO` estaba en un `Border`, que no tiene par de automatización: UI Automation no encontraba su identificador. | Corregido | 17/12/2026 | PR del #236; la tarjeta usa `PanelIdentificado` (DEC-104) y UI Automation la encuentra en las vistas Raw y Control, una por producto. `DEV-CRD-ORDEN` también aparece en las dos vistas, como `ListBoxItem` |
| HAL-059 | `DOC-CRD-VENTA` identificaba el bloque único «Detalle de la venta seleccionada» y las ventas pendientes se elegían solo en un combo, aunque ESP-0009 y `ART-MKP-DOC-0001` cargan una tarjeta por venta en `DOC-PNL-VENTAS`. | Corregido | 17/12/2026 | PR del #236; `DOC-PNL-VENTAS` muestra una `DOC-CRD-VENTA` por venta pendiente, con código, fecha y monto, que filtran `DOC-SRH-VENTA` y `DOC-FEC-FILTRO-VENTA`. `DOC-BTN-SELECCIONAR-VENTA` lleva el código a `DOC-CMB-CODIGO-VENTA` y el total a `DOC-LBL-MONTO-TOTAL`; el bloque de detalle ya no lleva identificador de tarjeta |
| HAL-060 | INV: la ficha de un producto cuyo proveedor está dado de baja dejaba el proveedor en blanco, porque el combo solo tenía proveedores activos. Confirma AUD-PAN-012, en el código (`InventarioViewModel.cs:472-474`). Encontrado en el #217. | Corregido | 11/12/2026 | PR #240 (#217); comprobado en la aplicación con Laboratorios del Pacifico SAC dado de baja |
| HAL-061 | LOT: la ficha de una remesa dejaba en blanco el medicamento si estaba descontinuado y el proveedor si estaba dado de baja, porque los combos solo tenían disponibles y activos. Confirma el resto de AUD-PAN-014, en el código (`LotesViewModel.cs:452`); lo del proveedor se vio en la misma revisión. Encontrado en el #217. | Corregido | 11/12/2026 | PR #240 (#217); comprobado en la aplicación con AMO-PROX-001 |
| HAL-062 | DEV: el filtro de proveedor solo ofrecía proveedores activos, así que las órdenes de un proveedor dado de baja no se podían buscar por proveedor. Confirma AUD-PAN-037, en el código (`DevolucionesViewModel.cs:280-291`). Encontrado en el #217. | Corregido | 11/12/2026 | PR #240 (#217); comprobado en la aplicación con ORD-2026-002 |
| HAL-063 | En la tarjeta de Ventas `VEN-CRD-PRODUCTO` el precio se lee «S/  2.50», con dos espacios: el texto «S/ » y el monto van en dos `Run` separados por un salto de línea, que añade otro espacio. DEC-101 fija «S/ 0.00», como ya muestra el total de la venta. | Corregido | 17/12/2026 | PR del #253; un solo `Run` con el formato `Moneda` (DEC-101) |
| HAL-064 | Al abrir Ventas, el filtro «Acción terapéutica» (`VEN-CMB-FILTRO-ACCION-TERAPEUTICA`) se ve vacío en lugar de mostrar «Todas». El filtro funciona: solo falta el texto. `VentaViewModel.InicializarAsync` vacía la lista de opciones, el combo pierde su selección y, como el valor no cambió, nadie le avisa. | Corregido | 18/12/2026 | PR del #272; la VistaModelo avisa la selección después de cargar las opciones y conserva la acción elegida, o «Todas» si ya no figura |
| HAL-065 | Al abrir Ventas, el filtro «Acción terapéutica» (`VEN-CMB-FILTRO-ACCION-TERAPEUTICA`) sigue vacío en lugar de mostrar «Todas»: la corrección de HAL-064 (#272) pasa sus pruebas, pero no funciona en la aplicación. El catálogo se muestra completo: solo falta el texto. Si `VentaViewModel.CargarAccionesTerapeuticas` conserva «Todas» en la lista y quita solo las demás opciones, en lugar de vaciarla, el combo la muestra; se comprobó con un cambio temporal. Las pruebas imitan al combo y no reproducen lo que hace el de WPF. | Corregido | 19/12/2026 | PR del #279, junto con el #112; la recarga conserva las opciones de la lista en lugar de vaciarla, y se comprobó en la aplicación |
| HAL-066 | Con la ventana al tamaño mínimo (1080x600), el menú no cabe y no se desplaza: «Cotizaciones» se ve cortado y «Cerrar sesión» (`USR-BTN-CERRAR-SESION`) queda fuera de la ventana. | Corregido | 19/12/2026 | PR del #114: «FARMASIL» y «Cerrar sesión» quedan fijos y los módulos se desplazan (DEC-127) |

## 6. Origen de los hallazgos de esta versión

HAL-001 a HAL-003 los registró R1 (Leyni) el 22/11/2026 al probar a mano el inicio de sesión (#88) y la pantalla de Usuarios (#68) contra `DB_FARMASIL_PRUEBAS`, con las cuentas `admin_prueba` y `tecnico_prueba`. HAL-003 lo advirtió el agente al implementar el #88 y lo confirmó esa prueba.

HAL-004 a HAL-014 los registró Leyni el 03/12/2026 al probar a mano la pantalla de Lotes (#93) con `admin_prueba`.

HAL-015 a HAL-025 se registraron el 04/12/2026 en la auditoría de pantallas (#210). Salen de las capturas que Leyni tomó con la aplicación para la guía exploratoria (#188), en `docs/pruebas/evidencias-pdf/`. El agente las comparó con el código, que no ha cambiado desde que se tomaron. Las capturas no registran el tamaño de la ventana, así que lo que depende del tamaño mínimo sigue por confirmar en la sección 7 de `17-auditoria-pantallas.md`.

HAL-026 a HAL-055 los registró el agente el 05/12/2026 al recorrer la aplicación en la auditoría de pantallas (#210). Usó `DB_FARMASIL_PRUEBAS` recién creada y las cuentas `admin_prueba` y `tecnico_prueba`, con la ventana a 1180x720 y a 1080x600 y el aviso de vencimientos visible. Las capturas están en `docs/pruebas/evidencias-pdf/auditoria/` y se citan en la sección 4 de `17-auditoria-pantallas.md`.

HAL-056 lo registró Leyni el 06/12/2026 al probar las pantallas para las capturas del #214 y el agente confirmó la causa leyendo `NavegacionServicio` y `ComandoAlCargar`; no se corrige en el #214.

HAL-057 a HAL-059 los registró el agente el 06/12/2026 al aplicar el #216. HAL-057 salió al comprobar DEC-102: el Arquitecto confirmó que el indicador del módulo abierto no era parte de esa decisión. HAL-058 y HAL-059 salieron al comprobar con UI Automation los identificadores de AUD-PAN-003, 040 y 044 (DEC-104), sobre `DB_FARMASIL_PRUEBAS` con `admin_prueba`.

HAL-063 lo registró el agente el 17/12/2026 al comprobar con UI Automation las tarjetas de Ventas en el #236, sobre `DB_FARMASIL_PRUEBAS` con `admin_prueba`. No se corrige en el #236: necesita su propio issue.

HAL-064 lo registró el agente el 18/12/2026 al comprobar la actualización de una venta en el #111, con la pantalla real sobre `DB_FARMASIL_INTEGRACION`. Ya ocurre en `main`. No se corrige en el #111: necesita su propio issue.

HAL-065 lo registró el agente el 19/12/2026 al recorrer una venta completa en el #112, con la pantalla real sobre `DB_FARMASIL_INTEGRACION`. Ya ocurre en `main`. No se corrige en el #112: necesita su propio issue. La corrección se comprueba en la aplicación, no solo con las pruebas.

HAL-066 lo registró el agente el 19/12/2026 al medir el menú con UI Automation en el #114, con la pantalla real sobre `DB_FARMASIL_INTEGRACION` a 1080x600. Se corrige en el mismo #114 por indicación del Arquitecto, porque ese issue rehace el menú.
