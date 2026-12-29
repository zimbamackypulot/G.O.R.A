using System.ComponentModel.DataAnnotations;
using Gora.Core.Models;
using Gora.Core.Services;

namespace Gora.Tests;

public class CoreTests
{
    private sealed class MemoryStore : IKeyValueStore
    {
        public Dictionary<string, string> Data { get; } = [];
        public ValueTask<string?> GetAsync(string key) => new(Data.GetValueOrDefault(key));
        public ValueTask SetAsync(string key, string value) { Data[key] = value; return default; }
    }

    private sealed class FixedClock(int year, int month, int day) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(year, month, day, 4, 0, 0, TimeSpan.Zero);
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }

    private static readonly FixedClock Clock = new(2026, 12, 29);
    private readonly MemoryStore _store = new();
    private readonly PackageCatalog _catalog = new();

    private PricingService Pricing => new(_catalog);
    private JsonBookingRepository Repository => new(_store, Clock);
    private BookingService Service => new(Repository, Pricing, new PromoService(_store), Clock);

    private static BookingRequest ValidRequest() => new()
    {
        PackageId = "ges-2", ServiceAreaId = "marilao", VenueType = "Home",
        EventDate = new(2027, 3, 1), ClientName = "Test Client", Phone = "0917-123-4567", Email = ""
    };

    [Theory]
    [InlineData("ges-1", 1099)]
    [InlineData("ges-2", 1999)]
    [InlineData("ges-3", 3499)]
    public void Packages_are_seeded_with_brand_prices(string id, decimal price) =>
        Assert.Equal(price, _catalog.FindPackage(id)!.Price);

    [Fact]
    public void Estimate_adds_addons_once_and_ignores_unknown_ids()
    {
        var estimate = Pricing.Calculate("ges-1", ["cake-stand", "cake-stand", "nope"], promoActive: true);
        Assert.Equal(1349m, estimate.Total);
    }

    [Theory]
    [InlineData("ges-1", true, true)]
    [InlineData("ges-1", false, false)]
    [InlineData(null, true, false)]
    public void Free_spray_follows_promo_switch_and_package(string? id, bool active, bool expected) =>
        Assert.Equal(expected, Pricing.Calculate(id, [], active).FreeSprayIncluded);

    [Theory]
    [InlineData(2027, 1, 4, false)]  // inside the 7-day lead time
    [InlineData(2027, 1, 5, true)]
    [InlineData(2027, 12, 31, true)]
    [InlineData(2028, 1, 1, false)]
    public void Event_date_must_be_in_the_open_window(int y, int m, int d, bool expected) =>
        Assert.Equal(expected, BookingRules.IsBookable(new(y, m, d), BookingRules.Today(Clock)));

    [Fact]
    public async Task Submit_stores_a_pending_booking_with_snapshot_total()
    {
        var request = ValidRequest();
        request.AddOnIds.Add("welcome-sign");

        var booking = await Service.SubmitAsync(request);
        var stored = (await Repository.GetAllAsync()).Single(b => b.Id == booking.Id);

        Assert.Equal(BookingStatus.Pending, stored.Status);
        Assert.Equal(2349m, stored.EstimatedTotal);
        Assert.True(stored.FreeSprayIncluded);
        Assert.Null(stored.Email);
    }

    [Fact]
    public async Task Submit_respects_a_switched_off_promo()
    {
        await new PromoService(_store).SetActiveAsync(false);
        Assert.False((await Service.SubmitAsync(ValidRequest())).FreeSprayIncluded);
    }

    [Theory]
    [InlineData("12345", "marilao", "ges-1")]
    [InlineData("09171234567", "manila", "ges-1")]
    [InlineData("09171234567", "marilao", "ges-9")]
    public async Task Submit_rejects_invalid_input(string phone, string area, string package)
    {
        var request = ValidRequest();
        (request.Phone, request.ServiceAreaId, request.PackageId) = (phone, area, package);
        await Assert.ThrowsAsync<ValidationException>(() => Service.SubmitAsync(request));
    }

    [Fact]
    public async Task Repository_seeds_once_and_stays_empty_after_deleting_all()
    {
        var seeded = await Repository.GetAllAsync();
        Assert.NotEmpty(seeded);

        foreach (var booking in seeded) Assert.True(await Repository.DeleteAsync(booking.Id));

        Assert.Empty(await Repository.GetAllAsync());
        Assert.False(await Repository.DeleteAsync(seeded[0].Id));
    }

    [Fact]
    public async Task Repository_persists_status_and_notes()
    {
        var id = (await Repository.GetAllAsync())[0].Id;
        Assert.True(await Repository.UpdateAsync(id, BookingStatus.Completed, "Paid"));

        var updated = (await Repository.GetAllAsync()).Single(b => b.Id == id);
        Assert.Equal((BookingStatus.Completed, "Paid"), (updated.Status, updated.StylistNotes));
    }

    [Fact]
    public async Task Repository_keeps_a_backup_of_unreadable_data()
    {
        _store.Data[JsonBookingRepository.Key] = "{not json";

        Assert.Empty(await Repository.GetAllAsync());
        Assert.Equal("{not json", _store.Data[JsonBookingRepository.CorruptBackupKey]);
    }

    [Fact]
    public void Metrics_exclude_cancelled_from_rate_and_revenue()
    {
        var metrics = DashboardMetrics.From(SampleData.Bookings(Clock.GetUtcNow()), BookingRules.Today(Clock));

        Assert.Equal(6, metrics.TotalBookings);
        Assert.Equal(4, metrics.UpcomingEvents);
        Assert.Equal(0.6, metrics.ConfirmedRate, 3);
        Assert.Equal(4249m + 1099m + 1999m, metrics.EstimatedRevenue);
    }

    [Fact]
    public void Filter_combines_status_area_and_search()
    {
        var all = SampleData.Bookings(Clock.GetUtcNow());

        Assert.Equal(6, BookingFilter.Apply(all, null, "", " ").Count());
        Assert.Single(BookingFilter.Apply(all, BookingStatus.Pending, "marilao", "maria"));
        Assert.Empty(BookingFilter.Apply(all, BookingStatus.Confirmed, "marilao", null));
    }
}
