using System.Threading;
using System.Threading.Tasks;
using Inventory.Core.Models;

namespace Inventory.Core.Services.Vision
{
    /// <summary>
    /// Contract for AI vision services with failover support
    /// Enables hot-swapping between AI models without client code changes
    /// </summary>
    public interface IVisionService
    {
        Task<VisionRecognitionResult> RecognizeObjectsAsync(
            byte[] imageData,
            string prompt,
            CancellationToken cancellationToken = default);
        
        bool IsAvailable { get; }
        string ServiceName { get; }
    }
}
