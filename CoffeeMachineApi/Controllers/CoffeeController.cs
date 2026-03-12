using CoffeeMachineApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeMachineApi.Controllers;

[ApiController]
public sealed class CoffeeController : ControllerBase
{
    private readonly ICoffeeService _coffee;

    public CoffeeController(ICoffeeService coffee) => _coffee = coffee;

    [HttpGet("/brew-coffee")]
    public async Task<IActionResult> BrewCoffee(CancellationToken ct)
    {
        var (status, body) = await _coffee.BrewAsync(ct);

        if (body is null)
            return new StatusCodeResult(status); // guarantees empty body

        return StatusCode(status, body);
    }
}