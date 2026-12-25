#!/usr/bin/env bash
# Restores the Cake tool and runs build.cake.
# Arguments are passed to Cake, e.g. ./build.sh --target=Test --configuration=Debug
set -euo pipefail

cd "$(dirname "${BASH_SOURCE[0]}")"

dotnet tool restore
dotnet cake build.cake "$@"
