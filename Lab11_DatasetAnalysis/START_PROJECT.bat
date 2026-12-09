@echo off
chcp 65001 >nul
cd /d "%~dp0.."
dotnet run --project "Lab11_DatasetAnalysis\Lab11_DatasetAnalysis.csproj"
pause
