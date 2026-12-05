namespace Izi.FluentData.Transformer.Rules;

/// <summary>Shared date and time math used by the date rules.</summary>
internal static class DateRuleHelpers
{
    internal static long RequirePositive(TimeSpan interval) =>
        interval > TimeSpan.Zero ? interval.Ticks : throw new ArgumentOutOfRangeException(nameof(interval), "Interval must be a positive duration.");

    internal static long FloorTicks(long ticks, long unit) => ticks - (ticks % unit);

    internal static long CeilingTicks(long ticks, long unit)
    {
        var remainder = ticks % unit;
        return remainder == 0 ? ticks : ticks - remainder + unit;
    }

    internal static long RoundTicks(long ticks, long unit)
    {
        var remainder = ticks % unit;
        return remainder * 2 >= unit ? ticks - remainder + unit : ticks - remainder;
    }

    internal static long WrapTicks(long ticks) => ((ticks % TimeSpan.TicksPerDay) + TimeSpan.TicksPerDay) % TimeSpan.TicksPerDay;

    internal static int QuarterStartMonth(int month) => ((month - 1) / 3 * 3) + 1;

    internal static int DaysUntil(DayOfWeek from, DayOfWeek to)
    {
        var diff = ((int)to - (int)from + 7) % 7;
        return diff == 0 ? 7 : diff;
    }

    internal static int DaysSince(DayOfWeek from, DayOfWeek to, bool includeSameDay)
    {
        var diff = ((int)from - (int)to + 7) % 7;
        return diff == 0 && !includeSameDay ? 7 : diff;
    }

    internal static DateTime WithDate(DateTime value, int year, int month, int day) =>
        new DateTime(year, month, day, 0, 0, 0, value.Kind).Add(value.TimeOfDay);

    internal static DateTimeOffset WithDate(DateTimeOffset value, int year, int month, int day) =>
        new DateTimeOffset(year, month, day, 0, 0, 0, value.Offset).Add(value.TimeOfDay);

    internal static DateTime WithTime(DateTime value, int hour, int minute, int second, int millisecond) =>
        value.Date.Add(new TimeSpan(0, hour, minute, second, millisecond) + TimeSpan.FromTicks(value.Ticks % TimeSpan.TicksPerMillisecond));

    internal static DateTimeOffset WithTime(DateTimeOffset value, int hour, int minute, int second, int millisecond) =>
        new DateTimeOffset(value.Year, value.Month, value.Day, 0, 0, 0, value.Offset)
            .Add(new TimeSpan(0, hour, minute, second, millisecond) + TimeSpan.FromTicks(value.Ticks % TimeSpan.TicksPerMillisecond));

    internal static TimeOnly WithTime(TimeOnly value, int hour, int minute, int second, int millisecond) =>
        new(new TimeSpan(0, hour, minute, second, millisecond).Ticks + (value.Ticks % TimeSpan.TicksPerMillisecond));

    internal static DateTime AddBusinessDays(DateTime value, int count, HashSet<DateOnly>? holidays)
    {
        var step = Math.Sign(count);
        for (var remaining = Math.Abs(count); remaining > 0;)
        {
            value = value.AddDays(step);
            if (IsBusinessDay(DateOnly.FromDateTime(value), holidays)) remaining--;
        }
        return value;
    }

    internal static DateTimeOffset AddBusinessDays(DateTimeOffset value, int count, HashSet<DateOnly>? holidays)
    {
        var step = Math.Sign(count);
        for (var remaining = Math.Abs(count); remaining > 0;)
        {
            value = value.AddDays(step);
            if (IsBusinessDay(DateOnly.FromDateTime(value.DateTime), holidays)) remaining--;
        }
        return value;
    }

    internal static DateOnly AddBusinessDays(DateOnly value, int count, HashSet<DateOnly>? holidays)
    {
        var step = Math.Sign(count);
        for (var remaining = Math.Abs(count); remaining > 0;)
        {
            value = value.AddDays(step);
            if (IsBusinessDay(value, holidays)) remaining--;
        }
        return value;
    }

    internal static bool IsBusinessDay(DateOnly date, HashSet<DateOnly>? holidays) =>
        date.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday) && (holidays is null || !holidays.Contains(date));
}
