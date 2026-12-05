namespace Izi.FluentData.Validation.Rules;

internal static class RuleFactory
{
    public static ValidatorRule<T> Create<T>(string ruleName, Func<T, bool> predicate, Func<T, string> message) =>
        new(ruleName, (value, _) => new ValueTask<bool>(predicate(value)), message);

    public static Func<T, string> Message<T>(string message) => _ => message;

    public static IValidator<T?> Nullable<T>(IValidator<T> rule) where T : struct => new NullableValidator<T>(rule);
}
