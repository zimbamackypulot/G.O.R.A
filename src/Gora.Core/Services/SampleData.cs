using Gora.Core.Models;

namespace Gora.Core.Services;

/// <summary>Fictional bookings so the dashboard works on first run.</summary>
public static class SampleData
{
    public static List<Booking> Bookings(DateTimeOffset now)
    {
        var catalog = new PackageCatalog();
        var pricing = new PricingService(catalog);

        Booking Make(int n, string name, BookingStatus status, DateOnly date, string areaId,
            string venue, string packageId, string? notes = null, params string[] addOnIds)
        {
            var estimate = pricing.Calculate(packageId, addOnIds, promoActive: true);
            return new Booking
            {
                Reference = $"GES-DEMO{n:00}",
                CreatedAt = now.AddDays(-n),
                Status = status,
                ClientName = name,
                Phone = $"0900 000 00{n:00}",
                EventDate = date,
                ServiceAreaId = areaId,
                VenueType = venue,
                PackageId = estimate.Package!.Id,
                PackageName = estimate.Package.Name,
                PackagePrice = estimate.Package.Price,
                AddOns = estimate.AddOns.Select(a => new BookingLine(a.Name, a.Price)).ToList(),
                FreeSprayIncluded = estimate.FreeSprayIncluded,
                EstimatedTotal = estimate.Total,
                ClientNotes = notes
            };
        }

        return
        [
            Make(1, "Sample: Maria Santos", BookingStatus.Pending, new(2027, 2, 13), "marilao", "Function Hall", "ges-2", "Pastel theme for a 1st birthday.", "welcome-sign"),
            Make(2, "Sample: John Reyes", BookingStatus.Confirmed, new(2027, 3, 6), "norzagaray", "Home", "ges-3", null, "balloon-garland", "cake-stand"),
            Make(3, "Sample: Angela Cruz", BookingStatus.Confirmed, new(2027, 5, 22), "north-caloocan", "Restaurant", "ges-1"),
            Make(4, "Sample: Paolo Garcia", BookingStatus.Pending, new(2027, 6, 12), "norzagaray", "Covered Court", "ges-3", "Debut, maroon and gold.", "backdrop-upgrade"),
            Make(5, "Sample: Liza Mendoza", BookingStatus.Completed, new(2026, 12, 12), "marilao", "Church Hall", "ges-2"),
            Make(6, "Sample: Carlo Dizon", BookingStatus.Cancelled, new(2027, 4, 17), "north-caloocan", "Outdoor / Garden", "ges-1")
        ];
    }
}
