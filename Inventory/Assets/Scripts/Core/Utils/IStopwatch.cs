using System;

namespace Inventory.Core.Utils
{
    public interface IStopwatch
    {
        void Start();
        void Stop();
        TimeSpan Elapsed { get; }
    }
}
