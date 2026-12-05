namespace Izi.FluentData.Validation.Rules;

public static class GeneralRules
{
    public static ValidatorRule<TProperty> NotNull<TProperty>(string? message = null) =>
        NotNull<TProperty>(RuleFactory.Message<TProperty>(message ?? "Value cannot be null."));

    public static ValidatorRule<TProperty> NotNull<TProperty>(Func<TProperty, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<TProperty>("NOT_NULL", v => v is not null, message);
    }

    public static ValidatorRule<TProperty> Null<TProperty>(string? message = null) =>
        Null<TProperty>(RuleFactory.Message<TProperty>(message ?? "Value must be null."));

    public static ValidatorRule<TProperty> Null<TProperty>(Func<TProperty, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<TProperty>("NULL", v => v is null, message);
    }

    public static ValidatorRule<TProperty> NotDefault<TProperty>(string? message = null) =>
        NotDefault<TProperty>(RuleFactory.Message<TProperty>(message ?? "Value cannot be the default value."));

    public static ValidatorRule<TProperty> NotDefault<TProperty>(Func<TProperty, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<TProperty>("NOT_DEFAULT", v => !EqualityComparer<TProperty>.Default.Equals(v, default!), message);
    }

    public static ValidatorRule<TProperty> Equal<TProperty>(TProperty expected, string? message = null) =>
        Equal<TProperty>(expected, RuleFactory.Message<TProperty>(message ?? $"Value must be equal to {expected}."));

    public static ValidatorRule<TProperty> Equal<TProperty>(TProperty expected, Func<TProperty, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<TProperty>("EQUAL", v => EqualityComparer<TProperty>.Default.Equals(v, expected), message);
    }

    public static ValidatorRule<TProperty> NotEqual<TProperty>(TProperty expected, string? message = null) =>
        NotEqual<TProperty>(expected, RuleFactory.Message<TProperty>(message ?? $"Value must not be equal to {expected}."));

    public static ValidatorRule<TProperty> NotEqual<TProperty>(TProperty expected, Func<TProperty, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<TProperty>("NOT_EQUAL", v => !EqualityComparer<TProperty>.Default.Equals(v, expected), message);
    }

    public static ValidatorRule<TProperty> In<TProperty>(IEnumerable<TProperty> values, string? message = null) =>
        In<TProperty>(values, RuleFactory.Message<TProperty>(message ?? $"Value must be one of: {string.Join(", ", values)}."));

    public static ValidatorRule<TProperty> In<TProperty>(IEnumerable<TProperty> values, Func<TProperty, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(values);
        var set = new HashSet<TProperty>(values);

        return RuleFactory.Create<TProperty>("IN", v => v is null || set.Contains(v), message);
    }

    public static ValidatorRule<TProperty> NotIn<TProperty>(IEnumerable<TProperty> values, string? message = null) =>
        NotIn<TProperty>(values, RuleFactory.Message<TProperty>(message ?? $"Value must not be one of: {string.Join(", ", values)}."));

    public static ValidatorRule<TProperty> NotIn<TProperty>(IEnumerable<TProperty> values, Func<TProperty, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(values);
        var set = new HashSet<TProperty>(values);

        return RuleFactory.Create<TProperty>("NOT_IN", v => v is null || !set.Contains(v), message);
    }

    public static ValidatorRule<TProperty> Must<TProperty>(Func<TProperty, bool> predicate, string? message = null) =>
        Must<TProperty>(predicate, RuleFactory.Message<TProperty>(message ?? "Value is not valid."));

    public static ValidatorRule<TProperty> Must<TProperty>(Func<TProperty, bool> predicate, Func<TProperty, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(predicate);

        return RuleFactory.Create<TProperty>("MUST", v => predicate(v), message);
    }

    public static ValidatorRule<TProperty> MustAsync<TProperty>(Func<TProperty, CancellationToken, ValueTask<bool>> predicate, string? message = null) =>
        MustAsync<TProperty>(predicate, RuleFactory.Message<TProperty>(message ?? "Value is not valid."));

    public static ValidatorRule<TProperty> MustAsync<TProperty>(Func<TProperty, CancellationToken, ValueTask<bool>> predicate, Func<TProperty, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(predicate);

        return new ValidatorRule<TProperty>("MUST", predicate, message);
    }
}
