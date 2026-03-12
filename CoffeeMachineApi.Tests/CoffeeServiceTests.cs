using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoffeeMachineApi.Infrastructure;
using CoffeeMachineApi.Services;
using Xunit;

public class CoffeeServiceTests
{
    [Fact]
    public void Returns_418_On_April_1_With_Empty_Body()
    {
        var counter = new InMemoryCallCounter();
        var clock = new FakeClock { UtcNow = new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc) };
        var svc = new CoffeeService(counter, clock);

        var (status, body) = svc.Brew();

        Assert.Equal(418, status);
        Assert.Null(body);
    }

    [Fact]
    public void Returns_503_On_Every_5th_Call_With_Empty_Body()
    {
        var counter = new InMemoryCallCounter();
        var clock = new FakeClock { UtcNow = new DateTime(2026, 3, 11, 0, 0, 0, DateTimeKind.Utc) };
        var svc = new CoffeeService(counter, clock);

        // Calls 1-4 should be 200 with body
        for (int i = 1; i <= 4; i++)
        {
            var (status, body) = svc.Brew();
            Assert.Equal(200, status);
            Assert.NotNull(body);
            Assert.Equal("Your piping hot coffee is ready", body!.message);
            Assert.False(string.IsNullOrWhiteSpace(body.prepared));
            Assert.True(DateTimeOffset.TryParse(body.prepared, out _));
        }

        // 5th call: 503 + empty body
        var (status5, body5) = svc.Brew();
        Assert.Equal(503, status5);
        Assert.Null(body5);
    }

    [Fact]
    public void April_1_Overrides_5th_Call_Rule()
    {
        var counter = new InMemoryCallCounter();
        var clock = new FakeClock { UtcNow = new DateTime(2026, 4, 1, 12, 0, 0, DateTimeKind.Utc) };
        var svc = new CoffeeService(counter, clock);

        // Even on the 5th call, must still be 418
        for (int i = 1; i <= 5; i++)
        {
            var (status, body) = svc.Brew();
            Assert.Equal(418, status);
            Assert.Null(body);
        }
    }
}

