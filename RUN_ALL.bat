@echo off
chcp 65001 >nul
cd /d "%~dp0"
:menu
cls
echo ==========================================================
echo       DATALENS PATTERNS — ВАРИАНТ 13
echo ==========================================================
echo 1. ЛР1 — Singleton + Builder
echo 2. ЛР2 — Abstract Factory + Prototype
echo 3. ЛР3 — Adapter + Bridge
echo 4. ЛР4 — Composite + Decorator
echo 5. ЛР5 — Facade + Flyweight
echo 6. ЛР6 — Proxy
echo 7. ЛР7 — Command + Iterator
echo 8. ЛР8 — Chain of Responsibility
echo 9. ЛР9 — Mediator + Memento
echo 10. ЛР10 — Observer + State
echo 11. ЛР11 — Strategy + Template Method
echo 12. ЛР12 — Clean Architecture
echo 13. ЛР13 — CQRS
echo 14. ЛР14 — Repository + Unit of Work
echo 15. ЛР15 — Producer-Consumer / Thread Pool / Future-Promise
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
if "%choice%"=="11" (call "Lab11_DatasetAnalysis\START_PROJECT.bat" & cd /d "%~dp0" & goto menu)
if "%choice%"=="12" (call "Lab12_DatasetAnalysis\START_PROJECT.bat" & cd /d "%~dp0" & goto menu)
if "%choice%"=="13" (call "Lab13_DatasetAnalysis\START_PROJECT.bat" & cd /d "%~dp0" & goto menu)
if "%choice%"=="14" (call "Lab14_DatasetAnalysis\START_PROJECT.bat" & cd /d "%~dp0" & goto menu)
if "%choice%"=="15" (call "Lab15_DatasetAnalysis\START_PROJECT.bat" & cd /d "%~dp0" & goto menu)
if /i "%choice%"=="B" (dotnet build "DataLensPatterns.sln" & pause & goto menu)
if /i "%choice%"=="Q" exit /b 0
echo Неверный выбор.
pause
goto menu
