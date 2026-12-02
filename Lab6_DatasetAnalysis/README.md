# Лабораторная работа №6. Структурный паттерн «Заместитель» — вариант 13

**Дисциплина:** Паттерны проектирования  
**Тема:** структурный паттерн Proxy (Заместитель)  
**Вариант:** 13  
**Предметная область:** «Интерактивный анализ набора данных»  
**Направление подготовки:** 09.03.04 «Программная инженерия»  
**Платформа:** C# 12 / .NET 8

---

## Цель работы

Изучить назначение структурного паттерна **«Заместитель» (Proxy)** и применить его для контролируемого доступа к ресурсу данных. В данной реализации заместитель управляет чтением CSV-файлов: ограничивает область доступа, откладывает создание реального загрузчика до первого обращения и кэширует загруженные наборы.

## Задание

Разработать приложение предметной области варианта 13 с использованием паттерна «Заместитель». Приложение должно загружать набор данных, предоставлять единый интерфейс доступа и демонстрировать различие между первым и повторным обращением к одному файлу.

## Назначение решения

В интерактивной системе анализа набор данных может запрашиваться несколькими подсистемами. Если каждое обращение заново открывает файл и разбирает CSV, возникают лишние операции ввода-вывода. Кроме того, загрузчик не должен бесконтрольно читать произвольные файлы за пределами каталога проекта.

`DatasetServiceProxy` выступает промежуточным объектом между клиентом и загрузчиком. Клиент работает с ним через интерфейс `IDatasetService` и не знает, когда создаётся реальный загрузчик, где хранится кэш и какие проверки выполняются перед чтением.

## 1. Архитектура решения

В реализации участвуют следующие компоненты:

| Роль в паттерне | Класс / интерфейс | Назначение |
|---|---|---|
| Subject | `IDatasetService` | Единый контракт метода `Load(path)`. |
| RealSubject | `CsvDatasetService` | Фактически читает CSV при помощи общего `CsvDatasetReader`. |
| Proxy | `DatasetServiceProxy` | Проверяет путь, лениво создаёт загрузчик и кэширует результат. |
| Client | `Program.cs` | Запрашивает набор через `IDatasetService`-совместимый объект. |
| Data model | `TabularDataset` | Представляет загруженную таблицу; класс находится в общей библиотеке. |

### Диаграмма классов

![UML-диаграмма паттерна Proxy](UML/proxy.png)

Исходный файл диаграммы: [`UML/proxy.dot`](UML/proxy.dot).

На диаграмме показано, что `DatasetServiceProxy` и `CsvDatasetService` реализуют один интерфейс. Поэтому клиент может использовать заместитель вместо реального субъекта без изменения своего алгоритма. Связь от Proxy к RealSubject означает делегирование операции загрузки после прохождения проверок.

### Последовательность загрузки

```mermaid
sequenceDiagram
    actor Client as Program
    participant Proxy as DatasetServiceProxy
    participant Cache as Dictionary cache
    participant Real as CsvDatasetService
    participant Reader as CsvDatasetReader
    Client->>Proxy: Load(csvPath)
    Proxy->>Proxy: Проверка пути и расширения
    Proxy->>Cache: TryGetValue(fullPath)
    alt Файл уже в кэше
        Cache-->>Proxy: TabularDataset
    else Кэш не содержит файл
        Proxy->>Real: Создать при первом запросе
        Proxy->>Real: Load(fullPath)
        Real->>Reader: Load(fullPath)
        Reader-->>Real: TabularDataset
        Real-->>Proxy: TabularDataset
        Proxy->>Cache: Сохранить результат
    end
    Proxy-->>Client: TabularDataset
```

## 2. Реализация паттерна «Заместитель»

### Общий интерфейс

`IDatasetService` определяет минимальный контракт сервиса. Клиенту достаточно знать, что сервис загружает таблицу по пути к файлу.

```csharp
public interface IDatasetService
{
    TabularDataset Load(string path);
}
```

Файл: [`Core/IDatasetService.cs`](Core/IDatasetService.cs).

### Реальный субъект

`CsvDatasetService` инкапсулирует фактическую операцию чтения. Он использует `CsvDatasetReader` из общей библиотеки `DataLensPatterns.Core` и ведёт счётчик физических загрузок, позволяющий продемонстрировать работу кэша.

```csharp
public sealed class CsvDatasetService : IDatasetService
{
    private readonly CsvDatasetReader _reader = new();
    public int PhysicalLoadCount { get; private set; }

    public TabularDataset Load(string path)
    {
        PhysicalLoadCount++;
        return _reader.Load(path);
    }
}
```

Файл: [`Core/CsvDatasetService.cs`](Core/CsvDatasetService.cs).

### Заместитель: проверки доступа, ленивое создание и кэширование

Главные обязанности `DatasetServiceProxy`:

1. отклонить пустой путь;
2. преобразовать путь к абсолютному виду и проверить, что он находится внутри разрешённого каталога;
3. разрешить только файлы с расширением `.csv`;
4. проверить кэш по нормализованному пути;
5. создать `CsvDatasetService` только при первом промахе кэша;
6. сохранить загруженный объект и вернуть его клиенту.

Критическая часть метода `Load`:

```csharp
public TabularDataset Load(string path)
{
    if (string.IsNullOrWhiteSpace(path))
        throw new ArgumentException("Путь к файлу не может быть пустым.", nameof(path));

    var fullPath = Path.GetFullPath(path);
    var relative = Path.GetRelativePath(_allowedRoot, fullPath);
    if (relative == ".." || relative.StartsWith(".." + Path.DirectorySeparatorChar,
            StringComparison.Ordinal))
        throw new UnauthorizedAccessException(
            "Прокси разрешает чтение только из каталога данных проекта.");
    if (!string.Equals(Path.GetExtension(fullPath), ".csv",
            StringComparison.OrdinalIgnoreCase))
        throw new NotSupportedException(
            "В этой лабораторной заместитель предоставляет доступ только к CSV.");

    lock (_sync)
    {
        if (_cache.TryGetValue(fullPath, out var cached))
            return cached;

        _realSubject ??= new CsvDatasetService();
        var dataset = _realSubject.Load(fullPath);
        _cache[fullPath] = dataset;
        return dataset;
    }
}
```

Файл: [`Proxy/DatasetServiceProxy.cs`](Proxy/DatasetServiceProxy.cs).

Операции с кэшем и создание реального субъекта выполняются внутри `lock (_sync)`. Это защищает словарь и ленивую инициализацию от одновременного изменения несколькими потоками. Ключом кэша является полный путь к файлу, сравнение строк выполняется без учёта регистра. Метод `Invalidate(path)` позволяет удалить сохранённую запись, чтобы последующий запрос заново прочитал CSV.

## 3. Использование заместителя клиентом

`Program.cs` создаёт заместитель, передавая ему каталог с демонстрационными данными. Затем один и тот же путь запрашивается дважды:

```csharp
var dataRoot = Path.GetDirectoryName(SampleDataLocator.Find())!;
var csvPath = Path.Combine(dataRoot, "sample_sales.csv");
var proxy = new DatasetServiceProxy(dataRoot);

Console.WriteLine($"Реальный загрузчик создан до запроса: {proxy.IsRealSubjectCreated}");
var first = proxy.Load(csvPath);
var second = proxy.Load(csvPath);

Console.WriteLine($"Первое обращение: физических чтений: {proxy.PhysicalLoadCount}.");
Console.WriteLine($"Повторное обращение: тот же объект={ReferenceEquals(first, second)};");
```

Полный сценарий находится в [`Program.cs`](Program.cs). После загрузки объект передаётся в `DatasetAnalyzer` общей библиотеки, чтобы показать, что заместитель возвращает обычный `TabularDataset`, пригодный для последующего анализа.

## 4. Проверка корректности и результаты

Для демонстрации используется `datasets/sample_sales.csv`: 10 строк и 6 столбцов. В исходном наборе 60 ячеек, из них 58 заполнены; заполненность составляет **96,67%**.

Ожидаемая последовательность проверки:

- до первого `Load` свойство `IsRealSubjectCreated` равно `false`;
- первое обращение выполняет одно физическое чтение;
- повторное обращение возвращает тот же экземпляр `TabularDataset`;
- число физических чтений после повторного запроса остаётся равным единице;
- в кэше присутствует одна запись.

Пример ожидаемого вывода:

```text
ЛАБОРАТОРНАЯ №6. ЗАМЕСТИТЕЛЬ — ВАРИАНТ 13
Реальный загрузчик создан до запроса: False
Первое обращение: загружено 10 строк; физических чтений: 1.
Повторное обращение: тот же объект=True; физических чтений: 1.
Анализ через полученный набор: 10 строк, 6 столбцов, заполненность 96.67%.
Кэш прокси содержит файлов: 1.
```

Полный контрольный файл: [`assets/expected_output.txt`](assets/expected_output.txt).

## 5. Структура проекта

```text
Lab6_DatasetAnalysis/
├── Core/
│   ├── IDatasetService.cs
│   └── CsvDatasetService.cs
├── Proxy/
│   └── DatasetServiceProxy.cs
├── Program.cs
├── Lab6_DatasetAnalysis.csproj
├── Lab6_DatasetAnalysis.sln
├── START_PROJECT.bat
├── BUILD_PROJECT.bat
├── run.ps1
├── UML/
│   ├── proxy.png
│   └── proxy.dot
├── assets/
│   └── expected_output.txt
└── Reports/
    ├── ЛР6_Вариант13_Proxy.docx
    └── ЛР6_Вариант13_Proxy.pdf
```

Общие модели, CSV-загрузчик и аналитические сервисы находятся в [`../Shared/DataLensPatterns.Core`](../Shared/DataLensPatterns.Core/). Демонстрационные данные расположены в [`../datasets`](../datasets/).

## 6. Используемые технологии и запуск

- C# 12, .NET 8;
- консольное приложение;
- `Dictionary<string, TabularDataset>` для кэширования;
- `lock` для синхронизации доступа к кэшу;
- общая библиотека `DataLensPatterns.Core` через `ProjectReference`;
- сторонние NuGet-пакеты не требуются.

Необходим установленный **.NET 8 SDK**. Из корня репозитория выполните:

```powershell
dotnet --version
dotnet build .\Lab6_DatasetAnalysis\Lab6_DatasetAnalysis.csproj
dotnet run --project .\Lab6_DatasetAnalysis\Lab6_DatasetAnalysis.csproj
```

Либо откройте `Lab6_DatasetAnalysis.sln` в Visual Studio 2022. На Windows также можно запустить `START_PROJECT.bat` или `run.ps1` непосредственно из папки лабораторной; `BUILD_PROJECT.bat` выполняет сборку проекта.

## 7. Что подтверждает применение паттерна

- Реальный объект и заместитель реализуют один контракт `IDatasetService`.
- Клиент обращается к загрузчику только через `DatasetServiceProxy`.
- Создание `CsvDatasetService` отложено до первого успешного обращения, требующего чтения.
- Доступ к файлам ограничен заданным каталогом и форматом CSV.
- Повторный запрос возвращает объект из кэша и не увеличивает счётчик физических чтений.

**Вывод:** паттерн Proxy отделяет клиента от деталей загрузки данных и предоставляет дополнительный контроль над доступом к файлу. Ленивая инициализация исключает преждевременное создание загрузчика, а кэширование сокращает количество повторных операций ввода-вывода.

---

**Отчёт:** [`Reports/ЛР6_Вариант13_Proxy.pdf`](Reports/ЛР6_Вариант13_Proxy.pdf) · [DOCX](Reports/ЛР6_Вариант13_Proxy.docx)
