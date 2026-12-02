# DataLens Patterns — вариант 13

Учебный репозиторий по дисциплине **«Паттерны проектирования»**, направление 09.03.04 «Программная инженерия».

**Предметная область варианта 13:** «Интерактивный анализ набора данных».

Репозиторий объединяет лабораторные работы 1–10 в одном решении .NET 8. Структура организована по лабораторным: каждая работа имеет README, отдельный запускаемый проект, диаграммы `UML/`, контрольные материалы `assets/` и отчёт в `Reports/`. Работы 6–10 оформлены с файлами `Program.cs` и `.csproj` в корне папки лабораторной, а исходники разложены по тематическим каталогам, как в образце GitHub.

## Содержание

| Папка | Паттерны |
|---|---|
| [`Lab1_DatasetAnalysis`](Lab1_DatasetAnalysis/README.md) | Singleton, Builder |
| [`Lab2_DatasetAnalysis`](Lab2_DatasetAnalysis/README.md) | Abstract Factory, Prototype |
| [`Lab3_DatasetAnalysis`](Lab3_DatasetAnalysis/README.md) | Adapter, Bridge |
| [`Lab4_DatasetAnalysis`](Lab4_DatasetAnalysis/README.md) | Composite, Decorator |
| [`Lab5_DatasetAnalysis`](Lab5_DatasetAnalysis/README.md) | Facade, Flyweight |
| [`Lab6_DatasetAnalysis`](Lab6_DatasetAnalysis/README.md) | Proxy |
| [`Lab7_DatasetAnalysis`](Lab7_DatasetAnalysis/README.md) | Command, Iterator |
| [`Lab8_DatasetAnalysis`](Lab8_DatasetAnalysis/README.md) | Chain of Responsibility |
| [`Lab9_DatasetAnalysis`](Lab9_DatasetAnalysis/README.md) | Mediator, Memento |
| [`Lab10_DatasetAnalysis`](Lab10_DatasetAnalysis/README.md) | Observer, State |

## Организация лабораторных 6–10

Для соответствия структуре образца `Vitocik/Labs_Patterns` у работ 6–10 файлы `Program.cs`, `.csproj` и `README.md` находятся непосредственно в папке лабораторной; каталоги `Core/`, `Proxy/`, `Command/`, `Iterator/`, `Chain/`, `Mediator/`, `Memento/`, `Observer/` и `State/` содержат тематические части исходного кода. В каждой папке есть `run.ps1`, `START_PROJECT.bat`, `BUILD_PROJECT.bat`, отдельный `.sln`, диаграммы, отчёт и контрольный вывод. Содержимое каталогов лабораторных 1–5 в этой редакции сохранено без изменений.

## Общая архитектура

`Shared/DataLensPatterns.Core` содержит общую модель табличных данных, CSV-загрузчик, валидатор, аналитический сервис и экспортёр. Библиотека подключается ко всем десяти лабораторным проектам через `ProjectReference`, поэтому базовая предметная логика и работа с данными не дублируются.

```text
DataLensPatterns_Variant13_GitHubStyle/
├── Lab1_DatasetAnalysis/ ...
├── Lab2_DatasetAnalysis/ ...
├── Lab3_DatasetAnalysis/ ...
├── Lab4_DatasetAnalysis/ ...
├── Lab5_DatasetAnalysis/ ...
├── Lab6_DatasetAnalysis/ ...
├── Lab7_DatasetAnalysis/ ...
├── Lab8_DatasetAnalysis/ ...
├── Lab9_DatasetAnalysis/ ...
├── Lab10_DatasetAnalysis/ ...
├── Shared/DataLensPatterns.Core/
├── datasets/
├── docs/
├── Reports/
├── DataLensPatterns.sln
├── Directory.Build.props
├── RUN_ALL.bat
└── RUN_LABS_6_10.bat
```

## Требования

- Windows 10/11;
- .NET 8 SDK;
- Visual Studio 2022 либо PowerShell/Windows Terminal.

Сторонние NuGet-пакеты для лабораторных не требуются. В проектах используется C# 12.

## Сборка всех проектов

Из корневой папки репозитория:

```powershell
dotnet --version
dotnet build .\DataLensPatterns.sln
```

## Запуск

Для отдельной работы запустите `START_PROJECT.bat` в папке соответствующей лабораторной. `RUN_ALL.bat` открывает меню всех десяти работ, а `RUN_LABS_6_10.bat` — меню работ 6–10.

Примеры прямого запуска:

```powershell
dotnet run --project .\Lab6_DatasetAnalysis\Lab6_DatasetAnalysis.csproj
dotnet run --project .\Lab7_DatasetAnalysis\Lab7_DatasetAnalysis.csproj
dotnet run --project .\Lab8_DatasetAnalysis\Lab8_DatasetAnalysis.csproj
dotnet run --project .\Lab9_DatasetAnalysis\Lab9_DatasetAnalysis.csproj
dotnet run --project .\Lab10_DatasetAnalysis\Lab10_DatasetAnalysis.csproj
```

## Демонстрационные данные

`datasets/sample_sales.csv` и `datasets/sample_sales.json` содержат один демонстрационный набор из 10 записей и 6 полей. В исходном CSV 60 ячеек, 2 пропуска и заполненность 96,67%. Фильтр по `revenue` в диапазоне 20 000–90 000 включительно возвращает 8 строк. Контрольные сценарии лабораторных 6–10 используют тот же набор.

## Отчёты и UML

- `LabN_DatasetAnalysis/README.md` — описание конкретного решения;
- `LabN_DatasetAnalysis/UML/` — диаграммы паттернов в форматах PNG и DOT;
- `LabN_DatasetAnalysis/Reports/` — индивидуальный отчёт DOCX и PDF;
- `Reports/` — индивидуальные отчёты и объединённые PDF по диапазонам лабораторных;
- `docs/verification_6_10.txt` — сведения о проверках лабораторных 6–10.

## Статус проверки

Пути проектов, XML-файлы `.csproj`, ссылки `ProjectReference`, пути в `.sln`, баланс скобок C#-исходников, построение UML-диаграмм Graphviz и контрольные вычисления по CSV проверены статически. В среде подготовки комплекта .NET SDK отсутствовал, поэтому **компиляция и фактический запуск C#-проектов не подтверждены**. Перед защитой выполните `dotnet build .\DataLensPatterns.sln` на компьютере с .NET 8 SDK и запустите соответствующие `.bat`-файлы. `assets/expected_output.txt` содержит ожидаемые контрольные значения, а не скриншоты реально выполненной программы.
