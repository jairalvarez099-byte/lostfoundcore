#!/usr/bin/env bash
# ============================================================
#  Lost & Found System — despliegue en un solo comando
#  Uso:  ./run.sh
#  Requiere: .NET SDK 10 instalado (https://dotnet.microsoft.com)
# ============================================================
set -e
cd "$(dirname "$0")"

echo "🔍 Lost & Found System — iniciando..."
echo "   La base de datos y el usuario admin se crean automáticamente."
echo "   Abre: http://localhost:5080"
echo "   Admin: admin@lostfound.com / Admin123!"
echo ""

export ASPNETCORE_URLS="http://localhost:5080"
export ASPNETCORE_ENVIRONMENT="Development"

dotnet run --no-launch-profile
