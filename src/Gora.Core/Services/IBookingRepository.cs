using Gora.Core.Models;

namespace Gora.Core.Services;

/// <summary>Swap this implementation for an HttpClient-based one when an API exists.</summary>
public interface IBookingRepository
{
    Task<IReadOnlyList<Booking>> GetAllAsync();
    Task AddAsync(Booking booking);
    /// <returns>false when the booking no longer exists.</returns>
    Task<bool> UpdateAsync(Guid id, BookingStatus status, string? stylistNotes);
    Task<bool> DeleteAsync(Guid id);
}
