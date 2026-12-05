namespace Izi.FluentData.Transformer.Rules;

/// <summary>Transformation rules for <see cref="DateOnly"/>.</summary>
public static class DateOnlyRules
{
    /// <summary>Adds years.</summary>
    public static TransformerRule<DateOnly> AddYears(int years) =>
        RuleFactory.Create<DateOnly>("ADD_YEARS", v => v.AddYears(years));

    /// <summary>Adds months.</summary>
    public static TransformerRule<DateOnly> AddMonths(int months) =>
        RuleFactory.Create<DateOnly>("ADD_MONTHS", v => v.AddMonths(months));

    /// <summary>Adds days.</summary>
    public static TransformerRule<DateOnly> AddDays(int days) =>
        RuleFactory.Create<DateOnly>("ADD_DAYS", v => v.AddDays(days));

    /// <summary>Moves to the start of the week that begins on <paramref name="firstDayOfWeek"/>.</summary>
    public static TransformerRule<DateOnly> StartOfWeek(DayOfWeek firstDayOfWeek) =>
        RuleFactory.Create<DateOnly>("START_OF_WEEK", v => v.AddDays(-DateRuleHelpers.DaysSince(v.DayOfWeek, firstDayOfWeek, true)));

    /// <summary>Moves to the end of the week that starts on <paramref name="firstDayOfWeek"/>.</summary>
    public static TransformerRule<DateOnly> EndOfWeek(DayOfWeek firstDayOfWeek) =>
        RuleFactory.Create<DateOnly>("END_OF_WEEK", v => v.AddDays(6 - DateRuleHelpers.DaysSince(v.DayOfWeek, firstDayOfWeek, true)));

    /// <summary>Moves to the first day of the month at midnight.</summary>
    public static TransformerRule<DateOnly> StartOfMonth() =>
        RuleFactory.Create<DateOnly>("START_OF_MONTH", v => new DateOnly(v.Year, v.Month, 1));

    /// <summary>Moves to the end of the month.</summary>
    public static TransformerRule<DateOnly> EndOfMonth() =>
        RuleFactory.Create<DateOnly>("END_OF_MONTH", v => new DateOnly(v.Year, v.Month, DateTime.DaysInMonth(v.Year, v.Month)));

    /// <summary>Moves to the first day of the quarter at midnight.</summary>
    public static TransformerRule<DateOnly> StartOfQuarter() =>
        RuleFactory.Create<DateOnly>("START_OF_QUARTER", v => new DateOnly(v.Year, DateRuleHelpers.QuarterStartMonth(v.Month), 1));

    /// <summary>Moves to the end of the quarter.</summary>
    public static TransformerRule<DateOnly> EndOfQuarter() =>
        RuleFactory.Create<DateOnly>("END_OF_QUARTER", v => new DateOnly(v.Year, DateRuleHelpers.QuarterStartMonth(v.Month), 1).AddMonths(3).AddDays(-1));

    /// <summary>Moves to January 1st at midnight.</summary>
    public static TransformerRule<DateOnly> StartOfYear() =>
        RuleFactory.Create<DateOnly>("START_OF_YEAR", v => new DateOnly(v.Year, 1, 1));

    /// <summary>Moves to the end of the year.</summary>
    public static TransformerRule<DateOnly> EndOfYear() =>
        RuleFactory.Create<DateOnly>("END_OF_YEAR", v => new DateOnly(v.Year, 12, 31));

    /// <summary>Sets the year.</summary>
    public static TransformerRule<DateOnly> WithYear(int year) =>
        RuleFactory.Create<DateOnly>("WITH_YEAR", v => new DateOnly(year, v.Month, v.Day));

    /// <summary>Sets the month.</summary>
    public static TransformerRule<DateOnly> WithMonth(int month) =>
        RuleFactory.Create<DateOnly>("WITH_MONTH", v => new DateOnly(v.Year, month, v.Day));

    /// <summary>Sets the day.</summary>
    public static TransformerRule<DateOnly> WithDay(int day) =>
        RuleFactory.Create<DateOnly>("WITH_DAY", v => new DateOnly(v.Year, v.Month, day));

    /// <summary>Moves to the next <paramref name="dayOfWeek"/>, always forward.</summary>
    public static TransformerRule<DateOnly> NextDayOfWeek(DayOfWeek dayOfWeek) =>
        RuleFactory.Create<DateOnly>("NEXT_DAY_OF_WEEK", v => v.AddDays(DateRuleHelpers.DaysUntil(v.DayOfWeek, dayOfWeek)));

    /// <summary>Moves to the previous <paramref name="dayOfWeek"/>, always backward.</summary>
    public static TransformerRule<DateOnly> PreviousDayOfWeek(DayOfWeek dayOfWeek) =>
        RuleFactory.Create<DateOnly>("PREVIOUS_DAY_OF_WEEK", v => v.AddDays(-DateRuleHelpers.DaysSince(v.DayOfWeek, dayOfWeek, false)));

    /// <summary>Adds <paramref name="count"/> business days (Monday to Friday), skipping <paramref name="holidays"/>. Negative values go back.</summary>
    public static TransformerRule<DateOnly> AddBusinessDays(int count, IEnumerable<DateOnly>? holidays = null)
    {
        var holidaySet = holidays is null ? null : new HashSet<DateOnly>(holidays);
        return RuleFactory.Create<DateOnly>("ADD_BUSINESS_DAYS", v => DateRuleHelpers.AddBusinessDays(v, count, holidaySet));
    }

    /// <summary>Moves to the next business day (Monday to Friday), skipping <paramref name="holidays"/>.</summary>
    public static TransformerRule<DateOnly> NextBusinessDay(IEnumerable<DateOnly>? holidays = null) =>
        AddBusinessDays(1, holidays);

    /// <summary>Moves to the previous business day (Monday to Friday), skipping <paramref name="holidays"/>.</summary>
    public static TransformerRule<DateOnly> PreviousBusinessDay(IEnumerable<DateOnly>? holidays = null) =>
        AddBusinessDays(-1, holidays);

    /// <summary>Replaces the type's MinValue with <paramref name="defaultValue"/>.</summary>
    public static TransformerRule<DateOnly> DefaultIfMinValue(DateOnly defaultValue) =>
        RuleFactory.Create<DateOnly>("DEFAULT_IF_MIN_VALUE", v => v == DateOnly.MinValue ? defaultValue : v);

    /// <summary>Replaces the type's MaxValue with <paramref name="defaultValue"/>.</summary>
    public static TransformerRule<DateOnly> DefaultIfMaxValue(DateOnly defaultValue) =>
        RuleFactory.Create<DateOnly>("DEFAULT_IF_MAX_VALUE", v => v == DateOnly.MaxValue ? defaultValue : v);
}
