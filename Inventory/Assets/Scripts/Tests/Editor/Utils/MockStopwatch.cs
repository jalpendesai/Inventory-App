using System;
using Inventory.Core.Utils;

namespace Inventory.Tests.Editor.Utils
{
    public class MockStopwatch : IStopwatch
    {
        public TimeSpan Elapsed { get; set; } = TimeSpan.FromMilliseconds(100);

        public void Start()
        {
        }

        public void Stop()
        {
        }
    }
}
