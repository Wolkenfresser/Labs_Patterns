@echo off
chcp 65001 >nul
cd /d "%~dp0.."
dotnet build "Lab11_DatasetAnalysis\Lab11_DatasetAnalysis.csproj"
pause
