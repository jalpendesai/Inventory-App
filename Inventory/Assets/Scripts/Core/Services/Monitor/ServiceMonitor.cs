using System;
using System.Threading.Tasks;
using Core.Services.Monitor;
using Inventory.Core.Models;
using Inventory.Core.Services.Vision;
using Inventory.Core.Utils;

namespace Inventory.Core.Services.Monitor
{
    public class ServiceMonitor : IServiceMonitor
    {
        private readonly IVisionService _service;
        private readonly ICircuitBreaker _circuitBreaker;
        private readonly IPerformanceTracker _tracker;
        private readonly Func<IStopwatch> _stopwatchFactory;

        public string ServiceName => _service.ServiceName;
        public bool IsHealthy => _circuitBreaker.AllowsExecution;
        public bool IsAvailable => _service.IsAvailable;

        public ServiceMonitor(IVisionService service, ICircuitBreaker breaker, IPerformanceTracker tracker, Func<IStopwatch> stopwatchFactory)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _circuitBreaker = breaker ?? throw new ArgumentNullException(nameof(breaker));
            _tracker = tracker ?? throw new ArgumentNullException(nameof(tracker));
            _stopwatchFactory = stopwatchFactory ?? throw new ArgumentNullException(nameof(stopwatchFactory));
        }

        public async Task<VisionRecognitionResult> ExecuteAsync(
            Func<IVisionService, Task<VisionRecognitionResult>> operation)
        {
            if (!_circuitBreaker.AllowsExecution)
                throw new InvalidOperationException($"{ServiceName} is in circuit-breaker open state.");

            try
            {
                var stopwatch = _stopwatchFactory();
                stopwatch.Start();
                
                var result = await operation(_service);
                stopwatch.Stop();
                
                _tracker.RecordResult(ServiceName, stopwatch.Elapsed.TotalSeconds, result.Success);

                if (result.Success)
                {
                    _circuitBreaker.OnSuccess();
                }
                else
                {
                    _circuitBreaker.OnFailure();
                }

                return result;
            }
            catch
            {
                _circuitBreaker.OnFailure();
                throw;
            }
        }
    }
}
