using Lab14_DatasetAnalysis.Repository;

namespace Lab14_DatasetAnalysis.UnitOfWork;

public interface IUnitOfWork : IDisposable
{
    IAnalysisRepository Analyses { get; }
    void Commit();
    void Rollback();
}
