# Лабораторная работа № 13 — CQRS

**Вариант 13:** «Интерактивный анализ набора данных»  
**Стек:** C# 12, .NET 8, `DataLensPatterns.Core`.

## 1. Цель работы

Продемонстрировать разделение операций изменения данных (Commands) и операций чтения (Queries). Команды работают с моделью записи; запросы получают сведения из отдельной подготовленной модели чтения.

Методические указания СКФУ, лабораторная № 13 (стр. 23), предлагают один паттерн из группы распределённых систем: Saga, CQRS, Event Sourcing, Circuit Breaker или API Gateway. В работе выбран **CQRS (Command Query Responsibility Segregation)**.

## 2. Что делает приложение

1. Загружает `sample_sales.csv` командой `ReplaceDatasetCommand`.
2. Читает сводку запросом `GetDatasetOverviewQuery`.
3. Применяет числовой фильтр командой `FilterNumericCommand`.
4. Повторно читает сводку и профиль столбца `revenue`.

В CQRS здесь не используется отдельная сеть микросервисов или брокер сообщений. Модель показывает разделение команд и запросов внутри одного процесса; проекция обновляется синхронно. Это учебная реализация принципа, а не заявление о промышленной распределённой системе.

## 3. Основные компоненты

| Компонент | Назначение |
|---|---|
| `IDatasetCommand` | маркер команды изменения |
| `ReplaceDatasetCommand` | устанавливает исходный набор |
| `FilterNumericCommand` | заменяет набор отфильтрованным набором |
| `DatasetCommandService` | применяет команды к write model |
| `DatasetWriteStore` | хранит изменяемый `TabularDataset` и версию |
| `DatasetProjection` | строит read model на основе write model |
| `DatasetReadStore` | хранит готовый `AnalysisReport` и версию проекции |
| `DatasetQueryService` | отвечает на запросы чтения |
| `GetDatasetOverviewQuery`, `GetColumnProfileQuery` | типизированные запросы без побочных эффектов |

## 4. Обработка команд

Команда описывает намерение изменить состояние. Например:

```csharp
public sealed record FilterNumericCommand(
    string Column, double Minimum, double Maximum) : IDatasetCommand;
```

`DatasetCommandService` применяет её к write model:

```csharp
case FilterNumericCommand filter:
    if (_writeStore.Dataset is null)
        throw new InvalidOperationException("Набор ещё не загружен.");
    _writeStore.Dataset = _analyzer.FilterNumeric(_writeStore.Dataset,
        new NumericFilter(filter.Column, filter.Minimum, filter.Maximum));
    break;
```

После успешной команды увеличивается версия, затем проектор рассчитывает отчёт для read model. В настоящей распределённой архитектуре проекция часто обновляется асинхронным обработчиком событий; в данной демонстрации обновление синхронное, чтобы сценарий был воспроизводимым без инфраструктуры сообщений.

## 5. Обработка запросов

Query Service получает данные только из `DatasetReadStore`:

```csharp
public DatasetOverview Handle(GetDatasetOverviewQuery query)
{
    var report = _readStore.Report
        ?? throw new InvalidOperationException("Read model ещё не построена.");
    return new DatasetOverview(report.DatasetName, report.RowCount,
        report.ColumnCount, report.MissingCellCount,
        report.CompletenessPercent, _readStore.Version);
}
```

Такой сервис не загружает исходный CSV и не меняет write model. Запрос столбца возвращает компактную модель `ColumnProfile` с типом, количеством значений, пропусками и статистиками.

## 6. UML-диаграмма

![UML CQRS](UML/cqrs.png)

Graphviz: [`UML/cqrs.dot`](UML/cqrs.dot).

```mermaid
flowchart LR
    C[Command] --> CS[DatasetCommandService]
    CS --> W[(DatasetWriteStore)]
    W --> P[DatasetProjection]
    P --> R[(DatasetReadStore)]
    Q[Query] --> QS[DatasetQueryService]
    QS --> R
```

На схеме две раздельные траектории: запись проходит через Command Service, чтение — через Query Service. Общей точкой является не сервис, а подготовленная проекция данных.

## 7. Контрольный результат

| Состояние | Строки | Столбцы | Пропуски | Заполненность | Версия |
|---|---:|---:|---:|---:|---:|
| После загрузки | 10 | 6 | 2 | 96,67% | 1 |
| После фильтра `20000 <= revenue <= 90000` | 8 | 6 | 1 | 97,92% | 2 |

Для отфильтрованного профиля `revenue`: минимум 24000, максимум 90000. Одна из двух строк с пропуском (id 1010) не попадает в диапазон, поэтому остаётся один пустой `discount` у id 1003.

Ожидаемые значения: [`assets/expected_output.txt`](assets/expected_output.txt). Файл содержит расчётный эталон, не фактический протокол запуска.

## 8. Сборка и запуск

```powershell
dotnet build .\Lab13_DatasetAnalysis\Lab13_DatasetAnalysis.csproj
dotnet run --project .\Lab13_DatasetAnalysis\Lab13_DatasetAnalysis.csproj
```

Нужен .NET 8 SDK. Можно использовать `START_PROJECT.bat`.

## 9. Структура проекта

```text
Lab13_DatasetAnalysis/
├── CQRS/
│   ├── Commands/DatasetCommands.cs
│   ├── Queries/DatasetQueries.cs
│   ├── Stores/DatasetStores.cs
│   ├── DatasetCommandService.cs
│   ├── DatasetQueryService.cs
│   └── DatasetProjection.cs
├── UML/
├── assets/
├── Program.cs
└── README.md
```

## 10. Вывод

CQRS разделяет ответственность за чтение и изменение. Write model хранит исходное состояние таблицы, а read model предоставляет заранее рассчитанную сводку. Даже в простом приложении это помогает не смешивать запросы интерфейса с командами, изменяющими данные.

## Источники

1. Николаев Е. И. *Паттерны проектирования: методические указания к лабораторным занятиям*. СКФУ, 2026. С. 4–5, 7–10, 23.
2. Fowler M. CQRS. https://martinfowler.com/bliki/CQRS.html.
3. Microsoft Learn. Документация C# и .NET: https://learn.microsoft.com/dotnet/.
