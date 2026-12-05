namespace Izi.FluentData.Validation;

public sealed record ValidationError(string? PropertyName, string? RuleName, string Message)
{
    public object? AttemptedValue { get; init; }

    public override string ToString()
    {
        var prefix = (string.IsNullOrEmpty(PropertyName) ? "" : $"[{PropertyName}]")
                   + (string.IsNullOrEmpty(RuleName) ? "" : $"[{RuleName}]");
        return prefix.Length == 0 ? Message : $"{prefix}: {Message}";
    }
}
