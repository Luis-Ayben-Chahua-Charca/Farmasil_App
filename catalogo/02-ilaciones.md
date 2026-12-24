# Ilaciones de Requisitos — FARMASIL

# Módulo 1 — Gestión de ventas (EDU-0001)

| Código ilación | ILA-0001 |
| --- | --- |
| Nombre | Creación del registro de venta |
| Versión | 15.00 |
| Fecha | 24/12/2026 |
| Autor de la plantilla | AUT-0003 |
| Actor | ACT-0001, ACT-0002 |
| Fuente | FUE-0001 |
| Experto | Ninguno |
| Código educción | EDU-0001 |
| Código especificación | ESP-0001 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador' o 'Tecnico'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_LOTES** tiene al menos una remesa vendible: medicamento y remesa en estado 'Disponible', `stock_actual` mayor a cero y `fecha_vencimiento` posterior a la fecha de la venta.<br>5. La tabla **DB_FARMASIL.TBL_METODOS_PAGO** tiene al menos un método con `estado` = 'Activo'.<br>6. Se carga el mockup **ART-MKP-VEN-0001**. |
| Procedimiento | 1. El usuario accede al módulo de ventas y visualiza el mockup **ART-MKP-VEN-0001**, organizado en tres secciones: la vista del inventario, el detalle del medicamento y el detalle de la venta.<br>2. El sistema registra automáticamente la fecha y hora de la transacción y la muestra en **VEN-LBL-FECHA-VENTA**, que no es editable.<br>3. En la vista del inventario, el sistema muestra el catálogo de los medicamentos que se pueden vender, con su stock vendible: únicamente medicamentos 'Disponible' con al menos una remesa vendible, que obtiene de Lotes con `ILotes.medicamentosVendibles()` (DEC-044), sin leer Inventario. El usuario puede buscar medicamentos y filtrar el catálogo por acción terapéutica, que muestra los que la tienen entre las suyas, y elige un medicamento.<br>4. En el detalle del medicamento, el sistema muestra el medicamento elegido con su nombre, acción terapéutica y stock vendible en unidades, y propone la remesa vendible con la fecha de vencimiento más próxima, según el criterio FEFO. El usuario puede elegir otra remesa cuando la caja física que tiene en la mano es distinta. Solo se listan remesas vendibles, cada una con su número de lote y su marca. En **VEN-CMB-PRESENTACION-VENTA** elige cómo se vende, por unidad, blíster o caja, entre las presentaciones de esa remesa, cada una con sus unidades y su precio; empieza en la unidad.<br>5. El usuario ingresa la cantidad, que cuenta presentaciones, en el detalle del medicamento.<br>6. El usuario presiona **VEN-BTN-AGREGAR-PRODUCTO** para pasar la línea al detalle de la venta.<br>7. El sistema valida que la cantidad sea un entero positivo y que sus unidades, sumadas a las de todas las líneas de la misma remesa, no excedan el `stock_actual` de la remesa seleccionada; si la remesa ya figura con esa presentación, acumula la cantidad en su línea. Toma el precio de la presentación elegida y agrega la línea, con el lote, la presentación y la marca, a **VEN-TBL-DETALLE-VENTA**.<br>8. El sistema verifica la vendibilidad de la remesa (medicamento 'Disponible', remesa 'Disponible', existencias y vencimiento posterior a la fecha de la venta) y evalúa todas las restricciones activas del medicamento en **DB_FARMASIL.TBL_RESTRICCIONES_VENTA**. Si el medicamento está descontinuado o la remesa está vencida o no está disponible, impide agregar la línea y muestra el motivo. Si alguna restricción es 'Bloqueante' y no se confirmó ya en esta venta, muestra **VEN-MDL-CONFIRMAR-RESTRICCION** con la condición y el motivo de cada una de ellas: con **VEN-BTN-CONFIRMAR-SI** agrega la línea y con **VEN-BTN-CONFIRMAR-NO** no la agrega. Las restricciones 'Informativa' se muestran todas.<br>9. El usuario repite los pasos 3 a 8 por cada medicamento que forme parte de la venta.<br>10. El usuario puede retirar una línea agregada por error seleccionándola y presionando **VEN-BTN-QUITAR-PRODUCTO**, o restarle una presentación con **VEN-BTN-REDUCIR-CANTIDAD** («Quitar uno»), que se deshabilita cuando solo queda una. Si retira la última línea, el sistema olvida las restricciones confirmadas.<br>11. El sistema calcula el monto total como la suma de cantidad por precio unitario de todas las líneas y lo muestra en **VEN-LBL-MONTO-TOTAL**.<br>12. El usuario selecciona el método de pago en **VEN-CMB-METODO-PAGO**.<br>13. El usuario presiona **VEN-BTN-CREAR-VENTA**.<br>14. El sistema valida que exista al menos una línea de detalle y que se haya seleccionado un método de pago, y vuelve a validar la vendibilidad y las existencias de cada remesa. También vuelve a leer las restricciones activas, y rechaza la venta si hay una 'Bloqueante' sin confirmar.<br>15. El sistema inicia una transacción. Descuenta del `stock_actual` en **DB_FARMASIL.TBL_LOTES** las unidades vendidas, una vez por remesa, y actualiza el estado de cada una con la regla única del estado de la remesa (ILA-0043, paso 8), de modo que toda remesa cuyo stock quede en cero pasa a 'Agotado'. Después registra la cabecera en **DB_FARMASIL.TBL_REGISTRO_VENTAS** y una fila por cada línea en **DB_FARMASIL.TBL_DETALLE_VENTAS**, con su `id_lote`, su presentación, las unidades que trae y el costo que tenía la remesa, y confirma la transacción.<br>16. El sistema actualiza **VEN-TBL-REGISTRO-VENTAS** y notifica el registro exitoso. |
| Postcondición | 1. La cabecera de la venta queda almacenada en **DB_FARMASIL.TBL_REGISTRO_VENTAS** con su `monto_total` igual a la suma del detalle.<br>2. Existe una fila en **DB_FARMASIL.TBL_DETALLE_VENTAS** por cada remesa y presentación vendida, con la cantidad, las unidades por presentación, el precio y el costo vigentes al momento de la venta. El costo queda vacío si la remesa no lo tenía.<br>3. El `stock_actual` de cada remesa vendida queda descontado, en unidades, en **DB_FARMASIL.TBL_LOTES**.<br>4. La venta se despliega en **VEN-TBL-REGISTRO-VENTAS**.<br>5. La venta queda disponible para la emisión de su comprobante tributario según ILA-0009.<br>6. La venta queda vinculada a las remesas exactas que salieron del estante, lo que hace posible el rastreo sanitario ante un retiro de lote de la DIGEMID.<br>7. Ninguna remesa vendida estaba vencida y ningún medicamento estaba descontinuado; una remesa aparece una sola vez por presentación en la venta.<br>8. Cada remesa vendida tiene un movimiento de venta en su historial, con el usuario de la sesión (ILA-0057). |
| Código de artefactos asociados | ART-MKP-VEN-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Reescrita para soportar la venta de varios productos en una misma transacción, operando sobre la cabecera **TBL_REGISTRO_VENTAS** y su detalle **TBL_DETALLE_VENTAS**. La versión anterior registraba un solo producto por venta e ignoraba la tabla de detalle, que ya existía en el modelo.<br>Se incorporó el descuento de stock, ausente en toda la versión anterior del catálogo, y la verificación cruzada contra restricciones de venta (EDU-0012) y alertas de vencimiento (EDU-0004), que hasta ahora quedaban como módulos aislados sin efecto sobre la venta.<br>Queda en estado Pendiente porque requiere incorporar al mockup **ART-MKP-VEN-0001** los componentes **VEN-BTN-AGREGAR-PRODUCTO**, **VEN-BTN-QUITAR-PRODUCTO**, **VEN-TBL-DETALLE-VENTA** y **VEN-LBL-MONTO-TOTAL**. Ver Anexo.<br>**Versión 07.00:** alinea la ilación con ESP-0001 v05.00 (AUD-gpt-001, AUD-claude-005, 021; DEC-033, DEC-034, DEC-036): predicado de vendibilidad, una línea por remesa con cantidad acumulada, todas las restricciones activas y estado de la remesa por la regla única.<br>**Versión 08.00:** (issue #65; DEC-066, EDU-0001 v05.00) los pasos 1 a 7 se reescriben sobre las tres secciones que la dueña pidió para **ART-MKP-VEN-0001** en la revisión de los mockups: vista del inventario alimentada por `ILotes.medicamentosVendibles()` (DEC-044), detalle del medicamento con la remesa FEFO y la cantidad, y detalle de la venta. Los pasos 3 a 5 describen la regla de negocio sin identificadores: los fija el issue #66 en ESP-0001, que hasta entonces conserva el procedimiento anterior. El cambio de nombre de la sección «Carrito de compras» a «Detalle de la venta» y el retiro del botón «Carrito de compras» se aplican en el issue #66. Siguen fuera de alcance el visor 3D, las sugerencias y la ubicación (PEN-027, PEN-030, PEN-029).<br>**Versión 09.00:** (issue #255; OBS-050, DEC-054) pasa a Concluido junto con ESP-0001, que ya no depende de exportar de nuevo el PNG de **ART-MKP-VEN-0001**.<br>**Versión 10.00:** (issue #294; DEC-131, HAL-067) alinea la ilación con ESP-0001 v08.00: una restricción 'Bloqueante' se confirma en la venta en lugar de impedir la línea (paso 8), y al registrar solo se rechaza una sin confirmar (paso 14).<br>**Versión 11.00:** (issue #309; DEC-140) alinea la ilación con ESP-0001 v09.00: una restricción 'Bloqueante' se confirma una sola vez por venta (paso 8) y se puede quitar una unidad de una línea (paso 10).<br>**Versión 12.00:** (issue #313, DEC-137) la remesa se elige y se lee con su marca, porque dos remesas del mismo medicamento pueden diferir solo en ella.<br>**Versión 13.00:** (issue #314, DEC-135) se vende por unidad, blíster o caja, con el precio y las unidades de cada remesa. El stock se cuenta siempre en unidades y se descuenta antes de registrar la venta, porque cada línea guarda el costo de su remesa. Alinea la ilación con ESP-0001 v11.00.<br>**Versión 14.00:** (issue #315, DEC-136) el filtro del catálogo encuentra el medicamento por cualquiera de sus acciones terapéuticas.<br>**Versión 15.00:** (issue #316, DEC-138) la venta deja un movimiento por remesa. Alinea la ilación con ESP-0001 v13.00. |

| Código ilación | ILA-0002 |
| --- | --- |
| Nombre | Consulta del registro de venta |
| Versión | 14.00 |
| Fecha | 23/12/2026 |
| Autor de la plantilla | AUT-0003 |
| Actor | ACT-0001, ACT-0002 |
| Fuente | FUE-0001 |
| Experto | Ninguno |
| Código educción | EDU-0001 |
| Código especificación | ESP-0002 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador' o 'Tecnico'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_REGISTRO_VENTAS** tiene entradas válidas.<br>5. Se carga el mockup **ART-MKP-VEN-0001**. |
| Procedimiento | 1. El usuario abre la pestaña **VEN-PNL-VENTAS-REGISTRADAS** de **ART-MKP-VEN-0001**.<br>2. El sistema carga en **VEN-CMB-PRODUCTO-VENTA** la opción «Todos» y los medicamentos que tienen alguna venta registrada, que obtiene con `ILotes.datosRemesas` a partir de las remesas de **DB_FARMASIL.TBL_DETALLE_VENTAS**.<br>3. La primera vez que se abre la pestaña en esa instancia de la pantalla, el sistema consulta solo, con la fecha de hoy en **VEN-FEC-FECHA-VENTA** y «Todos» en **VEN-CMB-PRODUCTO-VENTA**, sin que el usuario presione el botón (DEC-128).<br>4. Después, el usuario puede indicar otra fecha y, si quiere, un medicamento, y presionar **VEN-BTN-LEER-VENTA** para filtrar.<br>5. El sistema valida que se haya indicado la fecha.<br>6. El sistema consulta **DB_FARMASIL.TBL_REGISTRO_VENTAS** con su detalle de **DB_FARMASIL.TBL_DETALLE_VENTAS**, aplicando el filtro de fecha como un intervalo semiabierto (desde el inicio del día indicado hasta el inicio del día siguiente, sin incluirlo).<br>7. El sistema pide a `ILotes.datosRemesas`, en una sola llamada, el medicamento y el número de lote de las remesas vendidas; si se eligió un medicamento, conserva solo las ventas con alguna línea de ese medicamento.<br>8. El sistema despliega las ventas encontradas en **VEN-TBL-REGISTRO-VENTAS**, con el N.º de venta, la fecha y hora, el usuario que la registró («Vendido por»), el método de pago, aunque hoy esté inactivo, y el monto total.<br>9. Al seleccionar una venta, el sistema muestra los productos que la componen, con el número de lote, la marca y la presentación de cada línea, en **VEN-TBL-DETALLE-VENTA-REGISTRADA**. |
| Postcondición | 1. El sistema devuelve los registros correspondientes a los criterios de búsqueda aplicados en **VEN-TBL-REGISTRO-VENTAS**.<br>2. El detalle de productos de la venta seleccionada se muestra en **VEN-TBL-DETALLE-VENTA-REGISTRADA**.<br>3. La venta en curso de **VEN-TBL-DETALLE-VENTA** no cambia.<br>4. Ningún dato es modificado en **DB_FARMASIL**. |
| Código de artefactos asociados | ART-MKP-VEN-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Se corrigió el estado, que decía "conluido". Se agregó la resolución del filtro por producto contra la tabla de detalle y la visualización del detalle de la venta seleccionada, coherente con la venta de varios productos introducida en ILA-0001.<br>**Versión 07.00:** alinea el filtro de fecha con ESP-0002 v04.00 (AUD-claude-017; DEC-037).<br>**Versión 08.00:** (issue #66; DEC-042, DEC-067) adecuación a la pantalla única **ART-MKP-VEN-0001**. C1: se cita ART-MKP-VEN-0001 en lugar de 0002 (AUD-MKP-claude-027). C2: **VEN-FEC-FECHA-VENTA** y **VEN-CMB-PRODUCTO-VENTA** quedan solo como filtros de esta consulta, y **VEN-BTN-LEER-VENTA** solo como su botón (AUD-MKP-claude-001, 002, 007). C4: la tabla de ventas registradas no aparece en el mockup y la pantalla WPF la incluye (AUD-MKP-claude-023, 024).<br>**Versión 09.00:** (issue #100; DEC-110) alinea la ilación con ESP-0002 v06.00: la consulta va en la pestaña **VEN-PNL-VENTAS-REGISTRADAS**, el detalle se muestra en **VEN-TBL-DETALLE-VENTA-REGISTRADA** sin tocar la venta en curso, y el medicamento y el lote de cada línea salen de `ILotes.datosRemesas`, no de **TBL_LOTES**.<br>**Versión 10.00:** (issue #293; DEC-128, HAL-068) alinea la ilación con ESP-0002 v07.00: la primera consulta corre sola con los valores iniciales de los filtros, y **VEN-BTN-LEER-VENTA** queda para filtrar.<br>**Versión 11.00:** (issue #294; DEC-131) alinea la ilación con ESP-0002 v08.00: la tabla de ventas suma la columna «Vendido por» (paso 8).<br>**Versión 12.00:** (issue #309; DEC-140) alinea la ilación con ESP-0002 v09.00: la tabla de ventas suma la columna «Método de pago» (paso 8).<br>**Versión 13.00:** (issue #313, DEC-137) el detalle de la venta elegida muestra también la marca de cada remesa.<br>**Versión 14.00:** (issue #314, DEC-135) el detalle de la venta elegida muestra también la presentación con sus unidades, por ejemplo «Blíster de 10». |

| Código ilación | ILA-0003 |
| --- | --- |
| Nombre | Actualización del registro de venta |
| Versión | 14.00 |
| Fecha | 24/12/2026 |
| Autor de la plantilla | AUT-0003 |
| Actor | ACT-0001 |
| Fuente | FUE-0001 |
| Experto | Ninguno |
| Código educción | EDU-0001 |
| Código especificación | ESP-0003 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_REGISTRO_VENTAS** tiene entradas válidas.<br>5. La venta seleccionada no tiene una nota de venta asociada en estado 'Emitido' en **DB_FARMASIL.TBL_COMPROBANTES_TRIBUTARIOS**.<br>6. Se carga el mockup **ART-MKP-VEN-0001**. |
| Procedimiento | 1. El usuario selecciona un registro de venta en **VEN-TBL-REGISTRO-VENTAS**.<br>2. El usuario presiona **VEN-BTN-ACTUALIZAR-VENTA**.<br>3. El sistema verifica que la venta en curso no tenga líneas; si las tiene, pide registrarla o quitarlas y cancela la operación. También verifica que la venta seleccionada no tenga una nota de venta vigente. Si la tiene, cancela la operación e indica que antes debe anularse la nota, mediante ILA-0012.<br>4. El sistema carga el mockup **ART-MKP-VEN-0001** con la cabecera y el detalle actuales de la venta, en **VEN-PNL-NUEVA-VENTA**, e indica en **VEN-LBL-VENTA-EN-EDICION** qué venta se actualiza.<br>5. El usuario modifica el método de pago en **VEN-CMB-METODO-PAGO**, agrega productos con **VEN-BTN-AGREGAR-PRODUCTO** (con la misma selección por catálogo y los mismos pasos de agregar línea de ILA-0001: remesa vendible por FEFO, todas las restricciones activas y acumulación de la cantidad si la remesa ya figura con esa presentación), quita uno de una línea con **VEN-BTN-REDUCIR-CANTIDAD** o retira líneas con **VEN-BTN-QUITAR-PRODUCTO**. Para aumentar la cantidad de una línea, el usuario vuelve a agregar el producto, que es lo que valida. Las remesas que ya estaban en la venta se siguen ofreciendo, con su `stock_actual` más las unidades que la venta tenía, y la validación del alta se aplica solo a las que superan esa cantidad; las restricciones 'Bloqueante' se confirman solo si las unidades totales del medicamento superan las de la venta original. Una línea que ya estaba conserva su precio y sus unidades por presentación, aunque se quite y se vuelva a agregar. Otra remesa del mismo medicamento, tipo, marca, presentación y unidades por presentación toma el precio que tenía en la venta. Cualquier otra línea toma el precio vigente de su remesa.<br>6. El sistema recalcula el monto total y lo muestra en **VEN-LBL-MONTO-TOTAL**.<br>7. El usuario presiona **VEN-BTN-CONFIRMAR-ACTUALIZACION**.<br>8. El sistema valida las cantidades contra el `stock_actual` de la remesa correspondiente, usando las unidades acumuladas por remesa, la vendibilidad de toda remesa cuyas unidades aumentan y que no quede una restricción 'Bloqueante' sin confirmar en los medicamentos que aumentan. El método de pago debe estar activo, salvo que sea el que la venta ya tenía.<br>9. El sistema inicia una transacción, comprueba de nuevo que la venta no haya cambiado y que no tenga una nota vigente (si no se cumple, revierte y lo informa), aplica sobre **DB_FARMASIL.TBL_LOTES** la diferencia de stock en unidades entre el detalle anterior y el nuevo (las líneas quitadas restituyen su stock), actualiza el estado de cada remesa afectada con la regla única del estado de la remesa (ILA-0043, paso 8), actualiza la cabecera en **DB_FARMASIL.TBL_REGISTRO_VENTAS**, sincroniza las líneas en **DB_FARMASIL.TBL_DETALLE_VENTAS** y confirma la transacción. Una remesa que ya estaba en la venta conserva su costo; una nueva toma el vigente.<br>10. El sistema actualiza **VEN-TBL-REGISTRO-VENTAS** y notifica la actualización exitosa. |
| Postcondición | 1. La cabecera y el detalle de la venta quedan actualizados de forma consistente en **DB_FARMASIL.TBL_REGISTRO_VENTAS** y **DB_FARMASIL.TBL_DETALLE_VENTAS**.<br>2. El `monto_total` refleja la suma del nuevo detalle.<br>3. El `stock_actual` de las remesas afectadas queda ajustado en **DB_FARMASIL.TBL_LOTES** por la diferencia en unidades entre el detalle anterior y el nuevo.<br>4. La información actualizada se muestra en **VEN-TBL-REGISTRO-VENTAS**.<br>5. Ninguna venta con una nota de venta vigente resulta modificada.<br>6. La venta conserva su fecha, su usuario y el precio, las unidades por presentación y el costo de lo que ya se había vendido.<br>7. Cada remesa cuyo stock cambia tiene un movimiento con la diferencia en su historial, con el usuario que corrige la venta (ILA-0057). |
| Código de artefactos asociados | ART-MKP-VEN-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Se restauró la numeración de los pasos, que se reiniciaba a mitad del procedimiento, y se corrigieron los componentes **VEN-TXT-FECHA**, **VEN-TXT-PRODUCTO** y **VEN-CANTIDAD**, que no respetaban la nomenclatura.<br>Se agregó la restricción de no modificar ventas con comprobante tributario emitido y el ajuste diferencial de stock, ambos ausentes en la versión anterior.<br>**Versión 06.00:** alinea la ilación con ESP-0003 v04.00 (AUD-claude-005, 015; AUD-gpt-018; DEC-033, DEC-034, DEC-036).<br>**Versión 07.00:** (issue #66; DEC-042, DEC-067) adecuación a la pantalla única **ART-MKP-VEN-0001**. C1: se cita ART-MKP-VEN-0001 en lugar de 0003 (AUD-MKP-claude-027). C4: **VEN-BTN-ACTUALIZAR-VENTA** y **VEN-BTN-CONFIRMAR-ACTUALIZACION** no aparecen en el mockup y la pantalla WPF los incluye, habilitados solo para el Administrador (DEC-050; AUD-MKP-claude-025, 033).<br>**Versión 08.00:** (issue #66; DEC-067) en el paso 5, la cantidad de una línea ya no se modifica en **VEN-NUM-CANTIDAD-VENTA**: para corregirla, el usuario quita la línea y la vuelve a agregar con la misma validación del alta, de modo que **VEN-BTN-AGREGAR-PRODUCTO** sigue siendo el único camino que valida el stock acumulado, también al actualizar una venta registrada. La ilación queda alineada con ESP-0003, que no tiene un paso para editar cantidades. La línea que se vuelve a agregar toma el `precio_venta` vigente, como cualquier línea nueva.<br>**Versión 09.00:** (issue #111; DEC-118) la última regla de la versión 08.00 queda sin efecto: corregir una venta no cambia lo cobrado, así que la línea que se quita y se vuelve a agregar conserva su precio, y otra remesa del mismo medicamento lo toma. La validación del alta se aplica solo a lo que supera la venta original. El paso 3 remitía a ILA-0004 para anular la venta: lo que se anula es el comprobante, con ILA-0012. Se agregan **VEN-LBL-VENTA-EN-EDICION**, la condición de no tener una venta en curso con líneas y la nueva comprobación dentro de la transacción.<br>**Versión 10.00:** (issue #294; DEC-131) alinea la ilación con ESP-0003 v07.00: al aumentar un medicamento, sus restricciones 'Bloqueante' se confirman (paso 5) y al guardar solo se rechaza una sin confirmar (paso 8).<br>**Versión 11.00:** (issue #309; DEC-140) alinea la ilación con ESP-0003 v08.00: la cantidad de una línea se puede bajar de una en una (paso 5), sin quitarla y volverla a agregar.<br>**Versión 12.00:** (issue #317, DEC-139) el documento asociado a la venta es una nota de venta. La regla no cambia.<br>**Versión 13.00:** (issue #314, DEC-135) la corrección compara unidades, y el precio de la venta se conserva por línea o pasa a otra remesa solo si es igual en todo, también en las unidades de su presentación. Alinea la ilación con ESP-0003 v10.00.<br>**Versión 14.00:** (issue #316, DEC-138) la corrección deja un movimiento por remesa que cambia. Alinea la ilación con ESP-0003 v11.00. |

| Código ilación | ILA-0004 |
| --- | --- |
| Nombre | Eliminación del registro de venta |
| Versión | 13.00 |
| Fecha | 24/12/2026 |
| Autor de la plantilla | AUT-0003 |
| Actor | ACT-0001 |
| Fuente | FUE-0001 |
| Experto | Ninguno |
| Código educción | EDU-0001 |
| Código especificación | ESP-0004 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_REGISTRO_VENTAS** tiene entradas válidas.<br>5. La venta seleccionada no tiene ninguna nota de venta asociada en **DB_FARMASIL.TBL_COMPROBANTES_TRIBUTARIOS**, ni 'Emitido' ni 'Anulado'.<br>6. **VEN-TBL-REGISTRO-VENTAS** está habilitada para seleccionar una entrada. |
| Procedimiento | 1. El usuario selecciona un registro de venta en **VEN-TBL-REGISTRO-VENTAS**.<br>2. El usuario presiona **VEN-BTN-ELIMINAR-VENTA**.<br>3. El sistema verifica que la venta no tenga ninguna nota de venta asociada. Si la tiene, cancela la operación e indica que, si la venta requiere corrección, debe anularse la nota (ILA-0012) y actualizarse la venta (ILA-0003).<br>4. El sistema carga el mockup **ART-MKP-VEN-0001** y muestra el modal **VEN-MDL-CONFIRMAR-ELIMINACION** con el mensaje **VEN-TXT-MSJ**: "¿Está seguro de eliminar este registro de venta? El stock de los productos será restituido."<br>5. Si el usuario presiona **VEN-BTN-CONFIRMAR-SI**, el sistema inicia una transacción, restituye al `stock_actual` de **DB_FARMASIL.TBL_LOTES** las unidades de cada línea y actualiza el estado de cada remesa con la regla única del estado de la remesa (una remesa 'Agotado' no vencida que recupera existencias vuelve a 'Disponible'), elimina las líneas asociadas en **DB_FARMASIL.TBL_DETALLE_VENTAS**, elimina la cabecera en **DB_FARMASIL.TBL_REGISTRO_VENTAS** y confirma la transacción.<br>6. Si el usuario presiona **VEN-BTN-CONFIRMAR-NO**, el sistema cierra el modal sin realizar cambios.<br>7. El sistema actualiza **VEN-TBL-REGISTRO-VENTAS**. |
| Postcondición | 1. La cabecera de la venta y todas sus líneas de detalle quedan eliminadas de **DB_FARMASIL.TBL_REGISTRO_VENTAS** y **DB_FARMASIL.TBL_DETALLE_VENTAS**, sin dejar detalle huérfano.<br>2. El `stock_actual` de las remesas involucradas queda restituido en **DB_FARMASIL.TBL_LOTES**.<br>3. La venta deja de mostrarse en **VEN-TBL-REGISTRO-VENTAS**.<br>4. Ninguna venta con una nota de venta asociada, vigente o anulada, resulta eliminada.<br>5. Cada remesa que recupera existencias tiene un movimiento de restitución en su historial, con el usuario que elimina la venta (ILA-0057). |
| Código de artefactos asociados | ART-MKP-VEN-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | El procedimiento cargaba **ART-MKP-VEN-0003** mientras la fila de artefactos declaraba **ART-MKP-VEN-0004**; se corrigió a favor del mockup de eliminación.<br>Se agregó la eliminación del detalle (el detalle lo elimina la operación), que de otro modo quedaba huérfano y rompía la integridad referencial, la restitución del stock y el bloqueo de la eliminación cuando existe comprobante tributario emitido.<br>**Versión 07.00:** el bloqueo se extiende a los comprobantes 'Anulado': un documento tributario anulado debe conservarse junto con su venta. La vía de corrección es la actualización (ILA-0003).<br>**Versión 08.00:** alinea la ilación con ESP-0004 v05.00 (AUD-claude-001, 007; DEC-034).<br>**Versión 09.00:** terminología: el detalle lo elimina la operación, no el motor.<br>**Versión 10.00:** (issue #66; DEC-042, DEC-067) adecuación a la pantalla única **ART-MKP-VEN-0001**. C1: se cita ART-MKP-VEN-0001 en lugar de 0004 (AUD-MKP-claude-027). C2: **VEN-BTN-ELIMINAR-VENTA** queda solo para la baja de una venta registrada; el botón «Cancelar» del mockup que lo rotulaba queda fuera de alcance (C3; AUD-MKP-claude-012). C4: el botón de baja y el modal de confirmación no aparecen en el mockup y la pantalla WPF los incluye (AUD-MKP-claude-026).<br>**Versión 11.00:** (issue #317, DEC-139) el documento asociado a la venta es una nota de venta. La regla no cambia: con cualquier nota, vigente o anulada, la venta no se elimina (DEC-013).<br>**Versión 12.00:** (issue #314, DEC-135) el stock se restituye en unidades (ESP-0004 v08.00).<br>**Versión 13.00:** (issue #316, DEC-138) la restitución deja un movimiento por remesa. Alinea la ilación con ESP-0004 v09.00. |

---

# Módulo 2 — Gestión de inventario (EDU-0002)

| Código ilación | ILA-0005 |
| --- | --- |
| Nombre | Creación del producto de inventario |
| Versión | 13.00 |
| Fecha | 23/12/2026 |
| Autor de la plantilla | AUT-0003 |
| Actor | ACT-0001 |
| Fuente | FUE-0004, FUE-0005 |
| Experto | Ninguno |
| Código educción | EDU-0002 |
| Código especificación | ESP-0005 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_PROVEEDORES** tiene al menos un proveedor con `estado` = 'Activo'.<br>4-bis. La tabla **DB_FARMASIL.TBL_ACCIONES_TERAPEUTICAS** tiene al menos una acción con `estado` = 'Activo'.<br>5. Se carga el mockup **ART-MKP-INV-0001**.<br>6. Los campos **INV-TXT-NOMBRE-PRODUCTO**, ****INV-PNL-ACCIONES-PRODUCTO****, **INV-CMB-PROVEEDOR** e **INV-NUM-STOCK-MINIMO** se encuentran habilitados.<br>7. El botón **INV-BTN-CREAR-PRODUCTO** se encuentra habilitado. |
| Procedimiento | 1. El usuario visualiza el formulario de gestión de inventario en el mockup **ART-MKP-INV-0001**.<br>2. El usuario ingresa en **INV-TXT-NOMBRE-PRODUCTO** el nombre del producto: el medicamento, la concentración y la forma, sin la marca.<br>3. El usuario marca una o más acciones terapéuticas en **INV-PNL-ACCIONES-PRODUCTO**, que ofrece las activas con una casilla **INV-CHK-ACCION-PRODUCTO** cada una. Si falta alguna, la crea en la pestaña **INV-PNL-ACCIONES-TERAPEUTICAS** (ILA-0053) y vuelve sin perder lo escrito.<br>4. El usuario selecciona el proveedor que abastece el producto en **INV-CMB-PROVEEDOR**.<br>5. El usuario ingresa el umbral mínimo de existencias, en unidades, en **INV-NUM-STOCK-MINIMO**, por debajo del cual el sistema debe incluir el medicamento en la lista de reabastecimiento.<br>6. El usuario verifica la información ingresada y presiona **INV-BTN-CREAR-PRODUCTO**.<br>7. El sistema valida que el nombre no esté vacío, que haya al menos una acción marcada y que el umbral mínimo sea un entero no negativo.<br>8. El sistema genera automáticamente el identificador del producto y registra el nuevo producto en **DB_FARMASIL.TBL_PRODUCTOS** con `estado_producto` = 'Disponible' y sus acciones en **DB_FARMASIL.TBL_PRODUCTOS_ACCIONES**.<br>9. El sistema muestra el identificador generado en **INV-LBL-ID-PRODUCTO**, que no es editable y actualiza **INV-TBL-PRODUCTOS**. |
| Postcondición | 1. El producto queda registrado en **DB_FARMASIL.TBL_PRODUCTOS** con todos sus campos obligatorios completos.<br>2. El producto aparece en **INV-TBL-PRODUCTOS** con estado 'Disponible'.<br>3. El producto queda disponible para recibir sus remesas según ILA-0041. Hasta que exista al menos una remesa con existencias, el medicamento no se ofrece en el módulo de ventas.<br>4. El medicamento queda registrado con su `stock_minimo`, usado por el proceso de generación automática de la lista de reabastecimiento (EDU-0016). |
| Código de artefactos asociados | ART-MKP-INV-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | El procedimiento anterior pedía al usuario que ingresara manualmente el ID del producto, pero `id_producto` es clave primaria autoincremental según el Diccionario de Datos; se corrigió a generación automática con visualización de solo lectura.<br>Faltaba `id_proveedor`, campo obligatorio que el registro no puede completar sin él.<br>Con la incorporación de **TBL_LOTES** en el Diccionario de Datos v04.00, el número de lote, la fecha de vencimiento y las existencias dejaron de ser atributos del medicamento y se registran como remesas en ILA-0041. Esta ilación quedó reducida a los datos de catálogo.<br>**Versión 09.00:** se incorporó la captura de `stock_minimo`, campo nuevo del Diccionario de Datos v05.00, para alimentar la lista de reabastecimiento (EDU-0016).<br>**Versión 10.00:** (DEC-042, C4) **INV-CMB-PROVEEDOR** e **INV-NUM-STOCK-MINIMO** se mantienen como campos obligatorios aunque no estén representados completamente en el mockup aprobado; la ilación prevalece y no se modifica el PNG.<br>**Versión 11.00:** (issue #313, DEC-137) el nombre va sin la marca. El producto se crea sin códigos de barras: se registran con sus remesas (ILA-0041).<br>**Versión 12.00:** (issue #314, DEC-135) el medicamento ya no lleva precio: es de cada remesa (ILA-0041).<br>**Versión 13.00:** (issue #315, DEC-136) el medicamento lleva una o más acciones terapéuticas, que se marcan de una lista y ya no se escriben. **INV-TXT-ACCION-TERAPEUTICA** se retira. |

| Código ilación | ILA-0006 |
| --- | --- |
| Nombre | Consulta del producto de inventario |
| Versión | 15.00 |
| Fecha | 23/12/2026 |
| Autor de la plantilla | AUT-0003 |
| Actor | ACT-0001, ACT-0002 |
| Fuente | FUE-0004, FUE-0005 |
| Experto | Ninguno |
| Código educción | EDU-0002 |
| Código especificación | ESP-0006 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador' o 'Tecnico'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_PRODUCTOS** tiene entradas válidas.<br>5. Se carga el mockup **ART-MKP-INV-0001**.<br>6. Los controles **INV-SRH-PRODUCTO**, **INV-CMB-FILTRO-PROVEEDOR** e **INV-CMB-FILTRO-ACCION-TERAPEUTICA** se encuentran habilitados.<br>7. El botón **INV-BTN-LEER-PRODUCTO** se encuentra habilitado. |
| Procedimiento | 1. El usuario visualiza la consulta de productos en el mockup **ART-MKP-INV-0001**.<br>2. El usuario puede ingresar un identificador o nombre en **INV-SRH-PRODUCTO**.<br>3. Opcionalmente, el usuario selecciona un proveedor en **INV-CMB-FILTRO-PROVEEDOR** o una acción terapéutica en **INV-CMB-FILTRO-ACCION-TERAPEUTICA**, que ofrece las que tiene algún medicamento, también las inactivas.<br>4. El usuario presiona **INV-BTN-LEER-PRODUCTO**.<br>5. El sistema consulta **DB_FARMASIL.TBL_PRODUCTOS** y realiza una unión izquierda con **DB_FARMASIL.VW_STOCK_FISICO** por `id_producto`.<br>6. El sistema aplica únicamente los filtros que tengan valor: identificador o nombre, proveedor y acción terapéutica. Un medicamento cumple el filtro de acción si la tiene entre las suyas.<br>7. El sistema muestra los resultados en **INV-TBL-PRODUCTOS**, incluyendo identificador, nombre, acciones terapéuticas, estado y stock físico, en unidades. Cuando el medicamento no tiene remesas, el stock físico mostrado es 0.<br>8. El usuario revisa la información mostrada y, si lo necesita, selecciona un producto en una fila de **INV-TBL-PRODUCTOS**, lo que carga su ficha y, en **INV-TBL-CODIGOS-BARRAS**, sus códigos de barras con el tipo y la marca de cada uno. |
| Postcondición | 1. Los productos consultados se visualizan en **INV-TBL-PRODUCTOS** con su stock físico.<br>1-bis. El detalle por remesa, con número de lote y vencimiento, se consulta en el módulo 11 según ILA-0042.<br>2. No se modifica ninguna información registrada en **DB_FARMASIL.TBL_PRODUCTOS**. |
| Código de artefactos asociados | ART-MKP-INV-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Permitirá localizar medicamentos de forma rápida y eficiente. Se explicitó en el resultado de la consulta el stock, el lote y el estado, que son los datos que el personal necesita durante la atención. El detalle por remesa se consulta en el módulo 11 mediante ILA-0042.<br>**Versión 09.00:** (AUD-claude-016, AUD-gpt-019; DEC-040, PEN-024) el stock que muestra Inventario es el stock físico; el reabastecimiento usa el stock vendible (RNF-0010). Provisional hasta que la dueña responda.<br>**Versión 10.00:** (DEC-042, DEC-058, PEN-010, PEN-027) la consulta se integra en la pantalla única **ART-MKP-INV-0001**. La caja de búsqueda permite localizar por identificador o nombre; los filtros visibles de proveedor y categoría se incorporan a la consulta y la categoría usa provisionalmente `accion_terapeutica`. El stock físico se obtiene mediante **VW_STOCK_FISICO** con unión izquierda y los medicamentos sin remesas muestran 0. El visor 3D y las imágenes quedan fuera del alcance funcional.<br>**Versión 11.00:** (issue #158, que completa la adecuación del #72; DEC-061, DEC-062) el buscador de texto pasa de **INV-TXT-BUSQUEDA-PRODUCTO** a **INV-SRH-PRODUCTO**. El catálogo se muestra en **INV-PNL-CATALOGO**, con una tarjeta **INV-CRD-PRODUCTO** por medicamento, y en **INV-TBL-PRODUCTOS**; la selección, desde la tarjeta con **INV-BTN-SELECCIONAR-PRODUCTO** o desde una fila, carga la ficha. Se restaura la nota de la versión original que la versión 10.00 había resumido.<br>**Versión 12.00:** (issue #225; DEC-096) la consulta se muestra solo en la tabla **INV-TBL-PRODUCTOS**, que conserva sus columnas, y seleccionar una fila carga la ficha. Se retiran las tarjetas de Inventario.<br>**Versión 13.00:** (issue #313, DEC-137) al seleccionar un producto se muestran también sus códigos de barras.<br>**Versión 14.00:** (issue #314, DEC-135) la consulta deja de mostrar el precio, que se ve por remesa (ILA-0042).<br>**Versión 15.00:** (issue #315, DEC-136) la tabla muestra todas las acciones de cada medicamento y el filtro lo encuentra por cualquiera de ellas. |

| Código ilación | ILA-0007 |
| --- | --- |
| Nombre | Actualización del producto de inventario |
| Versión | 15.00 |
| Fecha | 23/12/2026 |
| Autor de la plantilla | AUT-0003 |
| Actor | ACT-0001 |
| Fuente | FUE-0004, FUE-0005 |
| Experto | Ninguno |
| Código educción | EDU-0002 |
| Código especificación | ESP-0007 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_PRODUCTOS** tiene entradas válidas.<br>5. Se carga el mockup **ART-MKP-INV-0001**.<br>6. El botón **INV-BTN-ACTUALIZAR-PRODUCTO** se encuentra habilitado. |
| Procedimiento | 1. El usuario visualiza la tabla de productos **INV-TBL-PRODUCTOS** en el mockup **ART-MKP-INV-0001**.<br>2. El usuario identifica y selecciona el producto que desea actualizar en una fila de **INV-TBL-PRODUCTOS**.<br>3. El usuario presiona **INV-BTN-ACTUALIZAR-PRODUCTO**.<br>4. El sistema carga el formulario de actualización en el mockup **ART-MKP-INV-0001** con la información vigente del producto.<br>5. El usuario modifica los campos editables: **INV-TXT-NOMBRE-PRODUCTO**, ****INV-PNL-ACCIONES-PRODUCTO****, **INV-CMB-PROVEEDOR** e **INV-NUM-STOCK-MINIMO**. El identificador se muestra en **INV-LBL-ID-PRODUCTO** y no es editable. El número de lote, el vencimiento, las existencias y los precios se modifican sobre la remesa correspondiente, según ILA-0043.<br>6. El usuario verifica la información y presiona **INV-BTN-CONFIRMAR-ACTUALIZACION**.<br>7. El sistema valida la información ingresada con los mismos criterios de la creación. Una acción inactiva que el medicamento ya tenía se puede conservar; si se quita y se guarda, no se puede volver a poner mientras siga inactiva.<br>8. El sistema actualiza el registro correspondiente en **DB_FARMASIL.TBL_PRODUCTOS** y sus acciones en **DB_FARMASIL.TBL_PRODUCTOS_ACCIONES**.<br>9. El sistema actualiza **INV-TBL-PRODUCTOS**.<br>10. Con el producto seleccionado y sin editar su ficha, el usuario puede elegir un código en **INV-TBL-CODIGOS-BARRAS**. Para corregirlo cambia **INV-TXT-CODIGO-BARRAS**, **INV-CMB-TIPO-CODIGO** o **INV-TXT-MARCA-CODIGO** y presiona **INV-BTN-ACTUALIZAR-CODIGO**. Para quitarlo presiona **INV-BTN-ELIMINAR-CODIGO** y confirma.<br>11. El sistema valida que el código no esté vacío, que tenga un tipo, que la marca esté si el tipo es 'Comercial' y que el código corregido no exista ya. Después guarda el cambio en **DB_FARMASIL.TBL_CODIGOS_BARRAS** y actualiza la tabla de códigos. |
| Postcondición | 1. Los cambios quedan registrados en **DB_FARMASIL.TBL_PRODUCTOS**.<br>2. La información actualizada se visualiza en **INV-TBL-PRODUCTOS**.<br>3. El identificador del producto permanece inalterado, preservando las referencias desde **TBL_LOTES** y **TBL_RESTRICCIONES_VENTA**.<br>4. Corregir o quitar un código no cambia el medicamento al que pertenece ni las remesas ya registradas. |
| Código de artefactos asociados | ART-MKP-INV-0001 |
| Importancia | Media |
| Estado | Concluido |
| Comentario | Se declaró explícitamente que el identificador no es editable, dado que es clave foránea en tres tablas del modelo. Se alinearon los campos editables con los incorporados en ILA-0005.<br>**Versión 09.00:** se agregó **INV-NUM-STOCK-MINIMO** a los campos editables, alineado con ILA-0005 (Diccionario de Datos v05.00).<br>**Versión 10.00:** (DEC-042, DEC-046) la actualización se realiza en la pantalla única **ART-MKP-INV-0001**. **INV-BTN-ACTUALIZAR-PRODUCTO** inicia la edición y **INV-BTN-CONFIRMAR-ACTUALIZACION**, con el rótulo «Guardar cambios», confirma la modificación. Los campos exigidos por la ilación se mantienen aunque el mockup no los muestre completamente (C4).<br>**Versión 11.00:** (issue #158, que completa la adecuación del #72; DEC-062) el producto a actualizar se selecciona en una tarjeta **INV-CRD-PRODUCTO** con **INV-BTN-SELECCIONAR-PRODUCTO** o en una fila de **INV-TBL-PRODUCTOS**, y el resultado se refleja en **INV-PNL-CATALOGO** y en la tabla. Se restaura la nota original sobre el identificador como clave foránea en tres tablas, que la versión 10.00 había reescrito.<br>**Versión 12.00:** (issue #225; DEC-096) el registro se selecciona en una fila de **INV-TBL-PRODUCTOS** y el resultado se refleja solo en esa tabla. Se retiran las tarjetas de Inventario.<br>**Versión 13.00:** (issue #313, DEC-137) el Administrador corrige o quita los códigos de barras del producto elegido. No se registran aquí: un código nuevo entra con su remesa (ILA-0041, ILA-0043).<br>**Versión 14.00:** (issue #314, DEC-135) el precio se corrige en la remesa (ILA-0043).<br>**Versión 15.00:** (issue #315, DEC-136) las acciones terapéuticas se marcan y se quitan en **INV-PNL-ACCIONES-PRODUCTO**. **INV-TXT-ACCION-TERAPEUTICA** se retira. |

| Código ilación | ILA-0008 |
| --- | --- |
| Nombre | Eliminación del producto de inventario |
| Versión | 12.00 |
| Fecha | 11/11/2026 |
| Autor de la plantilla | AUT-0003 |
| Actor | ACT-0001 |
| Fuente | FUE-0004, FUE-0005 |
| Experto | Ninguno |
| Código educción | EDU-0002 |
| Código especificación | ESP-0008 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_PRODUCTOS** tiene entradas válidas.<br>5. Se carga el mockup **ART-MKP-INV-0001**.<br>6. El producto a dar de baja se encuentra visible en **INV-TBL-PRODUCTOS**. |
| Procedimiento | 1. El usuario identifica y selecciona el producto que desea dar de baja en **INV-TBL-PRODUCTOS**.<br>2. El usuario verifica la información mostrada y presiona **INV-BTN-ELIMINAR-PRODUCTO**.<br>3. El sistema carga el mockup **ART-MKP-INV-0001** y muestra el modal **INV-MDL-CONFIRMAR-ELIMINACION** con el mensaje **INV-TXT-MSJ**: "¿Está seguro de dar de baja este producto?"<br>4. Al confirmar, el sistema intenta eliminar físicamente el registro; si la base de datos lo rechaza porque otro registro lo referencia, aplica en su lugar la baja lógica.<br>5. Si el usuario presiona **INV-BTN-CONFIRMAR-SI** y el producto no tiene movimientos asociados, el sistema elimina el registro de **DB_FARMASIL.TBL_PRODUCTOS**.<br>6. Si el usuario presiona **INV-BTN-CONFIRMAR-SI** y el producto sí tiene movimientos asociados, el sistema realiza una baja lógica actualizando `estado_producto` a 'Descontinuado', conservando el registro y su histórico.<br>7. Si el usuario presiona **INV-BTN-CONFIRMAR-NO**, el sistema cierra el modal sin realizar cambios.<br>8. El sistema actualiza **INV-TBL-PRODUCTOS**. |
| Postcondición | 1. El producto sin movimientos queda eliminado de **DB_FARMASIL.TBL_PRODUCTOS**.<br>2. El producto con movimientos queda con `estado_producto` = 'Descontinuado' y conserva su histórico de ventas y devoluciones.<br>3. En ambos casos el producto deja de ofrecerse en **VEN-CMB-PRODUCTO-VENTA**.<br>4. No se produce ninguna violación de integridad referencial. |
| Código de artefactos asociados | ART-MKP-INV-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | La versión anterior eliminaba físicamente el producto sin considerar que `id_producto` es clave foránea en **TBL_DETALLE_VENTAS**, **TBL_DETALLE_DEVOLUCION** y **TBL_RESTRICCIONES_VENTA**: la operación habría fallado o habría destruido el histórico de ventas.<br>El procedimiento anterior también pedía ingresar el ID del producto y además seleccionarlo de la tabla, dos pasos redundantes; se dejó únicamente la selección.<br>El valor 'Descontinuado' forma parte actualmente del dominio de `estado_producto` del Diccionario de Datos.<br>**Versión 09.00:** Baja condicional según DEC-009 y DEC-029 (VP-B), sin consultar tablas de otros módulos (RG-011).<br>**Versión 10.00:** la baja condicional se refiere a DEC-009 y DEC-029 (VP-B) en lugar de describir el mecanismo; DEC-029 corrige el fundamento de DEC-022.<br>**Versión 11.00:** (DEC-042, C1) la baja se realiza desde la pantalla única **ART-MKP-INV-0001** y conserva el modal de confirmación identificado mediante los componentes `INV-MDL-*`.<br>**Versión 12.00:** (issue #158, que completa la adecuación del #72) se restaura la nota original que nombra las tres tablas que referencian `id_producto` y el histórico de ventas en riesgo, que la versión 11.00 había resumido. No cambia el procedimiento. |

| Código ilación | ILA-0053 |
| --- | --- |
| Nombre | Registro de acción terapéutica |
| Versión | 01.00 |
| Fecha | 23/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Primera visita a la farmacia (22/12/2026) |
| Experto | Ninguno |
| Código educción | EDU-0018 |
| Código especificación | ESP-0053 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. Se carga **ART-MKP-INV-0001** en la pestaña **INV-PNL-ACCIONES-TERAPEUTICAS**. |
| Procedimiento | 1. El usuario ingresa el nombre de la acción terapéutica en **INV-TXT-NOMBRE-ACCION**.<br>2. El usuario selecciona el estado inicial en **INV-CMB-ESTADO-ACCION**.<br>3. El usuario presiona **INV-BTN-CREAR-ACCION**.<br>4. El sistema quita los espacios sobrantes y valida que el nombre no esté vacío, que tenga como máximo 150 caracteres y que no lleve punto y coma, que es el separador de las acciones en la plantilla de datos.<br>5. El sistema valida que no exista otra acción con el mismo nombre, sin distinguir mayúsculas ni tildes. Si existe, muestra cuál es y avisa si está inactiva.<br>6. El sistema registra la acción en **DB_FARMASIL.TBL_ACCIONES_TERAPEUTICAS**.<br>7. El sistema actualiza **INV-TBL-ACCIONES-TERAPEUTICAS** y la pestaña **INV-PNL-PRODUCTOS**, sin descartar lo escrito en la ficha del producto. |
| Postcondición | 1. La acción queda registrada en **DB_FARMASIL.TBL_ACCIONES_TERAPEUTICAS**.<br>2. Si su estado es 'Activo', se puede marcar en **INV-PNL-ACCIONES-PRODUCTO**. |
| Código de artefactos asociados | **ART-MKP-INV-0001** |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Ilación nueva (DEC-136, issue #315). El Técnico ve la pestaña deshabilitada, con el motivo (DEC-075). El mockup aprobado no tiene la pestaña y no se rehace (DEC-054). |

| Código ilación | ILA-0054 |
| --- | --- |
| Nombre | Consulta de acciones terapéuticas |
| Versión | 01.00 |
| Fecha | 23/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Primera visita a la farmacia (22/12/2026) |
| Experto | Ninguno |
| Código educción | EDU-0018 |
| Código especificación | ESP-0054 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. Se carga **ART-MKP-INV-0001** en la pestaña **INV-PNL-ACCIONES-TERAPEUTICAS**. |
| Procedimiento | 1. El usuario puede seleccionar un estado en **INV-CMB-FILTRO-ESTADO-ACCION** e ingresar parte del nombre en **INV-SRH-ACCION**; los dos filtros son opcionales.<br>2. El usuario presiona **INV-BTN-LEER-ACCION**.<br>3. El sistema consulta **DB_FARMASIL.TBL_ACCIONES_TERAPEUTICAS** y aplica los filtros que tengan valor. La búsqueda por nombre no distingue mayúsculas ni tildes.<br>4. El sistema muestra en **INV-TBL-ACCIONES-TERAPEUTICAS** el nombre, el estado y el número de medicamentos que tienen cada acción.<br>5. Al seleccionar una fila, el sistema carga la acción en la ficha. |
| Postcondición | 1. Las acciones consultadas se muestran en **INV-TBL-ACCIONES-TERAPEUTICAS**. La tabla puede estar vacía la primera vez.<br>2. No se modifica ningún dato. |
| Código de artefactos asociados | **ART-MKP-INV-0001** |
| Importancia | Media |
| Estado | Concluido |
| Comentario | Ilación nueva (DEC-136, issue #315). El número de medicamentos permite ver qué acciones se usan antes de corregir o desactivar una. |

| Código ilación | ILA-0055 |
| --- | --- |
| Nombre | Actualización de acción terapéutica |
| Versión | 01.00 |
| Fecha | 23/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Primera visita a la farmacia (22/12/2026) |
| Experto | Ninguno |
| Código educción | EDU-0018 |
| Código especificación | ESP-0055 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. Se carga **ART-MKP-INV-0001** en la pestaña **INV-PNL-ACCIONES-TERAPEUTICAS**. |
| Procedimiento | 1. El usuario selecciona una acción en una fila de **INV-TBL-ACCIONES-TERAPEUTICAS**.<br>2. El usuario presiona **INV-BTN-ACTUALIZAR-ACCION** y el sistema habilita la ficha con la información vigente.<br>3. El usuario modifica el nombre en **INV-TXT-NOMBRE-ACCION** o el estado en **INV-CMB-ESTADO-ACCION**.<br>4. El usuario presiona **INV-BTN-CONFIRMAR-ACTUALIZACION-ACCION**.<br>5. El sistema valida el nombre con los criterios de ILA-0053. El nombre puede cambiar solo en mayúsculas o tildes.<br>6. El sistema actualiza el registro en **DB_FARMASIL.TBL_ACCIONES_TERAPEUTICAS**.<br>7. El sistema actualiza **INV-TBL-ACCIONES-TERAPEUTICAS** y la pestaña **INV-PNL-PRODUCTOS**, sin descartar lo escrito en la ficha del producto. |
| Postcondición | 1. El nombre corregido se ve en todos los medicamentos que tienen la acción y en los filtros de Inventario y de Ventas.<br>2. Una acción que vuelve a 'Activo' se ofrece de nuevo a todos los medicamentos. |
| Código de artefactos asociados | **ART-MKP-INV-0001** |
| Importancia | Media |
| Estado | Concluido |
| Comentario | Ilación nueva (DEC-136, issue #315). Es la única forma de volver a activar una acción, como en ILA-0019. |

| Código ilación | ILA-0056 |
| --- | --- |
| Nombre | Desactivación de acción terapéutica |
| Versión | 01.00 |
| Fecha | 23/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Primera visita a la farmacia (22/12/2026) |
| Experto | Ninguno |
| Código educción | EDU-0018 |
| Código especificación | ESP-0056 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. Se carga **ART-MKP-INV-0001** en la pestaña **INV-PNL-ACCIONES-TERAPEUTICAS**. |
| Procedimiento | 1. El usuario selecciona una acción en una fila de **INV-TBL-ACCIONES-TERAPEUTICAS**.<br>2. El usuario presiona **INV-BTN-ELIMINAR-ACCION**, con el rótulo «Desactivar».<br>3. El sistema muestra **INV-MDL-CONFIRMAR-ELIMINACION** con el mensaje **INV-TXT-MSJ**: "¿Está seguro de desactivar la acción terapéutica «nombre»? Los medicamentos que ya la tienen la conservan, y no se podrá elegir en otros."<br>4. Si el usuario presiona **INV-BTN-CONFIRMAR-SI**, el sistema cambia su `estado` a 'Inactivo'.<br>5. Si el usuario presiona **INV-BTN-CONFIRMAR-NO**, el sistema cierra el modal sin realizar cambios.<br>6. El sistema actualiza **INV-TBL-ACCIONES-TERAPEUTICAS** y la pestaña **INV-PNL-PRODUCTOS**, sin descartar lo escrito en la ficha del producto. |
| Postcondición | 1. La acción queda en estado 'Inactivo' y nunca se borra, tampoco si ningún medicamento la tiene.<br>2. Los medicamentos que la tienen la conservan, y los filtros la siguen ofreciendo mientras alguno la tenga.<br>3. La acción no se puede marcar en otros medicamentos. |
| Código de artefactos asociados | **ART-MKP-INV-0001** |
| Importancia | Media |
| Estado | Concluido |
| Comentario | Ilación nueva (DEC-136, issue #315). No es la baja condicional de DEC-009: una acción que no usa ningún medicamento también se conserva. Se vuelve a activar con ILA-0055. |
---

# Módulo 3 — Gestión de notas de venta (EDU-0003)

| Código ilación | ILA-0009 |
| --- | --- |
| Nombre | Generar nota de venta |
| Versión | 12.00 |
| Fecha | 23/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001, ACT-0002 |
| Fuente | FUE-0002, FUE-0003 |
| Experto | Ninguno |
| Código educción | EDU-0003 |
| Código especificación | ESP-0009 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador' o 'Tecnico'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. Existe al menos una venta registrada en **DB_FARMASIL.TBL_REGISTRO_VENTAS** que no tiene una nota de venta en estado 'Emitido'.<br>5. Se carga el mockup **ART-MKP-DOC-0001**. |
| Procedimiento | 1. El usuario abre el módulo con **DOC-MNU-MODULO**.<br>2. El sistema obtiene las ventas sin nota en estado 'Emitido' y carga **DOC-PNL-VENTAS** con una tarjeta **DOC-CRD-VENTA** por cada venta, mostrando el código visible calculado a partir de `id_venta` y `fecha_hora` según DEC-048.<br>3. El usuario filtra por código visible en **DOC-SRH-VENTA** o por fecha en **DOC-FEC-FILTRO-VENTA**; solo se aplican los filtros con valor.<br>4. El usuario selecciona una tarjeta mediante **DOC-BTN-SELECCIONAR-VENTA**; el sistema conserva `id_venta` como valor de **DOC-CMB-CODIGO-VENTA** y muestra el código visible de la venta seleccionada.<br>5. El sistema obtiene mediante `IVentas` el monto total y el detalle de la venta (producto, lote, marca, presentación, cantidad y precio unitario), y muestra el monto en **DOC-LBL-MONTO-TOTAL**, de solo lectura.<br>6. El usuario presiona **DOC-BTN-CREAR-COMPROBANTE** y revisa en **DOC-MDL-PREVISUALIZAR-COMPROBANTE** el código y la fecha de la venta, su detalle (producto, lote, marca, presentación, cantidad, precio unitario y subtotal), el monto total y el aviso «No es comprobante de pago. Sin validez tributaria.». La vista previa no muestra número, porque se asigna al generar, ni permite descargar.<br>7. El usuario genera la nota con **DOC-BTN-CONFIRMAR-EMISION** o cierra la vista previa con **DOC-BTN-CANCELAR-EMISION**; es una sola previsualización, sin un segundo modal de confirmación.<br>8. El sistema valida que la venta exista y que no tenga otra nota en estado 'Emitido'.<br>9. El sistema registra la nota en **DB_FARMASIL.TBL_COMPROBANTES_TRIBUTARIOS** con la fecha actual como `fecha_emision` y `estado_documento` = 'Emitido', y confirma la transacción. La base asigna `numero_comprobante`, 'NV-' más el identificador de la nota.<br>10. El sistema muestra "Nota de venta generada correctamente", vacía los filtros, actualiza **DOC-TBL-COMPROBANTES** y deja seleccionada la nota nueva. |
| Postcondición | 1. La nota de venta queda registrada en **DB_FARMASIL.TBL_COMPROBANTES_TRIBUTARIOS** con estado 'Emitido' y un número que no se repite.<br>2. La nota queda asociada a una única venta de **DB_FARMASIL.TBL_REGISTRO_VENTAS**, y esa venta tiene a lo sumo una nota 'Emitido'.<br>3. La nota aparece seleccionada en **DOC-TBL-COMPROBANTES**, lista para descargarse (ILA-0010).<br>4. La venta no se puede modificar mientras la nota esté vigente (ILA-0003) y no se puede eliminar aunque la nota se anule (ILA-0004). |
| Código de artefactos asociados | ART-MKP-DOC-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | La precondición anterior exigía que **TBL_COMPROBANTES_TRIBUTARIOS** ya tuviera entradas válidas para poder crear un comprobante, lo que hace imposible el primer registro del sistema. Se reemplazó por la precondición correcta: que exista una venta pendiente de documentar.<br>El monto dejó de ser un campo de captura manual: el diccionario no define un campo de monto en la tabla de comprobantes porque el importe pertenece a la venta. Ahora se recupera y se muestra en solo lectura, eliminando la posibilidad de que el comprobante y la venta declaren montos distintos.<br>Se corrigió el artefacto **ART-MKP-DOC--0001**, que tenía doble guion.<br>Queda Pendiente porque `numero_comprobante` no existe en el Diccionario de Datos y la emisión formal de un comprobante lo requiere. Ver Anexo.<br>**Versión 07.00:** alinea la ilación con ESP-0009 v03.00 (AUD-claude-014, AUD-gpt-017; DEC-017): se puede emitir un nuevo comprobante para una venta cuyo comprobante fue anulado.<br>**Versión 08.00:** (issue #83; DEC-048, DEC-061 y DEC-062) la búsqueda de ventas usa **DOC-SRH-VENTA** sobre el código visible derivado de `id_venta` y `fecha_hora`, y el filtro de fecha usa **DOC-FEC-FILTRO-VENTA**. Las ventas pendientes se cargan en **DOC-PNL-VENTAS** como tarjetas **DOC-CRD-VENTA** y se seleccionan con **DOC-BTN-SELECCIONAR-VENTA**; **DOC-CMB-CODIGO-VENTA** conserva `id_venta` como valor de selección. La previsualización de un solo paso muestra tipo, número, fecha, venta, detalle de la venta y monto. Los datos de cliente siguen en PEN-010; el IGV y cualquier declaración o envío a SUNAT/OSE siguen sujetos a PEN-003. La descarga de PDF queda fuera del alcance<br>**Versión 09.00:** (issue #97; DEC-084) el monto y el detalle de la venta se obtienen mediante `IVentas`, no consultando la tabla de ventas; el detalle incluye producto y lote, y el subtotal lo calcula DOC.<br>**Versión 10.00:** (issue #107; DEC-090) incorpora la descarga opcional del borrador PDF desde la previsualización; sustituye la exclusión de PDF de la versión 08.00. El archivo muestra tipo, número, fechas de emisión y venta, código de venta, producto, lote, cantidad, precio, subtotal y total; no incorpora datos fiscales no disponibles ni envía información a SUNAT/OSE. Descargar no registra el comprobante ni cierra la previsualización.<br>**Versión 11.00:** (issue #317, DEC-139) el módulo genera notas de venta y ya no registra comprobantes emitidos fuera de FARMASIL. El número y la fecha los asigna el sistema, desaparece el tipo y la vista previa no se descarga. La descarga pasa a ILA-0010. Queda Concluido: el número existe en el diccionario y ya no depende de ninguna cuestión abierta. Los pasos que describen las versiones anteriores quedan sin efecto.<br>**Versión 12.00:** (issue #314, DEC-135) la nota muestra la marca y la presentación de cada línea. |

| Código ilación | ILA-0010 |
| --- | --- |
| Nombre | Consultar y descargar notas de venta |
| Versión | 11.00 |
| Fecha | 23/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001, ACT-0002 |
| Fuente | FUE-0002, FUE-0003 |
| Experto | Ninguno |
| Código educción | EDU-0003 |
| Código especificación | ESP-0010 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador' o 'Tecnico'.<br>3. Se valida la conexión con **DB_FARMASIL**.<br>4. Se carga **ART-MKP-DOC-0001**. |
| Procedimiento | 1. El usuario accede al módulo y visualiza **ART-MKP-DOC-0001**.<br>2. El usuario puede indicar el número o parte del número en **DOC-SRH-NUMERO-COMPROBANTE**, y la fecha en **DOC-FEC-FILTRO-EMISION**.<br>3. El usuario presiona **DOC-BTN-LEER-COMPROBANTE**.<br>4. El sistema valida los filtros ingresados: el número, si se ingresó, no debe superar 20 caracteres; y la fecha, si se ingresó, debe ser válida. Si algún filtro es inválido, el sistema informa el error, cancela la consulta y no accede a la base de datos.<br>5. Si los filtros son válidos, el sistema consulta **DB_FARMASIL.TBL_COMPROBANTES_TRIBUTARIOS**, sin realizar una unión directa con **DB_FARMASIL.TBL_REGISTRO_VENTAS**. La consulta utiliza parámetros para todos los filtros y escapa los caracteres especiales del texto de búsqueda antes de aplicar la coincidencia parcial sobre `numero_comprobante`.<br>6. El sistema aplica únicamente los filtros con valor: coincidencia parcial de `numero_comprobante` y `fecha_emision`.<br>7. El sistema recupera las ventas asociadas a las notas obtenidas con una sola llamada a `IVentas.ConsultarVentas`, filtrada por sus `id_venta`, y toma de ellas el monto total que se muestra en la consulta.<br>8. El sistema muestra en **DOC-TBL-COMPROBANTES** el número, la fecha de emisión, el monto total y el estado de cada nota. Las notas anuladas también permanecen visibles.<br>9. Con una nota 'Emitido' seleccionada, el usuario puede presionar **DOC-BTN-DESCARGAR-PDF**. El sistema guarda en Documentos/FarmasilApp/PDF el archivo «Nota de venta» con su número, con las fechas, el código y el detalle de la venta, con la marca y la presentación de cada línea, el total y el aviso «No es comprobante de pago. Sin validez tributaria.» en todas las páginas. Volver a descargarla reemplaza el archivo. Con una nota anulada el botón está deshabilitado y muestra el motivo.<br>10. El usuario puede presionar **DOC-BTN-ABRIR-CARPETA** para abrir Documentos/FarmasilApp/PDF. Si la carpeta no existe, el sistema la crea. |
| Postcondición | 1. El sistema muestra en **DOC-TBL-COMPROBANTES** la información de las notas que cumplen los filtros válidos aplicados.<br>2. El monto total mostrado corresponde a la venta asociada, recuperada mediante `IVentas.ConsultarVentas`.<br>3. Las notas anuladas se identifican por su estado y permanecen visibles.<br>4. Si se descargó una nota, su PDF queda en Documentos/FarmasilApp/PDF.<br>5. No se modifica ninguna información en **DB_FARMASIL.TBL_COMPROBANTES_TRIBUTARIOS** ni en los registros de ventas. |
| Código de artefactos asociados | ART-MKP-DOC-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Se corrigió el componente **DOC-TLB-COMPROBANTES**, que invertía las letras del prefijo de tabla, y la referencia a la tabla inexistente **DOC_TBL_COMPROBANTES_TRIBUTARIOS**.<br>Facilita la revisión de información tributaria para auditorías y declaraciones.<br>**Versión 06.00:** se alinean los filtros con **ART-MKP-DOC-0001**: tipo **DOC-CMB-FILTRO-TIPO**, número **DOC-SRH-NUMERO-COMPROBANTE** y fecha **DOC-FEC-FILTRO-EMISION**. La búsqueda de ventas por código y fecha pertenece a ILA-0009/ESP-0009, durante la selección de la venta que se documentará. Se elimina la exigencia de que la tabla tenga registros como precondición, permitiendo consultas con resultado vacío.<br>**Versión 07.00:** se alinea con ESP-0010 v04.00 (DEC-055, DEC-057; validación según DEC-079): la consulta se realiza sobre **TBL_COMPROBANTES_TRIBUTARIOS** sin unión directa con **TBL_REGISTRO_VENTAS**; el monto de la venta se recupera mediante `IVentas.ObtenerVenta(id_venta)`. Se incorporan la validación de los filtros, el límite de 20 caracteres para el número y la consulta parametrizada con escape de caracteres especiales para la coincidencia parcial.<br>**Versión 08.00:** se precisa que el valor especial **Todos** corresponde solo al tipo; el número conserva el texto ingresado. La fecha escrita se valida antes de consultar y no se sustituye por una fecha anterior. Los mensajes se centralizan según DEC-072/DEC-079: «El tipo de comprobante debe ser Boleta o Factura.», «El número de comprobante no puede superar 20 caracteres.» e «Ingrese una fecha de emisión válida.». La consulta exige sesión con rol Administrador o Tecnico. El importe por `IVentas` aplica DEC-055 y el precedente DEC-057; DEC-079 documenta el tratamiento de errores.<br>**Versión 09.00:** (issue #254; DEC-116) se alinea con ESP-0010 v06.00: las ventas se piden con una sola llamada a `IVentas.ConsultarVentas`, por sus identificadores, en lugar de una por comprobante.<br>**Versión 10.00:** (issue #317, DEC-139) el módulo consulta notas de venta: desaparecen el tipo y su filtro. Se agregan la descarga del PDF de la nota y «Abrir carpeta», para los dos roles. FARMASIL no envía el archivo: se comparte a mano.<br>**Versión 11.00:** (issue #314, DEC-135) el PDF muestra la marca y la presentación de cada línea. |

| Código ilación | ILA-0011 |
| --- | --- |
| Nombre | Actualizar comprobante tributario |
| Versión | 09.00 |
| Fecha | 23/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | FUE-0002, FUE-0003 |
| Experto | Ninguno |
| Código educción | EDU-0003 |
| Código especificación | ESP-0011 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_COMPROBANTES_TRIBUTARIOS** tiene entradas válidas.<br>5. El comprobante seleccionado se encuentra en estado 'Emitido'.<br>6. Se carga el mockup **ART-MKP-DOC-0001**. |
| Procedimiento | 1. El usuario selecciona un comprobante registrado en **DOC-TBL-COMPROBANTES**.<br>2. El usuario presiona **DOC-BTN-ACTUALIZAR-COMPROBANTE**.<br>3. El sistema verifica que el comprobante no se encuentre anulado. Si lo está, cancela la operación.<br>4. El sistema carga el mockup **ART-MKP-DOC-0001** con la información vigente del comprobante.<br>5. El usuario modifica los campos corregibles: **DOC-CMB-TIPO-COMPROBANTE**, **DOC-TXT-NUMERO-COMPROBANTE** y **DOC-FEC-FECHA-EMISION**. La venta asociada, mostrada en **DOC-CMB-CODIGO-VENTA**, permanece de solo lectura.<br>6. El usuario presiona **DOC-BTN-CONFIRMAR-ACTUALIZACION**.<br>7. El sistema valida que el nuevo número de comprobante no esté duplicado.<br>8. El sistema actualiza el registro en **DB_FARMASIL.TBL_COMPROBANTES_TRIBUTARIOS**.<br>9. El sistema actualiza **DOC-TBL-COMPROBANTES**. |
| Postcondición | 1. La información del comprobante queda actualizada en **DB_FARMASIL.TBL_COMPROBANTES_TRIBUTARIOS**.<br>2. La venta de origen del comprobante permanece inalterada, preservando la relación venta–comprobante (a lo sumo un comprobante 'Emitido' por venta).<br>3. Los cambios aparecen en **DOC-TBL-COMPROBANTES**. |
| Código de artefactos asociados | ART-MKP-DOC-0001 |
| Importancia | Vital |
| Estado | Retirada |
| Comentario | El procedimiento anterior decía que el usuario "modifica datos permitidos" sin precisar cuáles; se enumeraron los campos corregibles y se declaró de solo lectura la venta asociada, ya que reasignar un comprobante a otra venta rompería la relación uno a uno definida en el modelo ER.<br>Se corrigió el código **ILA_0011** y la referencia **DB_FARMASIL_TBL_COMPROBANTES_TRIBUTARIOS**, que usaba guion bajo en lugar del punto separador.<br>**Versión 07.00:** alinea la ilación con DEC-017 y ESP-0011 v03.00 (AUD-claude-014, AUD-gpt-017). <br>**Versión 08.00:** La pantalla es ART-MKP-DOC-0001; ART-MKP-DOC-0003 no existe como artefacto.<br>**Versión 09.00:** (issue #317, DEC-139) retirada: una nota de venta no se modifica. Para corregirla, el Administrador la anula (ILA-0012) y se genera otra (ILA-0009). El código ILA-0011 no se reutiliza y el resto de esta ficha se conserva como historia. Se retiran **DOC-BTN-ACTUALIZAR-COMPROBANTE** y **DOC-BTN-CONFIRMAR-ACTUALIZACION**. |

| Código ilación | ILA-0012 |
| --- | --- |
| Nombre | Anular nota de venta |
| Versión | 07.00 |
| Fecha | 23/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | FUE-0002, FUE-0003 |
| Experto | Ninguno |
| Código educción | EDU-0003 |
| Código especificación | ESP-0012 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_COMPROBANTES_TRIBUTARIOS** tiene entradas válidas.<br>5. La nota seleccionada se encuentra en estado 'Emitido'.<br>6. Se carga el mockup **ART-MKP-DOC-0001**. |
| Procedimiento | 1. El usuario selecciona una nota de venta en **DOC-TBL-COMPROBANTES**.<br>2. El usuario presiona **DOC-BTN-ELIMINAR-COMPROBANTE**.<br>3. El sistema carga el mockup **ART-MKP-DOC-0001** y muestra el modal **DOC-MDL-CONFIRMAR-ELIMINACION** con el mensaje **DOC-TXT-MSJ**: "¿Está seguro de anular esta nota de venta? Se conservará con estado Anulado."<br>4. Si el usuario presiona **DOC-BTN-CONFIRMAR-SI**, el sistema actualiza `estado_documento` a 'Anulado' en **DB_FARMASIL.TBL_COMPROBANTES_TRIBUTARIOS**.<br>5. Si el usuario presiona **DOC-BTN-CONFIRMAR-NO**, el sistema cierra el modal sin realizar cambios.<br>6. El sistema actualiza **DOC-TBL-COMPROBANTES**. |
| Postcondición | 1. La nota queda marcada como 'Anulado' en **DB_FARMASIL.TBL_COMPROBANTES_TRIBUTARIOS** y se conserva. Ya no se puede descargar.<br>2. La venta asociada queda nuevamente habilitada para modificación según ILA-0003 y admite otra nota (ILA-0009). Sigue sin poder eliminarse, porque conserva la nota anulada (ILA-0004).<br>3. El nuevo estado se refleja en **DOC-TBL-COMPROBANTES**. |
| Código de artefactos asociados | ART-MKP-DOC-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | La versión anterior eliminaba físicamente el comprobante. Un documento tributario emitido no puede borrarse del registro: el propio Diccionario de Datos define el valor 'Anulado' en `estado_documento` precisamente para este caso. La fase Eliminar del CRUD se implementa como baja lógica.<br>La postcondición anterior además decía que se eliminaba "el registro de venta", confundiendo el comprobante con la venta.<br>Se corrigieron el código **ILA_0012** y los componentes escritos con guion bajo (**DOC_BTN_ELIMINAR_COMPROBANTE**, **DOC_MDL_CONFIRMACION_ELIMINACION**, **DOC_BTN_CONFIRMAR_SI**, **DOC_BTN_CONFIRMAR_NO**). <br>**Versión 06.00:** La pantalla es ART-MKP-DOC-0001; ART-MKP-DOC-0004 no existe como artefacto.<br>**Versión 07.00:** (issue #317, DEC-139) se anulan notas de venta. La postcondición 2 decía que anular habilita también la eliminación de la venta: no es así desde DEC-013, y se corrige. |

---

# Módulo 4 — Gestión de alertas de productos vencidos (EDU-0004)

| Código ilación | ILA-0013 |
| --- | --- |
| Nombre | Consulta de alertas de productos vencidos |
| Versión | 13.00 |
| Fecha | 24/12/2026 |
| Autor de la plantilla | AUT-0007 |
| Actor | ACT-0001, ACT-0002 |
| Fuente | FUE-0005 |
| Experto | Ninguno |
| Código educción | EDU-0004 |
| Código especificación | ESP-0013 |
| Precondición | 1. La base de datos **DB_FARMASIL** debe encontrarse operativa.<br>2. El usuario tiene una sesión activa con rol 'Administrador' o 'Tecnico'.<br>3. La tabla **DB_FARMASIL.TBL_ALERTAS_VENCIMIENTO** debe encontrarse disponible y contener el umbral configurado en el campo `umbral_meses`.<br>4. La tabla **DB_FARMASIL.TBL_PRODUCTOS_RETIRADOS** debe encontrarse disponible.<br>5. Se carga el mockup **ART-MKP-ALV-0001** y **ALV-TBL-ALERTAS-VENCIMIENTO** se encuentra habilitada. |
| Procedimiento | 1. El usuario accede al panel de alertas de productos vencidos.<br>2. El usuario elige opcionalmente un lote en **ALV-CMB-FILTRO-LOTE**, que ofrece todos los lotes con alertas, incluidos los retirados, y un estado de visualización en **ALV-CMB-FILTRO-ESTADO-VENCIMIENTO** (Vigentes, Por vencer, Retirados o Cerrados; al inicio, Vigentes); después presiona **ALV-BTN-LEER-ALERTA**. Estos filtros no modifican el umbral ni el estado real de la remesa.<br>3. El sistema consulta el `umbral_meses` configurado en **DB_FARMASIL.TBL_ALERTAS_VENCIMIENTO**.<br>4. El sistema consulta las remesas registradas en **DB_FARMASIL.TBL_LOTES** y selecciona las que están en estado 'Disponible' con existencias mayores a cero y compara su `fecha_vencimiento` contra el umbral, igual que el proceso 1 de RNF-0010.<br>5. El sistema consulta las alertas ya generadas, automática o manualmente, en **DB_FARMASIL.TBL_PRODUCTOS_RETIRADOS**.<br>6. El sistema consolida los registros calculados como **Por vencer** y los retiros registrados como **Retirados**, identificando medicamento, remesa, marca y fecha de vencimiento. Aplica los filtros opcionales de lote y de origen. El de lote compara el número de lote, el medicamento y la marca tal como se muestran. Vigentes reúne las remesas por vencer y los retiros abiertos; Cerrados muestra solo los retiros cerrados.<br>7. El sistema muestra los resultados en **ALV-TBL-ALERTAS-VENCIMIENTO** con medicamento, lote, marca, vencimiento, defecto y origen. Con Cerrados muestra, en lugar del origen, la fecha en que se cerró cada alerta y quién la cerró. Solo las alertas de retiros abiertos pueden modificarse o cerrarse. |
| Postcondición | 1. ALV-TBL-ALERTAS-VENCIMIENTO muestra las remesas próximas a vencer y los retiros registrados, identificados por medicamento y número de lote, de acuerdo con los filtros seleccionados.<br>2. Ningún dato es modificado en la base de datos durante la consulta. |
| Código de artefactos asociados | ART-MKP-ALV-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | La generación física de nuevas alertas por vencimiento la realiza un proceso programado del sistema, según el umbral de **TBL_ALERTAS_VENCIMIENTO**; esa generación automática se documenta en la condición 1 de RNF-0010, no como una operación CRUD manual del usuario. Lo que el usuario realiza aquí es la consulta del resultado.<br>Se unificó la referencia al umbral, que antes se describía como "días/meses" mientras el diccionario define `umbral_meses`.<br>**Versión 09.00:** alinea la ilación con ESP-0013 v04.00 (AUD-claude-031; DEC-040): la pantalla y el aviso del proceso de fondo cuentan las mismas remesas.<br>**Issue #86 (14/11/2026):** Adecuación a los criterios C1-C4 del plan de implementación. Se unifica el uso del mockup ALV-0001, se diferencian los identificadores, se incorporan los filtros de consulta y se aclara el significado de la casilla de defecto físico, manteniendo los permisos y reglas de negocio existentes.<br>**Versión 11.00:** (DEC-106, HAL-043, issue #217) el filtro de lote identifica el lote por número de lote y medicamento, como ESP-0013 v06.00.<br>**Versión 12.00:** (issue #225; DEC-096) la consulta se muestra solo en la tabla **ALV-TBL-ALERTAS-VENCIMIENTO**, que conserva sus columnas, y seleccionar una fila carga la ficha. Se retiran las tarjetas de Alertas de vencimiento.<br>**Versión 13.00:** (issue #316, DEC-138) las alertas cerradas se conservan y se consultan con el filtro Cerrados; Todos pasa a Vigentes. La lista y el filtro muestran la marca. Alinea la ilación con ESP-0013 v08.00. |

| Código ilación | ILA-0014 |
| --- | --- |
| Nombre | Registro manual de alerta de producto vencido |
| Versión | 10.00 |
| Fecha | 24/12/2026 |
| Autor de la plantilla | AUT-0007 |
| Actor | ACT-0001, ACT-0002 |
| Fuente | FUE-0005 |
| Experto | Ninguno |
| Código educción | EDU-0004 |
| Código especificación | ESP-0014 |
| Precondición | 1. La base de datos **DB_FARMASIL** debe encontrarse operativa.<br>2. El usuario tiene una sesión activa con rol 'Administrador' o 'Tecnico'.<br>3. La tabla **DB_FARMASIL.TBL_LOTES** debe encontrarse disponible y la remesa reportada debe existir en el inventario.<br>4. El sistema carga el mockup **ART-MKP-ALV-0001**.<br>5. **ALV-CMB-LOTE-ALERTA**, **ALV-CHK-LOTE-DEFECTUOSO** y **ALV-TXT-ALERTA-DIGEMID** se encuentran habilitados.<br>6. **ALV-BTN-CREAR-ALERTA** se encuentra activo. |
| Procedimiento | 1. El usuario accede al módulo de gestión de alertas de productos vencidos.<br>2. El usuario selecciona la remesa afectada en **ALV-CMB-LOTE-ALERTA**, que lista las remesas del inventario identificadas por su medicamento y su número de lote.<br>3. El sistema muestra la fecha de vencimiento de la remesa en **ALV-LBL-FECHA-VENCIMIENTO**, que no es editable.<br>4. El usuario marca **ALV-CHK-LOTE-DEFECTUOSO** solamente cuando la remesa falló el control de calidad físico. Esta casilla registra la condición de defecto, pero no determina el bloqueo. El registro de la alerta bloquea la venta de la remesa, incluso cuando la casilla no está marcada.<br>5. El usuario registra el código de la resolución sanitaria en **ALV-TXT-ALERTA-DIGEMID**, si la alerta proviene de DIGEMID.<br>6. El usuario verifica la información ingresada y presiona **ALV-BTN-CREAR-ALERTA**.<br>7. El sistema valida que los campos obligatorios contengan información correcta. Si algún campo es inválido, lo señala y permite corregirlo antes de reintentar.<br>8. El sistema inicia una transacción, registra la alerta en **DB_FARMASIL.TBL_PRODUCTOS_RETIRADOS** vinculada a la remesa por su identificador, conservando además el nombre del medicamento, el número de lote y la marca como copia histórica, actualiza el `estado_lote` de la remesa afectada a 'Bloqueado por devolucion' en **DB_FARMASIL.TBL_LOTES**, y confirma la transacción.<br>9. El sistema actualiza **ALV-TBL-ALERTAS-VENCIMIENTO** y confirma el registro exitoso. |
| Postcondición | 1. La alerta queda almacenada en **DB_FARMASIL.TBL_PRODUCTOS_RETIRADOS**.<br>2. La remesa afectada queda con `estado_lote` = 'Bloqueado por devolucion' y deja de ofrecerse en **VEN-CMB-LOTE-VENTA**. Las demás remesas del mismo medicamento continúan disponibles para la venta.<br>3. La alerta aparece en **ALV-TBL-ALERTAS-VENCIMIENTO**.<br>4. La remesa queda disponible para ser incluida en una orden de devolución según ILA-0025. |
| Código de artefactos asociados | ART-MKP-ALV-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | EDU-0004 exige que el sistema no solo emita la alerta sino que además **bloquee para la venta** el lote afectado. La versión anterior registraba la alerta pero dejaba el producto plenamente vendible, incumpliendo el requisito. Se incorporó la actualización del estado del producto dentro de la misma transacción.<br>Permite registrar preventivamente productos reportados por DIGEMID o con lote defectuoso, con opción explícita de corregir un campo erróneo antes de confirmar.<br>**Versión 08.00:** el retiro queda vinculado a la remesa por `id_lote` (Diccionario de Datos v06.00), que es lo que permite a ILA-0016 restituirla.<br>**Issue #86 (14/11/2026):** Adecuación a los criterios C1-C4 del plan de implementación. Se unifica el uso del mockup ALV-0001, se diferencian los identificadores, se incorporan los filtros de consulta y se aclara el significado de la casilla de defecto físico, manteniendo los permisos y reglas de negocio existentes.<br>**Versión 10.00:** (issue #316, DEC-138) el retiro guarda también la marca de la remesa. |

| Código ilación | ILA-0015 |
| --- | --- |
| Nombre | Modificación de alerta de producto vencido |
| Versión | 10.00 |
| Fecha | 24/12/2026 |
| Autor de la plantilla | AUT-0007 |
| Actor | ACT-0001 |
| Fuente | FUE-0005 |
| Experto | Ninguno |
| Código educción | EDU-0004 |
| Código especificación | ESP-0015 |
| Precondición | 1. La base de datos **DB_FARMASIL** debe encontrarse operativa.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. La tabla **DB_FARMASIL.TBL_PRODUCTOS_RETIRADOS** debe encontrarse disponible y existe al menos una alerta registrada.<br>4. El sistema carga el mockup **ART-MKP-ALV-0001** y **ALV-TBL-ALERTAS-VENCIMIENTO** está disponible.<br>5. **ALV-BTN-ACTUALIZAR-ALERTA** está activo. |
| Procedimiento | 1. El usuario selecciona una alerta desde **ALV-TBL-ALERTAS-VENCIMIENTO**.<br>2. El sistema muestra el panel sanitario del mockup **ART-MKP-ALV-0001** en modo modificación, cargando los datos de la alerta registrada seleccionada. No se abre una segunda pantalla. Solo el Administrador puede modificar una alerta registrada.<br>3. El usuario modifica **ALV-CHK-LOTE-DEFECTUOSO** o **ALV-TXT-ALERTA-DIGEMID** según corresponda. La remesa, mostrada en **ALV-CMB-LOTE-ALERTA**, y su fecha de vencimiento, en **ALV-LBL-FECHA-VENCIMIENTO**, son de solo lectura: para cambiar de remesa se cierra la alerta y se registra otra. Una alerta cerrada no se modifica.<br>4. El usuario presiona **ALV-BTN-ACTUALIZAR-ALERTA** y confirma con **ALV-BTN-CONFIRMAR-ACTUALIZACION**.<br>5. El sistema valida la nueva información.<br>6. El sistema actualiza el registro en **DB_FARMASIL.TBL_PRODUCTOS_RETIRADOS**.<br>7. El sistema actualiza **ALV-TBL-ALERTAS-VENCIMIENTO** y confirma la actualización exitosa. |
| Postcondición | 1. La alerta queda actualizada en **DB_FARMASIL.TBL_PRODUCTOS_RETIRADOS**, sin modificar su remesa ni las copias históricas del medicamento, el número de lote, la marca y el vencimiento.<br>2. Los cambios son visibles en **ALV-TBL-ALERTAS-VENCIMIENTO**.<br>3. El bloqueo de venta de la remesa afectada se mantiene mientras la alerta siga vigente. |
| Código de artefactos asociados | ART-MKP-ALV-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Permite corregir la información de una alerta cuando el riesgo sanitario se aclara o se resuelve. Se incorporó el paso de confirmación explícito, coherente con el resto de operaciones de actualización del catálogo.<br>**Versión 08.00:** alinea la ilación con ESP-0015 v03.00 (AUD-claude-002, AUD-gpt-004; DEC-035): la remesa de un retiro es de solo lectura.<br>**Issue #86 (14/11/2026):** Adecuación a los criterios C1-C4 del plan de implementación. Se unifica el uso del mockup ALV-0001, se diferencian los identificadores, se incorporan los filtros de consulta y se aclara el significado de la casilla de defecto físico, manteniendo los permisos y reglas de negocio existentes.<br>**Versión 10.00:** (issue #316, DEC-138) una alerta cerrada no se modifica. |

| Código ilación | ILA-0016 |
| --- | --- |
| Nombre | Cierre de alerta de producto vencido |
| Versión | 11.00 |
| Fecha | 24/12/2026 |
| Autor de la plantilla | AUT-0007 |
| Actor | ACT-0001 |
| Fuente | Entrevista 1 |
| Experto | Ninguno |
| Código educción | EDU-0004 |
| Código especificación | ESP-0016 |
| Precondición | 1. La base de datos **DB_FARMASIL** debe encontrarse operativa.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. La tabla **DB_FARMASIL.TBL_PRODUCTOS_RETIRADOS** debe encontrarse disponible y debe existir al menos una alerta abierta.<br>4. La alerta seleccionada no forma parte de una orden de devolución vigente en **DB_FARMASIL.TBL_DETALLE_DEVOLUCION**.<br>5. **ALV-TBL-ALERTAS-VENCIMIENTO** debe encontrarse disponible y **ALV-BTN-ELIMINAR-ALERTA** activo. |
| Procedimiento | 1. El usuario selecciona una alerta desde **ALV-TBL-ALERTAS-VENCIMIENTO**.<br>2. El usuario presiona **ALV-BTN-ELIMINAR-ALERTA**, con el rótulo «Cerrar alerta».<br>3. En el mockup **ART-MKP-ALV-0001**, el sistema muestra el modal **ALV-MDL-CONFIRMAR-ELIMINACION** con el mensaje **ALV-TXT-MSJ**: "¿Está seguro de cerrar esta alerta? La remesa solo volverá a estar disponible si no quedan otros retiros, no está vencida y tiene existencias. La alerta se conserva entre las cerradas." Solo el Administrador puede realizar esta operación sobre una alerta registrada.<br>4. El sistema verifica que la alerta no esté asociada a una orden de devolución vigente.<br>5. El sistema verifica que la remesa no esté vencida con existencias. Si su fecha de vencimiento es igual o anterior a la fecha actual y le queda stock, cancela la operación e informa que la remesa debe gestionarse por devolución (ILA-0025) o darse de baja (ILA-0044).<br>6. Si el usuario presiona **ALV-BTN-CONFIRMAR-SI**, el sistema inicia una transacción, cierra el retiro en **DB_FARMASIL.TBL_PRODUCTOS_RETIRADOS** con la fecha y el usuario, y, si la remesa no tiene otro retiro abierto, restituye su `estado_lote` a 'Disponible' (o a 'Agotado' si no tiene existencias) en **DB_FARMASIL.TBL_LOTES**; si tiene otro abierto, la remesa permanece 'Bloqueado por devolucion'. Confirma la transacción.<br>7. Si el usuario presiona **ALV-BTN-CONFIRMAR-NO**, el sistema cierra el modal sin realizar cambios.<br>8. El sistema actualiza **ALV-TBL-ALERTAS-VENCIMIENTO**. |
| Postcondición | 1. El registro se conserva en **DB_FARMASIL.TBL_PRODUCTOS_RETIRADOS**, cerrado, con la fecha y el usuario que lo cerró.<br>2. Si la remesa no tiene otro retiro abierto, recupera el estado 'Disponible' (o 'Agotado' si no tiene existencias) y, si queda 'Disponible', vuelve a ofrecerse en **VEN-CMB-LOTE-VENTA**; si tiene otro retiro, permanece bloqueada.<br>3. La alerta deja de mostrarse entre las vigentes y se consulta con el filtro Cerrados.<br>4. Una remesa vencida nunca recupera el estado 'Disponible'. |
| Código de artefactos asociados | ART-MKP-ALV-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | El campo Fuente decía "Ninguno" pese a que el requisito proviene del Registro de Entrevista 1, igual que el resto del módulo; se corrigió y queda pendiente asignarle su código FUE definitivo.<br>Se agregó la restitución del estado del producto, que es la contraparte lógica del bloqueo aplicado en ILA-0014: sin ella, eliminar la alerta dejaba el producto bloqueado de forma permanente. También se agregó la verificación de que la alerta no esté comprometida en una devolución en curso.<br>**Versión 08.00:** se agrega la verificación de vencimiento (paso 5). Sin ella, eliminar la alerta de una remesa ya vencida la devolvía a la venta, en contra de EDU-0004.<br>**Versión 09.00:** alinea la ilación con ESP-0016 v04.00 (AUD-claude-006, AUD-gpt-002, AUD-gpt-003; DEC-034, PEN-020): se admiten varios retiros por remesa y la remesa solo se libera cuando no queda ninguno.<br>**Issue #86 (14/11/2026):** Adecuación a los criterios C1-C4 del plan de implementación. Se unifica el uso del mockup ALV-0001, se diferencian los identificadores, se incorporan los filtros de consulta y se aclara el significado de la casilla de defecto físico, manteniendo los permisos y reglas de negocio existentes.<br>**Versión 11.00:** (issue #316, DEC-138) la alerta se cierra en lugar de borrarse, y solo los retiros abiertos bloquean la remesa (cierra PEN-020 y PEN-021). Se puede cerrar la alerta de una remesa vencida que ya no tiene stock. Alinea la ilación con ESP-0016 v06.00. |
---

# Módulo 5 — Gestión de métodos de pago (EDU-0009)

| Código ilación | ILA-0017 |
| --- | --- |
| Nombre | Registro de métodos de pago |
| Versión | 08.00 |
| Fecha | 16/12/2026 |
| Autor de la plantilla | AUT-0002 |
| Actor | ACT-0001 |
| Fuente | FUE-0002 |
| Experto | Ninguno |
| Código educción | EDU-0009 |
| Código especificación | ESP-0017 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. Se carga el mockup **ART-MKP-PAG-0001**. |
| Procedimiento | 1. El usuario accede al módulo de métodos de pago.<br>2. El usuario ingresa el nombre del método de pago en **PAG-TXT-METODO-PAGO**.<br>3. El usuario selecciona el estado inicial del método en **PAG-CMB-ESTADO-METODO**.<br>4. El usuario presiona **PAG-BTN-CREAR-METODO**.<br>5. El sistema valida que el nombre no esté vacío y que no exista ya un método con el mismo nombre, dado que `nombre_metodo` es único.<br>6. El sistema registra el método en **DB_FARMASIL.TBL_METODOS_PAGO**.<br>7. El sistema actualiza la tabla **PAG-TBL-METODOS-PAGO**. |
| Postcondición | 1. El método de pago queda registrado en **DB_FARMASIL.TBL_METODOS_PAGO**.<br>2. El método aparece en **PAG-TBL-METODOS-PAGO**.<br>3. Si su estado es 'Activo', el método queda disponible para ser seleccionado en **VEN-CMB-METODO-PAGO** durante el registro de una venta. |
| Código de artefactos asociados | ART-MKP-PAG-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Se corrigió la referencia a la tabla inexistente **PAG_TBL_METODOS_PAGO** y se invirtió el orden de la postcondición, que declaraba primero la actualización de la interfaz y después la persistencia en base de datos.<br>Se agregó la validación de unicidad exigida por la restricción UNIQUE del diccionario y el efecto sobre el módulo de ventas.<br>**Versión 07.00:** la adecuación a **ART-MKP-PAG-0001** separa la lista de tarjetas **PAG-PNL-METODOS-PAGO** de la tabla **PAG-TBL-METODOS-PAGO**.<br>**Versión 08.00:** (issue #225; DEC-096) el registro creado se refleja solo en la tabla **PAG-TBL-METODOS-PAGO**. Se retiran las tarjetas de Métodos de pago. |

| Código ilación | ILA-0018 |
| --- | --- |
| Nombre | Consulta de métodos de pago |
| Versión | 07.00 |
| Fecha | 16/12/2026 |
| Autor de la plantilla | AUT-0002 |
| Actor | ACT-0001, ACT-0002 |
| Fuente | FUE-0002 |
| Experto | Ninguno |
| Código educción | EDU-0009 |
| Código especificación | ESP-0018 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador' o 'Tecnico'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_METODOS_PAGO** tiene entradas válidas.<br>5. Se carga el mockup **ART-MKP-PAG-0001**. |
| Procedimiento | 1. El usuario accede al módulo de métodos de pago.<br>2. El usuario puede ingresar un nombre en **PAG-SRH-METODO** y seleccionar un estado en **PAG-CMB-FILTRO-ESTADO**; ambos filtros son opcionales y se mantienen separados de los campos de captura.<br>3. El usuario presiona **PAG-BTN-LEER-METODO**.<br>4. El sistema consulta **DB_FARMASIL.TBL_METODOS_PAGO** y filtra por `nombre_metodo` CONTIENE `nombreMetodo` y por `estado` si se seleccionó un estado.<br>5. El sistema muestra los resultados en **PAG-TBL-METODOS-PAGO**.<br>6. Al seleccionar una fila, el sistema carga el método correspondiente en la ficha. |
| Postcondición | 1. El sistema muestra los métodos de pago y su estado en la tabla **PAG-TBL-METODOS-PAGO**.<br>2. Los datos permanecen sin modificación en **DB_FARMASIL.TBL_METODOS_PAGO**. |
| Código de artefactos asociados | ART-MKP-PAG-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Se corrigió la fecha, que estaba registrada como "2106//26", y el componente **PAG-TLB-METODOS-PAGO**, que invertía las letras del prefijo de tabla.<br>El procedimiento anterior tenía solo dos pasos y no explicaba de dónde salía la información mostrada; se completó el flujo de consulta.<br>Facilita la verificación de los métodos habilitados, permitiendo al personal conocer cuáles pueden utilizarse en las ventas.<br>**Versión 06.00:** se unifica la consulta en **ART-MKP-PAG-0001**, se separan los identificadores del buscador y el filtro de estado de los campos de captura, y se especifica la carga conjunta de tarjetas y tabla. La búsqueda es parcial (`nombre_metodo` CONTIENE `nombreMetodo`) y `id_metodo_pago` se conserva como clave de selección no visible.<br>**Versión 07.00:** (issue #225; DEC-096) la consulta se muestra solo en la tabla **PAG-TBL-METODOS-PAGO**, que conserva sus columnas, y seleccionar una fila carga la ficha. Se retiran las tarjetas de Métodos de pago. |

| Código ilación | ILA-0019 |
| --- | --- |
| Nombre | Actualización de métodos de pago |
| Versión | 07.00 |
| Fecha | 16/12/2026 |
| Autor de la plantilla | AUT-0002 |
| Actor | ACT-0001 |
| Fuente | FUE-0002 |
| Experto | Ninguno |
| Código educción | EDU-0009 |
| Código especificación | ESP-0019 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_METODOS_PAGO** tiene entradas válidas.<br>5. Se carga el mockup **ART-MKP-PAG-0001**. |
| Procedimiento | 1. El usuario selecciona un método de pago en una fila de **PAG-TBL-METODOS-PAGO**.<br>2. El usuario presiona **PAG-BTN-ACTUALIZAR-METODO** y el sistema carga **ART-MKP-PAG-0001** en modo de actualización con la información vigente del método.<br>3. El usuario modifica el nombre en **PAG-TXT-METODO-PAGO** o el estado en **PAG-CMB-ESTADO-METODO**.<br>4. El usuario confirma los cambios mediante **PAG-BTN-CONFIRMAR-ACTUALIZACION**.<br>5. El sistema valida que el nuevo nombre no colisione con otro método existente.<br>6. El sistema actualiza el registro en **DB_FARMASIL.TBL_METODOS_PAGO**.<br>7. El sistema actualiza la tabla **PAG-TBL-METODOS-PAGO**. |
| Postcondición | 1. El método de pago queda actualizado en **DB_FARMASIL.TBL_METODOS_PAGO**.<br>2. Los cambios se reflejan en **PAG-TBL-METODOS-PAGO**.<br>3. Si el método pasó a estado 'Inactivo', deja de ofrecerse en **VEN-CMB-METODO-PAGO**, pero las ventas ya registradas con ese método conservan su referencia. |
| Código de artefactos asociados | ART-MKP-PAG-0001 |
| Importancia | Media |
| Estado | Concluido |
| Comentario | La precondición y el procedimiento habían perdido por completo la numeración de sus pasos; se restauró.<br>Se explicitó que la desactivación no afecta el histórico de ventas, punto que enlaza esta ilación con ILA-0020.<br>**Versión 06.00:** la actualización se describe como un modo de **ART-MKP-PAG-0001** y conserva el paso de confirmación solicitado por la especificación; las tarjetas y la tabla se actualizan por separado.<br>**Versión 07.00:** (issue #225; DEC-096) el registro se selecciona en una fila de **PAG-TBL-METODOS-PAGO** y el resultado se refleja solo en esa tabla. Se retiran las tarjetas de Métodos de pago. |

| Código ilación | ILA-0020 |
| --- | --- |
| Nombre | Desactivación de métodos de pago |
| Versión | 09.00 |
| Fecha | 16/12/2026 |
| Autor de la plantilla | AUT-0002 |
| Actor | ACT-0001 |
| Fuente | FUE-0002 |
| Experto | Ninguno |
| Código educción | EDU-0009 |
| Código especificación | ESP-0020 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_METODOS_PAGO** tiene entradas válidas.<br>5. Se carga el mockup **ART-MKP-PAG-0001**. |
| Procedimiento | 1. El usuario selecciona un método de pago en una fila de **PAG-TBL-METODOS-PAGO**.<br>2. El usuario presiona **PAG-BTN-ELIMINAR-METODO**.<br>3. El sistema muestra el modal **PAG-MDL-CONFIRMAR-ELIMINACION** con el mensaje **PAG-TXT-MSJ**: "¿Está seguro de dar de baja este método de pago? Las ventas ya registradas con él no se verán afectadas."<br>4. Al confirmar, el sistema intenta eliminar físicamente el registro; si la base de datos lo rechaza porque otro registro lo referencia, aplica en su lugar la baja lógica.<br>5. Si el usuario presiona **PAG-BTN-CONFIRMAR-SI** y el método no tiene ventas asociadas, el sistema elimina el registro de **DB_FARMASIL.TBL_METODOS_PAGO**.<br>6. Si el usuario presiona **PAG-BTN-CONFIRMAR-SI** y el método sí tiene ventas asociadas, el sistema actualiza su `estado` a 'Inactivo', conservando el registro.<br>7. Si el usuario presiona **PAG-BTN-CONFIRMAR-NO**, el sistema cierra el modal sin realizar cambios.<br>8. El sistema actualiza **PAG-TBL-METODOS-PAGO**. |
| Postcondición | 1. El método sin ventas asociadas queda eliminado de **DB_FARMASIL.TBL_METODOS_PAGO**.<br>2. El método con ventas asociadas queda en estado 'Inactivo' y conserva la referencia desde el histórico de ventas.<br>3. En ambos casos el método deja de ofrecerse en **VEN-CMB-METODO-PAGO**.<br>4. Los cambios se reflejan en **PAG-TBL-METODOS-PAGO**.<br>5. No se produce ninguna violación de integridad referencial. |
| Código de artefactos asociados | ART-MKP-PAG-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | La postcondición anterior era contradictoria: para una operación de eliminación afirmaba que "el método de pago queda registrado correctamente".<br>La eliminación física era además inviable, porque `id_metodo_pago` es clave foránea en **TBL_REGISTRO_VENTAS**: borrar un método usado habría roto el histórico de ventas. Se resolvió con eliminación física solo cuando no hay referencias y baja lógica en caso contrario, usando el campo `estado` que el diccionario ya define.<br>Evita el uso de métodos de pago no autorizados o en desuso sin sacrificar la trazabilidad contable.<br>**Versión 06.00:** Baja condicional según DEC-009 y DEC-029 (VP-B), sin consultar tablas de otros módulos (RG-011).<br>**Versión 07.00:** la baja condicional se refiere a DEC-009 y DEC-029 (VP-B) en lugar de describir el mecanismo; DEC-029 corrige el fundamento de DEC-022.<br>**Versión 08.00:** se unifican los modos de consulta y baja en **ART-MKP-PAG-0001**, y se especifica la actualización de la lista de tarjetas y la tabla sin alterar la baja condicional ni el mensaje aprobado.<br>**Versión 09.00:** (issue #225; DEC-096) el registro se selecciona en una fila de **PAG-TBL-METODOS-PAGO** y el resultado se refleja solo en esa tabla. Se retiran las tarjetas de Métodos de pago. |

---

# Módulo 6 — Gestión de reportes de ventas (EDU-0010)

| Código ilación | ILA-0021 |
| --- | --- |
| Nombre | Generación de reportes de ventas |
| Versión | 14.00 |
| Fecha | 23/12/2026 |
| Autor de la plantilla | AUT-0005 |
| Actor | ACT-0001 |
| Fuente | FUE-0002 |
| Experto | Ninguno |
| Código educción | EDU-0010 |
| Código especificación | ESP-0021 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con **DB_FARMASIL**.<br>4. Las tablas **TBL_REGISTRO_VENTAS**, **TBL_DETALLE_VENTAS** y **TBL_REPORTES_VENTAS** están disponibles.<br>5. Se carga el mockup **ART-MKP-REP-0001**. |
| Procedimiento | 1. El usuario accede al módulo de reportes, que se abre en **REP-PNL-RESUMEN-VENTAS** con el período «Este mes» y todos los medicamentos.<br>2. Elige el período en **REP-CMB-PERIODO**; con «Personalizado» registra las fechas en **REP-FEC-FECHA-INICIO** y **REP-FEC-FECHA-FIN**.<br>3. Elige, si lo desea, un medicamento en **REP-CMB-FILTRO-MEDICAMENTO**.<br>4. El sistema valida el intervalo y consolida **TBL_REGISTRO_VENTAS** y **TBL_DETALLE_VENTAS**, uniéndolas con **TBL_USUARIOS** mediante `id_usuario`; incluye todo el día de la fecha fin.<br>5. Muestra la cantidad de ventas, las unidades (un blíster de 10 cuenta 10), el total vendido, **REP-GRF-VENTAS-PERIODO**, **REP-GRF-VENTAS-PERSONAL** y los medicamentos vendidos en **REP-TBL-DETALLE-REPORTE**. Puede marcar en **REP-CHK-LINEA-USUARIO** la línea de cada usuario con ventas en el período, además del total (DEC-143).<br>6. Si el usuario presiona **REP-BTN-GENERAR-REPORTE** («Exportar PDF»), el sistema crea el archivo, con las ventas por personal si está marcado **REP-CHK-INCLUIR-PERSONAL** y las líneas marcadas con su leyenda.<br>7. Registra en **TBL_REPORTES_VENTAS** el tipo, el formato, el intervalo, el total, la ruta y el medicamento, actualiza **REP-TBL-REPORTES** y abre el archivo. |
| Postcondición | 1. El resumen muestra las ventas del intervalo y del medicamento elegidos.<br>2. Si se exportó, el reporte queda registrado en **DB_FARMASIL.TBL_REPORTES_VENTAS** y su archivo disponible para imprimirlo, compartirlo o consultarlo después.<br>3. Las ventas de origen permanecen sin modificación. |
| Código de artefactos asociados | ART-MKP-REP-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Corresponde a la fase Crear del CRUD. La consulta de un reporte existente se mantiene en ILA-0022.<br>Consultar el resumen no guarda nada (DEC-124).<br>La identificación del personal se obtiene mediante **TBL_REGISTRO_VENTAS.id_usuario** y **TBL_USUARIOS** (DEC-123); se ve en pantalla, en el PDF es opcional y no es una columna de **TBL_REPORTES_VENTAS** (DEC-001).<br>La dueña aprobó el PDF como está (**PEN-001**, DEC-134).<br>**Versión 12.00 (issue #118):** consulta en pantalla con exportación solo a PDF y dos tipos de reporte según el filtro (DEC-124).<br>**Versión 13.00 (issue #312):** líneas por usuario en el gráfico y en el PDF (DEC-143); pasa a Concluido.<br>**Versión 14.00** (issue #314): los blísteres y las cajas se cuentan en unidades (DEC-135). |

| Código ilación | ILA-0022 |
| --- | --- |
| Nombre | Consulta de reportes de ventas |
| Versión | 09.00 |
| Fecha | 19/12/2026 |
| Autor de la plantilla | AUT-0005 |
| Actor | ACT-0001 |
| Fuente | FUE-0002 |
| Experto | Ninguno |
| Código educción | EDU-0010 |
| Código especificación | ESP-0022 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Existe al menos un reporte en **DB_FARMASIL.TBL_REPORTES_VENTAS**.<br>4. Se carga el mockup único **ART-MKP-REP-0001**. |
| Procedimiento | 1. El usuario abre la pestaña **REP-PNL-REPORTES-GUARDADOS**.<br>2. Introduce opcionalmente el número o una parte del tipo en **REP-SRH-REPORTE**.<br>3. Presiona **REP-BTN-LEER-REPORTE**.<br>4. El sistema consulta **TBL_REPORTES_VENTAS**; si se indicó un criterio, filtra por `id_reporte` o `tipo_reporte`; si no, muestra todos los reportes.<br>5. Despliega en **REP-TBL-REPORTES** el identificador, tipo, medicamento, fecha de inicio, fecha de fin, formato, total recaudado y fecha de generación.<br>6. Al seleccionar un reporte y presionar **REP-BTN-ABRIR-REPORTE**, abre el archivo en modo de solo lectura. Si el archivo ya no está, lo informa. |
| Postcondición | 1. El reporte queda disponible para su consulta.<br>2. El índice se presenta en **REP-TBL-REPORTES** y el archivo se abre en el programa de PDF.<br>3. No se modifica **TBL_REPORTES_VENTAS** ni las tablas de ventas de origen. |
| Código de artefactos asociados | ART-MKP-REP-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Corresponde a la fase Leer del CRUD. El archivo se abre tal como se generó, sin regenerarlo.<br>Las tarjetas «Reportes Recientes» del mockup no constituyen una operación independiente ni agregan funcionalidad al alcance.<br>El acceso a reportes corresponde al rol Administrador, conforme a RNF-0006 y a la Matriz de Permisos.<br>**Versión 09.00 (issue #118):** los reportes van en su propia pestaña, con el medicamento de cada uno y el botón «Abrir»; se retira **REP-PNL-VISTA-PREVIA** (DEC-124). |

| Código ilación | ILA-0023 |
| --- | --- |
| Nombre | Actualización del intervalo de un reporte de ventas |
| Versión | 08.00 |
| Fecha | 23/12/2026 |
| Autor de la plantilla | AUT-0005 |
| Actor | ACT-0001 |
| Fuente | FUE-0002 |
| Experto | Ninguno |
| Código educción | EDU-0010 |
| Código especificación | ESP-0023 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. **TBL_REPORTES_VENTAS** contiene al menos un reporte.<br>4. Se carga el mockup único **ART-MKP-REP-0001**.<br>5. **REP-BTN-ACTUALIZAR-REPORTE** se encuentra activo. |
| Procedimiento | 1. El usuario selecciona un reporte en **REP-TBL-REPORTES**.<br>2. Presiona **REP-BTN-ACTUALIZAR-REPORTE** («Actualizar»).<br>3. El sistema abre **REP-PNL-RESUMEN-VENTAS** en modo de edición, con las fechas del reporte en **REP-FEC-FECHA-INICIO** y **REP-FEC-FECHA-FIN**, su medicamento fijo y las casillas **REP-CHK-LINEA-USUARIO** desmarcadas y deshabilitadas: el archivo nuevo lleva solo el total (DEC-143).<br>4. El usuario modifica el intervalo y presiona **REP-BTN-CONFIRMAR-ACTUALIZACION**, o sale sin guardar con **REP-BTN-LIMPIAR-REPORTE**.<br>5. El sistema valida el intervalo y recalcula el reporte en modo de solo lectura, con el mismo criterio de ILA-0021.<br>6. Genera un archivo nuevo en el formato del reporte.<br>7. Actualiza en **TBL_REPORTES_VENTAS** el intervalo, el total recaudado, la fecha de generación y la ruta, y elimina el archivo anterior.<br>8. Actualiza **REP-TBL-REPORTES**. |
| Postcondición | 1. El reporte queda actualizado con el nuevo intervalo en **TBL_REPORTES_VENTAS**.<br>2. Su tipo, formato y medicamento no cambian.<br>3. **TBL_REGISTRO_VENTAS** y **TBL_DETALLE_VENTAS** permanecen sin modificaciones.<br>4. Los cambios son visibles en **REP-TBL-REPORTES**. |
| Código de artefactos asociados | ART-MKP-REP-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Corresponde a la fase Actualizar del CRUD. La edición se realiza dentro de **ART-MKP-REP-0001**; no se utiliza una pantalla adicional.<br>Si la actualización falla, se conservan el registro y el archivo anteriores.<br>**Versión 06.00 (issue #118):** la edición se hace en la pestaña «Resumen de ventas», con el medicamento fijo (DEC-124).<br>**Versión 07.00 (issue #114):** el botón pasa del rótulo «Modificar» a «Actualizar» (DEC-127).<br>**Versión 08.00 (issue #312):** la regeneración lleva solo la línea del total (DEC-143). |

| Código ilación | ILA-0024 |
| --- | --- |
| Nombre | Eliminación de un reporte de ventas generado |
| Versión | 03.00 |
| Fecha | 28/11/2026 |
| Autor de la plantilla | AUT-0005 |
| Actor | ACT-0001 |
| Fuente | FUE-0002 |
| Experto | Ninguno |
| Código educción | EDU-0010 |
| Código especificación | ESP-0024 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. **TBL_REPORTES_VENTAS** contiene al menos un reporte.<br>4. Se carga el mockup único **ART-MKP-REP-0001**.<br>5. **REP-BTN-ELIMINAR-REPORTE** se encuentra activo. |
| Procedimiento | 1. El usuario selecciona un reporte desde **REP-TBL-REPORTES**.<br>2. El usuario presiona **REP-BTN-ELIMINAR-REPORTE**.<br>3. El sistema carga el modal **REP-MDL-CONFIRMAR-ELIMINACION** con el mensaje **REP-TXT-MSJ**: "¿Está seguro de eliminar este reporte? Las ventas originales no se verán afectadas."<br>4. Si el usuario presiona **REP-BTN-CONFIRMAR-SI**, el sistema elimina el índice y el archivo asociado de **DB_FARMASIL.TBL_REPORTES_VENTAS**.<br>5. Si el usuario presiona **REP-BTN-CONFIRMAR-NO**, el sistema cierra el modal sin cambios.<br>6. El sistema actualiza **REP-TBL-REPORTES**. |
| Postcondición | 1. El reporte queda eliminado de **DB_FARMASIL.TBL_REPORTES_VENTAS**.<br>2. **DB_FARMASIL.TBL_REGISTRO_VENTAS** y **DB_FARMASIL.TBL_DETALLE_VENTAS** permanecen íntegras y sin cambios.<br>3. El reporte deja de mostrarse en **REP-TBL-REPORTES**. |
| Código de artefactos asociados | ART-MKP-REP-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Corresponde a la fase Eliminar del CRUD. Solo elimina el reporte generado y su archivo, nunca las ventas de origen. La confirmación se representa mediante **REP-MDL-CONFIRMAR-ELIMINACION**, **REP-BTN-CONFIRMAR-SI** y **REP-BTN-CONFIRMAR-NO** dentro de la pantalla única.<br>**Versión 03.00 (issue #108):** se unifica la referencia de la operación con la pantalla única **ART-MKP-REP-0001**, conforme a C1. |
---

# Módulo 7 — Gestión de devoluciones a proveedores (EDU-0011)

| Código ilación | ILA-0025 |
| --- | --- |
| Nombre | Registrar orden de devolución |
| Versión | 10.00 |
| Fecha | 18/12/2026 |
| Autor de la plantilla | AUT-0004 |
| Actor | ACT-0001 |
| Fuente | Entrevista 1 |
| Experto | Ninguno |
| Código educción | EDU-0011 |
| Código especificación | ESP-0025 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_LOTES** tiene al menos una remesa con existencias y `estado_lote` = 'Bloqueado por devolucion' o 'Disponible'.<br>5. La tabla **DB_FARMASIL.TBL_PROVEEDORES** tiene entradas válidas con `estado` = 'Activo'.<br>6. Se carga el mockup **ART-MKP-DEV-0001**. |
| Procedimiento | 1. El usuario accede al módulo de devoluciones.<br>2. El usuario registra la fecha de creación de la orden en **DEV-FEC-FECHA-DEVOLUCION**.<br>3. El usuario selecciona el proveedor al que se remitirá la mercancía en **DEV-CMB-PROVEEDOR**.<br>4. El usuario selecciona el motivo de la devolución en **DEV-CMB-MOTIVO-DEVOLUCION**, con los valores 'Por Vencimiento' o 'Por Depuracion de Error'.<br>5. El usuario selecciona la remesa a devolver en **DEV-CMB-LOTE-DEVOLUCION**, que lista únicamente remesas **cuyo proveedor registrado en la remesa (`TBL_LOTES.id_proveedor`) coincide con el proveedor seleccionado**, con existencias y en estado 'Bloqueado por devolucion' (cuarentena) o 'Disponible', ordenadas por fecha de vencimiento para que las más próximas a vencer aparezcan primero, identificadas por medicamento y número de lote.<br>6. El usuario registra las unidades a devolver en **DEV-NUM-CANTIDAD-DEVOLVER** y presiona **DEV-BTN-AGREGAR-LINEA** para agregar la línea al detalle mostrado en **DEV-TBL-DETALLE-DEVOLUCION**; si la remesa ya figura en la orden, acumula la cantidad en su línea, y puede retirar una línea seleccionada con **DEV-BTN-QUITAR-LINEA**.<br>7. El usuario repite los pasos 5 y 6 hasta completar las remesas que formen parte de la orden.<br>8. El usuario registra observaciones en **DEV-TXA-COMENTARIO**, obligatorio cuando el motivo es la depuración de un error.<br>9. El usuario presiona **DEV-BTN-CREAR-DEVOLUCION**.<br>10. El sistema valida que la orden tenga al menos una remesa, que cada línea tenga una cantidad entera positiva que, acumulada por remesa, no exceda el `stock_actual` de su remesa y que **el `id_proveedor` de cada remesa coincida con el proveedor seleccionado**.<br>11. El sistema inicia una transacción, registra la cabecera en **DB_FARMASIL.TBL_ORDENES_DEVOLUCION** con `estado_orden` = 'Pendiente' y el `id_usuario` de la sesión activa, registra una fila por cada remesa en **DB_FARMASIL.TBL_DETALLE_DEVOLUCION** y vuelve a comprobar que el proveedor siga 'Activo'. Si lo está, confirma la transacción; si no, la revierte y lo informa.<br>12. El sistema actualiza **DEV-PNL-ORDENES**. |
| Postcondición | 1. La cabecera de la orden queda almacenada en **DB_FARMASIL.TBL_ORDENES_DEVOLUCION** con estado 'Pendiente' y el usuario responsable registrado.<br>2. Existe una fila en **DB_FARMASIL.TBL_DETALLE_DEVOLUCION** por cada remesa incluida en la orden, identificada por su `id_lote`.<br>3. La orden aparece en **DEV-PNL-ORDENES**.<br>4. El `stock_actual` de las remesas aún no se modifica: el descuento se aplica cuando la orden pasa a estado 'Completada' según ILA-0027. |
| Código de artefactos asociados | ART-MKP-DEV-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | **Versión 07.00:** el combo de remesas deja de depender del umbral de **TBL_ALERTAS_VENCIMIENTO**: lista las remesas del proveedor con existencias, en cuarentena o disponibles, ordenadas por vencimiento. Leer el umbral desde Devoluciones crearía una dependencia Devoluciones → Alertas de Vencimiento y, con la existente Alertas → Devoluciones, un ciclo en la arquitectura genérica (DEC-023). Las remesas por vencer siguen pudiendo devolverse, como exige EDU-0011, y es la dueña quien decide cuáles incluir.<br>**Corrección v06.00:** la validación del proveedor pasó de `lote.producto.id_proveedor` a `lote.id_proveedor`. Con la incorporación de `TBL_LOTES.id_proveedor` (Diccionario de Datos v05.00), validar contra el proveedor habitual del medicamento (`TBL_PRODUCTOS.id_proveedor`) ya no es correcto: un medicamento puede tener remesas de más de un proveedor, y la devolución siempre se tramita contra el proveedor que efectivamente entregó esa remesa. El resto del historial de versiones de esta ilación se conserva sin cambios (a continuación).<br>La versión anterior cargaba el mockup **ART-MKP-VEN-0001**, del módulo de ventas, y declaraba sus artefactos asociados como "Pendiente"; el procedimiento además decía que el usuario "guarda el formulario de venta". Se corrigieron ambas cosas.<br>La orden se modelaba con un único medicamento, ignorando **TBL_DETALLE_DEVOLUCION**, que existe en el modelo precisamente para agrupar varios productos en una misma orden. Se reescribió sobre el par cabecera y detalle.<br>Se incorporaron `motivo_devolucion`, `estado_orden` e `id_usuario`, campos obligatorios de la tabla que la ilación no contemplaba, y se corrigieron las referencias a las tablas inexistentes **BD-FARMASIL.INV_TBL_PRODUCTOS** y **DEV_TBL_ORDENES_DEVOLUCION**.<br>El actor era ACT-0002, en contradicción con EDU-0011, que asigna esta responsabilidad a ACT-0001; se alineó con la educción.<br>Queda Pendiente porque el mockup **ART-MKP-DEV-0001** debe incorporar la tabla de detalle de la orden. Ver Anexo.<br>**Versión 08.00:** alinea la ilación con ESP-0025 v05.00 (AUD-claude-005; DEC-036): una remesa aparece una sola vez por orden.<br>**Versión 09.00:** (issue #96, DEC-083) adecuación a los criterios C1 a C4 de DEC-042. Toda la operación se realiza en **ART-MKP-DEV-0001** (C1). Se incorporan **DEV-BTN-AGREGAR-LINEA** y **DEV-BTN-QUITAR-LINEA** para agregar o retirar remesas de la tabla de detalle (C4). Se actualizan las vistas de tarjetas y lista al registrar la orden. Pasa a estado Concluido al quedar resueltos los componentes del mockup en el Anexo B.<br>**Versión 10.00:** (issue #263; DEC-117) alinea la ilación con ESP-0025 v07.00: el proveedor se vuelve a comprobar antes de confirmar, para que una baja simultánea no deje la orden sin destinatario. |

| Código ilación | ILA-0026 |
| --- | --- |
| Nombre | Consultar orden de devolución |
| Versión | 06.00 |
| Fecha | 24/11/2026 |
| Autor de la plantilla | AUT-0004 |
| Actor | ACT-0001 |
| Fuente | Entrevista 1 |
| Experto | Ninguno |
| Código educción | EDU-0011 |
| Código especificación | ESP-0026 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_ORDENES_DEVOLUCION** tiene entradas válidas.<br>5. Se carga el mockup **ART-MKP-DEV-0001**. |
| Procedimiento | 1. El usuario puede filtrar las órdenes por proveedor con **DEV-CMB-FILTRO-PROVEEDOR** o por número visible «ORD-AAAA-NNN» / número de lote con **DEV-SRH-ORDEN** (resolviendo el número de lote mediante **ILotes** y el proveedor mediante **IProveedores** / **DB_FARMASIL.TBL_PROVEEDORES**, sin dependencia directa hacia Inventario) y presionar **DEV-BTN-LEER-DEVOLUCION**.<br>2. El sistema muestra el listado de órdenes en el panel de tarjetas **DEV-PNL-ORDENES** (cada una con **DEV-CRD-ORDEN**), mostrando código visible «ORD-AAAA-NNN» (DEC-048), fecha, proveedor, motivo, estado y cantidad de líneas calculada.<br>3. El usuario selecciona una orden específica haciendo clic en la tarjeta o en la fila correspondiente (DEC-062) y presiona **DEV-BTN-LEER-DEVOLUCION**.<br>4. El sistema consulta **DB_FARMASIL.TBL_ORDENES_DEVOLUCION** y **DB_FARMASIL.TBL_DETALLE_DEVOLUCION**, obtiene el número de lote y el nombre del medicamento de cada remesa a través de la interfaz de Lotes (**ILotes**) y resuelve el proveedor contra **DB_FARMASIL.TBL_PROVEEDORES**.<br>5. El sistema muestra en **ART-MKP-DEV-0001** los datos de cabecera en el formulario y las líneas en **DEV-TBL-DETALLE-DEVOLUCION** con medicamento, número de lote y cantidad a devolver. |
| Postcondición | 1. El sistema muestra la orden y su detalle completo en **ART-MKP-DEV-0001**.<br>2. Ningún dato es modificado en **DB_FARMASIL**. |
| Código de artefactos asociados | ART-MKP-DEV-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Se corrigieron el código **ILA_0026**, el código de educción **EDU-00011**, que tenía cinco dígitos, y las referencias a la tabla inexistente **DEV_TBL_ORDENES_DEVOLUCION**.<br>La postcondición decía únicamente "el sistema permanece invariable", sin declarar el resultado de la consulta; se completó.<br>El campo Fuente decía "Ninguno" pese a que el requisito proviene del Registro de Entrevista 1; se corrigió y queda pendiente asignarle su código FUE definitivo.<br>**Versión 05.00:** (DEC-057) el nombre del medicamento y el número de lote se obtienen por **ILotes**, como en DEC-044, y no consultando **TBL_PRODUCTOS**, para no crear la dependencia Devoluciones → Inventario.<br>**Versión 06.00:** (issue #96, DEC-083) adecuación a los criterios C1 a C4 de DEC-042. Toda la consulta se realiza en **ART-MKP-DEV-0001** (C1), retirando la cita a `ART-MKP-DEV-0002`. Se incorporan los filtros opcionales **DEV-CMB-FILTRO-PROVEEDOR** y **DEV-SRH-ORDEN** (C3). La visualización se realiza a través de tarjetas **DEV-CRD-ORDEN** en **DEV-PNL-ORDENES** (C2). La selección carga la orden en la misma pantalla (DEC-062). Operación exclusiva del Administrador (DEC-075). |

| Código ilación | ILA-0027 |
| --- | --- |
| Nombre | Actualizar orden de devolución |
| Versión | 08.00 |
| Fecha | 24/12/2026 |
| Autor de la plantilla | AUT-0004 |
| Actor | ACT-0001 |
| Fuente | Entrevista 1 |
| Experto | Ninguno |
| Código educción | EDU-0011 |
| Código especificación | ESP-0027 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_ORDENES_DEVOLUCION** tiene entradas válidas.<br>5. La orden seleccionada se encuentra en estado 'Pendiente'.<br>6. Se carga el mockup **ART-MKP-DEV-0001**. |
| Procedimiento | 1. El usuario busca y selecciona la orden de devolución en **DEV-PNL-ORDENES**.<br>2. El usuario presiona **DEV-BTN-ACTUALIZAR-DEVOLUCION**.<br>3. El sistema verifica que la orden se encuentre en estado 'Pendiente'. Si ya está 'Completada', cancela la operación e informa que la orden fue despachada.<br>4. El sistema habilita la edición en **ART-MKP-DEV-0001** con la cabecera y el detalle vigentes.<br>5. El usuario modifica el motivo en **DEV-CMB-MOTIVO-DEVOLUCION**, las observaciones en **DEV-TXA-COMENTARIO** o las líneas de remesas y cantidades en **DEV-TBL-DETALLE-DEVOLUCION** (usando **DEV-BTN-AGREGAR-LINEA** y **DEV-BTN-QUITAR-LINEA**). El proveedor, mostrado en **DEV-CMB-PROVEEDOR**, es de solo lectura (DEC-038).<br>6. El usuario puede cambiar el estado de la orden en **DEV-CMB-ESTADO-ORDEN** ('Pendiente', 'Completada') según EST-02.<br>7. El usuario presiona **DEV-BTN-CONFIRMAR-ACTUALIZACION** («Guardar cambios», DEC-046).<br>8. El sistema repite las validaciones del registro: cantidad entera positiva en cada línea, una sola línea por remesa, comentario obligatorio si el motivo es 'Por Depuracion de Error' e `id_proveedor` de cada remesa igual al de la orden. Si la orden pasa a 'Completada', el sistema verifica antes que el `stock_actual` de cada remesa alcance para la cantidad a devolver; si alguna no alcanza, cancela la operación e indica qué remesa ajustar en el detalle. Luego inicia una transacción y actualiza la cabecera en **DB_FARMASIL.TBL_ORDENES_DEVOLUCION** y sus líneas en **DB_FARMASIL.TBL_DETALLE_DEVOLUCION**.<br>9. Si la orden pasó a 'Completada', el sistema descuenta del `stock_actual` de **DB_FARMASIL.TBL_LOTES** las cantidades devueltas de cada línea y actualiza el estado de cada remesa con la regla única del estado de la remesa (ILA-0043, paso 8), de modo que toda remesa 'Disponible' cuyo stock quede en cero pasa a 'Agotado'.<br>10. El sistema confirma la transacción y actualiza **DEV-PNL-ORDENES**. |
| Postcondición | 1. La cabecera y el detalle de la orden quedan actualizados de forma consistente.<br>2. Si la orden fue completada, el `stock_actual` de las remesas devueltas queda descontado en **DB_FARMASIL.TBL_LOTES** y la orden ya no admite modificaciones.<br>3. La orden actualizada se muestra en **DEV-PNL-ORDENES**.<br>4. Si la orden se completó, cada remesa devuelta tiene un movimiento de devolución en su historial, con el usuario que la completó (ILA-0057). |
| Código de artefactos asociados | ART-MKP-DEV-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | **Versión 05.00:** se valida el stock de cada remesa antes de completar la orden. Registrar la orden no descuenta stock y Ventas puede vender entretanto unidades de la misma remesa; sin la validación, el descuento podía dejar el stock en negativo (DEC-019).<br>Se corrigieron el código **ILA_0027**, el código de educción **EDU-00011** y el componente **DEV-BTN-CONFIRMAR-ACTUALIZACIÓN**, que llevaba tilde a diferencia del resto de identificadores.<br>La postcondición anterior afirmaba que "los medicamentos actualizan su estado correspondiente" sin precisar cuál era ese estado ni qué campo se modificaba. Se sustituyó por el descuento efectivo de stock al completarse la orden, que es el momento en que la mercancía sale físicamente del almacén.<br>Se agregó el bloqueo de las órdenes ya despachadas y se alineó el actor con EDU-0011.<br>Queda Pendiente por la dependencia de mockup indicada en ILA-0025.<br>**Versión 06.00:** alinea la ilación con ESP-0027 v04.00 (AUD-claude-005, 018; AUD-gpt-007, 010, 011; DEC-036, DEC-038): proveedor de solo lectura y validaciones del registro repetidas al editar.<br>**Versión 07.00:** (issue #96, DEC-083) adecuación a los criterios C1 a C4 de DEC-042. Toda la actualización opera sobre **ART-MKP-DEV-0001** (C1), retirando la cita a `ART-MKP-DEV-0003`. Se incorporan **DEV-CMB-ESTADO-ORDEN** para seleccionar el estado de la orden (C4) y **DEV-BTN-AGREGAR-LINEA** / **DEV-BTN-QUITAR-LINEA** para ajustar el detalle. Se mantiene el flujo en dos pasos con **DEV-BTN-ACTUALIZAR-DEVOLUCION** y **DEV-BTN-CONFIRMAR-ACTUALIZACION** («Guardar cambios», DEC-046), conservando **DEV-CMB-PROVEEDOR** en solo lectura (DEC-038). Pasa a estado Concluido al quedar resueltos los componentes del mockup.<br>**Versión 08.00:** (issue #316, DEC-138) completar la orden deja un movimiento por remesa. Alinea la ilación con ESP-0027 v06.00. |

| Código ilación | ILA-0028 |
| --- | --- |
| Nombre | Eliminar orden de devolución |
| Versión | 05.00 |
| Fecha | 24/11/2026 |
| Autor de la plantilla | AUT-0004 |
| Actor | ACT-0001 |
| Fuente | Entrevista 1 |
| Experto | Ninguno |
| Código educción | EDU-0011 |
| Código especificación | ESP-0028 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_ORDENES_DEVOLUCION** tiene entradas válidas.<br>5. La orden seleccionada se encuentra en estado 'Pendiente'.<br>6. Se carga el mockup **ART-MKP-DEV-0001**. |
| Procedimiento | 1. El usuario busca y selecciona la orden de devolución en **DEV-PNL-ORDENES**.<br>2. El usuario presiona **DEV-BTN-ELIMINAR-DEVOLUCION**.<br>3. El sistema verifica que la orden no esté en estado 'Completada'. Si lo está, cancela la operación, ya que la mercancía fue despachada y el registro debe conservarse.<br>4. El sistema muestra el modal **DEV-MDL-CONFIRMAR-ELIMINACION** en **ART-MKP-DEV-0001** con el mensaje **DEV-TXT-MSJ**: "¿Está seguro de que desea eliminar la orden?"<br>5. Si el usuario presiona **DEV-BTN-CONFIRMAR-SI**, el sistema inicia una transacción, elimina las líneas asociadas en **DB_FARMASIL.TBL_DETALLE_DEVOLUCION**, actualiza `estado_orden` a 'Eliminada' en **DB_FARMASIL.TBL_ORDENES_DEVOLUCION** y confirma la transacción.<br>6. Si el usuario presiona **DEV-BTN-CONFIRMAR-NO**, el sistema cierra el modal sin realizar cambios.<br>7. El sistema actualiza **DEV-PNL-ORDENES**. |
| Postcondición | 1. La orden queda con `estado_orden` = 'Eliminada' y deja de listarse entre las órdenes vigentes, conservándose para auditoría.<br>2. El detalle asociado queda eliminado, sin dejar filas huérfanas en **DB_FARMASIL.TBL_DETALLE_DEVOLUCION**.<br>3. Las remesas involucradas conservan su `stock_actual` y su estado de bloqueo, ya que la mercancía nunca salió del almacén.<br>4. Ninguna orden despachada resulta eliminada. |
| Código de artefactos asociados | ART-MKP-DEV-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | La fila de artefactos declaraba **ART-MKP-DEV-0003**, el mockup de actualización, mientras el procedimiento cargaba **ART-MKP-DEV-0004**; se corrigió a favor del mockup de eliminación.<br>La eliminación se resolvió como baja lógica usando el valor 'Eliminada' que el propio diccionario define en `estado_orden`, en lugar del borrado físico anterior.<br>La postcondición afirmaba que los medicamentos "actualizan su estado correspondiente" al eliminar la orden, lo cual es incorrecto: si la devolución se cancela, el producto debe conservar el bloqueo que motivó la orden.<br>Se corrigieron el código **ILA_0028**, el código de educción **EDU-00011** y los componentes escritos con guion bajo.<br>**Versión 05.00:** (issue #96, DEC-083) adecuación a los criterios C1 a C4 de DEC-042. El diálogo de confirmación se modela como modal **DEV-MDL-CONFIRMAR-ELIMINACION** en **ART-MKP-DEV-0001** (C1, C4), retirando la cita a `ART-MKP-DEV-0004`. Se actualizan las vistas de tarjetas y tabla tras la baja lógica. Operación exclusiva del Administrador (DEC-075). |

---

# Módulo 8 — Gestión de alertas de restricciones de venta (EDU-0012)

| Código ilación | ILA-0029 |
| --- | --- |
| Nombre | Registrar alerta de restricción de venta |
| Versión | 09.00 |
| Fecha | 21/12/2026 |
| Autor de la plantilla | AUT-0006 |
| Actor | ACT-0001 |
| Fuente | Entrevista 1 |
| Experto | Ninguno |
| Código educción | EDU-0012 |
| Código especificación | ESP-0029 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. La tabla **DB_FARMASIL.TBL_PRODUCTOS** tiene registros válidos.<br>4. La tabla **DB_FARMASIL.TBL_RESTRICCIONES_VENTA** está creada.<br>5. Se carga el mockup **ART-MKP-RES-0001**. |
| Procedimiento | 1. El usuario accede al módulo de alertas de restricción de venta en **ART-MKP-RES-0001**.<br>2. El usuario selecciona el medicamento afectado en **RES-CMB-MEDICAMENTO**.<br>3. El usuario selecciona el tipo de restricción en **RES-CMB-TIPO-RESTRICCION**, con los valores 'Informativa' o 'Bloqueante'.<br>4. El usuario registra la condición del cliente en **RES-TXT-CONDICION-CLIENTE**.<br>5. El usuario registra el motivo de advertencia en **RES-TXA-MOTIVO-ADVERTENCIA**, que es el texto que verá el personal durante la venta.<br>6. El usuario selecciona el estado de la alerta en **RES-CMB-ESTADO-ALERTA**.<br>7. El usuario presiona **RES-BTN-CREAR-RESTRICCION**.<br>8. El sistema valida que los campos obligatorios estén completos y que el medicamento exista en el inventario.<br>9. El sistema registra la información en **DB_FARMASIL.TBL_RESTRICCIONES_VENTA**.<br>10. El sistema actualiza **RES-TBL-RESTRICCIONES-VENTA**. |
| Postcondición | 1. La restricción queda almacenada en **DB_FARMASIL.TBL_RESTRICCIONES_VENTA**, asociada al medicamento seleccionado.<br>2. El registro se visualiza en **RES-TBL-RESTRICCIONES-VENTA**.<br>3. Si la restricción es de tipo 'Bloqueante' y su estado es 'Activo', el sistema pedirá confirmarla al agregar ese medicamento a una venta, según el paso de verificación de ILA-0001. |
| Código de artefactos asociados | ART-MKP-RES-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | El módulo usaba el prefijo **ALR_** en todos sus identificadores mientras las especificaciones ya empleaban **RES-**; se unificó al prefijo vigente y se sustituyó el guion bajo por el guion.<br>La ilación invocaba una tabla llamada **ALR_TBL_ALERTAS_RESTRICCION_VENTA** que no existe en el modelo, y usaba ese mismo nombre para referirse indistintamente a la tabla de base de datos y a la tabla de la interfaz. Se separaron: **DB_FARMASIL.TBL_RESTRICCIONES_VENTA** para el almacenamiento y **RES-TBL-RESTRICCIONES-VENTA** para la visualización.<br>El medicamento se capturaba como texto libre pese a que `id_producto` es clave foránea; se corrigió a selección desde el inventario.<br>**Versión 07.00:** (issue #92, DEC-082) la creación se documenta en **ART-MKP-RES-0001**; la consulta y la tabla comparten el resultado con **RES-PNL-RESTRICCIONES**.<br>**Versión 08.00:** (issue #225; DEC-096) el registro creado se refleja solo en la tabla **RES-TBL-RESTRICCIONES-VENTA**. Se retiran las tarjetas de Restricciones de venta.<br>**Versión 09.00:** (issue #294; DEC-131) una restricción 'Bloqueante' activa exige confirmación en la venta y ya no la impide (postcondición 3). |

| Código ilación | ILA-0030 |
| --- | --- |
| Nombre | Consultar alerta de restricción de venta |
| Versión | 08.00 |
| Fecha | 16/12/2026 |
| Autor de la plantilla | AUT-0006 |
| Actor | ACT-0001, ACT-0002 |
| Fuente | Entrevista 1 |
| Experto | Ninguno |
| Código educción | EDU-0012 |
| Código especificación | ESP-0030 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador' o 'Tecnico'.<br>3. La tabla **DB_FARMASIL.TBL_RESTRICCIONES_VENTA** contiene registros válidos.<br>4. La tabla **DB_FARMASIL.TBL_PRODUCTOS** contiene registros válidos.<br>5. Se carga el modo de consulta de **ART-MKP-RES-0001**. |
| Procedimiento | 1. El usuario accede al módulo de alertas de restricción de venta.<br>2. El usuario ingresa, si desea, un criterio de búsqueda de medicamento en **RES-SRH-MEDICAMENTO** y selecciona, si desea, los filtros **RES-CMB-FILTRO-TIPO** y **RES-CMB-FILTRO-ESTADO**.<br>3. El usuario presiona **RES-BTN-LEER-RESTRICCION**.<br>4. El sistema consulta **DB_FARMASIL.TBL_RESTRICCIONES_VENTA** y resuelve el nombre del medicamento contra **DB_FARMASIL.TBL_PRODUCTOS**.<br>5. El sistema aplica los criterios ingresados: el nombre del medicamento contiene el texto de **RES-SRH-MEDICAMENTO**, cuando no está vacío, y el tipo y el estado coinciden con los filtros seleccionados, cuando tienen valor.<br>6. El sistema muestra los resultados en **RES-TBL-RESTRICCIONES-VENTA**, indicando nombre, condición del cliente, tipo de restricción, motivo de advertencia y estado de cada regla. La selección de un resultado carga su restricción en la ficha. |
| Postcondición | 1. El sistema muestra las restricciones que coinciden con los criterios ingresados en **RES-TBL-RESTRICCIONES-VENTA**.<br>2. La información permanece sin modificaciones en **DB_FARMASIL.TBL_RESTRICCIONES_VENTA**. |
| Código de artefactos asociados | ART-MKP-RES-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Se aplicaron las mismas correcciones de nomenclatura que en ILA-0029.<br>Facilita la verificación previa de medicamentos que requieren advertencias antes de completar una venta.<br>**Versión 07.00:** (issue #92, DEC-082) la búsqueda y los filtros opcionales de consulta reciben IDs propios; los resultados se muestran en la lista de tarjetas y en la tabla. El técnico conserva solo la consulta (DEC-075).<br>**Versión 08.00:** (issue #225; DEC-096) la consulta se muestra solo en la tabla **RES-TBL-RESTRICCIONES-VENTA**, que conserva sus columnas, y seleccionar una fila carga la ficha. Se retiran las tarjetas de Restricciones de venta. |

| Código ilación | ILA-0031 |
| --- | --- |
| Nombre | Modificar alerta de restricción de venta |
| Versión | 08.00 |
| Fecha | 16/12/2026 |
| Autor de la plantilla | AUT-0006 |
| Actor | ACT-0001 |
| Fuente | Entrevista 1 |
| Experto | Ninguno |
| Código educción | EDU-0012 |
| Código especificación | ESP-0031 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Existen registros en **DB_FARMASIL.TBL_RESTRICCIONES_VENTA** y la alerta seleccionada existe.<br>4. Se carga el modo de actualización de **ART-MKP-RES-0001**. |
| Procedimiento | 1. El usuario accede al módulo de alertas de restricción de venta y consulta la alerta que desea modificar.<br>2. El usuario selecciona el registro en una fila de **RES-TBL-RESTRICCIONES-VENTA**.<br>3. El usuario presiona **RES-BTN-ACTUALIZAR-RESTRICCION** para cargar los datos vigentes en la ficha de **ART-MKP-RES-0001** e iniciar la edición.<br>4. El usuario modifica el medicamento en **RES-CMB-MEDICAMENTO**, el tipo de restricción en **RES-CMB-TIPO-RESTRICCION**, la condición del cliente en **RES-TXT-CONDICION-CLIENTE**, el motivo de advertencia en **RES-TXA-MOTIVO-ADVERTENCIA** o el estado en **RES-CMB-ESTADO-ALERTA**.<br>5. El usuario presiona **RES-BTN-CONFIRMAR-ACTUALIZACION** («Guardar cambios»).<br>6. El sistema valida la información ingresada.<br>7. El sistema actualiza el registro en **DB_FARMASIL.TBL_RESTRICCIONES_VENTA**.<br>8. El sistema actualiza **RES-TBL-RESTRICCIONES-VENTA**. |
| Postcondición | 1. La restricción queda actualizada en **DB_FARMASIL.TBL_RESTRICCIONES_VENTA**.<br>2. La información modificada se visualiza en **RES-TBL-RESTRICCIONES-VENTA**.<br>3. El sistema aplicará la nueva configuración en las validaciones de venta posteriores. |
| Código de artefactos asociados | ART-MKP-RES-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | El procedimiento anterior no incluía el paso de confirmación pese a que el componente **RES-BTN-CONFIRMAR-ACTUALIZACION** ya estaba definido en las especificaciones; se incorporó.<br>Se aplicaron las mismas correcciones de nomenclatura que en ILA-0029.<br>**Versión 07.00:** (issue #92, DEC-082) la actualización se hace en la ficha de la pantalla única: **RES-BTN-ACTUALIZAR-RESTRICCION** inicia la edición y **RES-BTN-CONFIRMAR-ACTUALIZACION** guarda los cambios (DEC-046).<br>**Versión 08.00:** (issue #225; DEC-096) el registro se selecciona en una fila de **RES-TBL-RESTRICCIONES-VENTA** y el resultado se refleja solo en esa tabla. Se retiran las tarjetas de Restricciones de venta. |

| Código ilación | ILA-0032 |
| --- | --- |
| Nombre | Desactivar alerta de restricción de venta |
| Versión | 08.00 |
| Fecha | 16/12/2026 |
| Autor de la plantilla | AUT-0006 |
| Actor | ACT-0001 |
| Fuente | Entrevista 1 |
| Experto | Ninguno |
| Código educción | EDU-0012 |
| Código especificación | ESP-0032 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Existen registros en **DB_FARMASIL.TBL_RESTRICCIONES_VENTA** y la alerta seleccionada existe.<br>4. Se carga el modo de desactivación de **ART-MKP-RES-0001**. |
| Procedimiento | 1. El usuario accede al módulo de alertas de restricción de venta y consulta la alerta que desea desactivar.<br>2. El usuario selecciona el registro correspondiente en una fila de **RES-TBL-RESTRICCIONES-VENTA**.<br>3. El usuario presiona **RES-BTN-ELIMINAR-RESTRICCION**, rotulado «Desactivar».<br>4. El sistema muestra el modal **RES-MDL-CONFIRMAR-ELIMINACION** con el mensaje **RES-TXT-MSJ**: "¿Está seguro de desactivar esta restricción? El medicamento dejará de mostrar la advertencia durante la venta."<br>5. Si el usuario presiona **RES-BTN-CONFIRMAR-SI**, el sistema actualiza `estado_alerta` a 'Inactivo' en **DB_FARMASIL.TBL_RESTRICCIONES_VENTA**.<br>6. Si el usuario presiona **RES-BTN-CONFIRMAR-NO**, el sistema cierra el modal sin realizar cambios.<br>7. El sistema actualiza **RES-TBL-RESTRICCIONES-VENTA**. |
| Postcondición | 1. La restricción queda marcada como 'Inactivo' en **DB_FARMASIL.TBL_RESTRICCIONES_VENTA**.<br>2. La restricción deja de participar en la validación de ventas descrita en ILA-0001.<br>3. Se conserva el historial de la restricción para auditoría sanitaria.<br>4. El nuevo estado se refleja en **RES-TBL-RESTRICCIONES-VENTA**. |
| Código de artefactos asociados | ART-MKP-RES-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | La ilación ya resolvía correctamente la fase Eliminar como baja lógica, criterio adecuado tratándose de información de farmacovigilancia. Se ajustó el nombre para que refleje la operación real y se aplicaron las correcciones de nomenclatura del módulo.<br>**Versión 07.00:** (issue #92, DEC-082) la desactivación se confirma en el modal de **ART-MKP-RES-0001**, conserva el mensaje exacto de ESP-0032 y actualiza la lista y la tabla; el rol Técnico solo consulta.<br>**Versión 08.00:** (issue #225; DEC-096) el registro se selecciona en una fila de **RES-TBL-RESTRICCIONES-VENTA** y el resultado se refleja solo en esa tabla. Se retiran las tarjetas de Restricciones de venta. |

---

# Módulo 9 — Gestión de usuarios (EDU-0013)

| Código ilación | ILA-0033 |
| --- | --- |
| Nombre | Creación de usuario |
| Versión | 04.00 |
| Fecha | 16/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Consulta posterior al cliente |
| Experto | Ninguno |
| Código educción | EDU-0013 |
| Código especificación | ESP-0033 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. Se carga el mockup **ART-MKP-USR-0001**.<br>5. Los campos **USR-TXT-NOMBRE-USUARIO**, **USR-PWD-CONTRASENA**, **USR-CMB-ROL** y **USR-CMB-ESTADO-USUARIO** se encuentran habilitados.<br>6. El botón **USR-BTN-CREAR-USUARIO** se encuentra habilitado. |
| Procedimiento | 1. La dueña accede al módulo de gestión de usuarios.<br>2. La dueña ingresa el nombre de usuario en **USR-TXT-NOMBRE-USUARIO**.<br>3. La dueña ingresa la contraseña en **USR-PWD-CONTRASENA**, cuyo contenido se muestra enmascarado.<br>4. La dueña selecciona el rol en **USR-CMB-ROL**, con los valores 'Administrador' o 'Tecnico'.<br>5. La dueña selecciona el estado inicial de la cuenta en **USR-CMB-ESTADO-USUARIO**.<br>6. La dueña presiona **USR-BTN-CREAR-USUARIO**.<br>7. El sistema valida que el nombre de usuario no esté vacío y que no exista otra cuenta con el mismo nombre, dado que `nombre_usuario` es único.<br>8. El sistema transforma la contraseña en un hash con sal antes de persistirla, conforme a la condición 5 de RNF-0006.<br>9. El sistema registra la cuenta en **DB_FARMASIL.TBL_USUARIOS**.<br>10. El sistema actualiza **USR-TBL-USUARIOS**. |
| Postcondición | 1. La cuenta queda registrada en **DB_FARMASIL.TBL_USUARIOS** con la contraseña almacenada como hash con sal, nunca en texto plano ni con cifrado reversible.<br>2. La cuenta aparece en **USR-TBL-USUARIOS** sin exponer la contraseña en ninguna columna.<br>3. Si su estado es 'Activo', la cuenta queda habilitada para iniciar sesión según la condición 1 de RNF-0006 y para ser registrada como responsable de una venta o de una orden de devolución. |
| Código de artefactos asociados | ART-MKP-USR-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Módulo nuevo, derivado de la confirmación de la dueña de que requiere saber qué personal realiza cada venta.<br>La tabla **TBL_USUARIOS** ya existe en el Diccionario de Datos y es referenciada desde **TBL_ORDENES_DEVOLUCION**, pero ninguna ilación alimentaba su contenido: las cuentas existían en el modelo sin ningún procedimiento que las creara.<br>**Versión 02.00:** se precisa el mecanismo de protección de la contraseña (hash con sal, RNF-0006 v05.00).<br>**Versión 03.00:** (issue #66; DEC-042, DEC-068) adecuación a la pantalla única **ART-MKP-USR-0001**. C2: **USR-TXT-NOMBRE-USUARIO** y **USR-CMB-ROL** identifican solo los campos de la ficha; la búsqueda y el filtro de la consulta tienen identificadores propios (ILA-0034; AUD-MKP-claude-105).<br>**Versión 04.00:** (issue #225; DEC-096) el registro creado se refleja solo en la tabla **USR-TBL-USUARIOS**. Se retiran las tarjetas de Usuarios. |

| Código ilación | ILA-0034 |
| --- | --- |
| Nombre | Consulta de usuarios |
| Versión | 03.00 |
| Fecha | 16/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Consulta posterior al cliente |
| Experto | Ninguno |
| Código educción | EDU-0013 |
| Código especificación | ESP-0034 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_USUARIOS** tiene entradas válidas.<br>5. Se carga el mockup **ART-MKP-USR-0001**. |
| Procedimiento | 1. La dueña accede al módulo de gestión de usuarios.<br>2. La dueña ingresa el nombre de usuario a buscar en **USR-SRH-USUARIO** o filtra por rol en **USR-CMB-FILTRO-ROL**.<br>3. La dueña presiona **USR-BTN-LEER-USUARIO**.<br>4. El sistema consulta **DB_FARMASIL.TBL_USUARIOS**.<br>5. El sistema muestra el nombre de usuario, el rol y el estado de cada cuenta encontrada en **USR-TBL-USUARIOS**. El identificador no se muestra: se conserva como clave de selección (DEC-068). |
| Postcondición | 1. Las cuentas consultadas se visualizan en **USR-TBL-USUARIOS**.<br>2. El campo de contraseña no se muestra ni se devuelve en ningún resultado de la consulta.<br>3. No se modifica ninguna información en **DB_FARMASIL.TBL_USUARIOS**. |
| Código de artefactos asociados | ART-MKP-USR-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | La exclusión explícita de la contraseña en el resultado de la consulta responde al atributo de seguridad declarado en RNF-0006.<br>**Versión 02.00:** (issue #66; DEC-042, DEC-068) adecuación a la pantalla única **ART-MKP-USR-0001**. C1: se cita ART-MKP-USR-0001 en lugar de 0002 (AUD-MKP-claude-110). C2: la búsqueda es **USR-SRH-USUARIO** y el filtro es **USR-CMB-FILTRO-ROL**, separados de la ficha; la lista de tarjetas usa **USR-PNL-CUENTAS** y **USR-CRD-USUARIO**, y **USR-TBL-USUARIOS** identifica solo la tabla (AUD-MKP-claude-105). Por DEC-068, y no por C4, el identificador deja de mostrarse y la clave visible es el nombre de usuario (AUD-MKP-claude-108).<br>**Versión 03.00:** (issue #225; DEC-096) la consulta se muestra solo en la tabla **USR-TBL-USUARIOS**, que conserva sus columnas, y seleccionar una fila carga la ficha. Se retiran las tarjetas de Usuarios. |

| Código ilación | ILA-0035 |
| --- | --- |
| Nombre | Actualización de usuario |
| Versión | 05.00 |
| Fecha | 16/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Consulta posterior al cliente |
| Experto | Ninguno |
| Código educción | EDU-0013 |
| Código especificación | ESP-0035 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_USUARIOS** tiene entradas válidas.<br>5. Se carga el mockup **ART-MKP-USR-0001**. |
| Procedimiento | 1. La dueña selecciona una cuenta con un clic en una fila de **USR-TBL-USUARIOS**.<br>2. La dueña presiona **USR-BTN-ACTUALIZAR-USUARIO**.<br>3. El sistema carga en la ficha de **ART-MKP-USR-0001** la información vigente de la cuenta, dejando **USR-PWD-CONTRASENA** en blanco.<br>4. La dueña modifica el nombre de usuario en **USR-TXT-NOMBRE-USUARIO**, el rol en **USR-CMB-ROL** o el estado en **USR-CMB-ESTADO-USUARIO**. Si desea restablecer la contraseña, ingresa una nueva en **USR-PWD-CONTRASENA**; si deja el campo en blanco, la contraseña vigente se conserva.<br>5. La dueña presiona **USR-BTN-CONFIRMAR-ACTUALIZACION**.<br>6. El sistema valida que el nuevo nombre de usuario no esté vacío, no supere los 50 caracteres y no colisione con otra cuenta.<br>7. Si la cuenta es la de la sesión activa, el sistema verifica que no se cambie su rol ni su estado; su nombre de usuario y su contraseña sí pueden cambiarse.<br>8. El sistema verifica que la operación no deje al sistema sin ninguna cuenta activa con rol 'Administrador'.<br>9. El sistema actualiza el registro en **DB_FARMASIL.TBL_USUARIOS**, guardando el hash con sal de la contraseña si fue modificada.<br>10. El sistema actualiza **USR-TBL-USUARIOS**. |
| Postcondición | 1. La cuenta queda actualizada en **DB_FARMASIL.TBL_USUARIOS**.<br>2. El identificador de la cuenta permanece inalterado, preservando las referencias desde **TBL_ORDENES_DEVOLUCION** y desde el histórico de ventas.<br>3. Siempre existe al menos una cuenta activa con rol de administrador.<br>4. Los cambios se reflejan en **USR-TBL-USUARIOS**.<br>5. La cuenta de la sesión activa conserva su rol y su estado. |
| Código de artefactos asociados | ART-MKP-USR-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | La validación del paso 8 evita el bloqueo total del sistema: si la única cuenta administradora se degrada a técnico o se desactiva, nadie podría volver a administrar usuarios.<br>**Versión 02.00:** la contraseña nueva se guarda como hash con sal (RNF-0006 v05.00).<br>**Versión 03.00:** (issue #66; DEC-042, DEC-068) adecuación a la pantalla única **ART-MKP-USR-0001**. C1: se cita ART-MKP-USR-0001 en lugar de 0003 (AUD-MKP-claude-110). La cuenta se selecciona con un clic en su tarjeta o en una fila (DEC-062). En la ficha de una cuenta existente la contraseña se muestra vacía (AUD-MKP-claude-106). C4: **USR-BTN-CONFIRMAR-ACTUALIZACION**, con el rótulo «Guardar cambios», no aparece en el mockup y la pantalla WPF lo incluye (DEC-046; AUD-MKP-claude-109).<br>**Versión 04.00:** (issue #68; DEC-073, DEC-074) el administrador de la sesión no puede cambiar el rol ni el estado de su propia cuenta, con el mismo criterio de ILA-0036: sobre la cuenta propia decide otro administrador. Se valida además la longitud máxima del nombre (`NVARCHAR(50)`); el nombre se recorta y su repetición no distingue mayúsculas.<br>**Versión 05.00:** (issue #225; DEC-096) el registro se selecciona en una fila de **USR-TBL-USUARIOS** y el resultado se refleja solo en esa tabla. Se retiran las tarjetas de Usuarios. |

| Código ilación | ILA-0036 |
| --- | --- |
| Nombre | Desactivación de usuario |
| Versión | 05.00 |
| Fecha | 16/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Consulta posterior al cliente |
| Experto | Ninguno |
| Código educción | EDU-0013 |
| Código especificación | ESP-0036 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_USUARIOS** tiene entradas válidas.<br>5. La cuenta seleccionada no es la cuenta con la que se encuentra abierta la sesión actual.<br>6. Se carga el mockup **ART-MKP-USR-0001**. |
| Procedimiento | 1. La dueña selecciona una cuenta con un clic en una fila de **USR-TBL-USUARIOS**.<br>2. La dueña presiona **USR-BTN-ELIMINAR-USUARIO**.<br>3. El sistema muestra el modal **USR-MDL-CONFIRMAR-ELIMINACION** con el mensaje **USR-TXT-MSJ**: "¿Está seguro de dar de baja esta cuenta? El histórico de operaciones que registró se conservará."<br>4. Al confirmar, el sistema intenta eliminar físicamente el registro; si la base de datos lo rechaza porque otro registro lo referencia, aplica en su lugar la baja lógica.<br>5. Si la dueña presiona **USR-BTN-CONFIRMAR-SI** y la cuenta no tiene operaciones asociadas, el sistema elimina el registro de **DB_FARMASIL.TBL_USUARIOS**.<br>6. Si la dueña presiona **USR-BTN-CONFIRMAR-SI** y la cuenta sí tiene operaciones asociadas, el sistema actualiza su `estado` a 'Inactivo', conservando el registro.<br>7. Si la dueña presiona **USR-BTN-CONFIRMAR-NO**, el sistema cierra el modal sin realizar cambios.<br>8. El sistema actualiza **USR-TBL-USUARIOS**. |
| Postcondición | 1. La cuenta sin operaciones asociadas queda eliminada de **DB_FARMASIL.TBL_USUARIOS**.<br>2. La cuenta con operaciones asociadas queda en estado 'Inactivo' y conserva la trazabilidad de las ventas y devoluciones que registró.<br>3. En ambos casos la cuenta deja de poder iniciar sesión.<br>4. La sesión activa nunca resulta desactivada a sí misma.<br>5. No se produce ninguna violación de integridad referencial. |
| Código de artefactos asociados | ART-MKP-USR-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | La baja lógica es obligatoria aquí: eliminar físicamente una cuenta que registró ventas o devoluciones destruiría precisamente la verificación de identidad que la dueña solicitó.<br>**Versión 02.00:** Baja condicional según DEC-009 y DEC-029 (VP-B), sin consultar tablas de otros módulos (RG-011). El rechazo del inicio de sesión de una cuenta inactiva lo establece la condición 1 de RNF-0006.<br>**Versión 03.00:** la baja condicional se refiere a DEC-009 y DEC-029 (VP-B) en lugar de describir el mecanismo; DEC-029 corrige el fundamento de DEC-022.<br>**Versión 04.00:** (issue #66; DEC-042, DEC-068) adecuación a la pantalla única **ART-MKP-USR-0001**. C1: se cita ART-MKP-USR-0001 en lugar de 0004 (AUD-MKP-claude-110). La cuenta se selecciona con un clic en su tarjeta o en una fila (DEC-062). C4: el modal de confirmación no aparece en el mockup y la pantalla WPF lo incluye con el texto de esta ilación.<br>**Versión 05.00:** (issue #225; DEC-096) el registro se selecciona en una fila de **USR-TBL-USUARIOS** y el resultado se refleja solo en esa tabla. Se retiran las tarjetas de Usuarios. |

---

# Módulo 10 — Gestión de proveedores (EDU-0014)

| Código ilación | ILA-0037 |
| --- | --- |
| Nombre | Registro de proveedor |
| Versión | 02.00 |
| Fecha | 11/11/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Entrevista 1 |
| Experto | Ninguno |
| Código educción | EDU-0014 |
| Código especificación | ESP-0037 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. Se carga el mockup **ART-MKP-PRV-0001**.<br>5. Los campos **PRV-TXT-RUC**, **PRV-TXT-RAZON-SOCIAL**, **PRV-TXT-TELEFONO** y **PRV-CMB-ESTADO-PROVEEDOR** se encuentran habilitados.<br>6. El botón **PRV-BTN-CREAR-PROVEEDOR** se encuentra habilitado. |
| Procedimiento | 1. La dueña accede al módulo de gestión de proveedores.<br>2. La dueña ingresa el RUC de la empresa en **PRV-TXT-RUC**.<br>3. La dueña ingresa la razón social en **PRV-TXT-RAZON-SOCIAL**.<br>4. La dueña ingresa el teléfono de contacto en **PRV-TXT-TELEFONO**, campo opcional.<br>5. La dueña selecciona el estado inicial en **PRV-CMB-ESTADO-PROVEEDOR**.<br>6. La dueña presiona **PRV-BTN-CREAR-PROVEEDOR**.<br>7. El sistema valida que el RUC tenga once dígitos numéricos, que no exista ya un proveedor con el mismo RUC y que la razón social no esté vacía.<br>8. El sistema registra el proveedor en **DB_FARMASIL.TBL_PROVEEDORES**.<br>9. El sistema actualiza **PRV-TBL-PROVEEDORES**. |
| Postcondición | 1. El proveedor queda registrado en **DB_FARMASIL.TBL_PROVEEDORES**.<br>2. El proveedor aparece en **PRV-TBL-PROVEEDORES**.<br>3. Si su estado es 'Activo', el proveedor queda disponible para ser asociado a un producto en **INV-CMB-PROVEEDOR** y para ser destinatario de una orden de devolución en **DEV-CMB-PROVEEDOR**. |
| Código de artefactos asociados | ART-MKP-PRV-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Módulo nuevo. La tabla **TBL_PROVEEDORES** ya existía en el modelo y es referenciada desde **TBL_PRODUCTOS** y **TBL_ORDENES_DEVOLUCION**, pero ninguna ilación la alimentaba: ILA-0025 exigía como precondición que hubiera proveedores válidos sin que existiera procedimiento alguno para crearlos.<br>La validación de once dígitos corresponde a la restricción `VARCHAR(11)` y UNIQUE definida en el Diccionario de Datos.<br>**Versión 02.00:** (DEC-042 C1 y C2; AUD-MKP-claude-112, AUD-MKP-gpt-089) el registro se hace en el panel «Ficha de Proveedor» de la pantalla única **ART-MKP-PRV-0001**. **PRV-TXT-RUC**, **PRV-TXT-RAZON-SOCIAL** y **PRV-CMB-ESTADO-PROVEEDOR** identifican solo los campos de la ficha; la búsqueda y el filtro de estado de la barra superior tienen identificadores propios (ILA-0038). |

| Código ilación | ILA-0038 |
| --- | --- |
| Nombre | Consulta de proveedores |
| Versión | 03.00 |
| Fecha | 16/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Entrevista 1 |
| Experto | Ninguno |
| Código educción | EDU-0014 |
| Código especificación | ESP-0038 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_PROVEEDORES** tiene entradas válidas.<br>5. Se carga el mockup **ART-MKP-PRV-0001**. |
| Procedimiento | 1. La dueña accede al módulo de gestión de proveedores.<br>2. Opcionalmente, la dueña ingresa un RUC o una razón social en la barra de búsqueda **PRV-SRH-PROVEEDOR**.<br>3. Opcionalmente, la dueña selecciona un estado ('Activo' o 'Inactivo') en **PRV-CMB-FILTRO-ESTADO**.<br>4. La dueña presiona **PRV-BTN-LEER-PROVEEDOR**.<br>5. El sistema consulta **DB_FARMASIL.TBL_PROVEEDORES**: si hay texto de búsqueda, conserva los proveedores cuyo RUC coincide con él o cuya razón social lo contiene; si hay estado seleccionado, conserva los que tienen ese estado. Sin criterios, lista todos los proveedores.<br>6. El sistema muestra en **PRV-TBL-PROVEEDORES** el RUC, la razón social, el teléfono y el estado de cada proveedor encontrado, y conserva su identificador como clave de selección no visible. |
| Postcondición | 1. Los proveedores consultados se visualizan en **PRV-TBL-PROVEEDORES**.<br>2. No se modifica ninguna información en **DB_FARMASIL.TBL_PROVEEDORES**. |
| Código de artefactos asociados | ART-MKP-PRV-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Permite a la dueña ubicar rápidamente los datos de contacto de la droguería o distribuidora al momento de coordinar el retiro de un lote, que según la Entrevista 1 se gestiona por comunicación directa con el proveedor.<br>**Versión 02.00:** adecuación a la pantalla única **ART-MKP-PRV-0001** (DEC-042). C1: se cita ART-MKP-PRV-0001 en lugar de 0002 (AUD-MKP-claude-116, AUD-MKP-gpt-088). C2: el buscador único se identifica como **PRV-SRH-PROVEEDOR** y el filtro como **PRV-CMB-FILTRO-ESTADO**, separados de los campos de la ficha; **PRV-TBL-PROVEEDORES** identifica solo la tabla, y la lista de tarjetas recibe **PRV-PNL-PROVEEDORES** y **PRV-CRD-PROVEEDOR** (AUD-MKP-claude-111, AUD-MKP-claude-112, AUD-MKP-gpt-089). C3: se incorpora el filtro opcional de estado sobre la columna `estado` existente, sin columnas nuevas (AUD-MKP-claude-113, AUD-MKP-gpt-090). C4: la tabla agrega la columna Teléfono, que el mockup no muestra (AUD-MKP-claude-114, AUD-MKP-gpt-092). Por DEC-063, y no por C4, el identificador deja de mostrarse y queda como clave de selección no visible: el RUC es la clave visible del proveedor. Los criterios de búsqueda dejan de ser obligatorios: sin criterios se listan todos los proveedores, como muestra el mockup.<br>**Versión 03.00:** (issue #225; DEC-096) la consulta se muestra solo en la tabla **PRV-TBL-PROVEEDORES**, que conserva sus columnas, y seleccionar una fila carga la ficha. Se retiran las tarjetas de Proveedores. |

| Código ilación | ILA-0039 |
| --- | --- |
| Nombre | Actualización de proveedor |
| Versión | 04.00 |
| Fecha | 18/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Entrevista 1 |
| Experto | Ninguno |
| Código educción | EDU-0014 |
| Código especificación | ESP-0039 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_PROVEEDORES** tiene entradas válidas.<br>5. Se carga el mockup **ART-MKP-PRV-0001**. |
| Procedimiento | 1. La dueña selecciona un proveedor en una fila de **PRV-TBL-PROVEEDORES**.<br>2. La dueña presiona **PRV-BTN-ACTUALIZAR-PROVEEDOR**.<br>3. El sistema carga en la ficha de **ART-MKP-PRV-0001** la información vigente del proveedor y habilita **PRV-BTN-CONFIRMAR-ACTUALIZACION**, con el rótulo «Guardar cambios».<br>4. La dueña modifica el RUC en **PRV-TXT-RUC**, la razón social en **PRV-TXT-RAZON-SOCIAL**, el teléfono en **PRV-TXT-TELEFONO** o el estado en **PRV-CMB-ESTADO-PROVEEDOR**.<br>5. La dueña presiona **PRV-BTN-CONFIRMAR-ACTUALIZACION**.<br>6. El sistema valida el formato del RUC y que no colisione con el de otro proveedor registrado.<br>7. Si el estado pasa de 'Activo' a 'Inactivo', el sistema verifica que el proveedor no tenga órdenes de devolución 'Pendiente'; si las tiene, cancela la operación y lo informa.<br>8. El sistema actualiza el registro en **DB_FARMASIL.TBL_PROVEEDORES**.<br>9. El sistema actualiza **PRV-TBL-PROVEEDORES**. |
| Postcondición | 1. El proveedor queda actualizado en **DB_FARMASIL.TBL_PROVEEDORES**.<br>2. El identificador del proveedor permanece inalterado, preservando las referencias desde **TBL_PRODUCTOS** y **TBL_ORDENES_DEVOLUCION**.<br>3. Si el proveedor pasó a estado 'Inactivo', deja de ofrecerse en **INV-CMB-PROVEEDOR** y en **DEV-CMB-PROVEEDOR**, pero los productos y las órdenes ya asociados conservan su referencia.<br>4. Los cambios se reflejan en **PRV-TBL-PROVEEDORES**. |
| Código de artefactos asociados | ART-MKP-PRV-0001 |
| Importancia | Media |
| Estado | Concluido |
| Comentario | Permite mantener vigentes los datos de contacto de las distribuidoras, que cambian con más frecuencia que la propia relación comercial.<br>**Versión 02.00:** la actualización se hace en la ficha de la pantalla única **ART-MKP-PRV-0001** (DEC-042 C1; AUD-MKP-claude-116, AUD-MKP-gpt-088). **PRV-BTN-ACTUALIZAR-PROVEEDOR** inicia la edición y **PRV-BTN-CONFIRMAR-ACTUALIZACION**, rotulado «Guardar cambios», confirma los cambios. El mockup no muestra este botón, pero la especificación lo exige y se conserva (DEC-042 C4, DEC-046; AUD-MKP-claude-115, AUD-MKP-gpt-091).<br>**Versión 03.00:** (issue #225; DEC-096) el registro se selecciona en una fila de **PRV-TBL-PROVEEDORES** y el resultado se refleja solo en esa tabla. Se retiran las tarjetas de Proveedores.<br>**Versión 04.00:** (issue #263; DEC-117) alinea la ilación con ESP-0039 v04.00: pasar a 'Inactivo' desde la ficha exige lo mismo que la baja de ILA-0040. |

| Código ilación | ILA-0040 |
| --- | --- |
| Nombre | Desactivación de proveedor |
| Versión | 05.00 |
| Fecha | 16/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Entrevista 1 |
| Experto | Ninguno |
| Código educción | EDU-0014 |
| Código especificación | ESP-0040 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_PROVEEDORES** tiene entradas válidas.<br>5. El proveedor seleccionado no tiene órdenes de devolución en estado 'Pendiente' en **DB_FARMASIL.TBL_ORDENES_DEVOLUCION**.<br>6. Se carga el mockup **ART-MKP-PRV-0001**. |
| Procedimiento | 1. La dueña selecciona un proveedor en una fila de **PRV-TBL-PROVEEDORES**.<br>2. La dueña presiona **PRV-BTN-ELIMINAR-PROVEEDOR**.<br>3. El sistema verifica que el proveedor no tenga órdenes de devolución pendientes de despacho. Si las tiene, cancela la operación e informa que deben completarse o eliminarse primero.<br>4. El sistema muestra el modal **PRV-MDL-CONFIRMAR-ELIMINACION** con el mensaje **PRV-TXT-MSJ**: "¿Está seguro de dar de baja este proveedor? Los productos y devoluciones ya registrados no se verán afectados."<br>5. Al confirmar, el sistema intenta eliminar físicamente el registro; si la base de datos lo rechaza porque otro registro lo referencia, aplica en su lugar la baja lógica.<br>6. Si la dueña presiona **PRV-BTN-CONFIRMAR-SI** y el proveedor no tiene registros asociados, el sistema lo elimina de **DB_FARMASIL.TBL_PROVEEDORES**.<br>7. Si la dueña presiona **PRV-BTN-CONFIRMAR-SI** y el proveedor sí tiene registros asociados, el sistema actualiza su `estado` a 'Inactivo', conservando el registro.<br>8. Si la dueña presiona **PRV-BTN-CONFIRMAR-NO**, el sistema cierra el modal sin realizar cambios.<br>9. El sistema actualiza **PRV-TBL-PROVEEDORES**. |
| Postcondición | 1. El proveedor sin registros asociados queda eliminado de **DB_FARMASIL.TBL_PROVEEDORES**.<br>2. El proveedor con registros asociados queda en estado 'Inactivo' y conserva las referencias desde productos y órdenes de devolución.<br>3. En ambos casos el proveedor deja de ofrecerse en **INV-CMB-PROVEEDOR** y en **DEV-CMB-PROVEEDOR**.<br>4. Ninguna orden de devolución pendiente queda sin destinatario.<br>5. No se produce ninguna violación de integridad referencial. |
| Código de artefactos asociados | ART-MKP-PRV-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Se aplica el mismo criterio de baja lógica del resto del catálogo, más una verificación adicional: un proveedor con una devolución aún no despachada no puede darse de baja, porque la orden quedaría sin destinatario.<br>**Versión 02.00:** Baja condicional según DEC-009 y DEC-029 (VP-B), sin consultar tablas de otros módulos (RG-011).<br>**Versión 03.00:** la baja condicional se refiere a DEC-009 y DEC-029 (VP-B) en lugar de describir el mecanismo; DEC-029 corrige el fundamento de DEC-022.<br>**Versión 04.00:** la baja se inicia desde la pantalla única **ART-MKP-PRV-0001** (DEC-042 C1; AUD-MKP-claude-116, AUD-MKP-gpt-088). El modal usa los componentes `PRV-MDL-*` de la plantilla `ART-MKP-CONFIRM-0001` (DEC-047) con el texto de esta ilación, no el del HTML del mockup (DEC-042 C4, AUD-MKP-claude-150). La lectura de **TBL_ORDENES_DEVOLUCION** es la lectura H4 autorizada por DEC-055.<br>**Versión 05.00:** (issue #225; DEC-096) el registro se selecciona en una fila de **PRV-TBL-PROVEEDORES** y el resultado se refleja solo en esa tabla. Se retiran las tarjetas de Proveedores. |

---

# Anexo — Pendientes derivados de esta revisión

## A. Cambios en la base de datos — **aplicados en el Diccionario de Datos v03.00**

| # | Tabla | Cambio | Origen |
| --- | --- | --- | --- |
| 1 | `TBL_REGISTRO_VENTAS` | Agregar `id_usuario INTEGER FK (TBL_USUARIOS)` | Confirmado por la dueña: requiere verificación de identidad para saber quién realiza cada venta. Lo exigen EDU-0010 y EDU-0013. `TBL_ORDENES_DEVOLUCION` ya tiene este campo; la tabla de ventas no. Bloquea ILA-0021. |
| 2 | `TBL_PRODUCTOS` | Agregar `numero_lote VARCHAR(30)` | Ya identificado en `Cambios_Modelo_ER_DB_FARMASIL.md` y presente en el ERD, pero aún ausente del Diccionario de Datos oficial. Lo exigen EDU-0002 y EDU-0004. Bloquea ILA-0005. |
| 3 | `TBL_PRODUCTOS` | Ampliar el dominio de `estado_producto` con el valor `'Descontinuado'` | Necesario para la baja lógica de productos con histórico de ventas. Bloquea ILA-0008. |
| 4 | `TBL_COMPROBANTES_TRIBUTARIOS` | Agregar `numero_comprobante VARCHAR(20) NOT NULL UNIQUE` | La tabla solo tiene `id_comprobante` autoincremental, que es un identificador interno y no el número de serie del documento fiscal. El componente **DOC-TXT-NUMERO-COMPROBANTE** ya existe en las especificaciones sin campo donde persistirse. Bloquea ILA-0009. |

**Venta de varios productos por transacción: no requiere cambio.** `TBL_REGISTRO_VENTAS` y `TBL_DETALLE_VENTAS` ya modelan la cabecera y su detalle con la cardinalidad correcta. El problema estaba en las ilaciones y especificaciones del módulo 1, que ignoraban la tabla de detalle. Con ILA-0001 a ILA-0004 reescritas, el catálogo queda alineado con el modelo.

**Múltiples lotes de un mismo medicamento: decisión abierta.** El documento de cambios al modelo ER ya señala que `TBL_PRODUCTOS` maneja un solo lote y una sola fecha de vencimiento por fila, y lo califica como el punto más frágil del modelo. Al introducir el descuento de stock y las devoluciones por lote, esa limitación se vuelve más visible: el sistema no puede distinguir qué lote se vendió ni cuál se devuelve. Resolverlo requiere una tabla `TBL_LOTES` en relación uno a muchos con `TBL_PRODUCTOS`, lo que impacta los módulos 1, 2, 4 y 7. Es una decisión de alcance que debe tomar el equipo, no un ajuste menor.

**Módulos 12 y 13 (02/10/2026) — cambios en la base de datos aplicados en el Diccionario de Datos v05.00.** `TBL_PRODUCTOS.stock_minimo` (umbral de reabastecimiento por medicamento); `TBL_LOTES.id_proveedor` (proveedor real de cada remesa, que obliga a corregir ILA-0025 y a ampliar ILA-0041 y ILA-0043); y las tablas nuevas `TBL_LISTA_REABASTECIMIENTO` y `TBL_COTIZACIONES_PROVEEDOR`.

## B. Componentes de interfaz que deben incorporarse a los mockups

| Mockup | Componentes nuevos | Motivo |
| --- | --- | --- |
| `ART-MKP-VEN-0001`, `ART-MKP-VEN-0003` | **VEN-BTN-AGREGAR-PRODUCTO**, **VEN-BTN-QUITAR-PRODUCTO**, **VEN-TBL-DETALLE-VENTA**, **VEN-LBL-MONTO-TOTAL** | Atendido: pantalla única publicada y catálogo adecuado en los issues #65 y #66 (DEC-066, DEC-067). Venta de varios productos en una misma transacción. |
| `ART-MKP-VEN-0001`, `ART-MKP-VEN-0003` | **VEN-CMB-LOTE-VENTA** | Atendido: pantalla única publicada y catálogo adecuado en los issues #65 y #66 (DEC-066, DEC-067). Selección de la remesa de la que se descuenta, según el criterio FEFO. |
| `ART-MKP-DEV-0001` | Tabla de detalle de la orden de devolución y componentes de pantalla única | Atendido: pantalla única publicada y catálogo adecuado en el issue #96 (DEC-042, DEC-083). Varios medicamentos por orden. |
| `ART-MKP-USR-0001` a `ART-MKP-USR-0004` | Módulo completo, prefijo **USR** | Atendido: pantalla única publicada y catálogo adecuado en el issue #66 (DEC-042, DEC-068). Gestión de usuarios (EDU-0013). |
| `ART-MKP-PRV-0001` | Módulo completo, prefijo **PRV** | Atendido: pantalla única publicada y catálogo adecuado en el issue #81 (DEC-042). Gestión de proveedores (EDU-0014). |
| `ART-MKP-REA-0001` a `ART-MKP-REA-0004` | Módulo completo, prefijo **REA** | Mockups aún no diseñados. Gestión de reabastecimiento (EDU-0016). |
| `ART-MKP-COT-0001` | Módulo completo, prefijo **COT** | Atendido: pantalla única publicada y catálogo adecuado en el issue #106 (DEC-042, DEC-091). Gestión de comparación de precios de proveedores (EDU-0017). |

Estos componentes deben nombrarse siguiendo la Guía de Estilo de Nomenclatura de Mockups antes de trasladarse a las especificaciones.

## C. Decisiones que requieren validación del equipo o del cliente

> Desde el 13/10/2026, las cuestiones abiertas se siguen en `seguimiento/11-registro-pendientes.md`.

1. ~~**EDU-0010 contradice a ILA-0023 e ILA-0024.**~~ **Resuelto el 05/09/2026.** EDU-0010 se amplió a la versión 05.00 autorizando la administración de los reportes generados y dejando explícito que las ventas de origen son inmutables. Ambas ilaciones pasaron a estado Concluido.
2. **Catálogo de fuentes.** Siete ilaciones citan el Registro de Entrevista 1 sin código FUE, porque no existe un catálogo de fuentes en el proyecto. Los códigos FUE-0001 a FUE-0005 se usan sin que ningún documento defina a qué corresponden.
3. ~~**Catálogo de actores.**~~ **Resuelto** con `diseno/07-matriz-permisos.md`, que define ACT-0001 y ACT-0002. Texto original: ACT-0001 y ACT-0002 se usan en las tres etapas sin estar definidos en ninguna parte. La corrección del actor en las ilaciones del módulo 7 se hizo por coherencia con su educción, no contra un catálogo.
4. ~~**Generación automática de la lista de reabastecimiento.**~~ **Resuelto el 13/10/2026** con RNF-0010, que documenta en un solo requisito ambos procesos programados. Texto original: no existía todavía un requisito no funcional formal que documente el proceso periódico (cada ~15 días) que compara `TBL_PRODUCTOS.stock_minimo` contra el stock consolidado y genera los ítems automáticos en `TBL_LISTA_REABASTECIMIENTO`. Es la misma situación, ya conocida, de la generación automática de alertas de vencimiento que documenta ILA-0013 sin que exista el RNF correspondiente (ver huecos abiertos de `04-trazabilidad.md`, punto 7). Se recomienda resolver ambos casos juntos en un mismo requisito no funcional de "procesos programados del sistema".
5. ~~**Formato exacto del archivo CSV de exportación por proveedor.**~~ **Resuelto el 23/12/2026** con DEC-142 (PEN-002).

---

# Módulo 11 — Gestión de lotes (EDU-0015)

| Código ilación | ILA-0041 |
| --- | --- |
| Nombre | Registro de remesa |
| Versión | 10.00 |
| Fecha | 24/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001, ACT-0002 |
| Fuente | Entrevista 1 |
| Experto | Ninguno |
| Código educción | EDU-0015 |
| Código especificación | ESP-0041 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador' o 'Tecnico'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_PRODUCTOS** tiene al menos un medicamento con `estado_producto` = 'Disponible'.<br>5. Se carga el mockup **ART-MKP-LOT-0001**.<br>6. El botón **LOT-BTN-CREAR-LOTE** se encuentra habilitado. |
| Procedimiento | 1. El usuario accede al módulo de gestión de lotes.<br>2. El usuario puede pasar la caja por el lector o escribir el código en **LOT-TXT-CODIGO-BARRAS** y presionar Enter. Si el código es conocido, el sistema propone el medicamento, el tipo y la marca, y también los precios y las unidades por blíster y por caja de la última remesa de esa marca, pero no su costo; si es nuevo, avisa que se registrará con la remesa; y si es de un medicamento descontinuado, lo avisa y no propone nada. El Enter del lector no registra la remesa.<br>3. El usuario selecciona el medicamento al que corresponde la remesa en **LOT-CMB-PRODUCTO**.<br>4. El usuario elige el tipo, genérico o comercial, en **LOT-CMB-TIPO-MEDICAMENTO** y la marca o el laboratorio en **LOT-CMB-MARCA**, entre las ya usadas en ese medicamento o escribiendo una nueva. La marca es obligatoria si el tipo es comercial.<br>5. El sistema propone como valor inicial el proveedor habitual del medicamento (`TBL_PRODUCTOS.id_proveedor`) en **LOT-CMB-PROVEEDOR-LOTE**, y el usuario puede cambiarlo cuando la remesa concreta proviene de un proveedor distinto.<br>6. El usuario ingresa el número de lote impreso por el laboratorio en **LOT-TXT-NUMERO-LOTE**.<br>7. El usuario selecciona la fecha de vencimiento de la remesa en **LOT-FEC-FECHA-VENCIMIENTO**.<br>8. El usuario ingresa en **LOT-NUM-STOCK-LOTE** las existencias recibidas, contadas en unidades, la pieza más pequeña que se vende.<br>9. El usuario ingresa el precio por unidad en **LOT-NUM-PRECIO-UNIDAD**. Si la remesa también se vende por blíster o por caja, ingresa el precio y las unidades que trae cada uno en **LOT-NUM-PRECIO-BLISTER** y **LOT-NUM-UNIDADES-BLISTER**, y en **LOT-NUM-PRECIO-CAJA** y **LOT-NUM-UNIDADES-CAJA**. Las unidades pueden ser distintas en cada medicamento, marca y lote.<br>10. Si conoce el costo, el usuario ingresa lo pagado en **LOT-NUM-COSTO-PAGADO** y las unidades que trajo ese pago en **LOT-NUM-UNIDADES-COMPRADAS**. Es opcional; el sistema guarda el costo por unidad.<br>11. El usuario registra la fecha de ingreso al almacén en **LOT-FEC-FECHA-INGRESO**.<br>12. El usuario presiona **LOT-BTN-CREAR-LOTE**.<br>13. El sistema valida que la fecha de vencimiento sea posterior a la fecha actual, que las unidades sean un entero mayor que cero, que haya un tipo, con marca si es comercial, que los precios no sean negativos, que cada blíster y cada caja tenga su precio y más de una unidad, y que el costo, si se ingresó, tenga sus dos datos.<br>14. Si ya existe una remesa con el mismo medicamento, número de lote y marca, el sistema ofrece en **LOT-MDL-CONFIRMAR-SUMA** sumar las unidades a esa remesa. Dos remesas sin marca cuentan como la misma marca. Indica cuántas unidades hay y cuántas se suman, qué precios cambian, si conserva un proveedor distinto del elegido y si está bloqueada. Si el vencimiento o el tipo no coinciden, rechaza la operación. Al confirmar, suma las unidades, reemplaza los precios escritos y calcula el costo: el promedio ponderado si las dos partes lo tienen; el que había si la entrega no lo trae; ninguno si la remesa no lo tenía y le quedan unidades; y el de la entrega si la remesa estaba en cero.<br>15. Si no existe, el sistema registra la remesa en **DB_FARMASIL.TBL_LOTES** con `estado_lote` = 'Disponible' y, si se ingresó un código nuevo, lo registra en **DB_FARMASIL.TBL_CODIGOS_BARRAS** en la misma transacción. En los dos casos guarda la entrada en **DB_FARMASIL.TBL_MOVIMIENTOS_LOTE**, con sus unidades, su costo y el usuario. Si el código ya es de otro medicamento, tipo o marca, rechaza toda la operación e informa a cuál pertenece.<br>16. El sistema actualiza **LOT-TBL-LOTES**. |
| Postcondición | 1. La remesa queda almacenada en **DB_FARMASIL.TBL_LOTES** asociada a su medicamento y al proveedor que la entregó (`id_proveedor`).<br>2. La combinación de medicamento, número de lote y marca es única en la tabla: una entrega repetida queda sumada a su remesa, que conserva su proveedor, su fecha de ingreso y, si estaba bloqueada, su bloqueo.<br>3. La remesa aparece en **LOT-TBL-LOTES**.<br>4. La remesa queda disponible para ser seleccionada en **VEN-CMB-LOTE-VENTA** durante el registro de una venta, con sus presentaciones y sus precios.<br>5. El stock físico del medicamento, mostrado en **INV-TBL-PRODUCTOS**, se incrementa en las unidades recibidas.<br>6. Si se ingresó un código de barras, queda asociado a un solo medicamento, tipo y marca.<br>7. El historial de la remesa tiene un ingreso con las unidades y el costo de la entrega (ILA-0057). |
| Código de artefactos asociados | ART-MKP-LOT-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Ilación nueva, derivada de la incorporación de **TBL_LOTES** al Diccionario de Datos v04.00.<br>La restricción de unicidad sobre medicamento y número de lote es la que sostiene el rastreo sanitario: si el mismo lote pudiera registrarse dos veces, no habría forma de responder inequívocamente qué se vendió de una remesa retirada por la DIGEMID.<br>**Versión 02.00:** se incorpora `TBL_LOTES.id_proveedor` (Diccionario de Datos v05.00), que permite registrar remesas de un mismo medicamento provenientes de proveedores distintos, requisito surgido durante el diseño del módulo de comparación de precios de proveedores (EDU-0017).<br>**Versión 03.00:** una remesa nueva debe ingresar con al menos una unidad; con cero quedaba 'Disponible' sin existencias.<br>**Versión 04.00:** (DEC-040) el stock que muestra Inventario pasa a llamarse stock físico: la suma de las existencias de todas las remesas del medicamento.<br>**Versión 05.00:** terminología vigente (DEC-040).<br>**Versión 06.00:** (DEC-042, C4) la operación se mantiene en **ART-MKP-LOT-0001**. **LOT-CMB-PROVEEDOR-LOTE** continúa siendo obligatorio aunque el mockup no lo represente completamente; la ilación prevalece y no se modifica el PNG.<br>**Versión 07.00:** (issue #158, que completa la adecuación del #72) se restauran las notas de las versiones anteriores que la versión 06.00 había resumido: el fundamento de la unicidad por medicamento y número de lote y el origen del proveedor de la remesa (EDU-0017). No cambia el procedimiento.<br>**Versión 08.00:** (issue #313, DEC-137) la remesa guarda el tipo y la marca, y su unicidad incluye la marca. El código de barras propone los datos o se registra con la remesa, en la misma transacción.<br>**Versión 09.00:** (issue #314, DEC-135) la remesa lleva sus precios, sus unidades por blíster y por caja y su costo opcional, y una entrega de una remesa ya registrada se suma a ella después de confirmarlo (PEN-026). Alinea la ilación con ESP-0041 v08.00.<br>**Versión 10.00:** (issue #316, DEC-138) la registran los dos roles, también el costo. Cada entrega deja un ingreso en el historial. Alinea la ilación con ESP-0041 v09.00. |

| Código ilación | ILA-0042 |
| --- | --- |
| Nombre | Consulta de remesas |
| Versión | 08.00 |
| Fecha | 24/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001, ACT-0002 |
| Fuente | Entrevista 1 |
| Experto | Ninguno |
| Código educción | EDU-0015 |
| Código especificación | ESP-0042 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador' o 'Tecnico'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_LOTES** tiene entradas válidas.<br>5. Se carga el mockup **ART-MKP-LOT-0001**. |
| Procedimiento | 1. El usuario accede al módulo de gestión de lotes y visualiza el mockup **ART-MKP-LOT-0001**.<br>2. El usuario aplica los filtros disponibles: medicamento en **LOT-CMB-FILTRO-PRODUCTO**, número de lote en **LOT-SRH-NUMERO-LOTE** o estado en **LOT-CMB-FILTRO-ESTADO-LOTE**.<br>3. El usuario presiona **LOT-BTN-LEER-LOTE**.<br>4. El sistema consulta **DB_FARMASIL.TBL_LOTES** y resuelve el nombre del medicamento contra **DB_FARMASIL.TBL_PRODUCTOS**, aplicando los filtros que tengan un valor seleccionado o ingresado. El medicamento y el estado se comparan por igualdad; el número de lote, por coincidencia parcial: basta con que el número de la remesa contenga el texto ingresado.<br>5. El sistema muestra en **LOT-TBL-LOTES** el medicamento, el número de lote, el tipo, la marca, la fecha de vencimiento, las existencias en unidades, el estado, el precio por unidad y la ganancia por unidad de cada remesa, ordenadas por fecha de vencimiento ascendente. La ganancia es el precio menos el costo por unidad, y queda vacía si no hay costo. En cada medicamento marca con «Mayor ganancia» la remesa vendible que más deja. La selección de una fila carga su ficha, con sus presentaciones y su costo por unidad en **LOT-LBL-COSTO-UNITARIO**. |
| Postcondición | 1. Las remesas consultadas se visualizan en **LOT-TBL-LOTES**.<br>2. El orden por vencimiento ascendente permite identificar de un vistazo qué remesa debe despacharse primero.<br>3. No se modifica ninguna información en **DB_FARMASIL.TBL_LOTES**. |
| Código de artefactos asociados | ART-MKP-LOT-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Es una de las operaciones disponibles para ambos roles: la técnica necesita saber qué remesa tiene disponible y cuándo vence antes de despachar un medicamento.<br>El orden por vencimiento ascendente es la contraparte visual del criterio FEFO que aplica ILA-0001.<br>**Versión 02.00:** (DEC-042, C1-C4) la consulta se integra en **ART-MKP-LOT-0001**. Los controles de búsqueda reciben identificadores propios para no compartirlos con los campos de captura y edición. La tabla conserva medicamento, número de lote, vencimiento, existencias y estado aunque el mockup no muestre todas estas columnas explícitamente.<br>**Versión 03.00:** (issue #158, que completa la adecuación del #72; DEC-061, DEC-062) el filtro de texto pasa de **LOT-TXT-FILTRO-NUMERO-LOTE** a **LOT-SRH-NUMERO-LOTE**. Las remesas se muestran en **LOT-PNL-REMESAS**, con una tarjeta **LOT-CRD-REMESA** por remesa, y en **LOT-TBL-LOTES**; la selección, en tarjeta o en fila, carga la ficha.<br>**Versión 04.00:** (DEC-093, OBS-035, issue #217) la búsqueda por número de lote pasa a ser por coincidencia parcial, como en ESP-0042 v04.00.<br>**Versión 05.00:** (issue #225; DEC-096) la consulta se muestra solo en la tabla **LOT-TBL-LOTES**, que conserva sus columnas, y seleccionar una fila carga la ficha. Se retiran las tarjetas de Lotes.<br>**Versión 06.00:** (issue #313, DEC-137) la tabla muestra el tipo y la marca de cada remesa.<br>**Versión 07.00:** (issue #314, DEC-135) la consulta muestra el precio por unidad en la tabla, y las presentaciones y el costo en la ficha.<br>**Versión 08.00:** (issue #318, DEC-144) la tabla muestra la ganancia por unidad y la etiqueta «Mayor ganancia». Los empates y los casos en que no se marca nada están en ESP-0042 v08.00. |

| Código ilación | ILA-0043 |
| --- | --- |
| Nombre | Actualización de remesa |
| Versión | 11.00 |
| Fecha | 24/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001, ACT-0002 |
| Fuente | Entrevista 1 |
| Experto | Ninguno |
| Código educción | EDU-0015 |
| Código especificación | ESP-0043 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador' o 'Tecnico'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_LOTES** tiene entradas válidas.<br>5. Se carga el mockup **ART-MKP-LOT-0001**. |
| Procedimiento | 1. El usuario selecciona una remesa en una fila de **LOT-TBL-LOTES** del mockup **ART-MKP-LOT-0001**.<br>2. El usuario presiona **LOT-BTN-ACTUALIZAR-LOTE**.<br>3. El sistema carga en **ART-MKP-LOT-0001** la información vigente de la remesa seleccionada.<br>4. El usuario modifica el tipo en **LOT-CMB-TIPO-MEDICAMENTO**, la marca en **LOT-CMB-MARCA**, el número de lote en **LOT-TXT-NUMERO-LOTE**, la fecha de vencimiento en **LOT-FEC-FECHA-VENCIMIENTO**, las existencias en **LOT-NUM-STOCK-LOTE**, los precios y las unidades por blíster y por caja, o el proveedor de la remesa en **LOT-CMB-PROVEEDOR-LOTE**. Para corregir el costo ingresa lo pagado y las unidades compradas; si los deja vacíos, se conserva el que muestra **LOT-LBL-COSTO-UNITARIO**. El medicamento asociado, mostrado en **LOT-CMB-PRODUCTO**, y el estado, mostrado en **LOT-CMB-ESTADO-LOTE**, permanecen de solo lectura. También puede ingresar un código en **LOT-TXT-CODIGO-BARRAS**: propone el tipo y la marca si es de ese medicamento, y se rechaza si es de otro.<br>5. El usuario presiona **LOT-BTN-CONFIRMAR-ACTUALIZACION**.<br>6. El sistema valida que el nuevo número de lote no colisione con otra remesa del mismo medicamento y la misma marca, que haya un tipo, con marca si es comercial, que las existencias sean un entero no negativo, que los precios y el costo cumplan las reglas de ILA-0041 y, si se modificó la fecha de vencimiento, que la nueva fecha sea posterior a la actual. Rechaza el cambio de proveedor si la remesa figura en el detalle de alguna orden de devolución, de cualquier estado.<br>7. El sistema verifica que las existencias declaradas no sean inferiores a las unidades ya comprometidas en órdenes de devolución pendientes de esa remesa.<br>8. El sistema deriva el estado de la remesa: una remesa 'Bloqueado por devolucion' conserva su estado; en otro caso, si las existencias quedan en cero pasa a 'Agotado'; si estaba 'Agotado', no está vencida y recibe existencias, vuelve a 'Disponible'; en otro caso conserva su estado.<br>9. El sistema comprueba que el stock siga siendo el que mostró la ficha; si otra operación lo cambió, no guarda nada y pide volver a seleccionar la remesa. Actualiza el registro en **DB_FARMASIL.TBL_LOTES** sin modificar el medicamento asociado a la remesa, guarda un ajuste en **DB_FARMASIL.TBL_MOVIMIENTOS_LOTE** si cambiaron las existencias y, si se ingresó un código nuevo, lo registra en **DB_FARMASIL.TBL_CODIGOS_BARRAS** en la misma transacción.<br>10. El sistema actualiza **LOT-TBL-LOTES**. |
| Postcondición | 1. La remesa queda actualizada en **DB_FARMASIL.TBL_LOTES**.<br>2. El identificador de la remesa permanece inalterado, preservando las referencias desde **TBL_DETALLE_VENTAS** y **TBL_DETALLE_DEVOLUCION**.<br>3. El medicamento asociado a la remesa permanece inalterado: reasignar una remesa a otro medicamento falsearía el histórico de ventas ya registrado.<br>4. Una remesa 'Bloqueado por devolucion' conserva ese estado; si la remesa queda 'Agotado', deja de ofrecerse en **VEN-CMB-LOTE-VENTA**.<br>5. Los cambios se reflejan en **LOT-TBL-LOTES**. Las ventas ya registradas conservan su precio y su costo.<br>6. Los códigos de barras ya registrados no cambian con el tipo ni la marca de la remesa: se corrigen en Inventario (ILA-0007).<br>7. Si cambiaron las existencias, el historial de la remesa tiene un ajuste con la diferencia y el usuario; cambiar otros datos no deja movimiento (ILA-0057). |
| Código de artefactos asociados | ART-MKP-LOT-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | El medicamento asociado se declara de solo lectura por la misma razón que el identificador: las ventas ya registradas apuntan a esta remesa, y cambiarle el medicamento reescribiría retroactivamente qué se vendió.<br>La verificación del paso 7 evita que una corrección de inventario deje una orden de devolución comprometiendo unidades que ya no existen.<br>**Versión 02.00:** a diferencia del medicamento, el proveedor de la remesa **sí** es editable, porque puede corregirse un error de captura sin falsear qué medicamento se vendió.<br>**Versión 03.00:** el estado deja de ser editable: sus transiciones corresponden a la venta (ILA-0001), las alertas (ILA-0014 e ILA-0016) y la baja (ILA-0044). Editarlo a mano permitía devolver a la venta una remesa bloqueada o vencida.<br>**Versión 04.00:** se valida la nueva fecha de vencimiento igual que en ILA-0041.<br>**Versión 05.00:** alinea la ilación con ESP-0043 v05.00 (AUD-claude-018, AUD-gpt-007; DEC-038): el paso 8 es la regla única del estado de la remesa que invocan las demás ilaciones, y el proveedor de una remesa referenciada por devoluciones no se modifica.<br>**Versión 06.00:** (DEC-042, C1 y C4) la actualización se integra en **ART-MKP-LOT-0001**. El medicamento asociado permanece en solo lectura aunque el mockup lo represente como selector editable; reasignar una remesa a otro medicamento modificaría retroactivamente la trazabilidad de las ventas y devoluciones.<br>**Versión 07.00:** (issue #158, que completa la adecuación del #72; DEC-062) la remesa a actualizar se selecciona en una tarjeta **LOT-CRD-REMESA** o en una fila de **LOT-TBL-LOTES**, y el resultado se refleja en **LOT-PNL-REMESAS** y en la tabla.<br>**Versión 08.00:** (issue #225; DEC-096) el registro se selecciona en una fila de **LOT-TBL-LOTES** y el resultado se refleja solo en esa tabla. Se retiran las tarjetas de Lotes.<br>**Versión 09.00:** (issue #313, DEC-137) se corrigen el tipo y la marca de la remesa y se puede agregar su código de barras. Cambiarlos no cambia los códigos ya registrados.<br>**Versión 10.00:** (issue #314, DEC-135) se corrigen los precios, las presentaciones y el costo de la remesa. El costo nuevo reemplaza al anterior, sin promediar.<br>**Versión 11.00:** (issue #316, DEC-138) la actualizan los dos roles, y el Técnico también puede corregir el stock, incluso hasta 0, sin motivo. Si el stock cambió desde que se abrió la ficha, no se guarda. Alinea la ilación con ESP-0043 v11.00. |

| Código ilación | ILA-0044 |
| --- | --- |
| Nombre | Baja de remesa |
| Versión | 08.00 |
| Fecha | 24/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Entrevista 1 |
| Experto | Ninguno |
| Código educción | EDU-0015 |
| Código especificación | ESP-0044 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_LOTES** tiene entradas válidas.<br>5. La remesa seleccionada no forma parte de una orden de devolución en estado 'Pendiente'.<br>6. Se carga el mockup **ART-MKP-LOT-0001**. |
| Procedimiento | 1. La dueña selecciona una remesa en una fila de **LOT-TBL-LOTES** del mockup **ART-MKP-LOT-0001**.<br>2. La dueña presiona **LOT-BTN-ELIMINAR-LOTE**.<br>3. El sistema verifica que la remesa no esté comprometida en una orden de devolución pendiente. Si lo está, cancela la operación e informa el motivo.<br>4. El sistema verifica que la remesa tenga existencias. Si está en cero, cancela la operación: no hay nada que dar de baja.<br>5. El sistema muestra el modal **LOT-MDL-CONFIRMAR-ELIMINACION** con el mensaje **LOT-TXT-MSJ**: "¿Está seguro de dar de baja esta remesa? Saldrán N unidades y quedará sin existencias. Su historial y sus ventas se conservan."<br>6. La dueña elige el motivo en **LOT-CMB-MOTIVO-BAJA**: vencimiento, deterioro, retiro sanitario, error de registro u otro. Puede escribir un detalle en **LOT-TXT-DETALLE-BAJA**, que es obligatorio si el motivo es otro. **LOT-BTN-CONFIRMAR-SI** se habilita cuando los datos están completos.<br>7. Si la dueña presiona **LOT-BTN-CONFIRMAR-SI**, el sistema comprueba que el stock siga siendo el que mostró, deja las existencias en cero y guarda la baja en **DB_FARMASIL.TBL_MOVIMIENTOS_LOTE** con el motivo, el detalle y el usuario, en la misma transacción. La remesa queda 'Agotado' o, si estaba bloqueada, sigue 'Bloqueado por devolucion'. Nunca se borra.<br>8. Si la dueña presiona **LOT-BTN-CONFIRMAR-NO**, el sistema cierra el modal sin realizar cambios.<br>9. El sistema actualiza **LOT-TBL-LOTES**. |
| Postcondición | 1. La remesa se conserva en **DB_FARMASIL.TBL_LOTES** con existencias en cero, junto con la trazabilidad de las ventas que la involucran.<br>2. Su `estado_lote` es 'Agotado', o 'Bloqueado por devolucion' si ya lo estaba, y sus alertas no cambian.<br>3. La remesa deja de ofrecerse en **VEN-CMB-LOTE-VENTA**.<br>4. El stock físico del medicamento en **INV-TBL-PRODUCTOS** se reduce en las existencias dadas de baja.<br>5. El historial de la remesa tiene la baja, con su motivo y el usuario (ILA-0057). |
| Código de artefactos asociados | ART-MKP-LOT-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | La baja lógica es obligatoria cuando la remesa registró ventas: eliminarla físicamente destruiría precisamente el rastreo sanitario que motivó la creación de este módulo.<br>**Versión 02.00:** Baja condicional según DEC-009 y DEC-029 (VP-B), sin consultar tablas de otros módulos (RG-011).<br>**Versión 03.00:** (DEC-040) el stock que muestra Inventario pasa a llamarse stock físico.<br>**Versión 04.00:** la baja condicional se refiere a DEC-009 y DEC-029 (VP-B) en lugar de describir el mecanismo; DEC-029 corrige el fundamento de DEC-022.<br>**Versión 05.00:** (DEC-042, C1) la baja se realiza desde la pantalla única **ART-MKP-LOT-0001** y utiliza el modal de confirmación identificado mediante los componentes `LOT-MDL-*`.<br>**Versión 06.00:** (issue #158, que completa la adecuación del #72; DEC-062) la remesa a dar de baja se selecciona en una tarjeta **LOT-CRD-REMESA** o en una fila de **LOT-TBL-LOTES**, y el resultado se refleja en **LOT-PNL-REMESAS** y en la tabla.<br>**Versión 07.00:** (issue #225; DEC-096) el registro se selecciona en una fila de **LOT-TBL-LOTES** y el resultado se refleja solo en esa tabla. Se retiran las tarjetas de Lotes.<br>**Versión 08.00:** (issue #316, DEC-138) la baja exige un motivo y no borra la remesa, tampoco si no tiene ventas. Si después se corrige su stock, vuelve a la venta (cierra PEN-022). Alinea la ilación con ESP-0044 v08.00. |

| Código ilación | ILA-0057 |
| --- | --- |
| Nombre | Consulta del historial de una remesa |
| Versión | 01.00 |
| Fecha | 24/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Primera visita a la farmacia (22/12/2026) |
| Experto | Ninguno |
| Código educción | EDU-0015 |
| Código especificación | ESP-0057 |
| Precondición | 1. La base de datos DB_FARMASIL está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos DB_FARMASIL.<br>4. Se carga el mockup **ART-MKP-LOT-0001**. |
| Procedimiento | 1. La dueña selecciona una remesa en una fila de **LOT-TBL-LOTES**.<br>2. La dueña abre la pestaña **LOT-PNL-HISTORIAL**.<br>3. El sistema indica en **LOT-LBL-REMESA-HISTORIAL** de qué remesa se trata y muestra en **LOT-TBL-MOVIMIENTOS** todos sus cambios de stock, del más reciente al más antiguo: fecha y hora, tipo (ingreso, venta, restitución, devolución, ajuste o baja), unidades con su signo, stock que quedó, costo por unidad, motivo y usuario. |
| Postcondición | 1. La dueña ve quién cambió el stock de la remesa, cuándo y por qué.<br>2. La suma de las unidades de los movimientos es igual al stock de la remesa.<br>3. Ningún dato es modificado durante la consulta. |
| Código de artefactos asociados | **ART-MKP-LOT-0001** |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Ilación nueva (DEC-138, issue #316). En la primera visita la dueña pidió saber quién movió el stock y por qué. El Técnico ve la pestaña deshabilitada, con el motivo. Los movimientos no se editan ni se borran. |

---

# Módulo 12 — Gestión de reabastecimiento (EDU-0016)

| Código ilación | ILA-0045 |
| --- | --- |
| Nombre | Incorporación manual de ítem a la lista de reabastecimiento |
| Versión | 05.00 |
| Fecha | 23/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Entrevista 3 |
| Experto | Ninguno |
| Código educción | EDU-0016 |
| Código especificación | ESP-0045 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. **IInventario** ofrece al menos un medicamento con estado `Disponible`.<br>5. Se carga el mockup **ART-MKP-REA-0001**.<br>6. El botón **REA-BTN-CREAR-ITEM** se encuentra habilitado. |
| Procedimiento | 1. La dueña abre el módulo REA en **ART-MKP-REA-0001**.<br>2. Selecciona un medicamento disponible en **REA-CMB-PRODUCTO** y la prioridad **REA-CMB-PRIORIDAD** (`Normal` o `Urgente`).<br>3. El sistema muestra el origen `Manual` en **REA-LBL-ORIGEN** y la fecha del sistema en **REA-LBL-FECHA-INCLUSION**, ambos de solo lectura.<br>4. El sistema obtiene nombre, estado y `stock_minimo` mediante **IInventario.ObtenerMedicamento(idProducto)**, y el stock vendible mediante **VW_STOCK_VENDIBLE**, según **DEC-055/056** (las remesas `Disponible` no vencidas; si no hay remesas, se toma 0); calcula `MAX(stock_minimo − stock vendible, 0)` y lo muestra en **REA-NUM-CANTIDAD-SUGERIDA**, de solo lectura.<br>5. La dueña pulsa **REA-BTN-CREAR-ITEM**.<br>6. El sistema valida que el medicamento exista y esté `Disponible`, que la prioridad pertenezca a (`Normal`, `Urgente`) y que todavía no exista un ítem para ese `id_producto` (DEC-020).<br>7. Registra en **DB_FARMASIL.TBL_LISTA_REABASTECIMIENTO** únicamente (`id_producto`, `origen`=`Manual`, `prioridad`, `fecha_inclusion`). No registra la cantidad sugerida.<br>8. Actualiza **REA-TBL-LISTA-REABASTECIMIENTO**; destaca en rojo la prioridad `Urgente`. |
| Postcondición | 1. El ítem está registrado con `origen`=`Manual` y es único por medicamento (DEC-020).<br>2. **REA-TBL-LISTA-REABASTECIMIENTO** muestra el ítem; `Urgente` se destaca en rojo.<br>3. La fecha de inclusión y la cantidad sugerida son visibles sin permitir su edición; la segunda no se persiste.<br>4. El ítem queda disponible para cotizaciones (EDU-0017). |
| Código de artefactos asociados | ART-MKP-REA-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | La incorporación manual complementa, sin sustituir, la generación quincenal automática de RNF-0010, condición 2. **Versión 03.00 (issue #110, DEC-042 C1-C4):** se utiliza una sola pantalla **ART-MKP-REA-0001**, se documentan fecha, origen y cantidad sugerida calculada sin persistencia según **PEN-033**, y se conserva la prioridad `Normal`/`Urgente`. El botón visual «Generar Lista» no crea una quinta operación manual; el alcance permanece provisional (PEN-033).<br>**Versión 04.00 (28/11/2026, subsanación PR #201):** se retiran los contadores de resumen sin respaldo (DEC-042, C3) y se explicitan IInventario para datos del medicamento y VW_STOCK_VENDIBLE para stock (DEC-055/056).<br>**Versión 05.00:** (issue #310, DEC-141) la generación automática pone prioridad 'Urgente' al medicamento sin stock vendible y sube a 'Urgente' al que ya figura en la lista y se agota, también si se agregó a mano; nunca baja una prioridad ni cambia el origen. En la incorporación manual la dueña sigue eligiendo la prioridad. |

| Código ilación | ILA-0046 |
| --- | --- |
| Nombre | Consulta de la lista de reabastecimiento |
| Versión | 03.00 |
| Fecha | 28/11/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Entrevista 3 |
| Experto | Ninguno |
| Código educción | EDU-0016 |
| Código especificación | ESP-0046 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada y la conexión funciona.<br>2. El usuario tiene sesión activa con rol `Administrador`.<br>3. Se carga la pantalla única **ART-MKP-REA-0001**. |
| Procedimiento | 1. La dueña entra al módulo de reabastecimiento en **ART-MKP-REA-0001**.<br>2. Opcionalmente escribe un nombre o parte del nombre en **REA-SRH-PRODUCTO**, selecciona una prioridad en **REA-CMB-FILTRO-PRIORIDAD** y/o un origen en **REA-CMB-FILTRO-ORIGEN** (sin filtros muestra todo).<br>3. Presiona **REA-BTN-LEER-ITEM**.<br>4. El sistema consulta su tabla **DB_FARMASIL.TBL_LISTA_REABASTECIMIENTO**; obtiene nombre, estado y `stock_minimo` mediante **IInventario.ObtenerMedicamento(idProducto)** y el stock vendible mediante la vista autorizada **VW_STOCK_VENDIBLE** (DEC-055/056), tomando 0 si no hay fila. REA no consulta directamente **TBL_PRODUCTOS**.<br>5. Filtra por coincidencia parcial del nombre, prioridad y origen según los valores seleccionados; ordena primero `Urgente` y después el resto.<br>6. Calcula para cada fila `cantidad_sugerida = MAX(stock_minimo − stock vendible, 0)`, de solo lectura, sin añadir columnas persistidas.<br>7. Carga **REA-TBL-LISTA-REABASTECIMIENTO** con (producto, stock vendible, stock mínimo, cantidad sugerida, prioridad, origen, fecha de inclusión) y destaca en rojo los `Urgente`.<br>8. No muestra indicadores de resumen sin respaldo de alcance (DEC-042, C3), incluido `Pendientes de cotizar` (DEC-052). |
| Postcondición | 1. La consulta muestra filas coherentes con los filtros y el orden requerido.<br>2. Los datos calculados de stock y cantidad sugerida se presentan solo para consulta.<br>3. **DB_FARMASIL.TBL_LISTA_REABASTECIMIENTO** permanece sin modificación. |
| Código de artefactos asociados | ART-MKP-REA-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | La consulta mantiene los filtros existentes por prioridad y origen e incorpora la búsqueda opcional por producto aceptada por C3 de DEC-042 (DEC-061). **Versión 02.00 (issue #110):** se usa solo **ART-MKP-REA-0001**, se distinguen componentes de consulta y ficha (C2), se leen stock vendible/stock mínimo sin cambiar el esquema (DEC-040/056), y la cantidad sugerida es informativa, no persistida (PEN-033). Se retira de REA «Pendientes de cotizar» (DEC-052); los otros indicadores de resumen se excluyen por C3 de DEC-042.<br>**Versión 03.00 (28/11/2026, subsanación PR #201):** se retiran los contadores de resumen sin respaldo (DEC-042, C3) y se explicitan IInventario para datos del medicamento y VW_STOCK_VENDIBLE para stock (DEC-055/056). |

| Código ilación | ILA-0047 |
| --- | --- |
| Nombre | Actualización de ítem de la lista de reabastecimiento |
| Versión | 03.00 |
| Fecha | 28/11/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Entrevista 3 |
| Experto | Ninguno |
| Código educción | EDU-0016 |
| Código especificación | ESP-0047 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada y la conexión funciona.<br>2. El usuario tiene sesión activa con rol `Administrador`.<br>3. Hay ítems en **DB_FARMASIL.TBL_LISTA_REABASTECIMIENTO**.<br>4. Se muestra **ART-MKP-REA-0001** en modo de consulta/ficha. |
| Procedimiento | 1. La dueña selecciona un ítem en **REA-TBL-LISTA-REABASTECIMIENTO** de **ART-MKP-REA-0001**.<br>2. Pulsa **REA-BTN-ACTUALIZAR-ITEM** para entrar en modo edición.<br>3. El sistema carga la ficha en la misma pantalla; muestra **REA-CMB-PRODUCTO**, **REA-LBL-ORIGEN** y **REA-LBL-FECHA-INCLUSION** como solo lectura, y **REA-NUM-CANTIDAD-SUGERIDA** como cantidad calculada `MAX(stock_minimo − stock vendible, 0)`, también de solo lectura; el mínimo se obtiene por **IInventario** y el stock vendible por **VW_STOCK_VENDIBLE** (DEC-055/056).<br>4. La dueña solo modifica **REA-CMB-PRIORIDAD** (`Normal` o `Urgente`).<br>5. Confirma con **REA-BTN-CONFIRMAR-ACTUALIZACION** («Guardar cambios»).<br>6. El sistema valida la prioridad y actualiza únicamente `prioridad` del ítem en **DB_FARMASIL.TBL_LISTA_REABASTECIMIENTO**.<br>7. Refresca la tabla sin guardar cantidad sugerida. |
| Postcondición | 1. Se actualiza solo la prioridad del ítem.<br>2. `id_producto`, `origen` y `fecha_inclusion` permanecen sin cambios.<br>3. La cantidad sugerida sigue siendo calculada, de solo lectura y sin persistencia.<br>4. La tabla refleja la prioridad actualizada. |
| Código de artefactos asociados | ART-MKP-REA-0001 |
| Importancia | Media |
| Estado | Concluido |
| Comentario | Se preserva la identidad del ítem y su origen. **Versión 02.00 (issue #110, DEC-042 C1/C4 y DEC-046):** actualización en dos pasos en la pantalla única **ART-MKP-REA-0001**. Solo cambia prioridad, no producto, origen, fecha ni cantidad sugerida (PEN-033).<br>**Versión 03.00 (28/11/2026, subsanación PR #201):** se retiran los contadores de resumen sin respaldo (DEC-042, C3) y se explicitan IInventario para datos del medicamento y VW_STOCK_VENDIBLE para stock (DEC-055/056). |

| Código ilación | ILA-0048 |
| --- | --- |
| Nombre | Eliminación de ítem de la lista de reabastecimiento |
| Versión | 03.00 |
| Fecha | 28/11/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Entrevista 3 |
| Experto | Ninguno |
| Código educción | EDU-0016 |
| Código especificación | ESP-0048 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada y la conexión funciona.<br>2. El usuario tiene sesión activa con rol `Administrador`.<br>3. Hay al menos un ítem en **DB_FARMASIL.TBL_LISTA_REABASTECIMIENTO**.<br>4. Está cargado **ART-MKP-REA-0001**. |
| Procedimiento | 1. La dueña selecciona el ítem en **REA-TBL-LISTA-REABASTECIMIENTO** de **ART-MKP-REA-0001** y pulsa **REA-BTN-ELIMINAR-ITEM**.<br>2. El sistema abre **REA-MDL-CONFIRMAR-ELIMINACION** (sobre la misma pantalla) y muestra en **REA-TXT-MSJ**: «¿Está seguro de quitar este ítem de la lista de reabastecimiento?».<br>3. Si pulsa **REA-BTN-CONFIRMAR-NO**, se cierra el modal sin cambios.<br>4. Si pulsa **REA-BTN-CONFIRMAR-SI**, se elimina físicamente de **DB_FARMASIL.TBL_LISTA_REABASTECIMIENTO** solo el ítem seleccionado.<br>5. El sistema actualiza **REA-TBL-LISTA-REABASTECIMIENTO**. |
| Postcondición | 1. El ítem seleccionado deja de existir y de mostrarse en la lista cuando se confirma.<br>2. El resto de ítems y las cotizaciones históricas del medicamento permanecen inalterados.<br>3. La restricción de unicidad por producto (DEC-020) permite incorporar de nuevo el medicamento después de la eliminación.<br>4. Cancelar no modifica la base de datos. |
| Código de artefactos asociados | ART-MKP-REA-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | La baja sigue siendo física porque las cotizaciones no dependen del identificador del ítem. **Versión 02.00 (issue #110, DEC-042 C1/C4; DEC-047):** el modal se integra en **ART-MKP-REA-0001** sin citar pantallas inexistentes 0002–0004. La eliminación permite reingreso posterior del mismo producto conforme a DEC-020.<br>**Versión 03.00 (28/11/2026, subsanación PR #201):** se conserva la baja con confirmación y cancelación, sin actualización de contadores fuera de alcance. |

---

# Módulo 13 — Gestión de comparación de precios de proveedores (EDU-0017)

| Código ilación | ILA-0049 |
| --- | --- |
| Nombre | Registro de cotización de proveedor |
| Versión | 02.00 |
| Fecha | 29/11/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Entrevista 3 |
| Experto | Ninguno |
| Código educción | EDU-0017 |
| Código especificación | ESP-0049 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_PROVEEDORES** tiene al menos un proveedor con `estado` = 'Activo'.<br>5. La tabla **DB_FARMASIL.TBL_PRODUCTOS** tiene entradas válidas.<br>6. Se carga el mockup **ART-MKP-COT-0001**. |
| Procedimiento | 1. La dueña accede al módulo de comparación de precios de proveedores.<br>2. La dueña selecciona el medicamento a cotizar en **COT-CMB-PRODUCTO**.<br>3. La dueña selecciona el proveedor que ofreció el precio en **COT-CMB-PROVEEDOR**.<br>4. La dueña ingresa el precio cotizado en **COT-NUM-PRECIO-COTIZADO**.<br>5. La dueña registra la fecha en que obtuvo la cotización en **COT-FEC-FECHA-COTIZACION**.<br>6. La dueña registra, de ser el caso, condiciones de promoción o descuento en **COT-TXA-PROMOCION**, campo opcional.<br>7. La dueña presiona **COT-BTN-CREAR-COTIZACION**.<br>8. El sistema valida que el precio cotizado sea un valor decimal no negativo y que la fecha no sea posterior a la fecha actual.<br>9. El sistema registra la cotización en **DB_FARMASIL.TBL_COTIZACIONES_PROVEEDOR**, asociada al usuario de la sesión activa.<br>10. El sistema actualiza el historial **COT-TBL-COTIZACIONES** y la matriz comparativa **COT-TBL-COMPARATIVA-PRECIOS**. |
| Postcondición | 1. La cotización queda almacenada en **DB_FARMASIL.TBL_COTIZACIONES_PROVEEDOR** como una fila nueva, sin sobrescribir cotizaciones anteriores del mismo medicamento y proveedor.<br>2. La cotización aparece en **COT-TBL-COTIZACIONES**.<br>3. La cotización queda disponible para la comparación según ILA-0050, como la cotización vigente de ese proveedor para ese medicamento (la de fecha más reciente). |
| Código de artefactos asociados | ART-MKP-COT-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Derivada de la Entrevista 3, donde la dueña confirmó que la obtención de precios es manual (por teléfono, visita presencial o catálogo en PDF/CSV) y que desea conservar el historial completo de cotizaciones, no solo el precio vigente. Cada registro es una fila nueva; nunca se sobrescribe una cotización anterior.<br>**Versión 02.00 (29/11/2026, issue #106, DEC-042/DEC-091):** se integra en la pantalla única **ART-MKP-COT-0001**; se conserva **COT-NUM-PRECIO-COTIZADO** frente al rótulo visual «Precio Ofrecido (S/)» y **COT-TXA-PROMOCION** como campo opcional de la ficha (C4); «Tiempo de Entrega (días)» queda fuera de alcance (C3, PEN-034). Operación exclusiva del Administrador (DEC-075). Pasa a Concluido. |

| Código ilación | ILA-0050 |
| --- | --- |
| Nombre | Consulta comparativa de precios y exportación por proveedor |
| Versión | 05.00 |
| Fecha | 23/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Entrevista 3 |
| Experto | Ninguno |
| Código educción | EDU-0017 |
| Código especificación | ESP-0050 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_COTIZACIONES_PROVEEDOR** tiene entradas válidas.<br>5. Se carga el mockup **ART-MKP-COT-0001**. |
| Procedimiento | 1. La dueña accede al módulo de comparación de precios de proveedores en **ART-MKP-COT-0001**.<br>2. La dueña selecciona opcionalmente el medicamento en **COT-CMB-FILTRO-PRODUCTO** o escribe un criterio textual en **COT-SRH-PRODUCTO**, o deja ambos vacíos para consultar todos.<br>3. La dueña presiona **COT-BTN-LEER-COTIZACION**. La comparativa, su exportación y la ficha están en la pestaña **COT-PNL-COMPARATIVA**; el historial, en **COT-PNL-COTIZACIONES-REGISTRADAS** (DEC-122).<br>4. El sistema consulta **DB_FARMASIL.TBL_COTIZACIONES_PROVEEDOR** (resolviendo los datos del medicamento y proveedor por `IInventario` e `IProveedores`), carga el historial en **COT-TBL-COTIZACIONES** y, por cada combinación de medicamento y proveedor, resuelve la cotización vigente como la de `fecha_cotizacion` más reciente; si hay dos del mismo día, la de mayor `id_cotizacion` (DEC-039).<br>5. El sistema muestra la comparativa en **COT-TBL-COMPARATIVA-PRECIOS**, con una columna por proveedor 'Activo' (`IProveedores`, DEC-121) y su precio vigente, destacando el precio más bajo de cada fila (incluida la columna visual «Mejor Precio»).<br>6. La dueña selecciona de forma efímera, para cada medicamento de la comparativa, el proveedor al que decide comprarle mediante **COT-CMB-PROVEEDOR-SELECCIONADO**.<br>7. La dueña selecciona en **COT-CMB-PROVEEDOR-EXPORTAR** un proveedor activo o «Todos»; al abrir no hay ninguno elegido.<br>8. La dueña presiona **COT-BTN-EXPORTAR-PROVEEDOR** (CSV) o **COT-BTN-EXPORTAR-PDF** (PDF).<br>9. El sistema genera el archivo (sin persistencia) con los ítems de reabastecimiento (`IReabastecimiento.ListaReabastecimiento()`, cuya `CantidadSugerida` calcula REA según PEN-033) con proveedor elegido: medicamento, cantidad sugerida, precio cotizado y proveedor elegido (DEC-142). Con «Todos», el PDF agrupa por proveedor y avisa que es de uso interno, y el CSV agrega Proveedor como primera columna.<br>10. El sistema guarda el archivo en Documentos/FarmasilApp/CSV o Documentos/FarmasilApp/PDF para enviarlo o imprimirlo. |
| Postcondición | 1. La comparativa se muestra en **COT-TBL-COMPARATIVA-PRECIOS** con el precio vigente de cada proveedor y el historial en **COT-TBL-COTIZACIONES**.<br>2. El archivo generado contiene únicamente los medicamentos y cantidades del proveedor seleccionado, o de los proveedores activos si se eligió «Todos».<br>3. Ningún dato se modifica en **DB_FARMASIL**: ni la comparación, ni la selección por fila ni la exportación persisten registro alguno. |
| Código de artefactos asociados | ART-MKP-COT-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Reúne dos capacidades que la dueña describió en la Entrevista 3 como parte de un mismo flujo: comparar el precio de cada proveedor lado a lado, y luego generar un archivo por proveedor para pedirle (o confirmarle) únicamente esos productos. La exportación es efímera y sin historial, por decisión confirmada con la dueña: no genera ninguna fila en la base de datos, a diferencia de EDU-0010, cuyos reportes sí se indexan en **TBL_REPORTES_VENTAS**.<br>**Versión 02.00:** alinea la ilación con ESP-0050 v02.00 (AUD-claude-022, AUD-gpt-013; DEC-039, PEN-023).<br>**Versión 03.00 (29/11/2026, issue #106, DEC-042/DEC-091):** se consolida en **ART-MKP-COT-0001** retirando `ART-MKP-COT-0002` (C1); se separa **COT-SRH-PRODUCTO** / **COT-CMB-FILTRO-PRODUCTO** de **COT-BTN-LEER-COTIZACION** (C2); se unifican **COT-TBL-COMPARATIVA-PRECIOS**, **COT-CMB-PROVEEDOR-SELECCIONADO**, **COT-CMB-PROVEEDOR-EXPORTAR**, **COT-BTN-EXPORTAR-PROVEEDOR** y el historial **COT-TBL-COTIZACIONES** (C4). La columna visual «Mejor Precio» destaca el mínimo sin automatizar la elección de compra. La exportación respeta PEN-033 (cantidad sugerida calculada sin columna persistida en REA). Permanece Pendiente únicamente por PEN-002.<br>**Versión 04.00 (18/12/2026, issue #117, DEC-121):** la comparativa, el mejor precio, la selección por fila y la exportación usan solo proveedores 'Activo'; el historial conserva todas las cotizaciones. Sigue Pendiente por PEN-002.<br>**Versión 05.00 (23/12/2026, issue #311, DEC-142):** se agrega el PDF, la opción «Todos» y **COT-BTN-EXPORTAR-PDF**; PEN-002 queda cerrado y pasa a Concluido. |

| Código ilación | ILA-0051 |
| --- | --- |
| Nombre | Actualización de cotización |
| Versión | 03.00 |
| Fecha | 18/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Entrevista 3 |
| Experto | Ninguno |
| Código educción | EDU-0017 |
| Código especificación | ESP-0051 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_COTIZACIONES_PROVEEDOR** tiene entradas válidas.<br>5. Se carga el mockup **ART-MKP-COT-0001**. |
| Procedimiento | 1. La dueña selecciona una cotización en el historial **COT-TBL-COTIZACIONES**, en la pestaña **COT-PNL-COTIZACIONES-REGISTRADAS**.<br>2. La dueña presiona **COT-BTN-ACTUALIZAR-COTIZACION**.<br>3. El sistema carga la cotización en la ficha de la pestaña **COT-PNL-COMPARATIVA**, abre esa pestaña y habilita la edición.<br>4. La dueña corrige el precio en **COT-NUM-PRECIO-COTIZADO**, la fecha en **COT-FEC-FECHA-COTIZACION** o la nota en **COT-TXA-PROMOCION**. El medicamento (**COT-CMB-PRODUCTO**) y el proveedor (**COT-CMB-PROVEEDOR**), mostrados en modo de solo lectura, no se modifican.<br>5. La dueña presiona **COT-BTN-CONFIRMAR-ACTUALIZACION** («Guardar cambios»).<br>6. El sistema valida la información con los mismos criterios de la creación.<br>7. El sistema actualiza el registro en **DB_FARMASIL.TBL_COTIZACIONES_PROVEEDOR**.<br>8. El sistema actualiza **COT-TBL-COTIZACIONES** y **COT-TBL-COMPARATIVA-PRECIOS**. |
| Postcondición | 1. La cotización queda actualizada en **DB_FARMASIL.TBL_COTIZACIONES_PROVEEDOR**.<br>2. El medicamento y el proveedor permanecen inalterados.<br>3. Los cambios se reflejan en **COT-TBL-COTIZACIONES** y **COT-TBL-COMPARATIVA-PRECIOS**. |
| Código de artefactos asociados | ART-MKP-COT-0001 |
| Importancia | Media |
| Estado | Concluido |
| Comentario | Corrige un error de digitación en una cotización ya registrada; no sustituye al registro de una cotización nueva, que siempre se hace mediante ILA-0049 para preservar el historial. El medicamento y el proveedor se declaran de solo lectura por el mismo criterio que en el resto del catálogo.<br>**Versión 02.00 (29/11/2026, issue #106, DEC-042/DEC-091):** se consolida en **ART-MKP-COT-0001** retirando `ART-MKP-COT-0003` (C1); conserva la confirmación explícita en dos pasos con **COT-BTN-CONFIRMAR-ACTUALIZACION** (DEC-046), **COT-TXA-PROMOCION**, la selección desde **COT-TBL-COTIZACIONES** y el modo solo lectura de medicamento y proveedor (C4). Operación exclusiva del Administrador (DEC-075). Pasa a Concluido.<br>**Versión 03.00 (18/12/2026, issue #117, DEC-122):** la cotización se elige en la pestaña del historial y se corrige en la ficha de «Comparativa». |

| Código ilación | ILA-0052 |
| --- | --- |
| Nombre | Eliminación de cotización |
| Versión | 02.00 |
| Fecha | 29/11/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Entrevista 3 |
| Experto | Ninguno |
| Código educción | EDU-0017 |
| Código especificación | ESP-0052 |
| Precondición | 1. La base de datos **DB_FARMASIL** está creada.<br>2. El usuario tiene una sesión activa con rol 'Administrador'.<br>3. Se valida la conexión con la base de datos **DB_FARMASIL**.<br>4. La tabla **DB_FARMASIL.TBL_COTIZACIONES_PROVEEDOR** tiene entradas válidas.<br>5. Se carga el mockup **ART-MKP-COT-0001**. |
| Procedimiento | 1. La dueña selecciona una cotización en el historial **COT-TBL-COTIZACIONES**.<br>2. La dueña presiona **COT-BTN-ELIMINAR-COTIZACION**.<br>3. El sistema muestra el modal **COT-MDL-CONFIRMAR-ELIMINACION** sobre **ART-MKP-COT-0001** con el mensaje **COT-TXT-MSJ**: "¿Está seguro de eliminar esta cotización? Se perderá del historial de precios de este proveedor."<br>4. Si la dueña presiona **COT-BTN-CONFIRMAR-SI**, el sistema elimina el registro de **DB_FARMASIL.TBL_COTIZACIONES_PROVEEDOR**.<br>5. Si la dueña presiona **COT-BTN-CONFIRMAR-NO**, el sistema cierra el modal sin realizar cambios.<br>6. El sistema actualiza **COT-TBL-COTIZACIONES** y **COT-TBL-COMPARATIVA-PRECIOS**. |
| Postcondición | 1. La cotización queda eliminada de **DB_FARMASIL.TBL_COTIZACIONES_PROVEEDOR**.<br>2. La cotización deja de mostrarse en **COT-TBL-COTIZACIONES**.<br>3. Si era la cotización vigente de ese proveedor, la comparativa en **COT-TBL-COMPARATIVA-PRECIOS** pasa a mostrar la cotización inmediatamente anterior del mismo proveedor, si existe. |
| Código de artefactos asociados | ART-MKP-COT-0001 |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | La eliminación es física porque una cotización incorrecta (por ejemplo, cargada para el proveedor equivocado) no debe conservarse como historial legítimo. Se distingue de ILA-0051 en que aquí el registro entero es erróneo, no solo uno de sus campos.<br>**Versión 02.00 (29/11/2026, issue #106, DEC-042/DEC-091):** el modal de confirmación se integra en la pantalla única **ART-MKP-COT-0001** retirando `ART-MKP-COT-0004` (C1) y conserva el texto exacto de **ESP-0052** (C4). Operación exclusiva del Administrador (DEC-075). Pasa a Concluido. |




> **Versión corregida y consolidada (05/09/2026).** Las 32 ilaciones fueron revisadas contra el Diccionario de Datos v2.00, el documento de Cambios al Modelo ER, las educciones v04.00 y las especificaciones de los módulos 1-8. Resumen de las correcciones aplicadas:
>
> **1. Nomenclatura de base de datos.** Las ilaciones invocaban tablas que no existen en el Diccionario de Datos: `INV_TBL_PRODUCTOS`, `VEN_TBL_REGISTRO_VENTAS`, `PAG_TBL_METODOS_PAGO`, `DOC_TBL_COMPROBANTES`, `DEV_TBL_ORDENES_DEVOLUCION` y `ALR_TBL_ALERTAS_RESTRICCION_VENTA`. El prefijo de módulo pertenece a los componentes de interfaz, no al esquema. Todas fueron reemplazadas por su nombre real (`TBL_PRODUCTOS`, `TBL_REGISTRO_VENTAS`, `TBL_METODOS_PAGO`, `TBL_COMPROBANTES_TRIBUTARIOS`, `TBL_ORDENES_DEVOLUCION`, `TBL_RESTRICCIONES_VENTA`). También se corrigió `BD_FARMASIL` por `DB_FARMASIL` y las referencias con guion bajo en vez de punto (`DB_FARMASIL_TBL_...`).
>
> **2. Códigos malformados.** `ILA_0011`, `ILA_0012`, `ILA_0025`, `ILA_0026`, `ILA_0027` y `ILA_0028` usaban guion bajo. `EDU-00011` (cinco dígitos) aparecía en ILA-0026, ILA-0027 e ILA-0028. Corregidos.
>
> **3. Venta de varios productos en una sola transacción.** Las ilaciones del módulo 1 modelaban la venta de un único producto por transacción e ignoraban por completo `TBL_DETALLE_VENTAS`, que ya existe en el modelo justamente para eso. Se reescribieron ILA-0001 a ILA-0004 para operar sobre la cabecera y su detalle. **No requiere cambio en la base de datos**: el modelo ya lo soporta, era la ilación la que estaba por detrás del modelo.
>
> **4. Descuento de stock.** Ninguna ilación descontaba `stock_actual` al vender ni lo restituía al anular o devolver. El sistema podía vender indefinidamente sin afectar el inventario. Corregido en ILA-0001, ILA-0003, ILA-0004 y ILA-0025.
>
> **5. Bajas físicas que rompen la integridad referencial.** Eliminar un producto, un método de pago, una venta o un comprobante de forma física rompe las claves foráneas del histórico y, en el caso de los comprobantes, es inadmisible tributariamente. Se convirtieron en bajas lógicas usando los campos de estado que el propio diccionario ya define, salvo en los casos donde la eliminación física es legítima.
>
> **6. Precondiciones incoherentes.** Varias operaciones de creación exigían que la tabla destino ya tuviera entradas válidas, lo que hace imposible el primer registro (ILA-0009 es el caso más claro). Se reemplazaron por las precondiciones que la operación realmente necesita.
>
> **7. Consistencia de artefactos.** ILA-0004 cargaba `ART-MKP-VEN-0003` en el procedimiento mientras declaraba `ART-MKP-VEN-0004` en artefactos asociados; ILA-0025 cargaba un mockup del módulo de ventas y declaraba sus artefactos como "Pendiente"; ILA-0028 declaraba `ART-MKP-DEV-0003` para una eliminación que carga `ART-MKP-DEV-0004`; `ART-MKP-DOC--0001` tenía doble guion.
>
> **8. Normalización formal.** Se unificó el marcado (12 de las 32 tablas venían con la primera columna en negrita), se corrigieron los estados `conluido` y `Concluida`, la fecha inválida `2106//26`, la numeración perdida de los pasos en ILA-0003 y ILA-0019, el nombre de componente `DOC-TLB-COMPROBANTES`, y se unificaron los identificadores de interfaz del módulo 8, que usaban el prefijo `ALR_` mientras las especificaciones ya usaban `RES-`.
>
> **Ampliación del 05/09/2026.** Se incorporaron los módulos 9 y 10 con ocho ilaciones nuevas (ILA-0033 a ILA-0040), derivadas de las educciones EDU-0013 (Gestión de usuarios) y EDU-0014 (Gestión de proveedores). Ambas tablas ya existían en el Diccionario de Datos y eran referenciadas por otros módulos, pero ninguna ilación las alimentaba: ILA-0025 exigía proveedores válidos como precondición sin que existiera procedimiento alguno para crearlos.
> El inicio y cierre de sesión no se descomponen en ilaciones por estar cubiertos como requisito de seguridad en RNF-0006.
> Con EDU-0010 ampliada, ILA-0023 e ILA-0024 dejan de contradecir a su educción padre y pasan a estado Concluido.
>
> **Actualización del 05/09/2026 (nomenclatura y modelo).** Se aplicaron los cambios de la Guía de Estilo de Nomenclatura v03.00: prefijo **USR** para usuarios y **PRV** para proveedores, tipo **FEC** para todos los campos de fecha, y la unificación de los nombres de las cuatro fases del CRUD (CREAR, LEER, ACTUALIZAR, ELIMINAR más CONFIRMAR-SI / CONFIRMAR-NO). Se corrigió además **DEV-CMB-ESTADO-PRODUCTO**, que capturaba el motivo de la devolución y no el estado del producto.
> Los cuatro cambios de base de datos del Anexo A quedaron aplicados en el Diccionario de Datos v03.00.
>
> **Revisión de tipos de dato del 05/09/2026.** Se verificó cada componente contra el tipo del campo que captura en el Diccionario de Datos v03.00 y contra los controles disponibles en WPF según RNF-0008. Correcciones aplicadas: los importes y cantidades pasan al prefijo **NUM**; `es_lote_defectuoso`, que es un valor lógico, pasa de ComboBox a **CHK**; `alerta_digemid`, que es un código de texto libre, pasa de ComboBox a **TXT**; el producto de una alerta pasa de texto libre a **CMB**, porque la ilación necesita el identificador del producto para bloquearlo; los valores autogenerados o calculados pasan a **LBL**; la contraseña pasa a **PWD**, que corresponde al PasswordBox de WPF. Se detectó además que ILA-0025 nunca capturaba `cantidad_devolver` ni `comentario`, ambos campos declarados en el diccionario, uno de ellos NOT NULL.
>
> **Ampliación del 05/09/2026 (lotes).** Tras la decisión del equipo de incorporar `TBL_LOTES` al modelo, se agregó el módulo 11 con ILA-0041 a ILA-0044 y se ajustaron las dieciséis ilaciones de los módulos 1, 2, 4 y 7. Los cambios de fondo: la venta descuenta de una remesa concreta según el criterio FEFO y registra su `id_lote` en el detalle, lo que hace posible el rastreo sanitario; el bloqueo por vencimiento pasa del medicamento a la remesa, de modo que una remesa vencida ya no impide vender las sanas del mismo estante; la devolución identifica la remesa que el proveedor exige; y el módulo de inventario queda reducido a los datos de catálogo del medicamento.
>
> **Ampliación del 02/10/2026 (reabastecimiento y comparación de precios).** Se agregaron los módulos 12 y 13 con ILA-0045 a ILA-0052, derivados de la Entrevista 3. Se corrigieron ILA-0025 (el proveedor se valida contra la remesa y no contra el producto) y, por la captura de `stock_minimo` y `TBL_LOTES.id_proveedor`, se ampliaron ILA-0005, ILA-0007, ILA-0041 e ILA-0043. Los cambios de base de datos quedaron aplicados en el Diccionario de Datos v05.00.

> **Criterio de estado:** se mantiene `Concluido` cuando la corrección fue formal o de coherencia interna. Se marca `Pendiente` cuando el cambio exige una decisión externa a la ilación: un componente de mockup nuevo, un ajuste al diccionario de datos o una ampliación de la educción. El Anexo al final del documento lista esos pendientes.

> **Corrección del 08/11/2026 (auditorías de la base de datos, issue #63).** Se alinearon con las especificaciones ajustadas las ilaciones ILA-0001 a ILA-0004, ILA-0006, ILA-0009, ILA-0011, ILA-0013, ILA-0015, ILA-0016, ILA-0021, ILA-0023, ILA-0025, ILA-0027, ILA-0041, ILA-0043, ILA-0044 y ILA-0050. No se modificó ninguna educción.

> **Adecuación del 11/11/2026 (issue #72, INV y LOT).** Se aplican los criterios C1–C4 de DEC-042 a las ilaciones de Inventario y Lotes. Todas las operaciones se integran en `ART-MKP-INV-0001` y `ART-MKP-LOT-0001`; los filtros de consulta reciben identificadores propios; el filtro de categoría de Inventario usa provisionalmente `accion_terapeutica` (PEN-010); el visor 3D queda fuera de alcance (PEN-027); ILA-0006 obtiene el stock físico mediante `VW_STOCK_FISICO`; ILA-0007 adopta `INV-BTN-CONFIRMAR-ACTUALIZACION` (DEC-046); y el medicamento asociado a una remesa permanece en solo lectura durante la actualización. Se eliminan del Anexo B los pendientes de INV y LOT resueltos por estos criterios.

> **Adecuación del 24/11/2026 (issue #96, DEV).** Se aplican los criterios C1–C4 de DEC-042 a las ilaciones de Devoluciones a proveedores. Todas las operaciones se integran en la pantalla única `ART-MKP-DEV-0001` (ILA-0025 a ILA-0028); se separan los identificadores de búsqueda (`DEV-CMB-FILTRO-PROVEEDOR`, `DEV-SRH-ORDEN`) de los de captura (`DEV-CMB-PROVEEDOR`); se incorporan las vistas `DEV-PNL-ORDENES` y `DEV-CRD-ORDEN`; se adoptan `DEV-BTN-AGREGAR-LINEA` y `DEV-BTN-QUITAR-LINEA` para el detalle de la orden; `DEV-CMB-ESTADO-ORDEN` para la selección del estado; `DEV-BTN-CONFIRMAR-ACTUALIZACION` («Guardar cambios», DEC-046); y el modal de baja lógica `DEV-MDL-CONFIRMAR-ELIMINACION` con `DEV-TXT-MSJ`. ILA-0025 e ILA-0027 pasan a Concluido al resolverse los componentes del Anexo B.

> **Adecuación del 29/11/2026 (issue #106, COT).** Se aplican los criterios C1–C4 de DEC-042 a las ilaciones de Comparación de precios de proveedores (ILA-0049 a ILA-0052). Todas las operaciones se integran en la pantalla única `ART-MKP-COT-0001` (retirando `0002` a `0004`); se separan `COT-SRH-PRODUCTO` y `COT-CMB-FILTRO-PRODUCTO` de `COT-BTN-LEER-COTIZACION`; se conservan `COT-NUM-PRECIO-COTIZADO`, `COT-TXA-PROMOCION`, `COT-TBL-COTIZACIONES`, `COT-TBL-COMPARATIVA-PRECIOS`, `COT-CMB-PROVEEDOR-SELECCIONADO`, `COT-CMB-PROVEEDOR-EXPORTAR`, `COT-BTN-EXPORTAR-PROVEEDOR`, `COT-BTN-CONFIRMAR-ACTUALIZACION` y el modal `COT-MDL-CONFIRMAR-ELIMINACION` con `COT-TXT-MSJ`. «Tiempo de Entrega (días)» queda fuera de alcance (`PEN-034`). ILA-0049, ILA-0051 e ILA-0052 pasan a Concluido; ILA-0050 permanece Pendiente únicamente por `PEN-002`.

> **Notas de venta (23/12/2026, issue #317).** El módulo 3 pasa de registrar comprobantes a generar notas de venta sin validez tributaria (DEC-139). ILA-0011 queda en estado «Retirada»: son 52 ilaciones, una de ellas retirada, y su código no se reutiliza.

> **Acciones terapéuticas (23/12/2026, issue #315).** Un medicamento tiene una o más acciones terapéuticas, que se administran en una pestaña de Inventario (DEC-136). Se agregan ILA-0053 a ILA-0056 en el módulo 2: son 56 ilaciones, una de ellas retirada.

> **Permisos, baja e historial de remesas (24/12/2026, issue #316).** El Técnico registra y actualiza remesas; la baja exige motivo y no borra la fila; cada cambio de stock deja un movimiento, y las alertas se cierran en lugar de borrarse (DEC-138). Se agrega ILA-0057 en el módulo 11: son 57 ilaciones, una de ellas retirada.

## Convenciones aplicadas

- Componentes de interfaz: guion y prefijo de módulo (`VEN-BTN-CREAR-VENTA`). Prefijos vigentes: `VEN`, `INV`, `DOC`, `ALV`, `PAG`, `REP`, `DEV`, `RES`, `USR`, `PRV`, `LOT`, `REA`, `COT`.
- Tablas y campos de base de datos: guion bajo, siempre con el punto entre base de datos y tabla (`DB_FARMASIL.TBL_PRODUCTOS`).
- Versión `DD.DD`, fecha `dd/mm/aaaa`, ningún campo vacío (`Ninguno` cuando no aplica).
- Cada educción se descompone en cuatro ilaciones que representan las fases del CRUD: Crear, Leer, Actualizar y Eliminar.

---
