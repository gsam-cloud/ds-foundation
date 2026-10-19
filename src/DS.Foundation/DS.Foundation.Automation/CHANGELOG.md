# Changelog - DS.Foundation.Automation

Versionado según [SemVer](https://semver.org/lang/es/): mayor = cambios incompatibles, menor = funcionalidad nueva compatible, parche = correcciones y documentación.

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
