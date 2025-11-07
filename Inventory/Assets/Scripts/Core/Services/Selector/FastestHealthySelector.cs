using System.Collections.Generic;
using System.Linq;
using Core.Services.Monitor;

namespace Inventory.Core.Services.Selector
{
    public class FastestHealthySelector : IServiceSelector
    {
        private readonly IPerformanceTracker _tracker;

        public FastestHealthySelector(IPerformanceTracker tracker) => _tracker = tracker;

        public IEnumerable<IServiceMonitor> SelectAvailableServices(IEnumerable<IServiceMonitor> monitors)
        {
            return monitors
                .Where(m => m.IsHealthy && m.IsAvailable)
                .OrderBy(m => _tracker.GetAverageResponseTime(m.ServiceName));
        }
    }
}
