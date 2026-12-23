# Recorrido de la primera visita a la farmacia

| Artefacto | Recorrido por las pantallas para mostrar FARMASIL a la dueña y hacerle la entrevista a la vez |
| --- | --- |
| Versión | 01.01 |
| Fecha | 23/12/2026 |
| Responsable | R1 (Leyni). Preparado por el Arquitecto a pedido de Leyni. |

## Historial de versiones

| Versión | Fecha | Cambio |
| --- | --- | --- |
| 01.00 | 22/12/2026 | Primera versión (issue #306). Escrita a partir de las pantallas y de `database/002_datos_prueba.sql`; falta ensayarla en la aplicación antes de la visita. |
| 01.01 | 23/12/2026 | Se incorpora al repositorio después de la primera visita (issue #306). La prueba de usabilidad no se hizo ese día: la farmacia propuso el 30/12/2026. |

## Cómo se usa

- Sigue los bloques en orden. Cada paso dice qué hacer, qué se ve y qué preguntas de la [entrevista](entrevista-duena.md) tocan en ese momento. Las preguntas se citan por su número y se leen de la entrevista.
- Deja que la dueña use el ratón siempre que se pueda. Tú lees el paso y anotas.
- Las cantidades suponen la base recién creada. Lo que se venda en la prueba de usabilidad baja el stock, así que algunos números pueden ser menores.
- Si el tiempo no alcanza, haz los pasos 2, 5, 6 y 11.

## Antes de empezar

**Días antes de la visita,** pide a la dueña una foto de «Seguridad de Windows > Control de aplicaciones y navegador > Control inteligente de aplicaciones» en el equipo donde se instalará. Si está **activado**, Windows no dejará abrir FARMASIL, porque todavía no está firmado. Apagarlo quita una protección del equipo y puede no tener vuelta atrás, así que no lo apagues en la visita sin que ella lo decida: lleva tu laptop con la base de prueba y haz el recorrido ahí.

**El día de la visita:**

1. Recrea la base con los datos de prueba el mismo día o el anterior: las fechas de vencimiento y de las ventas se calculan con el día en que se crea.
2. Ten a mano las dos cuentas de prueba, `admin_prueba` y `tecnico_prueba`. Su contraseña está al inicio de `database/002_datos_prueba.sql`.
3. Comprueba que el equipo abre archivos PDF y CSV.
4. Dile a la dueña que los medicamentos, los precios y las ventas son inventados, y que **lo que se registre ese día se borrará**: todavía no debe usarla para ventas reales.
5. Haz primero C12.1 y C12.2, y después la prueba de usabilidad con la técnica (anexo D de la entrevista). C12.1 va antes para que el resultado no influya en la respuesta. La técnica no debe ver este recorrido antes de su prueba.

## Recorrido

### 1. Conversación inicial

Sin pantalla. Preguntas: **C1.1, C1.2 y C1.3**.

Después, inicia sesión con `admin_prueba`. Se abre **Ventas**.

### 2. Ventas y restricciones

| Paso | Qué hacer | Qué se ve | Preguntas |
| --- | --- | --- | --- |
| 2.1 | En **Nueva venta**, mira el catálogo y escribe «para» en el buscador. Después borra el texto. | Cuatro medicamentos que se pueden vender: Paracetamol, Ibuprofeno, Amoxicilina y Loratadina. Al buscar queda Paracetamol. | C2.2 |
| 2.2 | Pulsa **Añadir** en Paracetamol. | En **Opciones de selección**: precio, stock vendible, lote PAR-001 y su vencimiento. Todavía no se agrega a la venta. | C2.1, C2.4 |
| 2.3 | Escribe 2 en **Cantidad** y pulsa **Agregar producto**. | La línea aparece en el detalle, con un aviso sobre la dosis. El aviso informa y no detiene la venta. | C2.3 |
| 2.4 | Pulsa **Añadir** en Amoxicilina y luego **Agregar producto**. Lee el aviso con ella y confirma. | Un aviso con la condición «Alergia a penicilinas» y el motivo. La línea se agrega solo si se confirma. | Primera parte de C2.7 |
| 2.5 | Señala **Quitar producto**, sin pulsarlo. | Hoy, para corregir una cantidad, se quita la línea y se agrega otra vez. | C2.5 |
| 2.6 | Elige **Efectivo** y pulsa **Registrar venta**. | Total de S/ 11.50 y el mensaje «Venta registrada correctamente». | — |
| 2.7 | Abre la pestaña **Ventas registradas**. | La venta de hoy aparece sin pulsar **Consultar**, con el usuario en **Vendido por**. | Segunda parte de C2.7, C2.8 |
| 2.8 | Abre **Restricciones de venta** en el menú. | La condición de cada restricción es un texto libre: «Gestante», «Alergia a penicilinas», «Adulto mayor». | C2.6 |

### 3. Inventario y lotes

| Paso | Qué hacer | Qué se ve | Preguntas |
| --- | --- | --- | --- |
| 3.1 | Abre **Inventario** y busca Paracetamol. | El **stock físico** es 23 después de la venta, aunque en Ventas solo se ofrecen 18. | — |
| 3.2 | Abre **Lotes** y busca los de Paracetamol. | PAR-002 tiene 5 unidades bloqueadas por una devolución: están en el local, pero no se venden. Por eso los dos números no coinciden. | C3.1 |
| 3.3 | Selecciona una remesa y muestra su ficha. No la des de baja. | Medicamento, número de lote, proveedor, vencimiento, ingreso y stock. No hay ubicación. | C3.2, C3.3, C3.4 |
| 3.4 | Sin pantalla. | — | C3.5 |

### 4. Alertas de vencimiento

| Paso | Qué hacer | Qué se ve | Preguntas |
| --- | --- | --- | --- |
| 4.1 | Señala el aviso de la parte superior de la ventana. Si no está, entra por el menú. | Cuántas remesas están por vencer y el botón **Ver alertas**. | C4.1 |
| 4.2 | Pulsa **Ver alertas**. | AMO-PROX-001, de Amoxicilina, vence en un mes. El umbral es de 2 meses y no se puede cambiar. | C4.2 |
| 4.3 | En el estado, elige **Retirados** y pulsa **Filtrar alertas**. | Las remesas retiradas, con su motivo: defecto físico o código de DIGEMID. | C4.3, C4.4 |

### 5. Reabastecimiento, proveedores y cotizaciones

| Paso | Qué hacer | Qué se ve | Preguntas |
| --- | --- | --- | --- |
| 5.1 | Abre **Reabastecimiento**. | Lo que hay que reponer, con su prioridad y la cantidad sugerida. Con **Registrar en lista** ella puede agregar otro medicamento a mano. | C5.1 |
| 5.2 | Señala Diclofenaco. | No tiene nada para vender, pero el sistema lo puso como «Normal». | C5.2 |
| 5.3 | Abre **Proveedores**. | RUC, razón social, teléfono y estado. No se anota cuánto tarda en entregar. | C5.4 |
| 5.4 | Abre **Cotizaciones**, pestaña **Comparativa**, y busca la fila de Omeprazol. | Los precios de cada proveedor y el mejor precio. | C5.3 |
| 5.5 | En **Proveedor elegido**, elige «Laboratorios del Pacifico SAC» para Omeprazol y para Diclofenaco. Elige el mismo proveedor en **Archivo para** y pulsa **Exportar CSV**. | El mensaje con el nombre del archivo. Ábrelo desde `Documentos/FarmasilApp/CSV`: tiene los dos medicamentos, con la cantidad sugerida y el precio. | C5.5 |

### 6. Reportes de ventas

| Paso | Qué hacer | Qué se ve | Preguntas |
| --- | --- | --- | --- |
| 6.1 | Abre **Reportes de ventas**. El período es **Este mes**. | La cantidad de ventas, las unidades, el total, los gráficos y los medicamentos vendidos, con la venta del paso 2.6. | — |
| 6.2 | Marca **Incluir en el PDF las ventas por personal** y pulsa **Exportar PDF**. | El PDF se abre solo. Queda en `Documentos/FarmasilApp/Reportes`. | C6.1 |
| 6.3 | Vuelve al total del período. | Hoy no se compara con ningún límite. | C6.2 |

En **Reportes guardados** hay dos filas de prueba cuyo archivo no existe. Para mostrar **Abrir**, usa el reporte que acabas de exportar.

### 7. Comprobantes tributarios

| Paso | Qué hacer | Qué se ve | Preguntas |
| --- | --- | --- | --- |
| 7.1 | Abre **Comprobantes tributarios** y pulsa **Seleccionar** en la venta de hoy. | Los datos de la venta y su importe. | — |
| 7.2 | Elige **Boleta**, escribe el número `B001-000100` y pulsa **Previsualizar**. | La vista previa y el botón **Confirmar registro**. Explica que FARMASIL solo anota una boleta que ella ya entregó. | C7.2 |
| 7.3 | Pulsa **Confirmar registro**. | «Comprobante registrado correctamente». No se imprime nada para el cliente. | C7.1 |

No le entregues el PDF de **Descargar borrador PDF** como si fuera una boleta: no tiene validez tributaria.

### 8. Métodos de pago

Abre **Métodos de pago**. Se ven Efectivo y Yape activos, y Tarjeta inactivo. En Ventas solo se ofrecen los activos. Pregunta: **C8.1**.

### 9. Alcance

Vuelve a **Ventas** y abre el filtro **Acción terapéutica**: es la única categoría por la que se filtra. Preguntas: **C9.1 y C9.2**. Lo que pida se anota sin prometerlo.

### 10. Pantallas, cuentas e inicio de sesión

| Paso | Qué hacer | Qué se ve | Preguntas |
| --- | --- | --- | --- |
| 10.1 | Abre **Usuarios**. Después vuelve un momento a Proveedores, Lotes, Reabastecimiento y Cotizaciones. | Las cinco pantallas que ella nunca aprobó en limpio. | C10.1 |
| 10.2 | En Usuarios, señala la ficha, la tabla y **Limpiar**. | Es un aviso y no necesita respuesta. | C10.3 |
| 10.3 | Pulsa **Cerrar sesión**. | La pantalla de inicio de sesión. | C10.2 |
| 10.4 | Entra con `tecnico_prueba`. | Reportes, Usuarios, Proveedores, Devoluciones, Reabastecimiento y Cotizaciones están deshabilitados. Comprueba con ella que es lo que quiere para sus técnicas. | C11.3 |

**Devoluciones a proveedores** no tiene preguntas. Muéstrala solo si ella lo pide, con `admin_prueba`: hay dos órdenes de prueba.

### 11. Puesta en marcha y Excel

Sin la aplicación. Preguntas: **C11.1, C11.2, C11.4, C11.5 y C11.6**.

Con C11.4, abre el Excel de datos de la farmacia y revísalo con ella:

- que las hojas Proveedores, Medicamentos, Remesas y Métodos de pago tengan datos;
- que los proveedores y los medicamentos se llamen igual en todas las hojas;
- que cada remesa tenga su número de lote y su fecha de vencimiento;
- qué falta, quién lo completa y para cuándo.

## Al terminar

1. Repasa que no quede ninguna respuesta vacía: «no sabe» y «lo piensa» también se anotan.
2. Guarda la entrevista, la hoja de usabilidad y el Excel en la nube. No los copies al repositorio.
3. Recuérdale que no use esta instalación para ventas reales.
4. Sigue la sección E de la [entrevista](entrevista-duena.md).
