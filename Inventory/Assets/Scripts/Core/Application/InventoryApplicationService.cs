using System;
using System.Linq;
using System.Threading.Tasks;
using Inventory.Core.Application;
using Inventory.Core.Models;
using Inventory.Core.Services.Vision;
using Inventory.Core.Utils;

namespace Inventory.Core.Application
{
    public class InventoryApplicationService : IInventoryApplicationService
    {
        private readonly IVisionService _visionService;
        private readonly IImageOptimizer _imageOptimizer;
        private readonly ILogger _logger;
        private readonly ISystemClock _systemClock;
        private readonly Id _currentUserId; // Assuming a way to get the current user

        private const float ProgressOptimizingImage = 0.1f;
        private const float ProgressAnalyzingWithAI = 0.3f;
        private const float ProgressProcessingResults = 0.7f;
        private const float ProgressSavingItems = 0.9f;

        public InventoryApplicationService(IVisionService visionService,
            IImageOptimizer imageOptimizer,
            ILogger logger,
            ISystemClock systemClock,
            Id currentUserId)
        {
            _visionService = visionService;
            _imageOptimizer = imageOptimizer;
            _logger = logger;
            _systemClock = systemClock;
            _currentUserId = currentUserId;
        }

        public async Task<InventoryOperationResult> ProcessInventoryImageAsync(
            byte[] imageData,
            Id containerId,
            string userHint,
            IProgress<RecognitionProgress> progress,
            System.Threading.CancellationToken cancellationToken)
        {
            _logger.LogInfo($"Starting inventory processing for container: {containerId}");

            try
            {
                // Step 1: Image preprocessing
                progress?.Report(new RecognitionProgress
                    { Stage = "Optimizing image...", Progress = ProgressOptimizingImage });
                var optimizedImage = await _imageOptimizer.OptimizeAsync(imageData);

                // Step 2: AI Vision Recognition
                progress?.Report(new RecognitionProgress
                    { Stage = "Analyzing with AI...", Progress = ProgressAnalyzingWithAI });
                var context = new VisionPromptContext(containerId.ToString(), userHint);
                var prompt = VisionPromptFactory.Create(context);
                var visionResult =
                    await _visionService.RecognizeObjectsAsync(optimizedImage, prompt, cancellationToken);

                if (!visionResult.Success)
                {
                    return new InventoryOperationResult { Success = false, ErrorMessage = visionResult.ErrorMessage };
                }

                // Step 3: Transform to domain models
                progress?.Report(new RecognitionProgress
                    { Stage = "Processing results...", Progress = ProgressProcessingResults });
                var inventoryItems = TransformToInventoryItems(visionResult.Objects, containerId);

                // Step 4: Persistence (simulated)
                progress?.Report(new RecognitionProgress { Stage = "Saving items...", Progress = ProgressSavingItems });
                _logger.LogInfo($"Successfully processed {inventoryItems.Length} items for container {containerId}");

                return new InventoryOperationResult
                {
                    Success = true,
                    Items = inventoryItems,
                    ContainerId = containerId.ToString(),
                    ServiceUsed = visionResult.ServiceUsed,
                    ProcessingTime = visionResult.ProcessingTime
                };
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning($"Operation cancelled for container: {containerId}");
                return new InventoryOperationResult { Success = false, ErrorMessage = "Operation cancelled by user" };
            }
            catch (Exception ex)
            {
                _logger.LogException(ex);
                return new InventoryOperationResult
                    { Success = false, ErrorMessage = "An unexpected error occurred. Please see logs for details." };
            }
        }

        private InventoryItem[] TransformToInventoryItems(IdentifiedObject[] objects, Id containerId)
        {
            var now = _systemClock.UtcNow;
            return objects.Select(obj => new InventoryItem(
                id: new Id(Guid.NewGuid().ToString()),
                containerId: containerId,
                objectName: obj.Name,
                quantity: obj.Quantity,
                timestamp: now,
                userId: _currentUserId
            )).ToArray();
        }
    }
}
