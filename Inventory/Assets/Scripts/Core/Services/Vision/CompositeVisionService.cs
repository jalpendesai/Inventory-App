using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Services.Monitor;
using Inventory.Core.Models;
using Inventory.Core.Services.Selector;
using Inventory.Core.Utils;

namespace Inventory.Core.Services.Vision
{
    /// <summary>
    /// Orchestrates multiple vision services with intelligent failover and performance-based routing.
    /// Circuit Breaker: Prevents cascading failures by temporarily disabling failed services.
    /// Performance: Tracks success rates and automatically prioritizes faster services.
    /// </summary>
    public class CompositeVisionService : IVisionService
    {
        private readonly IEnumerable<IServiceMonitor> _serviceMonitors;
        private readonly IServiceSelector _serviceSelector;
        private readonly ILogger _logger;

        public bool IsAvailable => _serviceMonitors.Any(s => s.IsHealthy);
        public string ServiceName => "Composite (OpenAI + Gemini)";


        public CompositeVisionService(IEnumerable<IServiceMonitor> serviceMonitors,
            IServiceSelector serviceSelector,
            ILogger logger)
        {
            _serviceMonitors = serviceMonitors ?? throw new ArgumentNullException(nameof(serviceMonitors));
            _serviceSelector = serviceSelector ?? throw new ArgumentNullException(nameof(serviceSelector));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<VisionRecognitionResult> RecognizeObjectsAsync(
            byte[] imageData,
            string prompt,
            CancellationToken cancellationToken = default)
        {
            // Input validation
            if (imageData == null || imageData.Length == 0)
            {
                _logger.LogError("Recognition failed: Empty image data");
                return new VisionRecognitionResult
                {
                    Success = false,
                    ErrorMessage = "Image data is required for vision recognition."
                };
            }

            if (string.IsNullOrWhiteSpace(prompt))
            {
                _logger.LogWarning("Recognition with empty prompt");
                prompt = "Identify objects in this image";
            }

            var availableServices = _serviceSelector.SelectAvailableServices(_serviceMonitors).ToList();

            if (!availableServices.Any())
            {
                _logger.LogError("All vision services are unavailable (circuit breaker active)");
                return new VisionRecognitionResult
                {
                    Success = false,
                    ErrorMessage = "All AI services temporarily unavailable. Please try again later."
                };
            }

            Exception lastException = null;

            foreach (var service in availableServices)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    _logger.LogInfo("Recognition operation canceled by request");
                    return new VisionRecognitionResult
                    {
                        Success = false,
                        ErrorMessage = "Operation was canceled."
                    };
                }

                try
                {
                    _logger.LogInfo($"Attempting recognition with {service.ServiceName}");

                    var result = await service.ExecuteAsync(s =>
                        s.RecognizeObjectsAsync(imageData, prompt, cancellationToken));
                    
                    result.ServiceUsed = service.ServiceName;
                    
                    if (result.Success)
                    {
                        _logger.LogInfo($"Recognition successful with {service.ServiceName}");

                        return result;
                    }

                    lastException = new Exception(result.ErrorMessage ?? "Unknown error");
                    _logger.LogWarning($"{service.ServiceName} failed: {result.ErrorMessage}");
                }
                catch (Exception ex)
                {
                    lastException = ex;
                    _logger.LogWarning($"{service.ServiceName} failed: {ex.Message}");
                }
            }

            return new VisionRecognitionResult
            {
                Success = false,
                ErrorMessage = $"All services failed. Last error: {lastException?.Message ?? "Unknown error"}"
            };
        }
    }
}
