using System;
using System.Threading.Tasks;
using Inventory.Core.Models;
using Inventory.Core.Services.Vision;

namespace Core.Services.Monitor
{
    public interface IServiceMonitor
    {
        string ServiceName { get; }
        bool IsHealthy { get; }
        bool IsAvailable { get; }

        Task<VisionRecognitionResult> ExecuteAsync(
            Func<IVisionService, Task<VisionRecognitionResult>> operation);
    }
}
