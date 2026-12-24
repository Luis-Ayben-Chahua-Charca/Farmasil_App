# Insumo — Matriz de Módulos e Interfaces para el Rediseño de la Arquitectura Genérica (v2.12, 13 módulos)

> Documento de trabajo, no el entregable final. Es el insumo textual (matriz + explicación de interfaces) para que corrijas manualmente el diagrama de componentes de `ArquitecturaGenerica.md` / FigJam, sin arrastrar la deuda técnica de la versión anterior (11 módulos, previa a la integración de la Entrevista 3). No contiene diagramas: solo la matriz de dependencias y el detalle de cada interfaz, en el mismo formato ya usado en este chat para la primera versión del diagrama.
>
> **Fecha:** 02/10/2026. **Base:** `01-educciones.md`, `02-ilaciones.md`, `03-especificaciones.md`, `DiccionarioDatos.md` v05.00, `07-matriz-permisos.md` — ya actualizados con los módulos 12 (Reabastecimiento) y 13 (Comparación de Precios de Proveedores) derivados de la Entrevista 3.
>
> **Historial:** v2.01 (17/12/2026, issue #260): se agrega `ISesion.ExigirAlgunRol` a las secciones 5 y 5 bis (DEC-111). v2.02 (17/12/2026, issue #254): el `FiltroVentas` de `IVentas.ConsultarVentas` gana `Ids` e `IdsExcluidos`, y se actualizan los usos de `IVentas` en la sección 5 bis (DEC-116). v2.03 (19/12/2026, issue #118): se agrega `IUsuarios` (DEC-123), y en `IVentas`, `MedicamentosConVentas()` y `DetalleVentaDto.IdProducto` (DEC-124). v2.04 (19/12/2026, issue #112): la sección 5 bis deja de describir implementaciones simuladas; todas las interfaces usan la real. v2.05 (19/12/2026, issue #285): se agrega `ILotes.Reservar` (DEC-125). v2.06 (21/12/2026, issue #294): Ventas pide confirmar las restricciones 'Bloqueante' en lugar de rechazar la línea, y usa `IUsuarios` para «Vendido por» (DEC-131). v2.07 (23/12/2026, issue #309): se agrega `IPagos.NombresDeMetodos` para la columna «Método de pago» de «Ventas registradas» (DEC-140). v2.08 (23/12/2026, issue #317): Documentación Tributaria se llama en pantalla «Notas de venta» y se actualiza el uso de `IVentas.ObtenerVenta` (DEC-139). v2.09 (23/12/2026, issue #313): se agregan `IInventario.BuscarCodigo` y `RegistrarCodigo`, y `Tipo` y `Marca` a los DTO de remesas de `ILotes` y a `DetalleVentaDto` (DEC-137). v2.10 (23/12/2026, issue #314): el precio sale de `MedicamentoDto` y pasa a las remesas, con sus presentaciones; `ILotes.Descontar` devuelve el costo por unidad y `DetalleVentaDto` agrega `Presentacion`, `Unidades` y `Marca` (DEC-135). v2.11 (23/12/2026, issue #315): `MedicamentoDto` y `MedicamentoVendibleDto` llevan `AccionesTerapeuticas`, una lista, en lugar de `AccionTerapeutica`; `IInventario` no gana métodos (DEC-136). v2.12 (24/12/2026, issue #316): `ILotes.Descontar` y `Restituir` reciben el tipo de movimiento y el usuario, `Reservar` devuelve `RemesaReservadaDto`, y Lotes y Alertas usan `IUsuarios` (DEC-138).

---

## 1. Qué cambió respecto a la versión anterior del diagrama (deuda técnica a corregir)

Si tu diagrama en FigJam todavía refleja la versión de 11 módulos, estos son los puntos concretos que quedaron obsoletos y que esta matriz corrige:

1. **Ventas ya no depende directamente de Inventario.** Desde que `TBL_DETALLE_VENTAS.id_lote` apunta a `TBL_LOTES` (no a `TBL_PRODUCTOS`), la dependencia real es **Ventas → Lotes → Inventario**, no una flecha directa Ventas→Inventario. Si tu diagrama tiene esa flecha directa, bórrala; es la arista ya resuelta en la conversación anterior.
2. **Lotes es un componente propio, no un atributo de Inventario.** A partir del Diccionario de Datos v04.00, `TBL_LOTES` es su propia tabla con su propio módulo (EDU-0015, Módulo 11). Si tu diagrama todavía trata "vencimiento y stock" como parte del componente Inventario, está desactualizado.
3. **Usuarios y Proveedores deben aparecer como componentes explícitos, aunque Usuarios se trata como aspecto transversal.** Ambos tienen módulo propio (EDU-0013, EDU-0014) con sus cuatro operaciones CRUD. Usuarios, sin embargo, **no se dibuja con flechas de dependencia de negocio**: su relación con Ventas, Reportes, Devoluciones y Cotizaciones es de autoría/control de acceso (RNF-0006), no de lógica de negocio — se representa como aspecto transversal (ver Sección 3), igual que ya se decidió para la primera versión del diagrama.
4. **Dos módulos nuevos: Reabastecimiento (12) y Comparación de Precios de Proveedores (13).** Ninguno existía en el diagrama anterior. Ambos son exclusivos de ACT-0001 (ver `07-matriz-permisos.md`) y traen dependencias nuevas hacia Inventario, Lotes y Proveedores (Sección 2 y 4).
5. **Lotes ahora también depende de Proveedores.** `TBL_LOTES.id_proveedor` (v05.00) es una arista nueva que no existía: antes Lotes solo dependía de Inventario.

---

## 2. Los 13 módulos (componente ↔ educción ↔ tabla(s) propia(s))

| # | Componente | Educción | Tabla(s) que escribe | Rol de acceso (`07-matriz-permisos.md`) |
| --- | --- | --- | --- | --- |
| 1 | **Ventas** (VEN) | EDU-0001 | `TBL_REGISTRO_VENTAS`, `TBL_DETALLE_VENTAS` | A, T |
| 2 | **Inventario** (INV) | EDU-0002, EDU-0018 | `TBL_PRODUCTOS`, `TBL_CODIGOS_BARRAS`, `TBL_ACCIONES_TERAPEUTICAS`, `TBL_PRODUCTOS_ACCIONES` | A (T solo lectura) |
| 3 | **Documentación Tributaria** (DOC, «Notas de venta» desde DEC-139) | EDU-0003 | `TBL_COMPROBANTES_TRIBUTARIOS` | A, T |
| 4 | **Alertas de Vencimiento** (ALV) | EDU-0004 | `TBL_ALERTAS_VENCIMIENTO`, `TBL_PRODUCTOS_RETIRADOS` | A, T |
| 5 | **Métodos de Pago** (PAG) | EDU-0009 | `TBL_METODOS_PAGO` | A (T solo lectura) |
| 6 | **Reportes de Ventas** (REP) | EDU-0010 | `TBL_REPORTES_VENTAS` | A |
| 7 | **Devoluciones a Proveedores** (DEV) | EDU-0011 | `TBL_ORDENES_DEVOLUCION`, `TBL_DETALLE_DEVOLUCION` | A |
| 8 | **Restricciones de Venta** (RES) | EDU-0012 | `TBL_RESTRICCIONES_VENTA` | A (T solo lectura) |
| 9 | **Usuarios** (USR) | EDU-0013 | `TBL_USUARIOS` | A — **transversal**, ver Sección 3 |
| 10 | **Proveedores** (PRV) | EDU-0014 | `TBL_PROVEEDORES` | A |
| 11 | **Lotes** (LOT) | EDU-0015 | `TBL_LOTES`, `TBL_MOVIMIENTOS_LOTE` | A, T (baja e historial solo A) |
| 12 | **Reabastecimiento** (REA) | EDU-0016 | `TBL_LISTA_REABASTECIMIENTO` | A exclusivo |
| 13 | **Comparación de Precios de Proveedores** (COT) | EDU-0017 | `TBL_COTIZACIONES_PROVEEDOR` | A exclusivo |

---

## 3. Usuarios como aspecto transversal (no como nodo de dependencia regular)

Igual que RNF-0006 (control de acceso) se trató como aspecto transversal en la primera versión del diagrama — no como un componente más en la cadena de dependencias — **Usuarios se mantiene fuera de las flechas de dependencia de negocio**, por dos razones que ya se habían fijado:

- Su relación con otros módulos es de **autoría** (`id_usuario` como FK en `TBL_REGISTRO_VENTAS`, `TBL_ORDENES_DEVOLUCION` y, ahora, `TBL_COTIZACIONES_PROVEEDOR`), no de lógica de negocio: ningún módulo necesita "preguntarle" a Usuarios una regla de negocio para poder operar, solo registra quién hizo la operación.
- Dibujarlo como nodo regular obligaría a trazar flechas desde casi todos los módulos hacia Usuarios, saturando el diagrama con una relación que es la misma en todos los casos (sesión activa + autoría), exactamente el motivo por el que RNF-0006 ya se representa como aspecto transversal y no como componente en cadena.

En la matriz de la Sección 4, las celdas donde un módulo usa Usuarios solo para autoría están marcadas con **`T`** (transversal), no con `1`, para que al dibujar el diagrama se representen con la notación que ya usaste para el aspecto de seguridad (por ejemplo, una nota o un ícono de candado adosado al módulo, no una flecha de dependencia con lollipop).

---

## 4. Matriz de dependencias (13×13)

Lectura: la fila **depende de** la columna (necesita esa interfaz para completar al menos una de sus operaciones). `1` = dependencia de negocio regular. `T` = dependencia transversal (autoría/control de acceso vía Usuarios, no lógica de negocio). `0` = sin dependencia directa.

| ↓ depende de → | VEN | INV | DOC | ALV | PAG | REP | DEV | RES | USR | PRV | LOT | REA | COT |
| --- | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: |
| **VEN** | — | 0 | 0 | 0 | 1 | 0 | 0 | 1 | T | 0 | 1 | 0 | 0 |
| **INV** | 0 | — | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 1 | 0 | 0 | 0 |
| **DOC** | 1 | 0 | — | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 |
| **ALV** | 0 | 0 | 0 | — | 0 | 0 | 1 | 0 | 0 | 0 | 1 | 0 | 0 |
| **PAG** | 0 | 0 | 0 | 0 | — | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 |
| **REP** | 1 | 0 | 0 | 0 | 0 | — | 0 | 0 | T | 0 | 0 | 0 | 0 |
| **DEV** | 0 | 0 | 0 | 0 | 0 | 0 | — | 0 | T | 1 | 1 | 0 | 0 |
| **RES** | 0 | 1 | 0 | 0 | 0 | 0 | 0 | — | 0 | 0 | 0 | 0 | 0 |
| **USR** | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | — | 0 | 0 | 0 | 0 |
| **PRV** | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | — | 0 | 0 | 0 |
| **LOT** | 0 | 1 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 1 | — | 0 | 0 |
| **REA** | 0 | 1 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 1 | — | 0 |
| **COT** | 0 | 1 | 0 | 0 | 0 | 0 | 0 | 0 | T | 1 | 0 | 1 | — |

**Lectura rápida de filas en cero:** Métodos de Pago, Usuarios y Proveedores son los tres componentes **sin dependencias salientes** (nodos hoja / catálogo puro): no necesitan de ningún otro módulo para completar sus propias operaciones. Son, junto con Inventario (que solo depende de Proveedores), la capa más estable del sistema — la que menos cambia cuando se agrega un módulo nuevo, como de hecho ocurrió con Reabastecimiento y Cotizaciones, que se apoyaron en Inventario, Lotes y Proveedores sin que estos tres tuvieran que cambiar su propio comportamiento.

---

## 5. Explicación de cada interfaz (provista por la columna, requerida por la fila)

Cada fila es una interfaz nombrada con el prefijo `I` seguido del nombre del módulo que la provee, siguiendo la convención ya usada (`IInventario`, `ILotes`, etc.). Para cada una: qué operaciones expone, quién la requiere y por qué (con el ESP que lo sustenta), y el nivel de certeza de la arista (todas estas son de **confianza alta**: están extraídas de FK declaradas en el diccionario de datos o de consultas explícitas en el pseudocódigo de las especificaciones, no son supuestas).

### IPagos (provista por Métodos de Pago)
- **Expone:** consulta de métodos de pago activos y nombre de cada método, también de los inactivos (DEC-140).
- **Requerida por:** Ventas (ESP-0001: `id_metodo_pago` como FK en `TBL_REGISTRO_VENTAS`, y el combo `VEN-CMB-METODO-PAGO` se alimenta de `TBL_METODOS_PAGO` con `estado='Activo'`; ESP-0002: el método de cada venta registrada).
- **Confianza:** alta.

### IRestricciones (provista por Restricciones de Venta)
- **Expone:** consulta de restricciones activas por medicamento (bloqueante/informativa).
- **Requerida por:** Ventas (ESP-0001: `CONSULTAR TBL_RESTRICCIONES_VENTA DONDE id_producto = producto Y estado_alerta = 'Activo'` antes de agregar la línea de venta).
- **Confianza:** alta.

### ILotes (provista por Lotes)
- **Expone:** consulta de remesas disponibles (criterio FEFO), descuento/restitución de `stock_actual`, que deja su movimiento en el historial (DEC-138), cambio de `estado_lote`, reserva de una remesa durante una transacción (DEC-125), `medicamentosVendibles()` (DEC-044), que devuelve por cada medicamento `id_producto`, `nombre`, sus acciones terapéuticas, el precio por unidad de la remesa que propone FEFO y el stock vendible (firmas formales en la sección 5 bis), y `datosRemesas(idsLote)` (DEC-057).
- **Requerida por:**
  - Ventas (ESP-0001: selección de remesa por FEFO y descuento de stock al confirmar la venta).
  - Alertas de Vencimiento (ESP-0014: bloquea la remesa cambiando `estado_lote` a `'Bloqueado por devolucion'`, y obtiene los datos de la remesa para el retiro; ESP-0016 la restituye a `'Disponible'` al cerrar la última alerta abierta).
  - Devoluciones (ESP-0025: valida `lote.id_proveedor = proveedor` y descuenta `stock_actual` al completar la orden en ESP-0027; ESP-0026: datos de la remesa).
  - Reabastecimiento (proceso periódico: el stock vendible ya no se calcula con `SUMA(TBL_LOTES.stock_actual)`; se lee de `VW_STOCK_VENDIBLE`, que es propiedad de Lotes, lectura H2, DEC-056, y se compara contra `TBL_PRODUCTOS.stock_minimo`).
- **Confianza:** alta.
- **Nota (09/11/2026):** se agregan `medicamentosVendibles()` y `datosRemesas(idsLote)` a las operaciones expuestas y se actualizan los consumidores según DEC-044, DEC-056 y DEC-057.

### IVentas (provista por Ventas)
- **Expone:** consulta de ventas y su detalle, por fecha/producto, y los medicamentos que tienen ventas.
- **Requerida por:** Documentación Tributaria (ESP-0009: el comprobante recupera `monto_total` y valida que la venta no tenga ya un comprobante emitido, vía `id_venta` FK) y Reportes de Ventas (ESP-0021: consolidación de `TBL_REGISTRO_VENTAS` UNIENDO `TBL_DETALLE_VENTAS` por rango de fechas).
- **Confianza:** alta.
- **Nota:** esta es la arista que **reemplaza** a la antigua Ventas→Inventario directa: Documentación y Reportes dependen de Ventas, no de Inventario, y Ventas a su vez depende de Lotes, no de Inventario directamente (ver Sección 1, punto 1).

### IInventario (provista por Inventario)
- **Expone:** consulta/validación de medicamentos del catálogo (nombre, estado, `stock_minimo`); búsqueda y registro de códigos de barras (DEC-137).
- **Requerida por:**
  - Restricciones de Venta (ESP-0029: `id_producto` FK en `TBL_RESTRICCIONES_VENTA`).
  - Lotes (ESP-0041: `id_producto` FK en `TBL_LOTES`, cada remesa pertenece a un medicamento del catálogo; ESP-0041 y ESP-0043 buscan y registran su código de barras).
  - Reabastecimiento (ESP-0045: `id_producto` FK en `TBL_LISTA_REABASTECIMIENTO`, y lectura de `stock_minimo` para la generación automática).
  - Comparación de Precios (ESP-0049: `id_producto` FK en `TBL_COTIZACIONES_PROVEEDOR`).
- **Confianza:** alta.

### IProveedores (provista por Proveedores)
- **Expone:** consulta de proveedores activos (RUC, razón social, teléfono).
- **Requerida por:**
  - Inventario (ESP-0005: `id_proveedor` FK en `TBL_PRODUCTOS`, proveedor habitual del catálogo).
  - Lotes (ESP-0041, v02.00: `id_proveedor` FK en `TBL_LOTES`, proveedor real de la remesa — arista **nueva** en v05.00).
  - Devoluciones (ESP-0025: `id_proveedor` FK en `TBL_ORDENES_DEVOLUCION`, y validación contra `lote.id_proveedor`).
  - Comparación de Precios (ESP-0049: `id_proveedor` FK en `TBL_COTIZACIONES_PROVEEDOR`).
- **Confianza:** alta.

### IDevoluciones (provista por Devoluciones)
- **Expone:** consulta de órdenes de devolución pendientes por remesa.
- **Requerida por:** Alertas de Vencimiento (ESP-0016: `VALIDAR NO EXISTE(TBL_DETALLE_DEVOLUCION, id_lote = alerta.id_lote Y orden.estado_orden = 'Pendiente')` antes de permitir cerrar una alerta).
- **Confianza:** alta.
- **Nota de arquitectura:** esta es la única arista donde un módulo "más viejo" en el orden del catálogo (Alertas, EDU-0004) depende de uno "más nuevo" (Devoluciones, EDU-0011). No es un error: el orden de las educciones no implica orden de dependencia arquitectónica.

### IReabastecimiento (provista por Reabastecimiento)
- **Expone:** consulta de la lista de medicamentos pendientes de cotizar/reabastecer, con prioridad.
- **Requerida por:** Comparación de Precios (ESP-0050: la exportación CSV por proveedor combina `ListaReabastecimiento()` con la comparativa de cotizaciones para incluir solo los medicamentos pendientes, con la cantidad sugerida que calcula REA; DEC-091).
- **Confianza:** alta.

### ISesion (provista por Usuarios) — transversal
- **Expone:** verificación de sesión activa y rol, registro de autoría (`id_usuario`): `UsuarioActual`, `ExigirRol(rol)` y `ExigirAlgunRol(roles)`. Hasta el issue #67 se llamaba `IUsuarios`; DEC-069 la nombra `ISesion`, como en VL-04.
- **Requerida transversalmente por:** Ventas (`TBL_REGISTRO_VENTAS.id_usuario`, FK almacenada), Devoluciones (`TBL_ORDENES_DEVOLUCION.id_usuario`, FK almacenada) y Comparación de Precios (`TBL_COTIZACIONES_PROVEEDOR.id_usuario`, FK almacenada). Reportes de Ventas usa la sesión para el rol y `IUsuarios` para los nombres, y Ventas usa `IUsuarios` para «Vendido por» (DEC-131).
- **Confianza:** alta (son FK declaradas en el diccionario de datos).
- **Representación sugerida en el diagrama:** no dibujar como flecha de dependencia con lollipop; usar la misma convención visual que RNF-0006 (aspecto transversal adosado a los módulos que aplican, por ejemplo un ícono o un marco punteado alrededor de todo el diagrama), consistente con la Sección 3.

### IUsuarios (provista por Usuarios) — transversal
- **Expone:** `NombresDeUsuario(ids)`, de solo lectura: el nombre de cada cuenta, también de las inactivas, sin hash, rol ni estado (DEC-123).
- **Requerida transversalmente por:** Reportes de Ventas, para mostrar al responsable de cada venta (`usuario_responsable`, calculado al vuelo); Ventas, para «Vendido por» (DEC-131); Lotes, para el historial de una remesa (ESP-0057), y Alertas de Vencimiento, para quien cerró cada alerta (ESP-0013, DEC-138).
- **Confianza:** alta.
- **Nota:** es la consulta transversal de DEC-059 y no agrega una arista. `TBL_REPORTES_VENTAS` no tiene ninguna clave foránea: `usuario_responsable` no es una columna suya y nunca se persiste. `id_producto`, del reporte de un medicamento, tampoco es clave foránea (DEC-124).

### IDocumentacion, IAlertasVencimiento, IReportes, IComparacionPrecios — sin consumidores
Documentación Tributaria, Alertas de Vencimiento, Reportes de Ventas y Comparación de Precios de Proveedores no son requeridas por ningún otro módulo (sus columnas están en 0 en toda la matriz). Son módulos **terminales**: consumen de otros pero nadie consume de ellos. Esto es coherente con su naturaleza: son los módulos más cercanos a "vista de salida" del sistema (comprobante fiscal, alerta operativa, reporte gerencial, comparativo de proveedores), no infraestructura que otros módulos necesiten para funcionar. En el diagrama, ninguno de los cuatro necesita dibujar una bola de interfaz de salida.

---

## 5 bis. Firmas formales de las interfaces (issue #67, DEC-069)

Cada interfaz vive en `src/FarmasilApp.Modelo/<MOD>/` y se registra una sola vez, con su implementación real: `AgregarPersistencia` registra `ILotes` (`LotesSql`) e `IDevoluciones` (`DevolucionesContrato`), y `AgregarModelo`, las demás. Las simuladas que sustituían a los módulos pendientes se retiraron en el #112; las que aún sirven de doble viven solo en `tests/FarmasilApp.Pruebas/Simulados/`, con datos fijos y sin estado. Los nombres de las operaciones van en PascalCase en C#. Las operaciones que escriben participan de la transacción que tenga abierta quien las llama (contexto de arquitectura, §5 punto 11).

| Interfaz (módulo) | Operación | Devuelve | Para qué |
| --- | --- | --- | --- |
| `ISesion` (Seguridad) | `UsuarioActual` | `SesionUsuario`: `IdUsuario`, `NombreUsuario`, `Rol`. Nunca el hash de la contraseña. | Autoría (`id_usuario`) y rol de la sesión. |
| `ISesion` | `ExigirRol(rol)` | Nada. Lanza `AccesoDenegadoException` si el rol de la sesión no es el pedido. | Defensa adicional: la interfaz sigue ocultando o inhabilitando lo que el rol no puede usar (DEC-050). |
| `ISesion` | `ExigirAlgunRol(roles)` | Nada. Lanza `AccesoDenegadoException` si el rol de la sesión no está entre los indicados; `ArgumentException` si no se indica ninguno y `ArgumentOutOfRangeException` si alguno no existe. | La misma defensa para las operaciones que admiten varios roles. Es un método con implementación por defecto sobre `UsuarioActual` y `ExigirRol`; los módulos no comparan el rol por su cuenta (DEC-111). |
| `IPagos` (PAG) | `MetodosActivos()` | Lista de `MetodoPagoDto`: `IdMetodoPago`, `Nombre`. | Combo de método de pago de Ventas. |
| `IPagos` | `NombresDeMetodos(ids)` | Diccionario de `id_metodo_pago` a `nombre_metodo`, también de métodos inactivos; los que no existen se omiten. | Ventas: columna «Método de pago» (ESP-0002, DEC-140). |
| `IRestricciones` (RES) | `RestriccionesActivas(idProducto)` | Lista de `RestriccionDto`: `IdRestriccion`, `IdProducto`, `CondicionCliente`, `Tipo` ('Informativa' o 'Bloqueante') y `MotivoAdvertencia`. | Ventas evalúa todas las restricciones activas: pide confirmar las 'Bloqueante', rechaza el registro si queda una sin confirmar y muestra las 'Informativa' (ESP-0001, ESP-0003, DEC-131). |
| `IProveedores` (PRV) | `ProveedoresActivos()` | Lista de `ProveedorDto`: `IdProveedor`, `Ruc`, `RazonSocial`, `Telefono` (puede ser nulo) y `Estado`. | Combos de proveedor de INV, LOT, DEV y COT. |
| `IProveedores` | `ObtenerProveedor(idProveedor)` | `ProveedorDto` o nulo, aunque el proveedor esté inactivo. | Mostrar el nombre del proveedor de un registro existente. |
| `IInventario` (INV) | `Medicamentos()` | Lista de `MedicamentoDto`: `IdProducto`, `Nombre`, `AccionesTerapeuticas` (nombres en orden alfabético, con las inactivas que conserva; DEC-136), `Estado`, `IdProveedor`, `StockMinimo`. | Combos y validación de `id_producto` de RES, LOT, REA y COT. |
| `IInventario` | `ObtenerMedicamento(idProducto)` | `MedicamentoDto` o nulo. | Validar un medicamento y leer su `stock_minimo`. |
| `IInventario` | `BuscarCodigo(codigo)` | `CodigoBarrasDto` o nulo: `Codigo`, `IdProducto`, `NombreMedicamento`, `Tipo`, `Marca` (puede ser nula). Devuelve también los de un medicamento descontinuado. | Lotes: proponer medicamento, tipo y marca (ESP-0041, ESP-0043). |
| `IInventario` | `RegistrarCodigo(codigo, idProducto, tipo, marca)` | Nada. No hace nada si el código ya estaba registrado igual y lo rechaza si es de otro medicamento, tipo o marca. Exige una transacción abierta por quien la llama (DEC-094) y no comprueba el rol, que le corresponde a quien la llama. | Lotes, en la transacción de la remesa (ESP-0041, ESP-0043). |
| `ILotes` (LOT) | `MedicamentosVendibles()` | Lista de `MedicamentoVendibleDto`: `IdProducto`, `Nombre`, `AccionesTerapeuticas` (como en `MedicamentoDto`; DEC-136), `PrecioUnidad` (el de la remesa que propone FEFO, DEC-135), `StockVendible` (DEC-044). | Catálogo de Ventas: solo medicamentos con alguna remesa vendible. |
| `ILotes` | `SugerirFefo(idProducto)` | Lista de `RemesaVendibleDto` vendibles, por vencimiento ascendente: `IdLote`, `IdProducto`, `NombreMedicamento`, `NumeroLote`, `Tipo`, `Marca`, `FechaVencimiento`, `StockActual` y `Presentaciones`. La primera es la sugerida. `Presentaciones` es una lista de 1 a 3 `PresentacionDto` (`Presentacion`, `Unidades`, `Precio`), con la unidad primero (DEC-135). | Remesa FEFO y combo de remesas de Ventas. |
| `ILotes` | `DatosRemesas(idsLote)` | Lista de `DatosRemesaDto`: `IdLote`, `NumeroLote`, `Tipo`, `Marca`, `FechaVencimiento`, `NombreMedicamento`, `IdProveedor`, `EstadoLote`, `StockActual`, `Presentaciones` (DEC-057, DEC-135). | Detalle de órdenes de devolución y de retiros; validar estado y stock de una remesa (ESP-0003, ESP-0025, ESP-0027). |
| `ILotes` | `RemesasDevolvibles(idProveedor)` | Lista de `DatosRemesaDto` del proveedor con `EstadoLote` 'Disponible' o 'Bloqueado por devolucion' y `StockActual` > 0, por vencimiento ascendente. | `DEV-CMB-LOTE-DEVOLUCION` (ESP-0025). |
| `ILotes` | `RemesasPorVencer(fechaLimite)` | Lista de `DatosRemesaDto` 'Disponible' con `StockActual` > 0 y vencimiento hasta la fecha límite, por vencimiento ascendente. | Consulta de ESP-0013 y proceso 1 de RNF-0010. Alertas calcula la fecha límite con su umbral; Lotes no conoce el umbral. |
| `ILotes` | `RemesasDisponibles()` | Lista de `DatosRemesaDto` con `EstadoLote` 'Disponible' o 'Bloqueado por devolucion' y `StockActual` > 0, de cualquier proveedor, por vencimiento ascendente. | `ALV-CMB-LOTE-ALERTA` (ESP-0014): una remesa ya bloqueada admite otra alerta (DEC-138). |
| `ILotes` | `Descontar(idLote, cantidad, tipo, idUsuario)` y `Restituir(idLote, cantidad, tipo, idUsuario)` | `Descontar`, el costo por unidad de la remesa, o nulo si no se conoce, leído con la fila reservada; `Restituir`, nada, y no cambia el costo. La cantidad va en unidades. Aplican la regla única del estado de la remesa (DEC-034, DEC-135) y dejan su movimiento. `tipo` es `TipoMovimientoLote`: `Venta` o `Devolucion` en `Descontar`, y solo `Restitucion` en `Restituir`. `idUsuario` es quien hace la operación, no quien registró la venta (DEC-138). | Ventas (ESP-0001, ESP-0003, ESP-0004), que guarda el costo en su detalle: descuenta primero, una vez por remesa y en orden de `IdLote`, y después inserta las líneas. Devoluciones (`Descontar`, ESP-0027), que lo ignora. |
| `ILotes` | `Reservar(idLote)` | `RemesaReservadaDto`: `FechaVencimiento` y `StockActual`, o nulo si la remesa no existe (DEC-138). La reserva hasta que termine la transacción de quien llama y no la cambia. | Alertas de Vencimiento (ESP-0016): reserva la remesa antes que su retiro, en el mismo orden que la baja de la remesa (DEC-125). |
| `ILotes` | `Bloquear(idLote)` y `Liberar(idLote)` | Nada. `Bloquear` deja 'Bloqueado por devolucion'; `Liberar` deja 'Disponible' si hay stock y 'Agotado' si no (DEC-034). | Alertas de Vencimiento (ESP-0014 y ESP-0016). |
| `IVentas` (VEN) | `ConsultarVentas(filtro)` | Lista de `VentaDto`: `IdVenta`, `FechaHora`, `MontoTotal`, `IdMetodoPago`, `IdUsuario` y su `Detalle` (`DetalleVentaDto`: `IdLote`, `IdProducto`, `NombreProducto`, `NumeroLote`, `Marca`, `Presentacion`, `Cantidad` (en presentaciones), `Unidades` (en unidades), `PrecioUnitario`; los usa la vista previa de DOC, DEC-084 y DEC-135). El `FiltroVentas` tiene `Desde`, `Hasta` (ambos días inclusive), `IdProducto`, `Ids` (solo esas ventas; vacío no devuelve ninguna) e `IdsExcluidos` (todas menos esas), todos opcionales (DEC-116). | Documentación (ESP-0009: ventas sin comprobante emitido, con `IdsExcluidos`; ESP-0010: importes de los comprobantes, con `Ids`) y Reportes (ESP-0021). |
| `IVentas` | `ObtenerVenta(idVenta)` | `VentaDto` o nulo. | Notas de venta: comprobar que la venta existe al generar la nota (ESP-0009) y obtener la de la nota que se descarga (ESP-0010). |
| `IVentas` | `MedicamentosConVentas()` | Lista de `MedicamentoConVentasDto`: `IdProducto`, `Nombre`, ordenada por nombre. | Reportes: filtro por medicamento (ESP-0021) y nombre del medicamento de cada reporte guardado (ESP-0022), sin depender de Inventario (DEC-124). |
| `IUsuarios` (USR) | `NombresDeUsuario(ids)` | Diccionario de `id_usuario` a `nombre_usuario`, también de cuentas inactivas; los que no existen se omiten. | Reportes: responsable de cada venta (ESP-0021 y ESP-0023, DEC-123). Ventas: columna «Vendido por» (ESP-0002, DEC-131). Lotes: usuario de cada movimiento (ESP-0057). Alertas: quien cerró cada alerta (ESP-0013, DEC-138). |
| `IDevoluciones` (DEV) | `OrdenesPendientesDeRemesa(idLote)` | Lista de `OrdenPendienteDto`: `IdDevolucion`, `FechaCreacion`, `CantidadDevolver`. | Alertas impide cerrar una alerta si la remesa está en una orden pendiente (ESP-0016). |
| `IReabastecimiento` (REA) | `ListaReabastecimiento()` | Lista de `ItemReabastecimientoDto`: `IdProducto`, `Origen` ('Automatico' o 'Manual'), `Prioridad` ('Normal' o 'Urgente'), `FechaInclusion` y `CantidadSugerida` (`MAX(stock_minimo − stock vendible, 0)`, calculada por REA sin persistirla; PEN-033, DEC-091). | Comparación de precios: solo los medicamentos pendientes (ESP-0050). |

**Reglas comunes.** Las listas son de solo lectura (`IReadOnlyList`). Las operaciones rechazan argumentos inválidos (identificadores o cantidades no positivos) con `ArgumentOutOfRangeException` o `ArgumentNullException`. Las que escriben, en la implementación real, lanzan `InvalidOperationException` si la remesa no existe o el stock no alcanza. Un módulo solo usa las interfaces de los módulos a los que apunta el grafo de la sección 4.

**Resuelto en el #118.** El nombre del usuario responsable de cada venta lo da `IUsuarios`; `ISesion` sigue exponiendo solo la sesión actual (DEC-123).

---

## 6. Resumen por capas (para ordenar el diagrama visualmente)

Agrupación informal según cuántos módulos dependen de cada uno (no es un artefacto nuevo, solo una guía de disposición espacial para el diagrama):

- **Capa base (catálogo puro, 0 dependencias salientes):** Métodos de Pago, Usuarios*, Proveedores. (*Usuarios es base pero transversal, no se posiciona en la cadena vertical.)
- **Capa de inventario físico:** Inventario (depende solo de Proveedores) → Lotes (depende de Inventario y Proveedores).
- **Capa operativa diaria:** Ventas (depende de Pagos, Restricciones, Lotes), Restricciones de Venta (depende de Inventario).
- **Capa derivada de la operación diaria:** Documentación Tributaria y Reportes de Ventas (ambos dependen de Ventas).
- **Capa de gestión de proveedores:** Devoluciones (depende de Lotes, Proveedores), Alertas de Vencimiento (depende de Lotes, Devoluciones).
- **Capa nueva (Entrevista 3):** Reabastecimiento (depende de Inventario, Lotes) → Comparación de Precios de Proveedores (depende de Inventario, Proveedores, Reabastecimiento).

Esta es la misma lógica de capas por dependencia (no por responsabilidad técnica, que es la propuesta alternativa de "arquitectura por capas" ya registrada como pendiente en `Insumo_Diagramas_Arquitectura_FARMASIL.md`, punto A.3) que ya se había usado para ordenar los 11 módulos originales; se extiende aquí a los 13 sin alterar el criterio.

---

## 7. Estado: diagrama verificado y cerrado

El diagrama de componentes en FigJam (13 módulos) ya fue construido y verificado contra esta matriz arista por arista — incluida `ALV→DEV` (`IDevoluciones`), que fue la última que faltaba. Las 22 aristas (18 de negocio + 4 transversales) están representadas. Los artefactos finales son `docs/arquitectura/ArquitecturaGenerica_Nivel1.png` (vista simplificada) y `ArquitecturaGenerica_Nivel2.png` (13 componentes con interfaces). No queda trabajo pendiente sobre este documento para la arquitectura genérica; ver Sección 8 para dos puntos abiertos que no bloquean el cierre pero sí conviene tener presentes más adelante.

---

## 8. Ambigüedades detectadas en la auditoría final (no bloquean el cierre de este issue)

1. **`usuario_responsable` de Reportes de Ventas no es una columna de BD.** Ver la nota de `IUsuarios` (Sección 5). Si en algún momento se decide persistir quién generó cada reporte (hoy no se persiste, `TBL_REPORTES_VENTAS` no tiene FKs), eso sería un cambio al diccionario de datos, no a esta arquitectura.
2. ~~**El valor `'Mermas'` de `TBL_REPORTES_VENTAS.tipo_reporte` no tiene una fuente de datos distinta documentada.**~~ **Resuelto el 13/10/2026:** se descartó el tipo 'Mermas', que no tenía respaldo en ningún requisito (ESP-0021 v04.00, Diccionario de Datos v06.00). No hace falta la arista `Reportes de Ventas → Alertas de Vencimiento`.
