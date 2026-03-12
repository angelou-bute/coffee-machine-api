using CoffeeMachineApi.Services;

public sealed class FakeWeatherService : IWeatherService
{
    private readonly double? _tempC;

    public FakeWeatherService(double? tempC) => _tempC = tempC;

    public Task<double?> GetCurrentTemperatureCAsync(CancellationToken ct = default)
        => Task.FromResult(_tempC);
}