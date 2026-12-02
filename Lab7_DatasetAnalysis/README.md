# Лабораторная работа №7. Поведенческие паттерны «Команда» и «Итератор» — вариант 13

**Дисциплина:** Паттерны проектирования  
**Темы:** Command (Команда), Iterator (Итератор)  
**Вариант:** 13  
**Предметная область:** «Интерактивный анализ набора данных»  
**Направление подготовки:** 09.03.04 «Программная инженерия»  
**Платформа:** C# 12 / .NET 8

---

## Цель работы

Изучить поведенческие паттерны **«Команда» (Command)** и **«Итератор» (Iterator)** и применить их для выполнения обратимых операций над таблицей и последовательного обхода её строк без раскрытия внутреннего устройства коллекции.

## Задание

Разработать приложение предметной области варианта 13 с использованием паттернов «Команда» и «Итератор». В решении должны быть инкапсулированы операции над набором данных, предусмотрена отмена выполненных команд и реализован контролируемый обход строк.

## Назначение решения

При интерактивном анализе пользователь меняет представление набора: фильтрует записи, сортирует строки и просматривает отдельные результаты. Если логика каждой операции напрямую размещена в интерфейсе или вызывающем коде, история действий и отмена изменений усложняются.

В этой работе каждая операция представлена самостоятельным объектом-командой. `CommandInvoker` выполняет команду и сохраняет её в стеке истории. Команды хранят состояние, необходимое для отмены. Для перебора строк используется собственный итератор `DatasetRowIterator`, который скрывает индекс и исходную коллекцию от клиентского кода.

## 1. Архитектура решения

| Роль | Класс / интерфейс | Ответственность |
|---|---|---|
| Command | `ICommand` | Контракт `Execute()`, `Undo()` и имени операции. |
| ConcreteCommand | `FilterDatasetCommand` | Применяет числовой фильтр и сохраняет исходный набор. |
| ConcreteCommand | `SortDatasetCommand` | Сортирует по столбцу и сохраняет состояние до сортировки. |
| Invoker | `CommandInvoker` | Выполняет команды, ведёт стек и вызывает отмену. |
| Receiver | `DatasetWorkspace` | Хранит текущий `TabularDataset` и заменяет его. |
| Iterator | `DatasetRowIterator` | Реализует последовательное перемещение по строкам. |
| Aggregate | `DatasetRowCollection` | Предоставляет итератор для коллекции строк. |
| Client | `Program.cs` | Создаёт команды и использует итератор. |

### UML-диаграмма классов

![UML-диаграмма паттернов Command и Iterator](UML/command_iterator.png)

Исходная диаграмма: [`UML/command_iterator.dot`](UML/command_iterator.dot).

Верхняя часть диаграммы иллюстрирует паттерн Command: инициатор хранит объекты `ICommand`, а конкретные команды изменяют получателя `DatasetWorkspace`. Нижняя часть показывает Iterator: коллекция создаёт `DatasetRowIterator`, который последовательно выдаёт строки.

### Сценарий взаимодействия

```mermaid
sequenceDiagram
    actor Client as Program
    participant Invoker as CommandInvoker
    participant Filter as FilterDatasetCommand
    participant Sort as SortDatasetCommand
    participant Workspace as DatasetWorkspace
    participant Rows as DatasetRowCollection
    participant Iterator as DatasetRowIterator
    Client->>Invoker: Execute(Filter)
    Invoker->>Filter: Execute()
    Filter->>Workspace: Replace(filtered)
    Invoker->>Invoker: Push(Filter)
    Client->>Invoker: Execute(Sort)
    Invoker->>Sort: Execute()
    Sort->>Workspace: Replace(sorted)
    Invoker->>Invoker: Push(Sort)
    Client->>Rows: GetEnumerator()
    Rows-->>Client: Iterator
    loop Для каждой отображаемой строки
        Client->>Iterator: MoveNext()
        Iterator-->>Client: Current row
    end
    Client->>Invoker: Undo()
    Invoker->>Sort: Undo()
    Sort->>Workspace: Restore(before sort)
    Client->>Invoker: Undo()
    Invoker->>Filter: Undo()
    Filter->>Workspace: Restore(before filter)
```

## 2. Паттерн «Команда» (Command)

Паттерн превращает запрос на выполнение действия в отдельный объект. Благодаря этому операция может храниться, передаваться, журналироваться и отменяться независимо от места её вызова.

### Контракт команды

```csharp
public interface ICommand
{
    string Name { get; }
    void Execute();
    void Undo();
}
```

Файл: [`Command/ICommand.cs`](Command/ICommand.cs).

### Получатель — DatasetWorkspace

`DatasetWorkspace` хранит текущий набор в свойстве `Current`. Команды не управляют файловой системой и не обращаются к пользовательскому интерфейсу — они изменяют состояние получателя через метод `Replace()`.

```csharp
public sealed class DatasetWorkspace
{
    public TabularDataset Current { get; private set; }

    public DatasetWorkspace(TabularDataset initial) =>
        Current = initial ?? throw new ArgumentNullException(nameof(initial));

    public void Replace(TabularDataset dataset) =>
        Current = dataset ?? throw new ArgumentNullException(nameof(dataset));
}
```

Файл: [`Command/DatasetWorkspace.cs`](Command/DatasetWorkspace.cs).

### Конкретная команда фильтрации

`FilterDatasetCommand` запоминает ссылку на состояние до изменения, применяет `DatasetAnalyzer.FilterNumeric()` и устанавливает результат в рабочую область. При вызове `Undo()` исходная таблица возвращается обратно.

```csharp
public void Execute()
{
    var before = _workspace.Current;
    _before = before;
    _after = _analyzer.FilterNumeric(before, _filter);
    _workspace.Replace(_after);
}

public void Undo()
{
    if (_before is null)
        throw new InvalidOperationException("Команда ещё не была выполнена.");
    _workspace.Replace(_before);
}
```

Файл: [`Command/FilterDatasetCommand.cs`](Command/FilterDatasetCommand.cs).

Аналогично устроена `SortDatasetCommand`: она проверяет наличие столбца, сортирует числовые значения как числа, а не как строки, и сохраняет исходный `TabularDataset` для отмены. Порядок сортировки задаётся параметром `descending`.

### Инициатор и история команд

`CommandInvoker` вызывает `Execute()` и только после успешного выполнения помещает команду в стек. Отмена извлекает последнюю операцию и обращается к её `Undo()` — таким образом реализуется принцип LIFO (последней отменяется последняя выполненная команда).

```csharp
public void Execute(ICommand command)
{
    ArgumentNullException.ThrowIfNull(command);
    command.Execute();
    _history.Push(command);
    Console.WriteLine($"[Command] Выполнено: {command.Name}");
}

public bool Undo()
{
    if (_history.Count == 0) return false;
    var command = _history.Pop();
    command.Undo();
    Console.WriteLine($"[Command] Отменено: {command.Name}");
    return true;
}
```

Файл: [`Command/CommandInvoker.cs`](Command/CommandInvoker.cs).

## 3. Паттерн «Итератор» (Iterator)

Итератор предоставляет последовательный доступ к элементам коллекции, не раскрывая способ хранения элементов. В данной работе коллекция строк представлена `DatasetRowCollection`, а позиция обхода хранится внутри `DatasetRowIterator`.

Ключевые части реализации:

```csharp
public IReadOnlyDictionary<string, string?> Current =>
    _position >= 0 && _position < _rows.Count
        ? _rows[_position]
        : throw new InvalidOperationException("Итератор находится вне коллекции.");

public bool MoveNext()
{
    if (_position < _rows.Count) _position++;
    return _position < _rows.Count;
}

public void Reset() => _position = -1;
```

Файл: [`Iterator/DatasetRowIterator.cs`](Iterator/DatasetRowIterator.cs).

`DatasetRowCollection.GetEnumerator()` создаёт новый итератор. Поэтому несколько независимых клиентов могут обходить одну коллекцию со своими позициями. Клиентский код работает с `MoveNext()` и `Current`, а не с внутренним индексом.

## 4. Демонстрационный сценарий

В `Program.cs` выполняется последовательность:

1. загрузить исходный CSV и создать `DatasetWorkspace`;
2. выполнить фильтр по `revenue` в диапазоне от 20 000 до 90 000 включительно;
3. отсортировать отфильтрованные строки по `revenue` по убыванию;
4. получить итератор и вывести первые три строки;
5. отменить сортировку;
6. отменить фильтрацию;
7. проверить, что стек истории пуст.

Основной код создания команд:

```csharp
var workspace = new DatasetWorkspace(dataset);
var invoker = new CommandInvoker();

invoker.Execute(new FilterDatasetCommand(
    workspace, new NumericFilter("revenue", 20000, 90000)));
invoker.Execute(new SortDatasetCommand(
    workspace, "revenue", descending: true));

var rows = new DatasetRowCollection(workspace.Current.Rows);
using var iterator = rows.GetEnumerator();
while (iterator.MoveNext())
{
    var row = iterator.Current;
    Console.WriteLine($"{row["id"]}: {row["product"]} / {row["region"]} / {row["revenue"]}");
}
```

Полная демонстрация ограничивает вывод первыми тремя строками, чтобы консольный результат оставался компактным.

## 5. Результат и контрольные значения

Исходный демонстрационный CSV содержит 10 записей. Фильтр `revenue` от 20 000 до 90 000 включает 8 записей. После сортировки по убыванию первые три значения выручки равны 90 000, 85 000 и 68 000.

Пример ожидаемого вывода:

```text
ЛАБОРАТОРНАЯ №7. КОМАНДА И ИТЕРАТОР — ВАРИАНТ 13
Исходный набор: 10 строк.
После фильтра: 8 строк.
После сортировки: 8 строк; первая выручка=90000.

[Iterator] Последовательный обход первых трёх строк:
1004: Laptop / East / 90000
1001: Keyboard / North / 85000
1007: Monitor / East / 68000
После отмены сортировки: 8 строк.
После отмены фильтра: 10 строк.
Команд осталось в истории: 0.
```

Полный вывод сохранён в [`assets/expected_output.txt`](assets/expected_output.txt).

## 6. Структура проекта

```text
Lab7_DatasetAnalysis/
├── Command/
│   ├── ICommand.cs
│   ├── CommandInvoker.cs
│   ├── DatasetWorkspace.cs
│   ├── FilterDatasetCommand.cs
│   └── SortDatasetCommand.cs
├── Iterator/
│   └── DatasetRowIterator.cs
├── Program.cs
├── Lab7_DatasetAnalysis.csproj
├── Lab7_DatasetAnalysis.sln
├── START_PROJECT.bat
├── BUILD_PROJECT.bat
├── run.ps1
├── UML/
│   ├── command_iterator.png
│   └── command_iterator.dot
├── assets/
│   └── expected_output.txt
└── Reports/
    ├── ЛР7_Вариант13_Command_Iterator.docx
    └── ЛР7_Вариант13_Command_Iterator.pdf
```

Общие типы `TabularDataset`, `NumericFilter`, CSV-загрузчик и анализатор находятся в [`../Shared/DataLensPatterns.Core`](../Shared/DataLensPatterns.Core/). Данные расположены в [`../datasets`](../datasets/).

## 7. Технологии и запуск

- C# 12, .NET 8;
- `Stack<ICommand>` для хранения истории;
- `IEnumerator<T>` / `IEnumerable<T>` для обхода строк;
- общая библиотека `DataLensPatterns.Core`;
- без сторонних NuGet-пакетов.

Необходим **.NET 8 SDK**. Из корня репозитория:

```powershell
dotnet --version
dotnet build .\Lab7_DatasetAnalysis\Lab7_DatasetAnalysis.csproj
dotnet run --project .\Lab7_DatasetAnalysis\Lab7_DatasetAnalysis.csproj
```

Также доступны `START_PROJECT.bat`, `BUILD_PROJECT.bat`, `run.ps1` и решение `Lab7_DatasetAnalysis.sln`.

## 8. Что подтверждает применение паттернов

**Command:** команды реализуют общий интерфейс; операции фильтрации и сортировки инкапсулированы в отдельных классах; инициатор хранит их в стеке; отмена восстанавливает состояние, существовавшее до операции.

**Iterator:** коллекция предоставляет объект-итератор; итератор инкапсулирует позицию; клиент перебирает строки через `MoveNext()` и `Current`, не управляя индексом напрямую.

**Вывод:** применение Command упрощает расширение списка операций и реализацию отмены, а Iterator отделяет алгоритм обхода от структуры хранения табличных строк.

---

**Отчёт:** [`Reports/ЛР7_Вариант13_Command_Iterator.pdf`](Reports/ЛР7_Вариант13_Command_Iterator.pdf) · [DOCX](Reports/ЛР7_Вариант13_Command_Iterator.docx)
