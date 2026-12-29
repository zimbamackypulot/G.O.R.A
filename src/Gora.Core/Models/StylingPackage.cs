namespace Gora.Core.Models;

/// <param name="IncludesFreeSpray">Package rule for the FREE Balloon Brightener Spray promo.</param>
public sealed record StylingPackage(
    string Id,
    string Name,
    decimal Price,
    string Summary,
    IReadOnlyList<string> Inclusions,
    bool IncludesFreeSpray);
