
using CoffeeMachineApi.Infrastructure;
using CoffeeMachineApi.Services;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
    {
        options.SuppressMapClientErrors = true;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<ICallCounter, InMemoryCallCounter>();
builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddTransient<ICoffeeService, CoffeeService>();

// Extra credit additions:
builder.Services.AddMemoryCache();
builder.Services.Configure<OpenWeatherOptions>(builder.Configuration.GetSection("OpenWeather"));

builder.Services.AddHttpClient<IWeatherService, OpenWeatherService>(client =>
{
    client.BaseAddress = new Uri("https://api.openweathermap.org/"); 
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program { }
