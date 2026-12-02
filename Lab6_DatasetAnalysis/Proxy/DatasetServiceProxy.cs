using DataLensPatterns.Core.Models;

using Lab6_DatasetAnalysis.Core;

namespace Lab6_DatasetAnalysis.Proxy;

/// <summary>
/// Заместитель с ленивым созданием реального субъекта и кэшированием результата.
/// Проверяет доступ к ресурсу, не позволяя загружать файлы вне разрешённого каталога.
/// </summary>
public sealed class DatasetServiceProxy : IDatasetService
{
    private readonly string _allowedRoot;
    private readonly object _sync = new();
    private readonly Dictionary<string, TabularDataset> _cache = new(StringComparer.OrdinalIgnoreCase);
    private CsvDatasetService? _realSubject;

    public DatasetServiceProxy(string allowedRoot)
    {
        if (string.IsNullOrWhiteSpace(allowedRoot))
            throw new ArgumentException("Не задан разрешённый каталог.", nameof(allowedRoot));
        _allowedRoot = Path.GetFullPath(allowedRoot);
    }

    public int CachedFileCount
    {
        get { lock (_sync) return _cache.Count; }
    }

    public bool IsRealSubjectCreated
    {
        get { lock (_sync) return _realSubject is not null; }
    }

    public int PhysicalLoadCount
    {
        get { lock (_sync) return _realSubject?.PhysicalLoadCount ?? 0; }
    }

    public TabularDataset Load(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Путь к файлу не может быть пустым.", nameof(path));

        var fullPath = Path.GetFullPath(path);
        var relative = Path.GetRelativePath(_allowedRoot, fullPath);
        if (relative == ".." || relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new UnauthorizedAccessException("Прокси разрешает чтение только из каталога данных проекта.");
        if (!string.Equals(Path.GetExtension(fullPath), ".csv", StringComparison.OrdinalIgnoreCase))
            throw new NotSupportedException("В этой лабораторной заместитель предоставляет доступ только к CSV.");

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

    public bool Invalidate(string path)
    {
        var fullPath = Path.GetFullPath(path);
        lock (_sync) return _cache.Remove(fullPath);
    }
}
