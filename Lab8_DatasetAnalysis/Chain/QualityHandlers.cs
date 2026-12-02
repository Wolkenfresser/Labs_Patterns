using System.Globalization;

namespace Lab8_ChainOfResponsibility.Chain;

public sealed class RequiredColumnsHandler : DataQualityHandler
{
    private static readonly string[] Required = ["id", "region", "product", "revenue"];
    protected override void Check(DataQualityContext context)
    {
        var missing = Required.Where(name => !context.Dataset.Columns.Contains(name, StringComparer.OrdinalIgnoreCase)).ToArray();
        if (missing.Length > 0) context.Reject("Отсутствуют обязательные столбцы: " + string.Join(", ", missing));
        else context.Pass("Все обязательные столбцы присутствуют.");
    }
}

public sealed class RevenueValuesHandler : DataQualityHandler
{
    protected override void Check(DataQualityContext context)
    {
        var invalid = new List<int>();
        for (var i = 0; i < context.Dataset.Rows.Count; i++)
        {
            var raw = context.Dataset.Rows[i]["revenue"];
            if (!double.TryParse(raw, NumberStyles.Float | NumberStyles.AllowThousands,
                    CultureInfo.InvariantCulture, out var value) || !double.IsFinite(value) || value < 0)
                invalid.Add(i + 1);
        }
        if (invalid.Count > 0) context.Reject("Выручка должна быть конечным неотрицательным числом. Номер строки набора: " + string.Join(", ", invalid));
        else context.Pass("Все значения выручки числовые, конечные и неотрицательные.");
    }
}

public sealed class CompletenessHandler : DataQualityHandler
{
    private readonly double _warningThreshold;
    public CompletenessHandler(double warningThreshold = 98.0)
    {
        if (warningThreshold is < 0 or > 100) throw new ArgumentOutOfRangeException(nameof(warningThreshold));
        _warningThreshold = warningThreshold;
    }
    protected override void Check(DataQualityContext context)
    {
        var total = context.Dataset.Rows.Count * context.Dataset.Columns.Count;
        var filled = context.Dataset.Rows.Sum(row => context.Dataset.Columns.Count(c => !string.IsNullOrWhiteSpace(row[c])));
        var percent = total == 0 ? 100 : 100.0 * filled / total;
        if (percent < _warningThreshold) context.Warn($"Заполненность {percent:F2}% ниже порога {_warningThreshold:F2}%.");
        else context.Pass($"Заполненность {percent:F2}% соответствует порогу {_warningThreshold:F2}%.");
    }
}

public sealed class DatasetQualityPipeline
{
    private readonly DataQualityHandler _first;
    public DatasetQualityPipeline()
    {
        _first = new RequiredColumnsHandler();
        _first.SetNext(new RevenueValuesHandler()).SetNext(new CompletenessHandler());
    }
    public DataQualityContext Validate(DataLensPatterns.Core.Models.TabularDataset dataset) => _first.Handle(new DataQualityContext(dataset));
}
