using System;
using Inventory.Core.Services.Vision;
using Inventory.Core.Utils;

namespace Inventory.Core.Services.Monitor
{
    public class CircuitBreaker : ICircuitBreaker
    {
        private DateTime? _circuitOpenedAt;
        private int _failureCount;

        private readonly CircuitBreakerConfig _config;
        private readonly ISystemClock _systemClock;

        public CircuitBreaker(CircuitBreakerConfig config, ISystemClock systemClock)
        {
            _config = config;
            _systemClock = systemClock;
        }

        public void OnSuccess()
        {
            _failureCount = 0;
            _circuitOpenedAt = null;
        }

        public void OnFailure()
        {
            _failureCount++;
            if (_failureCount >= _config.FailureThreshold)
            {
                _circuitOpenedAt = _systemClock.UtcNow;
            }
        }

        public bool AllowsExecution
        {
            get
            {
                if (_circuitOpenedAt.HasValue)
                {
                    var elapsed = (_systemClock.UtcNow - _circuitOpenedAt.Value).TotalSeconds;
                    if (elapsed > _config.CircuitResetSeconds)
                    {
                        // Reset the circuit
                        _failureCount = 0;
                        _circuitOpenedAt = null;
                        return true;
                    }

                    return false;
                }

                return _failureCount < _config.FailureThreshold;
            }
        }
    }
}
