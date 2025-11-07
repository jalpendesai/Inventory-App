using System;
using System.Threading.Tasks;
using Core.Services.Monitor;
using Inventory.Core.Models;
using Inventory.Core.Services.Vision;

namespace Inventory.Tests.Editor.Utils
{
    public class MockServiceMonitor : IServiceMonitor
    {
        public string ServiceName { get; set; } = "MockService";
        public bool IsHealthy { get; set; } = true;
        public bool IsAvailable { get; set; } = true;
        
        public Func<Task<VisionRecognitionResult>> ExecuteAsyncFunc { get; set; }
        
        public Task<VisionRecognitionResult> ExecuteAsync(Func<IVisionService, Task<VisionRecognitionResult>> operation)
        {
            if (ExecuteAsyncFunc == null)
            {
                return Task.FromResult(new VisionRecognitionResult
                {
                    Success = true,
                    ServiceUsed = ServiceName,
                    Objects = Array.Empty<IdentifiedObject>()
                });
            }
            return ExecuteAsyncFunc();
        }
    }
}
