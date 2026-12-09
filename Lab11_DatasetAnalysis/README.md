# Лабораторная работа № 11 — Strategy и Template Method

**Вариант 13:** «Интерактивный анализ набора данных»  
**Стек:** C# 12, .NET 8, общая библиотека `DataLensPatterns.Core`.

## 1. Цель работы

Показать два способа организовать изменяемое поведение алгоритма. Паттерн **Strategy (Стратегия)** позволяет выбрать алгоритм анализа во время выполнения. Паттерн **Template Method (Шаблонный метод)** фиксирует общий порядок обработки CSV, но оставляет отдельные шаги переопределяемыми.

Методические указания СКФУ для лабораторной № 11 (стр. 21) требуют применить стратегию и/или шаблонный метод из указанного перечня. В этой реализации показаны оба паттерна, чтобы сравнить их назначение на одном сценарии.

## 2. Прикладная задача

Пользователь загружает таблицу продаж `datasets/sample_sales.csv` и может переключать способ анализа, не переписывая вызывающий код:

1. полная статистика по всем столбцам;
2. анализ только записей, у которых `revenue >= 50000`;
3. аудит количества пропусков и общей заполненности.

Отдельно запускается стандартный конвейер CSV: загрузить → проверить → выполнить анализ → вывести сводку.

## 3. Реализация Strategy

### Участники

| Класс | Роль |
|---|---|
| `IAnalysisStrategy` | общий интерфейс алгоритма: `Name`, `Analyze(dataset)` |
| `FullStatisticsStrategy` | рассчитывает полную статистику через `DatasetAnalyzer` |
| `RevenueThresholdStrategy` | предварительно фильтрует строки по нижней границе выручки |
| `CompletenessStrategy` | рассчитывает заполненность и количество пропусков |
| `AnalysisContext` | хранит текущую стратегию и делегирует ей выполнение |
| `StrategyResult` | возвращает имя выбранного алгоритма, отчёт и пояснение |

Контекст не содержит `if/else` с логикой каждого алгоритма. Он вызывает единый метод интерфейса. Поэтому новый алгоритм добавляется отдельным классом, не изменяя `AnalysisContext`.

### Ключевой код

```csharp
public interface IAnalysisStrategy
{
    string Name { get; }
    StrategyResult Analyze(TabularDataset dataset);
}

public sealed class AnalysisContext
{
    private IAnalysisStrategy _strategy;

    public AnalysisContext(IAnalysisStrategy strategy) => _strategy = strategy;

    public void SetStrategy(IAnalysisStrategy strategy) =>
        _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));

    public StrategyResult Execute(TabularDataset dataset) => _strategy.Analyze(dataset);
}
```

Переключение алгоритма происходит без изменения контекста:

```csharp
var context = new AnalysisContext(new FullStatisticsStrategy(analyzer));
Print(context.Execute(dataset));

context.SetStrategy(new RevenueThresholdStrategy(analyzer, 50000));
Print(context.Execute(dataset));

context.SetStrategy(new CompletenessStrategy(analyzer));
Print(context.Execute(dataset));
```

Пример реализации одной стратегии:

```csharp
public StrategyResult Analyze(TabularDataset dataset)
{
    var filtered = _analyzer.FilterNumeric(dataset,
        new NumericFilter("revenue", _minimumRevenue, double.MaxValue));
    var report = _analyzer.Analyze(filtered);
    return new StrategyResult(Name, report,
        $"Для анализа оставлены записи с revenue >= {_minimumRevenue:0}.");
}
```

`double.MaxValue` задаёт верхнюю границу числового фильтра, то есть фактически применяется только нижний порог.

## 4. Реализация Template Method

Абстрактный класс `DatasetAnalysisTemplate` предоставляет неизменяемый публичный метод `Run()`. В нём зафиксирован порядок шагов: загрузка, валидация, подготовка, анализ, завершение, печать результата. Виртуальные методы служат точками расширения.

```csharp
public AnalysisReport Run()
{
    var dataset = LoadDataset();
    Validate(dataset);
    BeforeAnalysis(dataset);
    var report = Analyze(dataset);
    AfterAnalysis(report);
    PrintSummary(report);
    return report;
}

protected abstract TabularDataset LoadDataset();
protected virtual void Validate(TabularDataset dataset) =>
    new DatasetValidator().Validate(dataset);
protected virtual AnalysisReport Analyze(TabularDataset dataset) =>
    new DatasetAnalyzer().Analyze(dataset);
```

`CsvDatasetAnalysisTemplate` конкретизирует `LoadDataset()` и добавляет сообщения о загрузке и завершении. Порядок шагов при этом остаётся в базовом классе.

## 5. UML-диаграмма

![UML Strategy и Template Method](UML/strategy_template_method.png)

Исходник Graphviz: [`UML/strategy_template_method.dot`](UML/strategy_template_method.dot).

### Диаграмма взаимодействия

```mermaid
classDiagram
    class IAnalysisStrategy {
      <<interface>>
      +Name string
      +Analyze(dataset) StrategyResult
    }
    class AnalysisContext {
      -strategy IAnalysisStrategy
      +SetStrategy(strategy)
      +Execute(dataset) StrategyResult
    }
    class FullStatisticsStrategy
    class RevenueThresholdStrategy
    class CompletenessStrategy
    IAnalysisStrategy <|.. FullStatisticsStrategy
    IAnalysisStrategy <|.. RevenueThresholdStrategy
    IAnalysisStrategy <|.. CompletenessStrategy
    AnalysisContext --> IAnalysisStrategy
    class DatasetAnalysisTemplate {
      <<abstract>>
      +Run() AnalysisReport
      #LoadDataset() TabularDataset
      #Validate(dataset)
      #Analyze(dataset) AnalysisReport
    }
    class CsvDatasetAnalysisTemplate
    DatasetAnalysisTemplate <|-- CsvDatasetAnalysisTemplate
```

## 6. Алгоритм работы

1. Программа получает путь к демонстрационному CSV через `SampleDataLocator`.
2. `CsvDatasetReader` загружает таблицу.
3. `AnalysisContext` выполняет полную стратегию.
4. Контексту назначается стратегия пороговой выручки; анализ повторяется на отфильтрованной выборке.
5. Назначается стратегия заполненности.
6. `CsvDatasetAnalysisTemplate.Run()` повторяет типовой последовательный сценарий, используя переопределённые шаги CSV-наследника.

## 7. Контрольные данные и ожидаемые результаты

В демонстрационном файле 10 строк, 6 столбцов, 60 ячеек. Две ячейки `discount` пусты: заполнено 58 из 60 ячеек, то есть 96,67%.

| Сценарий | Строк | Пропуски | Заполненность |
|---|---:|---:|---:|
| Полная статистика | 10 | 2 | 96,67% |
| `revenue >= 50000` | 5 | 1 | 96,67% |
| Аудит заполненности | 10 | 2 | 96,67% |

Для пороговой стратегии подходят строки с `id`: 1001, 1003, 1004, 1007, 1008. В строке 1003 не заполнен `discount`, поэтому в выборке из 5 × 6 ячеек остаётся один пропуск.

Контрольные значения записаны в [`assets/expected_output.txt`](assets/expected_output.txt). Это ожидаемые результаты вычисления, а не захваченный вывод реального запуска.

## 8. Сборка и запуск

Из корня репозитория:

```powershell
dotnet build .\Lab11_DatasetAnalysis\Lab11_DatasetAnalysis.csproj
dotnet run --project .\Lab11_DatasetAnalysis\Lab11_DatasetAnalysis.csproj
```

Или запустить `START_PROJECT.bat` из папки лабораторной. Нужен .NET 8 SDK.

## 9. Структура проекта

```text
Lab11_DatasetAnalysis/
├── Strategy/
│   ├── IAnalysisStrategy.cs
│   ├── AnalysisStrategies.cs
│   └── AnalysisContext.cs
├── TemplateMethod/
│   ├── DatasetAnalysisTemplate.cs
│   └── CsvDatasetAnalysisTemplate.cs
├── UML/
├── assets/
├── Program.cs
├── Lab11_DatasetAnalysis.csproj
└── README.md
```

## 10. Вывод

Стратегия отделяет варианты алгоритма и позволяет менять их во время выполнения. Шаблонный метод, наоборот, фиксирует общий каркас процесса и предоставляет наследникам отдельные точки расширения. В работе оба паттерна использованы для одного приложения анализа таблиц, но решают разные задачи.

## Источники

1. Николаев Е. И. *Паттерны проектирования: методические указания к лабораторным занятиям*. СКФУ, 2026. С. 4–5, 7–10, 21.
2. Гамма Э. и др. *Приёмы объектно-ориентированного проектирования. Паттерны проектирования*. СПб.: Питер, 2022.
3. Freeman E., Robson E. *Head First. Паттерны проектирования*. 2-е изд. СПб.: Питер, 2024.
4. Microsoft Learn. Документация C# и .NET: https://learn.microsoft.com/dotnet/.
