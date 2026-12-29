#!/usr/bin/env bash
# Run by Vercel (see vercel.json). Vercel has no .NET, so install it first, then publish the website.
set -euo pipefail

export DOTNET_ROOT="$PWD/.dotnet"
export PATH="$DOTNET_ROOT:$PATH"
export DOTNET_CLI_TELEMETRY_OPTOUT=1
export DOTNET_NOLOGO=1
# The build machine may lack the ICU library. This affects the build tools only, not the website.
export DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1

curl -sSfL https://dot.net/v1/dotnet-install.sh -o dotnet-install.sh
bash dotnet-install.sh --channel 8.0 --install-dir "$DOTNET_ROOT"

dotnet publish src/Gora.Web -c Release -o output
