@echo off
chcp 65001 >nul
cd /d "%~dp0.."
dotnet run --project "Lab15_DatasetAnalysis\Lab15_DatasetAnalysis.csproj"
pause
