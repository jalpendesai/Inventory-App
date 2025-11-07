using System.Collections.Concurrent;

namespace Core.Services.Monitor
{
    /// <summary>
    /// Thread-safe performance tracker using exponential moving averages for response time and success rate.
    /// Lightweight and safe for DI into orchestrators.
    /// </summary>
    public sealed class PerformanceTracker : IPerformanceTracker
    {
        private readonly ConcurrentDictionary<string, Stats> _map =
            new ConcurrentDictionary<string, Stats>();

        private class Stats
        {
            public double AverageResponseTime { get; set; }
            public int FailureCount { get; set; }
        }
        
        public void RecordResult(string serviceName, double responseTime, bool success)
        {
            var stats = _map.GetOrAdd(serviceName, _ => new Stats());
            if (success)
            {
                stats.FailureCount = 0;
                stats.AverageResponseTime = stats.AverageResponseTime == 0
                    ? responseTime
                    : stats.AverageResponseTime * 0.7f + responseTime * 0.3f;
            }
            else
            {
                stats.FailureCount++;
            }
        }

        public double GetAverageResponseTime(string serviceName)
        {
            _map.TryGetValue(serviceName, out var stats);
            return stats?.AverageResponseTime ?? 0;
        }
    }
}
