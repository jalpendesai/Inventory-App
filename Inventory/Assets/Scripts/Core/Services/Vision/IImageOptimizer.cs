using System.Threading.Tasks;

namespace Inventory.Core.Services.Vision
{
    public interface IImageOptimizer
    {
        Task<byte[]> OptimizeAsync(byte[] imageData);
    }
}
