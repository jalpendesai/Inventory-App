using System;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Core.Application;
using Inventory.Core.Models;
using Inventory.Tests.Editor.Utils;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Inventory.Tests.Editor.Core
{
    [TestFixture]
    public class InventoryApplicationServiceTests
    {
        private MockVisionService _mockVisionService;
        private MockImageOptimizer _mockImageOptimizer;
        private MockLogger _mockLogger;
        private MockSystemClock _mockSystemClock;
        private Id _currentUserId;
        private InventoryApplicationService _service;

        [SetUp]
        public void SetUp()
        {
            _mockVisionService = new MockVisionService();
            _mockImageOptimizer = new MockImageOptimizer();
            _mockLogger = new MockLogger();
            _mockSystemClock = new MockSystemClock(DateTime.UtcNow);
            _currentUserId = new Id("test-user");

            _service = new InventoryApplicationService(
                _mockVisionService,
                _mockImageOptimizer,
                _mockLogger,
                _mockSystemClock,
                _currentUserId
            );
        }

        [Test]
        public async Task ProcessInventoryImageAsync_SuccessfulRecognition_ReturnsSuccessResult()
        {
            var visionResult = new VisionRecognitionResult
            {
                Success = true,
                Objects = new[] { new IdentifiedObject("Test Object", 1) },
                ServiceUsed = "MockService",
                ProcessingTime = TimeSpan.FromSeconds(1)
            };
            _mockVisionService.RecognizeObjectsAsyncFunc = () => Task.FromResult(visionResult);

            var result = await _service.ProcessInventoryImageAsync(new byte[2], new Id("container-1"), null, null,
                CancellationToken.None);

            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.Items.Length);
            Assert.AreEqual("Test Object", result.Items[0].ObjectName);
            Assert.AreEqual(_currentUserId, result.Items[0].UserId);
        }

        [Test]
        public async Task ProcessInventoryImageAsync_VisionServiceFails_ReturnsFailureResult()
        {
            _mockVisionService.RecognizeObjectsAsyncFunc = () =>
                Task.FromResult(new VisionRecognitionResult { Success = false, ErrorMessage = "AI failed" });

            var result = await _service.ProcessInventoryImageAsync(new byte[2], new Id("container-1"), null, null,
                CancellationToken.None);

            Assert.IsFalse(result.Success);
            Assert.AreEqual("AI failed", result.ErrorMessage);
        }

        [Test]
        public async Task ProcessInventoryImageAsync_OperationCancelled_ReturnsCancelledResult()
        {
            var cts = new CancellationTokenSource();
            _mockVisionService.RecognizeObjectsAsyncFunc = async () =>
            {
                await Task.Delay(100, cts.Token);
                return new VisionRecognitionResult { Success = true };
            };

            cts.Cancel();
            var result =
                await _service.ProcessInventoryImageAsync(new byte[2], new Id("container-1"), null, null, cts.Token);

            Assert.IsFalse(result.Success);
            Assert.AreEqual("Operation cancelled by user", result.ErrorMessage);
        }
    }
}
