namespace Izi.FluentData.Validation.Rules;

public static class EnumRules
{
    public static ValidatorRule<TProperty> IsInEnum<TProperty>(string? message = null) where TProperty : struct, Enum =>
        IsInEnum<TProperty>(RuleFactory.Message<TProperty>(message ?? $"Value must be a valid {typeof(TProperty).Name} value."));

    public static ValidatorRule<TProperty> IsInEnum<TProperty>(Func<TProperty, string> message) where TProperty : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<TProperty>("IN_ENUM", v => Enum.IsDefined(v), message);
    }
}
