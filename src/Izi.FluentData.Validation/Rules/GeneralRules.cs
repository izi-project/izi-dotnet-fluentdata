namespace Izi.FluentData.Validation.Rules;

/// <summary>Validation rules for any type.</summary>
public static class GeneralRules
{
    /// <summary>Fails when the value is null.</summary>
    public static ValidatorRule<TProperty> NotNull<TProperty>(string? message = null) =>
        NotNull<TProperty>(RuleFactory.Message<TProperty>(message ?? "Value cannot be null."));

    /// <summary>Fails when the value is null. The message is built from the failing value.</summary>
    public static ValidatorRule<TProperty> NotNull<TProperty>(Func<TProperty, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<TProperty>("NOT_NULL", v => v is not null, message);
    }

    /// <summary>Fails when the value is not null.</summary>
    public static ValidatorRule<TProperty> Null<TProperty>(string? message = null) =>
        Null<TProperty>(RuleFactory.Message<TProperty>(message ?? "Value must be null."));

    /// <summary>Fails when the value is not null. The message is built from the failing value.</summary>
    public static ValidatorRule<TProperty> Null<TProperty>(Func<TProperty, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<TProperty>("NULL", v => v is null, message);
    }

    /// <summary>Fails when the value is null or the type default, such as 0 or Guid.Empty.</summary>
    public static ValidatorRule<TProperty> NotDefault<TProperty>(string? message = null) =>
        NotDefault<TProperty>(RuleFactory.Message<TProperty>(message ?? "Value cannot be the default value."));

    /// <summary>Fails when the value is null or the type default, such as 0 or Guid.Empty. The message is built from the failing value.</summary>
    public static ValidatorRule<TProperty> NotDefault<TProperty>(Func<TProperty, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<TProperty>("NOT_DEFAULT", v => !EqualityComparer<TProperty>.Default.Equals(v, default!), message);
    }

    /// <summary>Fails unless the value equals <paramref name="expected"/>.</summary>
    public static ValidatorRule<TProperty> Equal<TProperty>(TProperty expected, string? message = null) =>
        Equal<TProperty>(expected, RuleFactory.Message<TProperty>(message ?? $"Value must be equal to {expected}."));

    /// <summary>Fails unless the value equals <paramref name="expected"/>. The message is built from the failing value.</summary>
    public static ValidatorRule<TProperty> Equal<TProperty>(TProperty expected, Func<TProperty, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<TProperty>("EQUAL", v => EqualityComparer<TProperty>.Default.Equals(v, expected), message);
    }

    /// <summary>Fails when the value equals <paramref name="expected"/>.</summary>
    public static ValidatorRule<TProperty> NotEqual<TProperty>(TProperty expected, string? message = null) =>
        NotEqual<TProperty>(expected, RuleFactory.Message<TProperty>(message ?? $"Value must not be equal to {expected}."));

    /// <summary>Fails when the value equals <paramref name="expected"/>. The message is built from the failing value.</summary>
    public static ValidatorRule<TProperty> NotEqual<TProperty>(TProperty expected, Func<TProperty, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<TProperty>("NOT_EQUAL", v => !EqualityComparer<TProperty>.Default.Equals(v, expected), message);
    }

    /// <summary>Fails unless the value is one of <paramref name="values"/>. Null passes.</summary>
    public static ValidatorRule<TProperty> In<TProperty>(IEnumerable<TProperty> values, string? message = null) =>
        In<TProperty>(values, RuleFactory.Message<TProperty>(message ?? $"Value must be one of: {string.Join(", ", values)}."));

    /// <summary>Fails unless the value is one of <paramref name="values"/>. Null passes. The message is built from the failing value.</summary>
    public static ValidatorRule<TProperty> In<TProperty>(IEnumerable<TProperty> values, Func<TProperty, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(values);
        var set = new HashSet<TProperty>(values);

        return RuleFactory.Create<TProperty>("IN", v => v is null || set.Contains(v), message);
    }

    /// <summary>Fails when the value is one of <paramref name="values"/>. Null passes.</summary>
    public static ValidatorRule<TProperty> NotIn<TProperty>(IEnumerable<TProperty> values, string? message = null) =>
        NotIn<TProperty>(values, RuleFactory.Message<TProperty>(message ?? $"Value must not be one of: {string.Join(", ", values)}."));

    /// <summary>Fails when the value is one of <paramref name="values"/>. Null passes. The message is built from the failing value.</summary>
    public static ValidatorRule<TProperty> NotIn<TProperty>(IEnumerable<TProperty> values, Func<TProperty, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(values);
        var set = new HashSet<TProperty>(values);

        return RuleFactory.Create<TProperty>("NOT_IN", v => v is null || !set.Contains(v), message);
    }

    /// <summary>Fails when <paramref name="predicate"/> returns false.</summary>
    public static ValidatorRule<TProperty> Must<TProperty>(Func<TProperty, bool> predicate, string? message = null) =>
        Must<TProperty>(predicate, RuleFactory.Message<TProperty>(message ?? "Value is not valid."));

    /// <summary>Fails when <paramref name="predicate"/> returns false. The message is built from the failing value.</summary>
    public static ValidatorRule<TProperty> Must<TProperty>(Func<TProperty, bool> predicate, Func<TProperty, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(predicate);

        return RuleFactory.Create<TProperty>("MUST", v => predicate(v), message);
    }

    /// <summary>Fails when the async <paramref name="predicate"/> returns false.</summary>
    public static ValidatorRule<TProperty> MustAsync<TProperty>(Func<TProperty, CancellationToken, ValueTask<bool>> predicate, string? message = null) =>
        MustAsync<TProperty>(predicate, RuleFactory.Message<TProperty>(message ?? "Value is not valid."));

    /// <summary>Fails when the async <paramref name="predicate"/> returns false. The message is built from the failing value.</summary>
    public static ValidatorRule<TProperty> MustAsync<TProperty>(Func<TProperty, CancellationToken, ValueTask<bool>> predicate, Func<TProperty, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(predicate);

        return new ValidatorRule<TProperty>("MUST", predicate, message);
    }
}
