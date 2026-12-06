# Auditoría de pantallas — FARMASIL

| Artefacto | Auditoría de pantallas |
| --- | --- |
| Versión | 02.00 |
| Fecha | 05/12/2026 |
| Responsable | AUT-0001 |
| Issue | #210 |

## Historial de versiones

| Versión | Fecha | Cambio |
| --- | --- | --- |
| 01.00 | 04/12/2026 | Issue #210: primera versión. Revisión estática de las diez pantallas del menú, de la ventana principal y del inicio. Se leen las capturas de la guía exploratoria (#188) y se registran de ellas HAL-015 a HAL-025. La fase con la aplicación queda pendiente (sección 7). |
| 02.00 | 05/12/2026 | Issue #210: recorrido con la aplicación contra `DB_FARMASIL_PRUEBAS` recién creada, con las cuentas de prueba, a 1180x720 y a 1080x600. Se confirman o descartan los hallazgos *por confirmar* de la versión anterior, se registran HAL-026 a HAL-055 y se agregan 34 capturas en `docs/pruebas/evidencias-pdf/auditoria/` (una de ellas tomada por Leyni). La sección 7 queda con lo que sigue sin verificar, y la 8 agrupa los issues por causa (DEC-092). |

## 1. Alcance y método

**Qué se audita.** Las pantallas que están en `main` hasta el commit `8b578ae` (04/12/2026) y aparecen en el menú (`RegistroDependencias.cs:33-42`):

- Ventas (VEN)
- Comprobantes tributarios (DOC)
- Inventario (INV)
- Lotes (LOT)
- Alertas de vencimiento (ALV)
- Métodos de pago (PAG)
- Restricciones de venta (RES)
- Usuarios (USR)
- Proveedores (PRV)
- Devoluciones a proveedores (DEV)

También se auditan, como GEN, la ventana principal, el inicio de sesión y la pantalla que se abre al entrar. REP, REA y COT todavía no tienen pantalla y quedan fuera.

**Fuentes.** Cada pantalla se compara con:

- las especificaciones (`catalogo/03-especificaciones.md`);
- el mockup aprobado `ART-MKP-<MOD>-0001` (DEC-054);
- la guía de nomenclatura (DEC-060 a DEC-062);
- la matriz de permisos (DEC-075);
- las decisiones del registro 11.

Se buscan los diez patrones de los hallazgos de Lotes (HAL-004 a HAL-014), numerados P1 a P10 en la sección 2.

**Pasos.**

1. **Revisión estática (04/12/2026).** Se leen el XAML, la VistaModelo y los mensajes de cada módulo.
   - `dotnet build FarmasilApp.slnx --configuration Release`: 0 advertencias y 0 errores.
   - `dotnet test --no-build`: 857 de 857 pruebas correctas.
2. **Capturas previas.** Se leen las capturas de la guía exploratoria (#188), que tomó Leyni con vistas que no han cambiado desde entonces. De ellas salen HAL-015 a HAL-025.
3. **Recorrido con la aplicación (05/12/2026).** Lo hace el agente con control del escritorio, sobre `DB_FARMASIL_PRUEBAS` recreada con `database/recrear.ps1`. Leyni confirmó que la configuración local apunta a esa base. Se usan las cuentas `admin_prueba` y `tecnico_prueba`.
   - **Tamaños:** la ventana se probó a 1180x720 (tamaño inicial) y a 1080x600 (mínimo), a escala de pantalla 100 %.
   - **Aviso de vencimientos:** estuvo visible en todo el recorrido, porque los datos de prueba tienen dos remesas próximas a vencer.
   - **Capturas:** recortan solo la ventana de FARMASIL. En las tres que necesitan un margen para el tooltip o el mensaje, el escritorio está tapado.
   - `GEN-01-menu-minimo.png` la tomó Leyni el 04/12/2026, a otra escala de pantalla.

**Datos que quedaron en la base.** Las pruebas de P1 crearon una cuenta (`tecnico_tecnico_copia`), un método de pago (`YapeX`), una restricción de Ibuprofeno y una orden de devolución con los datos de ORD-2026-001. Conviene recrear `DB_FARMASIL_PRUEBAS` antes de la próxima prueba manual.

**Leyenda de la matriz.**

| Valor | Significado |
| --- | --- |
| Cumple | Visto en la aplicación. Si dice *(código)*, visto solo en el código |
| Falla | Confirmado con la aplicación; cita el `HAL` (y la captura en la sección 4) |
| Falla *(código)* | Visto solo en el código: **por confirmar**, con su `AUD-PAN-NNN` |
| No verificado | No se pudo comprobar en el recorrido; queda en la sección 7 |
| N/A | El patrón no aplica a la pantalla |

## 2. Patrones

| Código | Patrón |
| --- | --- |
| P1 | Con un registro seleccionado se puede pulsar «Crear» y generar otro a partir de sus datos |
| P2 | La ficha es editable antes de pulsar «Actualizar»; «Crear» o la baja siguen activos durante la edición |
| P3 | No hay forma de limpiar la ficha ni de cancelar una edición |
| P4 | Tarjetas y tabla redundantes |
| P5 | Al tamaño mínimo y con el aviso de vencimientos: contenido o botones inalcanzables, tablas de una o dos filas, columnas cortadas |
| P6 | Filtros sin vuelta a «Todos» o que excluyen registros que deberían poder buscarse |
| P7 | Identificadores internos, códigos de la documentación o nombres de enum en pantalla |
| P8 | Textos cortados |
| P9 | Disposición frente al mockup aprobado |
| P10 | Identificadores según la guía, mensajes según la ESP, modal de baja y permisos de la Técnica con su motivo |

## 3. Matriz pantalla × patrón

| Pantalla | P1 | P2 | P3 | P4 | P5 | P6 | P7 | P8 | P9 | P10 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| GEN | N/A | N/A | Falla HAL-052 | Falla HAL-053 | Cumple (menú) | N/A | Falla HAL-050, HAL-051 | Falla HAL-014, HAL-055 | Falla HAL-025, HAL-054 | Cumple (motivo del menú); Falla *(código)* AUD-PAN-002, AUD-PAN-003 |
| USR | Falla HAL-026 | Falla HAL-027 | Falla HAL-052 | Falla HAL-002 | Falla HAL-024 | Cumple *(código)* | Falla HAL-050 | Falla HAL-024 | Cumple | Cumple *(código)* |
| PRV | Falla HAL-004 | Falla HAL-028 | Falla HAL-052 | Falla HAL-053 | Falla HAL-017, HAL-029 | Cumple | Falla HAL-018 | Cumple | Falla HAL-016 | Falla HAL-015; acceso de la Técnica Cumple |
| INV | Falla HAL-004 | Falla HAL-020 | Falla OBS-004 | Falla HAL-053 | Falla HAL-022, HAL-030 | Falla *(código)* AUD-PAN-012 | Falla HAL-019, HAL-051 | Falla HAL-055 | Falla HAL-021 | Falla HAL-031 |
| LOT | Falla HAL-004 | Falla HAL-005 | Falla HAL-006 | Falla HAL-009 | Falla HAL-007 | Falla HAL-012 | Falla HAL-010, HAL-011, HAL-032 | Cumple | Falla HAL-008 | No verificado |
| PAG | Falla HAL-033 | Falla HAL-034 | Falla HAL-052 | Falla HAL-053 | Falla HAL-035 | Cumple | Cumple | Falla HAL-023, HAL-035 | Cumple | Cumple |
| RES | Falla HAL-036 | Falla HAL-037 | Falla HAL-052 | Falla HAL-053 | Falla HAL-038 | Cumple *(código)* | Cumple | Falla HAL-038 | Falla HAL-039 | Cumple *(código)* |
| ALV | Falla HAL-042 | Falla HAL-042 | Falla HAL-052 | Falla HAL-053 | Falla HAL-044 | Falla HAL-043 | Falla HAL-040, HAL-051 | Falla HAL-055 | Falla HAL-054 | Falla HAL-041; Falla *(código)* AUD-PAN-033 |
| DEV | Falla HAL-045 | Falla HAL-046 | Falla HAL-052 | N/A (DEC-083) | Cumple | Falla *(código)* AUD-PAN-037 | Cumple | Falla HAL-055 | Falla HAL-054 | Cumple *(código)* |
| DOC | N/A | Cumple *(código)* | Cumple (DEC-077) | N/A | No verificado | Cumple | Falla HAL-051 | Cumple | Falla HAL-054 | Falla HAL-047, HAL-048, OBS-016; Falla *(código)* AUD-PAN-040 |
| VEN | N/A | N/A | N/A | N/A | Falla HAL-049 | No verificado | Cumple | Falla HAL-049 | Cumple | Falla *(código)* AUD-PAN-044 |

**Resumen.**

- **P1 (crear a partir del seleccionado).** Falla en todos los módulos de mantenimiento: además de LOT, INV y PRV (HAL-004), se confirmó creando un registro nuevo en USR, PAG, RES y DEV. ALV deja «Registrar alerta» habilitado con una alerta seleccionada.
- **P2 y P3.** Fallan en todos los módulos de mantenimiento: la ficha es editable antes de «Actualizar», y no hay forma de limpiarla ni de cancelar.
- **P5 (tamaño).** La causa común es que el contenido de la ventana principal no se desplaza, y solo DEV y DOC tienen su propia barra.
  - Con el aviso visible, la tabla de PRV e INV desaparece incluso al tamaño inicial.
  - RES y VEN cortan su columna derecha también al tamaño inicial.
  - El menú sí cabe al mínimo.
- **Formatos.** ALV muestra las fechas como mes/día y DOC los totales con «$» (HAL-051).

## 4. Hallazgos por pantalla

La columna «Estado» indica si el hallazgo está confirmado con la aplicación (con su `HAL` y su captura) o *por confirmar*. Las capturas sin otra indicación están en `docs/pruebas/evidencias-pdf/auditoria/`. Las de la guía exploratoria (PRV-03, INV-01, INV-06, PAG-01, PAG-02, USR-01, COM-02) están en `docs/pruebas/evidencias-pdf/`.

### 4.1 GEN: ventana principal, inicio de sesión e inicio

| Código | Patrón | Hallazgo | Evidencia | Estado |
| --- | --- | --- | --- | --- |
| AUD-PAN-001 | P5 | El contenido (`ContentControl`) no tiene `ScrollViewer`. Es la causa de los cortes de P5 de cada módulo. El menú sí cabe al tamaño mínimo, con el aviso visible y «Cerrar sesión» alcanzable. | `MainWindow.xaml:71-73`; GEN-01-menu-minimo, USR-01-minimo-aviso | Menú descartado; contenido confirmado en los HAL de cada módulo |
| AUD-PAN-002 | P10 | El botón «Ver alertas» del aviso no tiene `AutomationId`, y la guía no le asigna uno (como PEN-037). | `MainWindow.xaml:63` | Por confirmar con UI Automation |
| AUD-PAN-003 | P10 | `USR-FRM-INICIO-SESION` está en un `StackPanel`, que no expone par de automatización. | `InicioSesionView.xaml` | Por confirmar con UI Automation |
| HAL-014 | P8 | El texto de la sesión se corta en el menú. | Ya registrado; GEN-01-inicio-demo-pdf | Confirmado |
| HAL-025 | P9 | Al entrar se abre la demostración de PDF. También ocurre con la Técnica. | `MainViewModel.cs:142`; COM-02, GEN-01-inicio-demo-pdf, GEN-02-menu-tecnica-motivo | Confirmado |
| HAL-050 | P7 | El rol se muestra con el nombre del enum, «Tecnico», sin tilde: en el pie del menú, en tarjetas y tabla de USR y en el combo de rol de la ficha. | GEN-02-menu-tecnica-motivo, USR-02-crear-con-seleccion | Confirmado |
| HAL-051 | P7 | Formatos de fecha y número inconsistentes entre pantallas. ALV muestra «2/5/2027» y «11/5/2026» (mes/día), mientras su ficha, el aviso y LOT usan dd/MM/yyyy («05/02/2027», «05/11/2026»). DOC muestra los totales con «$». La ficha de INV muestra el precio con coma decimal («5,00») y las tarjetas con punto («5.00»). | ALV-01, ALV-02, DOC-01, INV-03 | Confirmado |
| HAL-052 | P3 | Ninguna pantalla de mantenimiento (USR, PRV, PAG, RES, ALV, DEV) tiene forma de vaciar la ficha ni de cancelar una edición, como HAL-006 en LOT y OBS-004 en INV. | Capturas de cada módulo | Confirmado |
| HAL-053 | P4 | Tarjetas y tabla muestran el mismo resultado también en PRV, INV, PAG, RES y ALV, como HAL-002 (USR) y HAL-009 (LOT). | PRV-02, INV-01, PAG-01, RES-02, ALV-01 | Confirmado |
| HAL-054 | P9 | ALV, DEV y DOC apilan sus bloques en vertical; sus mockups tienen tres columnas, como en HAL-008, HAL-016 y HAL-021. | ALV-01, DEV-02, DOC-01; ART-MKP-ALV-0001, ART-MKP-DEV-0001, ART-MKP-DOC-0001 | Confirmado |
| HAL-055 | P8 | Los combos cortan el texto elegido sin forma de leerlo completo: proveedor en la ficha de INV («Laboratorios del Pacific»), lote o remesa en ALV («IBU-VENC-001 — Ibuprofeno 400 m») y lote del proveedor en DEV al mínimo. | INV-03, ALV-02, DEV-01 | Confirmado |

El motivo del menú para la Técnica cumple DEC-075: USR, PRV y DEV aparecen deshabilitados con «Solo disponible para el Administrador.» (GEN-02-menu-tecnica-motivo).

### 4.2 USR: Usuarios

| Código | Patrón | Hallazgo | Evidencia | Estado |
| --- | --- | --- | --- | --- |
| HAL-026 | P1 | Con `tecnico_prueba` seleccionada, se cambió el nombre en la ficha y se pulsó «Crear»: se registró una cuenta nueva con el rol y el estado de la seleccionada. | `UsuariosViewModel.cs:52`; USR-02-crear-con-seleccion | Confirmado (era AUD-PAN-004) |
| HAL-027 | P2 | La ficha es editable sin pulsar «Actualizar». Durante la edición, «Crear», «Actualizar» y «Eliminar» siguen habilitados. | `UsuariosViewModel.cs:55`; USR-02, USR-03-edicion-crear-eliminar-activos | Confirmado (era AUD-PAN-005) |
| HAL-024 | P5, P8 | La tabla se corta por la derecha, al tamaño inicial y al mínimo. Al mínimo también se corta la tercera tarjeta. | `UsuariosView.xaml:10`; USR-01, USR-01-minimo-aviso | Confirmado |
| HAL-002 | P4 | Tarjetas y tabla redundantes. | Ya registrado | Confirmado |

### 4.3 PRV: Proveedores

| Código | Patrón | Hallazgo | Evidencia | Estado |
| --- | --- | --- | --- | --- |
| HAL-028 | P2 | La ficha es editable antes de «Actualizar proveedor»: se modificó el teléfono sin pulsarlo. Durante la edición, «Crear proveedor» y «Dar de baja» siguen habilitados. | PRV-03-edicion-id-y-baja-activos, PRV-04-ficha-editable-sin-actualizar | Confirmado (era AUD-PAN-007) |
| HAL-029 | P5 | Con el aviso visible, la tabla no aparece y los botones de la ficha se cortan por abajo, incluso al tamaño inicial. Al mínimo solo se ve el encabezado de la ficha: campos y botones quedan fuera. | PRV-01-minimo-aviso, PRV-02-inicial-aviso-sin-tabla | Confirmado |
| HAL-018 | P7 | La ficha muestra el identificador interno («ID: 1», «ID: 3»). | PRV-03, PRV-04 | Confirmado |
| HAL-015, HAL-016, HAL-017 | P10, P9, P5 | Botón «Seleccionar», disposición y tabla de una fila. | Ya registrados | Confirmado |
| AUD-PAN-010 | P10 | El texto de acceso denegado está en la VistaModelo. | `ProveedoresViewModel.cs:419` | Por confirmar (calidad) |

### 4.4 INV: Inventario

| Código | Patrón | Hallazgo | Evidencia | Estado |
| --- | --- | --- | --- | --- |
| HAL-030 | P5 | Con el aviso visible, la tabla desaparece al tamaño inicial. Al mínimo, los campos y botones de la ficha quedan fuera de la ventana. | `InventarioView.xaml:6`; INV-01-inicial-aviso-sin-tabla, INV-02-minimo-aviso-ficha-fuera | Confirmado |
| HAL-031 | P10 | Con `tecnico_prueba`, la ficha es editable (se modificó el precio). Los botones sí están deshabilitados, con el motivo de DEC-075. | INV-03-tecnica-ficha-editable | Confirmado (era AUD-PAN-013) |
| AUD-PAN-011 | P4 | Tarjetas y tabla redundantes. | — | Pasa a HAL-053 |
| AUD-PAN-012 | P6 | El combo de proveedor de la ficha solo ofrece proveedores activos. | `InventarioViewModel.cs:472-474` | Por confirmar (requiere dar de baja un proveedor con productos) |
| HAL-004, HAL-019, HAL-020, HAL-021, HAL-022 | Varios | Crear a partir del seleccionado, identificadores internos, ficha editable, disposición, tabla de una o dos filas. | Ya registrados; INV-01, INV-03 | Confirmado |

### 4.5 LOT: Lotes

| Código | Patrón | Hallazgo | Evidencia | Estado |
| --- | --- | --- | --- | --- |
| HAL-032 | P7 | La ficha muestra el identificador interno de la remesa («ID: 6»; «Nuevo» si está vacía). | LOT-01-id-interno-en-ficha | Confirmado (primera parte de AUD-PAN-014) |
| AUD-PAN-014 (resto) | P7 | Una remesa de un medicamento descontinuado mostraría el medicamento en blanco en la ficha. En los datos de prueba ningún medicamento con remesas está descontinuado, así que no se pudo ver. | `LotesViewModel.cs:240` | Por confirmar |

HAL-004 a HAL-013 ya cubren los demás patrones. Las tarjetas muestran también «BloqueadoPorDevolucion» (HAL-010).

### 4.6 PAG: Métodos de pago

| Código | Patrón | Hallazgo | Evidencia | Estado |
| --- | --- | --- | --- | --- |
| HAL-033 | P1 | Con «Yape» seleccionado y el nombre cambiado a «YapeX» sin pulsar «Modificar», «Crear» registró un método nuevo. La revisión estática había supuesto que el nombre repetido bastaba para impedirlo. | PAG-01-ficha-editable-sin-modificar, PAG-02-crear-con-seleccion | Confirmado |
| HAL-034 | P2 | La ficha es editable antes de «Modificar». | PAG-01 | Confirmado (era AUD-PAN-015) |
| HAL-035 | P5, P8 | Al mínimo con el aviso visible: «Eliminar» se corta por abajo, y los títulos «Selecciona el Método de Pago» y «Ficha del Método de Pago» se cortan. Solo se ve la primera tarjeta. | PAG-03-minimo-aviso-titulos-y-eliminar-cortados | Confirmado (era AUD-PAN-018) |
| HAL-023 | P8 | Tarjetas en franja horizontal cortadas. | Ya registrado | Confirmado |

Con la Técnica, la ficha es de solo lectura y los botones están deshabilitados con su motivo (PAG-04-tecnica-solo-lectura): cumple.

### 4.7 RES: Restricciones de venta

| Código | Patrón | Hallazgo | Evidencia | Estado |
| --- | --- | --- | --- | --- |
| HAL-036 | P1 | Con la restricción de Ibuprofeno seleccionada y la condición cambiada, «Crear» registró otra restricción con sus datos. | RES-03-ficha-editable-sin-actualizar, RES-04-crear-con-seleccion | Confirmado |
| HAL-037 | P2 | La ficha es editable antes de «Actualizar». | RES-03 | Confirmado (era AUD-PAN-019) |
| HAL-038 | P5, P8 | Al tamaño inicial ya se cortan el botón «Buscar», el botón de baja y la columna «Estado» de la tabla. Al mínimo, además, quedan fuera los botones de la ficha. | `RestriccionesView.xaml:5`; RES-01-minimo-aviso-buscar-y-botones-fuera, RES-02-inicial-buscar-y-baja-cortados | Confirmado (era AUD-PAN-022) |
| HAL-039 | P9 | Las tarjetas no tienen el color por tipo del mockup. | RES-02; ART-MKP-RES-0001 | Confirmado (era AUD-PAN-023) |

### 4.8 ALV: Alertas de vencimiento

| Código | Patrón | Hallazgo | Evidencia | Estado |
| --- | --- | --- | --- | --- |
| HAL-040 | P7 | La pantalla muestra códigos de la documentación: «ALV — Alertas de vencimiento», «Consulta y gestión ESP-0013 a ESP-0016» y «Conteo RNF-0010:». | `AlertasView.xaml:17-18`, `:50`; ALV-01 | Confirmado (era AUD-PAN-030) |
| HAL-041 | P10 | Al Administrador, «Modificar» deshabilitado le muestra «Solo disponible para el Administrador.». | `AlertasViewModel.cs:67`; ALV-02-tooltip-admin-y-fechas-distintas | Confirmado (era AUD-PAN-032) |
| HAL-042 | P1, P2 | «Registrar alerta» sigue habilitado con una alerta seleccionada. Al pulsar «Modificar», «Registrar alerta» y «Eliminar alerta» siguen habilitados. | ALV-03-edicion-registrar-y-eliminar-activos | Confirmado (era AUD-PAN-024 y AUD-PAN-025) |
| HAL-043 | P6 | El filtro de lote solo ofrece los lotes no retirados del resultado. Nunca aparece HIST-001, aunque esté en la tabla. Después de filtrar por IBU-VENC-001 desaparece AMO-PROX-001, y el combo vuelve a mostrar «Todos los lotes» aunque la tabla sigue filtrada. En la ficha, el combo de lote de una alerta de un lote retirado queda en blanco. | `AlertasViewModel.cs:180-190`; ALV-02, ALV-04-filtro-lote-pierde-lotes | Confirmado (era AUD-PAN-029) |
| HAL-044 | P5 | Al mínimo con el aviso visible, los botones de la ficha se cortan y la tabla queda fuera. Al tamaño inicial, la tabla muestra una fila y media. | `AlertasView.xaml:5`; ALV-01, ALV-05-minimo-aviso-botones-y-tabla-fuera | Confirmado (era AUD-PAN-028) |
| AUD-PAN-033 | P10 | Registrar una alerta sobre un lote retirado da el mensaje de remesa obligatoria. | `AlertasServicio.cs:50-51` | Por confirmar |

### 4.9 DEV: Devoluciones a proveedores

| Código | Patrón | Hallazgo | Evidencia | Estado |
| --- | --- | --- | --- | --- |
| HAL-045 | P1 | Con ORD-2026-001 seleccionada, «Crear orden» registró una orden nueva con su proveedor, su motivo y sus líneas. | DEV-03-crear-con-seleccion | Confirmado |
| HAL-046 | P2 | El comentario y las líneas se pueden modificar antes de pulsar «Actualizar», y «Crear orden» y «Eliminar» siguen habilitados. | DEV-02-ficha-editable-sin-actualizar | Confirmado (era AUD-PAN-034; falta ver el aviso al cambiar el proveedor) |
| AUD-PAN-036 | P5 | Al mínimo con el aviso visible, la barra propia permite llegar a los botones. La rueda del ratón sobre las tarjetas no desplaza la pantalla; hay que usar la barra. | DEV-01-minimo-aviso-botones-alcanzables | Descartado: cumple |
| AUD-PAN-037 | P6 | El filtro de proveedor solo ofrece proveedores activos. | `DevolucionesViewModel.cs:280-291` | Por confirmar (requiere dar de baja un proveedor con órdenes) |

### 4.10 DOC: Comprobantes tributarios

| Código | Patrón | Hallazgo | Evidencia | Estado |
| --- | --- | --- | --- | --- |
| HAL-047 | P10 | Al actualizar un comprobante, el botón dice «Confirmar actualización»; DEC-046 fija «Guardar cambios». Mientras se edita, el bloque sigue titulado «Registrar comprobante». | `ConsultaComprobantesView.xaml:251`; DOC-01-confirmar-actualizacion-y-total-en-dolares | Confirmado (era AUD-PAN-041) |
| HAL-048 | P10 | Para la Técnica, el motivo de «Actualizar» y «Anular» es «Solo el Administrador puede actualizar o anular comprobantes tributarios.»; DEC-075 fija «Solo disponible para el Administrador.». | `MensajesComprobantes.cs:12`; DOC-02-tecnica-motivo-distinto | Confirmado (era AUD-PAN-041) |
| AUD-PAN-039 | P9 | Disposición apilada. | — | Pasa a HAL-054 |
| AUD-PAN-040 | P10 | Identificadores sobre controles que no corresponden. | `ConsultaComprobantesView.xaml:23`, `:111` | Por confirmar con UI Automation |

Al entrar, la tabla de comprobantes está vacía hasta pulsar «Consultar». El título de la pantalla («Documentación tributaria») no coincide con la opción del menú («Comprobantes tributarios»). Ninguno de los dos es un patrón de esta auditoría; se anotan para quien revise DOC.

### 4.11 VEN: Ventas

| Código | Patrón | Hallazgo | Evidencia | Estado |
| --- | --- | --- | --- | --- |
| HAL-049 | P5, P8 | Ya al tamaño inicial, la columna «Detalle de la venta» se corta por la derecha: la columna «Subtotal» de la tabla, el combo de método de pago y «Registrar venta». En la tabla de detalle se leen «Parac» y «PA» en vez del medicamento y el lote. | `VentaView.xaml`; VEN-01-inicial-detalle-cortado, VEN-02-detalle-columnas-cortadas | Confirmado (era AUD-PAN-042 y AUD-PAN-043) |
| AUD-PAN-044 | P10 | Identificadores en elementos sin par de automatización. | `VentaView.xaml:152`, `:175` | Por confirmar con UI Automation |

## 5. Comprobaciones que cumplen

- **Modales de baja.** Los textos de USR, PRV, INV, LOT, PAG, RES, ALV, DEV y DOC coinciden palabra por palabra con su ESP. Solo se compararon los mensajes de confirmación y de éxito de las operaciones.
- **Mensajes de éxito.** Los que se vieron en el recorrido usan el título del módulo y un texto en español: «Usuario registrado correctamente», «Método de pago registrado correctamente», «Restricción registrada correctamente» y «Orden de devolución registrada correctamente».
- **Permisos de la Técnica.**
  - El menú deshabilita USR, PRV y DEV con el motivo de DEC-075.
  - En INV y PAG los botones de escritura están deshabilitados con ese motivo.
  - Falla la ficha de INV, que es editable (HAL-031), y el motivo de DOC (HAL-048).
- **Filtros.** USR, PRV, INV, PAG, RES, DOC y DEV tienen la opción «Todos».
- **Menú al tamaño mínimo.** Las diez opciones y «Cerrar sesión» caben con el aviso visible.

## 6. Otras observaciones de la auditoría

1. **Numeración de OBS duplicada.** `.git/OBS_PENDIENTES.md` reserva OBS-017 a OBS-024 para los PR #196, #197 y #198. El registro 16 ya usa OBS-017 a OBS-028 con otro contenido. Al pasarlas al registro hay que renumerarlas desde el siguiente número libre en `main` en ese momento, porque otras revisiones pueden haber tomado ya OBS-029 en adelante.
2. **Capturas de la guía exploratoria.** INV-06 («permisos-tecnico») y PAG-02 («consulta-tecnico») muestran la sesión de `admin_prueba`. Las capturas de esta auditoría INV-03-tecnica-ficha-editable y PAG-04-tecnica-solo-lectura sí están tomadas con `tecnico_prueba`.

## 7. Lo que sigue sin verificar

| Código | Pantalla | Qué falta | Cómo comprobarlo |
| --- | --- | --- | --- |
| AUD-PAN-002, -003, -040, -044 | GEN, DOC, VEN | Si UI Automation ve los identificadores puestos en `StackPanel`, `Border`, `DockPanel` o `Run`, y el del botón «Ver alertas» | Con Accessibility Insights o `inspect.exe` sobre cada pantalla. No se pudo hacer con el control del escritorio, que solo ve la imagen |
| AUD-PAN-012, -037 | INV, DEV | Si un producto o una orden de un proveedor dado de baja se puede ver y filtrar | Dar de baja un proveedor con productos y con órdenes, y revisar la ficha de INV y el filtro de DEV. Implica cambiar datos que otras pruebas usan; se dejó para una base que se vaya a recrear después |
| AUD-PAN-014 (resto) | LOT | Si una remesa de un medicamento descontinuado muestra su medicamento | Descontinuar un medicamento con remesas en INV y abrir la remesa en LOT |
| AUD-PAN-033 | ALV | Mensaje al registrar una alerta sobre un lote retirado | Registrar una alerta eligiendo un lote retirado |
| AUD-PAN-010 | PRV | Calidad del código, sin efecto visible | No requiere la aplicación; se decide en la revisión de PRV |
| P5 de DOC | DOC | La pantalla al tamaño mínimo | Abrir Comprobantes a 1080x600 con el aviso visible |
| P10 de LOT | LOT | Permisos de la Técnica en Lotes | Entrar con `tecnico_prueba` y seleccionar una remesa |

## 8. Propuesta de issues

Los issues se agrupan por causa y no por pantalla (DEC-092): la mayoría de los patrones se repiten en varias pantallas con una sola causa, y corregirlos pantalla por pantalla repetiría el mismo arreglo. Se crean en el sprint S3. Cada issue cita en su tabla «Qué resuelve» los hallazgos que cubre y usa este informe como guía.

| Orden | Issue | Patrones | Hallazgos | Depende de |
| --- | --- | --- | --- | --- |
| 1 | Decidir la disposición, las tarjetas y tabla y la limpieza de la ficha (solo `DEC`) | P3, P4, P9; HAL-001 y HAL-015 | HAL-001, 002, 006, 008, 009, 015, 016, 021, 039, 052, 053, 054; OBS-004 | — |
| 2 | Proteger la ficha hasta «Actualizar» e impedir crear a partir del seleccionado | P1, P2 | HAL-004, 005, 013, 020, 026, 027, 028, 031, 033, 034, 036, 037, 042, 045, 046; P10 de LOT | — |
| 3 | Que todas las pantallas se puedan usar al tamaño inicial y al mínimo | P5 y textos cortados por espacio | HAL-007, 014, 017, 022, 023, 024, 029, 030, 035, 038, 044, 049; AUD-PAN-001; P5 de DOC | — |
| 4 | No mostrar identificadores internos, códigos de la documentación ni nombres de enum | P7 | HAL-010, 011, 018, 019, 032, 040, 050 | — |
| 5 | Unificar formatos, textos, motivos y combos | P8, P10 | HAL-003, 025, 041, 047, 048, 051, 055; AUD-PAN-002, 003, 010, 040, 044 | — |
| 6 | Que filtros y fichas incluyan los registros dados de baja, retirados o descontinuados | P6 | HAL-012, 043; AUD-PAN-012, 014, 033, 037 | — |

- **Orden.** El 2 y el 3 son los más graves y no esperan a ninguna decisión. El 1 se trabaja en paralelo, porque sus `DEC` condicionan cómo se aplican P3, P4 y P9.
- **Lo que depende de una `DEC`.** P3 (limpiar y cancelar), P4 (tarjetas y tabla) y P9 (disposición) no se corrigen hasta tener su `DEC`. El issue 1 abre después los issues que las aplican, por pantalla o por patrón. Mientras tanto, esos hallazgos quedan *En análisis* con el número del issue 1.
- **Dentro de cada issue.** Un commit por hallazgo, o por patrón cuando el arreglo es común, que cita su código.
- **Creación.** Los borradores y el script que los crea están en `.git/issues/`, fuera de git. El script ubica cada issue en el tablero y anota su número en la columna *Issue* del registro 15.
