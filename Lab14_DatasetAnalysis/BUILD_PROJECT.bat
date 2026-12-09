@echo off
chcp 65001 >nul
cd /d "%~dp0.."
dotnet build "Lab14_DatasetAnalysis\Lab14_DatasetAnalysis.csproj"
pause
