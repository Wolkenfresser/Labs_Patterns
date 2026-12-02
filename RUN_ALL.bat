@echo off
chcp 65001 >nul
cd /d "%~dp0"
:menu
cls
echo ==========================================================
echo       DATALENS PATTERNS — ВАРИАНТ 13
echo ==========================================================
echo 1. Лабораторная №1 — Singleton + Builder
echo 2. Лабораторная №2 — Abstract Factory + Prototype
echo 3. Лабораторная №3 — Adapter + Bridge
echo 4. Лабораторная №4 — Composite + Decorator
echo 5. Лабораторная №5 — Facade + Flyweight
echo 6. Лабораторная №6 — Proxy
echo 7. Лабораторная №7 — Command + Iterator
echo 8. Лабораторная №8 — Chain of Responsibility
echo 9. Лабораторная №9 — Mediator + Memento
echo 10. Лабораторная №10 — Observer + State
echo B. Собрать все проекты
echo Q. Выход
echo.
set "choice="
set /p choice=Выберите действие: 
if "%choice%"=="1" (call "Lab1_DatasetAnalysis\START_PROJECT.bat" & cd /d "%~dp0" & goto menu)
if "%choice%"=="2" (call "Lab2_DatasetAnalysis\START_PROJECT.bat" & cd /d "%~dp0" & goto menu)
if "%choice%"=="3" (call "Lab3_DatasetAnalysis\START_PROJECT.bat" & cd /d "%~dp0" & goto menu)
if "%choice%"=="4" (call "Lab4_DatasetAnalysis\START_PROJECT.bat" & cd /d "%~dp0" & goto menu)
if "%choice%"=="5" (call "Lab5_DatasetAnalysis\START_PROJECT.bat" & cd /d "%~dp0" & goto menu)
if "%choice%"=="6" (call "Lab6_DatasetAnalysis\START_PROJECT.bat" & cd /d "%~dp0" & goto menu)
if "%choice%"=="7" (call "Lab7_DatasetAnalysis\START_PROJECT.bat" & cd /d "%~dp0" & goto menu)
if "%choice%"=="8" (call "Lab8_DatasetAnalysis\START_PROJECT.bat" & cd /d "%~dp0" & goto menu)
if "%choice%"=="9" (call "Lab9_DatasetAnalysis\START_PROJECT.bat" & cd /d "%~dp0" & goto menu)
if "%choice%"=="10" (call "Lab10_DatasetAnalysis\START_PROJECT.bat" & cd /d "%~dp0" & goto menu)
if /i "%choice%"=="B" (dotnet build "DataLensPatterns.sln" & pause & goto menu)
if /i "%choice%"=="Q" exit /b 0
echo Неверный выбор.
pause
goto menu
