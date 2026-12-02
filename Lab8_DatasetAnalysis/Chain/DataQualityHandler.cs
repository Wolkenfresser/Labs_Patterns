namespace Lab8_ChainOfResponsibility.Chain;

/// <summary>Базовый обработчик цепочки проверок качества данных.</summary>
public abstract class DataQualityHandler
{
    private DataQualityHandler? _next;
    public DataQualityHandler SetNext(DataQualityHandler next)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        return next;
    }
    public DataQualityContext Handle(DataQualityContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (context.IsRejected) return context;
        Check(context);
        return context.IsRejected || _next is null ? context : _next.Handle(context);
    }
    protected abstract void Check(DataQualityContext context);
}
