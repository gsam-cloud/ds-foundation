#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$SCRIPT_DIR"

find -type d | grep obj$ | xargs -r rm -r
find -type d | grep bin$ | xargs -r rm -r
find -type d | grep Release$ | xargs -r rm -r
find -type d | grep Debug$ | xargs -r rm -r

rm -f *.tar.gz
