using System.Net.Http.Json;
using System.Text.Json;
using Gora.Core.Services;
using Microsoft.JSInterop;

namespace Gora.Web.Services;

/// <summary>
/// Emails an inquiry to the business through Web3Forms, which delivers to the address the access key was
/// created with. Without a key in appsettings.json nothing is sent and the forms fall back to a Gmail draft.
/// </summary>
public sealed class InquirySender(HttpClient http, BrandOptions brand, TimeProvider clock, IKeyValueStore store)
{
    private const string Endpoint = "https://api.web3forms.com/submit";
    private static readonly TimeSpan Cooldown = TimeSpan.FromSeconds(30);
    private const int DailyLimit = 5;
    private const string CountKey = "gora.sends.v1";
    private DateTimeOffset _lastSent = DateTimeOffset.MinValue;

    public bool Enabled => !string.IsNullOrWhiteSpace(brand.Web3FormsKey);

    /// <returns>True only when the service confirms the message was accepted.</returns>
    public async Task<bool> SendAsync(string subject, string name, string? replyTo, string message)
    {
        // The cooldown and daily limit only slow repeated sending from one browser; the service filters spam.
        if (!Enabled || clock.GetUtcNow() - _lastSent < Cooldown) return false;
        var sentToday = await SentTodayAsync();
        if (sentToday >= DailyLimit) return false;

        var fields = new Dictionary<string, string>
        {
            ["access_key"] = brand.Web3FormsKey!.Trim(),
            ["subject"] = subject,
            ["from_name"] = "Gora website",
            ["name"] = name,
            ["message"] = message
        };
        if (!string.IsNullOrWhiteSpace(replyTo)) fields["email"] = replyTo.Trim();

        try
        {
            // Form fields, as in the service's own HTML form examples.
            using var form = new MultipartFormDataContent();
            foreach (var (key, value) in fields) form.Add(new StringContent(value), key);
            using var response = await http.PostAsync(Endpoint, form);
            var reply = await response.Content.ReadFromJsonAsync<JsonElement>();
            var accepted = response.IsSuccessStatusCode
                && reply.TryGetProperty("success", out var success) && success.ValueKind == JsonValueKind.True;
            if (accepted)
            {
                _lastSent = clock.GetUtcNow();
                await RememberAsync(sentToday + 1);
            }
            return accepted;
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or JsonException)
        {
            return false;
        }
    }

    private string Today => clock.GetLocalNow().ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

    // Stored as "date|count", so reloading the page does not reset the limit.
    private async Task<int> SentTodayAsync()
    {
        try
        {
            var parts = (await store.GetAsync(CountKey))?.Split('|');
            return parts is [var day, var count] && day == Today && int.TryParse(count, out var n) ? n : 0;
        }
        catch (JSException)
        {
            return 0;
        }
    }

    private async Task RememberAsync(int count)
    {
        try
        {
            await store.SetAsync(CountKey, $"{Today}|{count}");
        }
        catch (JSException)
        {
            // Storage can be unavailable; the message was still sent.
        }
    }
}
