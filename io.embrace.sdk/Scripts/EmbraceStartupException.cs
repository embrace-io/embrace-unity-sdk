using System;

namespace EmbraceSDK
{
    /// <summary>
    /// Thrown by a platform provider when the native SDK could not be started, for example because required
    /// startup arguments are missing. Embrace.StartSDK catches it, logs the message, and leaves the SDK unstarted
    /// so a later call with corrected arguments can still succeed.
    /// </summary>
    internal class EmbraceStartupException : Exception
    {
        public EmbraceStartupException(string message) : base(message) { }
    }
}
