
namespace CoffeeMachineApi.Services;

public interface IWeatherService
{
    Task<double?> GetCurrentTemperatureCAsync(CancellationToken ct = default);
}
