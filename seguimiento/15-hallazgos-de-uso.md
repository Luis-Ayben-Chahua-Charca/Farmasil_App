# Hallazgos de uso — FARMASIL

| Artefacto | Hallazgos de uso |
| --- | --- |
| Versión | 03.00 |
| Fecha | 04/12/2026 |
| Responsable | AUT-0001 |

## Historial de versiones

| Versión | Fecha | Cambio |
| --- | --- | --- |
| 01.00 | 22/11/2026 | Issue #88: se crea el documento y se registra su convención (DEC-081). Primeros hallazgos, HAL-001 a HAL-003, tomados de la prueba manual del inicio de sesión y de Usuarios. |
| 02.00 | 03/12/2026 | Issue #93: prueba manual de Lotes por Leyni; se registran HAL-004 a HAL-014. |
| 03.00 | 04/12/2026 | Issue #210: auditoría de pantallas; se registran HAL-015 a HAL-025, vistos en las capturas de la guía exploratoria (#188). Lo visto solo en el código queda por confirmar en `17-auditoria-pantallas.md`. |

## 1. Para qué existe

Hay cosas que ninguna especificación, revisión de código ni prueba automática descubre: solo se ven usando la aplicación. Un botón que sobra, dos listas que muestran lo mismo, un campo que pierde el foco. Este documento reúne esos **hallazgos de uso** para que no se pierdan en un chat o en la memoria de quien los vio, y para que cada uno termine en su propio issue o se descarte con una razón.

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
4. **Convertir en issue.** Cada hallazgo que se corrige tiene su **propio issue**, con la etiqueta del módulo (`mod:XXX`), y su número se anota en la columna *Issue*. El estado pasa a *En issue*. Varios hallazgos del mismo módulo pueden compartir un issue solo si se corrigen juntos en el mismo cambio.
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
| HAL-001 | El botón «Actualizar» (`USR-BTN-ACTUALIZAR-USUARIO`) parece innecesario. Seleccionar una cuenta, en una tarjeta o en una fila de la tabla, ya carga la ficha, y «Actualizar» solo la pasa a edición. Al usuario le resulta confuso. Posible solución: quitar el botón y habilitar «Guardar cambios» al modificar un campo. | USR | Usabilidad | Media | Nuevo | 22/11/2026 | ESP-0035, ILA-0035, DEC-062, DEC-068, issue #68 | |
| HAL-002 | Las tarjetas de cuentas (`USR-PNL-CUENTAS`) y la tabla (`USR-TBL-USUARIOS`) muestran los mismos datos: nombre de usuario, rol y estado. Son dos listas redundantes de la misma consulta. Quitar una contradice DEC-062 y el mockup `ART-MKP-USR-0001`, así que antes del issue hace falta una `DEC` nueva y, de preferencia, la opinión de la dueña (agenda de la sección 4 del registro). | USR | Diseño | Baja | Nuevo | 22/11/2026 | DEC-062, DEC-068, ART-MKP-USR-0001 | |
| HAL-003 | En el inicio de sesión, al inhabilitarse el formulario mientras se verifica, el campo de contraseña pierde el foco y no vuelve a tenerlo. Si el intento falla, hay que hacer clic otra vez para escribir de nuevo. Debería recuperar el foco al terminar. | USR | Usabilidad | Baja | Nuevo | 22/11/2026 | DEC-080, issue #88 | |
| HAL-004 | Con una remesa seleccionada, «Crear remesa» sigue habilitado y la ficha es editable sin pulsar «Actualizar». Pulsarlo sin cambios avisa que el lote ya existe, pero si se altera un carácter del número de lote (por error o descuido) se registra una remesa que no existe físicamente, con sus existencias. En LOT apareció con la subsanación del PR #198, que quitó «Nueva remesa» y dejó «Crear» siempre habilitado. Inventario y Proveedores habilitan «Crear» del mismo modo: en las capturas PRV-02 y PRV-03 de la guía exploratoria quedó un proveedor duplicado con otro RUC. Visto por Leyni como `admin_prueba` en Lotes. | LOT | Defecto | Alta | Nuevo | 03/12/2026 | ESP-0041, ESP-0043, DEC-046, #101, PR #198; INV y PRV | — |
| HAL-005 | Al seleccionar una remesa, la ficha queda editable (proveedor, número de lote, vencimiento y existencias) antes de pulsar «Actualizar», y durante la edición «Crear remesa» y «Dar de baja» siguen habilitados. Se esperaba la ficha en solo lectura hasta pulsar «Actualizar» y, en edición, solo «Guardar cambios». Métodos de pago ya deshabilita «Crear» mientras se edita. | LOT | Usabilidad | Media | Nuevo | 03/12/2026 | ESP-0042, ESP-0043, DEC-046 | — |
| HAL-006 | No hay forma de vaciar la ficha después de seleccionar una remesa para digitar una nueva desde cero, ni de cancelar una edición. Posible solución: un botón dedicado («Nueva remesa») que limpie la ficha y habilite «Crear remesa». Necesita una `DEC` y su identificador en la guía de nomenclatura. | LOT | Usabilidad | Media | Nuevo | 03/12/2026 | ESP-0041, DEC-060, PR #198 | — |
| HAL-007 | Con la ventana pequeña la pantalla de Lotes no tiene barra de desplazamiento: la tabla desaparece y la ficha y sus botones quedan cortados, así que no se pueden usar. El aviso de vencimientos resta todavía más alto. Revisar las demás pantallas con la ventana al tamaño mínimo. | LOT | Defecto | Alta | Nuevo | 03/12/2026 | ART-MKP-LOT-0001, #109; INV y PRV | — |
| HAL-008 | La disposición no coincide con el mockup aprobado: este tiene los filtros arriba y tres columnas (tarjetas con color según el caso, ficha en vertical, y tabla con los botones), y la pantalla apila todo en vertical, con tarjetas sin color. | LOT | Diseño | Media | Nuevo | 03/12/2026 | ART-MKP-LOT-0001, DEC-054 | — |
| HAL-009 | Las tarjetas (`LOT-PNL-REMESAS`) y la tabla (`LOT-TBL-LOTES`) muestran el mismo resultado de la consulta y casi los mismos datos: se perciben como dos listas redundantes. Quitar una o darle otro contenido contradice DEC-062 y ESP-0042, así que antes del issue hace falta una `DEC`. | LOT | Diseño | Baja | Nuevo | 03/12/2026 | ESP-0042, DEC-062, HAL-002 | — |
| HAL-010 | Las tarjetas y la tabla muestran el estado como «BloqueadoPorDevolucion», el nombre interno del código, en vez de «Bloqueado por devolucion». La ficha sí lo muestra bien. | LOT | Defecto | Media | Nuevo | 03/12/2026 | DEC-031, ESP-0042 | — |
| HAL-011 | La columna «Proveedor» de la tabla de lotes muestra el identificador (1, 2, 3) en vez de la razón social. | LOT | Defecto | Media | Nuevo | 03/12/2026 | ESP-0042 | — |
| HAL-012 | El filtro «Medicamento» no tiene la opción «Todos»: una vez elegido uno no se puede quitar el filtro. Además solo ofrece medicamentos «Disponible», así que no se pueden filtrar las remesas de uno descontinuado. | LOT | Defecto | Media | Nuevo | 03/12/2026 | ESP-0042, DEC-061 | — |
| HAL-013 | En una remesa que figura en una orden de devolución el proveedor se puede cambiar en la ficha, y el rechazo llega recién al guardar. Cumple ESP-0043, pero sería más claro deshabilitar el combo y explicar el motivo. | LOT | Mejora | Baja | Nuevo | 03/12/2026 | ESP-0043, DEC-055 (H3) | — |
| HAL-014 | En el pie del menú se corta el texto de la sesión: se lee «admin_prueba · Administrad». | GEN | Defecto | Baja | Nuevo | 03/12/2026 | #88 | — |
| HAL-015 | Cada tarjeta de proveedor lleva un botón «Seleccionar» (`PRV-BTN-SELECCIONAR-PROVEEDOR`) que no figura en el inventario de PRV de la guía de nomenclatura ni en el mockup, donde la tarjeta misma se selecciona (`PRV-CRD-PROVEEDOR`: «Seleccionarla equivale a seleccionar su fila»). Visto en la captura PRV-03 de la guía exploratoria. | PRV | Diseño | Baja | Nuevo | 04/12/2026 | DEC-060, DEC-062, ART-MKP-PRV-0001, #210 | — |
| HAL-016 | La disposición no coincide con el mockup aprobado: la pantalla apila filtros, tarjetas, tabla y ficha en vertical, y el mockup tiene tres columnas (tarjetas con borde de color según el estado, ficha, y tabla con los botones). Visto en la captura PRV-03. | PRV | Diseño | Media | Nuevo | 04/12/2026 | ART-MKP-PRV-0001, DEC-054, HAL-008, #210 | — |
| HAL-017 | Entre las tarjetas y la ficha, la tabla de proveedores muestra una sola fila aunque la consulta devuelve cinco, con la ventana por encima del tamaño mínimo. Visto en la captura PRV-03. | PRV | Defecto | Media | Nuevo | 04/12/2026 | ART-MKP-PRV-0001, HAL-007, #210 | — |
| HAL-018 | La ficha del proveedor muestra «ID:» con el identificador interno («Nuevo» si está vacía), aunque DEC-063 decide no mostrar `id_proveedor`. Visto en la captura PRV-03. | PRV | Defecto | Baja | Nuevo | 04/12/2026 | DEC-063, #210 | — |
| HAL-019 | Las tarjetas («ID: 3»), la tabla (columna «ID») y la ficha («ID: 6») de Inventario muestran el identificador interno del producto en vez del código con formato (`PROD-00842` en el mockup). Visto en las capturas INV-01 e INV-06. | INV | Defecto | Media | Nuevo | 04/12/2026 | DEC-048, ART-MKP-INV-0001, #210 | — |
| HAL-020 | Con un producto seleccionado, la ficha es editable sin pulsar «Actualizar producto»: el combo de proveedor se despliega y «Crear producto» y «Dar de baja» siguen habilitados. Es el caso de HAL-005 en Inventario. Visto en la captura INV-06. | INV | Usabilidad | Media | Nuevo | 04/12/2026 | DEC-046, HAL-005, #210 | — |
| HAL-021 | La disposición no coincide con el mockup aprobado: la pantalla apila filtros, tarjetas, tabla y ficha, y el mockup tiene tres columnas. Visto en las capturas INV-01 e INV-06. | INV | Diseño | Media | Nuevo | 04/12/2026 | ART-MKP-INV-0001, DEC-054, HAL-008, #210 | — |
| HAL-022 | Entre las tarjetas y la ficha, la tabla de productos muestra una o dos filas de las siete del resultado. Visto en las capturas INV-01 e INV-06; falta comprobarlo al tamaño mínimo, donde la vista (`MinHeight` 600) además dejaría fuera la ficha. | INV | Defecto | Media | Nuevo | 04/12/2026 | ART-MKP-INV-0001, HAL-007, #210 | — |
| HAL-023 | Las tarjetas de métodos de pago se muestran en una franja horizontal con barra de desplazamiento, y la segunda («Yape») queda cortada: solo se leen sus iniciales. Visto en las capturas PAG-01 y PAG-02. | PAG | Defecto | Baja | Nuevo | 04/12/2026 | ART-MKP-PAG-0001, #210 | — |
| HAL-024 | La tabla de usuarios se corta por la derecha: su tercera columna queda fuera de la ventana. La vista fija un ancho mínimo de 1000 px, mayor que el espacio del contenido. Visto en la captura USR-01. | USR | Defecto | Media | Nuevo | 04/12/2026 | ART-MKP-USR-0001, HAL-007, #210 | — |
| HAL-025 | Al iniciar sesión se abre la pantalla de demostración de PDF («FARMASIL: ejemplo de integración PDFsharp + MigraDoc 6.2.4», con el botón «Generar PDF de ejemplo») en vez de una pantalla del producto. Visto en la captura COM-02. | GEN | Defecto | Media | Nuevo | 04/12/2026 | DEC-078, #84, #210 | — |

## 5. Hallazgos cerrados

| Código | Hallazgo | Estado | Cerrado | PR o razón |
| --- | --- | --- | --- | --- |
| | Sin entradas todavía. | | | |

## 6. Origen de los hallazgos de esta versión

HAL-001 a HAL-003 los registró R1 (Leyni) el 22/11/2026 al probar a mano el inicio de sesión (#88) y la pantalla de Usuarios (#68) contra `DB_FARMASIL_PRUEBAS`, con las cuentas `admin_prueba` y `tecnico_prueba`. HAL-003 lo advirtió el agente al implementar el #88 y lo confirmó esa prueba.

HAL-004 a HAL-014 los registró Leyni el 03/12/2026 al probar a mano la pantalla de Lotes (#93) con `admin_prueba`.

HAL-015 a HAL-025 se registraron el 04/12/2026 en la auditoría de pantallas (#210). Salen de las capturas que Leyni tomó con la aplicación para la guía exploratoria (#188), en `docs/pruebas/evidencias-pdf/`. El agente las comparó con el código, que no ha cambiado desde que se tomaron. Las capturas no registran el tamaño de la ventana, así que lo que depende del tamaño mínimo sigue por confirmar en la sección 7 de `17-auditoria-pantallas.md`.
