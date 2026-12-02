# Лабораторная работа №10. Поведенческие паттерны «Наблюдатель» и «Состояние» — вариант 13

**Дисциплина:** Паттерны проектирования  
**Темы:** Observer (Наблюдатель), State (Состояние)  
**Вариант:** 13  
**Предметная область:** «Интерактивный анализ набора данных»  
**Направление подготовки:** 09.03.04 «Программная инженерия»  
**Платформа:** C# 12 / .NET 8

---

## Цель работы

Изучить поведенческие паттерны **«Наблюдатель» (Observer)** и **«Состояние» (State)** и применить их для управления этапами аналитического процесса и оповещения независимых подписчиков о переходах между состояниями.

## Задание

Разработать приложение предметной области варианта 13 с использованием паттернов Observer и State. Рабочий процесс должен менять поведение в зависимости от текущего состояния, а зарегистрированные наблюдатели должны получать уведомления о переходах и самостоятельно обрабатывать события.

## Назначение решения

Аналитический процесс проходит несколько этапов: ожидание запуска, обработка данных, завершение либо ошибка. Если хранить все условия переходов в одном большом методе, добавление новых состояний усложняет логику. Если же каждый компонент самостоятельно опрашивает статус процесса, возникает лишняя связанность.

`AnalysisWorkflow` реализует роль контекста State и источника событий Observer. Поведение запуска делегируется текущему объекту `IAnalysisState`. При переходе контекста создаётся `AnalysisEvent`, который передаётся всем подписчикам. Консольный наблюдатель отображает сообщения, а статистический — подсчитывает количество переходов и успешных завершений.

## 1. Архитектура решения

| Роль | Класс / интерфейс | Назначение |
|---|---|---|
| Context / Subject | `AnalysisWorkflow` | Хранит состояние и данные, выполняет анализ, подписывает наблюдателей и рассылает события. |
| State | `IAnalysisState` | Контракт состояния: имя и действие `Start(workflow)`. |
| ConcreteState | `ReadyState` | При запуске переводит процесс к обработке. |
| ConcreteState | `ProcessingState` | Выполняет аналитическую операцию. |
| ConcreteState | `CompletedState` | Разрешает повторный запуск. |
| ConcreteState | `FailedState` | Определяет поведение для процесса после ошибки. |
| Observer | `IAnalysisObserver` | Контракт обработчика события. |
| ConcreteObserver | `ConsoleAnalysisObserver` | Выводит переходы в консоль. |
| ConcreteObserver | `AnalysisStatisticsObserver` | Считает переходы и число завершённых анализов. |
| Event | `AnalysisEvent` | Хранит предыдущее/новое состояние, сообщение и время события. |

### UML-диаграмма классов

![UML-диаграмма паттернов Observer и State](UML/observer_state.png)

Исходный файл: [`UML/observer_state.dot`](UML/observer_state.dot).

На диаграмме показаны два независимых взаимодействия. В части State контекст ссылается на интерфейс `IAnalysisState`, а конкретные состояния реализуют этот интерфейс. В части Observer контекст хранит коллекцию `IAnalysisObserver` и уведомляет подписчиков о созданном `AnalysisEvent`.

### Диаграмма состояний рабочего процесса

```mermaid
stateDiagram-v2
    [*] --> Ready
    Ready --> Processing: Start()
    Processing --> Completed: Анализ успешен
    Processing --> Failed: Исключение при анализе
    Completed --> Processing: Повторный Start()
    Failed --> Processing: Повторный Start()
```

### Рассылка события

```mermaid
sequenceDiagram
    actor Client as Program
    participant Workflow as AnalysisWorkflow
    participant State as IAnalysisState
    participant Analyzer as DatasetAnalyzer
    participant Console as ConsoleAnalysisObserver
    participant Stats as AnalysisStatisticsObserver
    Client->>Workflow: Run()
    Workflow->>State: Start(workflow)
    State->>Workflow: BeginProcessing()
    Workflow->>Workflow: TransitionTo(Processing)
    Workflow-->>Console: Update(AnalysisEvent)
    Workflow-->>Stats: Update(AnalysisEvent)
    Workflow->>Workflow: ExecuteAnalysis()
    Workflow->>Analyzer: Analyze(Dataset)
    Analyzer-->>Workflow: AnalysisReport
    Workflow->>Workflow: TransitionTo(Completed)
    Workflow-->>Console: Update(AnalysisEvent)
    Workflow-->>Stats: Update(AnalysisEvent)
```

## 2. Паттерн «Состояние» (State)

Контекст `AnalysisWorkflow` хранит текущий объект `_state` типа `IAnalysisState`. Вызов `Run()` не содержит условий вида `if (state == ...)`: он просто передаёт управление текущему состоянию.

```csharp
public AnalysisReport? Run()
{
    _state.Start(this);
    return LastReport;
}
```

Файл: [`State/AnalysisWorkflow.cs`](State/AnalysisWorkflow.cs).

### Контракт состояния

```csharp
public interface IAnalysisState
{
    string Name { get; }
    void Start(AnalysisWorkflow workflow);
}
```

Файл: [`State/IAnalysisState.cs`](State/IAnalysisState.cs).

### Конкретные состояния

- `ReadyState.Start()` вызывает `BeginProcessing()`.
- `ProcessingState.Start()` вызывает `ExecuteAnalysis()`.
- `CompletedState.Start()` допускает повторный запуск через `BeginProcessing()`.
- `FailedState.Start()` также позволяет повторную попытку.

Пример реализации начального состояния:

```csharp
public sealed class ReadyState : IAnalysisState
{
    public string Name => "Ready";
    public void Start(AnalysisWorkflow workflow) =>
        workflow.BeginProcessing();
}
```

Файл: [`State/AnalysisStates.cs`](State/AnalysisStates.cs).

`BeginProcessing()` переводит контекст в `ProcessingState`, публикует событие и передаёт управление новому состоянию. `ExecuteAnalysis()` вызывает `DatasetAnalyzer.Analyze()`. При успехе устанавливается `CompletedState`, при исключении — `FailedState`.

## 3. Паттерн «Наблюдатель» (Observer)

`AnalysisWorkflow` выступает издателем (Subject). Методы `Subscribe()` и `Unsubscribe()` добавляют и удаляют подписчиков. Перед уведомлением список копируется через `ToArray()`, поэтому обход выполняется по стабильному снимку списка наблюдателей.

```csharp
public void Subscribe(IAnalysisObserver observer)
{
    ArgumentNullException.ThrowIfNull(observer);
    if (!_observers.Contains(observer)) _observers.Add(observer);
}

public void Unsubscribe(IAnalysisObserver observer) =>
    _observers.Remove(observer);
```

Для каждого перехода создаётся событие:

```csharp
private void TransitionTo(IAnalysisState next, string message)
{
    var previous = _state.Name;
    _state = next;
    var notification = new AnalysisEvent(
        previous, _state.Name, message, DateTimeOffset.Now);

    foreach (var observer in _observers.ToArray())
        observer.Update(notification);
}
```

Файл: [`State/AnalysisWorkflow.cs`](State/AnalysisWorkflow.cs).

### Контракт события и наблюдателя

`AnalysisEvent` содержит `PreviousState`, `CurrentState`, текстовое сообщение и время возникновения события. Подписчик получает готовый объект уведомления и самостоятельно решает, как его использовать.

```csharp
public sealed record AnalysisEvent(
    string PreviousState,
    string CurrentState,
    string Message,
    DateTimeOffset OccurredAt);

public interface IAnalysisObserver
{
    void Update(AnalysisEvent notification);
}
```

Файл: [`Observer/AnalysisEvent.cs`](Observer/AnalysisEvent.cs).

### Конкретные наблюдатели

`ConsoleAnalysisObserver` выводит переходы в консоль. `AnalysisStatisticsObserver` не зависит от консольного формата: он увеличивает счётчик событий и отдельно учитывает переходы в `Completed`.

```csharp
public void Update(AnalysisEvent notification)
{
    TransitionCount++;
    if (notification.CurrentState == "Completed")
        CompletedCount++;
}
```

Файл: [`Observer/Observers.cs`](Observer/Observers.cs).

## 4. Демонстрационный сценарий

В `Program.cs` создаются два наблюдателя и подписываются на `AnalysisWorkflow`. Первый запуск проходит через `Ready → Processing → Completed`. Затем консольный наблюдатель отписывается, и выполняется повторный запуск. Статистический наблюдатель остаётся подписанным и продолжает собирать события, хотя сообщения больше не печатаются консольным наблюдателем.

```csharp
var workflow = new AnalysisWorkflow(dataset);
var consoleObserver = new ConsoleAnalysisObserver();
var statisticsObserver = new AnalysisStatisticsObserver();
workflow.Subscribe(consoleObserver);
workflow.Subscribe(statisticsObserver);

var report = workflow.Run();
workflow.Unsubscribe(consoleObserver);
workflow.Run();

Console.WriteLine(
    $"Статистика наблюдателя: переходов={statisticsObserver.TransitionCount}, " +
    $"завершённых анализов={statisticsObserver.CompletedCount}.");
```

## 5. Результат и контрольные значения

При первом запуске создаются два перехода: `Ready → Processing` и `Processing → Completed`. После отписки консольного наблюдателя повторный запуск генерирует ещё два события. Поэтому статистический наблюдатель фиксирует **4 перехода** и **2 завершённых анализа**, а консольный наблюдатель отображает только события первого запуска.

Пример ожидаемого вывода:

```text
ЛАБОРАТОРНАЯ №10. НАБЛЮДАТЕЛЬ И СОСТОЯНИЕ — ВАРИАНТ 13
Начальное состояние: Ready.
[Observer] Ready -> Processing: Запущена обработка набора данных.
[Observer] Processing -> Completed: Анализ завершён: 10 строк, заполненность 96.67%.
Текущее состояние: Completed; строк в отчёте: 10.
Повторный запуск завершён. Состояние: Completed.
Статистика наблюдателя: переходов=4, завершённых анализов=2.
```

Полный контрольный вывод: [`assets/expected_output.txt`](assets/expected_output.txt).

## 6. Структура проекта

```text
Lab10_DatasetAnalysis/
├── Observer/
│   ├── AnalysisEvent.cs
│   └── Observers.cs
├── State/
│   ├── IAnalysisState.cs
│   ├── AnalysisStates.cs
│   └── AnalysisWorkflow.cs
├── Program.cs
├── Lab10_DatasetAnalysis.csproj
├── Lab10_DatasetAnalysis.sln
├── START_PROJECT.bat
├── BUILD_PROJECT.bat
├── run.ps1
├── UML/
│   ├── observer_state.png
│   └── observer_state.dot
├── assets/
│   └── expected_output.txt
└── Reports/
    ├── ЛР10_Вариант13_Observer_State.docx
    └── ЛР10_Вариант13_Observer_State.pdf
```

Модель данных и аналитический сервис используются из [`../Shared/DataLensPatterns.Core`](../Shared/DataLensPatterns.Core/), демонстрационные файлы расположены в [`../datasets`](../datasets/).

## 7. Технологии и запуск

- C# 12, .NET 8;
- интерфейсы и полиморфизм для смены поведения;
- список подписчиков `List<IAnalysisObserver>`;
- событие предметной области `AnalysisEvent`;
- общая библиотека `DataLensPatterns.Core`;
- сторонние NuGet-пакеты не требуются.

Необходим **.NET 8 SDK**. Из корня репозитория:

```powershell
dotnet --version
dotnet build .\Lab10_DatasetAnalysis\Lab10_DatasetAnalysis.csproj
dotnet run --project .\Lab10_DatasetAnalysis\Lab10_DatasetAnalysis.csproj
```

Также доступны `START_PROJECT.bat`, `BUILD_PROJECT.bat`, `run.ps1` и решение `Lab10_DatasetAnalysis.sln`.

## 8. Что подтверждает применение паттернов

**State:** контекст хранит ссылку на интерфейс состояния; каждое конкретное состояние реализует собственный метод `Start()`; переход меняет объект состояния, а не требует переписывать клиентский код.

**Observer:** издатель хранит список подписчиков; предусмотрены регистрация и отписка; уведомления содержат данные о переходе; разные наблюдатели обрабатывают одно событие по-разному.

**Вывод:** State структурирует поведение процесса по этапам, а Observer отделяет генерацию событий от реакции на них. Добавление нового наблюдателя не требует изменения алгоритма анализа, а добавление нового состояния локализуется в отдельной реализации `IAnalysisState` и соответствующем переходе.

---

**Отчёт:** [`Reports/ЛР10_Вариант13_Observer_State.pdf`](Reports/ЛР10_Вариант13_Observer_State.pdf) · [DOCX](Reports/ЛР10_Вариант13_Observer_State.docx)
