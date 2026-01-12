@echo off
echo ============================
echo   Killing Api.exe process...
echo ============================

taskkill /F /IM Api.exe >nul 2>&1

echo Done.
echo.

echo ============================
echo   Running dotnet clean...
echo ============================

dotnet clean

echo ============================
echo   Running dotnet build...
echo ============================

dotnet build

echo ============================
echo   Starting dotnet run...
echo ============================

dotnet run