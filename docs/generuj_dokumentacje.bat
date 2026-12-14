@echo off
cd /d "%~dp0"

dotnet tool update -g docfx
if errorlevel 1 (
    echo Blad: brak .NET SDK
    pause
    exit /b 1
)

if exist "dokumentacja_kodu" rmdir /s /q "dokumentacja_kodu"
if exist "docfx_ustawienia\api" rmdir /s /q "docfx_ustawienia\api"

"%USERPROFILE%\.dotnet\tools\docfx.exe" "docfx_ustawienia\docfx.json"
if errorlevel 1 (
    echo Blad generowania dokumentacji
    pause
    exit /b 1
)

echo Gotowe
pause
