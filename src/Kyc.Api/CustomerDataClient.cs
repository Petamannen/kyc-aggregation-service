using System.Net;
using System.Net.Http.Json;

namespace Kyc.Api;

public class CustomerDataClient(HttpClient http)
{
    public async Task<T?> GetAsync<T>(string endpoint, string ssn, CancellationToken ct) where T : class
    {
        for (var attempt = 0; ; attempt++)
        {
            using var response = await http.GetAsync(
                $"{endpoint}/{Uri.EscapeDataString(ssn)}", ct);
            if (response.StatusCode == HttpStatusCode.NotFound) return null;
            if (response.StatusCode == HttpStatusCode.TooManyRequests && attempt == 0)
            {
                var retry = response.Headers.RetryAfter;
                var delay = retry?.Delta ?? (retry?.Date - DateTimeOffset.UtcNow) ?? TimeSpan.FromSeconds(1);
                // Bound request latency; never retry earlier than requested.
                if (delay <= TimeSpan.FromSeconds(60))
                {
                    await Task.Delay(delay < TimeSpan.Zero ? TimeSpan.Zero : delay, ct);
                    continue;
                }
            }
            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException("Customer API returned an error.", null, response.StatusCode);
            return await response.Content.ReadFromJsonAsync<T>(cancellationToken: ct)
                ?? throw new InvalidDataException("Customer API returned an empty payload.");
        }
    }
}
