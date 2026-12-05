namespace Izi.FluentData.Validation.Rules;

/// <summary>Creates rules from simple synchronous predicates.</summary>
internal static class RuleFactory
{
    /// <summary>Creates a named rule from a synchronous predicate.</summary>
    public static ValidatorRule<T> Create<T>(string ruleName, Func<T, bool> predicate, Func<T, string> message) =>
        new(ruleName, (value, _) => new ValueTask<bool>(predicate(value)), message);

    /// <summary>Wraps a fixed message as a message function.</summary>
    public static Func<T, string> Message<T>(string message) => _ => message;

    /// <summary>Adapts a rule for <c>T?</c>: null passes, other values go to <paramref name="rule"/>.</summary>
    public static IValidator<T?> Nullable<T>(IValidator<T> rule) where T : struct => new NullableValidator<T>(rule);
}
