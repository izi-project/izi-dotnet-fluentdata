namespace Izi.FluentData.Validation.Tests;

internal static class RuleTestHelpers
{
    public static bool Passes<T>(IValidator<T> rule, T value) => rule.ValidateAsync(value).AsTask().GetAwaiter().GetResult().IsValid;

    public static ValidationError Error<T>(IValidator<T> rule, T value) => Assert.Single(rule.ValidateAsync(value).AsTask().GetAwaiter().GetResult().Errors);
}
