using System.Collections.Generic;
using Core.Services.Monitor;

namespace Inventory.Core.Services.Selector
{
    public interface IServiceSelector
    {
        IEnumerable<IServiceMonitor> SelectAvailableServices(IEnumerable<IServiceMonitor> monitors);
    }
}
