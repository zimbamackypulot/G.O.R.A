using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using Gora.Core.Models;

namespace Gora.Core.Services;

public sealed class BookingService(
    IBookingRepository repository,
    PricingService pricing,
    PromoService promo,
    TimeProvider clock)
{
    public async Task<Booking> SubmitAsync(BookingRequest request)
    {
        Validator.ValidateObject(request, new ValidationContext(request, new ClockProvider(clock), null),
            validateAllProperties: true);

        var area = ServiceArea.Find(request.ServiceAreaId)
            ?? throw new ValidationException("Unknown service area.");
        if (!VenueType.All.Contains(request.VenueType!))
            throw new ValidationException("Unknown venue type.");

        var estimate = pricing.Calculate(request.PackageId, request.AddOnIds, await promo.IsActiveAsync());
        var package = estimate.Package ?? throw new ValidationException("Unknown package.");

        var booking = new Booking
        {
            Reference = "GES-" + Convert.ToHexString(RandomNumberGenerator.GetBytes(3)),
            CreatedAt = clock.GetUtcNow(),
            ClientName = request.ClientName.Trim(),
            Phone = request.Phone.Trim(),
            Email = request.Email,
            EventDate = request.EventDate!.Value,
            ServiceAreaId = area.Id,
            VenueType = request.VenueType!,
            VenueAddress = request.VenueAddress?.Trim(),
            ClientNotes = request.Notes?.Trim(),
            PackageId = package.Id,
            PackageName = package.Name,
            PackagePrice = package.Price,
            AddOns = estimate.AddOns.Select(a => new BookingLine(a.Name, a.Price)).ToList(),
            FreeSprayIncluded = estimate.FreeSprayIncluded,
            EstimatedTotal = estimate.Total
        };

        await repository.AddAsync(booking);
        return booking;
    }

    private sealed class ClockProvider(TimeProvider clock) : IServiceProvider
    {
        public object? GetService(Type serviceType) => serviceType == typeof(TimeProvider) ? clock : null;
    }
}
