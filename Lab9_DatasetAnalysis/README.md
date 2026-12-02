# Лабораторная работа №9. Поведенческие паттерны «Посредник» и «Снимок» — вариант 13

**Дисциплина:** Паттерны проектирования  
**Темы:** Mediator (Посредник), Memento (Снимок)  
**Вариант:** 13  
**Предметная область:** «Интерактивный анализ набора данных»  
**Направление подготовки:** 09.03.04 «Программная инженерия»  
**Платформа:** C# 12 / .NET 8

---

## Цель работы

Изучить паттерны **«Посредник» (Mediator)** и **«Снимок» (Memento)** и применить их для координации взаимодействия компонентов аналитического приложения и восстановления состояния набора данных после изменения.

## Задание

Разработать приложение предметной области варианта 13 с использованием паттернов Mediator и Memento. Панели анализа должны взаимодействовать через единый объект-посредник, а предыдущее состояние данных должно сохраняться до выполнения изменяющей операции и восстанавливаться по команде отмены.

## Назначение решения

В интерактивном анализаторе несколько компонентов могут отображать одно состояние данных: панель фильтрации формирует запрос, панель сводки показывает агрегированные показатели, панель активности отображает журнал событий. Если панели напрямую обращаются друг к другу, зависимости становятся плотными: изменение одной панели требует учитывать остальные.

`AnalysisMediator` становится центральной точкой координации. Панель фильтра обращается только к посреднику. Тот сохраняет снимок, вызывает операцию в `AnalysisSession` и обновляет зарегистрированные панели. Паттерн Memento позволяет вернуть набор к состоянию до фильтрации без раскрытия внутренней реализации сохранённого состояния.

## 1. Архитектура решения

| Роль | Класс / интерфейс | Назначение |
|---|---|---|
| Mediator | `AnalysisMediator` | Координирует панели, хранит стек отмены и публикует результаты. |
| Colleague | `FilterPanel` | Передаёт запрос фильтрации посреднику. |
| Colleague | `SummaryPanel` | Получает обновлённый аналитический отчёт. |
| Colleague | `ActivityPanel` | Получает сообщения о действиях и хранит историю. |
| Originator | `AnalysisSession` | Владеет текущим набором, создаёт снимок и восстанавливает его. |
| Memento | `DatasetMemento` | Хранит закрытое состояние, описание и время создания снимка. |
| Client | `Program.cs` | Создаёт компоненты и запускает сценарий. |

### UML-диаграмма классов

![UML-диаграмма паттернов Mediator и Memento](UML/mediator_memento.png)

Исходный файл: [`UML/mediator_memento.dot`](UML/mediator_memento.dot).

На диаграмме `FilterPanel` связан с `AnalysisMediator`, а не напрямую с `SummaryPanel` или `ActivityPanel`. Посредник координирует `AnalysisSession`, панели и стек снимков. `AnalysisSession` создаёт `DatasetMemento`, а `AnalysisMediator` сохраняет его перед изменением и использует при отмене.

### Последовательность фильтрации и отмены

```mermaid
sequenceDiagram
    actor User as Program / пользователь
    participant Filter as FilterPanel
    participant Mediator as AnalysisMediator
    participant Session as AnalysisSession
    participant Memento as DatasetMemento
    participant Summary as SummaryPanel
    participant Activity as ActivityPanel
    User->>Filter: Submit(NumericFilter)
    Filter->>Mediator: ApplyFilter(filter)
    Mediator->>Session: CreateMemento(description)
    Session-->>Mediator: Memento
    Mediator->>Mediator: Push(snapshot)
    Mediator->>Session: ApplyFilter(filter)
    Mediator->>Session: CreateReport()
    Mediator->>Summary: Refresh(report)
    Mediator->>Activity: Add(message)
    User->>Mediator: Undo()
    Mediator->>Mediator: Pop(snapshot)
    Mediator->>Session: Restore(snapshot)
    Mediator->>Session: CreateReport()
    Mediator->>Summary: Refresh(report)
    Mediator->>Activity: Add(restore message)
```

## 2. Паттерн «Посредник» (Mediator)

`AnalysisMediator` хранит ссылки на зарегистрированные панели и на сессию анализа. `FilterPanel` не знает о существовании двух остальных панелей: она только передаёт `NumericFilter` посреднику.

Ключевой метод обработки запроса:

```csharp
public void ApplyFilter(NumericFilter filter)
{
    _undo.Push(_session.CreateMemento("До фильтра " + filter.ColumnName));
    _session.ApplyFilter(filter);
    Publish("Применён фильтр " + filter.ColumnName +
        $" [{filter.Minimum}; {filter.Maximum}].");
}
```

`Publish()` формирует актуальный отчёт и передаёт его панели сводки, после чего добавляет сообщение в панель активности:

```csharp
private void Publish(string message)
{
    _summaryPanel?.Refresh(_session.CreateReport());
    _activityPanel?.Add(message);
}
```

Файл: [`Mediator/AnalysisMediator.cs`](Mediator/AnalysisMediator.cs).

### Коллеги

- `FilterPanel.Submit(filter)` вызывает `AnalysisMediator.ApplyFilter(filter)`.
- `SummaryPanel.Refresh(report)` сохраняет последний `AnalysisReport` и выводит количество строк и заполненность.
- `ActivityPanel.Add(message)` добавляет сообщение в собственный список и выводит его в консоль.

Реализация панелей: [`Mediator/AnalysisPanels.cs`](Mediator/AnalysisPanels.cs).

## 3. Паттерн «Снимок» (Memento)

`AnalysisSession` является создателем снимка (Originator). Перед фильтрацией он создаёт `DatasetMemento`, содержащий ссылку на сохранённый `TabularDataset`, идентификатор владельца, описание и время создания.

```csharp
public DatasetMemento CreateMemento(string description) =>
    new(_ownerId, Dataset, description);

public void Restore(DatasetMemento memento)
{
    ArgumentNullException.ThrowIfNull(memento);
    if (memento.OwnerId != _ownerId)
        throw new InvalidOperationException(
            "Снимок создан другим сеансом анализа.");
    Dataset = memento.SavedDataset;
}
```

Файл: [`Memento/AnalysisSession.cs`](Memento/AnalysisSession.cs).

Внутренние свойства `OwnerId` и `SavedDataset`, а также конструктор `DatasetMemento` имеют модификатор `internal`. Это не позволяет клиентским панелям самостоятельно изменять сохранённое состояние. Проверка `OwnerId` защищает сессию от восстановления снимка, созданного другой сессией анализа.

`AnalysisMediator.Undo()` извлекает последний снимок из стека, восстанавливает набор и повторно публикует обновления панелей:

```csharp
public bool Undo()
{
    if (_undo.Count == 0) return false;
    var snapshot = _undo.Pop();
    _session.Restore(snapshot);
    Publish("Восстановлен снимок: " + snapshot.Description + ".");
    return true;
}
```

## 4. Демонстрационный сценарий

В `Program.cs` выполняется следующая последовательность:

1. загружается исходный набор данных;
2. создаётся `AnalysisSession`;
3. создаётся посредник и регистрируются `SummaryPanel` и `ActivityPanel`;
4. `FilterPanel` передаёт запрос фильтрации `revenue` от 50 000 до 100 000;
5. посредник создаёт снимок, применяет фильтр и уведомляет панели;
6. вызывается `Undo()`, состояние восстанавливается, сводка и журнал активности обновляются.

Фрагмент клиентского кода:

```csharp
var session = new AnalysisSession(source);
var mediator = new AnalysisMediator(session);
var summary = new SummaryPanel();
var activity = new ActivityPanel();
mediator.Register(summary);
mediator.Register(activity);
var filterPanel = new FilterPanel(mediator);

filterPanel.Submit(new NumericFilter("revenue", 50000, 100000));
mediator.Undo();
```

## 5. Результат и контрольные значения

На исходном наборе 10 строк. Условию `revenue` от 50 000 до 100 000 соответствуют 4 строки. После фильтрации панель сводки получает отчёт по 4 строкам с заполненностью 95,83%. После восстановления снимка исходные 10 строк и заполненность 96,67% возвращаются.

Пример ожидаемого вывода:

```text
ЛАБОРАТОРНАЯ №9. ПОСРЕДНИК И СНИМОК — ВАРИАНТ 13
Исходное состояние: 10 строк.
[SummaryPanel] 4 строк; заполненность 95.83%.
[ActivityPanel] Применён фильтр revenue [50000; 100000].
После запроса панели фильтра: 4 строк.
[SummaryPanel] 10 строк; заполненность 96.67%.
[ActivityPanel] Восстановлен снимок: До фильтра revenue.
После восстановления снимка: 10 строк.
Сообщений в панели активности: 2.
```

Полный контрольный вывод находится в [`assets/expected_output.txt`](assets/expected_output.txt).

## 6. Структура проекта

```text
Lab9_DatasetAnalysis/
├── Mediator/
│   ├── AnalysisMediator.cs
│   └── AnalysisPanels.cs
├── Memento/
│   ├── AnalysisSession.cs
│   └── DatasetMemento.cs
├── Program.cs
├── Lab9_DatasetAnalysis.csproj
├── Lab9_DatasetAnalysis.sln
├── START_PROJECT.bat
├── BUILD_PROJECT.bat
├── run.ps1
├── UML/
│   ├── mediator_memento.png
│   └── mediator_memento.dot
├── assets/
│   └── expected_output.txt
└── Reports/
    ├── ЛР9_Вариант13_Mediator_Memento.docx
    └── ЛР9_Вариант13_Mediator_Memento.pdf
```

Общая табличная модель, `NumericFilter` и `DatasetAnalyzer` расположены в [`../Shared/DataLensPatterns.Core`](../Shared/DataLensPatterns.Core/). Набор данных находится в [`../datasets`](../datasets/).

## 7. Технологии и запуск

- C# 12, .NET 8;
- `Stack<DatasetMemento>` для истории состояний;
- взаимодействие компонентов через объект-посредник;
- инкапсуляция снимка сессией-владельцем;
- общая библиотека `DataLensPatterns.Core`;
- сторонние NuGet-пакеты не требуются.

Необходим **.NET 8 SDK**. Из корня репозитория:

```powershell
dotnet --version
dotnet build .\Lab9_DatasetAnalysis\Lab9_DatasetAnalysis.csproj
dotnet run --project .\Lab9_DatasetAnalysis\Lab9_DatasetAnalysis.csproj
```

Также доступны `START_PROJECT.bat`, `BUILD_PROJECT.bat`, `run.ps1` и решение `Lab9_DatasetAnalysis.sln`.

## 8. Что подтверждает применение паттернов

**Mediator:** коллеги не обращаются друг к другу; запрос фильтрации поступает через `AnalysisMediator`; посредник централизованно обновляет зарегистрированные панели.

**Memento:** снимок создаётся до изменения; его внутреннее состояние закрыто для внешних участников; снимок связан с конкретным экземпляром `AnalysisSession`; `Undo()` восстанавливает предыдущую таблицу и повторно синхронизирует панели.

**Вывод:** сочетание Mediator и Memento уменьшает связанность интерфейсных компонентов и обеспечивает восстановление данных без раскрытия деталей состояния сессии.

---

**Отчёт:** [`Reports/ЛР9_Вариант13_Mediator_Memento.pdf`](Reports/ЛР9_Вариант13_Mediator_Memento.pdf) · [DOCX](Reports/ЛР9_Вариант13_Mediator_Memento.docx)
