namespace Izi.FluentData.Transformer.Rules;

public static class ComparableRules
{
    public static TransformerRule<T> Clamp<T>(T min, T max) where T : IComparable<T>
    {
        if (min.CompareTo(max) > 0)
        {
            throw new ArgumentException($"'{nameof(min)}' cannot be greater than '{nameof(max)}'.", nameof(min));
        }

        return RuleFactory.Create<T>("CLAMP", v => v is null ? v! : v.CompareTo(min) < 0 ? min : v.CompareTo(max) > 0 ? max : v);
    }
}
