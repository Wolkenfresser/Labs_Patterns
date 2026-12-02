# Лабораторная работа №8. Поведенческий паттерн «Цепочка обязанностей» — вариант 13

**Дисциплина:** Паттерны проектирования  
**Тема:** Chain of Responsibility (Цепочка обязанностей)  
**Вариант:** 13  
**Предметная область:** «Интерактивный анализ набора данных»  
**Направление подготовки:** 09.03.04 «Программная инженерия»  
**Платформа:** C# 12 / .NET 8

---

## Цель работы

Изучить поведенческий паттерн **«Цепочка обязанностей» (Chain of Responsibility)** и применить его для организации последовательной проверки качества набора данных перед выполнением аналитических операций.

## Задание

Разработать приложение предметной области варианта 13 с использованием паттерна «Цепочка обязанностей». Несколько независимых обработчиков должны выполнять проверки, передавать контекст следующему звену и прекращать обработку, если обнаружена критическая ошибка.

## Назначение решения

Перед анализом таблицы важно убедиться, что структура набора соответствует ожидаемой, ключевые числовые поля содержат корректные значения, а полнота данных находится на приемлемом уровне. Объединение всех правил в один метод затруднило бы добавление новых проверок и изменение их порядка.

В работе каждая проверка реализована отдельным обработчиком. `DatasetQualityPipeline` формирует цепочку `RequiredColumnsHandler → RevenueValuesHandler → CompletenessHandler`. Результаты записываются в общий объект `DataQualityContext` в виде сообщений `OK`, предупреждений или ошибок.

## 1. Архитектура решения

| Роль в паттерне | Класс / интерфейс | Ответственность |
|---|---|---|
| Handler | `DataQualityHandler` | Хранит ссылку на следующий обработчик и задаёт алгоритм передачи контекста. |
| ConcreteHandler | `RequiredColumnsHandler` | Проверяет наличие обязательных столбцов. |
| ConcreteHandler | `RevenueValuesHandler` | Проверяет корректность значений `revenue`. |
| ConcreteHandler | `CompletenessHandler` | Рассчитывает заполненность и формирует предупреждение при низком показателе. |
| Request / Context | `DataQualityContext` | Хранит таблицу, диагностику и признак отклонения. |
| Client / Pipeline | `DatasetQualityPipeline` | Собирает цепочку и запускает её с начала. |
| Client | `Program.cs` | Загружает CSV и выводит диагностические сообщения. |

### UML-диаграмма классов

![UML-диаграмма Chain of Responsibility](UML/chain_of_responsibility.png)

Исходник диаграммы: [`UML/chain_of_responsibility.dot`](UML/chain_of_responsibility.dot).

На диаграмме `DatasetQualityPipeline` связан с первым обработчиком. Все конкретные обработчики наследуют `DataQualityHandler`. Базовый класс хранит `_next` и передаёт тот же контекст следующему звену, если текущая проверка не установила `IsRejected`.

### Последовательность проверок

```mermaid
flowchart TD
    A([Начало проверки]) --> B[RequiredColumnsHandler]
    B --> C{Все обязательные столбцы есть?}
    C -- Нет --> X[Reject: добавить ошибку]
    X --> Z([Набор отклонён])
    C -- Да --> D[RevenueValuesHandler]
    D --> E{Все значения revenue
числовые, конечные и >= 0?}
    E -- Нет --> Y[Reject: добавить ошибку]
    Y --> Z
    E -- Да --> F[CompletenessHandler]
    F --> G{Заполненность >= 98%?}
    G -- Да --> H[Добавить OK]
    G -- Нет --> I[Добавить предупреждение]
    H --> J([Проверки завершены])
    I --> J
```

Предупреждение о заполненности не устанавливает признак отклонения. Таким образом, низкая полнота данных может быть зафиксирована для пользователя, но не обязательно блокирует дальнейший анализ. Критические структурные и числовые ошибки останавливают цепочку.

## 2. Контекст проверки

`DataQualityContext` передаётся всем обработчикам. Он хранит исходный `TabularDataset`, список диагностических сообщений и флаг `IsRejected`. Обработчики не возвращают отдельные результаты разных типов — они дополняют общий контекст.

```csharp
public sealed class DataQualityContext
{
    public TabularDataset Dataset { get; }
    public List<string> Diagnostics { get; } = new();
    public bool IsRejected { get; private set; }

    public void Reject(string message)
    {
        Diagnostics.Add("ОШИБКА: " + message);
        IsRejected = true;
    }

    public void Warn(string message) =>
        Diagnostics.Add("ПРЕДУПРЕЖДЕНИЕ: " + message);

    public void Pass(string message) => Diagnostics.Add("OK: " + message);
}
```

Файл: [`Chain/DataQualityContext.cs`](Chain/DataQualityContext.cs).

## 3. Базовый обработчик и передача запроса

Базовый класс предоставляет два основных метода. `SetNext()` связывает текущий обработчик со следующим звеном. `Handle()` выполняет текущую проверку и передаёт контекст дальше только в том случае, если набор не отклонён.

```csharp
public DataQualityContext Handle(DataQualityContext context)
{
    ArgumentNullException.ThrowIfNull(context);
    if (context.IsRejected) return context;

    Check(context);
    return context.IsRejected || _next is null
        ? context
        : _next.Handle(context);
}
```

Файл: [`Chain/DataQualityHandler.cs`](Chain/DataQualityHandler.cs).

Метод `Check()` объявлен абстрактным. Это заставляет каждый конкретный обработчик определить собственное правило, при этом общая логика перехода по цепочке остаётся в одном месте.

## 4. Конкретные обработчики

### 4.1. RequiredColumnsHandler

Проверяет обязательное наличие столбцов `id`, `region`, `product` и `revenue`. Сравнение названий выполняется без учёта регистра. Если отсутствует хотя бы один обязательный столбец, в контекст добавляется ошибка и устанавливается `IsRejected = true`.

```csharp
private static readonly string[] Required =
    ["id", "region", "product", "revenue"];

protected override void Check(DataQualityContext context)
{
    var missing = Required
        .Where(name => !context.Dataset.Columns.Contains(
            name, StringComparer.OrdinalIgnoreCase))
        .ToArray();

    if (missing.Length > 0)
        context.Reject("Отсутствуют обязательные столбцы: " +
            string.Join(", ", missing));
    else
        context.Pass("Все обязательные столбцы присутствуют.");
}
```

### 4.2. RevenueValuesHandler

Проверяет все значения столбца `revenue`. Значение должно успешно преобразовываться в `double`, быть конечным (`double.IsFinite`) и не быть отрицательным. При наличии некорректных значений обработчик собирает номера строк и отклоняет набор.

```csharp
var raw = context.Dataset.Rows[i]["revenue"];
if (!double.TryParse(raw,
        NumberStyles.Float | NumberStyles.AllowThousands,
        CultureInfo.InvariantCulture, out var value)
    || !double.IsFinite(value) || value < 0)
{
    invalid.Add(i + 1);
}
```

### 4.3. CompletenessHandler

Рассчитывает процент заполненных ячеек относительно общего числа ячеек таблицы. По умолчанию порог равен **98%**. Если показатель ниже порога, добавляется предупреждение; если выше или равен — сообщение `OK`.

```csharp
var total = context.Dataset.Rows.Count * context.Dataset.Columns.Count;
var filled = context.Dataset.Rows.Sum(row =>
    context.Dataset.Columns.Count(c => !string.IsNullOrWhiteSpace(row[c])));
var percent = total == 0 ? 100 : 100.0 * filled / total;

if (percent < _warningThreshold)
    context.Warn($"Заполненность {percent:F2}% ниже порога {_warningThreshold:F2}%.");
else
    context.Pass($"Заполненность {percent:F2}% соответствует порогу {_warningThreshold:F2}%.");
```

Все три обработчика находятся в [`Chain/QualityHandlers.cs`](Chain/QualityHandlers.cs).

## 5. Сборка цепочки и запуск

`DatasetQualityPipeline` собирает цепочку в конструкторе. Для изменения порядка проверок достаточно изменить связи `SetNext()`; для нового правила можно создать класс-наследник `DataQualityHandler`.

```csharp
public DatasetQualityPipeline()
{
    _first = new RequiredColumnsHandler();
    _first.SetNext(new RevenueValuesHandler())
          .SetNext(new CompletenessHandler());
}

public DataQualityContext Validate(TabularDataset dataset) =>
    _first.Handle(new DataQualityContext(dataset));
```

В `Program.cs` CSV загружается общим `CsvDatasetReader`, затем передаётся в `DatasetQualityPipeline.Validate()`. Клиенту не требуется знать, сколько обработчиков входит в цепочку и как они связаны.

## 6. Результат проверки

Демонстрационный `sample_sales.csv` включает 10 строк и 6 столбцов, всего 60 ячеек. Две ячейки пустые, поэтому заполненность равна `58 / 60 × 100 = 96,67%`.

Пример ожидаемого вывода:

```text
ЛАБОРАТОРНАЯ №8. ЦЕПОЧКА ОБЯЗАННОСТЕЙ — ВАРИАНТ 13
Проверяем набор 'sample_sales': 10 строк, 6 столбцов.

OK: Все обязательные столбцы присутствуют.
OK: Все значения выручки числовые, конечные и неотрицательные.
ПРЕДУПРЕЖДЕНИЕ: Заполненность 96.67% ниже порога 98.00%.
ИТОГ: обязательные проверки пройдены, набор можно передать на анализ.
```

Полный контрольный вывод: [`assets/expected_output.txt`](assets/expected_output.txt).

## 7. Структура проекта

```text
Lab8_DatasetAnalysis/
├── Chain/
│   ├── DataQualityContext.cs
│   ├── DataQualityHandler.cs
│   └── QualityHandlers.cs
├── Program.cs
├── Lab8_DatasetAnalysis.csproj
├── Lab8_DatasetAnalysis.sln
├── START_PROJECT.bat
├── BUILD_PROJECT.bat
├── run.ps1
├── UML/
│   ├── chain_of_responsibility.png
│   └── chain_of_responsibility.dot
├── assets/
│   └── expected_output.txt
└── Reports/
    ├── ЛР8_Вариант13_Chain_of_Responsibility.docx
    └── ЛР8_Вариант13_Chain_of_Responsibility.pdf
```

Общий CSV-загрузчик и модель таблицы подключаются из [`../Shared/DataLensPatterns.Core`](../Shared/DataLensPatterns.Core/); демонстрационные файлы находятся в [`../datasets`](../datasets/).

## 8. Технологии и запуск

- C# 12, .NET 8;
- наследование и полиморфизм;
- цепочка ссылок между обработчиками;
- общий изменяемый контекст результата;
- сторонние NuGet-пакеты не требуются.

Необходим **.NET 8 SDK**. Из корня репозитория:

```powershell
dotnet --version
dotnet build .\Lab8_DatasetAnalysis\Lab8_DatasetAnalysis.csproj
dotnet run --project .\Lab8_DatasetAnalysis\Lab8_DatasetAnalysis.csproj
```

Либо используйте `START_PROJECT.bat`, `BUILD_PROJECT.bat`, `run.ps1` или решение `Lab8_DatasetAnalysis.sln`.

## 9. Что подтверждает применение паттерна

- Есть общий абстрактный обработчик с методом `SetNext()`.
- Конкретные проверки реализованы независимыми классами.
- Запрос последовательно проходит звенья в заданном порядке.
- Критическая ошибка прекращает дальнейшую обработку.
- Предупреждение не блокирует цепочку и сохраняется в общей диагностике.
- Новое правило можно подключить без переписывания уже созданных обработчиков.

**Вывод:** Chain of Responsibility разделяет правила контроля качества данных на независимые звенья и централизует механизм передачи контекста. Это упрощает расширение набора проверок, настройку порядка их выполнения и обработку критических ошибок.

---

**Отчёт:** [`Reports/ЛР8_Вариант13_Chain_of_Responsibility.pdf`](Reports/ЛР8_Вариант13_Chain_of_Responsibility.pdf) · [DOCX](Reports/ЛР8_Вариант13_Chain_of_Responsibility.docx)
