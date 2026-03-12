
namespace CoffeeMachineApi.Infrastructure;

public interface IClock
{
    DateTime UtcNow { get; }
}
