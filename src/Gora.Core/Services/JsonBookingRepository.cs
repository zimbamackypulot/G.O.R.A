using System.Text.Json;
using System.Text.Json.Serialization;
using Gora.Core.Models;

namespace Gora.Core.Services;

public sealed class JsonBookingRepository(IKeyValueStore store, TimeProvider clock) : IBookingRepository
{
    public const string Key = "gora.bookings.v1";
    public const string CorruptBackupKey = Key + ".corrupt";

    private static readonly JsonSerializerOptions Json = new()
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly SemaphoreSlim _gate = new(1, 1);

    public Task<IReadOnlyList<Booking>> GetAllAsync() =>
        LockedAsync<IReadOnlyList<Booking>>(async () => await LoadAsync());

    public Task AddAsync(Booking booking) => LockedAsync(async () =>
    {
        var all = await LoadAsync();
        all.Add(booking);
        await SaveAsync(all);
        return true;
    });

    public Task<bool> UpdateAsync(Guid id, BookingStatus status, string? stylistNotes) => LockedAsync(async () =>
    {
        var all = await LoadAsync();
        var booking = all.Find(b => b.Id == id);
        if (booking is null) return false;

        booking.Status = status;
        booking.StylistNotes = stylistNotes;
        await SaveAsync(all);
        return true;
    });

    public Task<bool> DeleteAsync(Guid id) => LockedAsync(async () =>
    {
        var all = await LoadAsync();
        if (all.RemoveAll(b => b.Id == id) == 0) return false;

        await SaveAsync(all);
        return true;
    });

    private async Task<T> LockedAsync<T>(Func<Task<T>> action)
    {
        await _gate.WaitAsync();
        try { return await action(); }
        finally { _gate.Release(); }
    }

    // Reads storage every time, so changes made in another tab are picked up.
    private async Task<List<Booking>> LoadAsync()
    {
        var json = await store.GetAsync(Key);

        // Seed only on first run; an emptied list stays empty.
        if (json is null)
        {
            var seeded = SampleData.Bookings(clock.GetUtcNow());
            await SaveAsync(seeded);
            return seeded;
        }

        try
        {
            return JsonSerializer.Deserialize<List<Booking>>(json, Json) ?? [];
        }
        catch (JsonException)
        {
            // Keep the unreadable data for recovery instead of overwriting it.
            await store.SetAsync(CorruptBackupKey, json);
            await SaveAsync([]);
            return [];
        }
    }

    private ValueTask SaveAsync(List<Booking> bookings) =>
        store.SetAsync(Key, JsonSerializer.Serialize(bookings, Json));
}
