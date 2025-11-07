namespace Inventory.Core.Services.Monitor
{
    public interface ICircuitBreaker
    {
        void OnSuccess();
        void OnFailure();
        bool AllowsExecution { get; }
    }
}
