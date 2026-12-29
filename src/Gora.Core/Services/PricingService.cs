using Gora.Core.Models;

namespace Gora.Core.Services;

public sealed record Estimate(
    StylingPackage? Package,
    IReadOnlyList<AddOn> AddOns,
    bool FreeSprayIncluded,
    decimal Total);

public sealed class PricingService(PackageCatalog catalog)
{
    /// <summary>The spray is free, so it never changes the total.</summary>
    public Estimate Calculate(string? packageId, IEnumerable<string> addOnIds, bool promoActive)
    {
        var package = catalog.FindPackage(packageId);
        var selected = addOnIds.ToHashSet();
        var addOns = catalog.AddOns.Where(a => selected.Contains(a.Id)).ToList();

        return new Estimate(
            package,
            addOns,
            promoActive && package is { IncludesFreeSpray: true },
            (package?.Price ?? 0m) + addOns.Sum(a => a.Price));
    }
}
