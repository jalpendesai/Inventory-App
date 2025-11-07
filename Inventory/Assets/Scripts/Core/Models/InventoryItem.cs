using System;

namespace Inventory.Core.Models
{
    /// <summary>
    /// Domain model for inventory items
    /// </summary>
    public class InventoryItem
    {
        public Id Id { get; }
        public Id ContainerId { get; }
        public string ObjectName { get; }
        public int Quantity { get; }
        public Uri ImageThumbnailUrl { get; }
        public DateTimeOffset Timestamp { get; }
        public Id UserId { get; }

        public InventoryItem(
            Id id,
            Id containerId,
            string objectName,
            int quantity,
            DateTimeOffset timestamp,
            Id userId,
            Uri imageThumbnailUrl = null)
        {
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");

            Id = id ?? throw new ArgumentNullException(nameof(id));
            ContainerId = containerId ?? throw new ArgumentNullException(nameof(containerId));
            ObjectName = !string.IsNullOrWhiteSpace(objectName)
                ? objectName
                : throw new ArgumentNullException(nameof(objectName));
            Quantity = quantity;
            Timestamp = timestamp;
            UserId = userId ?? throw new ArgumentNullException(nameof(userId));
            ImageThumbnailUrl = imageThumbnailUrl;
        }
    }
}
