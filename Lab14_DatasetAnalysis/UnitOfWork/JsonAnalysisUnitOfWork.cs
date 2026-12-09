using System.Text.Json;
using Lab14_DatasetAnalysis.Models;
using Lab14_DatasetAnalysis.Repository;

namespace Lab14_DatasetAnalysis.UnitOfWork;

internal sealed class RepositorySession
{
    public Dictionary<Guid, AnalysisSnapshot> Items { get; private set; } = new();
    public bool IsDirty { get; set; }

    public void Replace(IEnumerable<AnalysisSnapshot> snapshots)
    {
        Items = snapshots.ToDictionary(x => x.Id);
        IsDirty = false;
    }
}

internal sealed class JsonAnalysisRepository : IAnalysisRepository
{
    private readonly RepositorySession _session;

    public JsonAnalysisRepository(RepositorySession session) => _session = session;

    public IReadOnlyList<AnalysisSnapshot> GetAll() => _session.Items.Values
        .OrderByDescending(x => x.CreatedAtUtc).ToArray();

    public AnalysisSnapshot? GetById(Guid id) =>
        _session.Items.TryGetValue(id, out var item) ? item : null;

    public void Add(AnalysisSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (!_session.Items.TryAdd(snapshot.Id, snapshot))
            throw new InvalidOperationException($"Запись {snapshot.Id} уже существует.");
        _session.IsDirty = true;
    }

    public void Update(AnalysisSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (!_session.Items.ContainsKey(snapshot.Id))
            throw new KeyNotFoundException($"Запись {snapshot.Id} не найдена.");
        _session.Items[snapshot.Id] = snapshot;
        _session.IsDirty = true;
    }

    public bool Remove(Guid id)
    {
        var removed = _session.Items.Remove(id);
        _session.IsDirty |= removed;
        return removed;
    }
}

/// <summary>
/// Одна единица работы: репозиторий делит общий контекст изменений,
/// Commit сохраняет весь снимок файла, Rollback перечитывает последнюю фиксацию.
/// </summary>
public sealed class JsonAnalysisUnitOfWork : IUnitOfWork
{
    private readonly string _filePath;
    private readonly RepositorySession _session = new();
    private bool _disposed;

    public JsonAnalysisUnitOfWork(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Не указан путь к хранилищу.", nameof(filePath));
        _filePath = Path.GetFullPath(filePath);
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        Reload();
        Analyses = new JsonAnalysisRepository(_session);
    }

    public IAnalysisRepository Analyses { get; }

    public void Commit()
    {
        ThrowIfDisposed();
        if (!_session.IsDirty) return;

        var json = JsonSerializer.Serialize(Analyses.GetAll(), new JsonSerializerOptions { WriteIndented = true });
        var tempPath = _filePath + ".tmp";
        File.WriteAllText(tempPath, json);
        File.Move(tempPath, _filePath, overwrite: true);
        _session.IsDirty = false;
    }

    public void Rollback()
    {
        ThrowIfDisposed();
        Reload();
    }

    private void Reload()
    {
        if (!File.Exists(_filePath))
        {
            _session.Replace(Array.Empty<AnalysisSnapshot>());
            return;
        }
        var json = File.ReadAllText(_filePath);
        var saved = JsonSerializer.Deserialize<List<AnalysisSnapshot>>(json) ?? new List<AnalysisSnapshot>();
        _session.Replace(saved);
    }

    private void ThrowIfDisposed()
    {
        if (_disposed) throw new ObjectDisposedException(nameof(JsonAnalysisUnitOfWork));
    }

    public void Dispose()
    {
        if (_disposed) return;
        if (_session.IsDirty) Rollback();
        _disposed = true;
    }
}
