namespace Gora.Core.Services;

/// <summary>Minimal string storage. The web app backs it with browser localStorage.</summary>
public interface IKeyValueStore
{
    ValueTask<string?> GetAsync(string key);
    ValueTask SetAsync(string key, string value);
}
