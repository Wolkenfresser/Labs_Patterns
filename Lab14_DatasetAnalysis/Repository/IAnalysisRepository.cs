using Lab14_DatasetAnalysis.Models;

namespace Lab14_DatasetAnalysis.Repository;

/// <summary>Коллекционный интерфейс доступа к сохранённым сводкам.</summary>
public interface IAnalysisRepository
{
    IReadOnlyList<AnalysisSnapshot> GetAll();
    AnalysisSnapshot? GetById(Guid id);
    void Add(AnalysisSnapshot snapshot);
    void Update(AnalysisSnapshot snapshot);
    bool Remove(Guid id);
}
