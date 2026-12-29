namespace Gora.Web.Components.Shared;

public sealed record EventType(string Slug, string Name, int[] Photos);

/// <summary>Menu entries and copy used on more than one page.</summary>
public static class SiteContent
{
    public static readonly (string Label, string Href)[] Menu =
    [
        ("Home", ""), ("Rates & Scheduling", "rates"), ("Services", "services"), ("Portfolio", "portfolio"),
        ("Testimonials", "testimonials"), ("About", "about"), ("Contact", "contact"), ("FAQs", "faqs")
    ];

    public const string PaymentTerms =
        "A downpayment reserves your date. Pay the balance on the event day, after setup.";

    /// <summary>Photos are gallery-N numbers. The first one is the card image.</summary>
    public static readonly EventType[] Events =
    [
        new("birthdays", "Birthdays", [4, 5, 13, 15, 16, 17, 19, 20, 21, 24, 25]),
        new("christenings", "Christenings & Baptisms", [18, 6, 7, 14, 19]),
        new("dedications", "Dedications", [9]),
        new("corporate", "Corporate & Christmas Parties", [11]),
        new("themed", "Themed Celebrations", [20, 1, 2, 3, 12])
    ];

    public static readonly (string Name, string Blurb)[] Services =
    [
        ("Balloons", "Bringing joy to every space"),
        ("Cake Stand", "Sweet details for sweeter moments"),
        ("Backdrops", "Beautiful spaces for your story"),
        ("Event Styling", "Elegant touches, lasting memories"),
        ("And more", "Because every event matters")
    ];
}
