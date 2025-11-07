using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Inventory.Core.Models;
using Inventory.Core.Services.Vision;
using Inventory.Core.Utils;
using NUnit.Framework;
using System.Linq;
using Core.Services.Monitor;
using Inventory.Core.Services.Selector;
using Inventory.Tests.Editor.Utils;

namespace Inventory.Tests.Editor.Core
{
    [TestFixture]
    public class CompositeVisionServiceTests
    {
        private ILogger _logger;
        private MockSystemClock _systemClock;
        private CircuitBreakerConfig _circuitBreakerConfig;
        private CompositeVisionService _compositeService;
        private List<MockServiceMonitor> _mockServiceMonitors;
        private IServiceSelector _serviceSelector;
        private IPerformanceTracker _performanceTracker;

        [SetUp]
        public void SetUp()
        {
            _logger = new MockLogger();
            _systemClock = new MockSystemClock(DateTime.UtcNow);
            _circuitBreakerConfig = new CircuitBreakerConfig(failureThreshold: 2, circuitResetSeconds: 30);
            _performanceTracker = new PerformanceTracker();
            _serviceSelector = new FastestHealthySelector(_performanceTracker);

            _mockServiceMonitors = new List<MockServiceMonitor>
            {
                new MockServiceMonitor { ServiceName = "Service1" },
                new MockServiceMonitor { ServiceName = "Service2" }
            };

            _compositeService = new CompositeVisionService(_mockServiceMonitors, _serviceSelector, _logger);
        }

        [Test]
        public async Task RecognizeObjectsAsync_PrimaryServiceSucceeds_ReturnsSuccess()
        {
            var primaryService = new MockServiceMonitor
            {
                ServiceName = "Primary",
                ExecuteAsyncFunc = () => Task.FromResult(new VisionRecognitionResult { Success = true })
            };
            var services = new[] { primaryService };
            var compositeService =
                new CompositeVisionService(services, _serviceSelector, _logger);

            var result = await compositeService.RecognizeObjectsAsync(new byte[2], "Identify this");

            Assert.IsTrue(result.Success);
            Assert.AreEqual("Primary", result.ServiceUsed);
        }

        [Test]
        public async Task RecognizeObjectsAsync_AllServicesHealthy_UsesFirstService()
        {
            // Arrange
            var result1 = new VisionRecognitionResult
            {
                Success = true,
                Objects = new[] { new IdentifiedObject("Item1", 1) }
            };

            _mockServiceMonitors[0].ExecuteAsyncFunc = () => Task.FromResult(result1);

            // Act
            var result = await _compositeService.RecognizeObjectsAsync(
                new byte[2], "test prompt");

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.Objects.Count());
            Assert.AreEqual("Item1", result.Objects.First().Name);
            Assert.AreEqual("Service1", result.ServiceUsed);
        }

        [Test]
        public async Task RecognizeObjectsAsync_FirstServiceFails_FallsBackToSecond()
        {
            // Arrange
            _mockServiceMonitors[0].ExecuteAsyncFunc = () =>
                Task.FromResult(new VisionRecognitionResult { Success = false, ErrorMessage = "Failed" });

            _mockServiceMonitors[1].ExecuteAsyncFunc = () =>
                Task.FromResult(new VisionRecognitionResult
                {
                    Success = true,
                    Objects = new[] { new IdentifiedObject("Item2", 1) }
                });

            // Act
            var result = await _compositeService.RecognizeObjectsAsync(
                new byte[2], "test prompt");

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual("Item2", result.Objects.First().Name);
            Assert.AreEqual("Service2", result.ServiceUsed);
        }

        [Test]
        public async Task RecognizeObjectsAsync_AllServicesFail_ReturnsError()
        {
            // Arrange
            _mockServiceMonitors[0].ExecuteAsyncFunc = () =>
                Task.FromResult(new VisionRecognitionResult { Success = false, ErrorMessage = "Error1" });

            _mockServiceMonitors[1].ExecuteAsyncFunc = () =>
                Task.FromResult(new VisionRecognitionResult { Success = false, ErrorMessage = "Error2" });

            // Act
            var result = await _compositeService.RecognizeObjectsAsync(
                new byte[2], "test prompt");

            // Assert
            Assert.IsFalse(result.Success);
            Assert.IsTrue(result.ErrorMessage.Contains("Error2"));
        }

        [Test]
        public async Task RecognizeObjectsAsync_CircuitBreaker_DisablesFailedService()
        {
            // Arrange - Make first service fail twice (threshold)
            _mockServiceMonitors[0].ExecuteAsyncFunc = () =>
                Task.FromResult(new VisionRecognitionResult { Success = false, ErrorMessage = "Error" });

            _mockServiceMonitors[1].ExecuteAsyncFunc = () =>
                Task.FromResult(new VisionRecognitionResult
                {
                    Success = true,
                    Objects = new[] { new IdentifiedObject("Backup", 1) }
                });

            // Act - Fail twice to trigger circuit breaker
            await _compositeService.RecognizeObjectsAsync(new byte[2], "test");
            await _compositeService.RecognizeObjectsAsync(new byte[2], "test");

            // Make first service return success (but it shouldn't be called)
            _mockServiceMonitors[0].ExecuteAsyncFunc = () =>
                Task.FromResult(new VisionRecognitionResult
                {
                    Success = true,
                    Objects = new[] { new IdentifiedObject("Primary", 1) }
                });

            var result = await _compositeService.RecognizeObjectsAsync(new byte[2], "test");

            // Assert - First service should be used due to circuit breaker
            Assert.IsTrue(result.Success);
            Assert.AreEqual("Primary", result.Objects.First().Name);
            Assert.AreEqual("Service1", result.ServiceUsed);
        }

        [Test]
        public async Task RecognizeObjectsAsync_CircuitReset_ReEnablesService()
        {
            // Arrange - Make first service fail to open circuit
            _mockServiceMonitors[0].ExecuteAsyncFunc = () =>
                Task.FromResult(new VisionRecognitionResult { Success = false, ErrorMessage = "Error" });

            _mockServiceMonitors[1].ExecuteAsyncFunc = () =>
                Task.FromResult(new VisionRecognitionResult { Success = true });

            // Act - Fail twice to trigger circuit breaker
            await _compositeService.RecognizeObjectsAsync(new byte[2], "test");
            await _compositeService.RecognizeObjectsAsync(new byte[2], "test");

            // Advance time past circuit reset period
            _systemClock.Advance(TimeSpan.FromSeconds(_circuitBreakerConfig.CircuitResetSeconds + 1));
            
            // Make first service return success
            _mockServiceMonitors[0].ExecuteAsyncFunc = () =>
                Task.FromResult(new VisionRecognitionResult
                {
                    Success = true,
                    Objects = new[] { new IdentifiedObject("Recovered", 1) }
                });

            var result = await _compositeService.RecognizeObjectsAsync(new byte[2], "test");

            // Assert - First service should be used again
            Assert.IsTrue(result.Success);
            Assert.AreEqual("Recovered", result.Objects.First().Name);
        }

        [Test]
        public async Task RecognizeObjectsAsync_PrimaryServiceFails_FailoverToSecondarySucceeds_ReturnsSuccess()
        {
            var primaryService = new MockServiceMonitor
            {
                ServiceName = "Primary",
                ExecuteAsyncFunc = () => Task.FromResult(new VisionRecognitionResult
                    { Success = false, ErrorMessage = "Primary failed" })
            };
            var secondaryService = new MockServiceMonitor
            {
                ServiceName = "Secondary",
                ExecuteAsyncFunc = () => Task.FromResult(new VisionRecognitionResult { Success = true })
            };
            var services = new[] { primaryService, secondaryService };
            var compositeService =
                new CompositeVisionService(services, _serviceSelector, _logger);

            var result = await compositeService.RecognizeObjectsAsync(new byte[2], "Identify this");

            Assert.IsTrue(result.Success);
            Assert.AreEqual("Secondary", result.ServiceUsed);
        }

        [Test]
        public async Task RecognizeObjectsAsync_AllServicesFail_ReturnsFailure()
        {
            var config = new CircuitBreakerConfig();
            var primaryService = new MockServiceMonitor
            {
                ServiceName = "Primary",
                ExecuteAsyncFunc = () => Task.FromResult(new VisionRecognitionResult
                    { Success = false, ErrorMessage = "Primary failed" })
            };
            var secondaryService = new MockServiceMonitor
            {
                ServiceName = "Secondary",
                ExecuteAsyncFunc = () => Task.FromResult(new VisionRecognitionResult
                    { Success = false, ErrorMessage = "Secondary failed" })
            };
            var services = new[] { primaryService, secondaryService };
            var compositeService =
                new CompositeVisionService(services, _serviceSelector, _logger);

            var result = await compositeService.RecognizeObjectsAsync(new byte[2], "Identify this");

            Assert.IsFalse(result.Success);
        }

        [Test]
        public async Task RecognizeObjectsAsync_PrimaryFailsThreshold_CircuitOpens_DoesNotCallPrimary()
        {
            var config = new CircuitBreakerConfig(failureThreshold: 2, circuitResetSeconds: 10);
            var primaryService = new MockServiceMonitor
            {
                ServiceName = "Primary",
                ExecuteAsyncFunc = () => Task.FromResult(new VisionRecognitionResult
                    { Success = false, ErrorMessage = "Primary failed" })
            };
            var secondaryService = new MockServiceMonitor
            {
                ServiceName = "Secondary",
                ExecuteAsyncFunc = () => Task.FromResult(new VisionRecognitionResult { Success = true })
            };
            var services = new[] { primaryService, secondaryService };
            var compositeService =
                new CompositeVisionService(services, _serviceSelector, _logger);

            // Act
            await compositeService.RecognizeObjectsAsync(new byte[2], "Identify this"); // Fail 1
            await compositeService.RecognizeObjectsAsync(new byte[2], "Identify this"); // Fail 2 -> Circuit opens

            var result = await compositeService.RecognizeObjectsAsync(new byte[2], "Identify this"); // Should not call primary

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual("Secondary", result.ServiceUsed);
        }

        [Test]
        public async Task RecognizeObjectsAsync_CircuitIsOpen_AfterResetTime_CircuitClosesAndCallsPrimary()
        {
            var config = new CircuitBreakerConfig(failureThreshold: 1, circuitResetSeconds: 10);
            var primaryService = new MockServiceMonitor
            {
                ServiceName = "Primary",
                ExecuteAsyncFunc = () => Task.FromResult(new VisionRecognitionResult
                    { Success = false, ErrorMessage = "Primary failed" })
            };
            var secondaryService = new MockServiceMonitor
            {
                ServiceName = "Secondary",
                ExecuteAsyncFunc = () => Task.FromResult(new VisionRecognitionResult { Success = true })
            };
            var services = new[] { primaryService, secondaryService };
            var compositeService =
                new CompositeVisionService(services, _serviceSelector, _logger);

            // Act & Assert
            await compositeService.RecognizeObjectsAsync(new byte[2], "Identify this"); // Fail 1 -> Circuit opens

            var resultWhenOpen = await compositeService.RecognizeObjectsAsync(new byte[2], "Identify this"); // Should not call primary;
            Assert.AreEqual("Secondary", resultWhenOpen.ServiceUsed);

            _systemClock.Advance(TimeSpan.FromSeconds(config.CircuitResetSeconds + 1)); // Advance time

            services[0].ExecuteAsyncFunc = () => Task.FromResult(new VisionRecognitionResult { Success = true }); // Make primary return success
            
            var resultAfterReset = await compositeService.RecognizeObjectsAsync(new byte[2], "Identify this"); // Should call primary again
            Assert.AreEqual("Primary", resultAfterReset.ServiceUsed);
        }
    }
}
