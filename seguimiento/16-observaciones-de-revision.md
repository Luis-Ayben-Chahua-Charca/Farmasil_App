# Observaciones de revisión — FARMASIL

| Artefacto | Observaciones de revisión |
| --- | --- |
| Versión | 10.00 |
| Fecha | 05/12/2026 |
| Responsable | AUT-0001 |

## Historial de versiones

| Versión | Fecha | Cambio |
| --- | --- | --- |
| 01.00 | 24/11/2026 | Se crea el documento y se registra su convención (DEC-085). Primeras observaciones, OBS-001 a OBS-012, tomadas de la revisión de los PR #182, #184, #185, #186 y #187 (sprint S2). El registro es parcial: queda pendiente una auditoría de los PR anteriores (sección 7). |
| 02.00 | 24/11/2026 | Se agregan OBS-013 a OBS-016, de la revisión del PR #189 (DOC, sprint S2). El registro sigue siendo parcial: la auditoría de los PR anteriores es el issue #190. |
| 03.00 | 28/11/2026 | Se agregan OBS-017 y OBS-018, de la revisión del PR #199 (DOC, issue #107): trazabilidad de pruebas nuevas y convenciones de rama y commit. El registro sigue siendo parcial; la auditoría del issue #190 no se ha realizado. |
| 04.00 | 28/11/2026 | Se agregan OBS-019 y OBS-020, de la revisión del PR #200 (ALV, issue #109): evidencia pendiente en el cuerpo del PR y cobertura del traslado de avisos al contexto de interfaz. Se conservan las entradas vigentes de main. El registro sigue siendo parcial; la auditoría #190 no se ha realizado. |
| 05.00 | 28/11/2026 | Se agregan OBS-021 y OBS-022 de la revisión del PR #201 (REA, issue #110): coherencia del estado documental en trazabilidad y actualización de los casos del plan 09. Se conservan las entradas anteriores y el carácter parcial del registro; la auditoría #190 sigue pendiente. |
| 06.00 | 28/11/2026 | Se agrega OBS-023 de la revisión del PR #204 (RES, issue #102): falta de estructura y evidencia de pruebas en el cuerpo del PR. Se conservan las observaciones anteriores y el alcance parcial del registro; la auditoría #190 sigue pendiente. |
| 07.00 | 28/11/2026 | Se agregan OBS-024 y OBS-025 de la revisión del PR #205 (REP, issue #108): casos de prueba para los nuevos filtros y referencia del issue en el commit documental. Se conservan OBS-001 a OBS-023 de main y el alcance parcial del registro; la auditoría #190 sigue pendiente. |
| 08.00 | 28/11/2026 | Se agregan OBS-026 a OBS-028 de la revisión del PR #206 (DEV, issue #105): trazabilidad de pruebas nuevas, evidencia del cuerpo del PR y referencia de lista retirada en VP-07. Se documenta la subsanación local de los dos bloqueos con 757 pruebas. Se conservan las entradas anteriores y el alcance parcial; la auditoría #190 sigue pendiente. |
| 09.00 | 04/12/2026 | Se agregan OBS-029 y OBS-030, de la revisión de coherencia de los diagramas de arquitectura (ACD-03 y GUI-01) al preparar el artículo de arquitectura. No provienen de un PR. Se conservan las entradas anteriores y el alcance parcial del registro; la auditoría #190 sigue pendiente. |
| 10.00 | 05/12/2026 | Issue #190: se agregan OBS-031 a OBS-042, de las revisiones de los PR #196 a #198, #208 y #209, y OBS-030 pasa a cerradas (PR #219). |

> **Registro parcial.** Este documento no recoge todas las observaciones desde el sprint S1; falta la auditoría descrita en la sección 7.

## 1. Para qué existe

Al revisar un PR aparecen defectos reales que no bloquean su fusión: algo que hoy no se manifiesta, un detalle de calidad, un documento que conviene alinear. Si solo se mencionan en el comentario del PR, se pierden al fusionarlo. Este documento los recoge, uno por fila, para resolverlos al cierre de cada sprint.

No sustituye a otros documentos:

| Documento | Qué registra | Cuándo NO va aquí |
| --- | --- | --- |
| `11-registro-pendientes.md`, `PEN-NNN` | Una pregunta sin respuesta que bloquea un artefacto | Si la observación es una pregunta para la dueña o el equipo, va como `PEN` |
| `11-registro-pendientes.md`, `DEC-NNN` | Una decisión ya tomada | Si resolver la observación obliga a cambiar una decisión, primero se registra la `DEC` nueva |
| `15-hallazgos-de-uso.md`, `HAL-NNN` | Lo que solo se descubre usando la aplicación a mano | Si se vio leyendo código o documentos durante una revisión, va aquí |
| Comentarios de un PR | Lo que bloquea esa fusión | Si el defecto bloquea el PR, se corrige o se pide cambios; no se archiva aquí |
| Issues de GitHub | El trabajo de corregir | Aquí se anota el número cuando la observación se convierte en trabajo |

## 2. Cómo se usa

1. **Registrar.** Quien revisa un PR (R1, R8 o un agente de IA) anota cada observación que no bloquea con el siguiente `OBS-NNN` libre, al terminar la revisión y antes de fusionar. Basta una frase, el módulo y el PR de origen.
2. **Clasificar.** Se asigna tipo y gravedad. Una observación nueva queda en estado *Nuevo*.
3. **Resolver al cierre del sprint.** En la revisión de cierre se recorre la sección 4. Cada observación se corrige, se convierte en `PEN` (si falta una decisión), se asigna a un issue ya planificado o se descarta con su razón. Un grupo de observaciones del mismo módulo puede corregirse en un solo issue con la etiqueta `mod:XXX`.
4. **Cerrar.** Al fusionarse la corrección, la fila pasa a la sección 5 con la fecha y el PR. Si se decide no corregirla, pasa igual con estado *Descartado* y la razón.
5. **Numeración.** Antes de registrar, se comprueba el último `OBS-NNN` en `main` y en las ramas remotas. Si varios PR en paralelo registran observaciones, el que fusiona segundo toma los números libres y la versión siguiente del documento.

**Agentes de IA.** Al terminar una revisión, el agente lista las observaciones que no bloquean y propone sus filas para este documento; no las deja solo en el mensaje final. Una observación no se corrige dentro de otro PR: tiene su propio issue.

**Tipos:** *Defecto latente* (no se manifiesta hoy, sí cuando otro módulo cambie), *Calidad* (código o diseño interno mejorable), *Cobertura* (falta una prueba automática), *Documento* (catálogo, plan de pruebas o mockup por alinear), *Diseño* (decisión de pantalla que conviene revisar).
**Gravedad:** *Media* si puede causar un error visible al cambiar el contexto; *Baja* si es cosmético, de estilo o de bajo riesgo.
**Estados:** *Nuevo*, *En análisis*, *En issue*, *Corregido*, *Descartado*.

## 3. Plantilla de una entrada

| Campo | Qué escribir |
| --- | --- |
| Observación | Qué se vio, en una o dos frases, y por qué no bloquea. |
| Módulo | Prefijo del módulo (`USR`, `INV`…) o `GEN` si es transversal |
| PR de origen | PR en cuya revisión se vio |
| Relacionado | `ESP`, `DEC`, `PEN`, `HAL` o issue que toca |
| Issue | Número del issue que la corrige, cuando exista |

## 4. Observaciones abiertas

| Código | Observación | Módulo | Tipo | Gravedad | Estado | PR de origen | Relacionado | Issue |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| OBS-001 | `MotivoAccionesAdministrador` no notifica cambios: si la sesión cambia con la pantalla abierta, el `ToolTip` y la habilitación de los botones conservan el rol anterior. Hoy no se manifiesta porque las vistas se crean al abrir el módulo. | GEN (INV, PRV, PAG) | Defecto latente | Baja | Nuevo | #182, #184, #186 | #88 (fusionado en #183), DEC-075 | |
| OBS-002 | El SQL de `InventarioRepositorio` no tiene pruebas automáticas; solo lo cubren las manuales. | INV | Cobertura | Media | Nuevo | #182 | #94 | |
| OBS-003 | Los filtros de la consulta se reinician después de cada alta, actualización o baja, y la persona pierde el contexto de lo que estaba mirando. | INV | Diseño | Baja | Nuevo | #182 | #93 | |
| OBS-004 | No hay un botón «Nuevo» para volver a la ficha en blanco después de seleccionar un producto. Ni la ESP ni el mockup lo prevén, así que agregarlo exige decidir. | INV | Diseño | Baja | Nuevo | #182 | #93 | |
| OBS-005 | `VerificarBaja` y `DarDeBaja` no son atómicas: una orden de devolución pendiente creada entre las dos no se detectaría. Riesgo bajo. Si se decide cerrarlo, va como `PEN`. | PRV | Defecto latente | Baja | Nuevo | #184 | ESP-0040, DEC-029 | |
| OBS-006 | En el PNG de `ART-MKP-RES-0001` la tabla de restricciones desborda la tarjeta por la derecha y la columna «Estado» queda cortada. | RES | Documento | Baja | Nuevo | #185 | #92 | |
| OBS-007 | La fila de ESP-0030 en el plan de pruebas 09 sigue diciendo «seleccionar medicamento, consultar…» y no menciona la búsqueda ni los filtros nuevos. | RES | Documento | Baja | Nuevo | #185 | ESP-0030, DEC-082, #102, #104 | |
| OBS-008 | ESP-0030 no valida el valor de los filtros de tipo y estado; la ESP-0038 de PRV sí valida `estadoFiltro`. Son combos cerrados, de riesgo bajo. | RES | Documento | Baja | Nuevo | #185 | ESP-0030, ESP-0038, DEC-079 | |
| OBS-009 | `PagosSimulado` y `PagosSimuladoPruebas` siguen en el código sin uso en producción. Pasa lo mismo con `ProveedoresSimulado`. Se retiran cuando Ventas use las implementaciones reales. | PAG, PRV | Calidad | Baja | Nuevo | #186, #184 | #112 | |
| OBS-010 | `ExigirRolDeConsulta` hace `ExigirRol(Administrador)` o `ExigirRol(Tecnico)` según el rol de la sesión, lo que equivale a «cualquiera de los dos roles». Un método de dos roles lo diría más claro. | PAG | Calidad | Baja | Nuevo | #186 | DEC-069 | |
| OBS-011 | `AlertasServicio` tiene dos constructores públicos con `IDevoluciones?` opcional «por compatibilidad»: si falta la dependencia, `Eliminar` falla en ejecución. Un solo constructor con la dependencia obligatoria fallaría al construirse. | ALV | Calidad | Media | Nuevo | #187 | #109 | |
| OBS-012 | `AlertasServicio.Consultar` lanza `ArgumentException` para un estado de filtro inválido, aunque DEC-072 y DEC-079 la reservan para errores de programación. El combo es cerrado, así que hoy no es alcanzable. Viene del #87. | ALV | Calidad | Baja | Nuevo | #187 | DEC-072, DEC-079, #87 | |
| OBS-013 | La VistaModelo de DOC ejecuta SQL de forma síncrona en el hilo de la interfaz (`ConfirmarEmision`, `CargarVentasPendientes`, `Consultar`), a diferencia de los demás módulos, que usan `Task.Run`. | DOC | Calidad | Media | Nuevo | #189 | #109, #107 | |
| OBS-014 | DOC muestra el éxito y los errores en una etiqueta (`Mensaje`) en lugar de `IMensajeServicio`, como hacen los demás módulos. Viene de la consulta (#169). | DOC | Calidad | Baja | Nuevo | #189, #169 | DEC-072 | |
| OBS-015 | `MensajesComprobantes.AccesoDenegado` dice «no permite consultar comprobantes» y también se usa al registrar. | DOC | Calidad | Baja | Nuevo | #189 | ESP-0009 | |
| OBS-016 | La guía de nomenclatura no define identificador para tres controles de la pantalla de DOC: «Limpiar filtros» de las ventas, el código de venta de la ficha y la tabla de detalle de la previsualización. En el #189 se quitaron los identificadores inventados; si esos controles deben tener ID, hay que registrarlos en la guía (DEC-060). | DOC | Documento | Baja | Nuevo | #189 | DEC-060, DEC-077 | |
| OBS-017 | Las ocho pruebas nuevas de DOC del PR #199 carecen de `Trait("Tecnica", ...)`; las dos de previsualización/PDF usan el ID de un control como `Especificacion` en vez de ESP-0009. La omisión dificulta filtrar la cobertura exigida por DEC-070, aunque las pruebas se ejecutan y pasan. | DOC | Calidad | Baja | Nuevo | #199 | DEC-070, ESP-0009, ESP-0011, ESP-0012 | |
| OBS-018 | La rama del PR #199 no incluye el número del issue y su único commit no sigue Conventional Commits ni incluye `Refs #107`. Es una desviación de forma del plan §8 y CONTRIBUTING; el PR sí contiene `Closes #107` y pasa `issue-link`. | DOC | Calidad | Baja | Nuevo | #199 | #107, plan de implementación §8, CONTRIBUTING | |
| OBS-019 | El cuerpo del PR #200 conserva «indicar resultado» y todas las comprobaciones sin marcar, aunque la revisión del SHA 43fde785 confirma build sin advertencias y 648 pruebas correctas (7 de RNF-0010). Debe completar la evidencia y distinguir lo ejecutado de UI/SQL pendiente; es un ajuste documental y no un fallo del proceso. | ALV | Documento | Baja | Nuevo | #200 | #109, plan de implementación §8 | |
| OBS-020 | La prueba `ElAvisoSeRecibeDesdeElEventoYPermiteNavegarALaConsulta` publica desde el contexto del propio test y no comprueba la rama `SynchronizationContext.Post`. Falta un caso con contexto emisor distinto que verifique que los cambios de propiedades ocurran al procesar la cola de interfaz; el código actual sí deriva el aviso al contexto configurado. | ALV, GEN | Cobertura | Baja | Nuevo | #200 | RNF-0010, DEC-021 | |
| OBS-021 | El PR #201 marca ILA/ESP-0045 a 0048 como `Concluido`, pero las cuatro filas del módulo 12 en la matriz 04 siguen `Pendiente`. Tras resolver los bloqueos de alcance, alinear el estado documental de ambos artefactos; esta diferencia de seguimiento no demuestra que la implementación esté terminada. | REA | Documento | Baja | Nuevo | #201 | #110, catálogo 04, ILA/ESP-0045 a 0048 | |
| OBS-022 | El plan 09 de REA enumera filtros de prioridad y origen, pero no la búsqueda parcial por nombre ni la cantidad sugerida calculada y de solo lectura que incorpora el PR #201. Alinear los casos documentales con el contrato que se implementará en #119; el PR actual no cambia código ejecutable. | REA | Documento | Baja | Nuevo | #201 | ESP-0045 a 0047, #119, PEN-033 | |
| OBS-023 | El cuerpo del PR #204 solo enlaza #102 y enumera ESP-0029 a ESP-0032: omite las secciones Qué cambia, Cómo se probó y el checklist de la plantilla. La revisión del SHA 9c288479 confirma build sin advertencias y 696 pruebas correctas, incluidas 37 de RES; documentar esa evidencia y distinguirla de SQL y recorrido manual pendientes. Es una omisión documental, no un fallo de las pruebas ejecutadas. | RES | Documento | Baja | Nuevo | #204 | #102, plan de implementación §8, plantilla de PR | |
| OBS-024 | ILA/ESP-0022 incorporan búsqueda opcional por identificador o tipo de reporte, pero el módulo REP del plan 09 conserva solo el listado y apertura sin casos de esos filtros. Alinear los casos documentales antes de automatizar la consulta; no bloquea la adecuación porque el contrato de búsqueda sí está descrito y la implementación corresponde a #118. | REP | Documento | Baja | Nuevo | #205 | ESP-0022, #108, #118, plan 09 | |
| OBS-025 | El commit documental e65c2e9f del PR #205 no contiene Refs #108. El cuerpo del PR sí incluye Closes #108, por lo que se conserva el vínculo de cierre; falta la referencia exigida por CONTRIBUTING y el plan §8 en el historial. OBS-018 conserva el antecedente del commit DOC y de la rama reutilizada, sin duplicarlo aquí. | REP | Calidad | Baja | Nuevo | #205 | #108, CONTRIBUTING, plan de implementación §8, OBS-018 | |
| OBS-026 | Las tres pruebas nuevas de RegistroDevolucionesSqlPruebas y AgregarPersistenciaRegistraDevolucionesRepositorio carecen de Trait de Especificacion y Tecnica (cuatro métodos, cinco casos). Se ejecutan y pasan, pero no pueden filtrarse por la trazabilidad exigida desde #79; no se pide etiquetar las pruebas antiguas modificadas. | DEV | Calidad | Baja | Nuevo | #206 | DEC-070, plan 09, #105 | |
| OBS-027 | El cuerpo del PR #206 conserva 689 pruebas y la casilla de CI pendiente. La cabeza ffbe3f3c pasa build-and-test e issue-link; tanto CI como la revisión local confirman 735 pruebas y compilación sin advertencias. Actualizar la evidencia y separar las pruebas automáticas de SQL y recorrido manual no verificados. Es un ajuste documental, no un fallo de CI. | DEV | Documento | Baja | Nuevo | #206 | #105, plantilla de PR, plan de implementación §8 | |
| OBS-028 | VP-07_OrdenDevolucion.puml todavía indica actualizar DEV-TBL-ORDENES-DEVOLUCION (línea 148), identificador retirado por DEC-083 en favor de DEV-PNL-ORDENES. Es preexistente al PR #206 y su XAML sí usa el panel correcto; alinear la fuente y regenerar su PNG en el issue de seguimiento. No bloquea la implementación. | DEV | Documento | Baja | Nuevo | #206 | DEC-083, ESP-0026, VP-07, #96 | |
| OBS-029 | ACD-03_MatrizAccesoRepositorio.puml no refleja la lectura H5 de DEC-087: la fila de Lotes muestra `TBL_PRODUCTOS` solo como «R IInvent.», sin la lectura de solo lectura que Lotes hace en su Persistencia, y la leyenda todavía dice que H5 «se eliminó», en referencia a la lectura de Devoluciones que retiró DEC-057. AFD-04 ya muestra la lectura vigente. Alinear la celda y la leyenda y regenerar el PNG. No bloquea: el código sigue DEC-087. | GEN | Documento | Baja | Nuevo | — (revisión de diagramas) | DEC-055, DEC-057, DEC-087, ACD-03, AFD-04 | |
| OBS-031 | Parte de las pruebas nuevas de INV y PAG duplican las que ya trajeron #182 y #186 con otro nombre (camino básico de crear y de dar de baja, entre otras). Aportan poco y alargan la suite. | INV, PAG | Calidad | Baja | Nuevo | #197 | #94, #182, #186 |  |
| OBS-032 | En el mockup de DEV, el botón «Buscar» y el «Sí, Eliminar» del modal llevan la leyenda «Solo disponible para el Administrador». Las cuatro operaciones de DEV son exclusivas del Administrador y la Técnica no llega a la pantalla (el módulo se ve deshabilitado en el menú, DEC-075), así que la leyenda por botón sobra. | DEV | Documento | Baja | Nuevo | #196 | DEC-075, DEC-083 |  |
| OBS-033 | La fila de ESP-0026 del plan 09 sigue diciendo «listar las órdenes, seleccionar una y desplegar cabecera y detalle» y no menciona la búsqueda ni el filtro por proveedor. Igual que OBS-007 en RES. | DEV | Documento | Baja | Nuevo | #196 | ESP-0026, #105 |  |
| OBS-034 | La regla de estado de DEC-034 está escrita dos veces: en C# (`LotesServicio.DerivarEstado`, para ESP-0043) y en los `CASE` SQL de `LotesSql` (`Descontar`, `Restituir`, `Liberar`). Hoy coinciden; si una cambia, la otra queda distinta. | LOT | Defecto latente | Media | Nuevo | #198 | DEC-034, #101 |  |
| OBS-035 | ESP-0042 v03.00 pide igualdad exacta en el número de lote y el código del PR #198 busca por coincidencia parcial. DEC-093 adopta la búsqueda parcial: falta versionar ESP-0042 (v04.00), ILA-0042 y la fila de ESP-0042 del plan 09, y registrar DEC-093. El código no cambia. | LOT | Documento | Baja | En issue | #198 | DEC-093, DEC-061, ESP-0042 | #217 |
| OBS-036 | `AlertasRepositorio` y `DevolucionesRepositorio` conservan un constructor de un parámetro que crea su propio `ContextoTransaccionSql`. Si se usara, `ILotes` no vería la transacción y se rompería la atomicidad sin aviso. Hoy la inyección elige el de dos parámetros. Quitar ambos. | ALV, DEV | Defecto latente | Media | En issue | #198 | DEC-094, PEN-039 | #222 |
| OBS-037 | Quedan comentarios desactualizados sobre PEN-039 en `src/FarmasilApp.Modelo/ALV/AlertasServicio.cs` (líneas 65 y 111) y en `tests/FarmasilApp.Pruebas/ALV/AlertasEscrituraPruebas.cs` (línea 44). Falta registrar DEC-094, cambiar en PEN-039 el criterio de cierre (T-012 contra la base en el #116) y el responsable (R8), y describir el mecanismo de DEC-094 en `Contexto_Arquitectura_FARMASIL_ParaAgentesIA.md` §5.11. | ALV, GEN | Documento | Baja | En issue | #198 | DEC-094, PEN-039, #116 | #222 |
| OBS-038 | `LotesViewModel` no tiene pruebas, y faltan filas del plan 09 que se pueden probar sin base: el mismo lote en otro medicamento (T-001), la partición del filtro de estado (T-001) y las ramas de la baja con confirmación negativa (T-003). | LOT | Cobertura | Media | Nuevo | #198 | Plan 09, módulo 11 |  |
| OBS-039 | Las filas de ESP-0050 del plan 09 no mencionan la búsqueda `COT-SRH-PRODUCTO`, el selector por fila `COT-CMB-PROVEEDOR-SELECCIONADO` ni la cantidad sugerida que entrega REA. Igual que OBS-033 en DEV. | COT | Documento | Baja | Nuevo | #208 | ESP-0050, DEC-091 |  |
| OBS-040 | `ItemReabastecimientoDto` del código (y `ReabastecimientoSimulado`) todavía no tiene `CantidadSugerida`, que DEC-091 agrega al contrato. Se incorpora al implementar REA real o COT. | REA, COT | Defecto latente | Media | Nuevo | #208 | DEC-091, PEN-033, #117, #119 |  |
| OBS-041 | `VentaCompletaFlujoPruebas` agrega la venta a mano en el doble de `IVentas` porque el registro de venta no existe todavía. Al cerrar el #99, la prueba debe registrar la venta con `VentaServicio` y comprobar el descuento de stock. | VEN, DOC | Cobertura | Media | Nuevo | #209 | #99, #104 |  |
| OBS-042 | No se revisó prueba por prueba si las nuevas de LOT, DEV, DOC y RES repiten las de `main` (como pasó en ALV y en #197, OBS-031), ni se hicieron mutaciones en DEV, RES y ALV. | LOT, DEV, DOC, RES | Cobertura | Baja | Nuevo | #209 | OBS-031 |  |

## 5. Observaciones cerradas

| Código | Observación | Estado | Cerrado | PR o razón |
| --- | --- | --- | --- | --- |
| OBS-030 | La leyenda de GUI-01 describía el estado de la implementación («Modelo objetivo de 13 módulos; el código observado integra solo los registrados.»). | Corregido | 05/12/2026 | PR #219 (GUI-01 v01.01 retira la línea y regenera el PNG) |

## 6. Origen de las observaciones de esta versión

OBS-001 a OBS-012 salen de la revisión que R1 (Leyni) pidió, con ayuda de un agente de IA, de los PR #182 (INV), #184 (PRV), #185 (RES), #186 (PAG) y #187 (ALV) del sprint S2, entre el 23 y el 24/11/2026. OBS-013 a OBS-016 salen de la revisión del PR #189 (DOC), el 24/11/2026. La atomicidad entre ALV y LOT, que también salió de la revisión del #187, ya está registrada como `PEN-039` y no se repite aquí.

OBS-017 y OBS-018 salen de la revisión del PR #199 (DOC, issue #107), el 28/11/2026. Los bloqueos de esa revisión se mantienen en el informe de cambios solicitados y no se archivan como OBS.

OBS-019 y OBS-020 salen de la revisión del PR #200 (ALV, issue #109), el 28/11/2026. La corrección de OBS-011 incluida en ese PR se señala en el informe por requerir su propio issue según AGENTS §7; no se cierra aquí antes de una fusión.

OBS-021 y OBS-022 salen de la revisión del PR #201 (REA, issue #110), el 28/11/2026. Los bloqueos de C2/C3 y del acceso a datos se documentaron en el informe de cambios solicitados. La subsanación del mismo PR retira los contadores sin respaldo, corrige el HTML y explicita las lecturas autorizadas; OBS-021 y OBS-022 permanecen abiertas para su propio seguimiento.

OBS-023 sale de la revisión del PR #204 (RES, issue #102), el 28/11/2026. El bloqueo de arquitectura por la lectura de TBL_PRODUCTOS fuera de las excepciones de DEC-055 se documenta en el informe de cambios solicitados y no se archiva como OBS. No se ejecutó la aplicación ni se crearon hallazgos de uso.

OBS-024 y OBS-025 salen de la revisión del PR #205 (REP, issue #108), cabeza e65c2e9f, el 28/11/2026. Se revisó una copia temporal del SHA remoto porque el checkout local conservaba 9286c41f. Los bloqueos de alcance y de preservación de las correcciones DOC del PR #199 se documentan en el informe de cambios solicitados; no se archivan como OBS. La subsanación del mismo PR conserva las correcciones DOC ya fusionadas en #199 y se prepara en un worktree aislado de la cabeza remota; OBS-024 y OBS-025 mantienen su seguimiento propio. No se ejecutó la aplicación ni se crearon hallazgos de uso.

OBS-026 a OBS-028 salen de la revisión del PR #206 (DEV, issue #105), cabeza ffbe3f3c, el 28/11/2026. Se revisó y ejecutó build/test exclusivamente en C:/dev/ProyectoFarmasil, coincidente con la cabeza remota: 735 pruebas, sin errores ni advertencias. Los bloqueos de identidad de la orden durante la carga asíncrona de edición y de cobertura unitaria del plan 09 quedan en el informe de cambios solicitados; no se archivan como OBS. No se ejecutó la aplicación; SQL quedó sin verificar porque la instancia local no respondió. No se crearon HAL ni se realizó la auditoría #190.

La subsanación autorizada del PR #206 corrige la identidad de la orden al cargar y guardar la edición, descarta las remesas y líneas de selecciones anteriores y completa los casos unitarios de cantidades, proveedor, comentario y stock. Se verificó exclusivamente en el repositorio principal: compilación Release sin errores ni advertencias y 757 pruebas aprobadas (22 casos adicionales, incluidos seis de la regresión de selección). OBS-026 y OBS-028 conservan su propio seguimiento; el cuerpo corregido del PR queda como borrador para publicación por Leyni (OBS-027). Las tres siguen en estado Nuevo; la preparación local no es una fusión.

OBS-029 y OBS-030 salen de la revisión de coherencia de los diagramas de arquitectura hecha el 30/11/2026 al preparar el artículo de arquitectura, con apoyo de un agente de IA. No provienen de la revisión de un PR; las copias de los diagramas usadas en el artículo se generaron aparte y no modifican las fuentes del repositorio.

OBS-031 a OBS-042 salen de las revisiones de los PR #196 (DEV), #197 (pruebas de PRV, INV y PAG), #198 (LOT), #208 (COT) y #209 (pruebas de LOT, RES, DEV, ALV y DOC), entre el 24/11 y el 30/11/2026, con apoyo de un agente de IA. Se anotaron al revisar y se registran al cerrarse cada PR, solo las que no se corrigieron en su subsanación. OBS-035 resulta de DEC-093 y OBS-036 y OBS-037, de DEC-094, decididas por el Arquitecto el 05/12/2026. OBS-030 se cierra porque el PR #219 retiró la línea de la leyenda de GUI-01.

## 7. Cobertura de este documento y auditoría pendiente

**Este documento no recoge todas las observaciones del proyecto.** Solo contiene las observaciones de los PR citados en la sección 6, registradas al crearlo y en las revisiones posteriores indicadas. Quedan fuera:

- Las observaciones de los demás PR revisados o fusionados desde el sprint S1 (por ejemplo, #167, #168, #169, #174, #176, #181 y #183), cuyo detalle solo quedó en los comentarios de cada PR o en mensajes de revisión que no se conservaron.
- Cualquier observación de un PR de S1 que se fusionó sin revisión formal.

**Pendiente: una auditoría para encontrarlas.** Hay que recorrer, PR por PR desde S1, los comentarios y las revisiones de GitHub, los mensajes de commit y los registros de revisión que existan, y anotar aquí cada observación que no bloqueó. Hasta que esa auditoría se haga y se anote su fecha y su alcance en esta sección, ninguna persona debe dar por resuelto el sprint S2 ni los anteriores con solo vaciar la sección 4: la ausencia de una observación en este documento no significa que no exista.

La auditoría es el issue #190.

Estado de la auditoría: **no realizada**.
