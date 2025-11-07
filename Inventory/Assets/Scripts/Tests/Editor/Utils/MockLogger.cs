using System;
using UnityEngine;
using ILogger = Inventory.Core.Utils.ILogger;

namespace Inventory.Tests.Editor.Utils
{
    public class MockLogger : ILogger
    {
        public void LogInfo(string message) => Debug.Log($"INFO: {message}");
        public void LogWarning(string message) => Debug.LogWarning($"WARNING: {message}");
        public void LogError(string message) => Debug.LogError($"ERROR: {message}");
        public void LogException(Exception exception) => Debug.LogException(exception);
    }
}
