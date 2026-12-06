## Issue

Closes #

<!-- Usa `Closes #N` si el PR termina el issue. Si solo es un avance parcial, cambia la línea a `Refs #N`: enlaza el issue sin cerrarlo. -->

## Qué cambia

<!-- Una o dos líneas: operación o pieza implementada y especificación que cumple (ESP-XXXX). -->

## Cómo se probó

<!-- Pruebas del plan 09 automatizadas (T-XXX) y prueba manual realizada. -->

## Checklist

- [ ] La rama sale de `main` actualizado y tiene el formato `<tipo>/<issue>-<descripcion>`.
- [ ] Cumple la especificación, incluidos mensajes y validaciones.
- [ ] Los controles usan los nombres de la guía de nomenclatura.
- [ ] Sin lógica en el code-behind; consultas SQL parametrizadas.
- [ ] Si cambia el esquema: `database/001_esquema.sql` y el diccionario de datos van en este mismo PR.
- [ ] La CI está en verde.
