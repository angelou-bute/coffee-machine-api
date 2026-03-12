using CoffeeMachineApi.Models;

namespace CoffeeMachineApi.Services;

public interface ICoffeeService
{
    Task<(int StatusCode, CoffeeResponse? Body)> BrewAsync(CancellationToken ct = default);
}