using System;

namespace Inventory.Core.Models
{
    /// <summary>
    /// Encapsulates vision recognition results with metadata
    /// </summary>
    public class VisionRecognitionResult
    {
        public bool Success { get; set; }
        public IdentifiedObject[] Objects { get; set; }
        public string RawJsonResponse { get; set; }
        public string ErrorMessage { get; set; }
        public string ServiceUsed { get; set; }
        public TimeSpan ProcessingTime { get; set; }
    }
}
