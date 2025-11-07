namespace Inventory.Core.Models
{
    /// <summary>
    /// Provides context for an AI vision recognition request.
    /// </summary>
    public class VisionPromptContext
    {
        public string ContainerName { get; set; }
        public string UserHint { get; set; }

        public VisionPromptContext(string containerName, string userHint = null)
        {
            ContainerName = containerName;
            UserHint = userHint;
        }
    }
}
