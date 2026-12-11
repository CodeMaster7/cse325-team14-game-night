#!/bin/sh
# Railway injects PORT; default 8080 for local docker runs.
export ASPNETCORE_URLS="http://0.0.0.0:${PORT:-8080}"
exec dotnet BoardGamePlatform.dll
