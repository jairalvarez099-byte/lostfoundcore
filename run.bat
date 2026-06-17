@echo off
REM ============================================================
REM  Lost ^& Found System - despliegue en un solo comando (Windows)
REM  Uso: doble clic en run.bat  o  ejecutar  run.bat
REM  Requiere: .NET SDK 10 instalado (https://dotnet.microsoft.com)
REM ============================================================
cd /d "%~dp0"

echo Lost ^& Found System - iniciando...
echo Abre: http://localhost:5080
echo Admin: admin@lostfound.com / Admin123!
echo.

set ASPNETCORE_URLS=http://localhost:5080
set ASPNETCORE_ENVIRONMENT=Development

dotnet run --no-launch-profile
pause
