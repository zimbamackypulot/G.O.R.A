using Gora.Core.Models;

namespace Gora.Core.Services;

/// <summary>
/// Package names, prices and inclusions follow the GES flyers.
/// Every add-on and add-on price is a PLACEHOLDER: replace them with real offers.
/// </summary>
public sealed class PackageCatalog
{
    public const string PromoLabel = "FREE Balloon Brightener Spray";

    public static readonly IReadOnlyList<string> ServiceCategories =
        ["Event Styling", "Balloon Decor", "Backdrops", "Cake Stand"];

    public IReadOnlyList<StylingPackage> Packages { get; } =
    [
        new("ges-1", "GES 1", 1_099m, "Panel, balloons and your name in lights.",
            ["5ft panel", "2 balloon colors", "Styro name (max 5 letters)", "Grass carpet", "1 par light"], IncludesFreeSpray: true),
        new("ges-2", "GES 2", 1_999m, "Adds a cake stand, bendable lights, standee and props.",
            ["5ft panel", "3 balloon colors", "Styro name (max 6 letters)", "Grass carpet", "1 par light", "Cake stand",
             "Bendable lights", "1 standee", "Basic props (flower, foil balloon, etc.)"], IncludesFreeSpray: true),
        new("ges-3", "GES 3", 3_499m, "Adds a chair, balloon entrance arch and crochet bouquet.",
            ["5ft panel", "3 balloon colors", "Styro name (max 6 letters)", "Grass carpet", "1 par light", "Cake stand",
             "Bendable lights", "1 standee", "Chair", "Basic balloon entrance arch", "1 crochet flower bouquet"], IncludesFreeSpray: true)
    ];

    public IReadOnlyList<AddOn> AddOns { get; } =
    [
        new("welcome-sign", "Welcome signage", "Event Styling", 350m),
        new("balloon-garland", "Extra balloon garland", "Balloon Decor", 500m),
        new("backdrop-upgrade", "Themed backdrop upgrade", "Backdrops", 800m),
        new("cake-stand", "Extra cake stand set", "Cake Stand", 250m)
    ];

    public StylingPackage? FindPackage(string? id) => Packages.FirstOrDefault(p => p.Id == id);
}
