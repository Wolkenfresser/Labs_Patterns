@echo off
chcp 65001 >nul
cd /d "%~dp0.."
dotnet run --project "Lab13_DatasetAnalysis\Lab13_DatasetAnalysis.csproj"
pause
