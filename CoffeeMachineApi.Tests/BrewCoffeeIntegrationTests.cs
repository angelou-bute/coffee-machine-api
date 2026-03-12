using CoffeeMachineApi.Infrastructure;
using CoffeeMachineApi.Services;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Xunit;

public class BrewCoffeeIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public BrewCoffeeIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }


    [Fact]
    public async Task Every_5th_call_returns_503_with_empty_body()
    {
        for (int i = 1; i <= 4; i++)
            Assert.Equal(HttpStatusCode.OK, (await _client.GetAsync("/brew-coffee")).StatusCode);

        var fifth = await _client.GetAsync("/brew-coffee");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, fifth.StatusCode);

        var body = await fifth.Content.ReadAsStringAsync();
        Assert.True(string.IsNullOrWhiteSpace(body));
    }

    [Fact]
    public async Task April_1_returns_418_with_empty_body()
    {
        // Create a special factory that overrides IClock only for this test
        var aprilFactory = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Remove existing IClock registration
                var existing = services.Single(d => d.ServiceType == typeof(IClock));
                services.Remove(existing);

                // Add April 1 clock
                services.AddSingleton<IClock, AprilFirstClock>();
            });
        });

        var aprilClient = aprilFactory.CreateClient();

        var response = await aprilClient.GetAsync("/brew-coffee");
        Assert.Equal((HttpStatusCode)418, response.StatusCode);

        var body = await response.Content.ReadAsStringAsync();
        Assert.True(string.IsNullOrWhiteSpace(body));
    }


    [Fact]
    public async Task Get_brew_coffee_returns_200_and_json_body_initially()
    {
        var response = await _client.GetAsync("/brew-coffee");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var contentType = response.Content.Headers.ContentType?.MediaType;
        Assert.Equal("application/json", contentType);

        var body = await response.Content.ReadAsStringAsync();
        Assert.False(string.IsNullOrWhiteSpace(body));
    }


    [Fact]
    public async Task Returns_Iced_Coffee_Message_When_Temp_Above_30()
    {
        var counter = new InMemoryCallCounter();
        var clock = new FakeClock { UtcNow = new DateTime(2026, 3, 11, 0, 0, 0, DateTimeKind.Utc) };
        var weather = new FakeWeatherService(31.0);

        var svc = new CoffeeService(counter, clock, weather);
        var (status, body) = await svc.BrewAsync();

        Assert.Equal(200, status);
        Assert.Equal("Your refreshing iced coffee is ready", body!.message);
    }

}
