using Izi.FluentData.Transformer.Rules;

namespace Izi.FluentData.Transformer.Tests;

public class DateRuleTests
{
    private static T Run<T>(TransformerRule<T> rule, T value) => rule.TransformAsync(value).Result;

    private static readonly DateTime Wednesday = new(2024, 3, 13, 14, 37, 21, 500, DateTimeKind.Utc);

    [Fact]
    public void DateTime_arithmetic()
    {
        Assert.Equal(Wednesday.AddYears(1), Run(DateTimeRules.AddYears(1), Wednesday));
        Assert.Equal(Wednesday.AddMonths(-1), Run(DateTimeRules.AddMonths(-1), Wednesday));
        Assert.Equal(Wednesday.AddDays(2), Run(DateTimeRules.AddDays(2), Wednesday));
        Assert.Equal(Wednesday.AddHours(3), Run(DateTimeRules.AddHours(3), Wednesday));
        Assert.Equal(Wednesday.AddMinutes(4), Run(DateTimeRules.AddMinutes(4), Wednesday));
        Assert.Equal(Wednesday.AddSeconds(5), Run(DateTimeRules.AddSeconds(5), Wednesday));
        Assert.Equal(Wednesday.AddMilliseconds(6), Run(DateTimeRules.AddMilliseconds(6), Wednesday));
        Assert.Equal(Wednesday.AddHours(1), Run(DateTimeRules.Add(TimeSpan.FromHours(1)), Wednesday));
        Assert.Equal(Wednesday.AddHours(-1), Run(DateTimeRules.Subtract(TimeSpan.FromHours(1)), Wednesday));
    }

    [Fact]
    public void DateTime_boundaries()
    {
        Assert.Equal(new DateTime(2024, 3, 13), Run(DateTimeRules.StartOfDay(), Wednesday).Date);
        Assert.Equal(new DateTime(2024, 3, 14).AddTicks(-1), Run(DateTimeRules.EndOfDay(), Wednesday));
        Assert.Equal(new DateTime(2024, 3, 11), Run(DateTimeRules.StartOfWeek(DayOfWeek.Monday), Wednesday));
        Assert.Equal(new DateTime(2024, 3, 18).AddTicks(-1), Run(DateTimeRules.EndOfWeek(DayOfWeek.Monday), Wednesday));
        Assert.Equal(new DateTime(2024, 3, 10), Run(DateTimeRules.StartOfWeek(DayOfWeek.Sunday), Wednesday));
        Assert.Equal(new DateTime(2024, 3, 1), Run(DateTimeRules.StartOfMonth(), Wednesday));
        Assert.Equal(new DateTime(2024, 4, 1).AddTicks(-1), Run(DateTimeRules.EndOfMonth(), Wednesday));
        Assert.Equal(new DateTime(2024, 1, 1), Run(DateTimeRules.StartOfQuarter(), Wednesday));
        Assert.Equal(new DateTime(2024, 4, 1).AddTicks(-1), Run(DateTimeRules.EndOfQuarter(), Wednesday));
        Assert.Equal(new DateTime(2024, 1, 1), Run(DateTimeRules.StartOfYear(), Wednesday));
        Assert.Equal(new DateTime(2025, 1, 1).AddTicks(-1), Run(DateTimeRules.EndOfYear(), Wednesday));
    }

    [Fact]
    public void DateTime_keeps_kind()
    {
        Assert.Equal(DateTimeKind.Utc, Run(DateTimeRules.StartOfMonth(), Wednesday).Kind);
        Assert.Equal(DateTimeKind.Utc, Run(DateTimeRules.RoundTo(TimeSpan.FromMinutes(15)), Wednesday).Kind);
    }

    [Fact]
    public void DateTime_rounding()
    {
        Assert.Equal(new DateTime(2024, 3, 13, 14, 30, 0), Run(DateTimeRules.RoundTo(TimeSpan.FromMinutes(15)), Wednesday));
        Assert.Equal(new DateTime(2024, 3, 13, 14, 30, 0), Run(DateTimeRules.TruncateTo(TimeSpan.FromMinutes(15)), Wednesday));
        Assert.Equal(new DateTime(2024, 3, 13, 14, 45, 0), Run(DateTimeRules.CeilingTo(TimeSpan.FromMinutes(15)), Wednesday));
        Assert.Throws<ArgumentOutOfRangeException>(() => DateTimeRules.RoundTo(TimeSpan.Zero));
    }

    [Fact]
    public void DateTime_setters()
    {
        Assert.Equal(2020, Run(DateTimeRules.WithYear(2020), Wednesday).Year);
        Assert.Equal(7, Run(DateTimeRules.WithMonth(7), Wednesday).Month);
        Assert.Equal(1, Run(DateTimeRules.WithDay(1), Wednesday).Day);
        Assert.Equal(9, Run(DateTimeRules.WithHour(9), Wednesday).Hour);
        Assert.Equal(0, Run(DateTimeRules.WithMinute(0), Wednesday).Minute);
        Assert.Equal(0, Run(DateTimeRules.WithSecond(0), Wednesday).Second);
        Assert.Equal(0, Run(DateTimeRules.WithMillisecond(0), Wednesday).Millisecond);
        Assert.Equal(new DateTime(2024, 3, 13, 9, 30, 0), Run(DateTimeRules.SetTimeOfDay(new TimeOnly(9, 30)), Wednesday));
        Assert.Equal(new DateOnly(2020, 1, 2), DateOnly.FromDateTime(Run(DateTimeRules.SetDate(new DateOnly(2020, 1, 2)), Wednesday)));
        Assert.Equal(DateTimeKind.Local, Run(DateTimeRules.SpecifyKind(DateTimeKind.Local), Wednesday).Kind);
    }

    [Fact]
    public void DateTime_days_of_week()
    {
        Assert.Equal(new DateTime(2024, 3, 15), Run(DateTimeRules.NextDayOfWeek(DayOfWeek.Friday), Wednesday).Date);
        Assert.Equal(new DateTime(2024, 3, 20), Run(DateTimeRules.NextDayOfWeek(DayOfWeek.Wednesday), Wednesday).Date);
        Assert.Equal(new DateTime(2024, 3, 11), Run(DateTimeRules.PreviousDayOfWeek(DayOfWeek.Monday), Wednesday).Date);
        Assert.Equal(new DateTime(2024, 3, 6), Run(DateTimeRules.PreviousDayOfWeek(DayOfWeek.Wednesday), Wednesday).Date);
    }

    [Fact]
    public void DateTime_business_days()
    {
        var friday = new DateTime(2024, 3, 15);

        Assert.Equal(new DateTime(2024, 3, 18), Run(DateTimeRules.NextBusinessDay(), friday));
        Assert.Equal(new DateTime(2024, 3, 14), Run(DateTimeRules.PreviousBusinessDay(), friday));
        Assert.Equal(new DateTime(2024, 3, 20), Run(DateTimeRules.AddBusinessDays(3), friday));
        Assert.Equal(new DateTime(2024, 3, 12), Run(DateTimeRules.AddBusinessDays(-3), friday));
        Assert.Equal(new DateTime(2024, 3, 19), Run(DateTimeRules.NextBusinessDay([new DateOnly(2024, 3, 18)]), friday));
    }

    [Fact]
    public void DateTime_time_zones()
    {
        var utc = Run(DateTimeRules.ToUniversalTime(), Wednesday);
        Assert.Equal(DateTimeKind.Utc, utc.Kind);

        var converted = Run(DateTimeRules.ConvertToTimeZone(TimeZoneInfo.Utc), Wednesday);
        Assert.Equal(Wednesday, converted);
    }

    [Fact]
    public void DateTime_defaults()
    {
        var fallback = new DateTime(2000, 1, 1);

        Assert.Equal(fallback, Run(DateTimeRules.DefaultIfMinValue(fallback), DateTime.MinValue));
        Assert.Equal(fallback, Run(DateTimeRules.DefaultIfMaxValue(fallback), DateTime.MaxValue));
        Assert.Equal(Wednesday, Run(DateTimeRules.DefaultIfMinValue(fallback), Wednesday));
    }

    [Fact]
    public void DateTimeOffset_rules()
    {
        var value = new DateTimeOffset(2024, 3, 13, 14, 37, 0, TimeSpan.FromHours(2));

        Assert.Equal(new DateTimeOffset(2024, 3, 1, 0, 0, 0, TimeSpan.FromHours(2)), Run(DateTimeOffsetRules.StartOfMonth(), value));
        Assert.Equal(TimeSpan.Zero, Run(DateTimeOffsetRules.ToUniversalTime(), value).Offset);
        Assert.Equal(TimeSpan.FromHours(-5), Run(DateTimeOffsetRules.ToOffset(TimeSpan.FromHours(-5)), value).Offset);
        Assert.Equal(value.AddDays(1), Run(DateTimeOffsetRules.AddDays(1), value));
        Assert.Equal(new DateTimeOffset(2024, 3, 15, 14, 37, 0, TimeSpan.FromHours(2)), Run(DateTimeOffsetRules.NextDayOfWeek(DayOfWeek.Friday), value));
        Assert.Equal(new DateTimeOffset(2024, 3, 13, 14, 30, 0, TimeSpan.FromHours(2)), Run(DateTimeOffsetRules.TruncateTo(TimeSpan.FromMinutes(15)), value));
    }

    [Fact]
    public void DateOnly_rules()
    {
        var value = new DateOnly(2024, 3, 13);

        Assert.Equal(new DateOnly(2024, 3, 1), Run(DateOnlyRules.StartOfMonth(), value));
        Assert.Equal(new DateOnly(2024, 3, 31), Run(DateOnlyRules.EndOfMonth(), value));
        Assert.Equal(new DateOnly(2024, 3, 31), Run(DateOnlyRules.EndOfQuarter(), value));
        Assert.Equal(new DateOnly(2024, 12, 31), Run(DateOnlyRules.EndOfYear(), value));
        Assert.Equal(new DateOnly(2024, 3, 11), Run(DateOnlyRules.StartOfWeek(DayOfWeek.Monday), value));
        Assert.Equal(new DateOnly(2024, 3, 17), Run(DateOnlyRules.EndOfWeek(DayOfWeek.Monday), value));
        Assert.Equal(new DateOnly(2024, 3, 18), Run(DateOnlyRules.AddBusinessDays(3), value));
        Assert.Equal(new DateOnly(2024, 3, 14), Run(DateOnlyRules.AddDays(1), value));
    }

    [Fact]
    public void TimeOnly_rules()
    {
        var value = new TimeOnly(23, 50);

        Assert.Equal(new TimeOnly(0, 10), Run(TimeOnlyRules.AddMinutes(20), value));
        Assert.Equal(new TimeOnly(23, 45), Run(TimeOnlyRules.TruncateTo(TimeSpan.FromMinutes(15)), value));
        Assert.Equal(new TimeOnly(9, 50), Run(TimeOnlyRules.WithHour(9), value));
    }

    [Fact]
    public void TimeSpan_rules()
    {
        var value = TimeSpan.FromMinutes(-95);

        Assert.Equal(TimeSpan.FromMinutes(95), Run(TimeSpanRules.Duration(), value));
        Assert.Equal(TimeSpan.FromMinutes(95), Run(TimeSpanRules.Negate(), value));
        Assert.Equal(TimeSpan.FromMinutes(-35), Run(TimeSpanRules.AddHours(1), value));
        Assert.Equal(TimeSpan.FromMinutes(90), Run(TimeSpanRules.RoundTo(TimeSpan.FromMinutes(30)), TimeSpan.FromMinutes(95)));
    }
}
