namespace Izi.FluentData.Validation.Rules;

/// <summary>Validation rules for enums.</summary>
public static class EnumRules
{
    /// <summary>Fails unless the value is a defined member of the enum.</summary>
    public static ValidatorRule<TProperty> IsInEnum<TProperty>(string? message = null) where TProperty : struct, Enum =>
        IsInEnum<TProperty>(RuleFactory.Message<TProperty>(message ?? $"Value must be a valid {typeof(TProperty).Name} value."));

    /// <summary>Fails unless the value is a defined member of the enum. The message is built from the failing value.</summary>
    public static ValidatorRule<TProperty> IsInEnum<TProperty>(Func<TProperty, string> message) where TProperty : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<TProperty>("IN_ENUM", v => Enum.IsDefined(v), message);
    }
}
