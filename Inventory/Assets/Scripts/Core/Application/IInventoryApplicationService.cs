using System;
using System.Threading.Tasks;
using Inventory.Core.Models;

namespace Inventory.Core.Application
{
    public interface IInventoryApplicationService
    {
        Task<InventoryOperationResult> ProcessInventoryImageAsync(
            byte[] imageData,
            Id containerId,
            string userHint,
            IProgress<RecognitionProgress> progress,
            System.Threading.CancellationToken cancellationToken);
    }
}
