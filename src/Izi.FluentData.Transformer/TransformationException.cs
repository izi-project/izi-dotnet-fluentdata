namespace Izi.FluentData.Transformer;

public class TransformationException : Exception
{
    public static bool CanWrap(Exception e) => e is not (TransformationException
                                    or OperationCanceledException
                                    or OutOfMemoryException
                                    or InsufficientExecutionStackException);

    public static TransformationException Wrap(Exception e, string? ruleName = null, string? propertyName = null) =>
        new TransformationException(e).WithRuleName(ruleName).WithPropertyName(propertyName);

    public string? RuleName { get; private set; }
    public string? PropertyName { get; private set; }

    public TransformationException()
    {
    }

    public TransformationException(string? message) : base(message)
    {
    }

    public TransformationException(string? message, Exception? innerException) : base(message, innerException)
    {
    }

    public TransformationException(Exception? innerException) : base(innerException?.Message, innerException)
    {
    }

    public TransformationException WithRuleName(string? ruleName)
    {
        RuleName = ruleName;
        return this;
    }

    public TransformationException WithPropertyName(string? propertyName)
    {
        PropertyName = propertyName;
        return this;
    }

    public override string Message
    {
        get
        {
            var prefix = (string.IsNullOrEmpty(PropertyName) ? "" : $"[{PropertyName}]")
                       + (string.IsNullOrEmpty(RuleName) ? "" : $"[{RuleName}]");
            return prefix.Length == 0 ? base.Message : $"{prefix}: {base.Message}";
        }
    }
}