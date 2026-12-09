# Лабораторная работа № 15 — Producer–Consumer, Thread Pool и Future/Promise

**Вариант 13:** «Интерактивный анализ набора данных»  
**Стек:** C# 12, .NET 8, `System.Threading.Channels`, `Task`, `TaskCompletionSource`.

## 1. Цель работы

Распараллелить обработку строк таблицы с помощью очереди Producer–Consumer. Производитель делит данные на блоки, ограниченный канал передаёт эти блоки нескольким потребителям, а результат доступен асинхронно.

Методические указания СКФУ, лабораторная № 15 (стр. 25), перечисляют идиоматические паттерны Producer–Consumer, Thread Pool и Future/Promise. В реализации связаны все три: ограниченный канал, задачи потребителей в Thread Pool, `TaskCompletionSource` как Promise и возвращаемый `Task<PipelineResult>` как Future.

## 2. Прикладная задача

На основе `sample_sales.csv` посчитать суммарную, минимальную и максимальную выручку. Исходные строки разбиваются на блоки по три записи. До трёх потребителей параллельно обрабатывают очередь, после чего результаты блоков агрегируются.

## 3. Схема Producer–Consumer

- **Producer** формирует `AnalysisChunk` и записывает его через `WriteAsync`.
- **Channel** — ограниченная очередь. Когда она заполнена, производитель асинхронно ждёт свободного места; это backpressure.
- **Consumers** читают `ReadAllAsync` и считают статистику своего блока.
- **Aggregator** объединяет частичные суммы и границы.

```csharp
var channel = Channel.CreateBounded<AnalysisChunk>(
    new BoundedChannelOptions(workerCount * 2)
    {
        FullMode = BoundedChannelFullMode.Wait,
        SingleWriter = true,
        SingleReader = false
    });
```

Ограниченная ёмкость не позволяет производителю бесконтрольно накапливать блоки в памяти.

## 4. Thread Pool и потребители

Потребители создаются задачами `Task.Run`. .NET планирует такие задачи через Thread Pool, повторно используя рабочие потоки:

```csharp
var consumers = Enumerable.Range(0, workerCount).Select(_ => Task.Run(async () =>
{
    await foreach (var chunk in channel.Reader.ReadAllAsync(cancellationToken))
    {
        cancellationToken.ThrowIfCancellationRequested();
        processed.Add(AnalyzeChunk(chunk));
    }
})).ToArray();
```

Несколько consumers используют один канал с `SingleReader = false`. Для накопления результатов применяется `ConcurrentBag`, который допускает одновременное добавление элементов.

## 5. Future и Promise

`Task<T>` представляет операцию, результат которой появится позднее: вызывающий код может выполнить `await` и получить `PipelineResult`.

`TaskCompletionSource<T>` — Promise: объект, который позволяет коду-производителю результата сообщить, что операция успешно завершилась или завершилась ошибкой.

```csharp
var promise = new TaskCompletionSource<PipelineResult>(
    TaskCreationOptions.RunContinuationsAsynchronously);

// После завершения всех потребителей:
promise.TrySetResult(result);

// При ошибке:
promise.TrySetException(exception);

return await promise.Task;
```

Таким образом, вызывающий код не обязан знать, сколько блоков и потоков использовалось внутри конвейера.

## 6. UML-диаграмма

![UML Producer Consumer](UML/producer_consumer.png)

Graphviz: [`UML/producer_consumer.dot`](UML/producer_consumer.dot).

```mermaid
flowchart LR
    D[TabularDataset] --> P[Producer Task]
    P -->|WriteAsync| Q[(Bounded Channel)]
    Q -->|ReadAllAsync| C[Consumer Tasks / Thread Pool]
    C --> A[Aggregator]
    A -->|TrySetResult| S[TaskCompletionSource / Promise]
    S -->|await| F[Task<PipelineResult> / Future]
```

## 7. Контрольные вычисления

В CSV десять значений выручки:

```text
85000, 24000, 56000, 90000, 26000,
42000, 68000, 125000, 24500, 18000
```

Итоговые показатели:

| Показатель | Значение |
|---|---:|
| Обработано строк | 10 |
| Размер блока | 3 |
| Количество блоков | 4 (3 + 3 + 3 + 1) |
| Количество consumers | 3 |
| Сумма выручки | 558 500 |
| Минимум | 18 000 |
| Максимум | 125 000 |

Время выполнения измеряется на конкретном компьютере и не является заранее фиксированным ожидаемым значением. При таком маленьком файле параллельный вариант не обязан быть быстрее последовательного: расходы на планирование задач могут быть больше выигрыша. Цель — демонстрация структуры конвейера и корректного агрегирования.

## 8. Обработка ошибок и отмена

- Некорректное количество consumers или размер блока отклоняются до запуска.
- Отсутствие столбца `revenue` приводит к понятному исключению.
- `CancellationToken` проверяется производителем и потребителями.
- Ошибка передаётся через `TaskCompletionSource.TrySetException`; внешняя отмена — как отменённая задача через `TrySetCanceled`.
- `ChannelWriter.TryComplete` закрывает канал, чтобы consumers могли корректно завершиться.

## 9. Сборка и запуск

```powershell
dotnet build .\Lab15_DatasetAnalysis\Lab15_DatasetAnalysis.csproj
dotnet run --project .\Lab15_DatasetAnalysis\Lab15_DatasetAnalysis.csproj
```

Нужен .NET 8 SDK. Дополнительно есть `START_PROJECT.bat`.

## 10. Структура проекта

```text
Lab15_DatasetAnalysis/
├── Concurrency/
│   ├── AnalysisChunk.cs
│   └── ParallelDatasetPipeline.cs
├── UML/
├── assets/
├── Program.cs
└── README.md
```

## 11. Вывод

Producer–Consumer разделяет подготовку и обработку данных, ограниченный канал обеспечивает обратное давление, Thread Pool переиспользует рабочие потоки, а `Task` и `TaskCompletionSource` предоставляют асинхронный контракт результата. Для небольших таблиц параллелизм не гарантирует ускорения, но архитектура масштабируется на более крупные объёмы.

## Источники

1. Николаев Е. И. *Паттерны проектирования: методические указания к лабораторным занятиям*. СКФУ, 2026. С. 4–5, 7–10, 25.
2. Microsoft Learn. Channels: https://learn.microsoft.com/dotnet/core/extensions/channels.
3. Microsoft Learn. Task-based Asynchronous Pattern: https://learn.microsoft.com/dotnet/standard/asynchronous-programming-patterns/task-based-asynchronous-pattern-tap.
4. Microsoft Learn. ThreadPool: https://learn.microsoft.com/dotnet/standard/threading/the-managed-thread-pool.
