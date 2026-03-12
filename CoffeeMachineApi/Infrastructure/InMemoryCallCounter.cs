
using System.Threading;

namespace CoffeeMachineApi.Infrastructure;

public sealed class InMemoryCallCounter : ICallCounter
{
    private int _count = 0;

    public int Increment() => Interlocked.Increment(ref _count);
}
