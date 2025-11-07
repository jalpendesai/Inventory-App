using System;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Core.Application;
using Inventory.Core.Models;
using Inventory.Core.Utils;

namespace Inventory.Presentation.Presenters
{
    /// <summary>
    /// MVP Presenter: Mediates between the View and the Application Service layer.
    /// Its primary role is to translate UI events into application service calls
    /// and to forward results back to the UI for display.
    /// </summary>
    public class InventoryPresenter : IDisposable
    {
        private readonly IInventoryApplicationService _applicationService;
        private readonly ILogger _logger;
        private readonly CancellationTokenSource _cts;

        public event Action<RecognitionProgress> OnRecognitionProgress;
        public event Action<InventoryOperationResult> OnOperationCompleted;

        public InventoryPresenter(IInventoryApplicationService applicationService, ILogger logger)
        {
            _applicationService = applicationService;
            _logger = logger;
            _cts = new CancellationTokenSource();
        }

        /// <summary>
        /// Initiates the inventory processing workflow by calling the application service.
        /// </summary>
        public async Task ProcessInventoryImageAsync(byte[] imageData, string containerId, string userHint = null)
        {
            try
            {
                var progress = new Progress<RecognitionProgress>(p => OnRecognitionProgress?.Invoke(p));
                var container = new Id(containerId);

                var result = await _applicationService.ProcessInventoryImageAsync(
                    imageData,
                    container,
                    userHint,
                    progress,
                    _cts.Token
                );

                OnOperationCompleted?.Invoke(result);
            }
            catch (Exception ex)
            {
                // Catch exceptions from creating ContainerId or other synchronous setup
                _logger.LogException(ex);
                OnOperationCompleted?.Invoke(new InventoryOperationResult
                {
                    Success = false,
                    ErrorMessage = "An unexpected error occurred before processing could start."
                });
            }
        }

        public void Dispose()
        {
            _cts?.Cancel();
            _cts?.Dispose();
        }
    }
}
