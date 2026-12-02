using DataLensPatterns.Core.Models;

namespace Lab8_ChainOfResponsibility.Chain;

public sealed class DataQualityContext
{
    public TabularDataset Dataset { get; }
    public List<string> Diagnostics { get; } = new();
    public bool IsRejected { get; private set; }
    public DataQualityContext(TabularDataset dataset) => Dataset = dataset ?? throw new ArgumentNullException(nameof(dataset));
    public void Reject(string message) { Diagnostics.Add("ОШИБКА: " + message); IsRejected = true; }
    public void Warn(string message) => Diagnostics.Add("ПРЕДУПРЕЖДЕНИЕ: " + message);
    public void Pass(string message) => Diagnostics.Add("OK: " + message);
}
