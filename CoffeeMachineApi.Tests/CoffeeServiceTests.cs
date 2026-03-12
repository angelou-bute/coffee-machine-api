using CoffeeMachineApi.Infrastructure;
using CoffeeMachineApi.Services;
using Xunit;

public class CoffeeServiceTests
{
    [Fact]
    public async Task Returns_418_On_April_1_With_Empty_Body()
    {
        var counter = new InMemoryCallCounter();
        var clock = new FakeClock { UtcNow = new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc) };
        var weather = new FakeWeatherService(25.0); // any value; should be ignored on April 1
        var svc = new CoffeeService(counter, clock, weather);

        var (status, body) = await svc.BrewAsync();

        Assert.Equal(418, status);
        Assert.Null(body);
    }

    [Fact]
    public async Task Returns_503_On_Every_5th_Call_With_Empty_Body()
    {
        var counter = new InMemoryCallCounter();
        var clock = new FakeClock { UtcNow = new DateTime(2026, 3, 11, 0, 0, 0, DateTimeKind.Utc) };
        var weather = new FakeWeatherService(25.0); // below 30, normal hot coffee
        var svc = new CoffeeService(counter, clock, weather);

        for (int i = 1; i <= 4; i++)
        {
            var (s, b) = await svc.BrewAsync();
            Assert.Equal(200, s);
            Assert.NotNull(b);
        }

        var (status5, body5) = await svc.BrewAsync();
        Assert.Equal(503, status5);
        Assert.Null(body5);
    }

    [Fact]
    public async Task April_1_Overrides_5th_Call_Rule()
    {
        var counter = new InMemoryCallCounter();
        var clock = new FakeClock { UtcNow = new DateTime(2026, 4, 1, 12, 0, 0, DateTimeKind.Utc) };
        var weather = new FakeWeatherService(35.0); // should still be ignored
        var svc = new CoffeeService(counter, clock, weather);

        for (int i = 1; i <= 5; i++)
        {
            var (status, body) = await svc.BrewAsync();
            Assert.Equal(418, status);
            Assert.Null(body);
        }
    }

    [Fact]
    public async Task Returns_Iced_Coffee_Message_When_Temp_Above_30()
    {
        var counter = new InMemoryCallCounter();
        var clock = new FakeClock { UtcNow = new DateTime(2026, 3, 11, 0, 0, 0, DateTimeKind.Utc) };
        var weather = new FakeWeatherService(31.0); // > 30 => iced coffee [1](https://billyardinsurance-my.sharepoint.com/personal/angelou_thebig_ca/_layouts/15/Doc.aspx?sourcedoc=%7B53F87877-6F7D-493C-B498-EDCAB345CC02%7D&file=Developer%20Technical%20Test..docx&action=default&mobileredirect=true&DefaultItemOpen=1)
        var svc = new CoffeeService(counter, clock, weather);

        var (status, body) = await svc.BrewAsync();

        Assert.Equal(200, status);
        Assert.NotNull(body);
        Assert.Equal("Your refreshing iced coffee is ready", body!.message);
    }
}