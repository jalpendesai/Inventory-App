using System;

namespace Inventory.Core.Models
{
    public class InventoryOperationResult
    {
        public bool Success { get; set; }
        public InventoryItem[] Items { get; set; }
        public string ContainerId { get; set; }
        public string ServiceUsed { get; set; }
        public TimeSpan ProcessingTime { get; set; }
        public string ErrorMessage { get; set; }
    }
}
