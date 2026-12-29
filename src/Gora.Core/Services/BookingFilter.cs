using Gora.Core.Models;

namespace Gora.Core.Services;

public static class BookingFilter
{
    /// <summary>Null status or area means "All". Results are ordered by event date.</summary>
    public static IEnumerable<Booking> Apply(IEnumerable<Booking> bookings, BookingStatus? status, string? areaId, string? search)
    {
        var term = search?.Trim();
        return bookings
            .Where(b => status is null || b.Status == status)
            .Where(b => string.IsNullOrEmpty(areaId) || b.ServiceAreaId == areaId)
            .Where(b => string.IsNullOrEmpty(term)
                || new[] { b.ClientName, b.Reference, b.Phone, b.PackageName, b.VenueType }
                    .Any(field => field.Contains(term, StringComparison.OrdinalIgnoreCase)))
            .OrderBy(b => b.EventDate)
            .ThenBy(b => b.CreatedAt);
    }
}
