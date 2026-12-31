#!/usr/bin/env bash
# Installs the SDK that global.json asks for into .dotnet, without touching the machine or needing root.
set -euo pipefail
cd "$(dirname "$0")"
version=$(sed -n 's/.*"version": "\([^"]*\)".*/\1/p' global.json)
curl -fsSL https://dot.net/v1/dotnet-install.sh | bash -s -- --version "$version" --install-dir .dotnet --no-path
