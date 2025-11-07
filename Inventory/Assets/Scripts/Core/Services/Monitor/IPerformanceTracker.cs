using System;

namespace Core.Services.Monitor
{
    public interface IPerformanceTracker
    {
        /// <summary>
        /// Record the result of a call to a service.
        /// </summary>
        /// <param name="serviceName">Unique service name</param>
        /// <param name="responseTime">Time taken for the call</param>
        /// <param name="success">Whether the call succeeded</param>
        void RecordResult(string serviceName, double responseTime, bool success);

        /// <summary>
        /// Get the exponentially-weighted average response time in seconds for the service.
        /// </summary>
        double GetAverageResponseTime(string serviceName);
    }
}