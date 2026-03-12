
using CoffeeMachineApi.Models;

namespace CoffeeMachineApi.Services;

public interface ICoffeeService
{
    (int StatusCode, CoffeeResponse? Body) Brew();
}
