namespace Izi.FluentData.Transformer.Rules;

public static class DateOnlyRules
{
    public static TransformerRule<DateOnly> AddYears(int years) =>
        RuleFactory.Create<DateOnly>("ADD_YEARS", v => v.AddYears(years));

    public static TransformerRule<DateOnly> AddMonths(int months) =>
        RuleFactory.Create<DateOnly>("ADD_MONTHS", v => v.AddMonths(months));

    public static TransformerRule<DateOnly> AddDays(int days) =>
        RuleFactory.Create<DateOnly>("ADD_DAYS", v => v.AddDays(days));

    public static TransformerRule<DateOnly> StartOfWeek(DayOfWeek firstDayOfWeek) =>
        RuleFactory.Create<DateOnly>("START_OF_WEEK", v => v.AddDays(-DateRuleHelpers.DaysSince(v.DayOfWeek, firstDayOfWeek, true)));

    public static TransformerRule<DateOnly> EndOfWeek(DayOfWeek firstDayOfWeek) =>
        RuleFactory.Create<DateOnly>("END_OF_WEEK", v => v.AddDays(6 - DateRuleHelpers.DaysSince(v.DayOfWeek, firstDayOfWeek, true)));

    public static TransformerRule<DateOnly> StartOfMonth() =>
        RuleFactory.Create<DateOnly>("START_OF_MONTH", v => new DateOnly(v.Year, v.Month, 1));

    public static TransformerRule<DateOnly> EndOfMonth() =>
        RuleFactory.Create<DateOnly>("END_OF_MONTH", v => new DateOnly(v.Year, v.Month, DateTime.DaysInMonth(v.Year, v.Month)));

    public static TransformerRule<DateOnly> StartOfQuarter() =>
        RuleFactory.Create<DateOnly>("START_OF_QUARTER", v => new DateOnly(v.Year, DateRuleHelpers.QuarterStartMonth(v.Month), 1));

    public static TransformerRule<DateOnly> EndOfQuarter() =>
        RuleFactory.Create<DateOnly>("END_OF_QUARTER", v => new DateOnly(v.Year, DateRuleHelpers.QuarterStartMonth(v.Month), 1).AddMonths(3).AddDays(-1));

    public static TransformerRule<DateOnly> StartOfYear() =>
        RuleFactory.Create<DateOnly>("START_OF_YEAR", v => new DateOnly(v.Year, 1, 1));

    public static TransformerRule<DateOnly> EndOfYear() =>
        RuleFactory.Create<DateOnly>("END_OF_YEAR", v => new DateOnly(v.Year, 12, 31));

    public static TransformerRule<DateOnly> WithYear(int year) =>
        RuleFactory.Create<DateOnly>("WITH_YEAR", v => new DateOnly(year, v.Month, v.Day));

    public static TransformerRule<DateOnly> WithMonth(int month) =>
        RuleFactory.Create<DateOnly>("WITH_MONTH", v => new DateOnly(v.Year, month, v.Day));

    public static TransformerRule<DateOnly> WithDay(int day) =>
        RuleFactory.Create<DateOnly>("WITH_DAY", v => new DateOnly(v.Year, v.Month, day));

    public static TransformerRule<DateOnly> NextDayOfWeek(DayOfWeek dayOfWeek) =>
        RuleFactory.Create<DateOnly>("NEXT_DAY_OF_WEEK", v => v.AddDays(DateRuleHelpers.DaysUntil(v.DayOfWeek, dayOfWeek)));

    public static TransformerRule<DateOnly> PreviousDayOfWeek(DayOfWeek dayOfWeek) =>
        RuleFactory.Create<DateOnly>("PREVIOUS_DAY_OF_WEEK", v => v.AddDays(-DateRuleHelpers.DaysSince(v.DayOfWeek, dayOfWeek, false)));

    public static TransformerRule<DateOnly> AddBusinessDays(int count, IEnumerable<DateOnly>? holidays = null)
    {
        var holidaySet = holidays is null ? null : new HashSet<DateOnly>(holidays);
        return RuleFactory.Create<DateOnly>("ADD_BUSINESS_DAYS", v => DateRuleHelpers.AddBusinessDays(v, count, holidaySet));
    }

    public static TransformerRule<DateOnly> NextBusinessDay(IEnumerable<DateOnly>? holidays = null) =>
        AddBusinessDays(1, holidays);

    public static TransformerRule<DateOnly> PreviousBusinessDay(IEnumerable<DateOnly>? holidays = null) =>
        AddBusinessDays(-1, holidays);

    public static TransformerRule<DateOnly> DefaultIfMinValue(DateOnly defaultValue) =>
        RuleFactory.Create<DateOnly>("DEFAULT_IF_MIN_VALUE", v => v == DateOnly.MinValue ? defaultValue : v);

    public static TransformerRule<DateOnly> DefaultIfMaxValue(DateOnly defaultValue) =>
        RuleFactory.Create<DateOnly>("DEFAULT_IF_MAX_VALUE", v => v == DateOnly.MaxValue ? defaultValue : v);
}
