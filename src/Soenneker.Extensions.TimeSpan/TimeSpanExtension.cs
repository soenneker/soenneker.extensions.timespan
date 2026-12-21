using System;
using System.Diagnostics.Contracts;

namespace Soenneker.Extensions.TimeSpan;

/// <summary>
/// A collection of helpful TimeSpan extension methods
/// </summary>
public static class TimeSpanExtension
{
    /// <summary>
    /// Converts a <see cref="System.TimeSpan"/> to a short time string representation.
    /// </summary>
    /// <param name="timeSpan">The <see cref="System.TimeSpan"/> to convert.</param>
    /// <returns>A string representing the time in short time format (e.g., "10:00 PM").</returns>
    /// <remarks>
    /// Wraps positive and negative durations into a single day and displays the hour and minute.
    /// </remarks>
    [Pure]
    public static string ToShortTime(this System.TimeSpan timeSpan)
    {
        // Ensure the TimeSpan is within a 24-hour period to handle cases where TimeSpan is longer than a day.
        int totalMinutes = (int)(AdjustClockTime(timeSpan, 0).Ticks / System.TimeSpan.TicksPerMinute);
        int hours = totalMinutes / 60;
        int minutes = totalMinutes % 60;

        // Format hours in 12-hour format, adjusting 0 to 12 for readability.
        int displayHours = hours % 12;

        if (displayHours == 0)
            displayHours = 12; // Adjust for 12 AM/PM readability

        return string.Create(displayHours < 10 ? 7 : 8, (displayHours, minutes, hours), static (text, state) =>
        {
            int colon = text.Length - 6;
            if (colon == 2)
                WritePair(text, state.displayHours);
            else
                text[0] = (char)('0' + state.displayHours);

            text[colon] = ':';
            WritePair(text[(colon + 1)..], state.minutes);
            text[^3] = ' ';
            text[^2] = state.hours < 12 ? 'A' : 'P';
            text[^1] = 'M';
        });
    }

    /// <summary>
    /// Adjusts a <see cref="System.TimeSpan"/> from a specific time zone to UTC by subtracting the time zone's offset from UTC.
    /// DateTimeOffset overload.
    /// </summary>
    /// <returns>Adjusts a <see cref="System.TimeSpan"/> from a specific time zone to UTC by subtracting the time zone's offset from UTC. DateTimeOffset overload.</returns>
    [Pure]
    public static System.TimeSpan ToUtcFromTz(this System.TimeSpan timeSpan, System.DateTimeOffset utcNow, System.TimeZoneInfo timeZoneInfo)
    {
        System.TimeSpan offset = timeZoneInfo.GetUtcOffset(utcNow);
        return AdjustClockTime(timeSpan, -offset.Ticks);
    }

    /// <summary>
    /// Converts a UTC <see cref="System.TimeSpan"/> to a specific time zone by adding the time zone's offset from UTC.
    /// DateTimeOffset overload.
    /// </summary>
    /// <returns>Converts a UTC <see cref="System.TimeSpan"/> to a specific time zone by adding the time zone's offset from UTC. DateTimeOffset overload.</returns>
    [Pure]
    public static System.TimeSpan ToTzFromUtc(this System.TimeSpan timeSpan, System.DateTimeOffset utcNow, System.TimeZoneInfo timeZoneInfo)
    {
        System.TimeSpan offset = timeZoneInfo.GetUtcOffset(utcNow);
        return AdjustClockTime(timeSpan, offset.Ticks);
    }

    /// <summary>
    /// Determines whether the specified <see cref="System.TimeSpan"/> falls within a given range, inclusive of the start and exclusive of the end.
    /// </summary>
    /// <param name="timeSpan">The <see cref="System.TimeSpan"/> to check.</param>
    /// <param name="start">The start of the range.</param>
    /// <param name="end">The end of the range.</param>
    /// <returns>True if <paramref name="timeSpan"/> is between <paramref name="start"/> and <paramref name="end"/>; otherwise, false.</returns>
    /// <remarks>
    /// This method accounts for ranges that cross over midnight, treating the start and end times as a continuous interval.
    /// </remarks>
    [Pure]
    public static bool IsBetween(this System.TimeSpan timeSpan, System.TimeSpan start, System.TimeSpan end)
    {
        // Normal case, e.g., 8am-2pm
        if (start < end || start == end)
            return start <= timeSpan && timeSpan < end;

        // Reverse case, e.g. 10pm-2am
        return start <= timeSpan || timeSpan < end;
    }

    /// <summary>
    /// Adjusts a <see cref="System.TimeSpan"/> from a specific time zone to UTC by subtracting the time zone's offset from UTC.
    /// </summary>
    /// <param name="timeSpan">The original <see cref="System.TimeSpan"/> to adjust.</param>
    /// <param name="utcNow">The current UTC <see cref="System.DateTime"/>, used to calculate the time zone's offset from UTC.</param>
    /// <param name="timeZoneInfo">The <see cref="System.TimeZoneInfo"/> representing the original time zone.</param>
    /// <returns>A <see cref="System.TimeSpan"/> adjusted to UTC.</returns>
    /// <remarks>
    /// This method calculates the difference between the time zone and UTC as of the specified <paramref name="utcNow"/>.
    /// It adjusts the <paramref name="timeSpan"/> to account for this difference, ensuring the result is within a 24-hour period.
    /// </remarks>
    [Pure]
    public static System.TimeSpan ToUtcFromTz(this System.TimeSpan timeSpan, System.DateTime utcNow, System.TimeZoneInfo timeZoneInfo)
    {
        System.TimeSpan offset = timeZoneInfo.GetUtcOffset(utcNow);
        return AdjustClockTime(timeSpan, -offset.Ticks);
    }

    /// <summary>
    /// Converts a UTC <see cref="System.TimeSpan"/> to a specific time zone by adding the time zone's offset from UTC.
    /// </summary>
    /// <param name="timeSpan">The UTC <see cref="System.TimeSpan"/> to convert.</param>
    /// <param name="utcNow">The current UTC <see cref="System.DateTime"/>, used to calculate the time zone's offset from UTC.</param>
    /// <param name="timeZoneInfo">The <see cref="System.TimeZoneInfo"/> representing the target time zone.</param>
    /// <returns>A <see cref="System.TimeSpan"/> adjusted to the specified time zone, normalized to a 24-hour period.</returns>
    /// <remarks>
    /// This method calculates the difference between UTC and the specified time zone as of the <paramref name="utcNow"/> provided. 
    /// It then adjusts the <paramref name="timeSpan"/> by this offset, ensuring the result does not exceed a 24-hour period, 
    /// effectively normalizing days in the process. This is particularly useful for converting times between zones without 
    /// changing dates or handling cases where time zone differences may lead to a time span exceeding a single day's length.
    /// </remarks>
    [Pure]
    public static System.TimeSpan ToTzFromUtc(this System.TimeSpan timeSpan, System.DateTime utcNow, System.TimeZoneInfo timeZoneInfo)
    {
        System.TimeSpan offset = timeZoneInfo.GetUtcOffset(utcNow);
        return AdjustClockTime(timeSpan, offset.Ticks);
    }

    private static System.TimeSpan AdjustClockTime(System.TimeSpan timeSpan, long offsetTicks)
    {
        const long ticksPerDay = System.TimeSpan.TicksPerDay;

        long normalizedTicks = timeSpan.Ticks % ticksPerDay;
        if (normalizedTicks < 0)
            normalizedTicks += ticksPerDay;

        // A time-zone offset is less than a day, so one correction suffices.
        long adjustedTicks = normalizedTicks + offsetTicks;
        if (adjustedTicks >= ticksPerDay)
            adjustedTicks -= ticksPerDay;
        else if (adjustedTicks < 0)
            adjustedTicks += ticksPerDay;

        return new System.TimeSpan(adjustedTicks);
    }


    /// <summary>
    /// Formats a duration using its two most significant units, in compact or human-readable form.
    /// </summary>
    /// <param name="timeSpan">The duration to format.</param>
    /// <param name="compact">True for abbreviated units such as <c>2h 5m</c>; false for full unit names.</param>
    /// <returns>The formatted duration.</returns>
    [Pure]
    public static string ToDisplayFormat(this System.TimeSpan timeSpan, bool compact = true)
    {
        long ticks = timeSpan.Ticks;
        string sign = string.Empty;
        if (ticks < 0)
        {
            // MinValue's magnitude exceeds MaxValue by one tick, below display precision.
            timeSpan = timeSpan == System.TimeSpan.MinValue ? System.TimeSpan.MaxValue : timeSpan.Negate();
            ticks = timeSpan.Ticks;
            sign = "-";
        }

        if (ticks < System.TimeSpan.TicksPerMillisecond)
            return "0s";

        if (ticks < System.TimeSpan.TicksPerSecond)
        {
            if (ticks % System.TimeSpan.TicksPerMillisecond == 0)
            {
                int whole = timeSpan.Milliseconds;
                return FormatSingle(sign, whole, compact ? "ms" : whole == 1 ? " millisecond" : " milliseconds");
            }

            return FormatFractionalMilliseconds(sign, timeSpan.TotalMilliseconds, compact);
        }

        if (ticks < System.TimeSpan.TicksPerMinute)
        {
            int seconds = timeSpan.Seconds;
            int slot = ((compact ? 0 : 2) + sign.Length) * 59 + seconds - 1;
            return _seconds[slot] ??= FormatSingle(sign, seconds, compact ? "s" : seconds == 1 ? " second" : " seconds");
        }

        if (ticks < System.TimeSpan.TicksPerHour)
            return FormatPair(sign, timeSpan.Minutes, timeSpan.Seconds, compact, "minute", "second");

        if (ticks < System.TimeSpan.TicksPerDay)
            return FormatPair(sign, timeSpan.Hours, timeSpan.Minutes, compact, "hour", "minute");

        int totalDays = timeSpan.Days;
        if (totalDays < 365)
            return FormatPair(sign, totalDays, timeSpan.Hours, compact, "day", "hour");

        return FormatPair(sign, totalDays / 365, totalDays % 365, compact, "year", "day");
    }

    // Each of the 59 whole seconds has two signs and two display styles.
    private static readonly string?[] _seconds = new string?[59 * 4];

    private static string FormatFractionalMilliseconds(string sign, double milliseconds, bool compact) =>
        compact ? $"{sign}{milliseconds}ms" : $"{sign}{milliseconds} milliseconds";

    private static string FormatSingle(string sign, int value, string suffix)
    {
        return string.Create(sign.Length + Digits(value) + suffix.Length, (sign, value, suffix), static (text, state) =>
        {
            if (state.sign.Length != 0)
                text[0] = '-';

            state.value.TryFormat(text[state.sign.Length..], out int written);
            state.suffix.CopyTo(text[(state.sign.Length + written)..]);
        });
    }

    private static string FormatPair(string sign, int major, int minor, bool compact, string first, string second)
    {
        int length = sign.Length + Digits(major) + Digits(minor) +
                     (compact ? 3 : first.Length + second.Length + 4 + (major == 1 ? 0 : 1) + (minor == 1 ? 0 : 1));

        return string.Create(length, (sign, major, minor, first, second, compact), static (text, state) =>
        {
            int pos = 0;
            if (state.sign.Length != 0)
                text[pos++] = '-';

            pos += WriteUnit(text[pos..], state.major, state.first, state.compact);
            if (!state.compact)
                text[pos++] = ',';
            text[pos++] = ' ';
            WriteUnit(text[pos..], state.minor, state.second, state.compact);
        });
    }

    // The largest component is TimeSpan.MaxValue expressed in whole years (29,247).
    private static int Digits(int value) => value < 10 ? 1 : value < 100 ? 2 : value < 1000 ? 3 : value < 10000 ? 4 : 5;

    private static int WriteUnit(Span<char> text, int value, string unit, bool compact)
    {
        value.TryFormat(text, out int pos);
        if (compact)
        {
            text[pos++] = unit[0];
            return pos;
        }

        text[pos++] = ' ';
        unit.CopyTo(text[pos..]);
        pos += unit.Length;
        if (value != 1)
            text[pos++] = 's';
        return pos;
    }

    /// <summary>
    /// Converts a time span into a string formatted as hours, minutes, and seconds.
    /// </summary>
    /// <param name="timeSpan">Represents a duration of time that will be formatted into a string.</param>
    /// <returns>A string representation of the time span in the format 'hh:mm:ss'.</returns>
    [Pure]
    public static string ToHourMinuteSecondString(this System.TimeSpan timeSpan)
    {
        return string.Create(8, timeSpan, static (text, value) =>
        {
            WritePair(text, value.Hours);
            text[2] = ':';
            WriteMinutesAndSeconds(text[3..], value);
        });
    }

    /// <summary>
    /// Converts a time span into a string formatted as minutes and seconds.
    /// </summary>
    /// <param name="timeSpan">Represents a duration of time that will be formatted into a string.</param>
    /// <returns>A string representation of the time span in the format 'mm:ss'.</returns>
    [Pure]
    public static string ToMinuteSecondString(this System.TimeSpan timeSpan)
    {
        return string.Create(5, timeSpan, static (text, value) => WriteMinutesAndSeconds(text, value));
    }

    private static void WriteMinutesAndSeconds(System.Span<char> text, System.TimeSpan value)
    {
        WritePair(text, value.Minutes);
        text[2] = ':';
        WritePair(text[3..], value.Seconds);
    }

    private static void WritePair(System.Span<char> text, int component)
    {
        int number = System.Math.Abs(component);
        text[0] = (char)('0' + number / 10);
        text[1] = (char)('0' + number % 10);
    }
}
