# Auditoría de pantallas — FARMASIL

| Artefacto | Auditoría de pantallas |
| --- | --- |
| Versión | 01.00 |
| Fecha | 04/12/2026 |
| Responsable | AUT-0001 |
| Issue | #210 |

## Historial de versiones

| Versión | Fecha | Cambio |
| --- | --- | --- |
| 01.00 | 04/12/2026 | Issue #210: primera versión. Revisión estática de las diez pantallas del menú, de la ventana principal y del inicio. Se leen las capturas de la guía exploratoria (#188) y se registran de ellas HAL-015 a HAL-025. La fase con la aplicación queda pendiente (sección 7). |

## 1. Alcance y método

**Qué se audita.** Las pantallas fusionadas en `main` hasta el commit `8b578ae` (04/12/2026), que son las del menú: Ventas (VEN), Comprobantes tributarios (DOC), Inventario (INV), Lotes (LOT), Alertas de vencimiento (ALV), Métodos de pago (PAG), Restricciones de venta (RES), Usuarios (USR), Proveedores (PRV) y Devoluciones a proveedores (DEV). También la ventana principal, el inicio de sesión y la pantalla que se abre al entrar (GEN). Se registran en `RegistroDependencias.cs:33-42`. REP, REA y COT todavía no tienen pantalla y quedan fuera.

**Contra qué.** Cada pantalla se compara con cinco fuentes:

- las especificaciones (`catalogo/03-especificaciones.md`);
- el mockup aprobado `ART-MKP-<MOD>-0001` (DEC-054);
- la guía de nomenclatura (`diseno/06-guia-nomenclatura-mockups.md`, DEC-060 a DEC-062);
- la matriz de permisos (`diseno/07-matriz-permisos.md`, DEC-075);
- las decisiones del registro 11.

Se buscan los diez patrones de los hallazgos de Lotes (HAL-004 a HAL-014), numerados P1 a P10 en la sección 2.

**Fases.**

1. **Revisión estática (hecha).** Se leyeron el XAML, la VistaModelo y los mensajes de cada módulo.
   - `dotnet build FarmasilApp.slnx --configuration Release`: 0 advertencias y 0 errores.
   - `dotnet test --no-build`: 857 pruebas correctas de 857.
2. **Evidencia previa con la aplicación (leída).** Se usan las capturas que Leyni tomó para la guía exploratoria del #188, en `docs/pruebas/evidencias-pdf/`.
   - Las vistas de USR, PRV, INV y PAG no cambian desde el 16/11, 23/11, 22/11 y 24/11, y las capturas se tomaron después. Por eso muestran el código auditado.
   - Las capturas no registran el tamaño de la ventana, así que no sirven para el tamaño mínimo (1080x600).
3. **Recorrido con la aplicación (pendiente).** Requiere el servicio SQL, la base `DB_FARMASIL_PRUEBAS` y la confirmación de la configuración local. La sección 7 es la lista para hacerlo.

**Leyenda de la matriz.**

| Valor | Significado |
| --- | --- |
| Cumple | Visto en la aplicación o, si dice *(código)*, solo en el código |
| Falla | Confirmado con la aplicación: cita un `HAL` o una captura |
| Falla *(código)* | Visto solo en el código: **por confirmar**, con su código `AUD-PAN-NNN` de la sección 4 |
| No verificado | Depende del tamaño, del dibujo o de UI Automation: queda para la sección 7 |
| N/A | El patrón no aplica a la pantalla |

Lo que solo se vio en el código no se registra como `HAL` (DEC-081): queda aquí como *por confirmar* hasta que se vea en la aplicación.

## 2. Patrones

| Código | Patrón |
| --- | --- |
| P1 | Con un registro seleccionado se puede pulsar «Crear» y generar otro a partir de sus datos |
| P2 | La ficha es editable antes de pulsar «Actualizar»; «Crear» o la baja siguen activos durante la edición |
| P3 | No hay forma de limpiar la ficha ni de cancelar una edición |
| P4 | Tarjetas y tabla redundantes |
| P5 | Al tamaño mínimo (1080x600), con y sin aviso de vencimientos: contenido o botones inalcanzables, tablas de una o dos filas, columnas cortadas |
| P6 | Filtros sin vuelta a «Todos» o que excluyen registros que deberían poder buscarse |
| P7 | Identificadores internos o nombres de enum en pantalla |
| P8 | Textos cortados |
| P9 | Disposición frente al mockup aprobado |
| P10 | Identificadores según la guía, mensajes según la ESP, modal de baja y permisos de la Técnica con su motivo |

## 3. Matriz pantalla × patrón

| Pantalla | P1 | P2 | P3 | P4 | P5 | P6 | P7 | P8 | P9 | P10 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| GEN | N/A | N/A | N/A | N/A | Falla *(código)* AUD-PAN-001 | N/A | Cumple *(código)* | Falla HAL-014 | Falla HAL-025 | Falla *(código)* AUD-PAN-002, AUD-PAN-003 |
| USR | Falla *(código)* AUD-PAN-004 | Falla *(código)* AUD-PAN-005 | Falla *(código)* AUD-PAN-006 | Falla HAL-002 | Falla HAL-024 | Cumple *(código)* | Cumple *(código)* | Falla HAL-024 | Cumple *(código)* | Cumple *(código)* |
| PRV | Falla HAL-004 | Falla *(código)* AUD-PAN-007 | Falla *(código)* AUD-PAN-008 | Falla *(código)* AUD-PAN-009 | Falla HAL-017 | Cumple *(código)* | Falla HAL-018 | Cumple | Falla HAL-016 | Falla HAL-015, AUD-PAN-010 |
| INV | Falla HAL-004 | Falla HAL-020 | Falla OBS-004 | Falla *(código)* AUD-PAN-011 | Falla HAL-022 | Falla *(código)* AUD-PAN-012 | Falla HAL-019 | No verificado | Falla HAL-021 | Falla *(código)* AUD-PAN-013 |
| LOT | Falla HAL-004 | Falla HAL-005 | Falla HAL-006 | Falla HAL-009 | Falla HAL-007 | Falla HAL-012 | Falla HAL-010, HAL-011, AUD-PAN-014 | No verificado | Falla HAL-008 | No verificado |
| PAG | Cumple *(código)* | Falla *(código)* AUD-PAN-015 | Falla *(código)* AUD-PAN-016 | Falla *(código)* AUD-PAN-017 | Falla *(código)* AUD-PAN-018 | Cumple *(código)* | Cumple | Falla HAL-023 | Cumple | Cumple *(código)* |
| RES | Cumple *(código)* | Falla *(código)* AUD-PAN-019 | Falla *(código)* AUD-PAN-020 | Falla *(código)* AUD-PAN-021 | Falla *(código)* AUD-PAN-022 | Cumple *(código)* | No verificado | No verificado | Falla *(código)* AUD-PAN-023 | Cumple *(código)* |
| ALV | Falla *(código)* AUD-PAN-024 | Falla *(código)* AUD-PAN-025 | Falla *(código)* AUD-PAN-026 | Falla *(código)* AUD-PAN-027 | Falla *(código)* AUD-PAN-028 | Falla *(código)* AUD-PAN-029 | Falla *(código)* AUD-PAN-030 | No verificado | Falla *(código)* AUD-PAN-031 | Falla *(código)* AUD-PAN-032, AUD-PAN-033 |
| DEV | Cumple *(código)* | Falla *(código)* AUD-PAN-034 | Falla *(código)* AUD-PAN-035 | N/A (DEC-083) | Falla *(código)* AUD-PAN-036 | Falla *(código)* AUD-PAN-037 | No verificado | No verificado | Falla *(código)* AUD-PAN-038 | Cumple *(código)* |
| DOC | N/A | Cumple *(código)* | Cumple *(código)* (DEC-077) | N/A | No verificado | Cumple *(código)* | No verificado | No verificado | Falla *(código)* AUD-PAN-039 | Falla *(código)* AUD-PAN-040, AUD-PAN-041, OBS-016 |
| VEN | N/A | N/A | N/A | N/A | Falla *(código)* AUD-PAN-042 | No verificado | No verificado | Falla *(código)* AUD-PAN-043 | Cumple *(código)* | Falla *(código)* AUD-PAN-044 |

**Resumen.**

- **P5, tamaño mínimo.** Falla, confirmado o por confirmar, en todas las pantallas salvo DOC, que no se pudo estimar. La causa común es la ventana principal: el contenido no tiene barra de desplazamiento (AUD-PAN-001). USR, RES y VEN fijan `MinWidth="1000"`, más que el ancho disponible incluso con la ventana a su tamaño inicial de 1180.
- **P2 y P3.** Fallan en todos los módulos de mantenimiento. PAG y RES deshabilitan «Crear» y la baja durante la edición, pero aun así dejan la ficha editable antes de «Actualizar».
- **P1.** USR y ALV tienen el mismo defecto que HAL-004, por confirmar.

## 4. Hallazgos por pantalla

La columna «Estado» dice si el hallazgo está confirmado con la aplicación (con su `HAL` o su captura) o *por confirmar* (solo código).

### 4.1 GEN: ventana principal, inicio de sesión e inicio

| Código | Patrón | Hallazgo | Evidencia | Estado |
| --- | --- | --- | --- | --- |
| AUD-PAN-001 | P5 | El contenido (`ContentControl`) no tiene `ScrollViewer`, y el menú es un `StackPanel` sin desplazamiento. Al tamaño mínimo, el área útil es de unos 810x527 px, o unos 467 px de alto con el aviso de vencimientos. Lo que una vista no quepa se corta sin barra. El menú necesita unos 573 px para sus 10 opciones y «Cerrar sesión», así que esa opción puede quedar fuera con 600 px de alto. | `MainWindow.xaml:22-48`, `:71-73` | Por confirmar |
| AUD-PAN-002 | P10 | El botón «Ver alertas» del aviso de vencimientos no tiene `AutomationId`, y la guía no le asigna uno. Es el mismo caso que los botones del menú (PEN-037). | `MainWindow.xaml:63` | Por confirmar |
| AUD-PAN-003 | P10 | `USR-FRM-INICIO-SESION` está puesto sobre un `StackPanel`, y en WPF un `StackPanel` no expone par de automatización. Probablemente UI Automation no ve el identificador (el comentario del XAML de PAG dice lo mismo). | `InicioSesionView.xaml` | Por confirmar con UI Automation |
| HAL-014 | P8 | El texto de la sesión se corta en el menú: «admin_prueba · Administrad». | Ya registrado; se ve también en COM-02, USR-01, PRV-03 y PAG-01 | Confirmado |
| HAL-025 | P9 | Al iniciar sesión se abre la pantalla de demostración de PDF («FARMASIL: ejemplo de integración PDFsharp + MigraDoc 6.2.4», con «Generar PDF de ejemplo»), no una pantalla del producto. | `MainViewModel.cs:142`, `InicioView.xaml`, `InicioViewModel.cs:25`; captura COM-02 | Confirmado |

### 4.2 USR: Usuarios

Coincide con el mockup en tres columnas. El filtro de rol tiene «Todos», y el modal de baja y los mensajes coinciden con la ESP.

| Código | Patrón | Hallazgo | Evidencia | Estado |
| --- | --- | --- | --- | --- |
| AUD-PAN-004 | P1 | `CrearCommand` no tiene condición de ejecución: con una cuenta seleccionada, «Crear» crea otra con los datos de la ficha si se cambia el nombre. | `UsuariosViewModel.cs:52` | Por confirmar |
| AUD-PAN-005 | P2 | Los campos de la ficha no se deshabilitan fuera de la edición, y «Eliminar» sigue habilitado mientras se edita. | `UsuariosViewModel.cs:55`; `UsuariosView.xaml` (sin `IsEnabled` en los campos) | Por confirmar |
| AUD-PAN-006 | P3 | No hay forma de vaciar la ficha ni de cancelar la edición. | `UsuariosView.xaml` | Por confirmar |
| HAL-002 | P4 | Tarjetas y tabla redundantes. | Ya registrado | Confirmado |
| HAL-024 | P5, P8 | La tabla de usuarios se corta por la derecha: la tercera columna queda fuera de la ventana. La vista fija `MinWidth="1000"`, y el ancho útil es de unos 910 px con la ventana a 1180 y de unos 810 px al mínimo. | `UsuariosView.xaml:10`; captura USR-01 | Confirmado |

### 4.3 PRV: Proveedores

| Código | Patrón | Hallazgo | Evidencia | Estado |
| --- | --- | --- | --- | --- |
| HAL-004 | P1 | Se puede crear a partir del seleccionado. | Ya registrado (PRV-02 y PRV-03) | Confirmado |
| AUD-PAN-007 | P2 | La ficha es editable antes de «Actualizar proveedor», y «Dar de baja» sigue habilitado durante la edición. | `ProveedoresViewModel.cs:74-78` | Por confirmar |
| AUD-PAN-008 | P3 | No hay forma de vaciar la ficha ni de cancelar la edición. | `ProveedoresView.xaml` | Por confirmar |
| AUD-PAN-009 | P4 | Tarjetas y tabla muestran los mismos datos (como HAL-002 y HAL-009). | `ProveedoresView.xaml:91-178` | Por confirmar |
| HAL-015 | P10 | Cada tarjeta lleva un botón «Seleccionar» con `PRV-BTN-SELECCIONAR-PROVEEDOR`. Ese identificador no está en el inventario de PRV de la guía, y el mockup no tiene ese botón: la tarjeta es la que se selecciona («Seleccionarla equivale a seleccionar su fila»). Además, `PRV-CRD-PROVEEDOR` está en un `Border`, sin par de automatización. | `ProveedoresView.xaml:103`, `:128`; guía, filas de PRV-PNL y PRV-CRD; ART-MKP-PRV-0001; captura PRV-03 | Confirmado |
| HAL-016 | P9 | La pantalla apila filtros, tarjetas, tabla y ficha en vertical. El mockup tiene tres columnas: tarjetas con borde de color según el estado, ficha, y tabla con los botones. | ART-MKP-PRV-0001; captura PRV-03 | Confirmado |
| HAL-017 | P5 | Entre las tarjetas (`MaxHeight` 190) y la ficha, a la tabla le queda espacio para una sola fila, aun con la ventana mayor que el mínimo. | `ProveedoresView.xaml:147`; captura PRV-03 | Confirmado |
| HAL-018 | P7 | La ficha muestra «ID:» con el identificador interno del proveedor («Nuevo» cuando está vacía). DEC-063 decide no mostrar `id_proveedor` en PRV. | `ProveedoresView.xaml:222-228`; captura PRV-03 | Confirmado |
| AUD-PAN-010 | P10 | El texto de acceso denegado está escrito en la VistaModelo en vez de en la clase de mensajes del módulo. | `ProveedoresViewModel.cs:419` | Por confirmar (calidad) |

### 4.4 INV: Inventario

| Código | Patrón | Hallazgo | Evidencia | Estado |
| --- | --- | --- | --- | --- |
| HAL-004 | P1 | Se puede crear a partir del seleccionado. | Ya registrado | Confirmado |
| HAL-020 | P2 | Con un producto seleccionado, la ficha es editable antes de pulsar «Actualizar producto»: en la captura el combo de proveedor está desplegado sin estar en edición, con «Crear producto» y «Dar de baja» habilitados. | `InventarioView.xaml` (campos sin `IsEnabled` de edición); captura INV-06 | Confirmado |
| OBS-004 | P3 | No hay botón «Nuevo». | Ya registrado | — |
| AUD-PAN-011 | P4 | Tarjetas y tabla repiten nombre, acción terapéutica, precio, estado y stock. | `InventarioView.xaml` | Por confirmar |
| HAL-022 | P5 | La tabla muestra una o dos filas entre las tarjetas y la ficha. La vista fija `MinHeight="600"`, por encima de los unos 527 px útiles al mínimo, así que ahí la ficha y sus botones quedan además fuera de la ventana. | `InventarioView.xaml:6`; capturas INV-01 e INV-06 | Confirmado (lo del tamaño mínimo, por confirmar) |
| AUD-PAN-012 | P6 | El combo de proveedor de la ficha solo ofrece proveedores activos. Un producto de un proveedor dado de baja muestra el proveedor en blanco. | `InventarioViewModel.cs:472-474` | Por confirmar |
| HAL-019 | P7 | Tarjetas («ID: 3»), tabla (columna «ID») y ficha («ID: 6») muestran el identificador interno. DEC-048 pide el código con formato (`PROD-00842` en el mockup). | `InventarioView.xaml:148-149`, `:196-198`, `:270-271`; capturas INV-01 e INV-06 | Confirmado |
| HAL-021 | P9 | La pantalla apila filtros, tarjetas, tabla y ficha. El mockup tiene tres columnas. | ART-MKP-INV-0001; capturas INV-01 e INV-06 | Confirmado |
| AUD-PAN-013 | P10 | `INV-CRD-PRODUCTO` está en un `Border`, sin par de automatización. Para la Técnica, los campos de la ficha siguen editables aunque no pueda guardar. | `InventarioView.xaml` | Por confirmar |

### 4.5 LOT: Lotes

HAL-004 a HAL-013 ya cubren P1 a P7 y P9. Se agrega:

| Código | Patrón | Hallazgo | Evidencia | Estado |
| --- | --- | --- | --- | --- |
| AUD-PAN-014 | P7 | Además del estado y del proveedor (HAL-010, HAL-011), la tabla tiene una columna «ID» y la ficha un encabezado «ID:» con `IdLote`, el identificador interno. La misma lista `MedicamentosDisponibles` del filtro (HAL-012) alimenta la ficha, así que una remesa de un medicamento descontinuado muestra el medicamento en blanco. | `LotesView.xaml:182-184`; `LotesViewModel.cs:240` | Por confirmar |

La vista fija `MinHeight="500"`, más que los unos 467 px que quedan con el aviso visible, lo que agrava HAL-007.

### 4.6 PAG: Métodos de pago

Coincide con el mockup. Durante la edición, «Crear» y «Eliminar» se deshabilitan. «Crear» sigue habilitado con un registro seleccionado, pero el servicio rechaza el nombre repetido y el registro solo tiene nombre y estado, así que no hay registro derivado posible (P1 cumple).

| Código | Patrón | Hallazgo | Evidencia | Estado |
| --- | --- | --- | --- | --- |
| AUD-PAN-015 | P2 | Los campos solo dependen de `EsAdministrador`: la ficha es editable antes de pulsar «Modificar». | `MetodosPagoView.xaml:146`, `:153` | Por confirmar |
| AUD-PAN-016 | P3 | No hay forma de vaciar la ficha ni de cancelar la edición. | `MetodosPagoView.xaml` | Por confirmar |
| AUD-PAN-017 | P4 | Tarjetas y tabla muestran nombre y estado. | `MetodosPagoView.xaml` | Por confirmar |
| AUD-PAN-018 | P5 | Los cuatro botones apilados bajo la tabla le dejan unos 126 px, o unos 62 px con el aviso visible: una o dos filas. | `MetodosPagoView.xaml:184-213` | Por confirmar |
| HAL-023 | P8 | Las tarjetas se muestran en una franja horizontal con barra de desplazamiento, y la segunda («Yape») queda cortada: de ella solo se leen las iniciales. | Capturas PAG-01 y PAG-02 | Confirmado |

### 4.7 RES: Restricciones de venta

Coincide con el mockup en tres columnas. «Crear» y la baja se deshabilitan durante la edición (`RestriccionesViewModel.cs:310`, `:318-319`).

| Código | Patrón | Hallazgo | Evidencia | Estado |
| --- | --- | --- | --- | --- |
| AUD-PAN-019 | P2 | La ficha es editable antes de pulsar «Actualizar». | `RestriccionesView.xaml` (campos sin `IsEnabled` de edición) | Por confirmar |
| AUD-PAN-020 | P3 | No hay forma de vaciar la ficha ni de cancelar la edición. | `RestriccionesViewModel.cs:238-247` | Por confirmar |
| AUD-PAN-021 | P4 | Tarjetas y tabla redundantes. | `RestriccionesView.xaml` | Por confirmar |
| AUD-PAN-022 | P5 | La vista fija `MinWidth="1000"`, más que el ancho útil incluso al tamaño inicial: la columna derecha (tabla y botones) se corta. | `RestriccionesView.xaml:5` | Por confirmar |
| AUD-PAN-023 | P9 | Las tarjetas no tienen el color por tipo del mockup. | ART-MKP-RES-0001 | Por confirmar |

### 4.8 ALV: Alertas de vencimiento

| Código | Patrón | Hallazgo | Evidencia | Estado |
| --- | --- | --- | --- | --- |
| AUD-PAN-024 | P1 | «Crear» sigue habilitado con una alerta seleccionada y durante la edición. | `AlertasViewModel.cs:42`, `:65` | Por confirmar |
| AUD-PAN-025 | P2 | La ficha es editable antes de «Modificar», y «Eliminar» sigue habilitado durante la edición. | `AlertasViewModel.cs:45`, `:65` | Por confirmar |
| AUD-PAN-026 | P3 | No hay forma de vaciar la ficha ni de cancelar la edición. | `AlertasView.xaml` | Por confirmar |
| AUD-PAN-027 | P4 | Tarjetas y tabla redundantes. | `AlertasView.xaml` | Por confirmar |
| AUD-PAN-028 | P5 | La vista fija `MinHeight="620"`, más que los unos 527 px útiles al mínimo. | `AlertasView.xaml:5` | Por confirmar |
| AUD-PAN-029 | P6 | El filtro de lote se reconstruye con los lotes del resultado actual: después de filtrar, los demás lotes desaparecen del combo. | `AlertasViewModel.cs:180-190` | Por confirmar |
| AUD-PAN-030 | P7 | La pantalla muestra códigos internos de la documentación: «ALV — Alertas de vencimiento», «Consulta y gestión ESP-0013 a ESP-0016» y la etiqueta «Conteo RNF-0010:». | `AlertasView.xaml:17-18`, `:50` | Por confirmar |
| AUD-PAN-031 | P9 | La pantalla apila los bloques en vertical. El mockup tiene tres columnas, con tarjetas de color. | ART-MKP-ALV-0001 | Por confirmar |
| AUD-PAN-032 | P10 | Los tooltips de «Modificar» y «Eliminar» dicen siempre «Solo disponible para el Administrador.», también al Administrador. DEC-075 lo pide solo cuando el rol no puede actuar. | `AlertasViewModel.cs:67`; `AlertasView.xaml:115-123` | Por confirmar |
| AUD-PAN-033 | P10 | Registrar una alerta sobre un lote retirado se rechaza con el mensaje de remesa obligatoria, que no explica la causa. | `AlertasServicio.cs:50-51` | Por confirmar |

### 4.9 DEV: Devoluciones a proveedores

Solo tarjetas, por DEC-083. La vista tiene `ScrollViewer` propio. «Crear» se deshabilita durante la edición (`DevolucionesViewModel.cs:63`).

| Código | Patrón | Hallazgo | Evidencia | Estado |
| --- | --- | --- | --- | --- |
| AUD-PAN-034 | P2 | Motivo, comentario y líneas son editables antes de «Actualizar», y «Eliminar» sigue habilitado durante la edición. Cambiar el proveedor vacía las líneas sin avisar. | `DevolucionesViewModel.cs:70-72`, `:194-199` | Por confirmar |
| AUD-PAN-035 | P3 | La ficha nueva se prepara en `PrepararNuevaAsync`, pero no hay botón que lo llame ni forma de cancelar una edición. | `DevolucionesViewModel.cs` | Por confirmar |
| AUD-PAN-036 | P5 | La vista fija `MinHeight="500"`, más que los unos 467 px que quedan con el aviso visible: el `ScrollViewer` propio no ayuda porque el corte ocurre fuera de él. | `DevolucionesView.xaml` | Por confirmar |
| AUD-PAN-037 | P6 | El filtro de proveedor solo ofrece proveedores activos: las órdenes de un proveedor dado de baja no se pueden filtrar. | `DevolucionesViewModel.cs:280-291` | Por confirmar |
| AUD-PAN-038 | P9 | La pantalla apila los bloques. El mockup tiene tres columnas. | ART-MKP-DEV-0001 | Por confirmar |

### 4.10 DOC: Comprobantes tributarios

DEC-077 retiró la cancelación de la actualización, así que P3 cumple por decisión. OBS-013 a OBS-016 ya cubren la ejecución síncrona, los mensajes en etiqueta, el texto de acceso denegado y los identificadores sin guía.

| Código | Patrón | Hallazgo | Evidencia | Estado |
| --- | --- | --- | --- | --- |
| AUD-PAN-039 | P9 | La pantalla apila registro, consulta y detalle. El mockup tiene tres columnas con tarjetas de venta seleccionables; la pantalla elige la venta pendiente en un combo. | ART-MKP-DOC-0001; `ConsultaComprobantesView.xaml` | Por confirmar |
| AUD-PAN-040 | P10 | Hay identificadores sobre controles que no corresponden: `DOC-PNL-VENTAS` está en todo el bloque de registro y `DOC-CRD-VENTA` en el detalle. Falta `DOC-BTN-SELECCIONAR-VENTA`, y `DOC-FEC-FECHA-EMISION` es un `TextBox`. | `ConsultaComprobantesView.xaml:23`, `:111` | Por confirmar |
| AUD-PAN-041 | P10 | El botón de confirmación dice «Confirmar actualización»; DEC-046 fija «Guardar cambios». El motivo para la Técnica dice «Solo el Administrador puede actualizar o anular comprobantes tributarios.»; DEC-075 fija «Solo disponible para el Administrador.». El total usa `StringFormat=C2`, cuyo símbolo depende de la cultura del equipo. | `ConsultaComprobantesView.xaml:251`; `MensajesComprobantes.cs:12` | Por confirmar |

### 4.11 VEN: Ventas

Coincide con el mockup en tres columnas. El registro de la venta todavía no está conectado (#99): `CrearVentaCommand` siempre está deshabilitado, así que P1 a P3 no aplican.

| Código | Patrón | Hallazgo | Evidencia | Estado |
| --- | --- | --- | --- | --- |
| AUD-PAN-042 | P5 | La vista fija `MinWidth="1000"`, más que el ancho útil: la columna de detalle se corta. | `VentaView.xaml` | Por confirmar |
| AUD-PAN-043 | P8 | Las columnas de la tabla de detalle suman 270 px fijos dentro de una columna de unos 306 px: los textos largos se cortan. | `VentaView.xaml` | Por confirmar |
| AUD-PAN-044 | P10 | Hay identificadores en elementos sin par de automatización: `VEN-LBL-MONTO-TOTAL` y `VEN-LBL-FECHA-VENTA` en `Run`, `VEN-CRD-PRODUCTO` en `Border`, `VEN-PNL-DETALLE-MEDICAMENTO` en `StackPanel` y `VEN-PNL-DETALLE-VENTA` en `DockPanel`. | `VentaView.xaml:152`, `:175` | Por confirmar con UI Automation |

## 5. Comprobaciones que cumplen

- Los textos de los modales de baja de USR, PRV, INV, LOT, PAG, RES, ALV, DEV y DOC coinciden palabra por palabra con su ESP. Todos usan el modal común (`ConfirmacionDialog`, con el título de ART-MKP-CONFIRM-0001), salvo DOC, que tiene su modal de anulación propio («No» / «Sí, anular»). Solo se compararon los mensajes de confirmación y de éxito de las operaciones, no todos los mensajes de error.
- USR, PRV, DEV, REP, REA y COT son exclusivos del Administrador. El menú deshabilita USR, PRV y DEV para la Técnica con el motivo de DEC-075 (`RegistroDependencias.cs:40-42`). En los demás módulos las acciones de escritura se deshabilitan para la Técnica, salvo las que la matriz le concede.
- Los filtros de USR, PRV, INV, PAG, RES y DOC tienen la opción «Todos».

## 6. Otras observaciones de la auditoría

1. **Numeración de OBS duplicada.** `.git/OBS_PENDIENTES.md` reserva OBS-017 a OBS-024 para los PR #196, #197 y #198. El registro 16 ya usa OBS-017 a OBS-028 con otro contenido (PR #199 a #206). Al pasarlas al registro hay que renumerarlas desde OBS-029. Esta auditoría no las toca.
2. **Capturas de la guía exploratoria.** INV-06 («permisos-tecnico») y PAG-02 («consulta-tecnico») muestran la sesión de `admin_prueba`, no la de `tecnico_prueba`, así que no prueban los permisos de la Técnica. Conviene repetirlas (sección 7).

## 7. Verificación pendiente con la aplicación

Lo marcado *por confirmar* o *No verificado* en la matriz requiere la aplicación. Para cada pantalla:

- **Condiciones:** `DB_FARMASIL_PRUEBAS` recién creada.
- **Ventana:** primero a 1180x720 y después al mínimo de 1080x600.
- **Aviso:** sin el aviso de vencimientos y con él.
- **Cuenta:** `admin_prueba` para todo; además `tecnico_prueba` para permisos (P10).

Las capturas se guardan en `docs/pruebas/evidencias-pdf/auditoria/` con el nombre `MOD-NN-descripcion.png`.

| Pantalla | Cuenta | Pasos | Esperado | Qué observar | Captura |
| --- | --- | --- | --- | --- | --- |
| GEN | admin_prueba | Iniciar sesión con la ventana al mínimo (1080x600) y con el aviso visible | Las 10 opciones y «Cerrar sesión» visibles | Si «Cerrar sesión» queda fuera (AUD-PAN-001) | GEN-01-menu-minimo.png |
| GEN | — | Con un inspector de UI Automation (Accessibility Insights o `inspect.exe`), buscar `USR-FRM-INICIO-SESION` y el botón «Ver alertas» | Ambos con su identificador | Si el formulario aparece en el árbol (AUD-PAN-002, AUD-PAN-003) | GEN-02-uia-inicio.png |
| USR | admin_prueba | Seleccionar `tecnico_prueba`, cambiar el nombre a `tecnico_copia` sin pulsar «Actualizar» y pulsar «Crear» | «Crear» deshabilitado con una cuenta seleccionada | Si se crea la cuenta (AUD-PAN-004). Si se crea, darla de baja al terminar | USR-01-crear-con-seleccion.png |
| USR | admin_prueba | Seleccionar una cuenta, escribir en la ficha sin pulsar «Actualizar»; luego pulsar «Actualizar» | Ficha en solo lectura hasta «Actualizar»; en edición, «Eliminar» deshabilitado | Campos editables y estado de «Eliminar» (AUD-PAN-005) | USR-02-ficha-editable.png |
| USR | admin_prueba | Al mínimo, abrir Usuarios | Tabla completa visible | Columnas cortadas (HAL-024) | USR-03-minimo.png |
| PRV | admin_prueba | Seleccionar un proveedor, escribir en la ficha sin pulsar «Actualizar»; pulsar «Actualizar proveedor» | Ficha en solo lectura hasta «Actualizar»; en edición, «Dar de baja» deshabilitado | AUD-PAN-007 | PRV-01-ficha-editable.png |
| PRV | admin_prueba | Al mínimo, con y sin aviso, abrir Proveedores | Tabla, ficha y botones alcanzables | Filas visibles de la tabla y botones cortados (HAL-017) | PRV-02-minimo.png |
| INV | admin_prueba | Al mínimo, abrir Inventario | Ficha y botones visibles | Si la ficha queda fuera (HAL-022) | INV-01-minimo.png |
| INV | admin_prueba | Dar de baja un proveedor que tenga productos; abrir uno de esos productos en Inventario | Ficha con el proveedor del producto | Combo de proveedor en blanco (AUD-PAN-012). Reactivar el proveedor al terminar | INV-02-proveedor-inactivo.png |
| INV | tecnico_prueba | Abrir Inventario y seleccionar un producto | Ficha en solo lectura y botones de escritura deshabilitados con su motivo | Campos editables (AUD-PAN-013) | INV-03-tecnico.png |
| LOT | admin_prueba | Seleccionar una remesa de un medicamento descontinuado (si no hay, descontinuar uno en Inventario) | Ficha con su medicamento | Medicamento en blanco, columna «ID» (AUD-PAN-014) | LOT-01-descontinuado.png |
| PAG | admin_prueba | Seleccionar un método y escribir en el nombre sin pulsar «Modificar» | Ficha en solo lectura hasta «Modificar» | AUD-PAN-015 | PAG-01-ficha-editable.png |
| PAG | admin_prueba | Al mínimo, con el aviso visible | Tabla con al menos tres filas | Filas visibles (AUD-PAN-018) | PAG-02-minimo-aviso.png |
| RES | admin_prueba | Abrir Restricciones a 1180x720 y al mínimo | Las tres columnas completas | Corte de la columna derecha (AUD-PAN-022) y color de las tarjetas (AUD-PAN-023) | RES-01-ancho.png |
| RES | admin_prueba | Seleccionar una restricción y escribir sin pulsar «Actualizar» | Ficha en solo lectura | AUD-PAN-019 | RES-02-ficha-editable.png |
| ALV | admin_prueba | Abrir Alertas | Sin códigos ESP o RNF en pantalla | Encabezado y «Conteo RNF-0010» (AUD-PAN-030) | ALV-01-encabezado.png |
| ALV | admin_prueba | Seleccionar una alerta; pulsar «Crear» sin cambiar nada; luego pulsar «Modificar» y comprobar «Crear» y «Eliminar» | «Crear» deshabilitado con selección y en edición | AUD-PAN-024, AUD-PAN-025 | ALV-02-crear-con-seleccion.png |
| ALV | admin_prueba | Pasar el ratón sobre «Modificar» y «Eliminar» | Sin tooltip de motivo para el Administrador | AUD-PAN-032 | ALV-03-tooltip-admin.png |
| ALV | admin_prueba | Filtrar por un lote y volver a abrir el combo de lote | Siguen todos los lotes | AUD-PAN-029 | ALV-04-filtro-lote.png |
| ALV | admin_prueba | Al mínimo, abrir Alertas | Todo alcanzable | AUD-PAN-028 | ALV-05-minimo.png |
| DEV | admin_prueba | Seleccionar una orden pendiente, cambiar motivo y líneas sin pulsar «Actualizar»; cambiar el proveedor | Solo lectura hasta «Actualizar»; aviso antes de vaciar líneas | AUD-PAN-034 | DEV-01-ficha-editable.png |
| DEV | admin_prueba | Al mínimo con el aviso visible | Botones alcanzables | AUD-PAN-036 | DEV-02-minimo-aviso.png |
| DOC | admin_prueba | Abrir Comprobantes, seleccionar uno y pulsar «Actualizar» | Botón «Guardar cambios» | Texto del botón (AUD-PAN-041) y disposición (AUD-PAN-039) | DOC-01-actualizar.png |
| DOC | tecnico_prueba | Pasar el ratón sobre «Actualizar» y «Anular» | Motivo «Solo disponible para el Administrador.» | AUD-PAN-041 | DOC-02-tecnico.png |
| DOC | admin_prueba | Al mínimo con el aviso visible | Todo alcanzable | P5 | DOC-03-minimo.png |
| VEN | admin_prueba | Abrir Ventas a 1180x720 y al mínimo; añadir un producto de nombre largo | Detalle completo sin cortes | AUD-PAN-042, AUD-PAN-043 | VEN-01-detalle.png |
| VEN | — | Con un inspector de UI Automation, buscar `VEN-LBL-MONTO-TOTAL`, `VEN-CRD-PRODUCTO` y `VEN-PNL-DETALLE-VENTA` | Los tres encontrados | AUD-PAN-044 | VEN-02-uia.png |
| INV, PAG | tecnico_prueba | Repetir las capturas INV-06 y PAG-02 de la guía exploratoria con la cuenta de la Técnica | Botones de escritura deshabilitados con su motivo | Sección 6, punto 2 | INV-04-tecnico.png, PAG-03-tecnico.png |

Cuando se tengan los resultados:

- lo confirmado pasa a `seguimiento/15-hallazgos-de-uso.md` como `HAL`;
- lo descartado se marca «Cumple» en la matriz;
- el documento sube de versión.

## 8. Propuesta de issues

Los borradores están en `.git/issues/`, agrupados por módulo, y se listan en `.git/ISSUES_PENDIENTES.md`. No se crean en GitHub hasta que la dueña lo pida.
