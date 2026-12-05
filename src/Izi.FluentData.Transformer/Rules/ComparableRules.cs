namespace Izi.FluentData.Transformer.Rules;

public static class ComparableRules
{
    public static PropertyRuleBuilder<T> Clamp<T>(this PropertyRuleBuilder<T> builder, T min, T max) where T : IComparable<T>
    {
        if (min.CompareTo(max) > 0)
        {
            throw new ArgumentException($"'{nameof(min)}' cannot be greater than '{nameof(max)}'.", nameof(min));
        }

        return RuleFactory.Add(builder, "CLAMP", v => v is null ? v! : v.CompareTo(min) < 0 ? min : v.CompareTo(max) > 0 ? max : v);
    }
}
