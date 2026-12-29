using Gora.Core.Services;
using Microsoft.JSInterop;

namespace Gora.Web.Services;

public sealed class LocalStorageStore(IJSRuntime js) : IKeyValueStore
{
    public ValueTask<string?> GetAsync(string key) => js.InvokeAsync<string?>("localStorage.getItem", key);

    public ValueTask SetAsync(string key, string value) => js.InvokeVoidAsync("localStorage.setItem", key, value);
}
