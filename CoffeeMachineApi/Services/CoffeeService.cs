using CoffeeMachineApi.Infrastructure;
using CoffeeMachineApi.Models;

namespace CoffeeMachineApi.Services;

public sealed class CoffeeService : ICoffeeService
{
    private readonly ICallCounter _counter;
    private readonly IClock _clock;
    private readonly IWeatherService _weather;

    public CoffeeService(ICallCounter counter, IClock clock, IWeatherService weather)
    {
        _counter = counter;
        _clock = clock;
        _weather = weather;
    }

    public async Task<(int StatusCode, CoffeeResponse? Body)> BrewAsync(CancellationToken ct = default)
    {
        // #3 April 1 override unchanged 
        var now = _clock.UtcNow;
        if (now.Month == 4 && now.Day == 1)
            return (418, null);

        // #2 Every 5th call unchanged 
        var call = _counter.Increment();
        if (call % 5 == 0)
            return (503, null);

        // #1 Default response (200) but message may change based on temperature 
        var message = "Your piping hot coffee is ready";

        // Extra credit: if temp > 30°C => iced coffee message 
        var tempC = await _weather.GetCurrentTemperatureCAsync(ct);
        if (tempC is double t && t > 30.0)
            message = "Your refreshing iced coffee is ready";


        var prepared = DateTimeOffset.Now
            .ToString("yyyy-MM-ddTHH:mm:sszzz")
            .Replace(":", "");

        return (200, new CoffeeResponse(message, prepared));
    }
}