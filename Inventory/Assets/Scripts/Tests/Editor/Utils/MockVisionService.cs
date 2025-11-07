using System;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Core.Models;
using Inventory.Core.Services.Vision;

namespace Inventory.Tests.Editor.Core
{
    public class MockVisionService : IVisionService
    {
        public bool IsAvailable { get; set; } = true;
        public string ServiceName { get; set; } = "MockVision";
        public Func<Task<VisionRecognitionResult>> RecognizeObjectsAsyncFunc { get; set; }

        public Task<VisionRecognitionResult> RecognizeObjectsAsync(byte[] imageData,
            string prompt,
            CancellationToken cancellationToken = default)
        {
            if (RecognizeObjectsAsyncFunc == null)
            {
                return Task.FromResult(new VisionRecognitionResult
                {
                    Success = true,
                    ServiceUsed = ServiceName,
                    Objects = Array.Empty<IdentifiedObject>()
                });
            }
            
            return RecognizeObjectsAsyncFunc();
        }
    }
}