using CoffeeMachineApi.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public sealed class FakeClock : IClock
{
    public DateTime UtcNow { get; set; }
}

