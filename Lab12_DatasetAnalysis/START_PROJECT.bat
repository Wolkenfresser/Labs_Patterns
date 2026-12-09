@echo off
chcp 65001 >nul
cd /d "%~dp0.."
dotnet run --project "Lab12_DatasetAnalysis\Lab12_DatasetAnalysis.csproj"
pause
