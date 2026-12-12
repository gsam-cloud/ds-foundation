# Changelog - DS.Foundation.Automation

Versionado: la rama de git fija la versión mayor y menor (la rama `v8.5.0` publica `8.5.x`). Cada cambio, sea una corrección o funcionalidad nueva compatible, sube el último número. Los cambios incompatibles se publican en una rama nueva.

## 8.5.0 - 2026-12-12

### Cambiado

- La versión sube a 8.5.0 (línea `v8.5.0`). Sin cambios de código ni de API pública respecto de 8.4.4.

## 8.4.4 - 2026-11-15

### Cambiado

- La versión sube a 8.4.4 para alinearse con el resto de los paquetes `DS.Foundation.*`. Sin cambios de código ni de API pública.

## 8.4.0 - 2026-10-19

### Cambiado

- La versión sube a 8.4.0 para alinearse con el resto de los paquetes `DS.Foundation.*`. Sin cambios de código ni de API pública.

### Documentación

- El paquete incluye la documentación XML (`lib/netstandard2.0/DS.Foundation.Automation.xml`), este `CHANGELOG.md`, `PublicAPI.Shipped.txt` con la API pública y un `README.md` reorganizado.
- Los metadatos del paquete ya no incluyen la URL ni el commit del repositorio de origen.
- La versión 8.3.2 no se publicó: su contenido está incluido en esta versión.

## 8.3.1 - 2026-05-31

- Mantenimiento: alineación de versiones con la familia 8.3.

## 8.2.0 - 2026-01-19

- Primera versión: contratos para disparar tareas de automatización (`TaskExecutionTriggerContract`) y reportar su resultado (`TaskExecutionResultContract`).
