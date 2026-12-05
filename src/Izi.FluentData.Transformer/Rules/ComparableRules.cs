namespace Izi.FluentData.Transformer.Rules;

/// <summary>Rules for comparable values.</summary>
public static class ComparableRules
{
    /// <summary>Keeps the value between <paramref name="min"/> and <paramref name="max"/>. Null stays null.</summary>
    public static TransformerRule<T> Clamp<T>(T min, T max) where T : IComparable<T>
    {
        if (min.CompareTo(max) > 0)
        {
            throw new ArgumentException($"'{nameof(min)}' cannot be greater than '{nameof(max)}'.", nameof(min));
        }

        return RuleFactory.Create<T>("CLAMP", v => v is null ? v! : v.CompareTo(min) < 0 ? min : v.CompareTo(max) > 0 ? max : v);
    }
}
