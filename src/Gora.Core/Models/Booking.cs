namespace Gora.Core.Models;

/// <summary>
/// A stored inquiry. Package and add-on prices are copied in at submission time,
/// so later price changes never rewrite an existing quote.
/// </summary>
public sealed class Booking
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Reference { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;

    public string ClientName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string? Email { get; set; }

    public DateOnly EventDate { get; set; }
    public string ServiceAreaId { get; set; } = "";
    public string VenueType { get; set; } = "";
    public string? VenueAddress { get; set; }
    public string? ClientNotes { get; set; }

    public string PackageId { get; set; } = "";
    public string PackageName { get; set; } = "";
    public decimal PackagePrice { get; set; }
    public List<BookingLine> AddOns { get; set; } = [];
    public bool FreeSprayIncluded { get; set; }
    public decimal EstimatedTotal { get; set; }

    public string? StylistNotes { get; set; }
}

public sealed record BookingLine(string Name, decimal Price);
