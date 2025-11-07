using System;
using System.Threading.Tasks;
using Inventory.Core.Application;
using Inventory.Core.Models;

namespace Inventory.Tests.Editor.Core
{
    public class MockInventoryApplicationService : IInventoryApplicationService
    {
        public Func<byte[], Id, string, IProgress<RecognitionProgress>, System.Threading.CancellationToken,
            Task<InventoryOperationResult>> ProcessInventoryImageAsyncFunc { get; set; }

        public Task<InventoryOperationResult> ProcessInventoryImageAsync(byte[] imageData,
            Id containerId,
            string userHint,
            IProgress<RecognitionProgress> progress,
            System.Threading.CancellationToken cancellationToken)
        {
            return ProcessInventoryImageAsyncFunc != null
                ? ProcessInventoryImageAsyncFunc(imageData, containerId, userHint, progress, cancellationToken)
                : Task.FromResult(
                    new InventoryOperationResult { Success = false, ErrorMessage = "Mock not configured" });
        }
    }
}
