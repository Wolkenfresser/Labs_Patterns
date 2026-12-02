using System.Collections;

namespace Lab7_CommandIterator.Iterator;

/// <summary>Конкретный итератор, последовательно предоставляющий строки без раскрытия хранилища.</summary>
public sealed class DatasetRowIterator : IEnumerator<IReadOnlyDictionary<string, string?>>
{
    private readonly IReadOnlyList<IReadOnlyDictionary<string, string?>> _rows;
    private int _position = -1;
    public DatasetRowIterator(IReadOnlyList<IReadOnlyDictionary<string, string?>> rows) => _rows = rows;
    public IReadOnlyDictionary<string, string?> Current =>
        _position >= 0 && _position < _rows.Count ? _rows[_position] : throw new InvalidOperationException("Итератор находится вне коллекции.");
    object IEnumerator.Current => Current;
    public bool MoveNext()
    {
        if (_position < _rows.Count) _position++;
        return _position < _rows.Count;
    }
    public void Reset() => _position = -1;
    public void Dispose() { }
}

public sealed class DatasetRowCollection : IEnumerable<IReadOnlyDictionary<string, string?>>
{
    private readonly IReadOnlyList<IReadOnlyDictionary<string, string?>> _rows;
    public DatasetRowCollection(IReadOnlyList<IReadOnlyDictionary<string, string?>> rows) => _rows = rows;
    public DatasetRowIterator GetEnumerator() => new(_rows);
    IEnumerator<IReadOnlyDictionary<string, string?>> IEnumerable<IReadOnlyDictionary<string, string?>>.GetEnumerator() => GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
