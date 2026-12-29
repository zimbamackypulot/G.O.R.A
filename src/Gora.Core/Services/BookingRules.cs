using System.Globalization;

namespace Gora.Core.Services;

public static class BookingRules
{
    /// <summary>The season currently open: "Now accepting bookings for 2027".</summary>
    public const int BookingYear = 2027;

    public const int MinimumLeadDays = 7;

    public static DateOnly Today(TimeProvider clock) => DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

    public static DateOnly LastDate => new(BookingYear, 12, 31);

    public static DateOnly FirstDate(DateOnly today)
    {
        var seasonStart = new DateOnly(BookingYear, 1, 1);
        var leadTime = today.AddDays(MinimumLeadDays);
        return leadTime > seasonStart ? leadTime : seasonStart;
    }

    public static bool IsBookable(DateOnly date, DateOnly today) =>
        date >= FirstDate(today) && date <= LastDate;

    public static string DateMessage(DateOnly today) =>
        FirstDate(today) > LastDate
            ? $"Bookings for {BookingYear} are closed. Please message us on Facebook."
            : string.Create(CultureInfo.InvariantCulture,
                $"Choose a date from {FirstDate(today):MMM d, yyyy} to {LastDate:MMM d, yyyy}.");
}
