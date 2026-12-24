# Educciones de Requisitos — FARMASIL

## Nota sobre códigos reservados

Los códigos **EDU-0005, EDU-0006, EDU-0007 y EDU-0008** no se encuentran en uso. Los requisitos que ocupaban ese rango fueron analizados durante la trazabilidad y resultaron ser **requisitos no funcionales**, por lo que se retiraron de la etapa de educción y se trasladaron al catálogo de requisitos no funcionales (`RequisitosNoFuncionales.md`).

Los códigos se mantienen reservados y **no se reasignan**, de modo que el salto de numeración deje constancia de la depuración realizada. Las educciones vigentes son catorce: EDU-0001 a EDU-0004 y EDU-0009 a EDU-0018.

## Mapa de módulos

| Módulo | Educción | Nombre | Ilaciones | Especificaciones |
| --- | --- | --- | --- | --- |
| 1 | EDU-0001 | Gestión de ventas | ILA-0001 a ILA-0004 | ESP-0001 a ESP-0004 |
| 2 | EDU-0002 | Gestión de inventario | ILA-0005 a ILA-0008 | ESP-0005 a ESP-0008 |
| 2 | EDU-0018 | Gestión de acciones terapéuticas | ILA-0053 a ILA-0056 | ESP-0053 a ESP-0056 |
| 3 | EDU-0003 | Gestión de notas de venta | ILA-0009 a ILA-0012 | ESP-0009 a ESP-0012 |
| 4 | EDU-0004 | Gestión de alertas de productos vencidos | ILA-0013 a ILA-0016 | ESP-0013 a ESP-0016 |
| 5 | EDU-0009 | Gestión de métodos de pago | ILA-0017 a ILA-0020 | ESP-0017 a ESP-0020 |
| 6 | EDU-0010 | Gestión de reportes de ventas | ILA-0021 a ILA-0024 | ESP-0021 a ESP-0024 |
| 7 | EDU-0011 | Gestión de devoluciones a proveedores | ILA-0025 a ILA-0028 | ESP-0025 a ESP-0028 |
| 8 | EDU-0012 | Gestión de alertas de restricciones de venta | ILA-0029 a ILA-0032 | ESP-0029 a ESP-0032 |
| 9 | EDU-0013 | Gestión de usuarios | ILA-0033 a ILA-0036 | ESP-0033 a ESP-0036 |
| 10 | EDU-0014 | Gestión de proveedores | ILA-0037 a ILA-0040 | ESP-0037 a ESP-0040 |
| 11 | EDU-0015 | Gestión de lotes | ILA-0041 a ILA-0044, ILA-0057 | ESP-0041 a ESP-0044, ESP-0057 |
| 12 | EDU-0016 | Gestión de reabastecimiento | ILA-0045 a ILA-0048 | ESP-0045 a ESP-0048 |
| 13 | EDU-0017 | Gestión de comparación de precios de proveedores | ILA-0049 a ILA-0052 | ESP-0049 a ESP-0052 |

---

## Módulo 1 — Gestión de ventas

| Código educción | EDU-0001 |
| --- | --- |
| Nombre | Gestión de ventas |
| Versión | 06.00 |
| Fecha | 23/12/2026 |
| Autor de la plantilla | AUT-0005 |
| Actor | ACT-0002 |
| Fuente | FUE-0001, Revisión de los mockups con la dueña (07/11/2026), Primera visita a la farmacia (22/12/2026) |
| Experto | Ninguno |
| Código ilación | ILA-0001, ILA-0002, ILA-0003, ILA-0004 |
| Descripción | La técnica farmacéutica manifiesta la necesidad de registrar digitalmente las ventas realizadas en la farmacia, almacenando información como:<br>• Fecha<br>• Productos vendidos<br>• Cantidades, por unidad, blíster o caja<br>• Método de pago<br>El módulo debe permitir crear, leer, actualizar y borrar registros de ventas.<br>En la revisión de los mockups, la dueña pidió que la pantalla de registro de venta se organice en tres secciones:<br>• Vista del inventario: el catálogo de los medicamentos que se pueden vender, con un buscador y un filtro.<br>• Detalle del medicamento: el medicamento elegido, con la remesa que corresponde vender primero según su vencimiento, la opción de elegir otra remesa, la presentación (unidad, blíster o caja) con su precio y la cantidad. Muestra solo datos que ya existen: nombre, acción terapéutica y stock vendible.<br>• Detalle de la venta: las líneas de la venta, la opción de quitar una línea, el monto total, el método de pago y el registro de la venta. |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Actualmente las ventas se registran de manera manual mediante boletas físicas y apoyo parcial del sistema POS.<br>**Versión 05.00:** (issue #65; DEC-066) se incorpora el pedido que hizo la dueña en la revisión de los mockups: la pantalla de ventas se organiza en tres secciones. Es un pedido nuevo de la clienta, por eso se modifica la educción; DEC-042 solo impide modificar las educciones para interpretar un mockup. Siguen fuera de alcance el visor 3D, las sugerencias y la ubicación (PEN-027, PEN-030, PEN-029).<br>**Versión 06.00:** (issue #314, DEC-135) en la primera visita la dueña pidió vender por unidad, blíster y caja, cada uno con su precio (parte de PEN-010). |

---

## Módulo 2 — Gestión de inventario

| Código educción | EDU-0002 |
| --- | --- |
| Nombre | Gestión de inventario |
| Versión | 08.00 |
| Fecha | 23/12/2026 |
| Autor de la plantilla | AUT-0005 |
| Actor | ACT-0001 |
| Fuente | FUE-0004, FUE-0005, Primera visita a la farmacia (22/12/2026) |
| Experto | Ninguno |
| Código ilación | ILA-0005, ILA-0006, ILA-0007, ILA-0008 |
| Descripción | El módulo debe permitir al usuario la creación, lectura, actualización y eliminación de los medicamentos del catálogo de la farmacia, cuyos datos son:<br>• Código<br>• Nombre del producto<br>• Acciones terapéuticas, una o más, que se administran en EDU-0018<br>• Proveedor que lo abastece<br>• Códigos de barras, cada uno de un solo tipo y marca<br>El número de lote, la fecha de vencimiento, las existencias y los precios no son atributos del medicamento sino de cada remesa recibida, y se gestionan en EDU-0015. |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | La técnica farmacéutica manifiesta la necesidad de mantener información actualizada del stock y productos farmacéuticos en tiempo real para evitar pérdidas y desabastecimiento.<br>El actor pasó de ACT-0002 a ACT-0001: en la Sección 1 del Registro de Entrevista 1, a la pregunta "¿Quién autoriza el ingreso de nuevos productos al inventario?", se responde que la dueña autoriza personalmente. RNF-0006 reserva además la modificación de precios y la eliminación de productos al rol Administrador. La consulta de inventario permanece disponible para ambos roles, según la Matriz de Actores, Roles y Permisos.<br>En la versión 05.00 el lote, el vencimiento y el stock se trasladaron a EDU-0015: un mismo medicamento convive en el estante en remesas con vencimientos distintos, y tratarlos como atributos del producto obligaba a duplicar el medicamento en el catálogo.<br>**Versión 06.00:** (issue #313, DEC-137) el nombre lleva el medicamento, la concentración y la forma, sin la marca, que es de cada remesa. El medicamento conserva los códigos de barras de sus marcas, pedidos por la dueña en la primera visita.<br>**Versión 07.00:** (issue #314, DEC-135) el precio deja de ser del medicamento: cambia con la marca y con cada compra, según la dueña en la primera visita, y pasa a la remesa (EDU-0015).<br>**Versión 08.00:** (issue #315, DEC-136) la dueña quiere clasificar un medicamento por varias acciones terapéuticas, no por una sola. |

| Código educción | EDU-0018 |
| --- | --- |
| Nombre | Gestión de acciones terapéuticas |
| Versión | 01.00 |
| Fecha | 23/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Primera visita a la farmacia (22/12/2026) |
| Experto | Ninguno |
| Código ilación | ILA-0053, ILA-0054, ILA-0055, ILA-0056 |
| Descripción | La dueña pide clasificar cada medicamento por una o más acciones terapéuticas y administrar ella misma la lista de acciones, para que todos usen los mismos nombres al registrar y al filtrar. El módulo debe permitir consultar, crear, corregir y desactivar acciones terapéuticas, cuyos datos son:<br>• Nombre, que no se repite aunque cambien las mayúsculas o las tildes<br>• Estado: activa o inactiva<br>Una acción desactivada se conserva en los medicamentos que ya la tienen y no se ofrece a otros. |
| Importancia | Media |
| Estado | Concluido |
| Comentario | Pertenece al módulo 2, Inventario: no es un módulo nuevo (DEC-136, issue #315). La administra solo el Administrador, como el resto de los datos del catálogo; el personal técnico ve las acciones en cada medicamento y en los filtros. Borrar o fusionar acciones no se pidió: una mal escrita se corrige cambiándole el nombre. |

---

## Módulo 3 — Gestión de notas de venta

| Código educción | EDU-0003 |
| --- | --- |
| Nombre | Gestión de notas de venta |
| Versión | 05.00 |
| Fecha | 23/12/2026 |
| Autor de la plantilla | AUT-0006 |
| Actor | ACT-0002 |
| Fuente | FUE-0002, FUE-0003, Primera visita a la farmacia (22/12/2026) |
| Experto | Ninguno |
| Código ilación | ILA-0009, ILA-0010, ILA-0011, ILA-0012 |
| Descripción | La dueña de la farmacia manifiesta la necesidad de entregar al cliente el detalle de su compra y de conservarlo asociado a la venta. Ese detalle no reemplaza a la boleta.<br>Por lo que el módulo deberá permitir generar, consultar, descargar y anular notas de venta sin validez tributaria. |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Hasta la versión 04.00: la información tributaria es importante para agilizar el proceso de declaración y pago de impuestos.<br>**Versión 05.00:** (issue #317, DEC-139) en la primera visita a la farmacia (22/12/2026) la dueña pidió que el módulo genere notas de venta, con el detalle de la compra y sin validez tributaria. No quiere registrar ni imprimir aquí sus boletas: las sigue emitiendo en su talonario cuando se las piden. Hasta la versión 04.00 el módulo registraba comprobantes de pago para facilitar el control tributario ante la SUNAT. |

---

## Módulo 4 — Gestión de alertas de productos vencidos

| Código educción | EDU-0004 |
| --- | --- |
| Nombre | Gestión de alertas de productos vencidos |
| Versión | 06.00 |
| Fecha | 24/12/2026 |
| Autor de la plantilla | AUT-0005 |
| Actor | ACT-0002 |
| Fuente | Entrevista 1 |
| Experto | Ninguno |
| Código ilación | ILA-0013, ILA-0014, ILA-0015, ILA-0016 |
| Descripción | El sistema debe emitir alertas y bloquear para la venta aquellas remesas de medicamentos, registradas según EDU-0015, que cumplan con los siguientes criterios de riesgo:<br>• Lote defectuoso registrado<br>• Fecha de vencimiento dentro del margen de anticipación configurado en el sistema, cuyo valor por defecto es de 2 meses<br>• Lote con alerta sanitaria activa emitida por la DIGEMID<br>El módulo debe crear, actualizar y cerrar alertas, que se conservan con su fecha y su usuario, tanto en un panel de alertas como en el módulo de ventas. |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | La farmacia requiere anticipación suficiente para gestionar devoluciones a proveedores.<br>El presente requisito tuvo origen en las siguientes preguntas del Registro de Entrevista 1:<br>• Sección 3, pregunta "¿Desea alertas de productos próximos a vencer?", respondida con un margen de 2 meses de anticipación.<br>• Sección 6, pregunta sobre el rastreo de lotes específicos ante una alerta sanitaria o retiro de producto, donde se indica que la química farmacéutica recibe las alertas de la DIGEMID.<br>Pendiente asignar el código FUE definitivo al Registro de Entrevista 1 en el catálogo de fuentes.<br>En la versión 05.00 la alerta pasó a levantarse sobre la remesa y no sobre el medicamento: bloquear el producto completo porque una de sus remesas vence impedía vender las remesas sanas del mismo estante.<br>**Versión 06.00:** (issue #316, DEC-138) la dueña quiere conservar las alertas ya atendidas, así que se cierran en lugar de borrarse. |

---

## Módulo 5 — Gestión de métodos de pago

| Código educción | EDU-0009 |
| --- | --- |
| Nombre | Gestión de métodos de pago |
| Versión | 04.00 |
| Fecha | 05/09/2026 |
| Autor de la plantilla | AUT-0002 |
| Actor | ACT-0001 |
| Fuente | FUE-0002 |
| Experto | Ninguno |
| Código ilación | ILA-0017, ILA-0018, ILA-0019, ILA-0020 |
| Descripción | La dueña de la farmacia manifiesta la necesidad de que el sistema permita gestionar los métodos de pago utilizados en las ventas. El módulo deberá permitir registrar, visualizar, modificar y desactivar métodos de pago como efectivo, tarjeta, Yape y Plin, para que posteriormente puedan ser seleccionados durante el proceso de venta. |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | El negocio utiliza pagos en efectivo y aplicaciones digitales como Yape, Plin y tarjeta, integrados a través del POS. |

---

## Módulo 6 — Gestión de reportes de ventas

| Código educción | EDU-0010 |
| --- | --- |
| Nombre | Gestión de reportes de ventas |
| Versión | 05.00 |
| Fecha | 05/09/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | FUE-0002 |
| Experto | Ninguno |
| Código ilación | ILA-0021, ILA-0022, ILA-0023, ILA-0024 |
| Descripción | La dueña manifiesta la necesidad de obtener reportes periódicos relacionados con ventas y movimientos de productos. Dichos reportes deberán incluir:<br>• El detalle del dinero recaudado<br>• La cantidad de productos vendidos<br>• Las fechas de las transacciones<br>• La identificación del personal que realizó la venta<br>El módulo permitirá generar los reportes, mostrarlos en un panel dedicado y administrar los reportes ya generados, pudiendo recalcular su intervalo o eliminarlos. Las ventas que dan origen a un reporte nunca se ven afectadas por estas operaciones. |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | Actualmente no existe un control consolidado de ventas.<br>La versión anterior declaraba que el módulo no permitiría modificación ni eliminación, lo que dejaba incompletas dos de las cuatro fases del CRUD y contradecía a ILA-0023 e ILA-0024. Se amplió el alcance distinguiendo el reporte generado, que sí es administrable, de las ventas de origen, que son inmutables.<br>La identificación del personal que realizó la venta depende de EDU-0013 y del campo `id_usuario` en `TBL_REGISTRO_VENTAS`. |

---

## Módulo 7 — Gestión de devoluciones a proveedores

| Código educción | EDU-0011 |
| --- | --- |
| Nombre | Gestión de devoluciones a proveedores |
| Versión | 05.00 |
| Fecha | 05/09/2026 |
| Autor de la plantilla | AUT-0004 |
| Actor | ACT-0001 |
| Fuente | Entrevista 1 |
| Experto | Ninguno |
| Código ilación | ILA-0025, ILA-0026, ILA-0027, ILA-0028 |
| Descripción | El sistema debe incluir un módulo de gestión de devoluciones que consolide automáticamente en un listado de "Cuarentena" o "Por vencer" todas las remesas de medicamentos cuyo margen de vida útil sea igual o menor a 2 meses, permitiendo generar, listar, modificar y eliminar órdenes de devolución. Cada línea de una orden identifica la remesa concreta que se devuelve, ya que el proveedor tramita la devolución contra el número de lote. |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | La dueña manifestó que los proveedores no aceptan la devolución de los productos si el defecto no se reporta con al menos 2 meses de anticipación al vencimiento.<br>El presente requisito tuvo origen en las siguientes preguntas del Registro de Entrevista 1:<br>• Sección 1, preguntas "¿Manejan devoluciones? ¿En qué condiciones?" y "¿Cómo se maneja la devolución de productos vencidos o en mal estado?".<br>• Sección 6, pregunta sobre la anticipación necesaria para las alertas de devolución a proveedores.<br>Pendiente asignar el código FUE definitivo al Registro de Entrevista 1 en el catálogo de fuentes. |

---

## Módulo 8 — Gestión de alertas de restricciones de venta

| Código educción | EDU-0012 |
| --- | --- |
| Nombre | Gestión de alertas de restricciones de venta |
| Versión | 05.00 |
| Fecha | 05/09/2026 |
| Autor de la plantilla | AUT-0004 |
| Actor | ACT-0001 |
| Fuente | Entrevista 1 |
| Experto | Ninguno |
| Código ilación | ILA-0029, ILA-0030, ILA-0031, ILA-0032 |
| Descripción | Se necesita que el sistema emita alertas en pantalla cuando se detecte la venta de productos con restricciones legales o sanitarias para poblaciones vulnerables (VIH, cáncer, mujeres embarazadas y neonatos). Por lo que el módulo deberá generarlas, almacenarlas, mostrarlas y permitir eliminarlas, además de contar con un panel dedicado a su gestión. |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | La dueña comenta que con frecuencia llegan pacientes solicitando medicamentos cuya venta está restringida para el tipo de cliente que intenta adquirirlos.<br>El presente requisito tuvo origen en la Sección 1 del Registro de Entrevista 1, pregunta "¿Existen restricciones de venta por edad o tipo de cliente?", respondida indicando limitaciones para personas con VIH, cáncer, embarazadas y neonatos.<br>Pendiente asignar el código FUE definitivo al Registro de Entrevista 1 en el catálogo de fuentes.<br>El actor pasó de ACT-0002 a ACT-0001: definir qué medicamento se bloquea para qué grupo de riesgo es una decisión de farmacovigilancia que corresponde a la dueña, quien además mantiene el contacto con la química farmacéutica y con DIGEMID. La consulta de las restricciones permanece disponible para ambos roles, ya que la técnica necesita verificarlas durante la atención. |

---

## Módulo 9 — Gestión de usuarios

| Código educción | EDU-0013 |
| --- | --- |
| Nombre | Gestión de usuarios |
| Versión | 01.00 |
| Fecha | 05/09/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Consulta posterior al cliente |
| Experto | Ninguno |
| Código ilación | ILA-0033, ILA-0034, ILA-0035, ILA-0036 |
| Descripción | La dueña de la farmacia manifiesta la necesidad de verificar la identidad del personal que opera el sistema, de modo que toda venta y toda orden de devolución quede asociada a la persona que la realizó. El módulo debe permitir crear, consultar, actualizar y dar de baja las cuentas del personal, gestionando:<br>• Nombre de usuario<br>• Contraseña<br>• Rol dentro del sistema (administrador o técnico)<br>• Estado de la cuenta (activo o inactivo)<br>La administración de las cuentas es responsabilidad exclusiva de la dueña. |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | La dueña indicó en una consulta posterior que sí desea una comprobación de identidad para saber quién realiza cada venta, ampliando lo declarado inicialmente.<br>Este módulo es el que hace implementable a RNF-0006 (control de acceso y gestión de roles): RNF-0006 define el atributo de calidad de seguridad y el ingreso mediante usuario y contraseña, mientras esta educción define la gestión funcional de las cuentas sobre las que ese control opera. El inicio y el cierre de sesión permanecen documentados en RNF-0006 y no se descomponen en ilaciones, por no constituir un ciclo CRUD sobre una entidad del negocio.<br>Pendiente registrar formalmente la consulta al cliente como fuente y asignarle su código FUE. |

---

## Módulo 10 — Gestión de proveedores

| Código educción | EDU-0014 |
| --- | --- |
| Nombre | Gestión de proveedores |
| Versión | 01.00 |
| Fecha | 05/09/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Entrevista 1 |
| Experto | Ninguno |
| Código ilación | ILA-0037, ILA-0038, ILA-0039, ILA-0040 |
| Descripción | La dueña manifiesta la necesidad de mantener el registro de las droguerías y distribuidoras farmacéuticas que abastecen a la farmacia, para poder identificarlas al momento de tramitar una devolución. El módulo debe permitir crear, consultar, actualizar y dar de baja proveedores, gestionando:<br>• RUC<br>• Razón social<br>• Teléfono de contacto<br>• Estado del proveedor (activo o inactivo)<br>La administración de los proveedores es responsabilidad exclusiva de la dueña. |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | La tabla `TBL_PROVEEDORES` ya existía en el Diccionario de Datos y es referenciada desde `TBL_PRODUCTOS` y `TBL_ORDENES_DEVOLUCION`, pero ninguna educción respaldaba su existencia ni definía cómo se alimenta. Esta educción cierra ese vacío.<br>El presente requisito tuvo origen en la Sección 1 del Registro de Entrevista 1, preguntas "¿Cómo seleccionan a los proveedores?" y "¿Manejan devoluciones? ¿En qué condiciones?", donde se describe que las droguerías y distribuidoras exhiben catálogos y que la devolución se coordina directamente con ellas.<br>Pendiente asignar el código FUE definitivo al Registro de Entrevista 1 en el catálogo de fuentes. |

---

## Módulo 11 — Gestión de lotes

| Código educción | EDU-0015 |
| --- | --- |
| Nombre | Gestión de lotes |
| Versión | 04.00 |
| Fecha | 24/12/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001, ACT-0002 |
| Fuente | Entrevista 1, Primera visita a la farmacia (22/12/2026) |
| Experto | Ninguno |
| Código ilación | ILA-0041, ILA-0042, ILA-0043, ILA-0044, ILA-0057 |
| Descripción | La farmacia recibe un mismo medicamento en remesas sucesivas, con números de lote y fechas de vencimiento distintos, que conviven en el estante. El módulo debe permitir crear, consultar, actualizar y dar de baja las remesas de cada medicamento, gestionando:<br>• Medicamento del catálogo al que pertenece<br>• Tipo, genérico o comercial, y marca o laboratorio<br>• Número de lote<br>• Fecha de vencimiento<br>• Existencias de la remesa, en unidades<br>• Precio por unidad y, si se vende así, por blíster y por caja, con las unidades que trae cada uno<br>• Costo, si se conoce<br>• Fecha de ingreso al almacén<br>• Estado de la remesa<br>• Historial de los cambios de stock, con quién los hizo y, en las bajas, por qué<br>Las ventas descuentan de una remesa concreta, las alertas de vencimiento se levantan sobre una remesa, y las órdenes de devolución identifican la remesa que se retira. |
| Importancia | Vital |
| Estado | Concluido |
| Comentario | El presente requisito tuvo origen en la Sección 6 del Registro de Entrevista 1, en la pregunta sobre si el sistema debería permitir rastrear lotes específicos ante una alerta sanitaria o retiro de producto, respondida afirmativamente e indicando que la química farmacéutica recibe esas alertas de la DIGEMID. Sin una entidad de remesa, ese rastreo es imposible: el sistema no podría responder qué se vendió de un lote retirado.<br>Se constituye como educción propia y no como ampliación de EDU-0002 porque la remesa es una entidad distinta del medicamento, con su propio ciclo CRUD. Incorporarla al módulo de inventario habría dejado a esa educción con ocho operaciones, rompiendo la estructura de cuatro fases por educción que sigue todo el catálogo.<br>Pendiente asignar el código FUE definitivo al Registro de Entrevista 1 en el catálogo de fuentes.<br>**Versión 02.00:** (issue #313, DEC-137) en la primera visita la dueña pidió distinguir el medicamento genérico del comercial y registrar con lector. El mismo medicamento llega de distintas marcas, así que el tipo y la marca son de la remesa.<br>**Versión 03.00:** (issue #314, DEC-135) en la primera visita la dueña explicó que el precio y las presentaciones cambian con la marca y con cada compra, y pidió registrar el costo. Si una remesa llega en varias entregas, se anota en el mismo lote con las existencias sumadas.<br>**Versión 04.00:** (issue #316, DEC-138) en la primera visita la dueña pidió que el técnico también registre y actualice las remesas, y saber quién movió el stock y por qué. Se agrega ILA-0057, la quinta operación de esta educción. |

---

## Módulo 12 — Gestión de reabastecimiento

| Código educción | EDU-0016 |
| --- | --- |
| Nombre | Gestión de reabastecimiento |
| Versión | 01.00 |
| Fecha | 02/10/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Entrevista 3 |
| Experto | Ninguno |
| Código ilación | ILA-0045, ILA-0046, ILA-0047, ILA-0048 |
| Descripción | La dueña de la farmacia manifiesta la necesidad de anticipar cuándo un medicamento está por agotarse, para poder solicitar cotizaciones a los proveedores antes de quedarse sin stock. El sistema debe permitir configurar, por cada medicamento del catálogo, un umbral mínimo de existencias (`stock_minimo`) y mantener, a partir de ese umbral, una lista de reabastecimiento que:<br>• Se alimenta automáticamente, mediante un proceso periódico (cada 15 días aproximadamente), con los medicamentos cuyo stock consolidado haya caído por debajo de su `stock_minimo`.<br>• Admite también la incorporación manual de productos que no estén por agotarse pero que la dueña desee cotizar igual (por ejemplo, una oferta detectada en el catálogo de un proveedor).<br>• Permite marcar manualmente un ítem como urgente, para resaltarlo visualmente (en rojo) frente al resto de la lista.<br>El módulo debe permitir crear, consultar, actualizar y eliminar los ítems de esta lista. |
| Importancia | Vital |
| Estado | Pendiente |
| Comentario | Módulo nuevo, derivado de la Entrevista 3, realizada a la dueña tras su solicitud de incluir una funcionalidad de comparación de precios de proveedores. Durante esa entrevista la dueña describió además la necesidad de una alerta de stock bajo configurable por medicamento ("avísame cuando falten 4 blísteres"), distinta de EDU-0004 (que alerta por vencimiento, no por cantidad).<br>Requiere el campo nuevo `TBL_PRODUCTOS.stock_minimo`, capturado desde EDU-0002 (ver corrección a ILA-0005 e ILA-0007 en la Sección 4) e incorporado en el Diccionario de Datos v05.00.<br>La generación automática periódica de ítems se documenta como proceso de sistema, análogo al que alimenta las alertas de vencimiento de ILA-0013: no existe todavía un requisito no funcional formal que lo respalde, igual que ocurre con aquel. Ver Anexo en `02-ilaciones.md`.<br>Pendiente asignar el código FUE definitivo a la Entrevista 3 en el catálogo de fuentes. |

---

## Módulo 13 — Gestión de comparación de precios de proveedores

| Código educción | EDU-0017 |
| --- | --- |
| Nombre | Gestión de comparación de precios de proveedores |
| Versión | 01.00 |
| Fecha | 02/10/2026 |
| Autor de la plantilla | AUT-0001 |
| Actor | ACT-0001 |
| Fuente | Entrevista 3 |
| Experto | Ninguno |
| Código ilación | ILA-0049, ILA-0050, ILA-0051, ILA-0052 |
| Descripción | La dueña manifiesta la necesidad de comparar, para un mismo medicamento, el precio ofrecido por distintos proveedores antes de decidir a quién comprarle, ya que hoy esa comparación se hace de memoria o revisando catálogos en papel. Dado que el sistema no tiene integración alguna con los proveedores (los precios se obtienen por teléfono, visita presencial o catálogo en PDF/CSV), el registro de cada cotización es manual. El módulo debe permitir registrar, consultar, actualizar y eliminar cotizaciones de precio por medicamento y proveedor, conservando el historial completo (cada cotización nueva es una fila adicional, nunca sobrescribe a la anterior), de modo que la comparación siempre se resuelva contra la cotización más reciente de cada proveedor. A partir de la lista de reabastecimiento (EDU-0016) y de esta comparación, el sistema debe permitir generar un archivo CSV por proveedor, con únicamente los medicamentos que se decide pedirle a ese proveedor en particular. |
| Importancia | Vital |
| Estado | Pendiente |
| Comentario | Módulo nuevo, derivado de la Entrevista 3. La dueña confirmó que desea mantener separada la cotización por proveedor, no un precio único por medicamento, y que el intercambio de información con los proveedores seguirá siendo manual porque no existe integración por API ni por internet con ellos.<br>La exportación por proveedor es una operación efímera, sin tabla ni historial propio (decisión confirmada con la dueña): genera un archivo a partir de la lista de reabastecimiento y de la cotización vigente, pero no persiste ningún registro de la exportación en sí. A diferencia de EDU-0010, cuyos reportes sí se indexan en `TBL_REPORTES_VENTAS`.<br>Pendiente asignar el código FUE definitivo a la Entrevista 3 en el catálogo de fuentes. |



> **Versión corregida y consolidada (v04.00 — 05/09/2026).** Cambios respecto a la versión anterior:
> - Se completó el campo **Código ilación** en las 8 educciones. En la versión anterior las 8 decían `Pendiente`, lo que rompía la cadena de trazabilidad EDU→ILA→ESP exigida por el catálogo de requisitos.
> - Se documentó la **reserva de los códigos EDU-0005 a EDU-0008**, que corresponden a requisitos reclasificados como no funcionales. El salto de numeración es intencional y no debe renumerarse.
> - **EDU-0004, EDU-0011 y EDU-0012** tenían `Fuente = Ninguno`. Se corrigió: las tres se originan en el Registro de Entrevista 1, y se documentó en el campo Comentario la pregunta concreta que les dio origen, siguiendo el criterio del capítulo 4 del catálogo de requisitos.
> - Se unificó el formato de fecha a `dd/mm/aaaa` y se retiró el marcado inconsistente heredado de la exportación del documento original.
> - Se corrigieron tildes y mayúsculas en los nombres de EDU-0003 y EDU-0012.
> - Se hizo explícito en EDU-0004 el umbral de 2 meses, que ya estaba declarado en EDU-0011 pero en EDU-0004 aparecía solo como "configuración del sistema". Ambas educciones ahora expresan el mismo criterio.
>
> **Ampliación del 05/09/2026.** Tras una consulta posterior a la dueña de la farmacia se incorporaron dos educciones nuevas y se amplió una existente:
> - **EDU-0013 (Gestión de usuarios)**, nueva. La dueña confirmó que requiere verificación de identidad para saber qué personal realiza cada venta. Es además el módulo que hace implementable a RNF-0006 (control de acceso y gestión de roles).
> - **EDU-0014 (Gestión de proveedores)**, nueva. Formaliza el registro de las droguerías y distribuidoras con RUC, razón social y teléfono, dato que hasta ahora se usaba en el modelo (`TBL_PROVEEDORES`, referenciada desde productos y devoluciones) sin ninguna educción que lo respaldara.
> - **EDU-0010 (Reportes)** se amplió para autorizar la administración de los reportes ya generados, resolviendo la contradicción con ILA-0023 e ILA-0024.
>
> **Ampliación del 05/09/2026 (lotes).** Tras la decisión del equipo de incorporar `TBL_LOTES` al modelo, se agregó **EDU-0015 (Gestión de lotes)** y se ajustaron EDU-0002, EDU-0004 y EDU-0011, que hasta ahora describían el lote como un atributo del medicamento.
>
> **Ampliación del 02/10/2026 (reabastecimiento y comparación de precios).** Tras la Entrevista 3 con la dueña se agregaron **EDU-0016 (Gestión de reabastecimiento)** y **EDU-0017 (Gestión de comparación de precios de proveedores)**, ambas exclusivas del rol Administrador. Decisiones confirmadas con la dueña: el umbral de stock mínimo se configura por medicamento (`TBL_PRODUCTOS.stock_minimo`, capturado desde EDU-0002); cada cotización de proveedor es una fila nueva con fecha y nunca se sobrescribe; la exportación de pedidos por proveedor es efímera y no deja historial en la base de datos; y el proveedor real de cada remesa se registra en `TBL_LOTES.id_proveedor`, lo que corrige ILA-0025/ESP-0025 y amplía ILA-0041/ILA-0043 e ILA-0005/ILA-0007. El código FUE de la Entrevista 3 queda pendiente de asignar.
>
> **Ampliación del 13/11/2026 (ventas).** En la revisión de los mockups con la dueña (07/11/2026) se pidió organizar la pantalla de ventas en tres secciones: vista del inventario, detalle del medicamento y detalle de la venta. **EDU-0001** pasa a la versión 05.00 y agrega esa revisión a su fuente (DEC-066, issue #65).
>
> **Ampliación del 23/12/2026 (notas de venta).** En la primera visita a la farmacia (22/12/2026) la dueña pidió que el módulo 3 genere notas de venta sin validez tributaria, en lugar de registrar boletas y facturas. **EDU-0003** pasa a la versión 05.00, cambia de nombre y agrega la visita a su fuente (DEC-139, issue #317).
>
> **Ampliación del 23/12/2026 (acciones terapéuticas).** En la misma visita la dueña pidió clasificar un medicamento por varias acciones terapéuticas y administrarlas. Se agrega **EDU-0018 (Gestión de acciones terapéuticas)** dentro del módulo 2 y **EDU-0002** pasa a la versión 08.00 (DEC-136, issue #315).
>
> El inicio y cierre de sesión **no** se incorporan como educción: son un requisito de seguridad ya cubierto por RNF-0006, y una sesión no es una entidad sobre la que aplique el ciclo CRUD que estructura este catálogo.

## Convenciones aplicadas

- Código de educción: `EDU-DDDD`, correlativo, con los saltos de numeración documentados.
- Versión: `DD.DD`, incrementada en cada refinamiento del requisito.
- Fecha: `dd/mm/aaaa`, correspondiente a la versión vigente de la tabla.
- Ningún campo queda vacío. Cuando no hay contenido se consigna `Ninguno`.
- Componentes de mockup con guion (`VEN-BTN-CREAR-VENTA`); tablas y campos de base de datos con guion bajo (`DB_FARMASIL.TBL_PRODUCTOS`).