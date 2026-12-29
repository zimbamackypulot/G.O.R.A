namespace Gora.Core.Services;

/// <summary>Stylist-controlled on/off switch for the promo. On by default.</summary>
public sealed class PromoService(IKeyValueStore store)
{
    private const string Key = "gora.promo.v1";

    public async Task<bool> IsActiveAsync() => await store.GetAsync(Key) != "off";

    public async Task SetActiveAsync(bool active) => await store.SetAsync(Key, active ? "on" : "off");
}
