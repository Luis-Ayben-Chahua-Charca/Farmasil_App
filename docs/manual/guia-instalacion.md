# Guía de instalación de FARMASIL

| Artefacto | Guía para instalar FARMASIL con datos de prueba en un equipo de la farmacia |
| --- | --- |
| Versión | 01.05 |
| Fecha | 29/12/2026 |
| Responsable | R1 (Leyni). Preparada por el Codificador alto. |

## Historial de versiones

| Versión | Fecha | Cambio |
| --- | --- | --- |
| 01.00 | 23/12/2026 | Primera versión (issue #306), escrita después de la primera visita con lo que entrega el #124. |
| 01.01 | 24/12/2026 | Issue #120: un equipo y una persona a la vez, los dos avisos de error nuevos y dónde está el registro de errores (DEC-145). |
| 01.02 | 24/12/2026 | Issue #306: actualizar desde la 0.9.1 obliga a recrear la base, con el síntoma si no se hace, y la prueba de la actualización a la 0.10.0. |
| 01.03 | 24/12/2026 | Issue #288: la aplicación y su acceso directo se llaman «Mi Reumed», y actualizar desde la 0.10.0 también pide recrear la base (DEC-147). |
| 01.04 | 25/12/2026 | Issue #336: el aviso de Configuración cuando la base es de la 0.10.0, y cuándo deja de valer recrear la base (DEC-148). |
| 01.05 | 29/12/2026 | Issue #338: la aplicación se llama «:RE umed» y su acceso directo «RE umed», con icono propio (DEC-150). |

## Para qué sirve

FARMASIL es para **un equipo y una persona a la vez** (RNF-0003). La aplicación no impide abrirla dos veces: antes de conectar un segundo FARMASIL a la misma base, desde otro equipo o desde otra sesión de Windows, hay que revisar OBS-057 y OBS-064.

La aplicación se ve con el nombre **:RE umed**. FARMASIL sigue siendo el nombre del paquete, de la base y de las carpetas (DEC-147, DEC-150). El acceso directo se llama **RE umed**, sin los dos puntos, porque Windows no los admite en el nombre de un archivo.

Es para quien instala, no para quien usa la aplicación. Cubre la instalación con **datos de prueba**. La base definitiva y la carga de los datos reales son del #129 y del #121.

El paquete trae su propio `LEEME.txt` con los mismos pasos en breve. Si los dos difieren, vale el `LEEME.txt` del paquete que se está instalando.

## 1. Qué llevar en el USB

| Qué | De dónde sale |
| --- | --- |
| La carpeta `FARMASIL-X.Y.Z`, ya descomprimida | `despliegue/armar_paquete.ps1` ([README](../../README.md)). Incluye la aplicación, los scripts de la base, `sqlcmd` y la plantilla de Excel. |
| `SQLEXPR_x64_ENU.exe` | Instalador completo de SQL Server 2025 Express, **en inglés**, de la página de Microsoft. El instalador en español se niega si Windows usa el formato regional de Perú o de México. |
| La entrevista y el recorrido | [`entrevista-duena.md`](../pruebas/entrevista-duena.md) y [`recorrido-segunda-visita.md`](../pruebas/recorrido-segunda-visita.md), para la visita del 30/12/2026 |

La instalación no necesita internet.

## 2. Antes de ir

1. Pide una foto de **Seguridad de Windows > Control de aplicaciones y navegador > Control inteligente de aplicaciones**. Si está activado, Windows no dejará abrir FARMASIL, porque todavía no está firmado (PEN-043). Apagarlo lo decide la dueña del equipo.
2. Confirma que tendrás una cuenta de Windows con permiso de administrador.
3. Pregunta qué cuentas de Windows usarán FARMASIL.

## 3. Instalar

Trabaja siempre desde el USB. No copies la carpeta al equipo, porque contiene el script que borra la base.

| Paso | Qué hacer | Qué debe pasar |
| --- | --- | --- |
| 3.1 | Doble clic en `1-Comprobar-equipo.cmd` y acepta el permiso de administrador. | Muestra Windows, procesador, memoria, disco libre y SQL Server, y termina con «El equipo sirve para instalar FARMASIL.». Avisa que falta SQL Server: es normal en este paso. |
| 3.2 | Abre `SQLEXPR_x64_ENU.exe`. Elige una instalación nueva, solo con **Database Engine Services**, la instancia **SQLEXPRESS** y la autenticación de Windows, con tu cuenta como administradora. | Termina sin errores. Suele tardar unos minutos; sin internet y con el control de aplicaciones en evaluación puede pasar de una hora. Si avanza, no lo canceles. |
| 3.3 | Doble clic en `2-Crear-base-de-prueba.cmd` y escribe `CREAR`. | Crea `DB_FARMASIL` con los datos de prueba. **Si ya había una base, la borra.** Solo se niega si tiene los datos reales. |
| 3.4 | En la misma ventana, escribe las cuentas de Windows que usarán FARMASIL. | Confirma cada cuenta. Solo reciben permiso para leer y escribir datos. |
| 3.5 | Doble clic en `3-Instalar-aplicacion.cmd` y acepta el permiso de administrador. | Muestra «Instalado», la versión y «La base de datos no se tocó.». Deja el acceso directo «RE umed», con su icono, en el escritorio y en el menú Inicio, y quita los anteriores, «FARMASIL» y «Mi Reumed». Si Windows sigue mostrando el icono anterior, cierra sesión en Windows y vuelve a entrar. |
| 3.6 | Abre «RE umed» e inicia sesión con `admin_prueba`. La contraseña de prueba está al inicio de `database\002_datos_prueba.sql`. | Se abre **Ventas**. |

## 4. Comprobación final

- [ ] FARMASIL abre desde **cada** cuenta de Windows que lo va a usar.
- [ ] Entran `admin_prueba` y `tecnico_prueba`, y el técnico ve deshabilitados los módulos que no le corresponden.
- [ ] Se registra una venta de prueba y aparece en **Ventas registradas**.
- [ ] Se exporta un PDF en **Reportes de ventas** y se abre.
- [ ] Después de reiniciar el equipo, FARMASIL vuelve a entrar.
- [ ] La versión de `C:\Program Files\FARMASIL\version.txt` está anotada.
- [ ] La dueña sabe que los datos son inventados, que lo registrado se borrará y que no debe usarlo para ventas reales.

## 5. Problemas frecuentes

| Qué se ve | Causa | Qué hacer |
| --- | --- | --- |
| El «Control inteligente de aplicaciones» está ACTIVADO y el paquete se detiene | Windows bloquea los programas sin firma digital | No lo apagues sin que lo decida la dueña: quita una protección y en algunos equipos no se puede volver a activar sin reinstalar Windows. Usa otro equipo. |
| El mismo control está en EVALUACIÓN | FARMASIL funciona, pero dejaría de abrir si Windows lo activa | Anótalo y avisa a la dueña. |
| «No se pudo iniciar sesión. Inténtelo nuevamente.» | Lo más probable es que esa cuenta de Windows no tenga acceso a la base o que SQL Server esté detenido | Ejecuta `Dar-acceso.cmd` desde la cuenta que instaló SQL Server y comprueba que el servicio **SQL Server (SQLEXPRESS)** esté iniciado. |
| Se inicia sesión, pero Ventas, Inventario, Devoluciones y Reabastecimiento dicen que no se pudo cargar o consultar | Se actualizó la aplicación y la base quedó con la estructura de la versión anterior | Con datos de prueba, repite los pasos 3.3 y 3.4 con el paquete nuevo (sección 6). |
| Configuración dice «Falta actualizar la base de datos…» y no deja elegir los colores | La base es de la 0.10.0 y no tiene la tabla de configuración. Lo demás funciona | Con datos de prueba, repite los pasos 3.3 y 3.4 con el paquete nuevo. |
| «Usuario o contraseña incorrectos.» | La cuenta de :RE umed, no la de Windows | Revisa el usuario y la contraseña. |
| «:RE umed no pudo iniciarse. Avise a la persona responsable del sistema.» | Falta o está dañado un archivo de la instalación, por ejemplo la configuración | Mira el registro de errores (abajo) y repite el paso 3.5. |
| «Ocurrió un error inesperado…» | Un error que ninguna pantalla esperaba. La aplicación sigue abierta; si se repite tres veces en un minuto, se cierra | Comprueba si la última operación quedó registrada y pide el registro de errores. |
| SQL Server rechaza el idioma o el formato regional | Es el instalador en español | Usa `SQLEXPR_x64_ENU.exe`. |
| Aviso de sectores de más de 4096 bytes | SQL Server no admite ese disco sin un ajuste | Sigue «Disco con sectores grandes» en `LEEME.txt` y reinicia. |
| «FARMASIL está abierto en este equipo» | Otra cuenta de Windows lo tiene abierto | Ciérralo en todas las cuentas y repite el paso. |

No uses `2-Crear-base-de-prueba.cmd` para arreglar un problema: borra todo lo registrado.

**Registro de errores.** Cada cuenta de Windows guarda el suyo en `%LOCALAPPDATA%\FARMASIL\registro`, un archivo por mes (`farmasil-AAAA-MM.log`), y se conservan los tres últimos. Cuando alguien informe un error, pide el archivo de ese mes y la hora aproximada. No lleva contraseñas ni la cadena de conexión, pero puede nombrar cuentas o proveedores: no se sube al repositorio ni se pega en un issue sin revisarlo.

## 6. Actualizar y desinstalar

- **Actualizar desde la 0.10.0 o una anterior, con datos de prueba:** la estructura de la base cambió. Cierra FARMASIL en todas las cuentas de Windows y, con el paquete nuevo, repite los pasos 3.3, 3.4 y 3.5, en ese orden. El paso 3.3 **borra todo lo registrado**. Con los datos reales ya cargados no sirve: el script se niega a borrar la base, y hará falta otra forma de actualizarla (DEC-148).
- **Actualizar entre versiones con la misma base:** cierra la aplicación y ejecuta `3-Instalar-aplicacion.cmd` del paquete nuevo. No toca la base. Si falla, queda la versión anterior. El `LEEME.txt` de cada paquete dice si la base cambió.
- **Desinstalar:** ejecuta `Desinstalar.cmd`. Quita la aplicación y sus accesos directos; conserva la base, SQL Server y los documentos.

## 7. Qué se ha probado

| Dónde | Resultado |
| --- | --- |
| Windows Sandbox, sin red ni herramientas de desarrollo (#124, 22/12/2026) | Instalación, uso con una cuenta estándar, actualización y desinstalación. SQL Server se instaló por comandos. |
| Laptop provisional de la farmacia, versión 0.9.1 (primera visita, #306, 22/12/2026) | Leyni siguió los tres pasos del paquete e instaló SQL Server Express sin fallos. La aplicación quedó en uso con datos de prueba. |
| Equipo de desarrollo, de la 0.9.1 a la 0.10.0 (#306, 24/12/2026) | La aplicación se reemplaza entera. Con la base de la 0.9.1 fallan cuatro módulos; recreada con el paquete, los trece abren sin errores con `admin_prueba`, y los siete permitidos con `tecnico_prueba`. Se usó una carpeta y una base de prueba, no la instalación con permiso de administrador. |

La guía se escribió después de la visita, así que no se siguió como documento. Falta probarla de principio a fin en el equipo definitivo (#129), que la farmacia todavía no tiene.
