using CoffeeMachineApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeMachineApi.Controllers;

[ApiController]
public sealed class CoffeeController : ControllerBase
{
    private readonly ICoffeeService _coffee;

    public CoffeeController(ICoffeeService coffee)
    {
        _coffee = coffee;
    }

    [HttpGet("/brew-coffee")]
    public IActionResult BrewCoffee()
    {
        var (status, body) = _coffee.Brew();

        // For 418 & 503: empty response body required
        if (body is null)
            return new StatusCodeResult(status); 

        return Ok(body);

    }
}