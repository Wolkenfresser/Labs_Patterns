# DataLens Patterns — вариант 13

Учебный репозиторий по дисциплине **«Паттерны проектирования»**, направление 09.03.04 «Программная инженерия».

**Предметная область варианта 13:** «Интерактивный анализ набора данных».

Репозиторий объединяет лабораторные работы 1–15 в одном решении .NET 8. Все новые работы 11–15 продолжают предметную область и используют общую библиотеку `Shared/DataLensPatterns.Core` с моделью таблицы, CSV-загрузчиком, валидатором и аналитическими операциями.

## Содержание

| Работа | Папка | Реализованные паттерны |
|---:|---|---|
| 1 | `Lab1_DatasetAnalysis` | Singleton, Builder |
| 2 | `Lab2_DatasetAnalysis` | Abstract Factory, Prototype |
| 3 | `Lab3_DatasetAnalysis` | Adapter, Bridge |
| 4 | `Lab4_DatasetAnalysis` | Composite, Decorator |
| 5 | `Lab5_DatasetAnalysis` | Facade, Flyweight |
| 6 | `Lab6_DatasetAnalysis` | Proxy |
| 7 | `Lab7_DatasetAnalysis` | Command, Iterator |
| 8 | `Lab8_DatasetAnalysis` | Chain of Responsibility |
| 9 | `Lab9_DatasetAnalysis` | Mediator, Memento |
| 10 | `Lab10_DatasetAnalysis` | Observer, State |
| 11 | `Lab11_DatasetAnalysis` | Strategy, Template Method |
| 12 | `Lab12_DatasetAnalysis` | Clean Architecture |
| 13 | `Lab13_DatasetAnalysis` | CQRS |
| 14 | `Lab14_DatasetAnalysis` | Repository, Unit of Work |
| 15 | `Lab15_DatasetAnalysis` | Producer–Consumer, Thread Pool, Future/Promise |

## Что сделано в лабораторных 11–15

- **ЛР11 — Strategy + Template Method.** Три взаимозаменяемых стратегии (полная статистика, порог выручки, заполненность) и общий шаблон последовательности CSV-анализа.
- **ЛР12 — Clean Architecture.** Use Case зависит от входных портов `IDatasetReader` и `IAnalysisService`; CSV и аналитика подключаются через инфраструктурные адаптеры.
- **ЛР13 — CQRS.** Команды изменяют write model, проектор строит read model, запросы читают подготовленную сводку. В этой учебной версии проекция обновляется синхронно внутри одного процесса.
- **ЛР14 — Repository + Unit of Work.** Репозиторий предоставляет коллекционный интерфейс истории анализов, Unit of Work выполняет `Commit` и `Rollback`; локальное демонстрационное хранилище — JSON.
- **ЛР15 — Producer–Consumer + Thread Pool + Future/Promise.** Производитель пишет блоки в ограниченный `Channel<T>`, потребители обрабатывают блоки через `Task.Run`, результат возвращается через `Task<PipelineResult>` и `TaskCompletionSource`.

Каждая из работ 11–15 содержит подробный `README.md` с объяснением реализации, ключевыми фрагментами C#, диаграммами Mermaid и PNG/DOT, ожидаемыми контрольными значениями и командами сборки/запуска. В `Reports/` внутри папки каждой работы размещён отдельный Word-отчёт с титульным листом, описанием, UML-диаграммой, фрагментами исходного кода, ожидаемыми результатами и выводом.

## Структура репозитория

```text
DataLensPatterns_Variant13_GitHubStyle/
├── Lab1_DatasetAnalysis/ ... Lab15_DatasetAnalysis/
│   ├── Program.cs
│   ├── *.csproj
│   ├── README.md
│   ├── UML/          # DOT и PNG
│   ├── assets/       # контрольные значения
│   └── Reports/      # отчёт DOCX (для работ 11–15)
├── Shared/DataLensPatterns.Core/
├── datasets/
│   └── sample_sales.csv
├── docs/
├── DataLensPatterns.sln
├── Directory.Build.props
├── RUN_ALL.bat
├── RUN_LABS_6_10.bat
└── RUN_LABS_11_15.bat
```

Каталоги и оформление работ 1–10 сохранены из предыдущего комплекта; добавлены лабораторные 11–15, обновлённая общая solution и меню запуска. Новые лабораторные имеют собственные `.sln`, `.csproj`, `START_PROJECT.bat`, `BUILD_PROJECT.bat` и `run.ps1`.

## Требования к запуску

- Windows 10/11;
- .NET 8 SDK;
- Visual Studio 2022 или PowerShell/Windows Terminal.

Сторонние NuGet-пакеты для лабораторных 11–15 не нужны.

### Сборка всего решения

Из корня репозитория:

```powershell
dotnet --version
dotnet build .\DataLensPatterns.sln
```

### Запуск лабораторных 11–15

```powershell
dotnet run --project .\Lab11_DatasetAnalysis\Lab11_DatasetAnalysis.csproj
dotnet run --project .\Lab12_DatasetAnalysis\Lab12_DatasetAnalysis.csproj
dotnet run --project .\Lab13_DatasetAnalysis\Lab13_DatasetAnalysis.csproj
dotnet run --project .\Lab14_DatasetAnalysis\Lab14_DatasetAnalysis.csproj
dotnet run --project .\Lab15_DatasetAnalysis\Lab15_DatasetAnalysis.csproj
```

Либо запустите `RUN_LABS_11_15.bat` и выберите работу из меню. Для меню всех пятнадцати работ предназначен `RUN_ALL.bat`.

## Единый демонстрационный набор

`datasets/sample_sales.csv` содержит 10 строк и 6 столбцов (`id`, `region`, `product`, `units`, `revenue`, `discount`). Всего 60 ячеек, две пустые ячейки `discount`, заполненность исходной таблицы — **58 / 60 = 96,67%**.

Для воспроизводимого сравнения используются одни и те же строки и поля во всех лабораторных. Основные контрольные вычисления: фильтр `20000 <= revenue <= 90000` оставляет 8 строк; фильтр `revenue >= 50000` — 5 строк. Сумма всех значений `revenue` равна 558 500, минимум — 18 000, максимум — 125 000.

## Где смотреть материалы

- `LabN_DatasetAnalysis/README.md` — описание реализации конкретной лабораторной.
- `LabN_DatasetAnalysis/UML/` — исходник диаграммы `.dot` и изображение `.png`.
- `LabN_DatasetAnalysis/assets/expected_output.txt` — ожидаемые контрольные значения, это не снимок фактического выполнения.
- `Lab11_DatasetAnalysis/Reports/` … `Lab15_DatasetAnalysis/Reports/` — пять индивидуальных отчётов DOCX.
- `docs/verification_11_15.txt` — результаты статической проверки новых работ и границы проведённой проверки.

## Статус проверки

Для комплекта 11–15 проверены XML-файлы проектов, пути `ProjectReference`, наличие проектов в общей solution, ссылки README на UML-изображения, синтаксис Graphviz-диаграмм и контрольные вычисления по CSV. Документы Word сформированы и визуально проверены после рендеринга страниц.

В среде подготовки **не установлен .NET SDK**, поэтому компиляция и фактический запуск C#-проектов здесь не подтверждены. Перед защитой выполните `dotnet build .\DataLensPatterns.sln` и запустите соответствующие сценарии на компьютере с .NET 8 SDK. Файлы `assets/expected_output.txt` содержат расчётные эталонные значения, а не логи реального запуска.
