using CoffeeMachineApi.Infrastructure;
using CoffeeMachineApi.Models;

namespace CoffeeMachineApi.Services;

public sealed class CoffeeService : ICoffeeService
{
    private readonly ICallCounter _counter;
    private readonly IClock _clock;

    public CoffeeService(ICallCounter counter, IClock clock)
    {
        _counter = counter;
        _clock = clock;
    }

    public (int StatusCode, CoffeeResponse? Body) Brew()
    {
        // Requirement #3: If April 1st, ALWAYS return 418 with empty body
        var now = _clock.UtcNow;
        if (now.Month == 4 && now.Day == 1)
            return (418, null);

        // Requirement #2: Every 5th call return 503 with empty body 
        var call = _counter.Increment();
        if (call % 5 == 0)
            return (503, null);

        // Requirement #1: Otherwise 200 with JSON body containing ISO-8601 datetime 
        var prepared = DateTimeOffset.Now
            .ToString("yyyy-MM-ddTHH:mm:sszzz")
            .Replace(":", "");

        var body = new CoffeeResponse("Your piping hot coffee is ready", prepared);

        return (200, body);
    }
}