using System.Threading.Tasks;
using Inventory.Core.Services.Vision;

namespace Inventory.Tests.Editor.Core
{
    public class MockImageOptimizer : IImageOptimizer
    {
        public Task<byte[]> OptimizeAsync(byte[] imageData)
        {
            return Task.FromResult(imageData);
        }
    }
}
