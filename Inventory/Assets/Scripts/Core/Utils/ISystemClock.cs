using System;

namespace Inventory.Core.Utils
{
    public interface ISystemClock
    {
        DateTime UtcNow { get; }
    }
}
