using System.Net.Http.Json;
using CoffeeMachineApi.Infrastructure;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace CoffeeMachineApi.Services;

public sealed class OpenWeatherService : IWeatherService
{
    private readonly HttpClient _http;
    private readonly IMemoryCache _cache;
    private readonly OpenWeatherOptions _opts;

    public OpenWeatherService(
        HttpClient http,
        IMemoryCache cache,
        IOptions<OpenWeatherOptions> options)
    {
        _http = http;
        _cache = cache;
        _opts = options.Value;
    }

    public async Task<double?> GetCurrentTemperatureCAsync(CancellationToken ct = default)
    {
        // Cache to avoid excessive calls
        var cacheKey = $"openweather:{_opts.Lat}:{_opts.Lon}";
        if (_cache.TryGetValue(cacheKey, out double cachedTemp))
            return cachedTemp;

        if (string.IsNullOrWhiteSpace(_opts.ApiKey))
            return null;

        // Current Weather endpoint: /data/2.5/weather?lat=...&lon=...&appid=...&units=metric
        var url = $"data/2.5/weather?lat={_opts.Lat}&lon={_opts.Lon}&appid={_opts.ApiKey}&units=metric";

        try
        {
            var resp = await _http.GetAsync(url, ct);
            if (!resp.IsSuccessStatusCode)
                return null;

            var dto = await resp.Content.ReadFromJsonAsync<OpenWeatherDto>(cancellationToken: ct);
            var temp = dto?.Main?.Temp;

            if (temp is null)
                return null;

            // Cache for 10 minutes
            _cache.Set(cacheKey, temp.Value, TimeSpan.FromMinutes(10));
            return temp.Value;
        }
        catch
        {
            // If weather service fails, fall back to hot coffee message.
            return null;
        }
    }

    private sealed class OpenWeatherDto
    {
        public MainDto? Main { get; set; }
    }

    private sealed class MainDto
    {
        public double Temp { get; set; }
    }
}