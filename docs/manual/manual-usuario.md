# Manual de usuario de FARMASIL

| Artefacto | Manual de usuario |
| --- | --- |
| Versión | 02.07 |
| Fecha | 24/12/2026 |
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

## Índice

1. [Introducción](#introduccion)
2. [Inicio y cierre de sesión](#inicio-y-cierre-de-sesion)
3. [Ventana principal y menú](#ventana-principal-y-menu)
4. [Ventas (VEN)](#ventas-ven) — sin el registro de la venta, pendiente.
5. [Inventario (INV)](#inventario-inv)
6. Notas de venta (DOC) — pendiente.
7. Alertas de vencimiento (ALV) — pendiente.
8. [Métodos de pago (PAG)](#metodos-de-pago-pag)
9. Reportes de ventas (REP) — pendiente.
10. Devoluciones a proveedores (DEV) — pendiente.
11. Restricciones de venta (RES) — pendiente.
12. [Usuarios (USR)](#usuarios-usr)
13. [Proveedores (PRV)](#proveedores-prv)
14. [Lotes (LOT)](#lotes-lot)
15. Reabastecimiento (REA) — pendiente.
16. Comparación de precios de proveedores (COT) — pendiente.
17. Anexos: mensajes del sistema y glosario — pendiente.

Los capítulos pendientes se escriben cuando su módulo está terminado.

## Introducción

FARMASIL es la aplicación de escritorio de la botica para registrar ventas, controlar el inventario y sus remesas, y llevar los datos de apoyo: proveedores, métodos de pago y cuentas de usuario.

Hay dos roles:

| Rol | Qué puede hacer |
| --- | --- |
| Administrador | Todo: consultar y también registrar, modificar y dar de baja. Es el único que gestiona usuarios y proveedores. |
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

Al iniciar sesión se abre **Ventas**, con cualquiera de los dos roles. A la izquierda está el menú con los módulos; debajo, tu nombre de usuario, tu rol y **Cerrar sesión**. Pulsa un módulo para abrirlo a la derecha.

| Módulo | Administrador | Técnico |
| --- | --- | --- |
| Ventas | Sí | Sí |
| Notas de venta | Sí | Sí |
| Inventario | Sí | Solo consulta |
| Lotes | Sí | Sí, salvo la baja y el historial |
| Alertas de vencimiento | Sí | Sí |
| Métodos de pago | Sí | Solo consulta |
| Restricciones de venta | Sí | Solo consulta |
| Usuarios | Sí | No |
| Proveedores | Sí | No |
| Devoluciones a proveedores | Sí | No |

Si hay remesas próximas a vencer, sobre la pantalla aparece un aviso con la cantidad y la fecha límite. Pulsa **Ver alertas** para abrirlas.

## Ventas (VEN)

En **Venta** se arma el detalle de una venta: se eligen los medicamentos, la remesa de cada uno, si se vende por unidad, blíster o caja, y la cantidad, y se ve el total. Pueden usarla los dos roles.

> **Todavía no se puede registrar la venta.** El botón **Registrar venta** aparece deshabilitado y, al pasar el cursor, dice «El registro de la venta todavía no está disponible». Este capítulo se completará cuando esté listo. Si sales de la pantalla, el detalle en preparación se descarta.

### Elegir medicamentos

1. Abre **Venta** en el menú. A la izquierda está el **Catálogo**: solo aparecen los medicamentos que tienen alguna remesa que se puede vender.
2. Para buscar, escribe parte del nombre en **Medicamento** o elige una **Acción terapéutica** («Todas» quita el filtro).
3. Pulsa **Añadir** en la tarjeta del medicamento. En **Opciones de selección** aparecen su precio por unidad y su stock vendible, en unidades.

### Agregar una línea al detalle

1. En **Lote** aparece propuesta la remesa que vence primero. Puedes elegir otra de la lista, que muestra el número de lote y la marca; debajo se ve su fecha de **Vencimiento**.
2. En **Presentación** elige si vendes por unidad, blíster o caja. Solo aparecen las que tienen precio en esa remesa, con las unidades que trae cada una; debajo se ve el **Precio** que se cobra.
3. Escribe la **Cantidad** y pulsa **Agregar producto**. La cantidad cuenta lo que elegiste: 2 con «Blíster de 10» son 20 unidades.
4. La línea aparece en el **Detalle de la venta**, con su presentación, su precio y su subtotal, y el **Total** se actualiza. Si agregas otra vez la misma remesa en la misma presentación, se suma la cantidad; en otra presentación, va en otra línea.
5. Si el medicamento tiene una restricción de venta, aparece un aviso debajo del botón, por ejemplo «Consultar dosis recomendada antes de la venta.». Algunas restricciones impiden agregar la línea.

Mensajes que pueden aparecer:

| Mensaje | Qué hacer |
| --- | --- |
| «Ingrese una cantidad entera mayor que cero.» | Corrige la cantidad. |
| «La cantidad supera el stock de la remesa (N unidades).» | Reduce la cantidad o elige otra remesa. Se cuentan todas las líneas de esa remesa, en unidades. |
| «La remesa está vencida y no puede venderse» | Elige otra remesa. |
| «No hay una remesa vendible para este medicamento.» | El medicamento no se puede vender ahora. |

Para quitar una unidad, un blíster o una caja de una línea, selecciónala y pulsa **Quitar uno**. Para quitar la línea completa, selecciónala en el detalle y pulsa **Quitar producto**. Elige también el **Método de pago**: solo aparecen los métodos activos.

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

![Confirmación de la baja de un medicamento](img/inventario-baja-confirmacion.png)

Si el medicamento nunca tuvo remesas ni otros registros, se elimina. Si los tiene, queda **Descontinuado**: deja de venderse, pero su historial se conserva.

## Métodos de pago (PAG)

Los métodos de pago son las formas en que el cliente paga una venta: efectivo, Yape, tarjeta… Solo los métodos **Activos** se ofrecen al registrar una venta.

Los dos roles pueden consultar. Solo el Administrador puede crear, modificar y dar de baja.

![Pantalla de Métodos de pago](img/metodos-pago-consulta.png)

### Consultar métodos de pago

1. Abre **Métodos de pago** en el menú. La pantalla muestra todos los métodos.
2. Para filtrar, escribe parte del nombre en **Método de pago**, elige un **Estado** («Todos», «Activo» o «Inactivo») y pulsa **Buscar**. Sin criterios, aparecen todos.
3. El resultado se ve en tarjetas y en la tabla de la derecha. Pulsa una tarjeta o una fila para ver el método en la ficha.

### Crear un método de pago

1. Escribe el nombre en la ficha, en **Nombre del Método**, y elige el **Estado**.
2. Pulsa **Crear**. Aparece «Método de pago registrado correctamente».

![Método de pago registrado](img/metodos-pago-alta.png)

El nombre es obligatorio, tiene como máximo 50 caracteres y no puede repetir el de otro método (sin importar mayúsculas).

### Modificar un método de pago

1. Selecciona el método en una tarjeta o en la tabla.
2. Pulsa **Modificar**, cambia el nombre o el estado y pulsa **Guardar cambios**. Aparece «Método de pago actualizado correctamente».

Si lo pasas a **Inactivo**, deja de ofrecerse en las ventas nuevas; las ventas ya registradas no cambian.

### Dar de baja un método de pago

1. Selecciona el método y pulsa **Eliminar**.
2. Confirma con **Sí, Confirmar Acción**, o pulsa **Cancelar** (o Escape) para no hacer nada.

![Confirmación de la baja de un método de pago](img/metodos-pago-baja-confirmacion.png)

Si el método nunca se usó en una venta, se elimina. Si ya se usó, queda **Inactivo** para conservar las ventas registradas.

## Usuarios (USR)

Aquí se gestionan las cuentas con las que se entra a FARMASIL. Solo el Administrador puede abrir este módulo. Las contraseñas nunca se muestran en la lista.

![Pantalla de Gestión de Usuarios](img/usuarios-consulta.png)

### Consultar cuentas

1. Abre **Usuarios** en el menú. La pantalla muestra todas las cuentas.
2. Para filtrar, escribe el nombre de usuario, elige un **Rol** («Todos», «Administrador» o «Tecnico») y pulsa **Buscar**.
3. Las cuentas se ven en tarjetas y en la **Tabla de Usuarios**, con su rol y estado. Pulsa una tarjeta o una fila para cargar la cuenta en la ficha.

### Crear una cuenta

1. En la **Ficha de Usuario**, escribe el nombre de usuario y la contraseña, y elige el rol y el estado.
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

![Confirmación de la baja de una cuenta](img/usuarios-baja-confirmacion.png)

Si la cuenta nunca registró operaciones, se elimina. Si las registró, queda **Inactivo**: ya no puede entrar, pero sus ventas y demás registros se conservan. No puedes dar de baja la cuenta con la que entraste.

## Proveedores (PRV)

Aquí se gestionan los proveedores de la botica. Solo el Administrador puede abrir este módulo.

![Pantalla de Proveedores](img/proveedores-consulta.png)

### Consultar proveedores

1. Abre **Proveedores** en el menú. La pantalla muestra todos los proveedores.
2. Para filtrar, escribe el RUC o parte de la razón social en **Proveedor**, elige un **Estado** («Todos», «Activo» o «Inactivo») y pulsa **Buscar**.
3. El resultado se ve en tarjetas y en la tabla, con el teléfono. Selecciona una tarjeta o una fila para cargar el proveedor en la **Ficha del proveedor**.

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

![Confirmación de la baja de un proveedor](img/proveedores-baja-confirmacion.png)

Si el proveedor tiene una orden de devolución pendiente, la baja no se hace y aparece «El proveedor tiene órdenes de devolución pendientes de despacho». Si tiene medicamentos u otros registros, queda **Inactivo**. Si no tiene ninguno, se elimina.

## Lotes (LOT)

Cada remesa es un lote de un medicamento recibido de un proveedor, con su tipo, su marca, su número de lote, su fecha de vencimiento, sus existencias y sus precios. Las existencias se cuentan siempre en **unidades**: la pieza más pequeña que se vende, aunque la remesa llegue en blísteres o cajas. La suma de las remesas es el stock del medicamento.

Los dos roles pueden consultar, registrar y actualizar. Solo el Administrador puede dar de baja y ver el **Historial**.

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

Solo el Administrador. Selecciona la remesa y abre la pestaña **Historial**. Muestra cada cambio de stock, del más reciente al más antiguo: la fecha, el tipo, las unidades que entraron o salieron, el stock que quedó, el costo, el motivo si fue una baja y quién lo hizo.

| Tipo | Cuándo aparece |
| --- | --- |
| Ingreso | Al registrar la remesa o sumarle otra entrega. |
| Venta | Al vender, o al aumentar la cantidad en una venta ya registrada. |
| Restitución | Al quitar unidades de una venta ya registrada o al eliminarla. |
| Devolución | Al completar una orden de devolución al proveedor. |
| Ajuste | Al corregir las existencias en **Actualizar**. |
| Baja | Al dar de baja la remesa. |
