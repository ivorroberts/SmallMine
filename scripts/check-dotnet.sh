#!/usr/bin/env bash
set -euo pipefail

if ! command -v dotnet >/dev/null 2>&1; then
  echo "[ERROR] dotnet is not installed. Install .NET 8 SDK first."
  exit 1
fi

echo "[INFO] dotnet found: $(command -v dotnet)"
dotnet --info

echo "[INFO] Running API restore..."
dotnet restore src/api/EmergencyDuress.Api.csproj

echo "[INFO] Running API tests..."
dotnet test tests/EmergencyDuress.Api.Tests/EmergencyDuress.Api.Tests.csproj

echo "[OK] .NET setup and test run completed."
