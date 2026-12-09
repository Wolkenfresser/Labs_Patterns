@echo off
chcp 65001 >nul
cd /d "%~dp0.."
dotnet build "Lab12_DatasetAnalysis\Lab12_DatasetAnalysis.csproj"
pause
