using DataLensPatterns.Core.Models;

namespace Lab9_MediatorMemento.Memento;

/// <summary>Непрозрачный снимок состояния; внутренние данные доступны только создавшему его сеансу.</summary>
public sealed class DatasetMemento
{
    internal Guid OwnerId { get; }
    internal TabularDataset SavedDataset { get; }
    public string Description { get; }
    public DateTimeOffset CreatedAt { get; }

    internal DatasetMemento(Guid ownerId, TabularDataset dataset, string description)
    {
        OwnerId = ownerId; SavedDataset = dataset; Description = description;
        CreatedAt = DateTimeOffset.Now;
    }
}
