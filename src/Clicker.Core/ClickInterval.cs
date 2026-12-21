using System.Globalization;

namespace Clicker.Core;

/// <summary>
/// Positive click interval. Zero and negative values are rejected.
/// </summary>
public readonly struct ClickInterval : IEquatable<ClickInterval>
{
    public const double DefaultSeconds = 5.0;

    public static ClickInterval Default { get; } = new(TimeSpan.FromSeconds(DefaultSeconds));

    public TimeSpan Value { get; }

    public double TotalSeconds => Value.TotalSeconds;

    private ClickInterval(TimeSpan value)
    {
        Value = value;
    }

    public static bool TryFromSeconds(double seconds, out ClickInterval interval)
    {
        interval = default;
        if (double.IsNaN(seconds) || double.IsInfinity(seconds) || seconds <= 0)
        {
            return false;
        }

        try
        {
            var span = TimeSpan.FromSeconds(seconds);
            if (span <= TimeSpan.Zero)
            {
                return false;
            }

            interval = new ClickInterval(span);
            return true;
        }
        catch (OverflowException)
        {
            return false;
        }
    }

    public static bool TryParseSeconds(string? text, out ClickInterval interval, out IntervalParseError error)
    {
        interval = default;
        error = IntervalParseError.None;

        if (string.IsNullOrWhiteSpace(text))
        {
            error = IntervalParseError.Empty;
            return false;
        }

        var trimmed = text.Trim();
        if (!TryParseNumber(trimmed, out var seconds))
        {
            error = IntervalParseError.NotANumber;
            return false;
        }

        if (!TryFromSeconds(seconds, out interval))
        {
            error = IntervalParseError.NotPositive;
            return false;
        }

        return true;
    }

    public static ClickInterval ParseSeconds(string? text)
    {
        if (!TryParseSeconds(text, out var interval, out var error))
        {
            throw new ArgumentException(Describe(error), nameof(text));
        }

        return interval;
    }

    public static string Describe(IntervalParseError error) => error switch
    {
        IntervalParseError.Empty => "Aralık boş olamaz.",
        IntervalParseError.NotANumber => "Aralık sayı olmalıdır.",
        IntervalParseError.NotPositive => "Aralık sıfırdan büyük olmalıdır.",
        _ => string.Empty
    };

    private static bool TryParseNumber(string text, out double seconds)
    {
        const NumberStyles styles = NumberStyles.Float;
        var turkish = CultureInfo.GetCultureInfo("tr-TR");
        if (double.TryParse(text, styles, turkish, out seconds))
        {
            return true;
        }

        return double.TryParse(text, styles, CultureInfo.InvariantCulture, out seconds);
    }

    public bool Equals(ClickInterval other) => Value.Equals(other.Value);

    public override bool Equals(object? obj) => obj is ClickInterval other && Equals(other);

    public override int GetHashCode() => Value.GetHashCode();

    public override string ToString() => TotalSeconds.ToString("0.###", CultureInfo.GetCultureInfo("tr-TR"));
}
