namespace Inventory.Core.Services.Vision
{
    /// <summary>                                                                                                                                                                                           │
    /// Configuration for the circuit breaker                                                                                                                                    │
    /// </summary>                                                                                                                                                                                          │
    public class CircuitBreakerConfig
    {
        public int FailureThreshold { get; }
        public int CircuitResetSeconds { get; }
        
        public CircuitBreakerConfig(int failureThreshold = 3, int circuitResetSeconds = 60)
        {
            FailureThreshold = failureThreshold;
            CircuitResetSeconds = circuitResetSeconds;
        }
    }
}
