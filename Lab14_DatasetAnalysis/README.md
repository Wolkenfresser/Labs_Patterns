# Лабораторная работа № 14 — Repository и Unit of Work

**Вариант 13:** «Интерактивный анализ набора данных»  
**Стек:** C# 12, .NET 8, JSON-хранилище на стандартной библиотеке.

## 1. Цель работы

Отделить клиентский код от конкретного хранения сводок анализа и объединить несколько изменений в одну единицу работы. Реализация использует два паттерна из списка методических указаний: Repository и Unit of Work.

Методические указания СКФУ для лабораторной № 14 (стр. 24) разрешают выбрать один из паттернов Repository, Data Mapper, Active Record или Unit of Work. Здесь применены **Repository** и **Unit of Work** вместе: первый организует доступ к коллекции записей, второй управляет фиксацией изменений.

## 2. Прикладная задача

После анализа CSV приложение сохраняет снимок результата: имя набора, дату, число строк и столбцов, пропуски, процент заполненности и описание фильтра. Сводки хранятся в JSON-файле `artifacts/lab14/analysis-history.json`.

## 3. Repository

`IAnalysisRepository` предоставляет операции коллекции:

```csharp
public interface IAnalysisRepository
{
    IReadOnlyList<AnalysisSnapshot> GetAll();
    AnalysisSnapshot? GetById(Guid id);
    void Add(AnalysisSnapshot snapshot);
    void Update(AnalysisSnapshot snapshot);
    bool Remove(Guid id);
}
```

Клиент обращается к интерфейсу, не знает о JSON-сериализации и пути к файлу. `JsonAnalysisRepository` реализует CRUD-операции над общей сессией Unit of Work. Сессия помечает изменения флагом `IsDirty`.

## 4. Unit of Work

`JsonAnalysisUnitOfWork` создаёт контекст и репозиторий, загружает последнюю зафиксированную версию файла и предоставляет две операции:

- `Commit()` — сериализует все записи во временный файл, затем заменяет хранилище одним файловым перемещением;
- `Rollback()` — перечитывает последнюю зафиксированную версию и тем самым отменяет текущие незавершённые изменения.

Фрагмент фиксации:

```csharp
var json = JsonSerializer.Serialize(Analyses.GetAll(),
    new JsonSerializerOptions { WriteIndented = true });
var tempPath = _filePath + ".tmp";
File.WriteAllText(tempPath, json);
File.Move(tempPath, _filePath, overwrite: true);
_session.IsDirty = false;
```

Временный файл создаётся рядом с конечным, поэтому операция замены выполняется на том же томе. Это простой учебный способ уменьшить риск частично записанного JSON; он не заменяет полноценную транзакцию СУБД и межпроцессную блокировку.

## 5. Сценарий демонстрации

```csharp
using (var unitOfWork = new JsonAnalysisUnitOfWork(storagePath))
{
    unitOfWork.Analyses.Add(AnalysisSnapshot.From(report));
    unitOfWork.Commit();                 // запись зафиксирована

    unitOfWork.Analyses.Add(AnalysisSnapshot.From(report, "Пробная запись"));
    unitOfWork.Rollback();               // отменена только пробная запись

    Console.WriteLine(unitOfWork.Analyses.GetAll().Count);
}
```

При выходе из `using`, если остались незакоммиченные изменения, `Dispose()` выполняет откат. Автоматического Commit при Dispose нет: фиксация должна быть явной и осознанной.

## 6. UML-диаграмма

![UML Repository и Unit of Work](UML/repository_unit_of_work.png)

Graphviz: [`UML/repository_unit_of_work.dot`](UML/repository_unit_of_work.dot).

```mermaid
classDiagram
    class IAnalysisRepository {
      <<interface>>
      +GetAll()
      +GetById(id)
      +Add(snapshot)
      +Update(snapshot)
      +Remove(id)
    }
    class JsonAnalysisRepository
    IAnalysisRepository <|.. JsonAnalysisRepository
    class IUnitOfWork {
      <<interface>>
      +Analyses IAnalysisRepository
      +Commit()
      +Rollback()
    }
    class JsonAnalysisUnitOfWork
    IUnitOfWork <|.. JsonAnalysisUnitOfWork
    JsonAnalysisUnitOfWork --> IAnalysisRepository
    JsonAnalysisRepository --> RepositorySession
    JsonAnalysisUnitOfWork --> RepositorySession
    RepositorySession --> AnalysisSnapshot
```

## 7. Контрольные сценарии

| Шаг | Действие | Ожидаемый эффект |
|---|---|---|
| 1 | `Add(snapshot)` | новая запись появляется в рабочей сессии, файл ещё не меняется |
| 2 | `Commit()` | вся сессия сериализуется и сохраняется |
| 3 | `Add(temporary)` | появляется незакоммиченное изменение |
| 4 | `Rollback()` | сессия перечитывается с диска, temporary удаляется |
| 5 | `GetAll()` | видны только ранее зафиксированные записи |

Исходная сводка для `sample_sales.csv`: 10 строк, 6 столбцов, 2 пропуска, заполненность 96,67%. Количество записей в истории зависит от числа запусков: каждый запуск добавляет один новый подтверждённый снимок.

## 8. Сборка и запуск

```powershell
dotnet build .\Lab14_DatasetAnalysis\Lab14_DatasetAnalysis.csproj
dotnet run --project .\Lab14_DatasetAnalysis\Lab14_DatasetAnalysis.csproj
```

Нужен .NET 8 SDK. `START_PROJECT.bat` запускает тот же сценарий.

## 9. Структура проекта

```text
Lab14_DatasetAnalysis/
├── Models/AnalysisSnapshot.cs
├── Repository/IAnalysisRepository.cs
├── UnitOfWork/
│   ├── IUnitOfWork.cs
│   └── JsonAnalysisUnitOfWork.cs
├── UML/
├── assets/
├── Program.cs
└── README.md
```

## 10. Вывод

Repository скрывает детали хранения за коллекционным интерфейсом. Unit of Work объединяет изменения в общей сессии и даёт явные операции фиксации или отмены. В демонстрации JSON служит простым локальным хранилищем, а не заменой промышленной транзакционной базы данных.

## Источники

1. Николаев Е. И. *Паттерны проектирования: методические указания к лабораторным занятиям*. СКФУ, 2026. С. 4–5, 7–10, 24.
2. Fowler M. *Patterns of Enterprise Application Architecture*. Addison-Wesley, 2002.
3. Microsoft Learn. System.Text.Json: https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/overview.
