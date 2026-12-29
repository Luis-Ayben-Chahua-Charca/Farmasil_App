# Manual de usuario de :RE umed

| Artefacto | Manual de usuario |
| --- | --- |
| Versión | 05.00 |
| Fecha | 29/12/2026 |
| Responsable | R4 — Pruebas exploratorias y documentación de usuario |

## Historial de versiones

| Versión | Fecha | Cambio |
| --- | --- | --- |
| 01.00 | 25/11/2026 | Primera versión (issue #93): índice por módulo, inicio de sesión, ventana principal, Usuarios y Métodos de pago. El borrador estaba en la guía exploratoria (versión 02.00). |
| 01.01 | 02/12/2026 | Issue #93: el menú pasa a diez módulos y se describe el aviso de vencimientos. |
| 02.00 | 05/12/2026 | Issue #103: capítulos del núcleo de Ventas (sin el registro de la venta, pendiente del #99), Inventario, Proveedores y Lotes. |
| 02.01 | 06/12/2026 | Issue #216: al iniciar sesión se abre Ventas (DEC-102) y, tras un intento rechazado, el cursor vuelve a la contraseña (HAL-003). |
| 02.02 | 23/12/2026 | Issue #317: el módulo de comprobantes se llama Notas de venta (DEC-139). |
| 02.03 | 23/12/2026 | Issue #313: tipo, marca y código de barras en Lotes, Inventario y Ventas (DEC-137). |
| 02.04 | 23/12/2026 | Issue #314: precios, presentaciones y costo en Lotes, venta por unidad, blíster o caja, e Inventario sin precio (DEC-135). |
| 02.05 | 23/12/2026 | Issue #315: varias acciones terapéuticas por medicamento y pestaña para administrarlas (DEC-136). La consulta de Inventario deja de mencionar las tarjetas, que se quitaron con DEC-096. |
| 02.06 | 24/12/2026 | Issue #316: el técnico registra y actualiza remesas, la baja pide un motivo y Lotes tiene la pestaña «Historial» (DEC-138). La consulta de Lotes deja de mencionar las tarjetas (DEC-096). |
| 02.07 | 24/12/2026 | Issue #318: Lotes muestra la ganancia por unidad y la etiqueta «Mayor ganancia» (DEC-144). |
| 03.00 | 24/12/2026 | Issue #123: capítulos de Notas de venta, Alertas de vencimiento, Reportes, Devoluciones, Restricciones, Reabastecimiento y Cotizaciones, y el registro, la consulta y la corrección de ventas. Anexos con mensajes, carpetas y glosario. Issue #122: capturas nuevas de todas las pantallas; Métodos de pago, Usuarios y Proveedores dejan de mencionar las tarjetas, que se quitaron (DEC-096). |
| 04.00 | 24/12/2026 | Issue #288: la aplicación se llama «Mi Reumed», el inicio de sesión y el menú llevan el logo, y se agrega el capítulo de Configuración (DEC-147). Capturas renovadas. |
| 04.01 | 25/12/2026 | Issue #336: Configuración se abre con el engranaje, al pie del menú (DEC-149). Capturas renovadas. |
| 05.00 | 29/12/2026 | Issue #338: la aplicación se llama «:RE umed», con logo nuevo en el menú e icono propio (DEC-150). Capturas renovadas. |

## Índice

1. [Introducción](#introducción)
2. [Inicio y cierre de sesión](#inicio-y-cierre-de-sesión)
3. [Ventana principal y menú](#ventana-principal-y-menú)
4. [Ventas (VEN)](#ventas-ven)
5. [Inventario (INV)](#inventario-inv)
6. [Notas de venta (DOC)](#notas-de-venta-doc)
7. [Alertas de vencimiento (ALV)](#alertas-de-vencimiento-alv)
8. [Métodos de pago (PAG)](#métodos-de-pago-pag)
9. [Reportes de ventas (REP)](#reportes-de-ventas-rep)
10. [Devoluciones a proveedores (DEV)](#devoluciones-a-proveedores-dev)
11. [Restricciones de venta (RES)](#restricciones-de-venta-res)
12. [Usuarios (USR)](#usuarios-usr)
13. [Proveedores (PRV)](#proveedores-prv)
14. [Lotes (LOT)](#lotes-lot)
15. [Reabastecimiento (REA)](#reabastecimiento-rea)
16. [Cotizaciones (COT)](#cotizaciones-cot)
17. [Configuración](#configuración)
18. [Anexos](#anexos)

## Introducción

:RE umed es la aplicación de escritorio de la botica para registrar ventas, controlar el inventario y sus remesas, y llevar los datos de apoyo: proveedores, métodos de pago y cuentas de usuario.

Hay dos roles:

| Rol | Qué puede hacer |
| --- | --- |
| Administrador | Todo: consultar y también registrar, modificar y dar de baja. Es el único que gestiona usuarios y proveedores, y el que elige los colores. |
| Técnico | Atender: registrar y consultar ventas, generar notas de venta, registrar y actualizar remesas, y consultar el inventario, las alertas y los métodos de pago. |

Lo que tu rol no permite se ve deshabilitado. Si pasas el cursor por encima, dice por qué, por ejemplo: «Solo disponible para el Administrador.».

## Inicio y cierre de sesión

![Pantalla de inicio de sesión](img/inicio-sesion.png)

1. Escribe tu nombre de usuario y tu contraseña. La contraseña se ve como puntos; el botón del ojo la muestra u oculta.
2. Pulsa **Iniciar sesión**.
3. Si los datos no coinciden, aparece «Usuario o contraseña incorrectos.» y la contraseña se borra. El cursor queda en la contraseña: vuelve a escribirla sin hacer clic.
4. Si tu cuenta está inactiva, aparece «La cuenta está inactiva. Consulte con un administrador.».

Para salir, pulsa **Cerrar sesión**, debajo de tu nombre en el menú. Vuelves a la pantalla de inicio de sesión.

## Ventana principal y menú

![Ventana principal con el menú del Administrador](img/ventana-principal.png)

Al iniciar sesión se abre **Ventas**, con cualquiera de los dos roles. A la izquierda está el menú con los módulos; debajo, tu nombre de usuario, tu rol, **Cerrar sesión** y un engranaje, que abre **Configuración**. Pulsa un módulo para abrirlo a la derecha.

| Módulo | Administrador | Técnico |
| --- | --- | --- |
| Ventas | Sí | Sí, salvo corregir y eliminar una venta registrada |
| Notas de venta | Sí | Sí, salvo anular |
| Inventario | Sí | Solo consulta |
| Lotes | Sí | Sí, salvo la baja y el historial |
| Alertas de vencimiento | Sí | Sí, salvo corregir y cerrar |
| Métodos de pago | Sí | Solo consulta |
| Restricciones de venta | Sí | Solo consulta |
| Usuarios | Sí | No |
| Proveedores | Sí | No |
| Devoluciones a proveedores | Sí | No |
| Reabastecimiento | Sí | No |
| Cotizaciones | Sí | No |
| Reportes de ventas | Sí | No |
| Configuración | Sí | No |

Si hay remesas próximas a vencer, sobre la pantalla aparece un aviso con la cantidad y la fecha límite. Pulsa **Ver alertas** para abrirlas.

## Ventas (VEN)

Aquí se registran las ventas y se consultan las ya hechas. La pantalla tiene dos pestañas: **Nueva venta** y **Ventas registradas**. Los dos roles venden y consultan; solo el Administrador puede corregir o eliminar una venta registrada.

![Pantalla de Ventas con una venta lista para registrar](img/ventas-nueva.png)

### Registrar una venta

1. Abre **Ventas** en el menú. En el **Catálogo** solo aparecen los medicamentos que tienen alguna remesa que se puede vender.
2. Para buscar, escribe parte del nombre en **Medicamento** o elige una **Acción terapéutica** («Todas» quita el filtro).
3. Pulsa **Añadir** en la tarjeta del medicamento. En **Opciones de selección** aparece su stock vendible, en unidades. Todavía no se agrega a la venta.
4. En **Lote** aparece propuesta la remesa que vence primero, con su marca. Puedes elegir otra; debajo se ve su **Vencimiento**.
5. En **Presentación** elige si vendes por unidad, blíster o caja. Solo aparecen las que tienen precio en esa remesa.
6. Escribe la **Cantidad** y pulsa **Agregar producto**. La cantidad cuenta lo que elegiste: 2 con «Blíster de 10» son 20 unidades.
7. Repite los pasos 2 a 6 con los demás medicamentos. El **Total** se actualiza solo.
8. Elige el **Método de pago** y pulsa **Registrar venta**. Aparece «Venta registrada correctamente», el stock baja y la pantalla queda lista para otra venta.

Si agregas otra vez la misma remesa en la misma presentación, se suma a su línea; en otra presentación, va en una línea aparte.

> La venta no se guarda hasta pulsar **Registrar venta**. Si pasas a otro módulo antes, lo que armaste se pierde.

### Corregir la venta antes de registrarla

- **Quitar uno:** selecciona la línea y resta una unidad, un blíster o una caja. Si solo queda uno, usa **Quitar producto**.
- **Quitar producto:** quita la línea completa.

### Avisos al agregar un medicamento

Algunos medicamentos tienen una restricción de venta. Hay dos clases:

- **Informativa:** se agrega y aparece un aviso debajo del botón, por ejemplo «Consultar dosis recomendada antes de la venta.».
- **Bloqueante:** se abre una ventana con la condición y el motivo, por ejemplo una alergia. Pregunta al cliente y confirma solo si **no** tiene esa condición. Se pregunta una vez por venta.

| Mensaje | Qué hacer |
| --- | --- |
| «Ingrese una cantidad entera mayor que cero.» | Corrige la cantidad. |
| «La cantidad supera el stock de la remesa (N unidades).» | Reduce la cantidad o elige otra remesa. Se cuentan todas las líneas de esa remesa, en unidades. |
| «La remesa está vencida y no puede venderse» | Elige otra remesa. |
| «La remesa tiene una alerta activa y no puede venderse» | Elige otra remesa. |
| «No hay una remesa vendible para este medicamento.» | El medicamento no se puede vender ahora. |
| «La remesa … ya no está disponible para la venta. Retire la línea» | Quita esa línea y agrega el medicamento con otra remesa. |

### Consultar ventas registradas

![Ventas registradas con el detalle de una venta](img/ventas-registradas.png)

1. Abre la pestaña **Ventas registradas**. Se ven las ventas de hoy, con la hora, quién vendió, el método de pago y el total.
2. Para ver otro día, cambia la **Fecha**; para ver las ventas de un medicamento, elígelo en **Medicamento**. Pulsa **Consultar**.
3. Pulsa una venta para ver debajo sus medicamentos.

### Corregir una venta registrada

Solo el Administrador.

1. Selecciona la venta y pulsa **Actualizar venta**. Se abre en **Nueva venta**, con el aviso «Actualizando la venta …».
2. Agrega o quita medicamentos, o cambia el método de pago, y pulsa **Guardar cambios**. Aparece «Venta actualizada correctamente» y el stock se ajusta solo por la diferencia.

Para salir sin guardar, pulsa **Limpiar**. Los medicamentos que ya estaban conservan el precio de ese día. Si la venta tiene una nota de venta vigente, primero hay que anularla en **Notas de venta**. Si tienes otra venta a medias, regístrala o quita sus líneas antes.

### Eliminar una venta

Solo el Administrador. Selecciona la venta, pulsa **Eliminar venta** y confirma. La venta desaparece y sus unidades vuelven al stock. No se puede eliminar una venta que tuvo una nota, aunque esté anulada: en ese caso, anula la nota y corrige la venta.

## Inventario (INV)

El inventario es el catálogo de medicamentos de la botica: nombre, acciones terapéuticas, proveedor y stock mínimo. Las existencias y los precios se cargan por remesas, en **Lotes**.

Los dos roles pueden consultar. Solo el Administrador puede crear, actualizar y dar de baja.

La pantalla tiene dos pestañas: **Productos** y **Acciones terapéuticas**. La segunda es solo del Administrador.

![Pantalla de Inventario](img/inventario-consulta.png)

### Consultar medicamentos

1. Abre **Inventario** en el menú.
2. Para filtrar, escribe el identificador o parte del nombre en **Producto**, elige un **Proveedor** o una **Acción terapéutica** («Todos» quita cada filtro) y pulsa **Buscar**. Un medicamento con varias acciones aparece al filtrar por cualquiera de ellas.
3. El resultado se ve en la tabla, con el estado y el **stock físico**: la suma de las unidades de todas sus remesas. Un medicamento sin remesas muestra 0.
4. Pulsa una fila de la tabla para cargar el medicamento en la **Ficha del producto**.

### Crear un medicamento

1. Completa **Nombre**, **Proveedor** y **Stock mínimo**, y marca una o más **Acciones terapéuticas**. Para llegar rápido a una, pulsa la lista y escribe su primera letra.
2. Pulsa **Crear producto**. Aparece «Producto registrado correctamente», con el identificador que asignó el sistema. El medicamento queda «Disponible».

Escribe en el nombre el medicamento, la concentración y la forma, por ejemplo «Paracetamol 500 mg tableta». La marca va en cada remesa. El nombre y al menos una acción terapéutica son obligatorios; el stock mínimo se cuenta en unidades y no puede ser negativo, y solo se ofrecen los proveedores activos. Antes de crear, revisa que la ficha tenga los datos del medicamento nuevo y no los de uno seleccionado.

### Actualizar un medicamento

1. Selecciona el medicamento y pulsa **Actualizar producto**.
2. Cambia lo que necesites y pulsa **Guardar cambios**. Aparece «Producto actualizado correctamente».

El identificador no cambia. El precio se cambia en **Lotes**, en cada remesa.

### Administrar las acciones terapéuticas

Solo el Administrador. Abre la pestaña **Acciones terapéuticas**. La tabla muestra cada acción, su estado y cuántos medicamentos la tienen.

- **Crear:** escribe el nombre y pulsa **Crear acción**. Si estabas registrando un medicamento, vuelve a **Productos**: lo que escribiste sigue ahí y la acción nueva ya está en la lista.
- **Corregir el nombre:** selecciona la acción, pulsa **Actualizar acción**, cambia el nombre y pulsa **Guardar cambios**. Se corrige en todos los medicamentos que la tienen.
- **Desactivar:** selecciona la acción, pulsa **Desactivar** y confirma. Los medicamentos que la tienen la conservan, y no se puede elegir en otros.
- **Volver a activar:** pulsa **Actualizar acción**, cambia el **Estado** a «Activo» y pulsa **Guardar cambios**.

No se puede repetir un nombre, aunque cambien las mayúsculas o las tildes, ni usar punto y coma.

### Corregir o quitar un código de barras

Los códigos se registran en **Lotes**, con la remesa. En Inventario se ven al seleccionar un medicamento, en **Códigos de barras**. Solo el Administrador los cambia.

1. Selecciona el medicamento y, en la tabla de códigos, el código.
2. Para corregirlo, cambia el **Código**, el **Tipo** o la **Marca o laboratorio** y pulsa **Guardar código**.
3. Para quitarlo, pulsa **Quitar código** y confirma.

Las remesas ya registradas conservan su tipo y su marca.

### Dar de baja un medicamento

1. Selecciona el medicamento y pulsa **Dar de baja**.
2. Confirma con **Sí, Confirmar Acción**, o pulsa **Cancelar** (o Escape) para no hacer nada.

![Ventana de confirmación](img/confirmacion.png)

Si el medicamento nunca tuvo remesas ni otros registros, se elimina. Si los tiene, queda **Descontinuado**: deja de venderse, pero su historial se conserva.

## Notas de venta (DOC)

Una nota de venta es un detalle de la compra para el cliente. **No es comprobante de pago y no tiene validez tributaria:** la boleta se sigue haciendo en el talonario. Los dos roles generan y descargan notas; solo el Administrador las anula.

![Pantalla de Notas de venta](img/notas-consulta.png)

### Generar una nota

1. Abre **Notas de venta** en el menú. En **Ventas pendientes** están las ventas que no tienen una nota vigente. Puedes buscar por el código de la venta o por la fecha.
2. Pulsa **Seleccionar** en la venta y luego **Vista previa**.
3. Revisa los productos y el importe, y pulsa **Generar nota**. Aparece «Nota de venta generada correctamente».

![Vista previa de una nota de venta](img/notas-vista-previa.png)

El sistema asigna el número (por ejemplo, NV-000003) y la fecha. Puede faltar algún número entre dos notas; no es un error.

### Entregar la nota

1. Selecciona la nota en **Notas generadas** y pulsa **Descargar PDF**. Se guarda en `Documentos/FarmasilApp/PDF`.
2. Pulsa **Abrir carpeta** para imprimirla o enviarla. :RE umed no la envía por ti.

Puedes descargar la misma nota las veces que quieras. Si aparece que no se pudo guardar, cierra el PDF y vuelve a intentarlo.

### Consultar notas

Escribe parte del **Número de nota**, elige una **Fecha de emisión** o deja los dos vacíos para ver todas, y pulsa **Consultar**.

### Anular una nota

Solo el Administrador. Selecciona la nota, pulsa **Anular** y confirma con **Sí, anular**. La nota se conserva con estado **Anulado** y ya no se puede descargar. La venta no cambia y vuelve a **Ventas pendientes**. Una nota no se corrige: se anula y se genera otra.

## Alertas de vencimiento (ALV)

Muestra las remesas que están por vencer o ya vencieron, y las que se retiraron de la venta por un defecto o por una alerta de DIGEMID. Los dos roles consultan y registran retiros; solo el Administrador los corrige y los cierra.

![Pantalla de Alertas de vencimiento](img/alertas-consulta.png)

### Revisar las alertas

El sistema revisa los vencimientos al abrir la aplicación y una vez al día. Si hay remesas que vencen dentro de los próximos 2 meses, o que ya vencieron, aparece el aviso amarillo en la parte superior. Pulsa **Ver alertas** para llegar a esta pantalla.

Para filtrar, elige un **Lote / remesa** o un **Estado de vencimiento** y pulsa **Filtrar alertas**:

| Estado | Qué muestra |
| --- | --- |
| Vigentes | Las que están por vencer y las retiradas. Es lo que se ve al abrir. |
| Por vencer | Las que tienen existencias y vencen dentro del plazo, o ya vencieron. |
| Retirados | Las que alguien retiró de la venta. |
| Cerrados | Los retiros ya resueltos, con la fecha y quién los cerró. |

Una remesa por vencer todavía se puede vender. Una vencida no, aunque nadie la haya retirado.

### Retirar una remesa de la venta

1. Pulsa **Limpiar** si hay una alerta seleccionada y elige la remesa en **Lote / remesa afectada**.
2. Marca **Lote defectuoso** si tiene un defecto físico, o escribe el **Código de alerta DIGEMID** si hay una.
3. Pulsa **Registrar alerta**. Aparece «Alerta registrada correctamente» y la remesa queda **Bloqueado por devolución**: deja de ofrecerse en Ventas.

### Corregir una alerta

Solo el Administrador. Selecciona la alerta de origen «Retirado», pulsa **Actualizar**, cambia el defecto o el código y pulsa **Guardar cambios**. La remesa no se puede cambiar.

### Cerrar una alerta

Solo el Administrador, cuando el problema se resolvió. Selecciona la alerta, pulsa **Cerrar alerta** y confirma. Si la remesa no tiene otra alerta, vuelve a la venta. La alerta se conserva en **Cerrados**.

No se puede cerrar si la remesa está en una devolución pendiente, ni si está vencida y tiene existencias: en ese caso, devuélvela al proveedor o dale de baja en **Lotes**.

## Métodos de pago (PAG)

Los métodos de pago son las formas en que el cliente paga una venta: efectivo, Yape, tarjeta… Solo los métodos **Activos** se ofrecen al registrar una venta.

Los dos roles pueden consultar. Solo el Administrador puede crear, modificar y dar de baja.

![Pantalla de Métodos de pago](img/metodos-pago-consulta.png)

### Consultar métodos de pago

1. Abre **Métodos de pago** en el menú. La pantalla muestra todos los métodos.
2. Para filtrar, escribe parte del nombre en **Método de pago**, elige un **Estado** («Todos», «Activo» o «Inactivo») y pulsa **Buscar**. Sin criterios, aparecen todos.
3. Pulsa una fila de la tabla para ver el método en la ficha.

### Crear un método de pago

1. Escribe el nombre en la ficha, en **Nombre del método**, y elige el **Estado**.
2. Pulsa **Crear**. Aparece «Método de pago registrado correctamente».

El nombre es obligatorio, tiene como máximo 50 caracteres y no puede repetir el de otro método (sin importar mayúsculas).

### Actualizar un método de pago

1. Selecciona el método en la tabla.
2. Pulsa **Actualizar**, cambia el nombre o el estado y pulsa **Guardar cambios**. Aparece «Método de pago actualizado correctamente».

Si lo pasas a **Inactivo**, deja de ofrecerse en las ventas nuevas; las ventas ya registradas no cambian.

### Dar de baja un método de pago

1. Selecciona el método y pulsa **Eliminar**.
2. Confirma con **Sí, Confirmar Acción**, o pulsa **Cancelar** (o Escape) para no hacer nada.

Si el método nunca se usó en una venta, se elimina. Si ya se usó, queda **Inactivo** para conservar las ventas registradas.

## Reportes de ventas (REP)

Resume lo vendido en un período y lo guarda en PDF. Solo el Administrador puede abrir este módulo.

![Resumen de ventas del mes](img/reportes-resumen.png)

### Ver el resumen

1. Abre **Reportes de ventas** en el menú. Se ve el resumen de este mes, con todos los medicamentos.
2. Cambia el **Período**. Con «Personalizado» escribes tú las fechas **Desde** y **Hasta**.
3. Para ver un solo medicamento, elígelo en **Medicamento**.

El resumen se actualiza solo. Muestra la cantidad de ventas, las unidades vendidas, el total, el dinero vendido por día (o por mes, si el período pasa de 62 días), las ventas de cada persona y los medicamentos vendidos.

Para comparar a las personas, marca su nombre encima del gráfico: se agrega su línea a la del total.

### Guardar el reporte en PDF

1. Marca **Incluir en el PDF las ventas por personal** si quieres que aparezcan.
2. Pulsa **Exportar PDF**. El archivo se abre y queda en `Documentos/FarmasilApp/Reportes`.

### Reportes guardados

En la pestaña **Reportes guardados** están los que ya exportaste. Selecciona uno para:

- **Abrir:** muestra el PDF. Si el archivo no está en esta computadora, usa **Actualizar** para generarlo otra vez.
- **Actualizar:** cambia las fechas y pulsa **Guardar cambios**. El PDF nuevo reemplaza al anterior. El medicamento no se puede cambiar.
- **Eliminar:** borra el reporte y su archivo, después de confirmar. Las ventas no se tocan.

## Devoluciones a proveedores (DEV)

Una orden de devolución reúne las remesas que se devuelven a un proveedor, por ejemplo porque vencieron. Solo el Administrador puede abrir este módulo.

![Pantalla de Devoluciones a proveedores](img/devoluciones-consulta.png)

### Crear una orden

1. Abre **Devoluciones a proveedores** en el menú y elige el **Proveedor**, la **Fecha de la orden** y el **Motivo de devolución**.
2. En **Lote / Remesa del proveedor** elige la remesa, escribe la **Cantidad a devolver**, en unidades, y pulsa **Agregar línea**. Solo aparecen las remesas de ese proveedor con existencias.
3. Repite el paso 2 con las demás remesas. Para quitar una, selecciónala en la tabla y pulsa **Quitar línea**.
4. Si el motivo es «Por Depuración de Error», escribe un **Comentario**: es obligatorio.
5. Pulsa **Crear orden**. Aparece «Orden de devolución registrada correctamente».

La orden queda **Pendiente**. El stock **todavía no baja**: baja cuando la mercadería sale.

### Completar la orden cuando sale la mercadería

1. Selecciona la orden y pulsa **Actualizar**.
2. Cambia el **Estado de la orden** a «Completada» y pulsa **Guardar cambios**. Aparece «Orden de devolución actualizada correctamente».

En ese momento las unidades salen del stock. **Una orden completada ya no se puede cambiar ni eliminar**, así que revísala antes.

### Buscar, corregir y eliminar

- **Buscar:** elige un **Proveedor** o escribe el código de la orden o el número de lote, y pulsa **Buscar**. Pulsa una tarjeta para ver la orden.
- **Corregir:** con la orden pendiente, pulsa **Actualizar**, cambia el motivo, el comentario o las líneas y pulsa **Guardar cambios**. El proveedor no se puede cambiar.
- **Eliminar:** solo si está pendiente. Pulsa **Eliminar** y confirma.

Si aparece «La remesa … ya no tiene stock suficiente para completar la orden. Ajuste el detalle», se vendió parte de esa remesa: reduce la cantidad.

## Restricciones de venta (RES)

Son los avisos que aparecen al vender un medicamento a ciertos clientes: gestantes, personas con alergias, menores de edad. Los dos roles consultan; solo el Administrador crea, cambia y desactiva.

![Pantalla de Restricciones de venta](img/restricciones-consulta.png)

| Tipo | Qué pasa al vender |
| --- | --- |
| Informativa | Se agrega el medicamento y se muestra el aviso. |
| Bloqueante | Se abre una ventana y el medicamento solo se agrega si confirmas que el cliente no tiene esa condición. |

- **Consultar:** escribe parte del nombre en **Medicamento**, elige un **Tipo** o un **Estado** y pulsa **Buscar**. Pulsa una fila para verla completa en la ficha.
- **Crear:** elige el **Medicamento** y el **Tipo de restricción**, escribe la **Condición del cliente** (hasta 50 caracteres) y el **Motivo / advertencia**, y pulsa **Crear**. Aparece «Restricción registrada correctamente». Escribe el motivo pensando en quien vende: es lo que leerá.
- **Cambiar:** selecciona la restricción, pulsa **Actualizar**, corrige y pulsa **Guardar cambios**.
- **Desactivar:** selecciona la restricción, pulsa **Desactivar** y confirma. Deja de avisar, pero se conserva. Para usarla otra vez, actualízala con el estado «Activo».

## Usuarios (USR)

Aquí se gestionan las cuentas con las que se entra a :RE umed. Solo el Administrador puede abrir este módulo. Las contraseñas nunca se muestran en la lista.

![Pantalla de Usuarios](img/usuarios-consulta.png)

### Consultar cuentas

1. Abre **Usuarios** en el menú. La pantalla muestra todas las cuentas.
2. Para filtrar, escribe el nombre de usuario, elige un **Rol** («Todos», «Administrador» o «Técnico») y pulsa **Buscar**.
3. Pulsa una fila de la tabla para cargar la cuenta en la ficha.

### Crear una cuenta

1. En la **Ficha del usuario**, escribe el nombre de usuario y la contraseña, y elige el rol y el estado.
2. Pulsa **Crear**. Aparece «Usuario registrado correctamente».

El nombre de usuario es obligatorio, tiene como máximo 50 caracteres y no puede repetir el de otra cuenta (sin importar mayúsculas). La contraseña es obligatoria.

### Actualizar una cuenta

1. Selecciona la cuenta y pulsa **Actualizar**. La contraseña aparece vacía.
2. Cambia lo que necesites. Si dejas la contraseña vacía, se conserva la actual; si escribes una, la reemplaza.
3. Pulsa **Guardar cambios**. Aparece «Usuario actualizado correctamente».

Reglas:

- Siempre debe quedar al menos una cuenta de Administrador activa.
- No puedes cambiar el rol ni el estado de la cuenta con la que entraste; sí su nombre y su contraseña.

### Dar de baja una cuenta

1. Selecciona la cuenta y pulsa **Eliminar**.
2. Confirma con **Sí, Confirmar Acción**, o pulsa **Cancelar** (o Escape) para no hacer nada.

Si la cuenta nunca registró operaciones, se elimina. Si las registró, queda **Inactivo**: ya no puede entrar, pero sus ventas y demás registros se conservan. No puedes dar de baja la cuenta con la que entraste.

## Proveedores (PRV)

Aquí se gestionan los proveedores de la botica. Solo el Administrador puede abrir este módulo.

![Pantalla de Proveedores](img/proveedores-consulta.png)

### Consultar proveedores

1. Abre **Proveedores** en el menú. La pantalla muestra todos los proveedores.
2. Para filtrar, escribe el RUC o parte de la razón social en **Proveedor**, elige un **Estado** («Todos», «Activo» o «Inactivo») y pulsa **Buscar**.
3. Pulsa una fila de la tabla para cargar el proveedor en la **Ficha del proveedor**.

### Crear un proveedor

1. Completa **RUC**, **Razón social**, **Teléfono** (opcional) y **Estado**.
2. Pulsa **Crear proveedor**. Aparece «Proveedor registrado correctamente».

El RUC debe tener exactamente 11 dígitos y no puede repetir el de otro proveedor; la razón social es obligatoria. Antes de crear, revisa que la ficha tenga los datos del proveedor nuevo y no los de uno seleccionado.

### Actualizar un proveedor

1. Selecciona el proveedor y pulsa **Actualizar proveedor**.
2. Cambia lo que necesites y pulsa **Guardar cambios**. Aparece «Proveedor actualizado correctamente».

Si lo pasas a **Inactivo**, deja de ofrecerse al registrar medicamentos y remesas; lo ya registrado no cambia.

### Dar de baja un proveedor

1. Selecciona el proveedor y pulsa **Dar de baja**.
2. Confirma con **Sí, Confirmar Acción**, o pulsa **Cancelar** (o Escape) para no hacer nada.

Si el proveedor tiene una orden de devolución pendiente, la baja no se hace y aparece «El proveedor tiene órdenes de devolución pendientes de despacho». Si tiene medicamentos u otros registros, queda **Inactivo**. Si no tiene ninguno, se elimina.

## Lotes (LOT)

Cada remesa es un lote de un medicamento recibido de un proveedor, con su tipo, su marca, su número de lote, su fecha de vencimiento, sus existencias y sus precios. Las existencias se cuentan siempre en **unidades**: la pieza más pequeña que se vende, aunque la remesa llegue en blísteres o cajas. La suma de las remesas es el stock del medicamento.

Los dos roles pueden consultar, registrar y actualizar. Solo el Administrador puede dar de baja y ver el **Historial**.

![Pantalla de Lotes](img/lotes-consulta.png)

### Consultar remesas

1. Abre **Lotes** en el menú.
2. Para filtrar, elige un **Medicamento**, escribe el **Número de lote** o elige un **Estado**, y pulsa **Buscar**.
3. El resultado se ve en la tabla, ordenado por fecha de vencimiento: primero las que vencen antes. Pulsa una fila para cargar la remesa en la **Ficha de la remesa**.

La última columna, **Ganancia por unidad**, es el precio por unidad menos lo que costó. No cuenta los precios por blíster o por caja, y queda vacía si la remesa no tiene costo. En una ventana angosta, desplaza la tabla hacia la derecha para verla.

La etiqueta **Mayor ganancia** señala, entre las remesas del mismo medicamento que se pueden vender, la que más deja por unidad. No aparece si solo una tiene costo, si todas dejan lo mismo o si ninguna deja ganancia. Es solo un dato: al vender, el sistema sigue proponiendo la remesa que vence primero.

El estado lo pone el sistema según las existencias: **Disponible**, **Agotado** cuando llega a 0, o **Bloqueado por devolución** mientras la remesa está en una alerta o una devolución.

### Registrar una remesa

1. Pasa la caja por el lector con el cursor en **Código de barras**, o escríbelo y pulsa Enter. Si el código ya está registrado, la ficha propone el medicamento, el tipo y la marca, y los precios y las unidades de la última remesa de esa marca; revísalos, porque pueden haber cambiado. Si es nuevo, se registra con la remesa. Es opcional.
2. Revisa o elige el **Medicamento**, el **Tipo**, la **Marca o laboratorio** y el **Proveedor**, y completa **Número de lote**, **Fecha de vencimiento**, **Stock en unidades** y **Fecha de ingreso**.
3. Escribe el **Precio por unidad (S/)**. Si también se vende por blíster o por caja, escribe el precio del blíster o de la caja completa y cuántas unidades trae. Cada lote puede traer blísteres y cajas de distinto tamaño.
4. Si sabes lo que se pagó, escríbelo en **Pagado (S/)** y, en **Unid. compradas**, las unidades que trajo ese pago. Es opcional: el sistema calcula el costo por unidad.
5. Pulsa **Crear remesa**. Aparece «Remesa registrada correctamente» y la remesa queda «Disponible».

La marca se elige entre las ya usadas en ese medicamento o se escribe una nueva; es obligatoria si el tipo es Comercial. Un código que ya es de otro medicamento, tipo o marca se rechaza, y el mensaje dice a cuál pertenece. La fecha de vencimiento debe ser posterior a hoy, las existencias mayores que 0 y la fecha de ingreso no posterior a hoy. Antes de crear, revisa que la ficha tenga los datos de la remesa nueva y no los de una seleccionada.

### Si la remesa ya está registrada

Cuando llegan más cajas de un lote que ya registraste, regístralo igual, con las unidades que llegaron. Si coinciden el medicamento, el número de lote y la marca, aparece **Remesa ya registrada**, que dice cuántas unidades hay, cuántas se suman y qué precios cambian. Al confirmar:

- Las unidades se suman a la misma remesa, que conserva su proveedor y su fecha de ingreso.
- Los precios que escribiste reemplazan a los anteriores. Si dejaste vacío el blíster o la caja, se conserva el que había.
- Si las dos compras tienen costo, el costo por unidad pasa a ser el promedio según las unidades de cada una.

Si la fecha de vencimiento o el tipo no coinciden, no se suma: revisa el número de lote y los datos de la caja.

### Actualizar una remesa

1. Selecciona la remesa y pulsa **Actualizar**.
2. Corrige el tipo, la marca, el número de lote, la fecha de vencimiento, las existencias, el proveedor o los precios, y pulsa **Guardar cambios**. Aparece «Remesa actualizada correctamente».

También puedes agregar su código de barras. Para dejar de vender por blíster o por caja, vacía su precio y sus unidades. **Pagado** y **Unid. compradas** empiezan vacíos: déjalos así para conservar el **Costo actual**, o llénalos para reemplazarlo. Las ventas ya registradas conservan sus precios. El medicamento y el estado no se cambian a mano. Si la remesa figura en una orden de devolución, no se le puede cambiar el proveedor, y las existencias no pueden quedar por debajo de lo comprometido en devoluciones pendientes.

Si cambias las existencias, el cambio queda en el historial con tu nombre. Si aparece «La remesa cambió desde que la abrió. Vuelva a seleccionarla», otra operación, como una venta, cambió su stock mientras la editabas: no se guardó nada; selecciónala otra vez y repite el cambio.

### Dar de baja una remesa

Se usa cuando la mercadería sale de la farmacia sin venderse ni devolverse, por ejemplo si venció o se dañó. Solo la hace el Administrador.

1. Selecciona la remesa y pulsa **Dar de baja**.
2. Elige el **Motivo**: vencimiento, deterioro, retiro sanitario, error de registro u otro. Puedes escribir un detalle; con «Otro» es obligatorio.
3. Confirma con **Sí, Confirmar Acción**, o pulsa **Cancelar** (o Escape) para no hacer nada.

Salen todas las unidades y la remesa queda **Agotado** con existencias en 0. No se borra: conserva sus ventas y su historial. Si tiene una alerta abierta, sigue **Bloqueado por devolución**.

La baja no se hace si la remesa está en una devolución pendiente («La remesa está comprometida en una orden de devolución pendiente») o si ya no tiene existencias.

### Ver el historial de una remesa

![Historial de una remesa](img/lotes-historial.png)

Solo el Administrador. Selecciona la remesa y abre la pestaña **Historial**. Muestra cada cambio de stock, del más reciente al más antiguo: la fecha, el tipo, las unidades que entraron o salieron, el stock que quedó, el costo, el motivo si fue una baja y quién lo hizo.

| Tipo | Cuándo aparece |
| --- | --- |
| Ingreso | Al registrar la remesa o sumarle otra entrega. |
| Venta | Al vender, o al aumentar la cantidad en una venta ya registrada. |
| Restitución | Al quitar unidades de una venta ya registrada o al eliminarla. |
| Devolución | Al completar una orden de devolución al proveedor. |
| Ajuste | Al corregir las existencias en **Actualizar**. |
| Baja | Al dar de baja la remesa. |

## Reabastecimiento (REA)

Es la lista de lo que hay que reponer. Solo el Administrador puede abrir este módulo.

![Lista de reabastecimiento](img/reabastecimiento-lista.png)

### Cómo se llena la lista

Cada 15 días, el sistema agrega los medicamentos cuyo stock vendible está por debajo de su stock mínimo. Los que no tienen nada para vender entran como **Urgente** y se ven en rojo, arriba.

El **stock vendible** no cuenta las remesas vencidas ni las bloqueadas; por eso puede ser menor que el stock físico de **Inventario**. **Sugerido** es lo que falta para llegar al mínimo: es una guía, no un pedido.

### Trabajar con la lista

- **Buscar:** escribe parte del nombre, elige una **Prioridad** o un **Origen** (automático o manual) y pulsa **Buscar**.
- **Agregar uno a mano:** elige el **Medicamento** y la **Prioridad**, y pulsa **Registrar en lista**. Un medicamento no puede estar dos veces.
- **Cambiar la prioridad:** selecciona el medicamento, pulsa **Actualizar ítem**, elige la prioridad y pulsa **Guardar cambios**.
- **Quitar:** cuando ya hiciste el pedido, selecciónalo, pulsa **Eliminar de la lista** y confirma. Si sigue por debajo del mínimo, el sistema lo volverá a agregar en la siguiente revisión.

El stock mínimo de cada medicamento se cambia en **Inventario**.

## Cotizaciones (COT)

Compara los precios que ofrece cada proveedor y arma el pedido. Solo el Administrador puede abrir este módulo.

![Comparativa de precios por proveedor](img/cotizaciones-comparativa.png)

### Registrar un precio

1. Abre **Cotizaciones** en el menú. En la **Ficha de la cotización** elige el **Medicamento** y el **Proveedor**.
2. Escribe el **Precio ofrecido (S/)** y la **Fecha de cotización**. La **Promoción** es opcional.
3. Pulsa **Registrar**. Aparece «Cotización registrada correctamente».

Cuando un proveedor cambie su precio, registra otra cotización en vez de corregir la anterior: así queda el historial.

### Comparar precios

En la pestaña **Comparativa** hay una fila por medicamento y una columna por proveedor, con su último precio. El más bajo se ve en verde y su proveedor aparece en **Mejor Precio**.

### Armar el pedido

1. En **Proveedor elegido**, elige a quién le pedirás cada medicamento. El sistema no elige por ti.
2. En **Archivo para**, elige un proveedor o «Todos».
3. Pulsa **Exportar PDF** o **Exportar CSV** (para abrirlo en Excel). El mensaje dice dónde se guardó: `Documentos/FarmasilApp/PDF` o `Documentos/FarmasilApp/CSV`.

El archivo solo lleva los medicamentos que están en **Reabastecimiento** y tienen proveedor elegido. El de «Todos» incluye los precios de todos los proveedores: es para uso interno, no lo envíes. Si sales de la pantalla antes de exportar, tendrás que elegir los proveedores otra vez.

### Corregir o eliminar una cotización

En la pestaña **Cotizaciones registradas**, selecciona la cotización.

- **Actualizar:** se abre en la ficha. Cambia el precio, la fecha o la promoción y pulsa **Guardar cambios**.
- **Eliminar:** después de confirmar, se pierde del historial de precios.

## Configuración

Aquí se eligen los colores de la aplicación. Se abre con el engranaje, al pie del menú, junto a **Cerrar sesión**. Solo el Administrador puede abrir esta pantalla, y lo que guarde vale para todas las cuentas.

![Pantalla de Configuración con los cinco estilos](img/configuracion.png)

1. Elige una tarjeta: **Gris**, **Azul y blanco**, **Violeta Reumed**, **Turquesa** o **Marrón**. El dibujo muestra cómo se verá.
2. Marca **Modo oscuro** si prefieres fondos oscuros. Los dibujos cambian para mostrarlo.
3. Pulsa **Guardar cambios**. Los colores cambian al momento, sin cerrar la aplicación.

**Restablecer** vuelve a Violeta Reumed en modo claro y lo guarda.

Los colores que avisan de algo, como el rojo de las bajas o el verde de «Disponible», significan lo mismo en todos los estilos. Los PDF no cambian.

## Anexos

### Mensajes que pueden aparecer en cualquier pantalla

| Mensaje | Qué hacer |
| --- | --- |
| «Solo disponible para el Administrador.» | Tu cuenta no tiene ese permiso. Pídelo a quien administra el sistema. |
| «No se pudo … Inténtelo nuevamente.» | Vuelve a intentarlo. Si se repite, cierra :RE umed, ábrelo otra vez y comprueba si la última operación quedó registrada. |
| «Ocurrió un error inesperado…» | Comprueba si la última operación quedó registrada antes de repetirla. Anota la hora y avisa a la persona responsable del sistema. |
| «El error se repite y :RE umed se cerrará…» | Ábrelo otra vez, revisa la última operación y avisa a la persona responsable. |
| «:RE umed no pudo iniciarse. Avise a la persona responsable del sistema.» | No lo reinstales por tu cuenta: avisa. |

### Dónde se guardan los archivos

Todo queda en la carpeta **Documentos** de la cuenta de Windows que lo exportó.

| Carpeta | Qué contiene |
| --- | --- |
| `FarmasilApp/PDF` | Notas de venta y pedidos en PDF |
| `FarmasilApp/CSV` | Pedidos para Excel |
| `FarmasilApp/Reportes` | Reportes de ventas |

### Glosario

| Palabra | Qué significa en :RE umed |
| --- | --- |
| Acción terapéutica | Para qué sirve el medicamento: analgésico, antibiótico… |
| Lote | El número que trae impreso la caja. |
| Remesa | Las unidades de un medicamento con el mismo lote y la misma marca. |
| Presentación | Cómo se vende: por unidad, blíster o caja. |
| Unidad | La pieza más pequeña que se vende. El stock siempre se cuenta en unidades. |
| Stock físico | Todo lo que hay en el local. |
| Stock vendible | Lo que se puede vender: no cuenta lo vencido ni lo bloqueado. |
| Stock mínimo | La cantidad por debajo de la cual hay que reponer. |
| Bloqueado por devolución | La remesa tiene una alerta abierta y no se vende. |
| Nota de venta | Detalle de la compra para el cliente, sin validez tributaria. |
