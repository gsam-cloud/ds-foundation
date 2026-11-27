#!/usr/bin/env bash
# Compila la solución en Release y copia los .nupkg DS.Foundation.* generados
# a una carpeta local para que publiques manualmente en nuget.org.
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
DEPLOY_DIR="${DEPLOY_DIR:-C:/deploy/ds}"

bash "$SCRIPT_DIR/build.sh"

mkdir -p "$DEPLOY_DIR"

mapfile -d '' -t packages < <(
    find "$SCRIPT_DIR" \
        -path "*/bin/Release/DS.Foundation*.nupkg" \
        ! -name "*.symbols.nupkg" \
        -print0 | sort -z
)

if [ "${#packages[@]}" -eq 0 ]; then
    echo "No se encontraron .nupkg Release DS.Foundation* bajo $SCRIPT_DIR." >&2
    exit 1
fi

for package in "${packages[@]}"; do
    name="$(basename "$package")"
    echo "Copiando $name -> $DEPLOY_DIR"
    cp -f "$package" "$DEPLOY_DIR/"
done

echo "Listo: ${#packages[@]} paquete(s) en $DEPLOY_DIR"