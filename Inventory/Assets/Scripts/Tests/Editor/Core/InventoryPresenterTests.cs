using System.Threading.Tasks;
using Inventory.Core.Models;
using Inventory.Presentation.Presenters;
using NUnit.Framework;
using Inventory.Tests.Editor.Utils;
using UnityEngine;
using UnityEngine.TestTools;

namespace Inventory.Tests.Editor.Core
{
    [TestFixture]
    public class InventoryPresenterTests
    {
        [Test]
        public async Task ProcessInventoryImageAsync_SuccessfulRecognition_FiresCompletionEventWithSuccess()
        {
            // Arrange
            var expectedResult = new InventoryOperationResult { Success = true };
            var appService = new MockInventoryApplicationService
            {
                ProcessInventoryImageAsyncFunc = (data, id, hint, progress, token) => Task.FromResult(expectedResult)
            };
            var presenter = new InventoryPresenter(appService, new MockLogger());
            InventoryOperationResult actualResult = null;
            presenter.OnOperationCompleted += result => actualResult = result;

            // Act
            await presenter.ProcessInventoryImageAsync(new byte[2], "test_container");

            // Assert
            Assert.IsNotNull(actualResult);
            Assert.AreEqual(expectedResult, actualResult);
            Assert.IsTrue(actualResult.Success);
        }

        [Test]
        public async Task ProcessInventoryImageAsync_FailedRecognition_FiresCompletionEventWithFailure()
        {
            // Arrange
            var expectedResult = new InventoryOperationResult { Success = false, ErrorMessage = "Test Error" };
            var appService = new MockInventoryApplicationService
            {
                ProcessInventoryImageAsyncFunc = (data, id, hint, progress, token) => Task.FromResult(expectedResult)
            };
            var presenter = new InventoryPresenter(appService, new MockLogger());
            InventoryOperationResult actualResult = null;
            presenter.OnOperationCompleted += result => actualResult = result;

            // Act
            await presenter.ProcessInventoryImageAsync(new byte[2], "test_container");

            // Assert
            Assert.IsNotNull(actualResult);
            Assert.AreEqual(expectedResult, actualResult);
            Assert.IsFalse(actualResult.Success);
            Assert.AreEqual("Test Error", actualResult.ErrorMessage);
        }

        [Test]
        public async Task ProcessInventoryImageAsync_ServiceThrowsException_FiresCompletionEventWithFailure()
        {
            // Arrange
            var appService = new MockInventoryApplicationService
            {
                ProcessInventoryImageAsyncFunc = (data, id, hint, progress, token) => throw new System.Exception("Service Exception")
            };
            var presenter = new InventoryPresenter(appService, new MockLogger());
            InventoryOperationResult actualResult = null;
            presenter.OnOperationCompleted += result => actualResult = result;

            // Act
            await presenter.ProcessInventoryImageAsync(new byte[2], "test_container");

            // Assert
            Assert.IsNotNull(actualResult);
            Assert.IsFalse(actualResult.Success);
            LogAssert.Expect(LogType.Exception, "Exception: Service Exception");
        }
    }
}
