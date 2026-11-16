# DS.Foundation.Licensing

Licenciamiento de aplicaciones instaladas en equipos del cliente (on-premise):

- Obtiene un identificador de 4 caracteres para el equipo a partir de su hardware.
- Genera claves de activación `XXXX-XXXX-XXXX` que combinan ese identificador, la aplicación y una fecha de vencimiento.
- Valida esas claves.

- Target framework: `netstandard2.0`. **Solo funciona en Windows** (usa `kernel32` para leer el CPUID y WMI vía `System.Management`).
- Dependencias: `System.Management`.

## Instalación

```xml
<PackageReference Include="DS.Foundation.Licensing" Version="9.0.0" />
```

## Registro

No registra servicios en DI. Las aplicaciones activables se registran en un registro estático al construir `AplicacionActivable`.

```csharp
using DS.Foundation.Licensing;

// Una sola vez por proceso y por id (por ejemplo, en un campo static readonly).
public static readonly AplicacionActivable MiApp = new AplicacionActivable(7, "Mi Aplicación");
```

## Configuración

No usa archivos de configuración.

| Dato | Tipo | Regla |
|---|---|---|
| id de `AplicacionActivable` | `byte` | Único por proceso; el mismo id en el emisor y en el cliente |
| `fechaDeVencimiento` | `DateTime` | Se codifica como días desde 2010-01-01; la clave vence al final de ese día (hora local) |

## Uso

### En el equipo del cliente: obtener el identificador

```csharp
UnidadAnfitriona equipo = UnidadAnfitrionaFactory.Create();
if (!equipo.Valido) { /* no se pudo identificar el hardware */ }
string identificador = equipo.Identificador; // 4 caracteres, se envía al emisor de licencias
```

### En el emisor: generar la clave

```csharp
ClaveDeActivacion clave = ClaveDeActivacion.Generar(identificador, MiApp, new DateTime(2027, 12, 31));
string texto = clave.ToString(); // "XXXX-XXXX-XXXX"
```

### En el equipo del cliente: validar

```csharp
var clave = new ClaveDeActivacion(textoIngresado);
var gestor = new GestorDeLicenciamiento(equipo.Identificador, MiApp, clave);

switch (gestor.EstadoDelLicenciamiento)
{
    case EstadoDelLicenciamiento.Activo: /* gestor.DiasLicenciados días restantes */ break;
    case EstadoDelLicenciamiento.Expirado:
    case EstadoDelLicenciamiento.ClaveInvalida:
    case EstadoDelLicenciamiento.AplicacionInvalida:
    case EstadoDelLicenciamiento.UnidadInvalida: /* bloquear */ break;
}
```

## Errores frecuentes

| Síntoma | Causa | Solución |
|---|---|---|
| `UnidadAnfitriona.Valido == false` | Sistema operativo distinto de Windows, equipo sin adaptador de red físico o CPUID con ceros | Ejecutar en Windows con un adaptador físico |
| `ArgumentException` al crear `AplicacionActivable` | Se registró dos veces el mismo id | Crear cada aplicación una sola vez (campo `static readonly`) |
| `KeyNotFoundException` al construir `ClaveDeActivacion` | La clave corresponde a una aplicación no registrada en el proceso | Crear la `AplicacionActivable` antes de leer claves |
| El identificador cambia | Cambió el adaptador de red o el procesador | Emitir una clave nueva |

## Qué no hacer

- No considerarlo una protección criptográfica: las claves se codifican con un algoritmo reversible incluido en el paquete. Sirve para disuadir, no para impedir el uso de quien tenga el paquete.
- No usarlo en Linux, macOS ni contenedores Linux.
- No confiar en la fecha del equipo para licencias críticas: el vencimiento se compara con `DateTime.Now` local.

## Cambios

Ver [CHANGELOG.md](CHANGELOG.md).
