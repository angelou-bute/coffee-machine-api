using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoffeeMachineApi.Infrastructure;

public sealed class AprilFirstClock : IClock
{
    public DateTime UtcNow => new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc);
}

