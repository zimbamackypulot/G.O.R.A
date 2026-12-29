namespace Gora.Web.Services;

/// <summary>Bound from the "Brand" section of wwwroot/appsettings.json.</summary>
public sealed class BrandOptions
{
    public string? FacebookUrl { get; set; }
    public string? LogoUrl { get; set; }
    public string? Email { get; set; }
    /// <summary>Public access key from web3forms.com. When set, inquiries are emailed automatically.</summary>
    public string? Web3FormsKey { get; set; }
    /// <summary>Year the business began. The About section mentions it only when set.</summary>
    public int? StartedYear { get; set; }

    /// <summary>Only http(s) links are used; anything else is treated as not set.</summary>
    public string? SafeFacebookUrl =>
        Uri.TryCreate(FacebookUrl, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
            ? uri.AbsoluteUri
            : null;
}
