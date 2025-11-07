using System;
using Inventory.Core.Utils;

namespace Inventory.Tests.Editor.Utils
{
    public class MockSystemClock : ISystemClock
    {
        private DateTime _utcNow;

        public MockSystemClock(DateTime initialUtcNow)
        {
            _utcNow = initialUtcNow;
        }

        public DateTime UtcNow => _utcNow;

        public void Advance(TimeSpan amount)
        {
            _utcNow += amount;
        }
    }
}
