# Material de capacitación

| Artefacto | Sesiones, ejercicios y guías rápidas para capacitar a la dueña y a las técnicas |
| --- | --- |
| Versión | 01.03 |
| Fecha | 29/12/2026 |
| Responsable | R4 — Pruebas exploratorias y manual (Leyni). Preparado por el Codificador alto. |

## Historial de versiones

| Versión | Fecha | Cambio |
| --- | --- | --- |
| 01.00 | 24/12/2026 | Primera versión (issue #123), para la capacitación del #130. |
| 01.01 | 24/12/2026 | Issue #288: nombre «Mi Reumed» y tema de Configuración (DEC-147). |
| 01.02 | 25/12/2026 | Issue #336: Configuración se abre con el engranaje, al pie del menú (DEC-149). |
| 01.03 | 29/12/2026 | Issue #338: nombre «:RE umed» (DEC-150). |

## Cómo se usa

- Son dos sesiones. La de atención es para todas; la de administración, solo para quien tendrá la cuenta de Administrador.
- Cada tema sigue el mismo orden: mostrarlo una vez, que la persona lo haga sola y comprobar el resultado.
- Se hace con **datos de prueba** y una base recién creada. Avisa que lo registrado se borrará.
- El detalle de cada pantalla está en el [manual de usuario](manual-usuario.md). Imprime las dos guías rápidas del final y déjalas junto al equipo.

## Sesión 1. Atención (45 minutos, dueña y técnicas)

Cuenta: `tecnico_prueba`.

| Min | Tema | Ejercicio | Está bien si |
| --- | --- | --- | --- |
| 5 | Entrar, menú y salir | Entrar, abrir tres módulos y cerrar sesión. | Entra sola y encuentra **Cerrar sesión**. |
| 15 | Registrar una venta | Vender 2 unidades de Paracetamol y 1 de Loratadina, en efectivo. | El total es S/ 8.00. |
| 5 | Unidad, blíster y caja | Vender un blíster de Paracetamol. | El total es S/ 20.00. |
| 5 | Avisos de restricción | Agregar Amoxicilina para un cliente alérgico a la penicilina. | Pregunta, cancela el aviso y no la vende. |
| 5 | Nota de venta | Generar la nota de la primera venta y descargarla. | Sabe decir que no es una boleta. |
| 5 | Stock y vencimientos | Decir cuántas unidades de Loratadina quedan y qué está por vencer. | Responde 2, y encuentra **Ver alertas**. |
| 5 | Recibir mercadería | Registrar una remesa de Paracetamol con el código `7750000000011`, lote `CURSO-1`, 50 unidades. | La remesa aparece como «Disponible». |

## Sesión 2. Administración (80 minutos, dueña)

Cuenta: `admin_prueba`. Se hace después de la sesión 1.

| Min | Tema | Ejercicio | Está bien si |
| --- | --- | --- | --- |
| 10 | Corregir una venta | Quitar la Loratadina de la venta de S/ 8.00. Antes hay que anular su nota. | La venta queda en S/ 5.00. |
| 10 | Medicamentos y acciones | Crear «Vitamina C 500 mg tableta» con stock mínimo 10. | Aparece con stock 0. |
| 10 | Remesas: precio, costo, baja e historial | Cambiar el precio de `CURSO-1` y después darla de baja. | Encuentra los movimientos en **Historial**. |
| 5 | Alertas | Retirar IBU-002 por defecto y después cerrar la alerta. | El Ibuprofeno deja de venderse y luego vuelve. |
| 15 | Qué pedir y a quién | Ver **Reabastecimiento**, elegir proveedor en **Cotizaciones** y exportar el pedido. | Abre el PDF del pedido. |
| 10 | Devolver al proveedor | Crear una orden y completarla. | Sabe que el stock baja al completarla, no antes. |
| 5 | Reportes | Ver las ventas de hoy y exportar el PDF. | Encuentra el archivo en **Documentos**. |
| 5 | Cuentas | Crear una cuenta de Técnico y darla de baja. | Sabe que cada persona usa la suya. |
| 5 | Colores | En **Configuración** (el engranaje, al pie del menú), elegir otro estilo, guardarlo y restablecerlo. | Sabe que cambia para todas las cuentas. |
| 5 | Si algo falla | Leer juntas la guía rápida. | Sabe a quién avisar y qué anotar. |

El respaldo de la base se agrega a esta sesión cuando se decida cómo se hará (PEN-046).

## Registro de la capacitación

| Persona (rol) | Sesión | Fecha | Lo hizo sola | Qué falta repasar |
| --- | --- | --- | --- | --- |
|  |  |  |  |  |
|  |  |  |  |  |

La hoja con nombres no se sube al repositorio.

---

## Guía rápida: atención

**Vender**

1. **Ventas** → busca el medicamento → **Añadir**.
2. Elige unidad, blíster o caja y escribe la cantidad → **Agregar producto**.
3. Lee el aviso, si aparece. Si el cliente tiene esa condición, **no lo agregues**.
4. Elige el método de pago → **Registrar venta**.

**Si te equivocaste antes de registrar:** selecciona la línea → **Quitar uno** o **Quitar producto**.

**Si ya la registraste:** avisa a la Administradora. Solo ella puede corregirla.

**Nota de venta:** **Notas de venta** → **Seleccionar** → **Vista previa** → **Generar nota** → **Descargar PDF**. No reemplaza a la boleta.

**¿Cuánto queda?** **Inventario** → busca el medicamento.

**Llegó mercadería:** **Lotes** → pasa el código de barras → completa lote, vencimiento, unidades y precio → **Crear remesa**.

**Al terminar tu turno:** **Cerrar sesión**. No uses la cuenta de otra persona.

---

## Guía rápida: administración

| Quiero… | Voy a… |
| --- | --- |
| Corregir una venta | **Ventas** → **Ventas registradas** → **Actualizar venta** |
| Cambiar un precio | **Lotes** → la remesa → **Actualizar** |
| Sacar de la venta un lote con problemas | **Alertas de vencimiento** → **Registrar alerta** |
| Descartar mercadería vencida o dañada | **Lotes** → **Dar de baja**, con su motivo |
| Devolver al proveedor | **Devoluciones a proveedores** → **Crear orden** → complétala cuando salga |
| Saber qué pedir | **Reabastecimiento** |
| Comparar precios y armar el pedido | **Cotizaciones** → **Proveedor elegido** → **Exportar PDF** |
| Ver cuánto se vendió | **Reportes de ventas** |
| Crear o quitar una cuenta | **Usuarios** |
| Cambiar los colores | Engranaje, junto a **Cerrar sesión** → **Guardar cambios** |

**Si algo falla**

1. Lee el mensaje y anota la hora.
2. Antes de repetir una venta, mira en **Ventas registradas** si ya quedó.
3. Cierra :RE umed y ábrelo otra vez.
4. Si sigue igual, avisa a la persona responsable del sistema: ______________________.
