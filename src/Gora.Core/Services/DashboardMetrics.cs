using Gora.Core.Models;

namespace Gora.Core.Services;

/// <param name="ConfirmedRate">0 to 1: confirmed or completed, out of all non-cancelled.</param>
/// <param name="EstimatedRevenue">Sum of estimates for confirmed and completed bookings.</param>
public sealed record DashboardMetrics(int TotalBookings, int UpcomingEvents, double ConfirmedRate, decimal EstimatedRevenue)
{
    public static DashboardMetrics From(IReadOnlyCollection<Booking> bookings, DateOnly today)
    {
        var active = bookings.Where(b => b.Status != BookingStatus.Cancelled).ToList();
        var won = active.Where(b => b.Status is BookingStatus.Confirmed or BookingStatus.Completed).ToList();

        return new DashboardMetrics(
            bookings.Count,
            active.Count(b => b.Status != BookingStatus.Completed
                && b.EventDate.Year == BookingRules.BookingYear
                && b.EventDate >= today),
            active.Count == 0 ? 0 : (double)won.Count / active.Count,
            won.Sum(b => b.EstimatedTotal));
    }
}
