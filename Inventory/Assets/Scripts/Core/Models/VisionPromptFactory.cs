namespace Inventory.Core.Models
{
    /// <summary>
    /// Factory to create prompts for AI Vision models.
    /// </summary>
    public class VisionPromptFactory
    {
        public static string Create(VisionPromptContext context)
        {
            var prompt = $"Identify ALL objects in this image from '{context.ContainerName}'. ";

            if (!string.IsNullOrEmpty(context.UserHint))
            {
                prompt += $"Context: {context.UserHint}. ";
            }

            prompt +=
                "Return a JSON array, where each object has keys: \"objectName\", \"category\", and \"quantity\". Be specific with object names.";

            return prompt;
        }
    }
}
