#!/usr/bin/env bash
set -e

: "${NUGET_ORG_API_KEY:?NUGET_ORG_API_KEY is not set}"
: "${GITEA_NUGET_API_KEY:?GITEA_NUGET_API_KEY is not set}"

. clean.sh
. build.sh

NUGET_ORG_SOURCE=https://api.nuget.org/v3/index.json
GITEA_SOURCE=https://gitea.hqs.com.ar/api/packages/gst/nuget/index.json

if [ -t 1 ] || [ -n "$FORCE_COLOR" ]; then
  GREEN=$'\033[32m'
  ORANGE=$'\033[38;5;208m'
  RED=$'\033[31m'
  RESET=$'\033[0m'
else
  GREEN=
  ORANGE=
  RED=
  RESET=
fi

failures=0

push() {
  local pattern=$1
  local source=$2
  local api_key=$3
  local output status=0

  echo ##################################################
  echo

  # --skip-duplicate devuelve 0 cuando el paquete ya existe, pero deja
  # "Conflict" / "already exists" en la salida.
  output=$(dotnet nuget push "$pattern" --no-symbols --api-key "$api_key" --source "$source" --skip-duplicate 2>&1) || status=$?
  printf '%s\n' "$output"

  if [ "$status" -ne 0 ]; then
    failures=$((failures + 1))
    printf '%sERROR: no se pudo publicar %s en %s (codigo %s)%s\n\n' \
      "$RED" "$pattern" "$source" "$status" "$RESET"
  elif printf '%s' "$output" | grep -qiE 'already exists|conflict|skipping|duplicate'; then
    printf '%sYA PUBLICADO: %s ya existe en %s%s\n\n' \
      "$ORANGE" "$pattern" "$source" "$RESET"
  else
    printf '%sOK: %s publicado en %s%s\n\n' \
      "$GREEN" "$pattern" "$source" "$RESET"
  fi
}

for package in \
  DS.Foundation \
  DS.Foundation.Authentication \
  DS.Foundation.Authentication.AspNetCore \
  DS.Foundation.Automation \
  DS.Foundation.Data \
  DS.Foundation.NHibernate \
  DS.Foundation.WebApi \
  DS.Foundation.WebApp \
  DS.Foundation.Licensing
do
  push "**/${package}.8.5.*.nupkg" "$NUGET_ORG_SOURCE" "$NUGET_ORG_API_KEY"
  push "**/${package}.8.5.*.nupkg" "$GITEA_SOURCE" "$GITEA_NUGET_API_KEY"
done

if [ "$failures" -ne 0 ]; then
  printf '%s%d publicacion(es) fallaron.%s\n' "$RED" "$failures" "$RESET"
  exit 1
fi

printf '%sTodas las publicaciones terminaron correctamente.%s\n' "$GREEN" "$RESET"
