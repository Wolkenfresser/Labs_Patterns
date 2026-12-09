# Лабораторная работа № 12 — Clean Architecture

**Вариант 13:** «Интерактивный анализ набора данных»  
**Стек:** C# 12, .NET 8, `DataLensPatterns.Core`.

## 1. Цель работы

Разделить приложение на слои с направлением зависимостей к прикладным правилам. Центральная логика анализа не должна зависеть от конкретного CSV-файла, файловой системы или способа запуска.

Методические указания СКФУ, лабораторная № 12 (стр. 22), разрешают выбрать один из архитектурных паттернов MVC, MVP, MVVM или Clean Architecture. Для текущего консольного приложения выбрана **Clean Architecture**: интерфейс здесь минимален, а наиболее важная демонстрация — границы слоёв и порты.

## 2. Прикладной сценарий

Use Case `AnalyzeDatasetUseCase` получает путь к источнику, запрашивает набор через порт `IDatasetReader`, передаёт данные аналитическому порту `IAnalysisService` и возвращает `AnalysisReport`. Внешняя сборка приложения подставляет конкретные реализации этих портов — CSV-загрузчик и общий аналитический сервис.

## 3. Архитектура и роли

| Слой | Реализация | Ответственность |
|---|---|---|
| Presentation | `Program.cs` | Composition Root, создание конкретных адаптеров, вывод результата |
| Application | `AnalyzeDatasetUseCase` | последовательность действий прикладного сценария |
| Application Ports | `IDatasetReader`, `IAnalysisService` | абстракции внешних зависимостей |
| Infrastructure | `CsvDatasetReaderAdapter` | чтение CSV через существующую библиотеку |
| Infrastructure | `DatasetAnalyzerAdapter` | вызов общего `DatasetAnalyzer` |
| Shared Core | `TabularDataset`, `CsvDatasetReader`, `DatasetAnalyzer`, `AnalysisReport` | общие модели и базовые операции анализа |

В этой работе Clean Architecture показана как логическое разделение внутри одного учебного проекта. Слои не оформлены пятью отдельными NuGet-пакетами или микросервисами: это не требуется для демонстрации направления зависимостей.

## 4. Порты и сценарий приложения

Порт чтения не сообщает, откуда именно поступают данные:

```csharp
public interface IDatasetReader
{
    TabularDataset Load(string source);
}
```

Порт анализа также задаёт только контракт:

```csharp
public interface IAnalysisService
{
    AnalysisReport Analyze(TabularDataset dataset);
}
```

Сценарий приложения зависит от интерфейсов:

```csharp
public sealed class AnalyzeDatasetUseCase
{
    private readonly IDatasetReader _reader;
    private readonly IAnalysisService _analysis;

    public AnalysisReport Execute(string source)
    {
        if (string.IsNullOrWhiteSpace(source))
            throw new ArgumentException("Не указан источник данных.", nameof(source));
        var dataset = _reader.Load(source);
        return _analysis.Analyze(dataset);
    }
}
```

Инфраструктура реализует порты адаптерами. Пример:

```csharp
public sealed class CsvDatasetReaderAdapter : IDatasetReader
{
    private readonly CsvDatasetReader _reader = new();
    public TabularDataset Load(string source) => _reader.Load(source);
}
```

## 5. Composition Root

Только точка входа знает и интерфейсы, и конкретные классы. Она соединяет объекты и передаёт use case путь к файлу:

```csharp
var reader = new CsvDatasetReaderAdapter();
var analyzer = new DatasetAnalyzerAdapter();
var useCase = new AnalyzeDatasetUseCase(reader, analyzer);
var report = useCase.Execute(SampleDataLocator.Find());
```

Это ручное внедрение зависимостей (Dependency Injection), без контейнера. Для небольшого консольного приложения явная сборка проще и прозрачнее.

## 6. UML-диаграмма

![UML Clean Architecture](UML/clean_architecture.png)

Graphviz: [`UML/clean_architecture.dot`](UML/clean_architecture.dot).

```mermaid
flowchart LR
    P[Presentation / Program] -->|вызывает| U[Application / Use Case]
    U -->|порт| R[IDatasetReader]
    U -->|порт| A[IAnalysisService]
    IR[CSV Adapter] -. реализует .-> R
    IA[Analyzer Adapter] -. реализует .-> A
    IR --> C[Shared Core]
    IA --> C
    P --> IR
    P --> IA
```

Ключевой принцип — **внутренний слой не импортирует конкретный внешний адаптер**. Конкретная реализация подключается снаружи через интерфейс.

## 7. Алгоритм выполнения

1. `Program.cs` получает путь к `sample_sales.csv`.
2. Presentation создаёт `CsvDatasetReaderAdapter` и `DatasetAnalyzerAdapter`.
3. Создаётся `AnalyzeDatasetUseCase` с переданными портами.
4. Use Case вызывает `IDatasetReader.Load()`.
5. CSV-адаптер делегирует загрузку `CsvDatasetReader` из общей библиотеки.
6. Use Case вызывает `IAnalysisService.Analyze()`.
7. Аналитический адаптер передаёт данные `DatasetAnalyzer` и возвращает отчёт.
8. Presentation выводит сводные показатели.

## 8. Ожидаемый результат

| Показатель | Значение |
|---|---:|
| Строки | 10 |
| Столбцы | 6 |
| Всего ячеек | 60 |
| Пропуски | 2 |
| Заполненность | 96,67% |

Подробные контрольные значения находятся в [`assets/expected_output.txt`](assets/expected_output.txt). Они не являются логом фактического запуска.

## 9. Сборка и запуск

```powershell
dotnet build .\Lab12_DatasetAnalysis\Lab12_DatasetAnalysis.csproj
dotnet run --project .\Lab12_DatasetAnalysis\Lab12_DatasetAnalysis.csproj
```

Нужен .NET 8 SDK. Также доступен `START_PROJECT.bat`.

## 10. Структура проекта

```text
Lab12_DatasetAnalysis/
├── Application/
│   ├── Ports/
│   │   ├── IDatasetReader.cs
│   │   └── IAnalysisService.cs
│   └── UseCases/AnalyzeDatasetUseCase.cs
├── Infrastructure/
│   ├── CsvDatasetReaderAdapter.cs
│   └── DatasetAnalyzerAdapter.cs
├── UML/
├── assets/
├── Program.cs
└── README.md
```

## 11. Вывод

Clean Architecture отделяет сценарий анализа от конкретного способа чтения и вычисления. Благодаря портам CSV-источник можно заменить базой данных, API или тестовой заглушкой без изменения `AnalyzeDatasetUseCase`. Внешний слой отвечает за сборку приложения и конкретные технологии.

## Источники

1. Николаев Е. И. *Паттерны проектирования: методические указания к лабораторным занятиям*. СКФУ, 2026. С. 4–5, 7–10, 22.
2. Martin R. C. *Clean Architecture: A Craftsman's Guide to Software Structure and Design*. Prentice Hall, 2017.
3. Microsoft Learn. Документация C# и .NET: https://learn.microsoft.com/dotnet/.
