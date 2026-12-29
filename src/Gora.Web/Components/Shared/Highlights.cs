namespace Gora.Web.Components.Shared;

/// <summary>
/// Figures shown on the Contact page. Only state numbers the business can back up.
/// Icon is the inner markup of a 24x24 line drawing.
/// </summary>
public static class Highlights
{
    public static readonly (string Value, string Label, string Icon)[] All =
    [
        ($"{PortfolioData.All.Length}+", "Setups in our portfolio",
            """<rect x="4" y="10" width="16" height="10" rx="1"/><path d="M3 7h18v3H3zM12 7v13M12 7C9 7 7 6 7 4.5S9 2 12 7c3-5 5-4 5-2.5S15 7 12 7"/>"""),
        ("3", "All-in packages",
            """<path d="M5 3h5l-1 7a2 2 0 0 1-3 0zM7.5 12v8M5 20h5M14 3h5l-1 7a2 2 0 0 1-3 0zM16.5 12v8M14 20h5"/>"""),
        ("3", "Service areas",
            """<path d="M12 21s7-6.5 7-12a7 7 0 1 0-14 0c0 5.500 7 12 7 12z"/><circle cx="12" cy="9" r="2.500"/>"""),
        ("4", "People on our team",
            """<circle cx="9" cy="8" r="3"/><circle cx="17" cy="9" r="2.500"/><path d="M3 20c0-4 2.500-6 6-6s6 2 6 6M15 14c3 0 6 1.500 6 5"/>""")
    ];
}
