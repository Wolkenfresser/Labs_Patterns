@echo off
chcp 65001 >nul
cd /d "%~dp0"
where dotnet >nul 2>&1
if errorlevel 1 (echo .NET 8 SDK не найден. Установите .NET 8 SDK.& exit /b 1)
dotnet build "%~dp0Lab10_DatasetAnalysis.csproj"
exit /b %errorlevel%
