namespace Izi.FluentData.Transformer;

/// <summary>
/// Thrown when a transformation fails. The message is prefixed with the property path and rule name, such as <c>[Address.City][TRIM]: ...</c>.
/// </summary>
public class TransformationException : Exception
{
    /// <summary>
    /// Returns <see langword="false"/> for exceptions that must not be wrapped: already wrapped, cancellation and fatal errors.
    /// </summary>
    public static bool CanWrap(Exception e) => e is not (TransformationException
                                    or OperationCanceledException
                                    or OutOfMemoryException
                                    or InsufficientExecutionStackException);

    /// <summary>Wraps <paramref name="e"/>, keeping it as the inner exception.</summary>
    public static TransformationException Wrap(Exception e, string? ruleName = null, string? propertyName = null) =>
        new TransformationException(e.Message, e).WithRuleName(ruleName).WithPropertyName(propertyName);

    /// <summary>The rule that failed.</summary>
    public string? RuleName { get; private set; }
    /// <summary>The full path of the property that failed, such as <c>Address.City</c>.</summary>
    public string? PropertyName { get; private set; }

    /// <summary>Creates an exception with no message.</summary>
    public TransformationException()
    {
    }

    /// <summary>Creates an exception with a message.</summary>
    public TransformationException(string? message) : base(message)
    {
    }

    /// <summary>Creates an exception with a message and an inner exception.</summary>
    public TransformationException(string? message, Exception? innerException) : base(message, innerException)
    {
    }

    /// <summary>Sets the rule name and returns this exception.</summary>
    public TransformationException WithRuleName(string? ruleName)
    {
        RuleName = ruleName;
        return this;
    }

    /// <summary>Sets the property path and returns this exception.</summary>
    public TransformationException WithPropertyName(string? propertyName)
    {
        PropertyName = propertyName;
        return this;
    }

    /// <summary>The message prefixed with <c>[PropertyName][RuleName]</c> when they are set.</summary>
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